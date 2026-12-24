using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Native;
using Silverdash360.Services;
using Silverdash360.Services.Ftp;
using Silverlight360;

namespace Silverdash360.Debugging
{
    /// <summary>
    /// A TCP port that takes commands while the dashboard runs, for testing
    /// and debugging on a console without a development kit. Each line sent
    /// is a command (see <see cref="DebugRequest"/>); each reply is one line
    /// of JSON: {"ok":true,"command":...,"ms":...,"result":...} or
    /// {"ok":false,...,"error":...}. "help" lists the commands.
    ///
    /// It runs while the "Debug server" setting is on: by default in
    /// development builds (the DEBUG_SERVER symbol, from the DebugServer build
    /// property) and not in others. It takes no password: anyone on the
    /// network can read what the dashboard knows and drive it.
    /// </summary>
    public sealed class DebugServer
    {
        public const int DefaultPort = 4601;
        /// <summary>Ports tried from DefaultPort on, for when one is taken.</summary>
        public const int PortsTried = 10;
        public const int ProtocolVersion = 1;

        private const string EnabledSetting = "debugServer.on";
#if DEBUG_SERVER
        private const bool EnabledByDefault = true;
#else
        private const bool EnabledByDefault = false;
#endif

        private readonly object sync = new object();
        private readonly List<Socket> open = new List<Socket>();
        private Socket listener;
        private int clients;

        public DebugServer(DashboardContext context)
        {
            Context = context;
            Commands = new DebugCommandSet();
            StartedAt = Environment.TickCount64;
            Port = DefaultPort;
        }

        /// <summary>The one the app started, or null.</summary>
        public static DebugServer Current { get; private set; }

        public DashboardContext Context { get; private set; }
        public DebugCommandSet Commands { get; private set; }
        /// <summary>When it started, by Environment.TickCount64: the clock may be set while it runs.</summary>
        public long StartedAt { get; private set; }
        public int Port { get; set; }
        public int ListeningPort { get; private set; }
        public bool IsRunning { get { return listener != null; } }
        public int ClientCount { get { return clients; } }

        /// <summary>Whether the server runs: a setting, on by default in development builds.</summary>
        public static bool Enabled
        {
            get { return Settings.GetBool(EnabledSetting, EnabledByDefault); }
            set { Settings.SetBool(EnabledSetting, value); }
        }

        /// <summary>
        /// Starts or stops the server to match <see cref="Enabled"/> or <see cref="OnThisRun"/>; a failure is logged,
        /// not thrown.
        /// </summary>
        public static void Apply(DashboardContext context)
        {
            if (!Enabled && !OnThisRun)
            {
                if (Current != null)
                {
                    Current.Stop();
                }
                return;
            }
            if (Current == null)
            {
                Current = CreateDefault(context);
            }
            try
            {
                Current.Start();
            }
            catch (Exception e)
            {
                Log.Write("Debug server didn't start: {0}", e.Message);
            }
        }

        /// <summary>A server with the standard commands.</summary>
        private static DebugServer CreateDefault(DashboardContext context)
        {
            DebugServer server = new DebugServer(context);
            foreach (IDebugCommands group in new IDebugCommands[]
            {
                new SystemCommands(server), new LibraryCommands(context), new ApiCommands(context), new NetCommands(context), new MediaCommands(context),
                // Not on Avalonia yet: LayoutCommands, with the pages it looks at.
                new UiCommands(context), new BenchCommands(context),
#if !SILVERDASH_PC
                new AppCommands(context), new SysCacheCommands(context),
#endif
                new ThemeCommands(context), new ItemCommands(context), new LanguageCommands(), new DisplayCommands(),
                new PluginCommands(context), new StoreCommands(context), new UpdateCommands(context),
                new DashLaunchCommands(context),
            })
            {
                group.Register(server.Commands);
            }
            return server;
        }

        public void Start()
        {
            lock (sync)
            {
                if (listener != null)
                {
                    return;
                }
                // The next ports when one is taken, as another program on a PC
                // running xenia can have it; settings shows the one in use.
                for (int attempt = 0; listener == null; attempt++)
                {
                    if (Port + attempt == Services.Media.LocalMediaServer.Port)
                    {
                        continue;
                    }
                    try
                    {
                        listener = NetSockets.Listen(Port + attempt, 2);
                    }
                    catch (System.IO.IOException)
                    {
                        if (attempt >= PortsTried - 1)
                        {
                            throw;
                        }
                    }
                }
                int port = listener.LocalPort();
                ListeningPort = port != 0 ? port : Port;
            }
            new Thread(AcceptLoop) { IsBackground = true, Name = "Debug server" }.Start(listener);
            Log.Write("Debug server listening on port {0}", ListeningPort);
        }

