using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Silverlight360;

namespace Silverdash360.Services.Install
{
    /// <summary>A game disc's volume as bytes: the drive itself, or an image of one in a file.</summary>
    public interface IDiscReader : IDisposable
    {
        /// <summary>Reads into the buffer from a place in the volume; fewer bytes than asked only at its end.</summary>
        int Read(NativeBuffer buffer, int at, int count, long position);
    }

    /// <summary>A file an install writes.</summary>
    public interface IInstallFile : IDisposable
    {
        void Write(NativeBuffer buffer, int at, int count, long position);
    }

    /// <summary>The folder an install writes its files into.</summary>
    public interface IInstallFolder
    {
        /// <summary>Makes a file, empty.</summary>
        IInstallFile Create(string name);

        /// <summary>Opens a file made before, as it is.</summary>
        IInstallFile Open(string name);
    }

    /// <summary>A file of a game disc's volume.</summary>
    public sealed class GdfEntry
    {
        public string Path;
        public bool IsDirectory;
        public long Sector;
        public long Size;
    }

    /// <summary>
    /// The file system of an Xbox 360 game disc, read for what an install needs of it: where its files are, and so
    /// which sectors of the disc hold anything. The volume's descriptor is at sector 32: a 20-character mark, then
    /// the root directory's sector and size. A directory is a table of entries sorted as a binary tree: each has the
    /// places of its left and right entries (in units of four bytes from the table's start), the file's first sector
    /// and size (little-endian), its attributes and its name.
    /// </summary>
    public sealed class GdfVolume
    {
        public const int Sector = 0x800;
        public const long DescriptorSector = 32;
        private const string Mark = "MICROSOFT*XBOX*MEDIA";
        private const int DirectoryAttribute = 0x10;
        // More than any game's: a damaged table can't have the walk read without end.
        private const int MaxDirectoryBytes = 8 * 1024 * 1024;
        private const int MaxEntries = 200000;

        public readonly List<GdfEntry> Entries = new List<GdfEntry>();

        /// <summary>The first sector a file or directory uses.</summary>
        public long FirstSector { get; private set; }

        /// <summary>The sector after the last one used.</summary>
        public long EndSector { get; private set; }

        /// <summary>Reads the volume's directories. Throws InvalidDataException for anything but a game volume.</summary>
        public static GdfVolume Open(IDiscReader disc)
        {
            GdfVolume volume = new GdfVolume();
            using (NativeBuffer buffer = new NativeBuffer(Sector))
            {
                if (disc.Read(buffer, 0, Sector, DescriptorSector * Sector) < Sector ||
                    Encoding.ASCII.GetString(buffer.Bytes, 0, Mark.Length) != Mark)
                {
                    throw new InvalidDataException(Core.Strings.Get("Install.NotAGameDisc"));
                }
                long rootSector = Little(buffer.Bytes, 0x14);
                long rootSize = Little(buffer.Bytes, 0x18);
                volume.FirstSector = long.MaxValue;
                volume.Use(rootSector, rootSize);
                Stack<GdfEntry> directories = new Stack<GdfEntry>();
                directories.Push(new GdfEntry { Path = "", IsDirectory = true, Sector = rootSector, Size = rootSize });
                while (directories.Count > 0)
                {
                    volume.ReadDirectory(disc, directories.Pop(), directories);
                }
            }
            return volume;
        }

        /// <summary>The entry at a path such as "default.xex", any case; null when there's none.</summary>
        public GdfEntry Find(string path)
        {
            foreach (GdfEntry entry in Entries)
            {
                if (string.Equals(entry.Path, path, StringComparison.OrdinalIgnoreCase))
                {
                    return entry;
                }
            }
            return null;
        }

