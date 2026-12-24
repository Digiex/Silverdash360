using System;
using System.IO;
using System.Text;
using Silverdash360.Core;
using Silverlight360;

namespace Silverdash360.Services.Files
{
    /// <summary>
    /// An executable's icon, for the file browser and titles with no other
    /// picture. An XEX keeps it in a resource named after its title ID: a
    /// small database, whose image 0x8000 is the title's, a PNG.
    ///
    /// Read from the file as it is, so only from an executable that's neither
    /// encrypted nor packed, as homebrew built with the Xbox 360 ADK is.
    /// Games are both, but a disc has their picture in a package beside the
    /// executable, nxeart.
    /// </summary>
    public static class XexIcon
    {
        private const uint Magic = 0x58455832; // "XEX2"
        private const uint DatabaseMagic = 0x58444246; // "XDBF"
        private const uint PngMagic = 0x89504E47;
        private const uint ResourceInfoKey = 0x000002FF;
        private const uint FileFormatKey = 0x000003FF;
        private const uint ImageBaseKey = 0x00010201;
        private const uint ExecutionInfoKey = 0x00040006;
        private const int BasicCompression = 1;
        private const int ImageNamespace = 2;
        private const uint TitleImage = 0x8000;
        // More than any XEX's headers up to the ones read here, a database's list of entries and an icon take.
        private const int MaxHeaders = 0x10000;
        private const int MaxEntries = 0x4000;
        private const int MaxIcon = 0x20000;
        private const string DiscArt = "nxeart";

        /// <summary>The icon of the executable at path, a PNG, or null for one that has none to read.</summary>
        public static byte[] Read(XboxFileSystem files, string path)
        {
            try
            {
                try
                {
                    using (KernelFile file = files.OpenRead(path))
                    {
                        byte[] icon = Read(file);
                        if (icon != null)
                        {
                            return icon;
                        }
                    }
                }
                catch (Exception e)
                {
                    // An executable that can't be read through may still have its picture beside it.
                    Log.Write("No icon in {0}: {1}", path, e.Message);
                }
                string art = path.Substring(0, path.LastIndexOf('/') + 1) + DiscArt;
                return files.Stat(art) != null ? PackageHeader.ReadThumbnail(files, art) : null;
            }
            catch (Exception e)
            {
                // A damaged file, or one that went away.
                Log.Write("No icon from {0}: {1}", path, e.Message);
                return null;
            }
        }

        private static byte[] Read(KernelFile file)
        {
            Reader start = At(file, 0, 0x18);
            if (start == null || start.U32(0) != Magic)
            {
                return null;
            }
            uint headerSize = start.U32(8);
            Reader headers = At(file, 0, (int)Math.Min(headerSize, MaxHeaders));
            if (headers == null)
            {
                return null;
            }
            uint resources = 0, format = 0, imageBase = 0, execution = 0;
            uint count = headers.U32(0x14);
            for (int i = 0; i < count; i++)
            {
                uint value = headers.U32(0x1C + i * 8);
                switch (headers.U32(0x18 + i * 8))
                {
                    case ResourceInfoKey: resources = value; break;
                    case FileFormatKey: format = value; break;
                    case ImageBaseKey: imageBase = value; break;
                    case ExecutionInfoKey: execution = value; break;
                }
            }
            if (resources == 0 || format == 0 || execution == 0)
            {
                return null;
            }

            // Each resource: an eight-character name, its address and its size. The icon's is named after the title.
            string name = headers.U32((int)execution + 0xC).ToString("X8");
            uint address = 0, size = 0;
            for (int at = (int)resources + 4; at + 16 <= resources + headers.U32((int)resources); at += 16)
            {
                if (string.Equals(headers.Text(at, 8), name, StringComparison.OrdinalIgnoreCase))
                {
                    address = headers.U32(at + 8);
                    size = headers.U32(at + 12);
                }
            }
            long offset = address < imageBase ? -1 : Stored(headers, (int)format, address - imageBase, size);
            if (size < 24 || offset < 0)
            {
                return null;
            }
            return TitleIcon(file, headerSize + offset, size);
        }

        // Where the file has the image's bytes at a place, after its headers; -1 when they're encrypted, packed or zeros
        // it leaves out. The format is a size, encryption and compression (16 bits each), then for the basic compression
        // the runs of the image: the bytes stored, and the zeros after them.
        private static long Stored(Reader headers, int format, uint place, uint size)
        {
            uint kind = headers.U32(format + 4);
            if (kind == 0)
            {
                return place;
            }
            if (kind != BasicCompression)
            {
                return -1;
            }
            long image = 0, stored = 0;
            for (int at = format + 8; at + 8 <= format + headers.U32(format); at += 8)
            {
                uint data = headers.U32(at);
                if (place >= image && place + (long)size <= image + data)
                {
                    return stored + (place - image);
                }
                image += data + (long)headers.U32(at + 4);
                stored += data;
            }
            return -1;
        }

        // The title's image in the database: a header, entries of 18 bytes (a namespace, a 64-bit ID, and where the
        // data is and its size), the list of free space at 8 bytes each, then the data.
        private static byte[] TitleIcon(KernelFile file, long offset, uint size)
        {
            Reader header = At(file, offset, 24);
            if (header == null || header.U32(0) != DatabaseMagic)
            {
                return null;
            }
            long data = 24 + 18L * header.U32(8) + 8L * header.U32(16);
            uint used = header.U32(12);
            Reader entries = used > MaxEntries / 18 ? null : At(file, offset + 24, (int)used * 18);
            for (int at = 0; entries != null && at < used * 18; at += 18)
            {
                if (entries.U16(at) != ImageNamespace || entries.U32(at + 2) != 0 || entries.U32(at + 6) != TitleImage)
                {
                    continue;
                }
                long place = data + entries.U32(at + 10);
                uint length = entries.U32(at + 14);
                if (length < 8 || length > MaxIcon || place + length > size)
                {
                    return null;
                }
                Reader icon = At(file, offset + place, (int)length);
                return icon != null && icon.U32(0) == PngMagic ? icon.Bytes : null;
            }
            return null;
        }

        // Bytes of the file, or null when it ends before them.
        private static Reader At(KernelFile file, long offset, int length)
        {
            if (length <= 0)
            {
                return null;
            }
            using (NativeBuffer buffer = new NativeBuffer(length))
            {
                return file.Read(buffer, length, offset) < length ? null : new Reader(buffer.Slice(0, length));
            }
        }

        // Big-endian numbers. A place past the end throws, which Read above takes as a damaged file.
        private sealed class Reader
        {
            public readonly byte[] Bytes;

            public Reader(byte[] bytes)
            {
                Bytes = bytes;
            }

            public uint U16(int at)
            {
                return (uint)(Bytes[at] << 8 | Bytes[at + 1]);
            }

            public uint U32(int at)
            {
                return U16(at) << 16 | U16(at + 2);
            }

            public string Text(int at, int length)
            {
                return Encoding.UTF8.GetString(Bytes, at, length).TrimEnd('\0');
            }
        }
    }
}
