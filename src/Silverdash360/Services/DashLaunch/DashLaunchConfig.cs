// DashLaunch's settings: which launch.ini it reads, what each option is, and reading and writing them. DashLaunch reads
// its file once, as the console starts, so a change is in force the next time the console starts. What's here follows
// DashLaunch's own source (cOzInABox/dashLaunch): its options (dll/opts.c), its devices and the order it looks for
// launch.ini on them (dll/launch_constants.h), and what it exports (ReadMe/launch_sysdll_exports.c).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Silverdash360.Core;
using Silverdash360.Native;
using Silverdash360.Services.Files;
using Silverlight360;

namespace Silverdash360.Services.DashLaunch
{
    public enum DashLaunchKind
    {
        /// <summary>true or false.</summary>
        Switch,
        /// <summary>A whole number.</summary>
        Number,
        /// <summary>A number written as 0x and hexadecimal digits.</summary>
        Hex,
        /// <summary>A program, or a package with one in it, to start.</summary>
        Program,
        /// <summary>A file to write.</summary>
        File,
        /// <summary>A plugin's .xex, loaded as the console starts.</summary>
        Plugin,
    }

    public sealed class DashLaunchOption
    {
        public string Key;
        public string Group;
        public string Section;
        public DashLaunchKind Kind;
        /// <summary>What DashLaunch takes it to be when its file doesn't say.</summary>
        public string Default;
        public long Min;
        public long Max;
        /// <summary>The value to ask about before setting it, as it can lose the player something; null for none.</summary>
        public string AskBefore;
    }

    public sealed class DashLaunchConfig
    {
        public const string Module = "launch.xex";
        public const string FileName = "launch.ini";
        private const string NewSuffix = ".new";
        private const string BackupSuffix = ".bak";
        private const string OriginalSuffix = ".original";
        public const int PluginSlots = 5;
        /// <summary>The Xbox Dashboard, as a quick launch button's program.</summary>
        public const string XboxDashboard = @"Sfc:\dash.xex";

        public const string Startup = "startup";
        public const string Buttons = "buttons";
        public const string Plugins = "plugins";
        public const string Behaviour = "behaviour";
        public const string Network = "network";
        public const string Timers = "timers";
        public const string Configurator = "configurator";
        public static readonly string[] Groups = { Startup, Buttons, Plugins, Behaviour, Network, Timers, Configurator };

        // The drives DashLaunch looks for launch.ini on that the file tree has, in its order. After them it looks on the
        // console's built-in memory units and in its flash (FlashMu, IntMu, MmcMu, Sfc), which the tree doesn't have.
        public static readonly string[] IniDrives = { "Usb0", "Usb1", "Usb2", "Hdd1" };
        // DashLaunch's names for the drives a path can be given on, each the first of its kind.
        private static readonly KeyValuePair<string, string>[] DeviceNames =
        {
            new KeyValuePair<string, string>("Hdd1", "Hdd:"),
            new KeyValuePair<string, string>("Usb0", "Usb:"),
            new KeyValuePair<string, string>("Mu0", "Mu:"),
            new KeyValuePair<string, string>("FlashMu", "FlashMu:"),
            new KeyValuePair<string, string>("IntMu", "IntMu:"),
            new KeyValuePair<string, string>("MmcMu", "MmcMu:"),
            new KeyValuePair<string, string>("Flash", "Sfc:"),
        };

        public static readonly List<DashLaunchOption> Options = BuildOptions();

        private readonly XboxFileSystem files;

        // The console's built-in storage, where DashLaunch looks after the drives, in its order (its drive list:
        // FlashMu, IntMu, MmcMu, Sfc): the file tree's drives for the memory units inside some consoles and for the
        // flash itself. A launch.ini there is read and never written by these settings.
        private static readonly string[] BuiltInDrives = { "FlashMu", "IntMu", "MmcMu", "Flash" };

        public DashLaunchConfig(XboxFileSystem files)
        {
            this.files = files;
        }

