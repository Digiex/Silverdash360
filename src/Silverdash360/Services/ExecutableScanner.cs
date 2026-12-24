using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Native;
using Silverdash360.Services.Files;
using Silverlight360;

namespace Silverdash360.Services
{
    /// <summary>
    /// Finds titles kept as plain executables rather than packages: a
    /// default.xex in each folder of a drive's Apps and Games folders, and
    /// .xex files directly in Apps. A folder of Apps without a default.xex
    /// is an app that starts from another, as Aurora starts from Aurora.xex:
    /// the .xex named after the folder, or its only one. A folder with a
    /// default.xbe and no default.xex is an original Xbox game, which the
    /// console starts in its emulator; its title ID and name are in the
    /// XBE's certificate. Folders picked in
    /// the file browser to scan, such as Games\360, are looked in as Apps
    /// and Games are, for the collection picked; executables added there
    /// are listed wherever they are. An executable is listed once, from the
    /// first of these that finds it. The title ID comes from the XEX header.
    /// </summary>
    public sealed class ExecutableScanner
    {
        private const string DefaultExecutable = "default.xex";
        private const string OriginalXboxExecutable = "default.xbe";
        private const uint XbeMagic = 0x48454258; // "XBEH", little-endian
        // The executables added from the file browser: a line each, the
        // collection, a tab and the path.
        private const string AddedFile = "added-executables.txt";
        // The folders picked to scan, in the same form.
        private const string ScanFoldersFile = "scan-folders.txt";
        private const uint XexMagic = 0x58455832; // "XEX2"
        private const uint ExecutionInfoKey = 0x00040006;
        private const int HeaderRead = 0x1000;
        // One change of a list at a time: each reads the file, changes it and writes it.
        private static readonly object ListLock = new object();

        private readonly XboxFileSystem files;
        private readonly CustomArt custom;
        private Action pace;
        // The paths a scan has listed so far.
        private Dictionary<string, bool> listed;

        public ExecutableScanner(XboxFileSystem files)
        {
            this.files = files;
            custom = new CustomArt(files);
            Collections = new List<string> { "Apps", "Games" };
            ExtraFolders = new List<KeyValuePair<string, string>>();
        }

        /// <summary>The folders looked in at the root of every drive.</summary>
        public List<string> Collections { get; private set; }

        /// <summary>
        /// More folders to look in, as a path in the file tree and the
        /// collection (Apps or Games) its titles belong to.
        /// </summary>
        public List<KeyValuePair<string, string>> ExtraFolders { get; private set; }

        /// <summary>
        /// The executables on the drives. Ones in known with the same size and
        /// time keep their title ID without their header being read again.
        /// </summary>
        public List<ExecutableItem> Scan(IDictionary<string, ExecutableItem> known, Action pace)
        {
            this.pace = pace;
            listed = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            List<ExecutableItem> found = new List<ExecutableItem>();
            foreach (Drive drive in files.AvailableDrives.Where(d => !d.System))
            {
                foreach (string collection in Collections)
                {
                    ScanFolder("/" + drive.Name + "/" + collection, collection, drive.Name, false, known, found);
                }
            }
            foreach (KeyValuePair<string, string> extra in ExtraFolders.Concat(ScanFolders()))
            {
                ScanFolder(extra.Key, extra.Value, DriveOf(extra.Key), true, known, found);
            }
            ScanAdded(known, found);
            return found;
        }

        private static string DriveOf(string path)
        {
            return path.TrimStart('/').Split('/')[0];
        }

        /// <summary>A folder for showing, such as "Hdd1 Games\360": the drive and the path in it.</summary>
        public static string LocationOf(string folder)
        {
            string drive = DriveOf(folder);
            string rest = folder.TrimStart('/').Substring(drive.Length).Trim('/').Replace('/', '\\');
            return rest.Length > 0 ? drive + " " + rest : drive;
        }

