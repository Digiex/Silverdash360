// The storage page's layout, built in code where StoragePage.xaml had it: the heading and the total, the row of
// filters, then the list of what's stored. What it does is in StoragePage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Silverdash360.Pages
{
    public sealed partial class StoragePage
    {
        private readonly TextBlock totalText = new Adk360.Controls.TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };
        private readonly StackPanel filtersPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 16, 0, 14) };
        private readonly TileGrid items = PageChrome.List(72, 8);
        private readonly PageChrome chrome = new PageChrome("Auto,Auto,*", null, "Storage.Legend");

        private void InitializeLayout()
        {
            chrome.Add(new StackPanel { Children = { PageChrome.Heading("Storage.Heading"), totalText } }, 0);
            chrome.Add(filtersPanel, 1);
            chrome.Add(items, 2);
            Content = chrome.Root;
        }
    }
}