        /// <summary>Whether a launch.ini is one in the console's built-in storage, which is read and never written.</summary>
        public static bool IsBuiltIn(string path)
        {
            string drive = (path ?? "").TrimStart('/').Split('/')[0];
            return BuiltInDrives.Any(d => string.Equals(d, drive, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>The launch.ini in the console's built-in storage that DashLaunch reads when no drive has one: the
        /// first in its order. Null when there is none, or it can't be reached.</summary>
        public string BuiltIn()
        {
#if !SILVERDASH_PC
            foreach (string drive in BuiltInDrives)
            {
                string path = "/" + drive + "/" + FileName;
                FileEntry entry = Stat(path);
                if (entry != null && !entry.IsDirectory)
                {
                    return path;
                }
            }
#endif
            return null;
        }

        /// <summary>The file DashLaunch reads at the next start: a drive's, else the built-in one. Null with neither.</summary>
        public string ReadPath()
        {
            return ActivePath() ?? BuiltIn();
        }

        /// <summary>The drives a new launch.ini can be made on, the suggested one first: the drive the template's plugins
        /// are on, else the hard drive, where the store puts plugins.</summary>
        public List<string> NewDrives(LaunchIni template)
        {
            List<string> drives = files.AvailableDrives.Where(d => !d.ReadOnly && IniDrives.Contains(d.Name)).Select(d => d.Name).ToList();
            string suggested = PluginDrive(template);
            if (suggested == null || !drives.Contains(suggested))
            {
                suggested = "Hdd1";
            }
            if (drives.Remove(suggested))
            {
                drives.Insert(0, suggested);
            }
            return drives;
        }

        /// <summary>The drive of the first plugin a file names that's on a drive a launch.ini can go on; null when it
        /// names none there.</summary>
        public static string PluginDrive(LaunchIni ini)
        {
            for (int i = 1; ini != null && i <= PluginSlots; i++)
            {
                string tree = ToTree(ini.Get("plugin" + i));
                string drive = tree != null ? tree.TrimStart('/').Split('/')[0] : null;
                if (drive != null && IniDrives.Contains(drive))
                {
                    return drive;
                }
            }
            return null;
        }

        /// <summary>Makes a drive's launch.ini, as a copy of a template's lines (the built-in file's) or empty. Returns its
        /// path. A file that's there is never written over.</summary>
        public string Create(string drive, LaunchIni template)
        {
            string path = "/" + drive + "/" + FileName;
            if (!IniDrives.Contains(drive) || Stat(path) != null)
            {
                throw new IOException(Strings.Format("DashLaunch.Error.CantMake", path));
            }
            Save(path, template ?? new LaunchIni());
            return path;
        }

        private static List<DashLaunchOption> BuildOptions()
        {
            List<DashLaunchOption> all = new List<DashLaunchOption>();
            Action<string, string, DashLaunchKind> path = (key, group, kind) =>
                all.Add(new DashLaunchOption { Key = key, Group = group, Section = group == Plugins ? "Plugins" : "Paths", Kind = kind, Default = "" });
            Action<string, string, bool, string> flag = (key, group, standard, ask) =>
                all.Add(new DashLaunchOption
                {
                    Key = key, Group = group, Section = group == Configurator ? "Externals" : "Settings", Kind = DashLaunchKind.Switch,
                    Default = standard ? "true" : "false", AskBefore = ask,
                });
            Action<string, string, DashLaunchKind, string, long, long> number = (key, group, kind, standard, min, max) =>
                all.Add(new DashLaunchOption
                {
                    Key = key, Group = group, Section = group == Configurator ? "Externals" : "Settings", Kind = kind, Default = standard, Min = min, Max = max,
                });

            path("Default", Startup, DashLaunchKind.Program);
            path("Guide", Startup, DashLaunchKind.Program);
            path("Power", Startup, DashLaunchKind.Program);
            path("Configapp", Startup, DashLaunchKind.Program);
            path("Fakeanim", Startup, DashLaunchKind.Program);
            path("Dumpfile", Startup, DashLaunchKind.File);
            flag("remotenxe", Startup, false, null);
            foreach (string button in new[] { "BUT_A", "BUT_B", "BUT_X", "BUT_Y", "Start", "Back", "LBump", "LThumb", "RThumb" })
            {
                path(button, Buttons, DashLaunchKind.Program);
            }
            for (int i = 1; i <= PluginSlots; i++)
            {
                path("plugin" + i, Plugins, DashLaunchKind.Plugin);
            }

            flag("nxemini", Behaviour, true, null);
            flag("dvdexitdash", Behaviour, false, null);
            flag("xblaexitdash", Behaviour, false, null);
            flag("nosysexit", Behaviour, false, null);
            flag("nohud", Behaviour, false, "true");
            flag("noupdater", Behaviour, true, "false");
            flag("nohealth", Behaviour, true, null);
            flag("nooobe", Behaviour, true, null);
            flag("autoswap", Behaviour, false, null);
            flag("contpatch", Behaviour, false, null);
            flag("xblapatch", Behaviour, false, null);
            flag("licpatch", Behaviour, false, null);
            flag("regionspoof", Behaviour, false, null);
            number("region", Behaviour, DashLaunchKind.Hex, "0x7fff", 0, 0x7FFF);
            flag("autoshut", Behaviour, false, null);
            flag("autooff", Behaviour, false, null);
            flag("shuttemps", Behaviour, false, null);
            flag("devprof", Behaviour, false, null);
            flag("passlaunch", Behaviour, false, null);
            flag("fatalfreeze", Behaviour, false, null);
            flag("fatalreboot", Behaviour, false, null);
            flag("safereboot", Behaviour, true, null);
            flag("exchandler", Behaviour, true, null);
            flag("debugout", Behaviour, true, null);

            flag("liveblock", Network, true, "false");
            flag("livestrong", Network, true, null);
            flag("pingpatch", Network, false, null);
            flag("signnotice", Network, false, null);
            flag("xhttp", Network, true, null);
            flag("nonetstore", Network, true, null);
            flag("sockpatch", Network, false, null);
            flag("devlink", Network, false, null);
            flag("fakelive", Network, false, null);
            flag("autofake", Network, false, null);
            flag("autocont", Network, false, null);
            for (int i = 0; i < 10; i++)
            {
                number("autofake" + i, Network, DashLaunchKind.Hex, "0x00000000", 0, 0xFFFFFFFFL);
            }

            flag("hddalive", Timers, false, null);
            number("hddtimer", Timers, DashLaunchKind.Number, "210", 1, 86400);
            flag("tempbcast", Timers, false, null);
            number("temptime", Timers, DashLaunchKind.Number, "10", 1, 86400);
            number("tempport", Timers, DashLaunchKind.Number, "7030", 1, 65535);

            flag("ftpserv", Configurator, false, null);
            number("ftpport", Configurator, DashLaunchKind.Number, "21", 1, 65535);
            flag("updserv", Configurator, false, null);
            flag("calaunch", Configurator, false, null);
            flag("fahrenheit", Configurator, false, null);
            return all;
        }

        public static DashLaunchOption Option(string key)
        {
            return Options.FirstOrDefault(o => string.Equals(o.Key, key, StringComparison.OrdinalIgnoreCase));
        }

        // ---- DashLaunch itself ----

        // 0x197: NTSTATUS XexGetProcedureAddress(HANDLE module, DWORD ordinal, PVOID* address)
        [DllImport("xboxkrnl.exe", EntryPoint = "#407")]
        private static extern int XexGetProcedureAddress(uint module, uint ordinal, uint address);

        // 0x195: NTSTATUS XexGetModuleHandle(PCSTR name, PHANDLE)
        [DllImport("xboxkrnl.exe", EntryPoint = "#405")]
        private static extern int XexGetModuleHandle(uint name, uint handle);

        /// <summary>Whether DashLaunch is loaded on this console.</summary>
        public static bool Running
        {
            get
            {
#if SILVERDASH_PC
                return false;
#else
                try
                {
                    return Kernel.IsModuleLoaded(Module);
                }
                catch (Exception)
                {
                    return false;
                }
#endif
            }
        }

        /// <summary>What the running DashLaunch says of itself: its version, and which of its devices it read
        /// launch.ini from as the console started (0 to 2 the USB drives, 3 the hard drive, 4 to 7 the built-in memory
        /// units and the flash; 0xFF none, 0xFE one it was told to read). Null when it isn't running or doesn't say.</summary>
        public static unsafe RunningInfo ReadRunning()
        {
#if SILVERDASH_PC
            return null;
#else
            try
            {
                using (NativeBuffer name = new NativeBuffer(Encoding.ASCII.GetBytes(Module + "\0")))
                using (NativeBuffer handle = new NativeBuffer(4))
                using (NativeBuffer address = new NativeBuffer(4))
                {
                    // Its first export is its data (ldat): two DWORDs, two paths of 260 characters, then its version
                    // as four WORDs, four DWORDs and the device it read its file from.
                    if (XexGetModuleHandle(name.Address, handle.Address) < 0 || handle.U32(0) == 0 ||
                        XexGetProcedureAddress(handle.U32(0), 1, address.Address) < 0 || address.U32(0) == 0)
                    {
                        return null;
                    }
                    byte* data = (byte*)address.U32(0);
                    ushort* version = (ushort*)(data + 528);
                    RunningInfo info = new RunningInfo { Major = version[0], Minor = version[1], Revision = version[3], IniDevice = -1 };
                    // The device is in its data from 3.0 on; a number that's none of its devices isn't taken.
                    uint device = *(uint*)(data + 552);
                    if (info.Major >= 3 && (device < 8 || device == 0xFF || device == 0xFE))
                    {
                        info.IniDevice = (int)device;
                    }
                    return info;
                }
            }
            catch (Exception e)
            {
                Log.Write("DashLaunch: its data wasn't read: {0}", e.Message);
                return null;
            }
#endif
        }

        public sealed class RunningInfo
        {
            public int Major;
            public int Minor;
            public int Revision;
            public int IniDevice;

            public string Version
            {
                get { return Major + "." + Minor.ToString("00") + (Revision != 0 ? " (" + Revision + ")" : ""); }
            }

            /// <summary>The file tree's drive DashLaunch read its file from; null when it read none, or one on a
            /// device the tree doesn't have.</summary>
            public string IniDrive
            {
                get { return IniDevice >= 0 && IniDevice < IniDrives.Length ? IniDrives[IniDevice] : null; }
            }

            /// <summary>Whether it read its file from a built-in memory unit or the flash, which Silverdash can't edit.</summary>
            public bool IniOutOfReach
            {
                get { return IniDevice >= IniDrives.Length && IniDevice < 8; }
            }
        }

        // ---- The file ----

        /// <summary>The launch.ini files on the drives, in the order DashLaunch looks: it reads the first.</summary>
        public List<string> Found()
        {
            List<string> found = new List<string>();
            HashSet<string> there = new HashSet<string>(files.AvailableDrives.Select(d => d.Name), StringComparer.OrdinalIgnoreCase);
            foreach (string drive in IniDrives.Where(there.Contains))
            {
                string path = "/" + drive + "/" + FileName;
                Recover(path);
                FileEntry entry = Stat(path);
                if (entry != null && !entry.IsDirectory)
                {
                    found.Add(path);
                }
            }
            return found;
        }

        /// <summary>The file DashLaunch reads at the next start: the first found. Null when the drives have none.</summary>
        public string ActivePath()
        {
            return Found().FirstOrDefault();
        }


        public LaunchIni Load(string path)
        {
            byte[] bytes = files.ReadAllBytes(path);
            if (!LaunchIni.Readable(bytes))
            {
                throw new IOException(Strings.Format("DashLaunch.Error.NotText", path));
            }
            return LaunchIni.Parse(bytes);
        }

        /// <summary>Held from a file's reading to its writing, so two changes (the settings page's, the store's on its
        /// worker thread, the debug server's) never share the file being written or lose one another's.</summary>
        public static readonly object Gate = new object();

        /// <summary>Writes the file: to a new one beside it, read back, then put in its place, with the one before
        /// kept as launch.ini.bak, and the first one ever replaced as launch.ini.original.</summary>
        public void Save(string path, LaunchIni ini)
        {
            if (IsBuiltIn(path))
            {
                throw new IOException(Strings.Format("DashLaunch.Error.BuiltIn", path));
            }
            lock (Gate)
            {
                byte[] bytes = ini.ToBytes();
                string fresh = path + NewSuffix, backup = path + BackupSuffix;
                // What an unfinished write left is put right first: its new file isn't deleted from under it.
                Recover(path);
                DeleteIfThere(fresh);
                using (Stream output = files.CreateStream(fresh))
                {
                    output.Write(bytes, 0, bytes.Length);
                }
                byte[] written = files.ReadAllBytes(fresh);
                if (written.Length != bytes.Length || !written.SequenceEqual(bytes))
                {
                    DeleteIfThere(fresh);
                    throw new IOException(Strings.Format("DashLaunch.Error.NotWhole", path));
                }
                bool had = Stat(path) != null;
                if (had)
                {
                    KeepOriginal(path);
#if !SILVERDASH_PC
                    // In one step where the drive takes it (the hard drive does, checked 2026-12-24): the file
                    // before is copied to .bak and the new one renamed over it, so there is never a moment without
                    // a launch.ini. Where that's refused, the two renames below.
                    try
                    {
                        byte[] before = files.ReadAllBytes(path);
                        DeleteIfThere(backup);
                        using (Stream output = files.CreateStream(backup))
                        {
                            output.Write(before, 0, before.Length);
                        }
                        files.Rename(fresh, path, true);
                        Log.Write("DashLaunch: {0} written, {1} bytes", path, bytes.Length);
                        return;
                    }
                    catch (Exception e)
                    {
                        Log.Write("DashLaunch: {0} not replaced in one step ({1}); in two", path, e.Message);
                        if (Stat(path) == null || Stat(fresh) == null)
                        {
                            throw;
                        }
                    }
#endif
                    DeleteIfThere(backup);
                    files.Rename(path, backup);
                }
                try
                {
                    files.Rename(fresh, path);
                }
                catch (Exception)
                {
                    // The drive has no launch.ini at this point: the one before goes back. If that fails too, both
                    // files stay beside where it was, and Recover puts the new one in at the next look.
                    if (had)
                    {
                        try
                        {
                            files.Rename(backup, path);
                            DeleteIfThere(fresh);
                        }
                        catch (Exception e)
                        {
                            Log.Write("DashLaunch: {0} not put back after a failed write: {1}", path, e.Message);
                        }
                    }
                    throw;
                }
                Log.Write("DashLaunch: {0} written, {1} bytes", path, bytes.Length);
            }
        }

        // The file as it was before Silverdash360 first changed it, kept once and never written again: the .bak is
        // only one step back, and one install can take several steps.
        private void KeepOriginal(string path)
        {
            string original = path + OriginalSuffix;
            try
            {
                if (Stat(original) == null)
                {
                    byte[] bytes = files.ReadAllBytes(path);
                    using (Stream output = files.CreateStream(original))
                    {
                        output.Write(bytes, 0, bytes.Length);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write("DashLaunch: {0} not kept: {1}", original, e.Message);
            }
        }

        /// <summary>Puts right what a write that was cut short left, on every drive DashLaunch looks at: called as
        /// Silverdash360 starts, so it doesn't wait for the settings page to be opened.</summary>
        public void RecoverAll()
        {
            lock (Gate)
            {
                HashSet<string> there = new HashSet<string>(files.AvailableDrives.Select(d => d.Name), StringComparer.OrdinalIgnoreCase);
                foreach (string drive in IniDrives.Where(there.Contains))
                {
                    Recover("/" + drive + "/" + FileName);
                }
            }
        }

        // A write stopped between its two renames leaves no launch.ini, and the new one beside where it was.
        private void Recover(string path)
        {
            // Under the gate: a write that's between its two renames on another thread looks the same.
            lock (Gate)
            {
                if (Stat(path) == null && Stat(path + NewSuffix) != null && Stat(path + BackupSuffix) != null)
                {
                    try
                    {
                        files.Rename(path + NewSuffix, path);
                        Log.Write("DashLaunch: {0} put in place from an unfinished write", path);
                    }
                    catch (Exception e)
                    {
                        Log.Write("DashLaunch: {0} not put in place: {1}", path, e.Message);
                    }
                }
            }
        }

        /// <summary>An option's value as the file has it, or DashLaunch's own when the file doesn't say.</summary>
        public static string ValueOf(LaunchIni ini, DashLaunchOption option)
        {
            string value = ini != null ? ini.Get(option.Key) : null;
            if (option.Kind == DashLaunchKind.Switch)
            {
                // As DashLaunch: what starts with true or false, in any case; anything else is its own.
                if (value != null && value.StartsWith("true", StringComparison.OrdinalIgnoreCase))
                {
                    return "true";
                }
                if (value != null && value.StartsWith("false", StringComparison.OrdinalIgnoreCase))
                {
                    return "false";
                }
                return option.Default;
            }
            if (option.Kind == DashLaunchKind.Number || option.Kind == DashLaunchKind.Hex)
            {
                return string.IsNullOrEmpty(value) ? option.Default : value;
            }
            return value ?? "";
        }

        /// <summary>Loads the file, sets one option and writes it.</summary>
        public void Set(string path, DashLaunchOption option, string value)
        {
            lock (Gate)
            {
                LaunchIni ini = Load(path);
                ini.Set(option.Key, value, option.Section);
                Save(path, ini);
            }
        }

        /// <summary>What typed text is as a number option's value; null when it isn't one it takes.</summary>
        public static string NumberValue(DashLaunchOption option, string typed)
        {
            string text = (typed ?? "").Trim();
            long number;
            bool hex = text.StartsWith("0x", StringComparison.OrdinalIgnoreCase);
            if (hex || option.Kind == DashLaunchKind.Hex)
            {
                string digits = hex ? text.Substring(2) : text;
                if (digits.Length == 0 || digits.Length > 8 ||
                    !long.TryParse(digits, System.Globalization.NumberStyles.AllowHexSpecifier, System.Globalization.CultureInfo.InvariantCulture, out number))
                {
                    return null;
                }
            }
            else if (!long.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out number))
            {
                return null;
            }
            if (number < option.Min || number > option.Max)
            {
                return null;
            }
            if (option.Kind == DashLaunchKind.Hex)
            {
                return "0x" + number.ToString(option.Max > 0xFFFF ? "x8" : "x4");
            }
            return number.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        // ---- Paths ----

        /// <summary>A file tree path (/Hdd1/Apps/X/default.xex) as DashLaunch writes it (Hdd:\Apps\X\default.xex); null
        /// when it's on a drive DashLaunch has no sure name for, or has a character DashLaunch doesn't take.</summary>
        public static string ToDashLaunch(string treePath)
        {
            string[] parts = (treePath ?? "").TrimStart('/').Split(new[] { '/' }, 2);
            if (parts.Length < 2 || parts[1].Length == 0)
            {
                return null;
            }
            foreach (KeyValuePair<string, string> device in DeviceNames)
            {
                if (string.Equals(device.Key, parts[0], StringComparison.OrdinalIgnoreCase))
                {
                    string path = device.Value + "\\" + parts[1].Replace('/', '\\');
                    return LaunchIni.ValidValue(path) ? path : null;
                }
            }
            return null;
        }

        /// <summary>A path of DashLaunch's as one in the file tree; null for one on a device the tree doesn't have.</summary>
        public static string ToTree(string dashLaunchPath)
        {
            string path = dashLaunchPath ?? "";
            foreach (KeyValuePair<string, string> device in DeviceNames)
            {
                if (path.StartsWith(device.Value + "\\", StringComparison.OrdinalIgnoreCase))
                {
                    return "/" + device.Key + "/" + path.Substring(device.Value.Length + 1).Replace('\\', '/');
                }
            }
            return null;
        }

        // ---- Plugins ----

        /// <summary>The slot (1 to 5) a plugin's file is in, 0 when it's in none.</summary>
        public static int SlotOf(LaunchIni ini, string dashLaunchPath)
        {
            for (int i = 1; i <= PluginSlots; i++)
            {
                if (string.Equals(ini.Get("plugin" + i), dashLaunchPath, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return 0;
        }

        /// <summary>The slot that names a file in a folder (as DashLaunch writes it, "Hdd:\\DashLaunch\\Name"), 0 when
        /// none does: a plugin's slot is known by its folder, as its file can change name between versions.</summary>
        public static int SlotIn(LaunchIni ini, string dashLaunchFolder)
        {
            string under = dashLaunchFolder.TrimEnd('\\') + "\\";
            for (int i = 1; i <= PluginSlots; i++)
            {
                string value = ini.Get("plugin" + i);
                if (value != null && value.StartsWith(under, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return 0;
        }

        /// <summary>The first slot with nothing in it, 0 when all five are taken.</summary>
        public static int FreeSlot(LaunchIni ini)
        {
            for (int i = 1; i <= PluginSlots; i++)
            {
                if (string.IsNullOrEmpty(ini.Get("plugin" + i)))
                {
                    return i;
                }
            }
            return 0;
        }

        /// <summary>Puts a plugin's file in a slot: the one it's in already, else the first free. Returns the slot,
        /// 0 when there is no launch.ini to write or no slot free; nothing another plugin has is changed.</summary>
        public int AddPlugin(string dashLaunchPath)
        {
            string written;
            return AddPlugin(dashLaunchPath, true, out written);
        }

        /// <summary>Points the slot a plugin has at its file as it's now named, and takes no new one: what an update
        /// does, so a plugin the player took out of launch.ini stays out. Returns the slot, 0 when it has none.</summary>
        public int KeepPlugin(string dashLaunchPath, out string ini)
        {
            return AddPlugin(dashLaunchPath, false, out ini);
        }

        /// <summary>As AddPlugin; ini gets the launch.ini that names it (the first DashLaunch finds, which is a USB
        /// drive's while one with a file is connected).</summary>
        public int AddPlugin(string dashLaunchPath, bool takeFree, out string ini)
        {
            lock (Gate)
            {
                ini = null;
                string path = ActivePath();
                if (path == null)
                {
                    return 0;
                }
                LaunchIni read = Load(path);
                int slot = SlotOf(read, dashLaunchPath);
                if (slot != 0)
                {
                    ini = path;
                    return slot;
                }
                // The slot an earlier version of it has, under another file name, is its own to point anew.
                int cut = dashLaunchPath.LastIndexOf('\\');
                slot = cut > 0 ? SlotIn(read, dashLaunchPath.Substring(0, cut)) : 0;
                if (slot == 0 && takeFree)
                {
                    slot = FreeSlot(read);
                }
                if (slot == 0)
                {
                    return 0;
                }
                read.Set("plugin" + slot, dashLaunchPath, "Plugins");
                Save(path, read);
                ini = path;
                return slot;
            }
        }

        /// <summary>Empties the slot a plugin's file is in, in every launch.ini that names it. Returns whether one did.</summary>
        public bool RemovePlugin(string dashLaunchPath)
        {
            lock (Gate)
            {
                bool removed = false;
                foreach (string path in Found())
                {
                    LaunchIni ini = Load(path);
                    int slot = SlotOf(ini, dashLaunchPath);
                    if (slot != 0)
                    {
                        ini.Set("plugin" + slot, "", "Plugins");
                        Save(path, ini);
                        removed = true;
                    }
                }
                return removed;
            }
        }

        /// <summary>Empties every slot that names a file in a folder, in every launch.ini. Returns whether one did.</summary>
        public bool RemovePluginsIn(string dashLaunchFolder)
        {
            lock (Gate)
            {
                bool removed = false;
                foreach (string path in Found())
                {
                    LaunchIni ini = Load(path);
                    bool changed = false;
                    for (int slot = SlotIn(ini, dashLaunchFolder); slot != 0; slot = SlotIn(ini, dashLaunchFolder))
                    {
                        ini.Set("plugin" + slot, "", "Plugins");
                        changed = true;
                    }
                    if (changed)
                    {
                        Save(path, ini);
                        removed = true;
                    }
                }
                return removed;
            }
        }

        private FileEntry Stat(string path)
        {
            try
            {
                return files.Stat(path);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void DeleteIfThere(string path)
        {
            if (Stat(path) != null)
            {
                files.Delete(path, false);
            }
        }
    }
}
