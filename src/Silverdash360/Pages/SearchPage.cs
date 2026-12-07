// The search page on Avalonia, from SearchPage.xaml and SearchPage.xaml.cs: finds games and apps as the user types.
// The query is kept, so coming back from a title shows the same results.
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

namespace Silverdash360.Pages
{
    public sealed class SearchPage : AppPage
    {
        public const string Address = "/Pages/SearchPage.xaml";

        private static string lastQuery = "";

        private readonly DashboardContext context;
        private readonly TextBlock queryHint;
        private readonly TextBlock queryText;
        private readonly OnScreenKeyboard keyboard = new OnScreenKeyboard();
        private readonly TileGrid results = PageChrome.List(80, 10);
        private readonly PageChrome chrome = new PageChrome("Auto,*", "572,*", "Search.Legend");

        /// <summary>The text the page opens with, as if typed.</summary>
        public static void Prefill(string text)
        {
            lastQuery = text;
        }

        public SearchPage(DashboardContext context)
        {
            this.context = context;
            queryHint = new Adk360.Controls.TextLabel
            {
                Text = Strings.Get("Search.Hint"), FontSize = 26, Foreground = Silverdash360.Controls.Theme.SubText,
                VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 0, 0, 0),
            };
            queryText = new Adk360.Controls.TextLabel { FontSize = 30, Foreground = Brushes.White };
            StackPanel query = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { queryText, new Rectangle { Width = 3, Height = 32, Fill = Silverdash360.Controls.Theme.Accent, Margin = new Thickness(3, 0, 0, 0) } },
            };
            chrome.Add(new StackPanel
            {
                Children =
                {
                    PageChrome.Heading("Search.Heading"),
                    new Border
                    {
                        Background = Silverdash360.Controls.Theme.Panel, Height = 64, Margin = new Thickness(0, 8, 0, 20),
                        Padding = new Thickness(18, 0), Child = new Grid { Children = { queryHint, query } },
                    },
                },
            }, 0, 0, 2);
            chrome.Add(keyboard, 1);
            results.Margin = new Thickness(36, 0, 0, 0);
            chrome.Add(results, 1, 1);
            Content = chrome.Root;

            results.TileTemplate = new RowTemplate(o => Row((TitleEntry)o));
            results.ItemInvoked += delegate(object sender, ItemEventArgs e) { context.OpenTitle((TitleEntry)e.Item); };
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
            chrome.Status.Text = lastQuery.Trim().Length == 0 ? "" : Strings.Count("Search.Results", found.Count);
        }

        private RowData Row(TitleEntry title)
        {
            return new RowData
            {
                Title = title.Name,
                Subtitle = title.Kind == TitleKind.App ? Strings.Format("Search.Row.App", CoverTileTemplate.Subtitle(title))
                    : Strings.Format("Search.Row.Game", CoverTileTemplate.Subtitle(title)),
                Detail = SystemService.FormatSize(title.TotalSize),
                ArtSeed = title.TitleId,
                Art = done => context.Images.TitleArt(title, context.UserIndex, image => done(image)),
                Dimmed = !title.IsInstalled,
            };
        }
    }
}
