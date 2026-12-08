// The shelf options page's layout, built in code where ShelfOptionsPage.xaml had it: the shelf's name and how many it
// shows above the list of settings. What it does is in ShelfOptionsPage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Silverdash360.Pages
{
    public sealed partial class ShelfOptionsPage
    {
        private readonly TextBlock shelfText = PageChrome.Heading(null);
        private readonly TextBlock countText = new Adk360.Controls.TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };
        private readonly TileGrid items = PageChrome.List(72, 8);
        private readonly PageChrome chrome = new PageChrome("Auto,*", null, "Shelf.Legend");

        private void InitializeLayout()
        {
            chrome.Add(new StackPanel { Margin = new Thickness(0, 0, 0, 18), Children = { shelfText, countText } }, 0);
            chrome.Add(items, 1);
            Content = chrome.Root;
        }
    }
}
