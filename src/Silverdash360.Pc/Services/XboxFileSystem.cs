using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Win32.SafeHandles;
using Silverdash360.Native;
using Silverlight360;

namespace Silverdash360.Services.Files
{
    /// <summary>A file or folder in a listing.</summary>
    public sealed class FileEntry
    {
        public string Name;
        public bool IsDirectory;
        public long Size;
        public DateTime Modified;
    }

    /// <summary>A drive, shown as a folder at the root.</summary>
    public sealed class Drive
    {
        public Drive(string name, string devicePath, bool readOnly, params string[] standardFolders)
        {
            Name = name;
            DevicePath = devicePath;
            ReadOnly = readOnly;
            StandardFolders = standardFolders;
        }

        public string Name { get; private set; }
        public string DevicePath { get; private set; }
        public bool ReadOnly { get; private set; }
        public bool Listed = true;
        public bool System;
        public string[] StandardFolders { get; private set; }
    }

    /// <summary>
    /// The PC's drives as one tree of slash-separated paths, as the console's
    /// class of this name has its own: /C:/Games/Some Game for C:\Games\Some
    /// Game. A path's DevicePath is Windows' own.
    /// </summary>
    public sealed class XboxFileSystem
    {
        // Hidden and system files aren't shown, as in Explorer.
        private static readonly EnumerationOptions Shown = new EnumerationOptions
        {
            AttributesToSkip = FileAttributes.Hidden | FileAttributes.System,
            IgnoreInaccessible = false,
            RecurseSubdirectories = false,
        };

        /// <summary>The drives there are, ready or not.</summary>
        public List<Drive> Drives
        {
            get
            {
                return DriveInfo.GetDrives().Select(d => new Drive(d.Name.TrimEnd('\\'), d.Name.TrimEnd('\\'), d.DriveType == DriveType.CDRom)).ToList();
            }
        }

        /// <summary>The drives with something in them now.</summary>
        public IEnumerable<Drive> AvailableDrives
        {
            get { return Drives.Where(d => new DriveInfo(d.Name).IsReady); }
        }

        /// <summary>Joins and normalises a path, resolving "." and "..".</summary>
        public static string Combine(string directory, string path)
        {
            string full = path.StartsWith("/") ? path : directory.TrimEnd('/') + "/" + path;
            List<string> parts = new List<string>();
            foreach (string part in full.Replace('\\', '/').Split('/'))
            {
                if (part.Length == 0 || part == ".")
                {
                    continue;
                }
                if (part == "..")
                {
                    if (parts.Count > 0)
                    {
                        parts.RemoveAt(parts.Count - 1);
                    }
                    continue;
                }
                parts.Add(part);
            }
            return "/" + string.Join("/", parts.ToArray());
        }

        public List<FileEntry> List(string path)
        {
            if (path == "/")
            {
                return AvailableDrives.Select(d => new FileEntry { Name = d.Name, IsDirectory = true, Modified = DateTime.Now }).ToList();
            }
            return ListDevice(DevicePath(path));
        }

        public List<FileEntry> ListDevice(string device)
        {
            return new DirectoryInfo(device).EnumerateFileSystemInfos("*", Shown).Select(Entry).ToList();
        }

        public int TryListDevice(string device, out List<FileEntry> entries)
        {
            try
            {
                entries = ListDevice(device);
                return Kernel.StatusSuccess;
            }
            catch (Exception)
            {
                entries = new List<FileEntry>();
                return KernelFile.NotFound;
            }
        }

        private static FileEntry Entry(FileSystemInfo info)
        {
            FileInfo file = info as FileInfo;
            return new FileEntry
            {
                Name = info.Name,
                IsDirectory = file == null,
                Size = file != null ? file.Length : 0,
                Modified = info.LastWriteTime,
            };
        }

        /// <summary>The entry for a path, or null when there's nothing there.</summary>
        public FileEntry Stat(string path)
        {
            if (path == "/")
            {
                return new FileEntry { Name = path, IsDirectory = true, Modified = DateTime.Now };
            }
            if (!IsDrive(path))
            {
                return null;
            }
            string device = DevicePath(path);
            if (Directory.Exists(device))
            {
                return Entry(new DirectoryInfo(device));
            }
            FileInfo file = new FileInfo(device);
            return file.Exists ? Entry(file) : null;
        }

