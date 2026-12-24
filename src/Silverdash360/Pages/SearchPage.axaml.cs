// The search page on Avalonia, from SearchPage.xaml.cs: finds games and apps as the user types. The query is kept, so
// coming back from a title shows the same results. Its layout, from SearchPage.xaml, is SearchPage.axaml.
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;
using Silverdash360.Lists;

namespace Silverdash360.Pages
{
    public sealed partial class SearchPage : AppPage
    {
        public const string Address = "/Pages/SearchPage.xaml";

        private static string lastQuery = "";

        private readonly DashboardContext context;

        /// <summary>The text the page opens with, as if typed.</summary>
        public static void Prefill(string text)
        {
            lastQuery = text;
        }

        public SearchPage(DashboardContext context)
        {
            this.context = context;
            InitializeComponent();

            results.TileTemplate = new RowTemplate(o => Row((TitleEntry)o));
            results.ItemInvoked += delegate(object sender, ItemEventArgs e) { context.OpenTitle((TitleEntry)e.Item); };
            // The right mouse button on a title: its page, with what can be done with it, as Start shows.
            results.ItemMenu += delegate(object sender, ItemEventArgs e)
            {
                TitleEntry title = e.Item as TitleEntry;
                if (title != null)
                {
                    context.ShowDetails(title);
                    e.Handled = true;
                }
            };
            results.EdgeReached += delegate(object sender, EdgeEventArgs e)
            {
                if (e.Edge == Edge.Left)
                {
                    FocusHelper.Focus(keyboard);
                    e.Handled = true;
                }
            };
            keyboard.EdgeReached += delegate(object sender, EdgeEventArgs e)
            {
                if (e.Edge == Edge.Right && results.Items != null && results.Items.Count > 0)
                {
                    FocusHelper.Focus(results);
                    e.Handled = true;
                }
            };
            keyboard.TextChanged += delegate { Search(); };
            keyboard.SystemKeyboardTitle = Strings.Get("Search.KeyboardTitle");
            keyboard.SystemKeyboardDescription = Strings.Get("Search.Hint");
            // The language's letters (Finnish adds ÅÄÖ, Russian is Cyrillic) and key names, as 0.5.0's keyboard had them;
            // search finds accented names from the plain letters too.
            keyboard.SpaceText = Strings.Get("Controls.Keyboard.Space");
            keyboard.DeleteText = Strings.Get("Controls.Keyboard.Delete");
            keyboard.ClearText = Strings.Get("Controls.Keyboard.Clear");
            keyboard.Letters = Strings.Get("Controls.Keyboard.Letters");
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            keyboard.Text = lastQuery;
            Search();
            FocusHelper.Focus(keyboard);
        }

        private void Search()
        {
            lastQuery = keyboard.Text ?? "";
            queryText.Text = lastQuery;
            queryHint.IsVisible = lastQuery.Length == 0;
            List<TitleEntry> found = context.Library.Search(lastQuery);
            results.EmptyText = lastQuery.Trim().Length == 0 ? "" : Strings.Format("Search.NothingMatches", lastQuery.Trim());
            results.Items = found.Cast<object>().ToList();
            StatusText.Text = lastQuery.Trim().Length == 0 ? "" : Strings.Count("Search.Results", found.Count);
        }

        private RowData Row(TitleEntry title)
        {
            return new RowData
            {
                Title = title.Name,
                Subtitle = title.Kind == TitleKind.App ? Strings.Format("Search.Row.App", TitleText.State(title))
                    : Strings.Format("Search.Row.Game", TitleText.State(title)),
                Detail = SystemService.FormatSize(title.TotalSize),
                ArtSeed = title.TitleId,
                Art = done => context.Images.TitleArt(title, context.UserIndex, image => done(image)),
                Dimmed = !title.IsInstalled,
            };
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public SearchPage()
        {
            InitializeComponent();
            queryHint.IsVisible = false;
            queryText.Text = "star";
            List<TitleEntry> found = DesignSamples.Titles("Starfall", "Star Garden", "app:Stargazer");
            results.TileTemplate = new RowTemplate(o =>
            {
                TitleEntry title = (TitleEntry)o;
                return new RowData
                {
                    Title = title.Name,
                    Subtitle = Strings.Format(title.Kind == TitleKind.App ? "Search.Row.App" : "Search.Row.Game", "Hdd1"),
                    Detail = "1.1 GB",
                    ArtSeed = title.TitleId,
                };
            });
            results.Items = found.Cast<object>().ToList();
            StatusText.Text = Strings.Count("Search.Results", found.Count);
        }
    }
}
