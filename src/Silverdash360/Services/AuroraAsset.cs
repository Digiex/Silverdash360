using System;
using System.Buffers.Binary;
using System.IO;

namespace Silverdash360.Services
{
    /// <summary>
    /// The pictures in one of Aurora's .asset files: a 2048-byte header with a
    /// table of 25 textures, then the textures with something in them, one
    /// after another in the table's order. Each table entry is its offset
    /// (not always right, so not used), its size, a word of no use, and the
    /// 52 bytes that describe the texture to the console's GPU: its size,
    /// format and pitch. Aurora writes them untiled, as DXT4 or, picked in the
    /// asset editor, uncompressed. Everything is big-endian. The layout is as
    /// the Aurora Asset Editor has it
    /// (https://github.com/XboxUnity/AuroraAssetEditor, public domain).
    /// </summary>
    public static class AuroraAsset
    {
        // The entries read.
        public const int Icon = 0;
        public const int Cover = 2;
        public const int Background = 4;

        private const uint Magic = 0x52584541; // RXEA
        private const int HeaderSize = 2048;
        private const int TableStart = 20;
        private const int EntrySize = 64;
        private const int TextureStart = 12;

        private const int FormatArgb = 0x06;
        private const int FormatDxt1 = 0x12;
        private const int FormatDxt45 = 0x14;
        private const int BytesSwappedIn16 = 1;
        private const int BytesSwappedIn32 = 2;
        private const int MaxSide = 2048;

        // A case's front as a part of its height, for a cover of a whole
        // wrap: the back, the spine and the front, 900 by 600.
        private const double FrontWidth = 0.71;

        /// <summary>
        /// One of a file's pictures, or null when it has none there or it's in
        /// a form Aurora doesn't write. Of a cover it's the case's front. half
        /// gives it at half its size, each pixel the mean of four.
        /// </summary>
        public static ArtImage Read(Stream file, int entry, bool half)
        {
            byte[] header = new byte[HeaderSize];
            if (!Fill(file, header, header.Length) || Word(header, 0) != Magic || Word(header, 4) != 1)
            {
                return null;
            }
            long start = HeaderSize;
            for (int i = 0; i < entry; i++)
            {
                start += Word(header, TableStart + i * EntrySize + 4);
            }
            int at = TableStart + entry * EntrySize;
            uint size = Word(header, at + 4);
            if (size == 0 || start + size > file.Length)
            {
                return null;
            }
            at += TextureStart;
            uint pitchWord = Word(header, at + 7 * 4);
            uint formatWord = Word(header, at + 8 * 4);
            uint sizeWord = Word(header, at + 9 * 4);
            int width = (int)(sizeWord & 0x1FFF) + 1;
            int height = (int)(sizeWord >> 13 & 0x1FFF) + 1;
            int pitch = (int)(pitchWord >> 22 & 0x1FF) * 32;
            int format = (int)(formatWord & 0x3F);
            int swapped = (int)(formatWord >> 6 & 3);
            bool compressed = format == FormatDxt1 || format == FormatDxt45;
            if (pitchWord >> 31 != 0 || width > MaxSide || height > MaxSide || pitch < width ||
                !(compressed ? swapped == BytesSwappedIn16 : format == FormatArgb && swapped == BytesSwappedIn32))
            {
                return null;
            }
            // Four lines at a time: a row of DXT blocks, or as many lines of pixels. A side that isn't a multiple of
            // four loses its last pixels, so that no pixel has to be checked for being outside.
            int blockBytes = format == FormatDxt45 ? 16 : 8;
            int rowBytes = compressed ? pitch / 4 * blockBytes : pitch * 4 * 4;
            // The front, from the first whole block of it.
            int left = entry == Cover ? FrontOf(width, height) : 0;
            int wide = (width - left) / 4 * 4;
            int high = height / 4 * 4;
            // The last row may end with its last pixel.
            int lastBytes = compressed ? width / 4 * blockBytes : pitch * 4 * 3 + width * 4;
            if (wide == 0 || high == 0 || (long)rowBytes * (high / 4 - 1) + lastBytes > size)
            {
                return null;
            }
            int step = half ? 2 : 1;
            // Borrowed: a cover's pixels are a quarter megabyte, a large object to the collector, and one is made for
            // every tile (ArtImage.Release gives them back once the image is made).
            int[] pixels = ArtImage.Rent(wide / step * (high / step));
            byte[] row = new byte[rowBytes];
            int[] block = new int[16];
            int[] colors = new int[4];
            int[] alphas = new int[8];
            file.Position = start;
            for (int y = 0; y < high; y += 4)
            {
                if (!Fill(file, row, y + 4 < high ? rowBytes : lastBytes))
                {
                    return null;
                }
                for (int x = 0; x < wide; x += 4)
                {
                    int from = (left + x) / 4 * blockBytes;
                    if (format == FormatDxt45)
                    {
                        ReadColors(row, from + 8, true, colors, block);
                        ReadAlpha(row, from, alphas, block);
                    }
                    else if (format == FormatDxt1)
                    {
                        ReadColors(row, from, false, colors, block);
                    }
                    else
                    {
                        for (int i = 0; i < 16; i++)
                        {
                            block[i] = Premultiplied((int)Word(row, (i / 4 * pitch + left + x + i % 4) * 4));
                        }
                    }
                    Put(block, pixels, wide / step, x, y, half);
                }
            }
            return new ArtImage(pixels, wide / step, high / step, true);
        }

