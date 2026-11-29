using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Model;

namespace Silverdash360.Modules
{
    /// <summary>
    /// The first section: the titles played most recently as large tiles, and
    /// the apps below them. Up and down move between the two rows.
    /// </summary>
    public sealed class HomeModule : DashboardModule
    {
        private const int RecentCount = 12;

        private TileGrid recent;
        private TileGrid apps;
        private TextBlock summary;

        public HomeModule(DashboardContext context) : base(context)
        {
        }

        public override string Id { get { return "home"; } }
        public override string Header { get { return Strings.Get("Hub.Section.Home"); } }
        public override int Order { get { return 10; } }
        public override string Legend
        {
            get { return Strings.Format("Home.Legend", Strings.Get(Context.Discs.IsTrayOpen ? "Home.Legend.CloseTray" : "Home.Legend.OpenTray")); }
        }

        protected override FrameworkElement CreateView()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(300) });
            view.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(140) });

            Grid recentHeader = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            recentHeader.Children.Add(Theme.TextBlock(Strings.Get("Home.JumpBackIn"), 22, Theme.SubText));
            summary = Theme.TextBlock("", 18, Theme.SubText);
            summary.HorizontalAlignment = HorizontalAlignment.Right;
            recentHeader.Children.Add(summary);
            view.Children.Add(recentHeader);

            // Covers the box front's shape (219 by 300) and a little smaller,
            // so the selected one, grown about 6%, shows it at its own size.
            // The spacing keeps five across.
            CoverTileTemplate covers = new CoverTileTemplate(Context.Images, () => Context.UserIndex);
            covers.GrowToArtSize(207, 283);
            recent = new TileGrid
            {
                Lines = 1,
                TileWidth = 207,
                Margin = Theme.GrowRoom,
                TileHeight = 283,
                Spacing = 28,
                PadOutside = 24,
                TileTemplate = covers,
            };
            Grid.SetRow(recent, 1);
            view.Children.Add(recent);

            TextBlock appsHeader = Theme.TextBlock(Strings.Get("Home.Apps"), 22, Theme.SubText);
            appsHeader.Margin = new Thickness(0, 14, 0, 10);
            Grid.SetRow(appsHeader, 2);
            view.Children.Add(appsHeader);

            apps = new TileGrid
            {
                Lines = 1,
                TileWidth = 104,
                Margin = Theme.GrowRoom,
                TileHeight = 104,
                Spacing = 14,
                PadOutside = 12,
                TileTemplate = new RowTemplate(o => new RowData
                {
                    Title = ((TitleEntry)o).Name,
                    ArtSeed = ((TitleEntry)o).TitleId,
                    Art = done => Context.Images.TitleArt((TitleEntry)o, Context.UserIndex, done),
                }) { IconSize = 88 },
            };
            Grid.SetRow(apps, 3);
            view.Children.Add(apps);

            foreach (TileGrid grid in new[] { recent, apps })
            {
                // A refresh remakes only the tiles that changed.
                grid.TileKey = o => TileKeys.Cover((TitleEntry)o, Context.Themes.Version);
                ForwardEdges(grid, Edge.Left, Edge.Right);
                // One selection on the page: the row in use's.
                grid.ShowsSelectionUnfocused = false;
                // A plays, Start shows the details.
                grid.ItemInvoked += delegate(object sender, ItemEventArgs e) { Context.Play((TitleEntry)e.Item); };
                // The footer names what's selected in the row in use; the
                // other row's selection changes when the library does.
                grid.SelectionChanged += delegate(object sender, System.EventArgs e)
                {
                    if (((TileGrid)sender).HasFocus)
                    {
                        ShowSelected((TileGrid)sender);
                    }
                };
                grid.GotFocus += delegate(object sender, RoutedEventArgs e) { ShowSelected((TileGrid)sender); };
                grid.ItemButton += delegate(object sender, ItemEventArgs e)
                {
                    if (e.Button == GamePadButton.X)
                    {
                        Context.OpenSearch();
                        e.Handled = true;
                    }
                    else if (e.Button == GamePadButton.Y)
                    {
                        Context.ShowStatus(Strings.Get(Context.Discs.IsTrayOpen ? "Home.ClosingTray" : "Home.OpeningTray"));
                        Context.Discs.ToggleTray();
                        e.Handled = true;
                    }
                    else if (e.Button == GamePadButton.Start && e.Item != null)
                    {
                        Context.ShowDetails((TitleEntry)e.Item);
                        e.Handled = true;
                    }
                };
            }
            recent.EdgeReached += delegate(object sender, EdgeEventArgs e)
            {
                if (e.Edge == Edge.Bottom && apps.Items.Count > 0)
                {
                    Focus(apps);
                    e.Handled = true;
                }
            };
            apps.EdgeReached += delegate(object sender, EdgeEventArgs e)
            {
                if (e.Edge == Edge.Top && recent.Items.Count > 0)
                {
                    Focus(recent);
                    e.Handled = true;
                }
            };
            Context.Discs.Changed += delegate
            {
                Refresh();
                Context.RefreshLegend();
            };
            return view;
        }

        private void ShowSelected(TileGrid grid)
        {
            TitleEntry title = grid.SelectedItem as TitleEntry;
            if (title != null)
            {
                Context.ShowStatus(title.Name);
            }
        }

        public override void Activate()
        {
            Focus(recent.Items.Count > 0 || apps.Items.Count == 0 ? recent : apps);
        }

        public override void Refresh()
        {
            if (recent == null)
            {
                return;
            }
            var library = Context.Library;
            recent.EmptyText = Strings.Get(library.IsLoaded ? "Home.NothingPlayed" : "Home.Loading");
            // The disc in the drive first, in place of its title.
            List<object> items = new List<object>();
            TitleEntry disc = Context.Discs.AsTitle(library);
            if (disc != null)
            {
                items.Add(disc);
            }
            items.AddRange(library.Recent.Where(t => disc == null || disc.TitleId == 0 || t.TitleId != disc.TitleId)
                                  .Take(RecentCount).Cast<object>());
            recent.Items = items;
            apps.Items = library.Apps.Where(a => a.IsInstalled).Cast<object>().ToList();
            summary.Text = library.IsLoaded
                ? Strings.Format("Home.Summary", Strings.Count("Home.Summary.Games", library.Games.Count()),
                  Strings.Count("Home.Summary.Apps", library.Apps.Count()))
                : "";
        }
    }
}
