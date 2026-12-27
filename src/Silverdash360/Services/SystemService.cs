using System;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Native;
using Silverdash360.Services.Files;
using Silverlight360;

namespace Silverdash360.Services
{
    /// <summary>Starting titles, and what the dashboard shows about the console.</summary>
    public sealed class SystemService
    {
        private const string DefaultExecutable = "default.xex";
        // An original Xbox game's package starts from its default.xbe, which
        // xam runs in the console's emulator, Compatibility\xbox.xex.
        private const string OriginalXboxExecutable = "default.xbe";

        /// <summary>
        /// Starts another title, or this one again, by a call that returns only when it can't: the settings are saved and
        /// the plugins stopped first, and the plugins started again if it does return.
        /// </summary>
        public static void Leave(Action launch)
        {
            Settings.SaveNow();
            Plugins.PluginRegistry.StopAll();
            launch();
            Log.Write("The title wasn't started");
            Plugins.PluginRegistry.StartStopped();
        }

        /// <summary>
        /// Starts the title in a package, the way the console's dashboard does.
        /// Returns only when it fails; the title replaces the dashboard.
        /// </summary>
        public string Launch(ContentItem item)
        {
            if (TestLibrary.IsTest(item))
            {
                return Strings.Format("System.Launch.TestLibrary", item.DisplayName);
            }
            if (item.IsPartial)
            {
                return Strings.Get("System.Launch.Partial");
            }
            if (item.IsCorrupt)
            {
                return Strings.Get("System.Launch.Corrupt");
            }
            Log.Write("Launching {0}", item);
            using (NativeBuffer record = new NativeBuffer(item.Record))
            {
                string executable = item.Type == ContentType.XboxOriginalGame ? OriginalXboxExecutable : DefaultExecutable;
                uint result = 0;
                Leave(() => result = Xam.XamContentLaunchImageInternalEx(record.Address, executable, 0));
                Log.Write("Launch returned {0}", result);
                return result == Xam.ErrorSuccess ? null : Strings.Format("System.Launch.Error", result);
            }
        }

        /// <summary>
        /// Starts an executable from a drive's Apps or Games folder, with its
        /// folder as the title's D: drive. Returns only when it fails.
        /// </summary>
        public string Launch(ExecutableItem executable)
        {
            if (executable == Library.XboxDashboard)
            {
                ExitToDashboard();
                return Strings.Get("System.Launch.Dashboard");
            }
            Log.Write("Launching {0}", executable.DevicePath);
            Leave(() => Xam.XamLoaderLaunchTitleEx(executable.DevicePath, executable.DeviceFolder, null, 0));
            return Strings.Format("System.Launch.Failed", executable.Name);
        }

        /// <summary>Starts Silverdash360 again from its folder, as a new run; returns only when it can't.</summary>
        public static void RestartDashboard()
        {
            string device = AppFolder.DevicePath();
            if (device == null)
            {
                Log.Write("Where the dashboard runs from is unknown, so it isn't started again");
                return;
            }
            Leave(() =>
            {
                // Let the log line and the screen out first.
                System.Threading.Thread.Sleep(300);
                Xam.XamLoaderLaunchTitleEx(device + @"\default.xex", device, null, 0);
            });
        }

        // How xam starts its system apps: their folder linked as XSYSLAUNCH:
        // and that given as the D: drive (xam 17559, 0x816EFED0).
        private const string SystemLaunchLink = @"\System??\XSYSLAUNCH:";
        private const string SystemLaunchDrive = @"XSYSLAUNCH:\";

        /// <summary>
        /// Starts the console's own dashboard, from the flash, even where
        /// Silverdash360 is the default. Leaving for the default dashboard
        /// starts Silverdash360 again then, and DashLaunch (3.x) swaps any
        /// start of dash.xex for its Default item too, unless the right
        /// bumper is held or it's a system launch as xam makes one: its D:
        /// drive XSYSLAUNCH:\ (launch.xex's XamLoaderLaunchTitleEx hook,
        /// 0x91F091F0). So it's started as one.
        /// </summary>
        public void ExitToDashboard()
        {
            ExecutableItem dash = Library.XboxDashboard;
            Log.Write("Returning to the console's dashboard, {0}", dash.DevicePath);
            Leave(() => LaunchDashboard(dash));
        }

        private static void LaunchDashboard(ExecutableItem dash)
        {
            using (ObjectName link = new ObjectName(SystemLaunchLink))
            using (ObjectName folder = new ObjectName(dash.DeviceFolder))
            {
                // One left by an earlier start would point elsewhere.
                Kernel.ObDeleteSymbolicLink(link.String);
                int status = Kernel.ObCreateSymbolicLink(link.String, folder.String);
                if (status < 0)
                {
                    Log.Write("Couldn't link {0} to {1}: {2:X8}", SystemLaunchLink, dash.DeviceFolder, status);
                    Xam.XamLoaderLaunchTitleEx(dash.DevicePath, dash.DeviceFolder, null, 0);
                    return;
                }
            }
            Xam.XamLoaderLaunchTitleEx(dash.DevicePath, SystemLaunchDrive, null, 0);
        }

        public string SystemVersion
        {
            get
            {
                uint v = Xam.XamGetSystemVersion();
                return string.Format("{0}.{1}.{2}.{3}", v >> 28, (v >> 24) & 0xF, (v >> 8) & 0xFFFF, v & 0xFF);
            }
        }

        public string CurrentTitleId
        {
            get { return Xam.XamGetCurrentTitleId().ToString("X8"); }
        }

        public string Language
        {
            get
            {
                string[] names = { "", "English", "Japanese", "German", "French", "Spanish", "Italian", "Korean",
                                   "Traditional Chinese", "Portuguese", "Simplified Chinese", "Polish", "Russian",
                                   "Swedish", "Turkish", "Norwegian", "Dutch", "Simplified Chinese" };
                uint language = Xam.XamGetLanguage();
                return language < names.Length ? names[language] : "Language " + language;
            }
        }

        public DateTime ConsoleTime
        {
            get
            {
                return FileTimes.Local((ulong)DateTime.UtcNow.ToFileTimeUtc()) ?? DateTime.Now;
            }
        }

        public static string FormatSize(long bytes)
        {
            if (bytes <= 0)
            {
                return "";
            }
            const int units = 5;
            double value = bytes;
            int unit = 0;
            while (value >= 1024 && unit < units - 1)
            {
                value /= 1024;
                unit++;
            }
            // Each unit's string is a format, such as "{0} GB", given the number as written.
            string number = value.ToString(unit == 0 || value >= 100 ? "0" : "0.0");
            switch (unit)
            {
                case 0: return Strings.Format("System.Size.Bytes", number);
                case 1: return Strings.Format("System.Size.KB", number);
                case 2: return Strings.Format("System.Size.MB", number);
                case 3: return Strings.Format("System.Size.GB", number);
                default: return Strings.Format("System.Size.TB", number);
            }
        }
    }
}