        // picked: a folder picked to scan, whose titles show where they are.
        private void ScanFolder(string folder, string collection, string drive, bool picked,
                                IDictionary<string, ExecutableItem> known, List<ExecutableItem> found)
        {
            List<FileEntry> entries;
            try
            {
                entries = files.List(folder);
            }
            catch (Exception)
            {
                // The drive has no such folder.
                return;
            }
            foreach (FileEntry entry in entries)
            {
                // Each folder is looked in, found or not: wait while the user moves.
                UiIdle.WaitWhileMoving(UiIdle.BackgroundQuietMs);
                string path = null;
                string name = entry.Name;
                bool apps = string.Equals(collection, "Apps", StringComparison.OrdinalIgnoreCase);
                FileEntry file = entry;
                if (entry.IsDirectory)
                {
                    path = folder + "/" + entry.Name + "/" + DefaultExecutable;
                    file = files.Stat(path);
                    if (file == null)
                    {
                        path = folder + "/" + entry.Name + "/" + OriginalXboxExecutable;
                        file = files.Stat(path);
                    }
                    if (file == null && apps)
                    {
                        file = AppExecutable(folder + "/" + entry.Name);
                        if (file != null)
                        {
                            path = folder + "/" + entry.Name + "/" + file.Name;
                        }
                    }
                }
                else if (entry.Name.EndsWith(".xex", StringComparison.OrdinalIgnoreCase) && apps)
                {
                    path = folder + "/" + entry.Name;
                    name = entry.Name.Substring(0, entry.Name.Length - 4);
                }
                if (path == null)
                {
                    continue;
                }
                if (file == null || file.IsDirectory || listed.ContainsKey(path))
                {
                    continue;
                }
                listed[path] = true;
                ExecutableItem item = Item(path, name, entry.IsDirectory, collection, drive, file, known);
                if (picked)
                {
                    item.Location = LocationOf(folder);
                }
                found.Add(item);
                if (pace != null)
                {
                    pace();
                }
            }
        }

