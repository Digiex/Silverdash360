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
    public sealed class CoverTileTemplate : TileTemplateBase, IReusableTileTemplate
    {
        // A tile's parts, for showing another title on it: a tile scrolled out of view is shown again for the one
        // scrolled to (IReusableTileTemplate).
        private sealed class Parts
        {
            public TitleEntry Title;
            public Image Art;
            public Covers.Cover Cover;
            public TextBlock Name;
            public TextBlock Subtitle;
        }

        private readonly System.Runtime.CompilerServices.ConditionalWeakTable<Control, Parts> parts =
            new System.Runtime.CompilerServices.ConditionalWeakTable<Control, Parts>();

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
            Parts tileParts = new Parts
            {
                Art = new Image
                {
                    Stretch = Stretch.UniformToFill,
                    VerticalAlignment = artAtTop ? VerticalAlignment.Top : VerticalAlignment.Center,
                },
            };
            parts.Add(tile, tileParts);
            tile.Children.Add(tileParts.Art);
            ShowArt(tile, tileParts, title);

            // The shade under the name: a bitmap drawn stretched (Gradients), not a gradient brush.
            Grid caption = new Grid { VerticalAlignment = VerticalAlignment.Bottom };
            caption.Children.Add(Gradients.VerticalFill(Color.FromArgb(0x00, 0, 0, 0), Color.FromArgb(0xE0, 0, 0, 0), 0.55));
            StackPanel text = new StackPanel { Margin = new Thickness(10, 22, 10, 8) };
            tileParts.Name = Theme.TextBlock(title.Name, 17, Theme.Text);
            tileParts.Subtitle = Theme.TextBlock(Subtitle(title), 13, Theme.SubText);
            text.Children.Add(Marquee.On(tile, tileParts.Name));
            text.Children.Add(tileParts.Subtitle);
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

        /// <summary>Covers with the disc's badge and covers without are of two kinds.</summary>
        public object Kind(object item)
        {
            return ((TitleEntry)item).IsDisc ? "disc" : "cover";
        }

        public void Reuse(Control tile, object item)
        {
            TitleEntry title = (TitleEntry)item;
            Parts tileParts;
            if (!parts.TryGetValue(tile, out tileParts))
            {
                return;
            }
            ShowArt((Grid)tile, tileParts, title);
            tileParts.Name.Text = title.Name;
            tileParts.Subtitle.Text = Subtitle(title);
            tile.Opacity = title.IsInstalled ? 1 : 0.75;
        }

        // The box front, which comes at once when it's been shown lately.
        // Until it's there, the kind's cover with the title's icon under
        // it, behind the art; a tile scrolled to is made in the frame that
        // shows it, so the cover isn't made when it would never be seen. Art
        // that comes after the tile shows another title is let go.
        private void ShowArt(Grid tile, Parts tileParts, TitleEntry title)
        {
            tileParts.Title = title;
            tileParts.Art.Source = null;
            if (tileParts.Cover != null)
            {
                tileParts.Cover.Root.IsVisible = false;
            }
            images.BoxArt(title, delegate(ImageSource source)
            {
                if (tileParts.Title != title)
                {
                    return;
                }
                tileParts.Art.Source = source;
                if (tileParts.Cover != null)
                {
                    tileParts.Cover.Root.IsVisible = false;
                }
            });
            if (tileParts.Art.Source == null)
            {
                // The tile's cover, kept from the title it showed before.
                Covers.Cover cover = tileParts.Cover;
                if (cover == null)
                {
                    cover = Covers.For(title, 1);
                    tileParts.Cover = cover;
                    tile.Children.Insert(tile.Children.IndexOf(tileParts.Art), cover.Root);
                }
                else
                {
                    cover.Show(title);
                    cover.Root.IsVisible = true;
                }
                images.TitleArt(title, userIndex(), delegate(ImageSource icon)
                {
                    if (tileParts.Title == title)
                    {
                        cover.SetIcon(icon);
                    }
                });
            }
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
