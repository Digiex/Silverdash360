// A title's tile for the kit's TileGrid (its box art, or a cover of its kind until that comes), and what a title's
// tile shows, as its key. The rest of the templates (rows, letters, mixed grids) are the kit's (Adk360.Controls).
using System;
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services;
using ImageSource = System.Windows.Media.ImageSource;

namespace Silverdash360.Controls
{
    /// <summary>A title's box art with its name over the bottom, for the cover view.</summary>
    public sealed class CoverTileTemplate : TileTemplateBase
    {
        private readonly ImageService images;
        private readonly Func<uint> userIndex;

        public CoverTileTemplate(ImageService images, Func<uint> userIndex)
        {
            this.images = images;
            this.userIndex = userIndex;
        }

        // The Marketplace's box front (boxartlg.jpg).
        private const int ArtWidth = 219;

        private bool artAtTop;

        /// <summary>
        /// Grows the selected tile, a little smaller than the box front,
        /// to show it at its own size, its corner on a whole pixel: scaling
        /// by a few percent, or a picture between pixels, smears every pixel.
        /// Tiles at whole pixels are assumed, as a grid places them.
        /// </summary>
        public void GrowToArtSize(int tileWidth, int tileHeight)
        {
            Grow = (double)ArtWidth / tileWidth;
            double wider = ArtWidth - tileWidth;
            double taller = tileHeight * Grow - tileHeight;
            GrowOrigin = new RelativePoint(Math.Round(wider / 2) / wider, Math.Round(taller / 2) / taller, RelativeUnit.Relative);
            // The art's top on the tile's: centred, it would sit between pixels.
            artAtTop = true;
        }

        public override Control Create(object item)
        {
            TitleEntry title = (TitleEntry)item;
            Grid tile = NewTile(Theme.Panel);
            // The box front, which comes at once when it's been shown lately.
            // Until it's there, the kind's cover with the title's icon under
            // it; a tile scrolled to is made in the frame that shows it, so
            // the cover isn't made when it would never be seen.
            Image art = new Image
            {
                Stretch = Stretch.UniformToFill,
                VerticalAlignment = artAtTop ? VerticalAlignment.Top : VerticalAlignment.Center,
            };
            Covers.Cover cover = null;
            images.BoxArt(title, delegate(ImageSource source)
            {
                art.Source = source;
                if (cover != null)
                {
                    cover.Root.IsVisible = false;
                }
            });
            if (art.Source == null)
            {
                cover = Covers.For(title, 1);
                tile.Children.Add(cover.Root);
                images.TitleArt(title, userIndex(), cover.SetIcon);
            }
            tile.Children.Add(art);

            Grid caption = new Grid
            {
                VerticalAlignment = VerticalAlignment.Bottom,
                Background = Covers.Vertical(Color.FromArgb(0x00, 0, 0, 0), Color.FromArgb(0xE0, 0, 0, 0), 0.55),
            };
            StackPanel text = new StackPanel { Margin = new Thickness(10, 22, 10, 8) };
            text.Children.Add(Marquee.On(tile, Theme.TextBlock(title.Name, 17, Theme.Text)));
            text.Children.Add(Theme.TextBlock(Subtitle(title), 13, Theme.SubText));
            caption.Children.Add(text);
            tile.Children.Add(caption);

            if (title.IsDisc)
            {
                tile.Children.Add(DiscBadge());
            }
            if (!title.IsInstalled)
            {
                tile.Opacity = 0.75;
            }
            return Finish(tile);
        }

        // A small disc in the cover's lower right corner, for the disc in
        // the drive: silver, with the hole in the middle.
        private static Control DiscBadge()
        {
            Grid badge = new Grid
            {
                Width = 30,
                Height = 30,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 8, 8),
            };
            badge.Children.Add(new Ellipse
            {
                Fill = new RadialGradientBrush
                {
                    GradientStops =
                    {
                        new GradientStop(Color.FromArgb(0xFF, 0xF4, 0xF6, 0xF8), 0.3),
                        new GradientStop(Color.FromArgb(0xFF, 0xA8, 0xB4, 0xC0), 1),
                    },
                },
                Stroke = new SolidColorBrush(Color.FromArgb(0xC0, 0x20, 0x28, 0x30)),
                StrokeThickness = 1.5,
            });
            badge.Children.Add(new Ellipse
            {
                Width = 9,
                Height = 9,
                Fill = new SolidColorBrush(Color.FromArgb(0xFF, 0x20, 0x28, 0x30)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            });
            return badge;
        }

        internal static string Subtitle(TitleEntry title)
        {
            if (title.Played != null && title.Played.GamerscoreTotal > 0)
            {
                return Strings.Format("Controls.Tile.Gamerscore", title.Played.GamerscoreEarned, title.Played.GamerscoreTotal);
            }
            if (!title.IsInstalled)
            {
                return Strings.Get("Controls.Tile.NotInstalled");
            }
            return title.Publisher.Length > 0 ? title.Publisher : title.Source;
        }
    }

    /// <summary>
    /// What a title's tile shows, for <see cref="TileGrid.TileKey"/>. Only
    /// what's shown: while a start reads the library a section at a time, a
    /// title's size and packages grow, and a cover that looks the same keeps
    /// its tile.
    /// </summary>
    public static class TileKeys
    {
        public static string Cover(TitleEntry title, int themeVersion)
        {
            ContentItem launch = title.LaunchItem;
            PlayedTitle played = title.Played;
            return themeVersion + "|" + title.Key + "|" + title.Name + "|" + (int)title.Kind + "|" +
                   (played != null ? played.GamerscoreEarned + "/" + played.GamerscoreTotal : "") + "|" +
                   (title.IsDisc ? "disc" : "") + "|" +
                   (launch != null
                       ? launch.FileName + "|" + launch.Type + "|" + (launch.Metadata != null ? launch.Metadata.Publisher : "")
                       : title.Content.Count + "|" + title.Executables.Count);
        }

        /// <summary>A list row, which shows the size and the publisher too.</summary>
        public static string Row(TitleEntry title, int themeVersion)
        {
            return Cover(title, themeVersion) + "|" + title.Publisher + "|" + title.TotalSize;
        }
    }
}