        private void ReadDirectory(IDiscReader disc, GdfEntry directory, Stack<GdfEntry> directories)
        {
            if (directory.Size <= 0)
            {
                return;
            }
            if (directory.Size > MaxDirectoryBytes)
            {
                throw new InvalidDataException(Core.Strings.Get("Install.DamagedDisc"));
            }
            int size = (int)((directory.Size + Sector - 1) / Sector * Sector);
            using (NativeBuffer table = new NativeBuffer(size))
            {
                if (disc.Read(table, 0, size, directory.Sector * Sector) < directory.Size)
                {
                    throw new InvalidDataException(Core.Strings.Get("Install.DamagedDisc"));
                }
                byte[] bytes = table.Bytes;
                HashSet<int> seen = new HashSet<int>();
                Stack<int> places = new Stack<int>();
                places.Push(0);
                while (places.Count > 0)
                {
                    int at = places.Pop();
                    if (at + 14 > directory.Size || !seen.Add(at))
                    {
                        continue;
                    }
                    int left = bytes[at] | bytes[at + 1] << 8;
                    int right = bytes[at + 2] | bytes[at + 3] << 8;
                    // An empty table, or the padding after the last entry.
                    if (left == 0xFFFF && right == 0xFFFF && bytes[at + 13] == 0xFF)
                    {
                        continue;
                    }
                    int nameLength = bytes[at + 13];
                    if (nameLength == 0 || at + 14 + nameLength > directory.Size || Entries.Count >= MaxEntries)
                    {
                        throw new InvalidDataException(Core.Strings.Get("Install.DamagedDisc"));
                    }
                    GdfEntry entry = new GdfEntry
                    {
                        Path = (directory.Path.Length > 0 ? directory.Path + "/" : "") + Encoding.ASCII.GetString(bytes, at + 14, nameLength),
                        IsDirectory = (bytes[at + 12] & DirectoryAttribute) != 0,
                        Sector = Little(bytes, at + 4),
                        Size = Little(bytes, at + 8),
                    };
                    Entries.Add(entry);
                    Use(entry.Sector, entry.Size);
                    if (entry.IsDirectory)
                    {
                        directories.Push(entry);
                    }
                    if (left != 0 && left != 0xFFFF)
                    {
                        places.Push(left * 4);
                    }
                    if (right != 0 && right != 0xFFFF)
                    {
                        places.Push(right * 4);
                    }
                }
            }
        }

        private void Use(long sector, long size)
        {
            if (size <= 0)
            {
                return;
            }
            FirstSector = Math.Min(FirstSector, sector);
            EndSector = Math.Max(EndSector, sector + (size + Sector - 1) / Sector);
        }

        private static long Little(byte[] bytes, int at)
        {
            return (uint)(bytes[at] | bytes[at + 1] << 8 | bytes[at + 2] << 16 | bytes[at + 3] << 24);
        }
    }

    /// <summary>A disc image in a file, through .NET's streams.</summary>
    public sealed class StreamDiscReader : IDiscReader
    {
        private readonly Stream stream;

        public StreamDiscReader(Stream stream)
        {
            this.stream = stream;
        }

        public int Read(NativeBuffer buffer, int at, int count, long position)
        {
            if (position >= stream.Length)
            {
                return 0;
            }
            stream.Position = position;
            int total = 0;
            while (total < count)
            {
                int read = stream.Read(buffer.Bytes, at + total, count - total);
                if (read <= 0)
                {
                    break;
                }
                total += read;
            }
            return total;
        }

        public void Dispose()
        {
            stream.Dispose();
        }
    }

    /// <summary>A folder of the PC's, through .NET's streams: for trying the container out on one.</summary>
    public sealed class StreamInstallFolder : IInstallFolder
    {
        private readonly string folder;

        public StreamInstallFolder(string folder)
        {
            this.folder = folder;
            Directory.CreateDirectory(folder);
        }

        public IInstallFile Create(string name)
        {
            return new File(new FileStream(Path.Combine(folder, name), FileMode.Create, FileAccess.Write));
        }

        public IInstallFile Open(string name)
        {
            return new File(new FileStream(Path.Combine(folder, name), FileMode.Open, FileAccess.Write));
        }

        private sealed class File : IInstallFile
        {
            private readonly FileStream stream;

            public File(FileStream stream)
            {
                this.stream = stream;
            }

            public void Write(NativeBuffer buffer, int at, int count, long position)
            {
                stream.Position = position;
                stream.Write(buffer.Bytes, at, count);
            }

            public void Dispose()
            {
                stream.Dispose();
            }
        }
    }
}
