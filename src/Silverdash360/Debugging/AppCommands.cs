using System;
using System.Text;
using System.Threading;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Native;
using Silverdash360.Services;
using Silverdash360.Services.Files;
using Silverdash360.Services.Media;
using Silverdash360.Services.Ftp;
using Silverlight360;

namespace Silverdash360.Debugging
{
    /// <summary>
    /// What tools/deploy.py needs to update the dashboard on a console:
    /// where it runs from, the FTP server to upload with, and starting a build.
    /// </summary>
    public sealed class AppCommands : IDebugCommands
    {
        /// <summary>The file deploy.py writes with each build it uploads, naming it.</summary>
        public const string DeployIdName = ".deploy-id";

        private readonly DashboardContext context;

        public AppCommands(DashboardContext context)
        {
            this.context = context;
        }

        private XboxFileSystem Files { get { return context.Ftp.Files; } }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("app.location", "", "Where the dashboard runs from, where it's kept otherwise, and the build's deploy ID.", r => Location());
            commands.Add("app.launch", "[path]", "Starts the default.xex in a folder (this one by default), or a .xex or .xbe file, with its folder as the D: drive, ending this run.", Launch);
            commands.Add("xex.probe", "<name or path> [flags]", "XexGetModuleHandle of a module, then XexLoadImage of it (unloaded again if this loaded it).", Probe);
            commands.Add("net.offline", "[off|dns|noroute]",
                         "Makes requests to the internet fail as on a console without it (see Http.OfflineMode); with nothing, says which.", r =>
            {
                if (r.Args.Count > 0)
                {
                    string mode = r.Args[0];
                    if (mode != "off" && mode != "dns" && mode != "noroute")
                    {
                        throw new DebugException("off, dns or noroute.");
                    }
                    Http.OfflineMode = mode == "off" ? null : mode;
                    Log.Write("Debug: requests to the internet {0}", Http.OfflineMode == null ? "go out" : "fail: " + mode);
                }
                return Http.OfflineMode ?? "off";
            });
            commands.Add("ftp.start", "[port]", "Starts the FTP server and gives its port, user and password.", FtpStart);
            commands.Add("ftp.anonymous", "[on|off]", "Lets \"anonymous\" log in to the FTP server with any password, for scripts, until the dashboard starts again (on by default); off refuses it again. Starts the server if it isn't running.", FtpAnonymous);
            commands.Add("ftp.stop", "", "Stops the FTP server.", r =>
            {
                context.Ftp.Stop();
                return null;
            });
        }

        // 0x195: NTSTATUS XexGetModuleHandle(PCSTR name, PHANDLE)
        [System.Runtime.InteropServices.DllImport("xboxkrnl.exe", EntryPoint = "#405")]
        private static extern int XexGetModuleHandle(uint name, uint handle);

        // 0x199: NTSTATUS XexLoadImage(PCSTR path, DWORD flags, DWORD minimumVersion, PHANDLE)
        [System.Runtime.InteropServices.DllImport("xboxkrnl.exe", EntryPoint = "#409")]
        private static extern int XexLoadImage(uint path, uint flags, uint minimumVersion, uint handle);

        // 0x1A1: NTSTATUS XexUnloadImage(HANDLE)
        [System.Runtime.InteropServices.DllImport("xboxkrnl.exe", EntryPoint = "#417")]
        private static extern int XexUnloadImage(uint handle);

        private JsonObject Probe(DebugRequest r)
        {
            string target = r.Args[0];
            // A DLL (0x8) of the title's process (0x1): the console's loader refuses a title thread's load into the
            // system process.
            uint flags = r.Args.Count > 1 ? Convert.ToUInt32(r.Args[1], 16) : 9;
            string name = target.Substring(target.LastIndexOf('\\') + 1);
            using (NativeBuffer text = new NativeBuffer(Encoding.UTF8.GetBytes(name + "\0")))
            using (NativeBuffer path = new NativeBuffer(Encoding.UTF8.GetBytes(target + "\0")))
            using (NativeBuffer handle = new NativeBuffer(8))
            {
                int found = XexGetModuleHandle(text.Address, handle.Address);
                uint before = handle.U32(0);
                handle.SetU32(4, 0);
                int loaded = XexLoadImage(path.Address, flags, 0, handle.Address + 4);
                uint after = handle.U32(4);
                if (loaded >= 0 && before == 0 && after != 0)
                {
                    XexUnloadImage(after);
                }
                return new JsonObject
                {
                    { "name", name },
                    { "getModuleHandle", found.ToString("X8") },
                    { "handleBefore", before.ToString("X8") },
                    { "loadImage", loaded.ToString("X8") },
                    { "handle", after.ToString("X8") },
                };
            }
        }