        /// <summary>Where the front starts on a cover, a multiple of four: 0 for one that isn't a whole wrap.</summary>
        public static int FrontOf(int width, int height)
        {
            return width > height ? (width - (int)(height * FrontWidth) + 3) / 4 * 4 : 0;
        }

        // A block's 16 pixels, opaque but for DXT1's transparent ones: two
        // 5:6:5 colours, two between them, and two bits a pixel.
        private static void ReadColors(byte[] data, int at, bool four, int[] colors, int[] block)
        {
            int c0 = data[at] << 8 | data[at + 1];
            int c1 = data[at + 2] << 8 | data[at + 3];
            int r0 = Wide5(c0 >> 11), g0 = Wide6(c0 >> 5 & 63), b0 = Wide5(c0 & 31);
            int r1 = Wide5(c1 >> 11), g1 = Wide6(c1 >> 5 & 63), b1 = Wide5(c1 & 31);
            colors[0] = Opaque(r0, g0, b0);
            colors[1] = Opaque(r1, g1, b1);
            if (four || c0 > c1)
            {
                colors[2] = Opaque((2 * r0 + r1) / 3, (2 * g0 + g1) / 3, (2 * b0 + b1) / 3);
                colors[3] = Opaque((r0 + 2 * r1) / 3, (g0 + 2 * g1) / 3, (b0 + 2 * b1) / 3);
            }
            else
            {
                colors[2] = Opaque((r0 + r1) / 2, (g0 + g1) / 2, (b0 + b1) / 2);
                colors[3] = 0;
            }
            // The first pixel is in the lowest bits; each pair of bytes is swapped.
            int bits = data[at + 6] << 24 | data[at + 7] << 16 | data[at + 4] << 8 | data[at + 5];
            for (int i = 0; i < 16; i++)
            {
                block[i] = colors[bits & 3];
                bits >>= 2;
            }
        }

        // Puts a block's alpha in: two values, six between them (or four, none
        // and full), and three bits a pixel. The colours are premultiplied
        // already (DXT4), as an ArtImage's are.
        private static void ReadAlpha(byte[] data, int at, int[] alphas, int[] block)
        {
            int a0 = data[at + 1];
            int a1 = data[at];
            if (a0 == 255 && a1 == 255 &&
                (data[at + 2] | data[at + 3] | data[at + 4] | data[at + 5] | data[at + 6] | data[at + 7]) == 0)
            {
                return;
            }
            alphas[0] = a0;
            alphas[1] = a1;
            if (a0 > a1)
            {
                for (int i = 1; i < 7; i++)
                {
                    alphas[i + 1] = ((7 - i) * a0 + i * a1) / 7;
                }
            }
            else
            {
                for (int i = 1; i < 5; i++)
                {
                    alphas[i + 1] = ((5 - i) * a0 + i * a1) / 5;
                }
                alphas[6] = 0;
                alphas[7] = 255;
            }
            // Eight pixels in each 24 bits.
            int bits = data[at + 5] << 16 | data[at + 2] << 8 | data[at + 3];
            for (int i = 0; i < 16; i++)
            {
                if (i == 8)
                {
                    bits = data[at + 6] << 16 | data[at + 7] << 8 | data[at + 4];
                }
                int alpha = alphas[bits & 7];
                bits >>= 3;
                if (alpha != 255)
                {
                    // A colour is never more than its alpha.
                    int color = block[i];
                    block[i] = alpha << 24 | Math.Min(color >> 16 & 0xFF, alpha) << 16 |
                               Math.Min(color >> 8 & 0xFF, alpha) << 8 | Math.Min(color & 0xFF, alpha);
                }
            }
        }

