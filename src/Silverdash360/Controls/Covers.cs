// The cover a title gets when the Marketplace has
// no box art for it.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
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
                return new Style { Label = Strings.Get("Controls.Cover.Homebrew"), Top = Rgb(0x8A, 0x8A, 0x8A), Bottom = Rgb(0x4A, 0x4A, 0x4A) };
            }
            return new Style { Label = "XBOX 360", Top = Rgb(0x9B, 0xD1, 0x4B), Bottom = Rgb(0x4E, 0x8F, 0x16) };
        }

        /// <summary>
        /// A cover's parts: the root to show, and where the icon goes. A
        /// tile keeps its cover and shows the next title's on it (Show),
        /// rather than making one for each: a new one is new controls to
        /// lay out and new text to shape, on every step of a scroll.
        /// </summary>
        public sealed class Cover
        {
            public Grid Root;
            public Image Icon;
            public TextBlock Initials;
            private GradientFill bodyBackground;
            private GradientFill bandBackground;
            private TextBlock label;

            /// <summary>
            /// The cover's parts; scale sizes the band's text and the
            /// initials, 1 for a cover about 200 pixels wide.
            /// </summary>
            public Cover(double scale)
            {
                // The gradients are bitmaps (Gradients), drawn stretched:
                // a gradient brush makes a new shader each time it's drawn.
                Root = new Grid { RowDefinitions = new RowDefinitions("0.15*,0.85*") };
                bodyBackground = new GradientFill();
                Grid.SetRowSpan(bodyBackground, 2);
                Root.Children.Add(bodyBackground);
                Grid band = new Grid();
                bandBackground = new GradientFill();
                band.Children.Add(bandBackground);
                label = Theme.TextBlock("", 18 * scale, Theme.Text);
                label.FontWeight = FontWeight.Bold;
                label.VerticalAlignment = VerticalAlignment.Center;
                label.Margin = new Thickness(12 * scale, 0, 0, 0);
                band.Children.Add(label);
                Root.Children.Add(band);

                // The icon over the middle of the body, clear of the name the
                // tile writes along the bottom.
                Grid body = new Grid { Margin = new Thickness(0, 0, 0, 44 * scale) };
                Grid.SetRow(body, 1);
                Initials = Theme.TextBlock("", 56 * scale, Theme.Text);
                Initials.HorizontalAlignment = HorizontalAlignment.Center;
                Initials.VerticalAlignment = VerticalAlignment.Center;
                Initials.Opacity = 0.85;
                body.Children.Add(Initials);
                Icon = new Image
                {
                    Stretch = Stretch.Uniform,
                    Width = 96 * scale,
                    Height = 96 * scale,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                body.Children.Add(Icon);
                Root.Children.Add(body);
            }

            /// <summary>Shows a title's cover: its kind's band and its initials, until SetIcon.</summary>
            public void Show(TitleEntry title)
            {
                Style style = StyleOf(title);
                bodyBackground.Bitmap = Gradients.Vertical(Shade(style.Bottom, 0.45), Shade(style.Bottom, 0.12));
                bandBackground.Bitmap = Gradients.Vertical(style.Top, style.Bottom);
                label.Text = style.Label;
                Initials.Text = Theme.Initials(title.Name);
                Initials.IsVisible = true;
                Icon.Source = null;
            }

            /// <summary>Puts the icon in, in place of the initials.</summary>
            public void SetIcon(System.Windows.Media.ImageSource icon)
            {
                Icon.Source = icon;
                Initials.IsVisible = false;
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