        private JsonObject Location()
        {
            string device = AppFolder.DevicePath();
            string path = device != null ? Files.PathOf(device) : null;
            return new JsonObject
            {
                { "devicePath", device },
                { "path", path },
                { "writable", path != null && !Files.IsReadOnly(path) },
                { "fallback", AppFolder.Fallback },
                { "deployId", ReadDeployId() },
                { "installError", SelfInstall.LastError },
                { "uptimeMs", Environment.TickCount64 - DebugServer.Current.StartedAt },
            };
        }

        private object Launch(DebugRequest request)
        {
            string device;
            string executable;
            if (request.Args.Count > 0)
            {
                string path = XboxFileSystem.Combine("/", request.Args[0]);
                FileEntry entry = Files.Stat(path);
                if (entry != null && !entry.IsDirectory &&
                    (path.EndsWith(".xex", StringComparison.OrdinalIgnoreCase) ||
                     path.EndsWith(".xbe", StringComparison.OrdinalIgnoreCase)))
                {
                    // A file: xam starts an original Xbox one (.xbe) in the
                    // console's emulator, Compatibility\xbox.xex.
                    device = Files.DevicePath(path.Substring(0, path.LastIndexOf('/')));
                    executable = Files.DevicePath(path);
                }
                else
                {
                    device = Files.DevicePath(path);
                    executable = device + @"\default.xex";
                    if (Files.Stat(path + "/default.xex") == null)
                    {
                        throw new DebugException("No default.xex in " + path + ".");
                    }
                }
            }
            else
            {
                device = AppFolder.DevicePath();
                if (device == null)
                {
                    throw new DebugException("Where the dashboard runs from isn't known.");
                }
                executable = device + @"\default.xex";
            }
            // After the reply has gone: the launch ends this run.
            new Thread(delegate()
            {
                Thread.Sleep(500);
                Log.Write("Debug server starting {0}", executable);
                Xam.XamLoaderLaunchTitleEx(executable, device, null, 0);
            }) { IsBackground = true }.Start();
            return new JsonObject { { "launching", executable }, { "dDrive", device } };
        }

        private object FtpAnonymous(DebugRequest request)
        {
            string arg = request.Args.Count > 0 ? request.Args[0] : "on";
            if (arg != "on" && arg != "off")
            {
                throw new DebugException("on or off, not " + arg + ".");
            }
            FtpServer ftp = context.Ftp;
            ftp.AllowsAnonymous = arg == "on";
            if (ftp.AllowsAnonymous && !ftp.IsRunning)
            {
                ftp.Start();
            }
            return new JsonObject
            {
                { "address", ftp.Address },
                { "port", ftp.ListeningPort },
                { "anonymous", ftp.AllowsAnonymous },
                { "user", FtpServer.AnonymousUserName },
            };
        }

        private object FtpStart(DebugRequest request)
        {
            FtpServer ftp = context.Ftp;
            if (!ftp.IsRunning)
            {
                ftp.Port = request.Int(0, FtpServer.DefaultPort);
                ftp.Start();
            }
            return new JsonObject
            {
                { "address", ftp.Address },
                { "port", ftp.ListeningPort },
                { "user", ftp.UserName },
                { "password", ftp.Password },
            };
        }

        private static string ReadDeployId()
        {
            KernelFile file;
            if (KernelFile.TryOpen(AppFolder.DrivePrefix + DeployIdName, Kernel.GenericRead | Kernel.Synchronize,
                                   Kernel.FileShareRead, Kernel.FileOpen, Kernel.FileNonDirectoryFile, out file)
                != Kernel.StatusSuccess)
            {
                return null;
            }
            using (file)
            using (NativeBuffer buffer = new NativeBuffer(256))
            {
                return Encoding.UTF8.GetString(buffer.Bytes, 0, file.Read(buffer, buffer.Length, 0)).Trim();
            }
        }
    }
}
