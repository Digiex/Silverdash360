// DashLaunch's settings (Services/DashLaunch) from the debug server: which launch.ini it reads, an option read or set,
// and a check that a file is written back as it was.
using System;
using System.Text;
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
            commands.Add("dashlaunch.edit", "<file as base64> <name> <section> [value as base64]", "For tests: sets a name in a made-up launch.ini's text and gives the text after, as base64. Touches no file.", Edit);
            commands.Add("dashlaunch.slots", "<file as base64> <plugin path as base64>", "For tests: the slot a made-up launch.ini has the plugin's file in, the slot it has its folder in, and its first free slot. Touches no file.", Slots);
#if !SILVERDASH_PC
            commands.Add("dashlaunch.probe", "<folder>", "For tests: in a scratch folder, whether a file can be renamed over another in one step. Makes and deletes two small files there.", Probe);
#endif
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
            // What the settings page asks about first needs its yes here too.
            if (option.AskBefore == value && request.Arg(2, "") != "confirm")
            {
                return "the settings page asks before this: dashlaunch.set " + option.Key + " " + value + " confirm";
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

        private static string Text(string base64)
        {
            return Encoding.GetEncoding("ISO-8859-1").GetString(Convert.FromBase64String(base64 ?? ""));
        }

        private object Edit(DebugRequest request)
        {
            byte[] bytes = Convert.FromBase64String(request.Arg(0, "file", true));
            if (!LaunchIni.Readable(bytes))
            {
                return new Dictionary<string, object> { { "readable", false } };
            }
            LaunchIni ini = LaunchIni.Parse(bytes);
            string name = request.Arg(1, "name", true);
            string before = ini.Get(name);
            string problem = null;
            try
            {
                ini.Set(name, Text(request.Arg(3, "")), request.Arg(2, "section", true));
            }
            catch (ArgumentException e)
            {
                problem = e.Message;
            }
            return new Dictionary<string, object>
            {
                { "readable", true }, { "before", before }, { "after", ini.Get(name) }, { "problem", problem },
                { "file", Convert.ToBase64String(ini.ToBytes()) },
            };
        }

        private object Slots(DebugRequest request)
        {
            LaunchIni ini = LaunchIni.Parse(Convert.FromBase64String(request.Arg(0, "file", true)));
            string path = Text(request.Arg(1, "path", true));
            int cut = path.LastIndexOf('\\');
            return new Dictionary<string, object>
            {
                { "slot", DashLaunchConfig.SlotOf(ini, path) },
                { "folderSlot", cut > 0 ? DashLaunchConfig.SlotIn(ini, path.Substring(0, cut)) : 0 },
                { "free", DashLaunchConfig.FreeSlot(ini) },
                { "livestrong", DashLaunchConfig.ValueOf(ini, DashLaunchConfig.Option("livestrong")) },
            };
        }

#if !SILVERDASH_PC
        private object Probe(DebugRequest request)
        {
            string folder = request.Arg(0, "folder", true).TrimEnd('/');
            string a = folder + "/probe-a.txt", b = folder + "/probe-b.txt";
            Silverdash360.Services.Files.XboxFileSystem files = context.Ftp.Files;
            foreach (string path in new[] { a, b })
            {
                using (System.IO.Stream output = files.CreateStream(path))
                {
                    byte[] text = Encoding.ASCII.GetBytes(path == a ? "new" : "old");
                    output.Write(text, 0, text.Length);
                }
            }
            string problem = null;
            try
            {
                files.Rename(a, b, true);
            }
            catch (Exception e)
            {
                problem = e.GetType().Name + ": " + e.Message;
            }
            bool aThere = files.Stat(a) != null;
            string now = files.Stat(b) != null ? Encoding.ASCII.GetString(files.ReadAllBytes(b)) : null;
            foreach (string path in new[] { a, b })
            {
                if (files.Stat(path) != null)
                {
                    files.Delete(path, false);
                }
            }
            return new Dictionary<string, object> { { "replaced", problem == null && !aThere && now == "new" }, { "problem", problem }, { "sourceLeft", aThere }, { "target", now } };
        }
#endif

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