        // The executables added from the file browser, which are listed
        // wherever they are; one found already moves to the collection it
        // was added to.
        private void ScanAdded(IDictionary<string, ExecutableItem> known, List<ExecutableItem> found)
        {
            Dictionary<string, ExecutableItem> byPath = new Dictionary<string, ExecutableItem>(StringComparer.OrdinalIgnoreCase);
            foreach (ExecutableItem item in found)
            {
                byPath[item.Path] = item;
            }
            foreach (KeyValuePair<string, string> added in Added())
            {
                string path = added.Key;
                ExecutableItem already;
                if (byPath.TryGetValue(path, out already))
                {
                    if (already != null)
                    {
                        already.Collection = added.Value;
                    }
                    continue;
                }
                byPath[path] = null;
                FileEntry file;
                try
                {
                    file = files.Stat(path);
                }
                catch (Exception)
                {
                    // On a drive that isn't there now.
                    continue;
                }
                if (file == null || file.IsDirectory)
                {
                    continue;
                }
                if (path.LastIndexOf('/') <= 0)
                {
                    // Not a path in the file tree: a line that was edited by hand.
                    continue;
                }
                // A default.xex is named after its folder, another after itself.
                string folder = path.Substring(0, path.LastIndexOf('/'));
                string fileName = path.Substring(folder.Length + 1);
                string name = string.Equals(fileName, DefaultExecutable, StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(fileName, OriginalXboxExecutable, StringComparison.OrdinalIgnoreCase)
                    ? folder.Substring(folder.LastIndexOf('/') + 1)
                    : fileName.Length > 4 ? fileName.Substring(0, fileName.Length - 4) : fileName;
                ExecutableItem item = Item(path, name, true, added.Value, DriveOf(path), file, known);
                item.Location = LocationOf(folder);
                found.Add(item);
            }
        }

        private ExecutableItem Item(string path, string name, bool inFolder, string collection, string drive,
                                    FileEntry file, IDictionary<string, ExecutableItem> known)
        {
            ExecutableItem item = new ExecutableItem
            {
                Path = path,
                DevicePath = files.DevicePath(path),
                DeviceFolder = files.DevicePath(path.Substring(0, path.LastIndexOf('/'))),
                Name = name,
                InFolder = inFolder,
                Collection = collection,
                Drive = drive,
                Size = file.Size,
                Modified = file.Modified,
            };
            ExecutableItem before;
            if (known != null && known.TryGetValue(path, out before) && before.Size == item.Size &&
                before.Modified == item.Modified)
            {
                item.TitleId = before.TitleId;
                if (item.IsOriginalXbox)
                {
                    // The name from its certificate, read before.
                    item.Name = before.Name;
                }
            }
            else if (item.IsOriginalXbox)
            {
                string certified;
                item.TitleId = ReadXbe(files, path, out certified);
                if (!string.IsNullOrEmpty(certified))
                {
                    item.Name = certified;
                }
            }
            else
            {
                item.TitleId = ReadTitleId(files, path);
            }
            // A name the user gave it, read each time: it can change
            // while the executable doesn't.
            string art = CustomArt.FolderOf(item);
            if (art != null && files.Stat(art) != null)
            {
                TitleDetails details = custom.Details(art);
                item.CustomName = details != null && details.Name.Length > 0 ? details.Name : null;
            }
            return item;
        }

        /// <summary>
        /// The executables added from the file browser: each one's path in
        /// the file tree, and the collection (Apps or Games) it's listed in.
        /// </summary>
        public static List<KeyValuePair<string, string>> Added()
        {
            return ReadList(AddedFile);
        }

        /// <summary>The collection an executable was added to, or null when it wasn't.</summary>
        public static string AddedTo(string path)
        {
            return CollectionOf(Added(), path);
        }

        /// <summary>Adds an executable to Apps or Games, or with a null collection takes it out. A list that couldn't be changed is only logged.</summary>
        public static void SetAdded(string path, string collection)
        {
            try
            {
                SaveAdded(path, collection);
            }
            catch (IOException e)
            {
                Log.Write("{0} isn't changed for {1}: {2}", AddedFile, path, e.Message);
            }
        }

        /// <summary>As SetAdded, but throws an IOException when the list couldn't be read or saved.</summary>
        public static void SaveAdded(string path, string collection)
        {
            WriteList(AddedFile, path, collection);
        }

        /// <summary>
        /// The folders picked to scan: each one's path in the file tree, and
        /// the collection (Apps or Games) its titles are listed in.
        /// </summary>
        public static List<KeyValuePair<string, string>> ScanFolders()
        {
            return ReadList(ScanFoldersFile);
        }

        /// <summary>The collection a folder is scanned for, or null when it isn't.</summary>
        public static string ScannedFor(string folder)
        {
            return CollectionOf(ScanFolders(), folder);
        }

        /// <summary>Scans a folder for Apps or Games, or with a null collection stops scanning it. A list that couldn't be changed is only logged.</summary>
        public static void SetScanFolder(string folder, string collection)
        {
            try
            {
                SaveScanFolder(folder, collection);
            }
            catch (IOException e)
            {
                Log.Write("{0} isn't changed for {1}: {2}", ScanFoldersFile, folder, e.Message);
            }
        }

        /// <summary>As SetScanFolder, but throws an IOException when the list couldn't be read or saved.</summary>
        public static void SaveScanFolder(string folder, string collection)
        {
            WriteList(ScanFoldersFile, folder, collection);
        }

        // A list of paths and their collections: a line each, the
        // collection, a tab and the path.
        private static List<KeyValuePair<string, string>> ReadList(string fileName)
        {
            return ParseList(AppStorage.ReadText(fileName));
        }

        private static List<KeyValuePair<string, string>> ParseList(string text)
        {
            List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
            foreach (string line in (text ?? "").Split('\n'))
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
            return list.Where(a => string.Equals(a.Key, path, StringComparison.OrdinalIgnoreCase))
                       .Select(a => a.Value).FirstOrDefault();
        }

        private static void WriteList(string fileName, string path, string collection)
        {
            lock (ListLock)
            {
                string stored;
                if (!AppStorage.TryReadText(fileName, out stored))
                {
                    // Writing now would leave only this one in it. Thrown, so that nothing says it was added.
                    throw new IOException("The list can't be read");
                }
                List<KeyValuePair<string, string>> list = ParseList(stored).Where(
                    a => !string.Equals(a.Key, path, StringComparison.OrdinalIgnoreCase)).ToList();
                if (collection != null)
                {
                    list.Add(new KeyValuePair<string, string>(path, collection));
                }
                string text = string.Join("\n", list.Select(a => a.Value + "\t" + a.Key).ToArray());
                if (!AppStorage.WriteBytes(fileName, Encoding.UTF8.GetBytes(text), null))
                {
                    throw new IOException("The list couldn't be saved");
                }
            }
        }

        // The .xex an app's folder starts from without a default.xex: the one
        // named after the folder, else its only one; null when it has
        // neither, or can't be listed.
        private FileEntry AppExecutable(string folder)
        {
            List<FileEntry> entries;
            try
            {
                entries = files.List(folder);
            }
            catch (Exception)
            {
                return null;
            }
            string own = folder.Substring(folder.LastIndexOf('/') + 1) + ".xex";
            List<FileEntry> executables = entries.Where(
                e => !e.IsDirectory && e.Name.EndsWith(".xex", StringComparison.OrdinalIgnoreCase)).ToList();
            return executables.FirstOrDefault(e => string.Equals(e.Name, own, StringComparison.OrdinalIgnoreCase)) ??
                   (executables.Count == 1 ? executables[0] : null);
        }

        /// <summary>An executable's title ID, an Xbox 360 one's or an original Xbox one's; 0 when it has none to read.</summary>
        public static uint TitleIdOf(XboxFileSystem files, string path)
        {
            string name;
            return path.EndsWith(".xbe", StringComparison.OrdinalIgnoreCase) ? ReadXbe(files, path, out name) : ReadTitleId(files, path);
        }

        // The title ID in the XEX header's execution info, or 0.
        private static uint ReadTitleId(XboxFileSystem files, string path)
        {
            try
            {
                using (KernelFile file = files.OpenRead(path))
                {
                    return TitleIdOf(file);
                }
            }
            catch (Exception e)
            {
                // Whatever is wrong with one file, the rest are still listed.
                Log.Write("Couldn't read {0}: {1}", path, e.Message);
            }
            return 0;
        }

        // An original Xbox executable's title ID and name, from its
        // certificate: the header's base address at 0x104 and certificate
        // address at 0x118; in the certificate, the title ID at 8 and the
        // name at 0xC, 40 UTF-16 characters. 0 and null when it can't be read.
        private static uint ReadXbe(XboxFileSystem files, string path, out string name)
        {
            name = null;
            try
            {
                using (KernelFile file = files.OpenRead(path))
                using (NativeBuffer header = new NativeBuffer(HeaderRead))
                {
                    int read = file.Read(header, header.Length, 0);
                    if (read < 0x120 || LittleEndian(header, 0) != XbeMagic)
                    {
                        return 0;
                    }
                    uint offset = LittleEndian(header, 0x118) - LittleEndian(header, 0x104);
                    // As a long: an address below the base wraps to an offset near the top.
                    if ((long)offset + 0x5C > read)
                    {
                        if (offset > 0x100000)
                        {
                            return 0;
                        }
                        read = file.Read(header, 0x5C, offset);
                        offset = 0;
                        if (read < 0x5C)
                        {
                            return 0;
                        }
                    }
                    int at = (int)offset;
                    StringBuilder text = new StringBuilder();
                    for (int i = 0; i < 40; i++)
                    {
                        char c = (char)(header.U8(at + 0xC + i * 2) | header.U8(at + 0xD + i * 2) << 8);
                        if (c == 0)
                        {
                            break;
                        }
                        text.Append(c);
                    }
                    name = text.ToString().Trim();
                    return LittleEndian(header, at + 8);
                }
            }
            catch (Exception e)
            {
                Log.Write("Couldn't read {0}: {1}", path, e.Message);
            }
            return 0;
        }

        private static uint LittleEndian(NativeBuffer buffer, int at)
        {
            return (uint)(buffer.U8(at) | buffer.U8(at + 1) << 8 | buffer.U8(at + 2) << 16 | buffer.U8(at + 3) << 24);
        }

        /// <summary>The title ID in an open XEX's execution info, or 0.</summary>
        public static uint TitleIdOf(KernelFile file)
        {
            using (NativeBuffer header = new NativeBuffer(HeaderRead))
            {
                int read = file.Read(header, header.Length, 0);
                if (read < 0x18 || header.U32(0) != XexMagic)
                {
                    return 0;
                }
                // Optional headers: a count, then key and value pairs. The
                // execution info's value is the offset of its 0x18 bytes.
                uint count = header.U32(0x14);
                for (int i = 0; i < count && 0x18 + i * 8 + 8 <= read; i++)
                {
                    if (header.U32(0x18 + i * 8) != ExecutionInfoKey)
                    {
                        continue;
                    }
                    uint at = header.U32(0x1C + i * 8);
                    if ((long)at + 0x10 <= read)
                    {
                        return header.U32((int)at + 0xC);
                    }
                    read = file.Read(header, 0x10, at);
                    return read >= 0x10 ? header.U32(0xC) : 0;
                }
            }
            return 0;
        }
    }
}
