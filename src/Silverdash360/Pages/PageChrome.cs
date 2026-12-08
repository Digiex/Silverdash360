// What the Silverlight pages' XAML had in common, on Avalonia: the page's background, the 64/40/64/28 margin, rows
// for the page's own parts, and a footer of the status line and the button legend.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Modules;

namespace Silverdash360.Pages
{
    public sealed class PageChrome
    {
        /// <summary>The page's root: the background, and the grid with its rows and the footer in the last.</summary>
        public Panel Root { get; private set; }
        /// <summary>The grid inside the margin; the footer is in its last row.</summary>
        public Grid Body { get; private set; }
        public TextBlock Status { get; private set; }
        public ButtonLegend Legend { get; private set; }

        /// <summary>
        /// rows: the body's rows before the footer's, as Avalonia writes them ("Auto,*"); columns likewise, or null.
        /// The footer spans the columns.
        /// </summary>
        public PageChrome(string rows, string columns, string legendKey)
        {
            Body = new Grid
            {
                Margin = new Thickness(64, 40, 64, 28),
                RowDefinitions = new RowDefinitions(rows + ",Auto"),
            };
            if (columns != null)
            {
                Body.ColumnDefinitions = new ColumnDefinitions(columns);
            }
            Status = new Adk360.Controls.TextLabel
            {
                FontSize = 18,
                Foreground = Silverdash360.Controls.Theme.SubText,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
            };
            Legend = new ButtonLegend
            {
                Text = legendKey != null ? Strings.Get(legendKey) : "",
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right,
            };
            Grid footer = new Grid { Height = 34, Children = { Status, Legend } };
            Grid.SetRow(footer, Body.RowDefinitions.Count - 1);
            if (columns != null)
            {
                Grid.SetColumnSpan(footer, Body.ColumnDefinitions.Count);
            }
            Body.Children.Add(footer);
            Root = new Panel { Background = Silverdash360.Controls.Theme.PageBackground, Children = { Body } };
        }

        /// <summary>Adds a part to the body at a row and column, spanning columns.</summary>
        public T Add<T>(T control, int row, int column = 0, int columnSpan = 1) where T : Control
        {
            Grid.SetRow(control, row);
            Grid.SetColumn(control, column);
            if (columnSpan > 1)
            {
                Grid.SetColumnSpan(control, columnSpan);
            }
            Body.Children.Add(control);
            return control;
        }

        /// <summary>The status line follows the dashboard's while the page is shown.</summary>
        public void FollowStatus(AppPage page, DashboardContext context)
        {
            System.EventHandler<StatusEventArgs> show = (sender, e) => Status.Text = e.Text ?? "";
            page.AttachedToVisualTree += (_, _) => context.Status += show;
            page.DetachedFromVisualTree += (_, _) => context.Status -= show;
        }

        /// <summary>A heading as the pages have them: 26 px, the secondary text's colour.</summary>
        public static TextBlock Heading(string key)
        {
            return new Adk360.Controls.TextLabel { Text = key != null ? Strings.Get(key) : "", FontSize = 26, Foreground = Silverdash360.Controls.Theme.SubText };
        }

        private static readonly System.Collections.Generic.Dictionary<string, Avalonia.Media.Imaging.Bitmap> assets =
            new System.Collections.Generic.Dictionary<string, Avalonia.Media.Imaging.Bitmap>();

        /// <summary>A picture from Assets\ beside default.xex (the Silverlight build's /Silverdash360;component/Assets/).</summary>
        public static Avalonia.Media.Imaging.Bitmap Asset(string name)
        {
            // Kept: a bitmap can be shown by any number of images, and the hub's logo was read and decoded again
            // each time the hub was made.
            Avalonia.Media.Imaging.Bitmap bitmap;
            if (assets.TryGetValue(name, out bitmap))
            {
                return bitmap;
            }
            try
            {
                bitmap = new Avalonia.Media.Imaging.Bitmap(System.IO.Path.Combine(System.AppContext.BaseDirectory, "Assets", name));
                assets[name] = bitmap;
                return bitmap;
            }
            catch (System.Exception e)
            {
                Log.Write("Asset {0} didn't load: {1}", name, e.Message);
                return null;
            }
        }

        /// <summary>A vertical list of rows, as most pages have.</summary>
        public static TileGrid List(double tileHeight, double spacing)
        {
            return new TileGrid
            {
                Direction = ScrollDirection.Vertical,
                Lines = 1,
                TileWidth = 0,
                TileHeight = tileHeight,
                Spacing = spacing,
            };
        }
    }
}
