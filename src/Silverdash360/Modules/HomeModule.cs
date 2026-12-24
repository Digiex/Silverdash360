using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Lists;

namespace Silverdash360.Modules
{
    /// <summary>
    /// The first section: the titles played most recently as large tiles, and
    /// the apps below them. Up and down move between the two rows.
    /// </summary>
    public sealed class HomeModule : DashboardModule, System.IDisposable
    {
        private TileGrid recent;
        private TileGrid apps;
#if SILVERDASH_PC
        private Avalonia.Controls.Control appsTitle;
#endif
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

        protected override Control CreateView()
        {
            // The layout is HomeView.axaml.
            HomeView view = new HomeView();
            summary = view.summary;
            recent = view.recent;
            apps = view.apps;
#if SILVERDASH_PC
            appsTitle = view.appsTitle;
#endif

            // The selected cover grows to the art's own size (HomeView.axaml).
            CoverTileTemplate covers = new CoverTileTemplate(Context.Images, () => Context.UserIndex);
            covers.GrowToArtSize(207, 283);
            recent.TileTemplate = covers;
            apps.TileTemplate = new RowTemplate(o => new RowData
            {
                Title = ((TitleEntry)o).Name,
                ArtSeed = ((TitleEntry)o).TitleId,
                Art = done => Context.Images.TitleArt((TitleEntry)o, Context.UserIndex, image => done(image)),
            }) { IconSize = 88 };

            foreach (TileGrid grid in new[] { recent, apps })
            {
                // A refresh remakes only the tiles that changed.
                grid.TileKey = o => TileKeys.Cover((TitleEntry)o, Context.Themes.Version);
                ForwardEdges(grid, Edge.Left, Edge.Right);
                // One selection on the page: the row in use's.
                grid.ShowsSelectionUnfocused = false;
                // The right mouse button on a title: its page, with what can be done with it, as Start shows.
                grid.ItemMenu += delegate(object sender, ItemEventArgs e)
                {
                    TitleEntry title = e.Item as TitleEntry;
                    if (title != null)
                    {
                        Context.ShowDetails(title);
                        e.Handled = true;
                    }
                };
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
                grid.GotFocus += delegate(object sender, FocusChangedEventArgs e) { ShowSelected((TileGrid)sender); };
                grid.ItemButton += delegate(object sender, ItemEventArgs e)
                {
                    if (e.Button == GamePadButton.X)
                    {
                        Context.OpenSearch();
                        e.Handled = true;
                    }
#if !SILVERDASH_PC
                    else if (e.Button == GamePadButton.Y)
                    {
                        Context.ShowStatus(Strings.Get(Context.Discs.IsTrayOpen ? "Home.ClosingTray" : "Home.OpeningTray"));
                        Context.Discs.ToggleTray();
                        e.Handled = true;
                    }
#endif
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
            Grid = recent;
            MoreGrids = new[] { apps };
            Context.Discs.Changed += OnDiscsChanged;
            return view;
        }

        private void OnDiscsChanged(object sender, System.EventArgs e)
        {
            Refresh();
            Context.RefreshLegend();
        }

        /// <summary>The section is no longer shown (the shell was made again): it stops following the disc tray.</summary>
        public void Dispose()
        {
            Context.Discs.Changed -= OnDiscsChanged;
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
            recent.EmptyText = HomeLists.RecentEmptyText(library);
            recent.Items = HomeLists.Recent(Context).Cast<object>().ToList();
            apps.Items = HomeLists.Apps(library).Cast<object>().ToList();
            summary.Text = HomeLists.Summary(library);
#if SILVERDASH_PC
            // A PC has none until some are added, where a console always has some of its own.
            appsTitle.IsVisible = apps.Items.Count > 0;
#endif
        }
    }
}
