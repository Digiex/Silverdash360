using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services.Files;

namespace Silverdash360.Services
{
    /// <summary>
    /// A PC's games and apps: Steam's installed games (SteamLibrary), and the
    /// programs and shortcuts (.exe and .lnk) added to Games or Apps from the
    /// file browser, each on its own or as a folder to scan. The console's
    /// class of this name looks for its executables instead.
    /// </summary>
    public sealed class ExecutableScanner
    {
        // The executables added from the file browser: a line each, the
        // collection, a tab and the path; and the folders picked to scan.
        private const string AddedFile = "added-executables.txt";
        private const string ScanFoldersFile = "scan-folders.txt";

        private const string SteamDrive = "Steam";
        private const string SteamRun = "steam://rungameid/";

        private readonly XboxFileSystem files;
        private readonly CustomArt custom;

        public ExecutableScanner(XboxFileSystem files)
        {
            this.files = files;
            custom = new CustomArt(files);
        }

        /// <summary>Whether a file is one that can be started and added: a program or a shortcut.</summary>
        public static bool IsProgram(string name)
        {
            return name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Steam's app ID of one of its games; 0 for anything else.</summary>
        public static uint SteamIdOf(ExecutableItem item)
        {
            uint id;
            return item.DevicePath != null && item.DevicePath.StartsWith(SteamRun, StringComparison.Ordinal) &&
                   uint.TryParse(item.DevicePath.Substring(SteamRun.Length), out id) ? id : 0;
        }

        public List<ExecutableItem> Scan(IDictionary<string, ExecutableItem> known, Action pace)
        {
            List<ExecutableItem> found = new List<ExecutableItem>();
            try
            {
                found.AddRange(SteamLibrary.Games().Select(OfSteam));
            }
            catch (Exception e)
            {
                Log.Write("Steam's games can't be read: {0}", e.Message);
            }
            Log.Write("Library: {0} Steam games", found.Count);
            HashSet<string> listed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            // What was added itself before what a folder has, so that it's in the collection picked for it.
            foreach (KeyValuePair<string, string> added in Added())
            {
                AddFile(added.Key, added.Value, listed, found);
            }
            foreach (KeyValuePair<string, string> folder in ScanFolders())
            {
                foreach (string path in Programs(folder.Key))
                {
                    AddFile(path, folder.Value, listed, found);
                }
            }
            return found;
        }

        private static ExecutableItem OfSteam(SteamLibrary.Game game)
        {
            string id = game.AppId.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return new ExecutableItem
            {
                Path = "/" + SteamDrive + "/" + id + "/" + id,
                DevicePath = SteamRun + id,
                DeviceFolder = game.Folder,
                Name = game.Name,
                // Its pictures come from Steam's folder (PcArt).
                InFolder = true,
                Collection = "Games",
                Drive = SteamDrive,
                Location = SteamDrive,
                TitleId = PcTitles.OfSteam(game.AppId),
                Size = game.Size,
                Modified = game.Updated,
            };
        }

        private void AddFile(string path, string collection, HashSet<string> listed, List<ExecutableItem> found)
        {
            FileEntry file;
            try
            {
                file = files.Stat(path);
            }
            catch (Exception)
            {
                // On a drive that isn't there now.
                return;
            }
            if (file == null || file.IsDirectory || !listed.Add(path))
            {
                return;
            }
            string folder = path.Substring(0, path.LastIndexOf('/'));
            ExecutableItem item = new ExecutableItem
            {
                Path = path,
                DevicePath = files.DevicePath(path),
                DeviceFolder = files.DevicePath(folder),
                // As Explorer has it: a program's version information often names what it was made with.
                Name = Path.GetFileNameWithoutExtension(files.DevicePath(path)),
                InFolder = true,
                Collection = collection,
                Drive = path.TrimStart('/').Split('/')[0],
                Location = LocationOf(folder),
                TitleId = PcTitles.OfFile(path),
                Size = file.Size,
                Modified = file.Modified,
            };
            string art = CustomArt.FolderOf(item);
            TitleDetails details = art != null && files.Stat(art) != null ? custom.Details(art) : null;
            item.CustomName = details != null && details.Name.Length > 0 ? details.Name : null;
            found.Add(item);
        }

        // What a folder picked to scan has: the programs and shortcuts in it, and for each folder in it the program named
        // after the folder, or its only one.
        private List<string> Programs(string folder)
        {
            List<string> found = new List<string>();
            try
            {
                foreach (FileEntry entry in files.List(folder))
                {
                    string path = folder.TrimEnd('/') + "/" + entry.Name;
                    if (!entry.IsDirectory)
                    {
                        if (IsProgram(entry.Name))
                        {
                            found.Add(path);
                        }
                        continue;
                    }
                    try
                    {
                        List<FileEntry> programs = files.List(path).Where(
                            e => !e.IsDirectory && e.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)).ToList();
                        FileEntry program = programs.FirstOrDefault(e => string.Equals(e.Name, entry.Name + ".exe", StringComparison.OrdinalIgnoreCase)) ??
                                            (programs.Count == 1 ? programs[0] : null);
                        if (program != null)
                        {
                            found.Add(path + "/" + program.Name);
                        }
                    }
                    catch (Exception)
                    {
                        // A folder this user can't open.
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write("Couldn't scan {0}: {1}", folder, e.Message);
            }
            return found;
        }

        /// <summary>A folder for showing, as Windows writes it.</summary>
        public static string LocationOf(string folder)
        {
            string path = folder.TrimStart('/').Replace('/', '\\');
            return path.Length == 2 ? path + "\\" : path;
        }

        /// <summary>The executables added from the file browser, and the collection (Apps or Games) each is listed in.</summary>
        public static List<KeyValuePair<string, string>> Added()
        {
            return ReadList(AddedFile);
        }

        /// <summary>The collection an executable was added to, or null when it wasn't.</summary>
        public static string AddedTo(string path)
        {
            return CollectionOf(Added(), path);
        }

        /// <summary>Adds an executable to Apps or Games, or with a null collection takes it out.</summary>
        public static void SetAdded(string path, string collection)
        {
            WriteList(AddedFile, path, collection);
        }

        /// <summary>The folders picked to scan, and the collection (Apps or Games) each one's titles are listed in.</summary>
        public static List<KeyValuePair<string, string>> ScanFolders()
        {
            return ReadList(ScanFoldersFile);
        }

        /// <summary>The collection a folder is scanned for, or null when it isn't.</summary>
        public static string ScannedFor(string folder)
        {
            return CollectionOf(ScanFolders(), folder);
        }

        /// <summary>Scans a folder for Apps or Games, or with a null collection stops scanning it.</summary>
        public static void SetScanFolder(string folder, string collection)
        {
            WriteList(ScanFoldersFile, folder, collection);
        }

        private static List<KeyValuePair<string, string>> ReadList(string fileName)
        {
            List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
            foreach (string line in (AppStorage.ReadText(fileName) ?? "").Split('\n'))
            {
                int tab = line.IndexOf('\t');
                if (tab > 0)
                {
                    list.Add(new KeyValuePair<string, string>(line.Substring(tab + 1).Trim(), line.Substring(0, tab)));
                }
            }
            return list;
        }

        private static string CollectionOf(List<KeyValuePair<string, string>> list, string path)
        {
            return list.Where(a => string.Equals(a.Key, path, StringComparison.OrdinalIgnoreCase)).Select(a => a.Value).FirstOrDefault();
        }

        private static void WriteList(string fileName, string path, string collection)
        {
            List<KeyValuePair<string, string>> list = ReadList(fileName).Where(
                a => !string.Equals(a.Key, path, StringComparison.OrdinalIgnoreCase)).ToList();
            if (collection != null)
            {
                list.Add(new KeyValuePair<string, string>(path, collection));
            }
            AppStorage.WriteText(fileName, string.Join("\n", list.Select(a => a.Value + "\t" + a.Key).ToArray()));
        }
    }
}
