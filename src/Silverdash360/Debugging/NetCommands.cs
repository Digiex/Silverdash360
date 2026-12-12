using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using Silverdash360.Modules;
using Silverdash360.Services.Files;
using Silverdash360.Services.Ftp;
using Silverlight360;

namespace Silverdash360.Debugging
{
    /// <summary>
    /// Measures the title's network under load: downloads at once over HttpClient, and an upload taken the way the
    /// FTP server takes one. XAM keeps what all of a title's sockets have received and not read in one pool of about
    /// 270 KB and drops what finds no room, so sockets that each keep a large window unread starve the others
    /// (LocalMediaServer's notes); these show how far that goes.
    /// </summary>
    public sealed class NetCommands : IDebugCommands
    {
        private const int Block = 0x10000;

        private readonly DashboardContext context;

        public NetCommands(DashboardContext context)
        {
            this.context = context;
        }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("net.download", "<url> [count] [receiveBuffer] [pauseMs] [timeoutS] [big]",
                         "count GETs of url at once over HttpClient (the receive buffer asked for on each, 0 the title's; " +
                         "pauseMs after each 64 KB read, as a slow disk would; only the first big of them if given): each one's bytes, time and longest wait.",
                         Download);
            commands.Add("net.receive", "<port> <path> [receiveBuffer] [timeoutS] [offset]",
                         "Takes one connection on port and writes what comes to path as the FTP server writes an upload " +
                         "(from offset, keeping what's before it, as after REST or APPE): the bytes, the time and the longest receive.", Receive);
            commands.Add("net.get", "<host> <port> <path> [receiveBuffer] [raw]",
                         "A plain HTTP GET over a blocking Socket, no HttpClient and no async (raw: over XAM's recv " +
                         "called directly, as the FTP server reads): the bytes, time and rate.", Get);
        }

