using System;
using System.IO;
using System.Runtime.InteropServices;
using Silverdash360.Model;
using SkiaSharp;

namespace Silverdash360.Services
{
    /// <summary>
    /// Pictures of a PC's games and apps, after the ones in a Silverdash360Art
    /// folder (CustomArt): the launcher's own for a source's game (Steam's
    /// cover and backdrop, a packaged app's logo), and the icon Windows shows
    /// for a program or shortcut.
    /// </summary>
    public static class PcArt
    {
        private const int IconSize = 256;
        private const int SmallIconSize = 48;

        /// <summary>One of the title's pictures (CustomArt.BoxArt, Background or Icon), or null.</summary>
        public static byte[] Image(TitleEntry title, string file)
        {
            foreach (ExecutableItem executable in title.Executables)
            {
                Sources.PcGame game = ExecutableScanner.GameOf(executable);
                byte[] picture = game == null
                    ? (file == CustomArt.Icon ? Icon(executable.DevicePath) : null)
                    : file == CustomArt.BoxArt ? Read(game.Cover)
                    : file == CustomArt.Background ? Read(game.Background)
                    : Read(game.Icon) ?? (game.IconProgram != null ? Icon(game.IconProgram) : null);
                if (picture != null)
                {
                    return picture;
                }
            }
            return null;
        }

        // A launcher's picture file; null when there's none, or it can't be read.
        private static byte[] Read(string file)
        {
            try
            {
                return file != null && File.Exists(file) && new FileInfo(file).Length <= TitleOptions.MaxPictureSize ? File.ReadAllBytes(file) : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>What Explorer calls a drive or folder, such as "Local Disk (C:)"; null when it doesn't say.</summary>
        public static string DisplayName(string path)
        {
            FileInformation information = new FileInformation();
            return SHGetFileInfo(path, 0, ref information, Marshal.SizeOf<FileInformation>(), 0x200 /* SHGFI_DISPLAYNAME */) != IntPtr.Zero &&
                   !string.IsNullOrEmpty(information.DisplayName)
                ? information.DisplayName : null;
        }

        /// <summary>A program's or shortcut's icon as a PNG, or null.</summary>
        public static byte[] Icon(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }
            Guid id = typeof(IShellItemImageFactory).GUID;
            IShellItemImageFactory item;
            if (SHCreateItemFromParsingName(path, IntPtr.Zero, ref id, out item) != 0 || item == null)
            {
                return null;
            }
            try
            {
                // A program with no large icon gets its small one in the middle of an empty square.
                return Icon(item, IconSize) ?? Icon(item, SmallIconSize);
            }
            finally
            {
                Marshal.ReleaseComObject(item);
            }
        }

        // The icon at a size as a PNG; null when there's none, or only a small one in the middle.
        private static byte[] Icon(IShellItemImageFactory item, int size)
        {
            IntPtr bitmap = IntPtr.Zero;
            try
            {
                // SIIGBF_ICONONLY: the icon, not a preview of the file.
                return item.GetImage(new Size { Width = size, Height = size }, 4, out bitmap) == 0 ? Png(bitmap) : null;
            }
            finally
            {
                if (bitmap != IntPtr.Zero)
                {
                    DeleteObject(bitmap);
                }
            }
        }

        private static byte[] Png(IntPtr bitmap)
        {
            Dib dib = new Dib();
            if (GetObject(bitmap, Marshal.SizeOf<Dib>(), ref dib) == 0 || dib.BitsPixel != 32 || dib.Width <= 0 || dib.Height <= 0)
            {
                return null;
            }
            BitmapInfo info = new BitmapInfo
            {
                Size = 40, Width = dib.Width, Height = -dib.Height /* top row first */, Planes = 1, BitCount = 32,
            };
            byte[] pixels = new byte[dib.Width * dib.Height * 4];
            IntPtr screen = GetDC(IntPtr.Zero);
            try
            {
                if (GetDIBits(screen, bitmap, 0, (uint)dib.Height, pixels, ref info, 0) == 0)
                {
                    return null;
                }
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, screen);
            }
            if (dib.Width == IconSize && IsPadded(pixels, dib.Width, dib.Height))
            {
                return null;
            }
            GCHandle pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            try
            {
                SKImageInfo shape = new SKImageInfo(dib.Width, dib.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
                using (SKImage image = SKImage.FromPixelCopy(shape, pinned.AddrOfPinnedObject()))
                using (SKData png = image.Encode(SKEncodedImageFormat.Png, 100))
                {
                    return png.ToArray();
                }
            }
            finally
            {
                pinned.Free();
            }
        }

        // Whether only the middle half has a picture. Windows may draw a frame at the edges, which doesn't count.
        private static bool IsPadded(byte[] pixels, int width, int height)
        {
            const int frame = 8;
            for (int y = frame; y < height - frame; y++)
            {
                for (int x = frame; x < width - frame; x++)
                {
                    bool middle = x >= width / 4 && x < width * 3 / 4 && y >= height / 4 && y < height * 3 / 4;
                    if (!middle && pixels[(y * width + x) * 4 + 3] != 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Size
        {
            public int Width;
            public int Height;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Dib
        {
            public int Type;
            public int Width;
            public int Height;
            public int WidthBytes;
            public ushort Planes;
            public ushort BitsPixel;
            public IntPtr Bits;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct BitmapInfo
        {
            public int Size;
            public int Width;
            public int Height;
            public ushort Planes;
            public ushort BitCount;
            public uint Compression;
            public uint SizeImage;
            public int XPelsPerMeter;
            public int YPelsPerMeter;
            public uint ColorsUsed;
            public uint ColorsImportant;
            public uint Color;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct FileInformation
        {
            public IntPtr Icon;
            public int IconIndex;
            public uint Attributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string DisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string TypeName;
        }

        [ComImport, Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IShellItemImageFactory
        {
            [PreserveSig] int GetImage(Size size, int flags, out IntPtr bitmap);
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHCreateItemFromParsingName(string path, IntPtr context, ref Guid id, out IShellItemImageFactory item);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SHGetFileInfo(string path, uint attributes, ref FileInformation information, int size, uint flags);

        [DllImport("gdi32.dll")] private static extern int GetObject(IntPtr handle, int size, ref Dib dib);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr handle);
        [DllImport("gdi32.dll")] private static extern int GetDIBits(IntPtr context, IntPtr bitmap, uint start, uint lines, byte[] bits, ref BitmapInfo info, uint usage);
        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr window);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr window, IntPtr context);
    }
}
