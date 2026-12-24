using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Media.Imaging;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverlight360;

namespace Silverdash360.Services.Files
{
    /// <summary>
    /// The art a game brings in the file nxeart beside its default.xex, as
    /// discs have it, so a disc's files copied to a folder too; Aurora shows
    /// it as well. The file is a content package: its header, then blocks of
    /// 4 KB, a table of hashes before each 170 of them, and a table of the
    /// files in it. Call it from a background thread: it reads the drives.
    /// </summary>
    public static class NxeArt
    {
        private const string FileName = "nxeart";
        private const string FrontFile = "nxeboxart.jpg";
        private const int BlockSize = 0x1000;
        private const int BlocksPerTable = 170;
        private const int HashSize = 0x18;
        private const int HeaderSize = 0x3AD;
        private const int EntrySize = 0x40;
        private const int MaxFile = 8 * 1024 * 1024;

        /// <summary>The front of the box, or null.</summary>
        public static ArtImage BoxArt(XboxFileSystem files, TitleEntry title)
        {
            string name;
            byte[] file = Read(files, title, out name, FrontFile, "nxecover.jpg", "nxecover.png");
            return name == FrontFile ? file : Front(file);
        }

        /// <summary>The background, or null.</summary>
        public static ArtImage Background(XboxFileSystem files, TitleEntry title)
        {
            string name;
            return Read(files, title, out name, "nxebg.jpg");
        }

        private static byte[] Read(XboxFileSystem files, TitleEntry title, out string name, params string[] names)
        {
            name = null;
            foreach (ExecutableItem executable in title.Executables.Where(e => e.InFolder && e.Path != null))
            {
                string path = executable.Path.Substring(0, executable.Path.LastIndexOf('/') + 1) + FileName;
                try
                {
                    FileEntry entry = files.Stat(path);
                    if (entry == null || entry.IsDirectory)
                    {
                        continue;
                    }
                    using (Stream package = files.OpenStream(path))
                    {
                        byte[] file = Extract(package, out name, names);
                        if (file != null)
                        {
                            return file;
                        }
                    }
                }
                catch (Exception e)
                {
                    Log.Write("{0} unreadable: {1}", path, e.Message);
                }
            }
            return null;
        }

        /// <summary>The first of the named files that a package's root has, and its name; null when it has none or isn't one that can be read.</summary>
        public static byte[] Extract(Stream package, out string name, params string[] names)
        {
            name = null;
            byte[] header = ReadAt(package, 0, HeaderSize);
            string magic = Encoding.ASCII.GetString(header, 0, 4);
            // Its files' volume, of the kind discs have: read-only, with one copy of each table of hashes.
            if ((magic != "LIVE" && magic != "PIRS") || Big(header, 0x3A9, 4) != 0 || (header[0x37B] & 1) == 0)
            {
                return null;
            }
            long start = Big(header, 0x340, 4) + BlockSize - 1 & ~(BlockSize - 1L);
            int tableBlocks = Little(header, 0x37C, 2);
            int block = Little(header, 0x37E, 3);
            int best = names.Length;
            int first = 0, size = 0;
            bool consecutive = false;
            for (int i = 0; i < tableBlocks && i < 16; i++)
            {
                byte[] table = ReadAt(package, Offset(start, block), BlockSize);
                for (int at = 0; at < BlockSize; at += EntrySize)
                {
                    int length = table[at + 0x28] & 0x3F;
                    bool folder = (table[at + 0x28] & 0x80) != 0;
                    bool root = Big(table, at + 0x32, 2) == 0xFFFF;
                    if (length == 0 || length > 0x28 || folder || !root)
                    {
                        continue;
                    }
                    string entry = Encoding.ASCII.GetString(table, at, length);
                    int index = Array.FindIndex(names, n => string.Equals(n, entry, StringComparison.OrdinalIgnoreCase));
                    long bytes = Big(table, at + 0x34, 4);
                    if (index >= 0 && index < best && bytes > 0 && bytes <= MaxFile)
                    {
                        best = index;
                        first = Little(table, at + 0x2F, 3);
                        size = (int)bytes;
                        consecutive = (table[at + 0x28] & 0x40) != 0;
                    }
                }
                if (i + 1 < tableBlocks)
                {
                    block = Next(package, start, block);
                }
            }
            if (best == names.Length)
            {
                return null;
            }
            name = names[best];
            return ReadFile(package, start, first, size, consecutive);
        }

