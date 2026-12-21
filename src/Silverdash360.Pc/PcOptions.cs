using System;
using System.IO;

namespace Silverdash360
{
    /// <summary>What the PC version was started with (docs/pc.md, "Command line").</summary>
    public static class PcOptions
    {
        /// <summary>Where settings, the log and the saved library are: --data, else %LOCALAPPDATA%\Silverdash360.</summary>
        public static string DataFolder { get; private set; }

        /// <summary>--steam: Steam's folder, in place of the one in the registry.</summary>
        public static string SteamFolder { get; private set; }

        /// <summary>--dry-run: what would be started is only logged.</summary>
        public static bool DryRun { get; private set; }

        /// <summary>--debug-server: the debug server, for tests, reachable from this PC only.</summary>
        public static bool DebugServer { get; private set; }

        /// <summary>--windowed: a window for this run, whatever the setting is.</summary>
        public static bool Windowed { get; private set; }

        /// <summary>--restarted: the run before is ending, and is waited for.</summary>
        public static bool Restarted { get; private set; }

        /// <summary>The arguments, for starting again.</summary>
        public static string[] Arguments { get; private set; }

        public static void Read(string[] args)
        {
            Arguments = Array.FindAll(args, a => a != "--restarted");
            for (int i = 0; i < args.Length; i++)
            {
                string next = i + 1 < args.Length ? args[i + 1] : null;
                switch (args[i])
                {
                    case "--data": DataFolder = next; i++; break;
                    case "--steam": SteamFolder = next; i++; break;
                    case "--dry-run": DryRun = true; break;
                    case "--debug-server": DebugServer = true; break;
                    case "--windowed": Windowed = true; break;
                    case "--restarted": Restarted = true; break;
                }
            }
            DataFolder = Path.GetFullPath(string.IsNullOrEmpty(DataFolder)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Silverdash360")
                : DataFolder).TrimEnd('\\');
            Directory.CreateDirectory(DataFolder);
        }
    }
}
