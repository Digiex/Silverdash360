// The cover a title gets when the Marketplace has
// no box art for it.
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Adk360.Controls;
using Silverdash360.Core;
using Silverdash360.Model;

namespace Silverdash360.Controls
{
    /// <summary>
    /// The cover a title gets when the Marketplace has no box art for it,
    /// after the cases of its kind: a band across the top, coloured and
    /// labelled by what the title comes in (XBOX for an original Xbox game,
    /// XBOX 360, ARCADE, INDIE, DEMO, APP, HOMEBREW), over a dark body with
    /// the title's icon, or its initials when it has none.
    /// </summary>
    public static class Covers
    {
        private sealed class Style
        {
            public string Label;
            public Color Top;
            public Color Bottom;
        }

        private static Style StyleOf(TitleEntry title)
        {
            if (title.IsDisc)
            {
                return new Style { Label = Strings.Get("Controls.Cover.Disc"), Top = Rgb(0xD8, 0xDE, 0xE4), Bottom = Rgb(0x7C, 0x88, 0x94) };
            }
            if (title.Kind == TitleKind.App)
            {
                return new Style { Label = Strings.Get("Controls.Cover.App"), Top = Rgb(0x5C, 0xB8, 0xF7), Bottom = Rgb(0x1E, 0x78, 0xC2) };
            }
            ContentItem launch = title.LaunchItem;
            uint type = launch != null ? launch.Type : 0;
            switch (type)
            {
                case ContentType.XboxOriginalGame:
                    return new Style { Label = "XBOX", Top = Rgb(0x6C, 0xC2, 0x2E), Bottom = Rgb(0x2F, 0x7A, 0x12) };
                case ContentType.ArcadeTitle:
                    return new Style { Label = Strings.Get("Controls.Cover.Arcade"), Top = Rgb(0xF5, 0x9E, 0x3B), Bottom = Rgb(0xC2, 0x5E, 0x0A) };
                case ContentType.Xna:
                case ContentType.CommunityGame:
                    return new Style { Label = Strings.Get("Controls.Cover.Indie"), Top = Rgb(0xA0, 0x7C, 0xE0), Bottom = Rgb(0x5E, 0x3E, 0xA8) };
                case ContentType.GameDemo:
                    return new Style { Label = Strings.Get("Controls.Cover.Demo"), Top = Rgb(0x9A, 0xA8, 0xB6), Bottom = Rgb(0x56, 0x63, 0x70) };
            }
            if (launch == null && title.Executable != null && title.Executable.IsOriginalXbox)
            {
                return new Style { Label = "XBOX", Top = Rgb(0x6C, 0xC2, 0x2E), Bottom = Rgb(0x2F, 0x7A, 0x12) };
            }
            if (launch == null && title.Executables.Count > 0)
            {
#if SILVERDASH_PC
                return new Style { Label = "WINDOWS", Top = Rgb(0x3F, 0xB6, 0xC8), Bottom = Rgb(0x1B, 0x6F, 0x82) };
#else
                return new Style { Label = Strings.Get("Controls.Cover.Homebrew"), Top = Rgb(0x8A, 0x8A, 0x8A), Bottom = Rgb(0x4A, 0x4A, 0x4A) };
#endif
            }
            return new Style { Label = "XBOX 360", Top = Rgb(0x9B, 0xD1, 0x4B), Bottom = Rgb(0x4E, 0x8F, 0x16) };
        }

        /// <summary>
        /// A title's cover, drawn by one control: the body's and the band's
        /// gradients (bitmaps, Gradients), the band's label, and the icon or
        /// the initials. A tile keeps its cover and shows the next title's on
        /// it (Show). One control, not a panel of eight: a shelf scrolling a
        /// step a frame lays out and draws every tile's parts, and the band's
        /// label and the initials were text laid out again for each title
        /// (Xbox360ADK docs/console-runs.md, "A cover drawn whole").
        /// </summary>
        public sealed class Cover
        {
            public readonly Control Root;
            private readonly Face face;

            /// <summary>
            /// A cover; scale sizes the band's text and the initials, 1 for a
            /// cover about 200 pixels wide.
            /// </summary>
            public Cover(double scale)
            {
                face = new Face(scale);
                Root = face;
            }

            /// <summary>Shows a title's cover: its kind's band and its initials, until SetIcon.</summary>
            public void Show(TitleEntry title)
            {
                Style style = StyleOf(title);
                face.Show(
                    Gradients.Vertical(Shade(style.Bottom, 0.45), Shade(style.Bottom, 0.12)),
                    Gradients.Vertical(style.Top, style.Bottom),
                    style.Label,
                    Theme.Initials(title.Name));
            }

            /// <summary>Puts the icon in, in place of the initials.</summary>
            public void SetIcon(System.Windows.Media.ImageSource icon)
            {
                face.SetIcon(icon);
            }
        }