        private static object Download(DebugRequest request)
        {
            Uri url = new Uri(request.Arg(0, "url", true), UriKind.Absolute);
            int count = Math.Max(1, Math.Min(32, request.Int(1, 4)));
            int buffer = request.Int(2, 0);
            int pause = request.Int(3, 0);
            int timeout = request.Int(4, 120);
            int big = request.Int(5, count);
            int connected = 0;
            var handler = new SocketsHttpHandler
            {
                MaxConnectionsPerServer = count,
                PooledConnectionLifetime = TimeSpan.Zero,
                ConnectCallback = async (connection, cancel) =>
                {
                    var socket = new System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork,
                                                               System.Net.Sockets.SocketType.Stream,
                                                               System.Net.Sockets.ProtocolType.Tcp) { NoDelay = true };
                    try
                    {
                        if (buffer > 0 && Interlocked.Increment(ref connected) <= big)
                        {
                            socket.ReceiveBufferSize = buffer;
                        }
                        await socket.ConnectAsync(connection.DnsEndPoint, cancel).ConfigureAwait(false);
                        return new System.Net.Sockets.NetworkStream(socket, true);
                    }
                    catch
                    {
                        socket.Dispose();
                        throw;
                    }
                },
            };
            var results = new JsonObject[count];
            using (var client = new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan })
            using (var cancel = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
            {
                var threads = new Thread[count];
                long started = Environment.TickCount64;
                for (int i = 0; i < count; i++)
                {
                    int index = i;
                    threads[i] = new Thread(() => results[index] = DownloadOne(client, url, pause, cancel.Token))
                    {
                        IsBackground = true,
                        Name = "net.download",
                    };
                    threads[i].Start();
                }
                long bytes = 0;
                foreach (Thread thread in threads)
                {
                    thread.Join();
                }
                foreach (JsonObject result in results)
                {
                    foreach (KeyValuePair<string, object> field in result.Fields)
                    {
                        if (field.Key == "bytes")
                        {
                            bytes += (long)field.Value;
                        }
                    }
                }
                long ms = Environment.TickCount64 - started;
                return new JsonObject
                {
                    { "count", count },
                    { "receiveBuffer", buffer },
                    { "big", Math.Min(big, count) },
                    { "pauseMs", pause },
                    { "ms", ms },
                    { "bytes", bytes },
                    { "mbPerS", Math.Round(bytes / 1048576.0 / Math.Max(1, ms) * 1000, 2) },
                    { "downloads", results },
                };
            }
        }

        private static JsonObject DownloadOne(HttpClient client, Uri url, int pause, CancellationToken cancel)
        {
            long started = Environment.TickCount64, bytes = 0, longest = 0;
            JsonObject result = new JsonObject();
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                using (HttpResponseMessage response = client.Send(request, HttpCompletionOption.ResponseHeadersRead, cancel))
                using (Stream body = response.Content.ReadAsStream(cancel))
                {
                    result.Add("status", (int)response.StatusCode);
                    byte[] block = new byte[Block];
                    while (true)
                    {
                        long asked = Environment.TickCount64;
                        int read = body.ReadAsync(block, 0, block.Length, cancel).GetAwaiter().GetResult();
                        longest = Math.Max(longest, Environment.TickCount64 - asked);
                        if (read <= 0)
                        {
                            break;
                        }
                        bytes += read;
                        if (pause > 0)
                        {
                            Thread.Sleep(pause);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                result.Add("error", e.GetType().Name + ": " + e.GetBaseException().Message);
            }
            long ms = Environment.TickCount64 - started;
            result.Add("bytes", bytes);
            result.Add("ms", ms);
            result.Add("longestWaitMs", longest);
            result.Add("mbPerS", Math.Round(bytes / 1048576.0 / Math.Max(1, ms) * 1000, 2));
            return result;
        }

        private static object Get(DebugRequest request)
        {
            string host = request.Arg(0, "host", true);
            int port = request.Int(1, 80);
            string path = request.Arg(2, "path", true);
            int buffer = request.Int(3, 0);
            if (request.Arg(4, "") == "raw")
            {
                return GetRaw(host, port, path, buffer);
            }
            using (var socket = new System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork,
                                                              System.Net.Sockets.SocketType.Stream,
                                                              System.Net.Sockets.ProtocolType.Tcp))
            {
                if (buffer > 0)
                {
                    socket.ReceiveBufferSize = buffer;
                }
                socket.ReceiveTimeout = 30000;
                socket.Connect(host, port);
                socket.Send(System.Text.Encoding.ASCII.GetBytes("GET " + path + " HTTP/1.0\r\nHost: " + host + "\r\n\r\n"));
                byte[] block = new byte[Block];
                long started = Environment.TickCount64, bytes = 0;
                int read;
                while ((read = socket.Receive(block)) > 0)
                {
                    bytes += read;
                }
                long ms = Environment.TickCount64 - started;
                return new JsonObject
                {
                    { "receiveBuffer", buffer },
                    { "bytes", bytes },
                    { "ms", ms },
                    { "mbPerS", Math.Round(bytes / 1048576.0 / Math.Max(1, ms) * 1000, 2) },
                };
            }
        }

        private static object GetRaw(string host, int port, string path, int buffer)
        {
            NativeSocket.StartNetworking();
            using (NativeSocket socket = NativeSocket.Connect(NativeSocket.Resolve(host), port))
            using (NativeBuffer block = new NativeBuffer(Block))
            {
                if (buffer > 0)
                {
                    socket.SetReceiveBuffer(buffer);
                }
                socket.Send("GET " + path + " HTTP/1.0\r\nHost: " + host + "\r\n\r\n");
                long started = Environment.TickCount64, bytes = 0;
                int read;
                while ((read = socket.Receive(block, Block)) > 0)
                {
                    bytes += read;
                }
                long ms = Environment.TickCount64 - started;
                return new JsonObject
                {
                    { "receiveBuffer", buffer },
                    { "raw", true },
                    { "bytes", bytes },
                    { "ms", ms },
                    { "mbPerS", Math.Round(bytes / 1048576.0 / Math.Max(1, ms) * 1000, 2) },
                };
            }
        }

        private object Receive(DebugRequest request)
        {
            int port = request.Int(0, 0);
            string path = request.Arg(1, "path", true);
            int buffer = request.Int(2, 0);
            int timeout = request.Int(3, 60);
            long offset = request.Int(4, 0);
            XboxFileSystem files = context.Ftp.Files;
            NativeSocket.StartNetworking();
            using (NativeSocket listener = NativeSocket.Listen(port, 1))
            {
                if (!listener.WaitReadable(timeout * 1000))
                {
                    throw new DebugException("No connection came.");
                }
                using (NativeSocket data = listener.Accept())
                using (KernelFile file = files.OpenWrite(path, offset > 0))
                {
                    if (buffer > 0)
                    {
                        data.SetReceiveBuffer(buffer);
                    }
                    long started = Environment.TickCount64;
                    int longest;
                    long bytes = FtpSession.Receive(data, file, offset, () => false, out longest);
                    long ms = Environment.TickCount64 - started;
                    return new JsonObject
                    {
                        { "path", path },
                        { "receiveBuffer", buffer },
                        { "bytes", bytes },
                        { "ms", ms },
                        { "longestWaitMs", longest },
                        { "mbPerS", Math.Round(bytes / 1048576.0 / Math.Max(1, ms) * 1000, 2) },
                    };
                }
            }
        }
    }
}
