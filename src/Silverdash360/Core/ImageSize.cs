using System;

namespace Silverdash360.Core
{
    /// <summary>A picture file's size in pixels, read from its header: PNG, JPEG, GIF and BMP.</summary>
    public static class ImageSize
    {
        /// <summary>Whether the bytes are a picture whose size was found.</summary>
        public static bool Read(byte[] bytes, out int width, out int height)
        {
            width = height = 0;
            if (bytes.Length < 26)
            {
                return false;
            }
            if (bytes[0] == 0x89 && bytes[1] == 'P')
            {
                width = Big(bytes, 16, 4);
                height = Big(bytes, 20, 4);
            }
            else if (bytes[0] == 'G' && bytes[1] == 'I')
            {
                width = Little(bytes, 6, 2);
                height = Little(bytes, 8, 2);
            }
            else if (bytes[0] == 'B' && bytes[1] == 'M')
            {
                width = Little(bytes, 18, 4);
                // Negative for a picture stored from the top down. The lowest value has no positive, and is no height.
                int stored = Little(bytes, 22, 4);
                height = stored == int.MinValue ? 0 : Math.Abs(stored);
            }
            else if (bytes[0] == 0xFF && bytes[1] == 0xD8)
            {
                ReadJpeg(bytes, out width, out height);
            }
            return width > 0 && height > 0;
        }

        // The frame header (SOF0 to SOF15, but for the three markers among them that are tables), past the segments before it.
        private static void ReadJpeg(byte[] bytes, out int width, out int height)
        {
            width = height = 0;
            int at = 2;
            while (at + 9 < bytes.Length)
            {
                if (bytes[at] != 0xFF)
                {
                    return;
                }
                int marker = bytes[at + 1];
                if (marker == 0xFF)
                {
                    at++;
                    continue;
                }
                if (marker >= 0xC0 && marker <= 0xCF && marker != 0xC4 && marker != 0xC8 && marker != 0xCC)
                {
                    height = Big(bytes, at + 5, 2);
                    width = Big(bytes, at + 7, 2);
                    return;
                }
                // RST0 to RST7, SOI and TEM have no length.
                bool bare = (marker >= 0xD0 && marker <= 0xD8) || marker == 0x01;
                at += bare ? 2 : 2 + Math.Max(2, Big(bytes, at + 2, 2));
            }
        }

        private static int Big(byte[] bytes, int at, int count)
        {
            int value = 0;
            for (int i = 0; i < count; i++)
            {
                value = (value << 8) | bytes[at + i];
            }
            return value;
        }

        private static int Little(byte[] bytes, int at, int count)
        {
            int value = 0;
            for (int i = count - 1; i >= 0; i--)
            {
                value = (value << 8) | bytes[at + i];
            }
            return value;
        }
    }
}
