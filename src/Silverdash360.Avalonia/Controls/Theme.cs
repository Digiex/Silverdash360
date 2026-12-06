// Silverdash's colours (Silverdash360\Controls\Theme.cs) on Avalonia: the palette the theme service sets, the
// brushes the pages draw with, and a wallpaper's colours. Colours are Silverlight's (Compat\Media.cs), which the
// shared ThemeService builds palettes from, and turn into Avalonia's where they're drawn.
using System;
using System.Collections.Generic;
using System.Windows.Media.Imaging;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Color = System.Windows.Media.Color;
using BitmapSource = System.Windows.Media.Imaging.BitmapSource;
using WriteableBitmap = System.Windows.Media.Imaging.WriteableBitmap;

namespace Silverdash360.Controls
{
    /// <summary>
    /// The dashboard's colours and text styles, for views built in code. A
    /// theme changes the colours in place (<see cref="Apply"/>), so what's on
    /// screen takes them at once.
    /// </summary>
    public static class Theme
    {
        /// <summary>The colours a theme sets.</summary>
        public sealed class Palette
        {
            public Color Accent;
            public Color SubText;
            public Color Panel;
            public Color PanelHighlight;
            /// <summary>The pages' background, top left to bottom right.</summary>
            public Color[] Background;
            /// <summary>Where along it each background colour is; null for the usual 0, 0.6 and 1.</summary>
            public double[] BackgroundOffsets;
            /// <summary>
            /// A background of its own for some of the hub's sections, by
            /// header, as each blade of the first dashboard had its colour;
            /// null or a section missing for <see cref="Background"/>.
            /// </summary>
            public Dictionary<string, Color[]> Sections;

            /// <summary>The colours alone, without a scheme's section colours.</summary>
            public Palette Copy()
            {
                return new Palette
                {
                    Accent = Accent,
                    SubText = SubText,
                    Panel = Panel,
                    PanelHighlight = PanelHighlight,
                    Background = (Color[])Background.Clone(),
                    BackgroundOffsets = BackgroundOffsets,
                };
            }
        }

        /// <summary>The colours shown now.</summary>
        public static Palette Applied
        {
            get { return applied ?? DefaultPalette(); }
        }

        private static Palette applied;
        private static string section;

        private static double[] DefaultOffsets()
        {
            return new[] { 0, 0.6, 1 };
        }

        public static readonly SolidColorBrush Accent = new SolidColorBrush(Avalonia.Media.Color.FromArgb(0xFF, 0x3F, 0xA9, 0xF5));
        public static readonly SolidColorBrush Text = new SolidColorBrush(Colors.White);
        public static readonly SolidColorBrush SubText = new SolidColorBrush(Avalonia.Media.Color.FromArgb(0xFF, 0x9A, 0xA8, 0xB6));
        public static readonly SolidColorBrush Panel = new SolidColorBrush(Avalonia.Media.Color.FromArgb(0xFF, 0x1A, 0x22, 0x2C));
        public static readonly SolidColorBrush PanelHighlight = new SolidColorBrush(Avalonia.Media.Color.FromArgb(0xFF, 0x24, 0x30, 0x3E));
        public static readonly SolidColorBrush Success = new SolidColorBrush(Avalonia.Media.Color.FromArgb(0xFF, 0x6C, 0xC0, 0x4A));