        // Puts a block in the picture, whole or as the four means of its
        // corners. Two channels are added up at a time, 16 bits apart.
        private static void Put(int[] block, int[] pixels, int stride, int x, int y, bool half)
        {
            if (!half)
            {
                for (int i = 0; i < 16; i++)
                {
                    pixels[(y + (i >> 2)) * stride + x + (i & 3)] = block[i];
                }
                return;
            }
            const uint Channels = 0x00FF00FF;
            const uint Round = 0x00020002;
            for (int corner = 0; corner < 4; corner++)
            {
                int from = (corner >> 1) * 8 + (corner & 1) * 2;
                uint a = (uint)block[from], b = (uint)block[from + 1], c = (uint)block[from + 4], d = (uint)block[from + 5];
                uint low = (a & Channels) + (b & Channels) + (c & Channels) + (d & Channels) + Round;
                uint high = (a >> 8 & Channels) + (b >> 8 & Channels) + (c >> 8 & Channels) + (d >> 8 & Channels) + Round;
                pixels[(y / 2 + (corner >> 1)) * stride + x / 2 + (corner & 1)] =
                    (int)(low >> 2 & Channels | (high >> 2 & Channels) << 8);
            }
        }

        private static int Premultiplied(int argb)
        {
            int alpha = argb >> 24 & 0xFF;
            return alpha == 255 ? argb
                : alpha << 24 | (argb >> 16 & 0xFF) * alpha / 255 << 16 | (argb >> 8 & 0xFF) * alpha / 255 << 8 |
                  (argb & 0xFF) * alpha / 255;
        }

        private static int Wide5(int value)
        {
            return value << 3 | value >> 2;
        }

        private static int Wide6(int value)
        {
            return value << 2 | value >> 4;
        }

        private static int Opaque(int r, int g, int b)
        {
            return 0xFF << 24 | r << 16 | g << 8 | b;
        }

        private static uint Word(byte[] data, int at)
        {
            return BinaryPrimitives.ReadUInt32BigEndian(new ReadOnlySpan<byte>(data, at, 4));
        }

        private static bool Fill(Stream file, byte[] buffer, int count)
        {
            for (int have = 0; have < count;)
            {
                int read = file.Read(buffer, have, count - have);
                if (read <= 0)
                {
                    return false;
                }
                have += read;
            }
            return true;
        }
    }

    /// <summary>
    /// A picture read for the screen, waiting to be made a bitmap: a PNG's or
    /// a JPEG's bytes, or pixels, premultiplied ARGB.
    /// </summary>
    public sealed class ArtImage
    {
        public readonly byte[] File;
        public readonly int[] Pixels;
        public readonly int Width;
        public readonly int Height;

        private ArtImage(byte[] file)
        {
            File = file;
        }

        private readonly bool rented;
        private int released;

        /// <summary>Pixels may be longer than Width times Height when rented is set (see Rent).</summary>
        public ArtImage(int[] pixels, int width, int height, bool rented = false)
        {
            Pixels = pixels;
            Width = width;
            Height = height;
            this.rented = rented;
        }

        // A pool of its own, which keeps four arrays a size up to 256 by 256 pixels (2 MB at most) and lets larger ones
        // go: the shared pool keeps what it is given back for each thread and core, 32 arrays a size and core.
        private static readonly System.Buffers.ArrayPool<int> Pool = System.Buffers.ArrayPool<int>.Create(1 << 16, 4);

        /// <summary>
        /// An array of at least count pixels, cleared, from the pool: arrays this size are large objects, which
        /// only a collection of the whole heap frees, and a shelf's first scroll made hundreds. Pass true to the
        /// constructor, and Release gives it back.
        /// </summary>
        public static int[] Rent(int count)
        {
            int[] pixels = Pool.Rent(count);
            Array.Clear(pixels, 0, count);
            return pixels;
        }

        /// <summary>Gives rented pixels back, once: they mustn't be read after this.</summary>
        public void Release()
        {
            if (rented && System.Threading.Interlocked.Exchange(ref released, 1) == 0)
            {
                Pool.Return(Pixels);
            }
        }

        /// <summary>A file's bytes, or null for none.</summary>
        public static implicit operator ArtImage(byte[] file)
        {
            return file != null ? new ArtImage(file) : null;
        }
    }
}