        // The cover's drawing: laid out as the Grid it replaces was (a band
        // over the top 15%, the body under it, its middle clear of the name a
        // tile writes along the bottom), each part on whole pixels.
        private sealed class Face : Control
        {
            private readonly double scale;
            private Avalonia.Media.Imaging.Bitmap body;
            private Avalonia.Media.Imaging.Bitmap band;
            private string label;
            private string initials;
            private IImage icon;

            public Face(double scale)
            {
                this.scale = scale;
                IsHitTestVisible = false;
                RenderOptions.SetBitmapInterpolationMode(this, Avalonia.Media.Imaging.BitmapInterpolationMode.LowQuality);
            }

            public void Show(Avalonia.Media.Imaging.Bitmap body, Avalonia.Media.Imaging.Bitmap band, string label, string initials)
            {
                this.body = body;
                this.band = band;
                this.label = label;
                this.initials = initials;
                icon = null;
                InvalidateVisual();
            }

            public void SetIcon(IImage icon)
            {
                this.icon = icon;
                InvalidateVisual();
            }

            // Fills its cell without sizing it, as the Grid did.
            protected override Size MeasureOverride(Size availableSize)
            {
                return default(Size);
            }

            public override void Render(DrawingContext context)
            {
                double width = Bounds.Width;
                double height = Bounds.Height;
                if (width <= 0 || height <= 0)
                {
                    return;
                }
                double bandHeight = Math.Round(height * 0.15);
                Draw(context, body, new Rect(0, 0, width, height));
                Draw(context, band, new Rect(0, 0, width, bandHeight));
                if (!string.IsNullOrEmpty(label))
                {
                    TextLayout text = Text(label, 18 * scale, FontWeight.Bold);
                    text.Draw(context, new Point(Math.Round(12 * scale), Math.Round((bandHeight - text.Height) / 2)));
                }
                // The body: under the band, its bottom 44 pixels (scaled) left to the tile's name.
                double bodyHeight = Math.Max(0, height - bandHeight - 44 * scale);
                if (icon != null && icon.Size.Width > 0 && icon.Size.Height > 0)
                {
                    // 96 pixels square (scaled), the icon fitted in it, keeping its shape.
                    double box = 96 * scale;
                    double fit = Math.Min(box / icon.Size.Width, box / icon.Size.Height);
                    double w = icon.Size.Width * fit;
                    double h = icon.Size.Height * fit;
                    Rect to = new Rect(Math.Round((width - w) / 2), Math.Round(bandHeight + (bodyHeight - h) / 2), w, h);
                    context.DrawImage(icon, new Rect(icon.Size), to);
                }
                else if (!string.IsNullOrEmpty(initials))
                {
                    TextLayout text = Text(initials, 56 * scale, FontWeight.Normal);
                    using (context.PushOpacity(0.85))
                    {
                        text.Draw(context, new Point(
                            Math.Round((width - text.WidthIncludingTrailingWhitespace) / 2),
                            Math.Round(bandHeight + (bodyHeight - text.Height) / 2)));
                    }
                }
            }

            private static void Draw(DrawingContext context, Avalonia.Media.Imaging.Bitmap bitmap, Rect to)
            {
                if (bitmap != null && to.Width > 0 && to.Height > 0)
                {
                    context.DrawImage(bitmap, new Rect(0, 0, bitmap.PixelSize.Width, bitmap.PixelSize.Height), to);
                }
            }

            // The covers' texts, each laid out once and kept: the kinds' labels
            // and titles' initials, a few hundred at most. Never disposed, as
            // the frames drawn with them may still be drawing.
            private static readonly System.Collections.Generic.Dictionary<(string, double, FontWeight, IBrush), TextLayout> texts =
                new System.Collections.Generic.Dictionary<(string, double, FontWeight, IBrush), TextLayout>();

            private static TextLayout Text(string text, double size, FontWeight weight)
            {
                IBrush brush = Silverdash360.Controls.Theme.Text;
                var key = (text, size, weight, brush);
                TextLayout layout;
                if (!texts.TryGetValue(key, out layout))
                {
                    if (texts.Count > 2000)
                    {
                        texts.Clear();
                    }
                    layout = new TextLayout(text, new Typeface(FontFamily.Default, FontStyle.Normal, weight), size, brush);
                    texts.Add(key, layout);
                }
                return layout;
            }
        }

        /// <summary>
        /// The cover for a title; scale sizes the band's text and the
        /// initials, 1 for a cover about 200 pixels wide.
        /// </summary>
        public static Cover For(TitleEntry title, double scale)
        {
            Cover cover = new Cover(scale);
            cover.Show(title);
            return cover;
        }

        private static Color Rgb(byte r, byte g, byte b)
        {
            return Color.FromArgb(0xFF, r, g, b);
        }

        private static Color Shade(Color color, double amount)
        {
            return Color.FromArgb(0xFF, (byte)(color.R * amount), (byte)(color.G * amount), (byte)(color.B * amount));
        }
    }
}
