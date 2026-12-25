using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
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

    /// <summary>A storage device, shown as a folder at the root.</summary>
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

        /// <summary>
        /// Shown in the root of the tree (and over FTP); false for one the
        /// dashboard uses itself, such as a package it has mounted.
        /// </summary>
        public bool Listed = true;

        /// <summary>
        /// The system's own storage: shown in the tree and over FTP, but not
        /// searched for games, apps or media.
        /// </summary>
        public bool System;

        /// <summary>
        /// Folders the drive is known to have, listed when its root can't be.
        /// xenia, for one, exposes only the hard drive's Content folder.
        /// </summary>
        public string[] StandardFolders { get; private set; }
    }

    /// <summary>
    /// The console's storage as one tree of slash-separated paths: the root
    /// holds a folder per drive ("/Hdd1/Content/..."), and everything below
    /// goes to the drive's device.
    ///
    /// Listings, entries, free space, whole files and streams go through .NET's
    /// own files, whose errors become Silverdash's own messages. The rest is the
    /// kernel's file calls: OpenWrite opens a file for no one else, and
    /// ListDevice lists by the kernel's own names with its statuses.
    /// </summary>
    public sealed class XboxFileSystem
    {
        private const int DirectoryBufferSize = 0x1000;
        private const int StreamBuffer = 64 * 1024;

        public XboxFileSystem()
        {
            Drives = new List<Drive>
            {
                new Drive("Hdd1", @"\Device\Harddisk0\Partition1", false, "Content", "Games", "Apps", "Cache"),
                new Drive("Usb0", @"\Device\Mass0", false),
                new Drive("Usb1", @"\Device\Mass1", false),
                new Drive("Usb2", @"\Device\Mass2", false),
                new Drive("Mu0", @"\Device\Mu0", false),
                new Drive("Mu1", @"\Device\Mu1", false),
                // The memory units inside the console: on the flash of a 256 or 512 MB console, the 4 GB
                // one on USB inside a slim, and the 4 GB one on the board of a Corona.
                new Drive("FlashMu", @"\Device\BuiltInMuSfc", false),
                new Drive("IntMu", @"\Device\BuiltInMuUsb\Storage", false),
                new Drive("MmcMu", @"\Device\BuiltInMuMmc\Storage", false),
                new Drive("Dvd", @"\Device\Cdrom0", true),
                // The system's own storage, read-only: xam's mounts of the
                // hard drive's system cache, and the partition that keeps the
                // dashboard parts downloaded from Xbox Live (in online\).
                new Drive("SysCache0", @"\System??\SysCache0:", true) { System = true },
                new Drive("SysCache1", @"\System??\SysCache1:", true) { System = true },
                new Drive("SysAux", @"\Device\Harddisk0\SystemAuxPartition", true) { System = true },
                // The console's flash: the kernel's own files, to look at and copy from, never to change.
                new Drive("Flash", @"\SystemRoot", true) { System = true },
            };
        }

        /// <summary>The drives that can be shown; edit to add or hide one.</summary>
        public List<Drive> Drives { get; private set; }

        /// <summary>The drives present now.</summary>
        public IEnumerable<Drive> AvailableDrives
        {
            get
            {
                return Drives.Where(d => d.Listed && (Exists(NetDevicePath(d.DevicePath)) ||
                                                      d.StandardFolders.Any(f => Exists(NetDevicePath(d.DevicePath + @"\" + f)))));
            }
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
            Drive drive;
            Resolve(path, out drive);
            string folder = NetPath(path);
            try
            {
                // Each entry's size and time come with the listing.
                return new DirectoryInfo(folder).EnumerateFileSystemInfos("*", ListingOptions).Select(Entry).ToList();
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                // (The flash has no folders to fall back on: there, what went wrong is said, not shown as an empty drive.)
                if (IsDriveRoot(path) && drive.Name != "Flash")
                {
                    // Only some folders of the drive can be reached.
                    List<FileEntry> reached = drive.StandardFolders.Where(f => Directory.Exists(folder.TrimEnd('/') + "/" + f))
                                                   .Select(f => new FileEntry { Name = f, IsDirectory = true, Modified = DateTime.Now })
                                                   .ToList();
                    // With none of them there the drive is gone, as one unplugged: that's said, not shown as an empty drive.
                    if (reached.Count > 0)
                    {
                        return reached;
                    }
                }
                throw Translated(e, path);
            }
        }

        // Every entry, hidden and system ones too, as the kernel lists them.
        private static readonly EnumerationOptions ListingOptions = new EnumerationOptions
        {
            AttributesToSkip = 0,
            IgnoreInaccessible = false,
            RecurseSubdirectories = false,
        };

        private static FileEntry Entry(FileSystemInfo info)
        {
            bool directory = (info.Attributes & FileAttributes.Directory) != 0;
            return new FileEntry
            {
                Name = info.Name,
                IsDirectory = directory,
                Size = directory ? 0 : ((FileInfo)info).Length,
                Modified = Time((ulong)info.LastWriteTimeUtc.ToFileTimeUtc()),
            };
        }

        /// <summary>
        /// A folder's entries by the kernel's name for it, such as
        /// \Device\Harddisk0\SystemExtPartition, outside the drives' tree.
        /// </summary>
        public List<FileEntry> ListDevice(string device)
        {
            List<FileEntry> entries;
            int status = TryList(device, out entries);
            if (status != Kernel.StatusSuccess)
            {
                throw new IOException(Core.Strings.Format("FileSystem.CantList", device, status));
            }
            return entries;
        }

        /// <summary>Lists a folder by the kernel's name for it, returning the status rather than throwing.</summary>
        public int TryListDevice(string device, out List<FileEntry> entries)
        {
            return TryList(device, out entries);
        }

        /// <summary>The entry for a path, or null when there's nothing there.</summary>
        public FileEntry Stat(string path)
        {
            if (path == "/" || IsDriveRoot(path))
            {
                bool exists = path == "/" ||
                              AvailableDrives.Any(d => string.Equals("/" + d.Name, path, StringComparison.OrdinalIgnoreCase));
                return exists ? new FileEntry { Name = path, IsDirectory = true, Modified = DateTime.Now } : null;
            }
            // A FileInfo answers for a folder too; its attributes are -1 when there's nothing there.
            FileInfo info = new FileInfo(NetPath(path));
            if ((int)info.Attributes == -1)
            {
                return null;
            }
            FileEntry entry = Entry(info);
            entry.Name = path.Substring(path.LastIndexOf('/') + 1);
            return entry;
        }

        /// <summary>
        /// The tree's path for a kernel path, such as /Hdd1/Apps for
        /// \Device\Harddisk0\Partition1\Apps, or null when no drive has it.
        /// </summary>
        public string PathOf(string devicePath)
        {
            foreach (Drive drive in Drives)
            {
                string prefix = drive.DevicePath;
                if (devicePath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                    (devicePath.Length == prefix.Length || devicePath[prefix.Length] == '\\'))
                {
                    return Combine("/" + drive.Name, devicePath.Substring(prefix.Length).Replace('\\', '/').TrimStart('/'));
                }
            }
            return null;
        }

        /// <summary>Whether a path is on a drive that can't be written, such as the disc.</summary>
        public bool IsReadOnly(string path)
        {
            Drive drive;
            Resolve(path, out drive);
            return drive.ReadOnly;
        }

        /// <summary>The kernel's path for a path in the tree, such as \Device\Harddisk0\Partition1\Games.</summary>
        public string DevicePath(string path)
        {
            Drive drive;
            return Resolve(path, out drive);
        }

        /// <summary>The whole of a file, for one that's known to be small.</summary>
        public byte[] ReadAllBytes(string path)
        {
            try
            {
                return File.ReadAllBytes(NetPath(path));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                throw Translated(e, path);
            }
        }

        /// <summary>A file to read as a stream, for .NET's readers.</summary>
        public Stream OpenStream(string path)
        {
            try
            {
                return new PooledReadStream(new FileStream(NetPath(path), FileMode.Open, FileAccess.Read, FileShare.Read, 1), path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                throw Translated(e, path);
            }
        }

        /// <summary>A new file to write as a stream, or one emptied first. Unlike OpenWrite's, others can open it meanwhile.</summary>
        public Stream CreateStream(string path)
        {
            Drive drive;
            Resolve(path, out drive);
            Writable(drive, path);
            try
            {
                return new TranslatedStream(new FileStream(NetPath(path), FileMode.Create, FileAccess.Write, FileShare.None, StreamBuffer), path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                throw Translated(e, path);
            }
        }

        // .NET's error, in English with the device's path, as the kernel's are shown: translated, with the tree's path.
        // .NET's Unix code gives an IOException it has no type for the errno as its HResult.
        private static IOException Translated(Exception e, string path)
        {
            const int NoSpace = 28;
            string message = e is FileNotFoundException ? Core.Strings.Format("FileSystem.DoesNotExist", path)
                : e is DirectoryNotFoundException ? Core.Strings.Format("FileSystem.FolderDoesNotExist", path)
                : e is UnauthorizedAccessException ? Core.Strings.Format("FileSystem.AccessDenied", path)
                : e.HResult == NoSpace ? Core.Strings.Get("FileSystem.DriveFull")
                : Core.Strings.Format("FileSystem.Error", path, e.HResult);
            return new IOException(message, e);
        }

        // A file read through a buffer of StreamBuffer bytes that is borrowed and given back, with its errors Translated.
        // A FileStream makes its own buffer anew for every file: 64 KB is a large object to the collector, and the art
        // of a shelf's tiles, a file opened for each picture, made 18 MB of them every 0.4 s of a first scroll, each
        // time a collection of the whole heap that stopped the app twice for 15-40 ms.
        private sealed class PooledReadStream : Stream
        {
            private readonly FileStream file;
            private readonly string path;
            private readonly long length;
            private byte[] buffer = System.Buffers.ArrayPool<byte>.Shared.Rent(StreamBuffer);
            // The buffer holds the file's bytes from bufferStart, buffered of them.
            private long bufferStart;
            private int buffered;
            private long position;

            public PooledReadStream(FileStream file, string path)
            {
                this.file = file;
                this.path = path;
                try
                {
                    length = file.Length;
                }
                catch
                {
                    // The caller never gets the stream to dispose of: the file is closed here, the buffer handed back.
                    file.Dispose();
                    System.Buffers.ArrayPool<byte>.Shared.Return(buffer);
                    buffer = null;
                    throw;
                }
            }

            public override bool CanRead { get { return true; } }
            public override bool CanSeek { get { return true; } }
            public override bool CanWrite { get { return false; } }
            public override long Length { get { return length; } }

            public override long Position
            {
                get { return position; }
                set
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(value);
                    position = value;
                }
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                return Read(buffer.AsSpan(offset, count));
            }

            public override int Read(Span<byte> target)
            {
                ObjectDisposedException.ThrowIf(buffer == null, this);
                if (target.Length == 0 || position >= length)
                {
                    return 0;
                }
                try
                {
                    if (position < bufferStart || position >= bufferStart + buffered)
                    {
                        file.Position = position;
                        // As much as the buffer holds or more goes straight to the caller.
                        if (target.Length >= buffer.Length)
                        {
                            int direct = file.Read(target);
                            position += direct;
                            return direct;
                        }
                        bufferStart = position;
                        buffered = 0;
                        buffered = file.Read(buffer, 0, buffer.Length);
                        if (buffered == 0)
                        {
                            return 0;
                        }
                    }
                }
                catch (IOException e)
                {
                    throw Translated(e, path);
                }
                int at = (int)(position - bufferStart);
                int count = Math.Min(target.Length, buffered - at);
                buffer.AsSpan(at, count).CopyTo(target);
                position += count;
                return count;
            }

            public override long Seek(long offset, SeekOrigin origin)
            {
                Position = origin == SeekOrigin.Begin ? offset : origin == SeekOrigin.Current ? position + offset : length + offset;
                return position;
            }

            public override void Flush()
            {
            }

            public override void SetLength(long value)
            {
                throw new NotSupportedException();
            }

            public override void Write(byte[] buffer, int offset, int count)
            {
                throw new NotSupportedException();
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing && buffer != null)
                {
                    System.Buffers.ArrayPool<byte>.Shared.Return(buffer);
                    buffer = null;
                    file.Dispose();
                }
                base.Dispose(disposing);
            }
        }

        // A FileStream whose errors are Translated, for those of a read or write that reach the screen (a store install's).
        private sealed class TranslatedStream : Stream
        {
            private readonly FileStream file;
            private readonly string path;

            public TranslatedStream(FileStream file, string path)
            {
                this.file = file;
                this.path = path;
            }

            public override bool CanRead { get { return file.CanRead; } }
            public override bool CanSeek { get { return file.CanSeek; } }
            public override bool CanWrite { get { return file.CanWrite; } }
            public override long Length { get { return file.Length; } }

            public override long Position
            {
                get { return file.Position; }
                set { file.Position = value; }
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                return Read(buffer.AsSpan(offset, count));
            }

            public override int Read(Span<byte> buffer)
            {
                try
                {
                    return file.Read(buffer);
                }
                catch (IOException e)
                {
                    throw Translated(e, path);
                }
            }

            public override void Write(byte[] buffer, int offset, int count)
            {
                Write(new ReadOnlySpan<byte>(buffer, offset, count));
            }

            public override void Write(ReadOnlySpan<byte> buffer)
            {
                try
                {
                    file.Write(buffer);
                }
                catch (IOException e)
                {
                    throw Translated(e, path);
                }
            }

            public override void Flush()
            {
                try
                {
                    file.Flush();
                }
                catch (IOException e)
                {
                    throw Translated(e, path);
                }
            }

            public override long Seek(long offset, SeekOrigin origin)
            {
                return file.Seek(offset, origin);
            }

            public override void SetLength(long value)
            {
                file.SetLength(value);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    try
                    {
                        // The last of what's written goes to the drive here.
                        file.Dispose();
                    }
                    catch (IOException e)
                    {
                        throw Translated(e, path);
                    }
                }
                base.Dispose(disposing);
            }
        }

        // The runtime takes the kernel's paths with its own separator: /Device/Harddisk0/Partition1/Games.
        private string NetPath(string path)
        {
            return NetDevicePath(DevicePath(path));
        }

        private static string NetDevicePath(string device)
        {
            return device.Replace('\\', '/');
        }

        public KernelFile OpenRead(string path)
        {
            Drive drive;
            return KernelFile.Open(Resolve(path, out drive), Kernel.GenericRead | Kernel.Synchronize,
                                   Kernel.FileShareRead, Kernel.FileOpen, Kernel.FileNonDirectoryFile);
        }

        public KernelFile OpenWrite(string path)
        {
            return OpenWrite(path, false);
        }

        /// <summary>Opens a file to write, made if it isn't there; emptied first unless keep is set.</summary>
        public KernelFile OpenWrite(string path, bool keep)
        {
            Drive drive;
            string device = Resolve(path, out drive);
            Writable(drive, path);
            return KernelFile.Open(device, Kernel.GenericWrite | Kernel.Synchronize, 0,
                                   keep ? Kernel.FileOpenIf : Kernel.FileOverwriteIf, Kernel.FileNonDirectoryFile);
        }

        public void CreateDirectory(string path)
        {
            Drive drive;
            string device = Resolve(path, out drive);
            Writable(drive, path);
            using (KernelFile.Open(device, Kernel.FileListDirectory | Kernel.Synchronize, Kernel.FileShareRead,
                                   Kernel.FileCreate, Kernel.FileDirectoryFile))
            {
            }
        }

        /// <summary>Deletes a file, or a folder that's empty.</summary>
        public void Delete(string path, bool directory)
        {
            Drive drive;
            string device = Resolve(path, out drive);
            Writable(drive, path);
            // Folders go only when empty, whatever the file system would do.
            if (directory && List(path).Count > 0)
            {
                throw new IOException(Core.Strings.Format("FileSystem.NotEmpty", path));
            }
            using (KernelFile file = KernelFile.Open(device, Kernel.Delete | Kernel.Synchronize,
                                                     Kernel.FileShareRead | Kernel.FileShareWrite | Kernel.FileShareDelete,
                                                     Kernel.FileOpen, directory ? Kernel.FileDirectoryFile : Kernel.FileNonDirectoryFile))
            {
                // FILE_DISPOSITION_INFORMATION: the file goes when it's closed.
                file.SetInformation(new byte[] { 1 }, Kernel.FileDispositionInformation, path);
            }
        }

        /// <summary>Sets a file's last write time. The file system sets it as a written file is closed, so this opens
        /// the file again after that.</summary>
        public void SetModified(string path, DateTime time)
        {
            Drive drive;
            string device = Resolve(path, out drive);
            Writable(drive, path);
            using (KernelFile file = KernelFile.Open(device, Kernel.FileWriteAttributes | Kernel.Synchronize,
                                                     Kernel.FileShareRead | Kernel.FileShareWrite, Kernel.FileOpen,
                                                     Kernel.FileNonDirectoryFile))
            {
                // FILE_BASIC_INFORMATION: creation, last access, last write and change times, then the attributes; a
                // zero leaves one as it is.
                byte[] information = new byte[0x28];
                ulong fileTime = (ulong)time.ToFileTimeUtc();
                for (int i = 0; i < 8; i++)
                {
                    information[0x10 + i] = (byte)(fileTime >> (56 - 8 * i));
                }
                file.SetInformation(information, Kernel.FileBasicInformation, path);
            }
        }

        public void Rename(string from, string to)
        {
            Rename(from, to, false);
        }

        /// <summary>As Rename; with replace, a file that's at the new name is replaced in the one step, where the
        /// drive's file system takes that (asked of the kernel, which may refuse).</summary>
        public void Rename(string from, string to, bool replace)
        {
            Drive fromDrive, toDrive;
            string source = Resolve(from, out fromDrive);
            string target = Resolve(to, out toDrive);
            if (fromDrive != toDrive)
            {
                throw new IOException(Core.Strings.Get("FileSystem.MoveBetweenDrives"));
            }
            Writable(fromDrive, from);
            using (KernelFile file = KernelFile.Open(source, Kernel.Delete | Kernel.Synchronize,
                                                     Kernel.FileShareRead | Kernel.FileShareWrite | Kernel.FileShareDelete,
                                                     Kernel.FileOpen, 0))
            {
                // FILE_RENAME_INFORMATION: replace flag, root handle, then an
                // ANSI_STRING whose text follows the structure.
                byte[] name = Encoding.UTF8.GetBytes(target);
                using (NativeBuffer info = new NativeBuffer(16 + name.Length + 1))
                {
                    Buffer.BlockCopy(name, 0, info.Bytes, 16, name.Length);
                    info.Bytes[0] = (byte)(replace ? 1 : 0);
                    info.SetU16(8, (ushort)name.Length);
                    info.SetU16(10, (ushort)(name.Length + 1));
                    info.SetU32(12, info[16]);
                    file.SetInformation(info, Kernel.FileRenameInformation, to);
                }
            }
        }

        private bool IsDriveRoot(string path)
        {
            return path.LastIndexOf('/') == 0 && path.Length > 1;
        }

        // The device path for a path below a drive.
        private string Resolve(string path, out Drive drive)
        {
            string[] parts = path.TrimStart('/').Split('/');
            string driveName = parts[0];
            drive = Drives.FirstOrDefault(d => string.Equals(d.Name, driveName, StringComparison.OrdinalIgnoreCase));
            if (drive == null)
            {
                throw new FileNotFoundException(Core.Strings.Format("FileSystem.NoDrive", driveName));
            }
            StringBuilder device = new StringBuilder(drive.DevicePath);
            for (int i = 1; i < parts.Length; i++)
            {
                // A name is one folder or file below the last: "." and "..", and a name with the kernel's separator in
                // it, would be read as another place, as far as outside the folder a caller keeps to (Combine resolves
                // them for the paths that may have them).
                if (parts[i] == "." || parts[i] == ".." || parts[i].IndexOf('\\') >= 0)
                {
                    throw new FileNotFoundException(Core.Strings.Format("FileSystem.DoesNotExist", path));
                }
                device.Append('\\').Append(parts[i]);
            }
            // The root of a mount such as \??\name: opens as name:\ only, and a
            // partition's root as \Device\...\Partition\, not as the device.
            if (device[device.Length - 1] == ':' || parts.Length == 1)
            {
                device.Append('\\');
            }
            return device.ToString();
        }

        /// <summary>The bytes free on a drive ("Hdd1"); -1 when it doesn't say.</summary>
        public long FreeSpace(string driveName)
        {
            try
            {
                return new DriveInfo(NetPath("/" + driveName)).AvailableFreeSpace;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                return -1;
            }
        }

        private static void Writable(Drive drive, string path)
        {
            if (drive.ReadOnly)
            {
                throw new UnauthorizedAccessException(Core.Strings.Format("FileSystem.ReadOnly", drive.Name));
            }
        }

        private static bool Exists(string netPath)
        {
            return Directory.Exists(netPath) || File.Exists(netPath);
        }

        private static int TryList(string device, out List<FileEntry> entries)
        {
            entries = new List<FileEntry>();
            KernelFile directory;
            int status = KernelFile.TryOpen(device, Kernel.FileListDirectory | Kernel.Synchronize,
                                            Kernel.FileShareRead | Kernel.FileShareWrite, Kernel.FileOpen,
                                            Kernel.FileDirectoryFile, out directory);
            if (status != Kernel.StatusSuccess)
            {
                return status;
            }
            using (directory)
            using (NativeBuffer io = new NativeBuffer(8))
            using (NativeBuffer buffer = new NativeBuffer(DirectoryBufferSize))
            {
                uint restart = 1;
                while (true)
                {
                    status = Kernel.NtQueryDirectoryFile(directory.Handle, 0, 0, 0, io.Address, buffer.Address,
                                                         (uint)buffer.Length, 0, restart);
                    // An empty folder answers the first query with no such
                    // file rather than no more files.
                    if (restart != 0 && status == Kernel.StatusNoSuchFile)
                    {
                        status = Kernel.StatusNoMoreFiles;
                    }
                    restart = 0;
                    if (status != Kernel.StatusSuccess)
                    {
                        break;
                    }
                    // FILE_DIRECTORY_INFORMATION records, chained by their
                    // next-entry offsets.
                    int at = 0;
                    while (true)
                    {
                        int length = (int)buffer.U32(at + 0x3C);
                        if (at + 0x40 + length > buffer.Length)
                        {
                            break;
                        }
                        entries.Add(new FileEntry
                        {
                            Name = Encoding.UTF8.GetString(buffer.Bytes, at + 0x40, length),
                            IsDirectory = (buffer.U32(at + 0x38) & Kernel.FileAttributeDirectory) != 0,
                            Size = (long)buffer.U64(at + 0x28),
                            Modified = Time(buffer.U64(at + 0x18)),
                        });
                        uint next = buffer.U32(at);
                        if (next == 0)
                        {
                            break;
                        }
                        at += (int)next;
                    }
                }
            }
            return status == Kernel.StatusNoMoreFiles ? Kernel.StatusSuccess : status;
        }

        private static DateTime Time(ulong fileTime)
        {
            return Core.FileTimes.Local(fileTime) ?? DateTime.Now;
        }

        internal static string Describe(int status, string path)
        {
            switch ((uint)status)
            {
                case 0xC0000034: return Core.Strings.Format("FileSystem.DoesNotExist", path);
                case 0xC000003A: return Core.Strings.Format("FileSystem.FolderDoesNotExist", path);
                case 0xC0000035: return Core.Strings.Format("FileSystem.AlreadyExists", path);
                case 0xC0000022: return Core.Strings.Format("FileSystem.AccessDenied", path);
                case 0xC0000101: return Core.Strings.Format("FileSystem.NotEmpty", path);
                case 0xC0000103: return Core.Strings.Format("FileSystem.NotAFolder", path);
                case 0xC00000BA: return Core.Strings.Format("FileSystem.IsAFolder", path);
                case 0xC000007F: return Core.Strings.Get("FileSystem.DriveFull");
                default: return Core.Strings.Format("FileSystem.Error", path, status);
            }
        }
    }

    /// <summary>
    /// An OBJECT_ATTRIBUTES naming a device path, with an IO_STATUS_BLOCK,
    /// pinned for one call.
    /// </summary>
    internal sealed class ObjectName : IDisposable
    {
        private readonly NativeBuffer buffer;

        public ObjectName(string path)
        {
            byte[] name = Encoding.UTF8.GetBytes(path);
            buffer = new NativeBuffer(32 + name.Length + 1);
            Buffer.BlockCopy(name, 0, buffer.Bytes, 32, name.Length);
            // ANSI_STRING at 0, OBJECT_ATTRIBUTES at 8, IO_STATUS_BLOCK at 24.
            buffer.SetU16(0, (ushort)name.Length);
            buffer.SetU16(2, (ushort)(name.Length + 1));
            buffer.SetU32(4, buffer[32]);
            buffer.SetU32(8, 0);
            buffer.SetU32(12, buffer[0]);
            buffer.SetU32(16, Kernel.ObjCaseInsensitive);
        }

        public uint Attributes { get { return buffer[8]; } }
        public uint IoStatus { get { return buffer[24]; } }

        /// <summary>The name alone, an ANSI_STRING, as ObCreateSymbolicLink takes it.</summary>
        public uint String { get { return buffer[0]; } }

        public void Dispose()
        {
            buffer.Dispose();
        }
    }

    /// <summary>A kernel file handle, read and written at offsets.</summary>
    public sealed class KernelFile : IDisposable
    {
        private readonly NativeBuffer io = new NativeBuffer(16);

        private KernelFile(uint handle)
        {
            Handle = handle;
        }

        public uint Handle { get; private set; }

        internal static int TryOpen(string device, uint access, uint share, uint disposition, uint options, out KernelFile file)
        {
            file = null;
            using (ObjectName name = new ObjectName(device))
            {
                uint handle;
                int status = Kernel.NtCreateFile(out handle, access, name.Attributes, name.IoStatus, 0,
                                                 Kernel.FileAttributeNormal, share, disposition,
                                                 options | Kernel.FileSynchronousIoNonAlert);
                if (status == Kernel.StatusSuccess)
                {
                    file = new KernelFile(handle);
                }
                return status;
            }
        }

        internal static KernelFile Open(string device, uint access, uint share, uint disposition, uint options)
        {
            KernelFile file;
            int status = TryOpen(device, access, share, disposition, options, out file);
            if (status != Kernel.StatusSuccess)
            {
                throw new IOException(XboxFileSystem.Describe(status, device));
            }
            return file;
        }

        /// <summary>Reads into a pinned buffer at a file offset; 0 at the end.</summary>
        public int Read(NativeBuffer buffer, int count, long offset)
        {
            io.SetU64(8, (ulong)offset);
            int status = Kernel.NtReadFile(Handle, 0, 0, 0, io[0], buffer.Address, (uint)count, io[8]);
            if (status == Kernel.StatusEndOfFile)
            {
                return 0;
            }
            if (status != Kernel.StatusSuccess)
            {
                throw new IOException(Core.Strings.Format("FileSystem.ReadFailed", status));
            }
            return (int)io.U32(4);
        }

        /// <summary>As Read, into a place in the buffer.</summary>
        public int Read(NativeBuffer buffer, int at, int count, long offset)
        {
            io.SetU64(8, (ulong)offset);
            int status = Kernel.NtReadFile(Handle, 0, 0, 0, io[0], buffer[at], (uint)count, io[8]);
            if (status == Kernel.StatusEndOfFile)
            {
                return 0;
            }
            if (status != Kernel.StatusSuccess)
            {
                throw new IOException(Core.Strings.Format("FileSystem.ReadFailed", status));
            }
            return (int)io.U32(4);
        }

        /// <summary>As Write, from a place in the buffer.</summary>
        public void Write(NativeBuffer buffer, int at, int count, long offset)
        {
            io.SetU64(8, (ulong)offset);
            int status = Kernel.NtWriteFile(Handle, 0, 0, 0, io[0], buffer[at], (uint)count, io[8]);
            if (status != Kernel.StatusSuccess)
            {
                throw new IOException(Core.Strings.Format("FileSystem.WriteFailed", status));
            }
        }

        public void Write(NativeBuffer buffer, int count, long offset)
        {
            io.SetU64(8, (ulong)offset);
            int status = Kernel.NtWriteFile(Handle, 0, 0, 0, io[0], buffer.Address, (uint)count, io[8]);
            if (status != Kernel.StatusSuccess)
            {
                throw new IOException(Core.Strings.Format("FileSystem.WriteFailed", status));
            }
        }

        internal void SetInformation(byte[] information, uint informationClass, string path)
        {
            using (NativeBuffer buffer = new NativeBuffer(information))
            {
                SetInformation(buffer, informationClass, path);
            }
        }

        internal void SetInformation(NativeBuffer information, uint informationClass, string path)
        {
            int status = Kernel.NtSetInformationFile(Handle, io[0], information.Address, (uint)information.Length,
                                                     informationClass);
            if (status != Kernel.StatusSuccess)
            {
                throw new IOException(XboxFileSystem.Describe(status, path));
            }
        }

        public void Dispose()
        {
            if (Handle != 0)
            {
                Kernel.NtClose(Handle);
                Handle = 0;
            }
            io.Dispose();
        }
    }
}
