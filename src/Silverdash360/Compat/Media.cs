// The few System.Windows.Media names Silverdash's shared services use, on Avalonia: a colour, an image the pages can
// show (ImageSource.Image), and the per-frame event (the kit's XboxApp.Frame). Only what the shared code calls.
using System;

namespace System.Windows.Media
{
    /// <summary>Silverlight's colour: four bytes, ARGB.</summary>
    public struct Color : IEquatable<Color>
    {
        public byte A { get; set; }
        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }

        public static Color FromArgb(byte a, byte r, byte g, byte b)
        {
            return new Color { A = a, R = r, G = g, B = b };
        }

        public static implicit operator Avalonia.Media.Color(Color c) => Avalonia.Media.Color.FromArgb(c.A, c.R, c.G, c.B);

        public static implicit operator Color(Avalonia.Media.Color c) => FromArgb(c.A, c.R, c.G, c.B);

        public bool Equals(Color other) => A == other.A && R == other.R && G == other.G && B == other.B;
        public override bool Equals(object obj) => obj is Color other && Equals(other);
        public override int GetHashCode() => (A << 24) | (R << 16) | (G << 8) | B;
        public static bool operator ==(Color a, Color b) => a.Equals(b);
        public static bool operator !=(Color a, Color b) => !a.Equals(b);
        public override string ToString() => $"#{A:X2}{R:X2}{G:X2}{B:X2}";
    }

    public static class Colors
    {
        public static Color White => Color.FromArgb(0xFF, 0xFF, 0xFF, 0xFF);
        public static Color Black => Color.FromArgb(0xFF, 0, 0, 0);
        public static Color Transparent => Color.FromArgb(0, 0xFF, 0xFF, 0xFF);
    }

    /// <summary>
    /// An image the services hand the pages. It is an Avalonia image itself, drawing Image, so an Image control's
    /// Source takes it as Silverlight's did.
    /// </summary>
    public abstract class ImageSource : Avalonia.Media.IImage
    {
        public abstract Avalonia.Media.IImage Image { get; }

        public Avalonia.Size Size => Image?.Size ?? default;

        public void Draw(Avalonia.Media.DrawingContext context, Avalonia.Rect sourceRect, Avalonia.Rect destRect)
        {
            Image?.Draw(context, sourceRect, destRect);
        }
    }

    /// <summary>Once a frame, on the UI thread, before the frame renders.</summary>
    public static class CompositionTarget
    {
        private static EventHandler rendering;
        private static bool hooked;

        public static event EventHandler Rendering
        {
            add
            {
                rendering += value;
                if (!hooked)
                {
                    hooked = true;
                    Adk360.Platform.XboxApp.Frame += () => rendering?.Invoke(null, EventArgs.Empty);
                }
            }
            remove { rendering -= value; }
        }
    }
}
