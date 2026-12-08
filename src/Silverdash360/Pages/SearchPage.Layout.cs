// The search page's layout, built in code where SearchPage.xaml had it: the heading and the query box across the top,
// the keyboard on the left and the results on the right. What it does is in SearchPage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Core;

namespace Silverdash360.Pages
{
    public sealed partial class SearchPage
    {
        private TextBlock queryHint;
        private TextBlock queryText;
        private readonly OnScreenKeyboard keyboard = new OnScreenKeyboard();
        private readonly TileGrid results = PageChrome.List(80, 10);
        private readonly PageChrome chrome = new PageChrome("Auto,*", "572,*", "Search.Legend");

        private void InitializeLayout()
        {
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
        }
    }
}
