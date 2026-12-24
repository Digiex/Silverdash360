// DashLaunch's settings (Services/DashLaunch) from the debug server: which launch.ini it reads, an option read or set,
// and a check that a file is written back as it was.
using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Modules;
using Silverdash360.Services.DashLaunch;

namespace Silverdash360.Debugging
{
    public sealed class DashLaunchCommands : IDebugCommands
    {
        private readonly DashboardContext context;

        public DashLaunchCommands(DashboardContext context)
        {
            this.context = context;
        }

        private DashLaunchConfig Config
        {
            get { return new DashLaunchConfig(context.Ftp.Files); }
        }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("dashlaunch.status", "", "Whether DashLaunch runs, its version, the device it read launch.ini from, and the files on the drives in the order it looks.", r => Status());
            commands.Add("dashlaunch.get", "[option]", "An option's value in the launch.ini DashLaunch reads next, or every option's.", Get);
            commands.Add("dashlaunch.set", "<option> [value]", "Sets an option in that launch.ini (no value empties it); the file before is kept as launch.ini.bak.", Set);
            commands.Add("dashlaunch.create", "<drive>", "Makes a drive's launch.ini (Hdd1, Usb0..2) as a copy of the built-in one, or empty when there is none. Never over a file that's there.", Create);
            commands.Add("dashlaunch.roundtrip", "[path]", "Reads a launch.ini and says whether writing it would give the same bytes; writes nothing.", RoundTrip);
        }

        private object Status()
        {
            DashLaunchConfig.RunningInfo running = DashLaunchConfig.ReadRunning();
            return new Dictionary<string, object>
            {
                { "running", DashLaunchConfig.Running },
                { "version", running != null ? running.Version : null },
                { "iniDevice", running != null ? running.IniDevice : -1 },
                { "files", Config.Found() },
                { "builtIn", Config.BuiltIn() },
            };
        }

        private object Get(DebugRequest request)
        {
            string path = Config.ReadPath();
            if (path == null)
            {
                return "no launch.ini";
            }
            LaunchIni ini = Config.Load(path);
            string key = request.Arg(0, null);
            if (key != null)
            {
                DashLaunchOption option = DashLaunchConfig.Option(key);
                return new Dictionary<string, object> { { "file", ini.Get(key) }, { "value", option != null ? DashLaunchConfig.ValueOf(ini, option) : null } };
            }
            return DashLaunchConfig.Options.ToDictionary(o => o.Key, o => (object)DashLaunchConfig.ValueOf(ini, o));
        }

        private object Set(DebugRequest request)
        {
            DashLaunchOption option = DashLaunchConfig.Option(request.Arg(0, "option", true));
            string path = Config.ActivePath();
            if (option == null || path == null)
            {
                return option == null ? "no such option" : "no launch.ini";
            }
            string value = request.Arg(1, "");
            if (option.Kind == DashLaunchKind.Number || option.Kind == DashLaunchKind.Hex)
            {
                value = DashLaunchConfig.NumberValue(option, value);
                if (value == null)
                {
                    return "not a number it takes";
                }
            }
            else if (option.Kind == DashLaunchKind.Switch && value != "true" && value != "false")
            {
                return "true or false";
            }
            Config.Set(path, option, value);
            return new Dictionary<string, object> { { "path", path }, { "value", DashLaunchConfig.ValueOf(Config.Load(path), option) } };
        }

        private object Create(DebugRequest request)
        {
            string builtIn = Config.BuiltIn();
            string made = Config.Create(request.Arg(0, "drive", true), builtIn != null ? Config.Load(builtIn) : null);
            return new Dictionary<string, object> { { "path", made }, { "copyOf", builtIn } };
        }

        private object RoundTrip(DebugRequest request)
        {
            string path = request.Arg(0, null) ?? Config.ReadPath();
            if (path == null)
            {
                return "no launch.ini";
            }
            byte[] bytes = context.Ftp.Files.ReadAllBytes(path);
            byte[] again = LaunchIni.Parse(bytes).ToBytes();
            return new Dictionary<string, object> { { "path", path }, { "bytes", bytes.Length }, { "same", bytes.SequenceEqual(again) }, { "readable", LaunchIni.Readable(bytes) } };
        }
    }
}