        /// <summary>The pages' background, top left to bottom right, which a section or a theme recolours.</summary>
        public static readonly LinearGradientBrush PageBackground = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Avalonia.Media.Color.FromArgb(0xFF, 0x16, 0x20, 0x2C), 0),
                new GradientStop(Avalonia.Media.Color.FromArgb(0xFF, 0x0A, 0x0E, 0x13), 0.6),
                new GradientStop(Avalonia.Media.Color.FromArgb(0xFF, 0x0B, 0x16, 0x22), 1),
            },
        };

        /// <summary>Silverdash's own colours.</summary>
        public static Palette DefaultPalette()
        {
            return new Palette
            {
                Accent = Color.FromArgb(0xFF, 0x3F, 0xA9, 0xF5),
                SubText = Color.FromArgb(0xFF, 0x9A, 0xA8, 0xB6),
                Panel = Color.FromArgb(0xFF, 0x1A, 0x22, 0x2C),
                PanelHighlight = Color.FromArgb(0xFF, 0x24, 0x30, 0x3E),
                Background = new[]
                {
                    Color.FromArgb(0xFF, 0x16, 0x20, 0x2C), Color.FromArgb(0xFF, 0x0A, 0x0E, 0x13),
                    Color.FromArgb(0xFF, 0x0B, 0x16, 0x22),
                },
            };
        }

        /// <summary>Whether the colours are Silverdash's own.</summary>
        public static bool IsDefault { get; private set; }

        /// <summary>Sets the brushes' colours, which the pages draw with.</summary>
        public static void Apply(Palette palette, bool isDefault)
        {
            IsDefault = isDefault;
            Accent.Color = palette.Accent;
            SubText.Color = palette.SubText;
            Panel.Color = palette.Panel;
            PanelHighlight.Color = palette.PanelHighlight;
            applied = palette;
            ShowBackground();
        }

        /// <summary>The hub shows a section, by its id: its background, when the colours have one for it.</summary>
        public static void ShowSection(string id)
        {
            section = id;
            if (applied != null && applied.Sections != null)
            {
                ShowBackground();
            }
        }

        private static void ShowBackground()
        {
            Color[] colors;
            if (applied.Sections == null || section == null || !applied.Sections.TryGetValue(section, out colors))
            {
                colors = applied.Background;
            }
            double[] offsets = applied.BackgroundOffsets ?? DefaultOffsets();
            for (int i = 0; i < PageBackground.GradientStops.Count && i < colors.Length; i++)
            {
                PageBackground.GradientStops[i].Color = colors[i];
                PageBackground.GradientStops[i].Offset = offsets[i];
            }
        }

        private const int SampleWidth = 32;
        private const int SampleHeight = 18;
        private const int HueBuckets = 24;

        /// <summary>
        /// Colours for a wallpaper: the accent in its strongest hue, and dark
        /// panels and background in the same hue. Null for an image with
        /// little colour, which keeps Silverdash's own.
        /// </summary>
        public static Palette PaletteFrom(BitmapSource image)
        {
            int[] pixels = Sample(image);
            if (pixels == null)
            {
                return null;
            }
            double[] weight = new double[HueBuckets];
            double[] hueSum = new double[HueBuckets];
            double[] saturationSum = new double[HueBuckets];
            double total = 0;
            foreach (int argb in pixels)
            {
                double h, s, v;
                ToHsv(((argb >> 16) & 0xFF) / 255.0, ((argb >> 8) & 0xFF) / 255.0, (argb & 0xFF) / 255.0,
                      out h, out s, out v);
                // Dark and grey pixels say little about the colour.
                if (v < 0.12)
                {
                    continue;
                }
                double w = s * s * v;
                int bucket = (int)(h / 360 * HueBuckets) % HueBuckets;
                weight[bucket] += w;
                hueSum[bucket] += h * w;
                saturationSum[bucket] += s * w;
                total += w;
            }
            // The strongest hue, counting half of the buckets beside it.
            int best = 0;
            double bestWeight = -1;
            for (int i = 0; i < HueBuckets; i++)
            {
                double around = weight[i] + 0.5 * (weight[(i + 1) % HueBuckets] +
                                                   weight[(i + HueBuckets - 1) % HueBuckets]);
                if (around > bestWeight)
                {
                    bestWeight = around;
                    best = i;
                }
            }
            if (total < pixels.Length * 0.01 || weight[best] <= 0)
            {
                return null;
            }
            double hue = hueSum[best] / weight[best];
            double saturation = Math.Max(0.5, Math.Min(0.85, saturationSum[best] / weight[best] * 1.2));
            return new Palette
            {
                Accent = FromHsv(hue, saturation, 0.95),
                SubText = FromHsv(hue, 0.14, 0.78),
                // A little see-through, so the wallpaper shows behind the tiles.
                Panel = WithAlpha(FromHsv(hue, 0.45, 0.17), 0xE0),
                PanelHighlight = WithAlpha(FromHsv(hue, 0.5, 0.30), 0xF0),
                Background = new[] { FromHsv(hue, 0.5, 0.2), FromHsv(hue, 0.5, 0.07), FromHsv(hue, 0.5, 0.12) },
            };
        }

        // The image's pixels, scaled down small; null when they can't be read.
        private static int[] Sample(BitmapSource image)
        {
            try
            {
                // Made from pixels (a raw wallpaper): those, a stride apart, as Avalonia scales only decoded images.
                WriteableBitmap made = image as WriteableBitmap;
                if (made != null)
                {
                    int[] all = made.Pixels;
                    int step = Math.Max(1, all.Length / (SampleWidth * SampleHeight));
                    int[] picked = new int[all.Length / step];
                    for (int i = 0; i < picked.Length; i++)
                    {
                        picked[i] = all[i * step];
                    }
                    return picked;
                }
                Bitmap bitmap = image != null ? image.Bitmap : null;
                if (bitmap == null)
                {
                    return null;
                }
                using (Bitmap small = bitmap.CreateScaledBitmap(new PixelSize(SampleWidth, SampleHeight), BitmapInterpolationMode.LowQuality))
                {
                    return BitmapSource.ReadPixels(small);
                }
            }
            catch (Exception e)
            {
                Core.Log.Write("Couldn't read a wallpaper's colours: {0}", e.Message);
                return null;
            }
        }

        private static Color WithAlpha(Color color, byte alpha)
        {
            return Color.FromArgb(alpha, color.R, color.G, color.B);
        }

        private static void ToHsv(double r, double g, double b, out double h, out double s, out double v)
        {
            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;
            v = max;
            s = max > 0 ? delta / max : 0;
            if (delta == 0)
            {
                h = 0;
                return;
            }
            if (max == r)
            {
                h = 60 * ((g - b) / delta);
            }
            else if (max == g)
            {
                h = 60 * ((b - r) / delta + 2);
            }
            else
            {
                h = 60 * ((r - g) / delta + 4);
            }
            if (h < 0)
            {
                h += 360;
            }
        }

        public static TextBlock TextBlock(string text, double size, IBrush brush)
        {
            return new TextBlock
            {
                Text = text ?? "",
                FontSize = size,
                Foreground = brush,
                TextTrimming = TextTrimming.CharacterEllipsis,
            };
        }

        /// <summary>A colour of its own for each title, for art it doesn't have.</summary>
        public static IBrush PlaceholderBrush(uint seed)
        {
            double hue = (seed * 2654435761u) % 360;
            return new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop { Color = FromHsv(hue, 0.55, 0.55), Offset = 0 },
                    new GradientStop { Color = FromHsv((hue + 40) % 360, 0.65, 0.28), Offset = 1 },
                },
            };
        }

        /// <summary>Up to two initials of a name, for placeholder art.</summary>
        public static string Initials(string name)
        {
            string initials = "";
            foreach (string word in (name ?? "").Split(new[] { ' ', '-', ':', '.' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (char.IsLetterOrDigit(word[0]))
                {
                    initials += char.ToUpperInvariant(word[0]);
                }
                if (initials.Length == 2)
                {
                    break;
                }
            }
            return initials;
        }

        private static Color FromHsv(double h, double s, double v)
        {
            double c = v * s;
            double x = c * (1 - Math.Abs(h / 60 % 2 - 1));
            double m = v - c;
            double r = 0, g = 0, b = 0;
            if (h < 60) { r = c; g = x; }
            else if (h < 120) { r = x; g = c; }
            else if (h < 180) { g = c; b = x; }
            else if (h < 240) { g = x; b = c; }
            else if (h < 300) { r = x; b = c; }
            else { r = c; b = x; }
            return Color.FromArgb(0xFF, (byte)((r + m) * 255), (byte)((g + m) * 255), (byte)((b + m) * 255));
        }
    }
}