        private static byte[] ReadFile(Stream package, long start, int block, int size, bool consecutive)
        {
            byte[] file = new byte[size];
            for (int have = 0; have < size; have += BlockSize)
            {
                package.Position = Offset(start, block);
                Fill(package, file, have, Math.Min(BlockSize, size - have));
                if (have + BlockSize < size)
                {
                    block = consecutive ? block + 1 : Next(package, start, block);
                }
            }
            return file;
        }

        // Where a block is: after the tables of hashes before it, one for each 170 blocks, and one for each 170 of
        // those from the second on.
        private static long Offset(long start, int block)
        {
            long tables = block / BlocksPerTable + 1;
            if (block >= BlocksPerTable)
            {
                tables += block / (BlocksPerTable * BlocksPerTable) + 1;
            }
            return start + (block + tables) * BlockSize;
        }

        // The block after one in its file, which is with its hash, in the table before its 170.
        private static int Next(Stream package, long start, int block)
        {
            int index = block % BlocksPerTable;
            byte[] next = ReadAt(package, Offset(start, block - index) - BlockSize + index * HashSize + 0x15, 3);
            return (int)Big(next, 0, 3);
        }

        // The front of a whole wrap, as Aurora's covers are; anything not wider than it's high as it is.
        private static ArtImage Front(byte[] file)
        {
            if (file == null)
            {
                return null;
            }
            // The size is in the file's first bytes: a cover that is the front alone, as most are, isn't decoded here
            // only to be decoded again for the screen.
            int knownWidth, knownHeight;
            if (ImageSize.Read(file, out knownWidth, out knownHeight) && AuroraAsset.FrontOf(knownWidth, knownHeight) == 0)
            {
                return file;
            }
            BitmapImage wrap = new BitmapImage();
            wrap.SetSource(new MemoryStream(file));
            try
            {
                int left = AuroraAsset.FrontOf(wrap.PixelWidth, wrap.PixelHeight);
                if (left == 0)
                {
                    return file;
                }
                int[] all = new WriteableBitmap(wrap).Pixels;
                int width = wrap.PixelWidth - left;
                int[] front = ArtImage.Rent(width * wrap.PixelHeight);
                for (int y = 0; y < wrap.PixelHeight; y++)
                {
                    Array.Copy(all, y * wrap.PixelWidth + left, front, y * width, width);
                }
                return new ArtImage(front, width, wrap.PixelHeight, true);
            }
            finally
            {
                // The decoded wrap was for its pixels alone.
                if (wrap.Bitmap != null)
                {
                    wrap.Bitmap.Dispose();
                }
            }
        }

        private static byte[] ReadAt(Stream package, long position, int count)
        {
            byte[] data = new byte[count];
            package.Position = position;
            Fill(package, data, 0, count);
            return data;
        }

        private static void Fill(Stream package, byte[] data, int at, int count)
        {
            while (count > 0)
            {
                int read = package.Read(data, at, count);
                if (read <= 0)
                {
                    throw new EndOfStreamException("The package ends early.");
                }
                at += read;
                count -= read;
            }
        }

        private static long Big(byte[] data, int at, int bytes)
        {
            long value = 0;
            for (int i = 0; i < bytes; i++)
            {
                value = value << 8 | data[at + i];
            }
            return value;
        }

        private static int Little(byte[] data, int at, int bytes)
        {
            int value = 0;
            for (int i = 0; i < bytes; i++)
            {
                value |= data[at + i] << 8 * i;
            }
            return value;
        }
    }
}