        /// <summary>The tree's path for one of Windows', such as /C:/Games for C:\Games; null for one on no drive.</summary>
        public string PathOf(string devicePath)
        {
            return devicePath != null && devicePath.Length >= 2 && devicePath[1] == ':' ? Combine("/", devicePath) : null;
        }

        public bool IsReadOnly(string path)
        {
            return IsDrive(path) && new DriveInfo(path.Substring(1, 2)).DriveType == DriveType.CDRom;
        }

        /// <summary>Windows' path for a path in the tree.</summary>
        public string DevicePath(string path)
        {
            if (!IsDrive(path))
            {
                throw new FileNotFoundException(Core.Strings.Format("FileSystem.NoDrive", path.TrimStart('/').Split('/')[0]));
            }
            string device = path.Substring(1).Replace('/', '\\');
            // C: alone is the current folder of the drive.
            return device.Length == 2 ? device + "\\" : device;
        }

        private static bool IsDrive(string path)
        {
            return path.Length >= 3 && path[0] == '/' && path[2] == ':' && (path.Length == 3 || path[3] == '/');
        }

        public byte[] ReadAllBytes(string path)
        {
            return File.ReadAllBytes(DevicePath(path));
        }

        public Stream OpenStream(string path)
        {
            return new FileStream(DevicePath(path), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        }

        public Stream CreateStream(string path)
        {
            return new FileStream(DevicePath(path), FileMode.Create, FileAccess.Write, FileShare.Read);
        }

        public KernelFile OpenRead(string path)
        {
            return new KernelFile(File.OpenHandle(DevicePath(path), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
        }

        public KernelFile OpenWrite(string path)
        {
            return OpenWrite(path, false);
        }

        /// <summary>Opens a file to write, made if it isn't there; emptied first unless keep is set.</summary>
        public KernelFile OpenWrite(string path, bool keep)
        {
            return new KernelFile(File.OpenHandle(DevicePath(path), keep ? FileMode.OpenOrCreate : FileMode.Create, FileAccess.Write, FileShare.Read));
        }

        public void CreateDirectory(string path)
        {
            Directory.CreateDirectory(DevicePath(path));
        }

        /// <summary>Deletes a file, or a folder that's empty.</summary>
        public void Delete(string path, bool directory)
        {
            if (directory)
            {
                Directory.Delete(DevicePath(path), false);
            }
            else
            {
                File.Delete(DevicePath(path));
            }
        }

        public void SetModified(string path, DateTime time)
        {
            File.SetLastWriteTimeUtc(DevicePath(path), time.ToUniversalTime());
        }

        public void Rename(string from, string to)
        {
            string source = DevicePath(from);
            if (Directory.Exists(source))
            {
                Directory.Move(source, DevicePath(to));
            }
            else
            {
                File.Move(source, DevicePath(to));
            }
        }

        /// <summary>The bytes free on a drive ("C:"); -1 when it doesn't say.</summary>
        public long FreeSpace(string driveName)
        {
            try
            {
                return new DriveInfo(driveName).AvailableFreeSpace;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        internal static string Describe(int status, string path)
        {
            return Core.Strings.Format("FileSystem.Error", path, status);
        }
    }

    /// <summary>An open file, read and written at offsets.</summary>
    public sealed class KernelFile : IDisposable
    {
        /// <summary>The console's status for a file that isn't there, for what can't be opened.</summary>
        internal const int NotFound = unchecked((int)0xC0000034);

        private readonly SafeFileHandle file;

        internal KernelFile(SafeFileHandle file)
        {
            this.file = file;
        }

        // The callers' access and share flags are the console's; only reading a file that's there is asked of this.
        internal static int TryOpen(string device, uint access, uint share, uint disposition, uint options, out KernelFile opened)
        {
            try
            {
                opened = new KernelFile(File.OpenHandle(device, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
                return Kernel.StatusSuccess;
            }
            catch (Exception)
            {
                opened = null;
                return NotFound;
            }
        }

        /// <summary>Reads into a buffer at a file offset; 0 at the end.</summary>
        public int Read(NativeBuffer buffer, int count, long offset)
        {
            return RandomAccess.Read(file, buffer.Bytes.AsSpan(0, count), offset);
        }

        public void Write(NativeBuffer buffer, int count, long offset)
        {
            RandomAccess.Write(file, buffer.Bytes.AsSpan(0, count), offset);
        }

        public void Dispose()
        {
            file.Dispose();
        }
    }
}
