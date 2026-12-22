// A box front in a cover tile, whatever its shape.
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Silverdash360.Controls
{
    /// <summary>
    /// A box front in a tile of another shape. The console's name runs along
    /// a box's top, so that's never cut: a taller picture fills the tile and
    /// loses its bottom, which the title's name covers anyway. A wider one
    /// fills it too where that takes no more than a sliver off its sides, and
    /// is shown whole otherwise, on the tile's own colour above the name.
    /// (An Image with UniformToFill cuts a tall picture at both ends however
    /// it's aligned: it centres the picture in what it's given.)
    /// </summary>
    public sealed class CoverArt : Control
    {
        // How much of a wider picture's width may go, both sides together.
        private const double Sliver = 0.1;

        // The bottom of the tile, where the title's name is.
        private const double CaptionHeight = 66;

        private IImage source;

        public CoverArt()
        {
            IsHitTestVisible = false;
        }

        public IImage Source
        {
            get { return source; }
            set
            {
                if (source != value)
                {
                    source = value;
                    InvalidateVisual();
                }
            }
        }

        // Fills its cell without sizing it.
        protected override Size MeasureOverride(Size availableSize)
        {
            return default(Size);
        }

        public override void Render(DrawingContext context)
        {
            Rect from, to;
            if (source != null && Fit(source.Size, Bounds.Size, out from, out to))
            {
                context.DrawImage(source, from, to);
            }
        }

        /// <summary>The part of a picture that's shown, and where in the tile.</summary>
        public static bool Fit(Size picture, Size tile, out Rect from, out Rect to)
        {
            from = to = default(Rect);
            if (!(picture.Width > 0 && picture.Height > 0 && tile.Width > 0 && tile.Height > 0))
            {
                return false;
            }
            double across = tile.Width / picture.Width;
            double down = tile.Height / picture.Height;
            if (across >= down)
            {
                from = new Rect(0, 0, picture.Width, tile.Height / across);
                to = new Rect(tile);
                return true;
            }
            double shown = tile.Width / down;
            if (shown >= picture.Width * (1 - Sliver))
            {
                from = new Rect((picture.Width - shown) / 2, 0, shown, picture.Height);
                to = new Rect(tile);
                return true;
            }
            double height = Math.Round(picture.Height * across);
            double top = Math.Max(0, Math.Round((tile.Height - CaptionHeight - height) / 2));
            from = new Rect(picture);
            to = new Rect(0, top, tile.Width, height);
            return true;
        }
    }
}
