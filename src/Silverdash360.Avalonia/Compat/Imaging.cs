// Silverlight's bitmaps as Silverdash's shared services use them, on Avalonia's: a decoded image (BitmapImage), and
// one made from pixels (WriteableBitmap, its Pixels premultiplied ARGB ints as Silverlight's).
using System;
using System.Buffers.Binary;
using System.IO;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Platform;
using AvaloniaBitmap = Avalonia.Media.Imaging.Bitmap;
using AvaloniaWriteableBitmap = Avalonia.Media.Imaging.WriteableBitmap;

namespace System.Windows.Media.Imaging
{
    public abstract class BitmapSource : ImageSource
    {
        public abstract int PixelWidth { get; }
        public abstract int PixelHeight { get; }

        /// <summary>The image as Avalonia's bitmap.</summary>
        public abstract AvaloniaBitmap Bitmap { get; }

        public override Avalonia.Media.IImage Image => Bitmap;

        /// <summary>The pixels as premultiplied ARGB ints.</summary>
        internal static int[] ReadPixels(AvaloniaBitmap bitmap)
        {
            int width = bitmap.PixelSize.Width;
            int height = bitmap.PixelSize.Height;
            byte[] bytes = new byte[width * height * 4];
            GCHandle pin = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            try
            {
                bitmap.CopyPixels(new PixelRect(0, 0, width, height), pin.AddrOfPinnedObject(), bytes.Length, width * 4);
            }
            finally
            {
                pin.Free();
            }
            bool rgba = bitmap.Format == PixelFormat.Rgba8888;
            int[] pixels = new int[width * height];
            for (int i = 0, j = 0; i < pixels.Length; i++, j += 4)
            {
                int r = rgba ? bytes[j] : bytes[j + 2];
                int b = rgba ? bytes[j + 2] : bytes[j];
                pixels[i] = (bytes[j + 3] << 24) | (r << 16) | (bytes[j + 1] << 8) | b;
            }
            return pixels;
        }
    }

    /// <summary>An image decoded from a file's bytes (PNG, JPEG).</summary>
    public class BitmapImage : BitmapSource
    {
        private AvaloniaBitmap bitmap;

        public void SetSource(Stream stream)
        {
            bitmap = new AvaloniaBitmap(stream);
        }

        public override int PixelWidth => bitmap?.PixelSize.Width ?? 0;
        public override int PixelHeight => bitmap?.PixelSize.Height ?? 0;
        public override AvaloniaBitmap Bitmap => bitmap;
    }

    /// <summary>An image from pixels: set Pixels, then Invalidate to show them.</summary>
    public class WriteableBitmap : BitmapSource
    {
        private readonly int width;
        private readonly int height;
        private AvaloniaWriteableBitmap bitmap;

        public WriteableBitmap(int width, int height)
        {
            this.width = width;
            this.height = height;
            Pixels = new int[width * height];
        }

        /// <summary>A copy of another image's pixels.</summary>
        public WriteableBitmap(BitmapSource source)
        {
            width = source.PixelWidth;
            height = source.PixelHeight;
            Pixels = source.Bitmap != null ? ReadPixels(source.Bitmap) : new int[width * height];
        }

        public int[] Pixels { get; }

        public override int PixelWidth => width;
        public override int PixelHeight => height;

        public override AvaloniaBitmap Bitmap
        {
            get
            {
                if (bitmap == null)
                {
                    Invalidate();
                }
                return bitmap;
            }
        }

        /// <summary>Copies Pixels into the image shown.</summary>
        public void Invalidate()
        {
            bitmap ??= new AvaloniaWriteableBitmap(new PixelSize(width, height), new Vector(96, 96), PixelFormat.Bgra8888,
                                                   AlphaFormat.Premul);
            using ILockedFramebuffer frame = bitmap.Lock();
            if (BitConverter.IsLittleEndian && frame.RowBytes == width * 4)
            {
                Marshal.Copy(Pixels, 0, frame.Address, Pixels.Length);
                return;
            }
            // Big-endian (the console): 0xAARRGGBB is A, R, G, B in memory, so each is turned to B, G, R, A.
            int[] row = new int[width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int argb = Pixels[y * width + x];
                    row[x] = BitConverter.IsLittleEndian ? argb : BinaryPrimitives.ReverseEndianness(argb);
                }
                Marshal.Copy(row, 0, frame.Address + y * frame.RowBytes, width);
            }
        }
    }
}
