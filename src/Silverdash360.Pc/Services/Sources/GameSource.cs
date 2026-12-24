using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Silverdash360.Services.Sources
{
    /// <summary>What the sources share: a launcher as an app, and the programs Windows lists as installed.</summary>
    public abstract class GameSource : IGameSource
    {
        public abstract string Id { get; }
        public abstract string Name { get; }
        public abstract char Prefix { get; }
        public abstract List<PcGame> Games(PcEnvironment pc);

        /// <summary>The launcher's program, or null when it isn't installed.</summary>
        protected abstract string LauncherProgram(PcEnvironment pc);

        /// <summary>What the launcher is listed as among the apps.</summary>
        protected virtual string LauncherName { get { return Name; } }

        public virtual bool IsInstalled(PcEnvironment pc)
        {
            return LauncherProgram(pc) != null;
        }

        public virtual List<PcGame> Launchers(PcEnvironment pc)
        {
            string program = LauncherProgram(pc);
            List<PcGame> launchers = new List<PcGame>();
            if (program != null)
            {
                launchers.Add(new PcGame { Source = Id, Id = "launcher", Name = LauncherName, IsApp = true, Folder = Path.GetDirectoryName(program) }
                    .Program(program, null, Path.GetDirectoryName(program)));
            }
            return launchers;
        }

        /// <summary>
        /// Changes when something is installed or removed. Asked each time the window is back in front, so it reads
        /// names of registry keys and no more: here the programs Windows lists as installed, which is where the
        /// sources without a list of their own find their games.
        /// </summary>
        public virtual string Stamp(PcEnvironment pc)
        {
            return KeysStamp(pc, PcEnvironment.UninstallKeys);
        }

        /// <summary>The names of the keys under some registry keys, as a stamp.</summary>
        protected static string KeysStamp(PcEnvironment pc, params string[] keys)
        {
            return string.Join("|", keys.SelectMany(k => pc.RegistryKeys(k).OrderBy(n => n, StringComparer.OrdinalIgnoreCase)).ToArray());
        }

        /// <summary>A program in a folder, when both are there; else null.</summary>
        protected static string ProgramIn(string folder, params string[] names)
        {
            if (string.IsNullOrWhiteSpace(folder))
            {
                return null;
            }
            foreach (string name in names)
            {
                string program = Path.Combine(folder.Trim('"'), name);
                if (File.Exists(program))
                {
                    return program;
                }
            }
            return null;
        }

        /// <summary>An installed program as Windows lists it for uninstalling.</summary>
        protected sealed class Installed
        {
            public string Key;
            public string Name;
            public string Folder;
            public string Uninstall;
        }

        private static readonly object installedLock = new object();
        private static PcEnvironment installedFor;
        private static long installedAt;
        private static List<Installed> installed;

        /// <summary>
        /// The programs Windows lists as installed, for everyone and for this user. Kept for a few seconds, as
        /// several sources ask in one scan.
        /// </summary>
        protected static List<Installed> InstalledPrograms(PcEnvironment pc)
        {
            lock (installedLock)
            {
                if (installed != null && installedFor == pc && Environment.TickCount64 - installedAt < 5000)
                {
                    return installed;
                }
            }
            List<Installed> programs = new List<Installed>();
            foreach (string uninstall in PcEnvironment.UninstallKeys)
            {
                foreach (string key in pc.RegistryKeys(uninstall))
                {
                    Dictionary<string, string> values = pc.RegistryValues(uninstall + "\\" + key);
                    string name, folder, command;
                    if (values.TryGetValue("DisplayName", out name) && !string.IsNullOrWhiteSpace(name))
                    {
                        values.TryGetValue("InstallLocation", out folder);
                        values.TryGetValue("UninstallString", out command);
                        programs.Add(new Installed
                        {
                            Key = key,
                            Name = name.Trim(),
                            Folder = (folder ?? "").Trim().Trim('"').TrimEnd('\\'),
                            Uninstall = command ?? "",
                        });
                    }
                }
            }
            lock (installedLock)
            {
                installed = programs;
                installedFor = pc;
                installedAt = Environment.TickCount64;
            }
            return programs;
        }

        private static readonly Regex NotTheGame = new Regex(
            "unins|crash|setup|redist|helper|dxweb|report|cleanup|touchup|activation|overlay|updater", RegexOptions.IgnoreCase);

        /// <summary>
        /// The program a game starts with when its records don't say: the one named after its folder, else its
        /// largest, up to two folders in; null for none. Uninstallers, crash reporters and the like don't count.
        /// </summary>
        public static string MainProgram(string folder)
        {
            try
            {
                if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
                {
                    return null;
                }
                List<FileInfo> programs = new List<FileInfo>();
                Collect(new DirectoryInfo(folder), 2, programs);
                programs = programs.Where(p => !NotTheGame.IsMatch(p.Name)).ToList();
                string named = PcGame.NameKey(Path.GetFileName(folder.TrimEnd('\\', '/')));
                FileInfo best = programs.FirstOrDefault(p => PcGame.NameKey(Path.GetFileNameWithoutExtension(p.Name)) == named) ??
                                programs.OrderByDescending(p => p.Length).ThenBy(p => p.FullName, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
                return best != null ? best.FullName : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static void Collect(DirectoryInfo folder, int deeper, List<FileInfo> programs)
        {
            programs.AddRange(folder.EnumerateFiles("*.exe"));
            if (deeper <= 0)
            {
                return;
            }
            foreach (DirectoryInfo inside in folder.EnumerateDirectories())
            {
                if (inside.Name.StartsWith(".", StringComparison.Ordinal) || inside.Name.StartsWith("_", StringComparison.Ordinal))
                {
                    continue;
                }
                try
                {
                    Collect(inside, deeper - 1, programs);
                }
                catch (Exception)
                {
                    // A folder this user can't open.
                }
            }
        }
    }
}
