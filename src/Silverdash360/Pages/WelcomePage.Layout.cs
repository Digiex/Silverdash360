// The welcome page's layout, built in code where WelcomePage.xaml had it: the title, who brought it, and the
// introduction above the list of basic settings. What it does is in WelcomePage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Core;

namespace Silverdash360.Pages
{
    public sealed partial class WelcomePage
    {
        private readonly TextBlock introText = new Adk360.Controls.TextLabel
        {
            FontSize = 20, Foreground = Silverdash360.Controls.Theme.SubText, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 24, 0, 0),
        };
        private readonly TileGrid rows = PageChrome.List(72, 8);
        private readonly PageChrome chrome = new PageChrome("Auto,*", null, "Welcome.Legend");

        private void InitializeLayout()
        {
            StackPanel brought = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 10, 0, 0),
                Children =
                {
                    new Adk360.Controls.TextLabel { Text = Strings.Get("Welcome.BroughtBy"), FontSize = 22, Foreground = Silverdash360.Controls.Theme.SubText, VerticalAlignment = VerticalAlignment.Center },
                    new Image { Source = PageChrome.Asset("Digiex.png"), Height = 44, Margin = new Thickness(16, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center },
                    new Adk360.Controls.TextLabel { Text = "Digiex.net", FontSize = 22, Foreground = Silverdash360.Controls.Theme.Accent, VerticalAlignment = VerticalAlignment.Center },
                },
            };
            chrome.Add(new StackPanel
            {
                Margin = new Thickness(0, 0, 0, 24),
                Children = { new Adk360.Controls.TextLabel { Text = Strings.Get("Welcome.Title"), FontSize = 40, Foreground = Brushes.White }, brought, introText },
            }, 0);
            chrome.Add(rows, 1);
            Content = chrome.Root;
        }
    }
}