        /// <summary>Stops listening and drops the clients connected.</summary>
        public void Stop()
        {
            Socket closing;
            List<Socket> connected;
            lock (sync)
            {
                closing = listener;
                listener = null;
                connected = new List<Socket>(open);
            }
            if (closing == null)
            {
                return;
            }
            // Closing the socket ends the accept loop.
            closing.Dispose();
            foreach (Socket client in connected)
            {
                client.Dispose();
            }
            Log.Write("Debug server stopped");
        }

        private void AcceptLoop(object state)
        {
            Socket socket = (Socket)state;
            while (true)
            {
                Socket client;
                try
                {
                    client = socket.AcceptWaiting(null);
                }
                catch (Exception e)
                {
                    if (IsRunning)
                    {
                        Log.Write("Debug server stopped accepting: {0}", e.Message);
                    }
                    return;
                }
                lock (sync)
                {
                    open.Add(client);
                }
                new Thread(Serve) { IsBackground = true, Name = "Debug client" }.Start(client);
            }
        }

        private void Serve(object state)
        {
            Socket client = (Socket)state;
            Interlocked.Increment(ref clients);
            Log.Write("Debug client connected");
            byte[] input = new byte[4096];
            {
                try
                {
                    client.SendText(Json.Write(new JsonObject
                    {
                        { "ok", true },
                        { "command", "hello" },
                        { "result", new JsonObject
                            {
                                { "server", "Silverdash360 debug server" },
                                { "protocol", ProtocolVersion },
                                { "commands", Commands.All.Count },
                            }
                        },
                    }) + "\n");
                    StringBuilder pending = new StringBuilder();
                    string line;
                    while ((line = ReadLine(client, input, pending)) != null)
                    {
                        if (line.Trim().Length == 0)
                        {
                            continue;
                        }
                        DebugRequest request = new DebugRequest(line);
                        if (request.Command == "quit" || request.Command == "exit")
                        {
                            client.SendText(Json.Write(new JsonObject { { "ok", true }, { "command", request.Command } }) + "\n");
                            break;
                        }
                        Activity.Debug = request.Command + " (handling)";
                        string reply = Handle(request);
                        Activity.Debug = request.Command + " (sending " + reply.Length + " chars)";
                        client.SendText(reply + "\n");
                        Activity.Debug = request.Command + " (done)";
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Debug client dropped: {0}", e.Message);
                }
                finally
                {
                    lock (sync)
                    {
                        open.Remove(client);
                    }
                    client.Dispose();
                    Interlocked.Decrement(ref clients);
                    Log.Write("Debug client disconnected");
                }
            }
        }

        /// <summary>Runs a command and makes its reply.</summary>
        public string Handle(DebugRequest request)
        {
            DebugCommand command = Commands.Find(request.Command);
            int start = Environment.TickCount;
            JsonObject reply = new JsonObject();
            try
            {
                if (command == null)
                {
                    throw new DebugException("Unknown command " + request.Command + ". \"help\" lists them.");
                }
                object result = command.Run(request);
                reply.Add("ok", true);
                reply.Add("command", request.Command);
                reply.Add("ms", Environment.TickCount - start);
                reply.Add("result", result);
            }
            catch (Exception e)
            {
                reply = new JsonObject
                {
                    { "ok", false },
                    { "command", request.Command },
                    { "ms", Environment.TickCount - start },
                    { "error", e is DebugException ? e.Message : e.GetType().Name + ": " + e.Message },
                };
                if (!(e is DebugException))
                {
                    Log.Write("Debug command {0} failed: {1}", request.Line, e);
                }
            }
            return Json.Write(reply);
        }

        private static string ReadLine(Socket client, byte[] input, StringBuilder pending)
        {
            while (true)
            {
                string buffered = pending.ToString();
                int end = buffered.IndexOf('\n');
                if (end >= 0)
                {
                    pending.Remove(0, end + 1);
                    return buffered.Substring(0, end).TrimEnd('\r');
                }
                if (pending.Length > 16384)
                {
                    return null;
                }
                int received = client.ReceiveWaiting(input, 0, input.Length);
                if (received == 0)
                {
                    return null;
                }
                pending.Append(Encoding.UTF8.GetString(input, 0, received));
            }
        }

        /// <summary>
        /// On for this run only, whatever the setting says: a file named debug-server beside default.xex turns it on,
        /// as a devkit run can't pass arguments. Turning the server off in Settings clears it.
        /// </summary>
        public static bool OnThisRun { get; set; }
    }
}
