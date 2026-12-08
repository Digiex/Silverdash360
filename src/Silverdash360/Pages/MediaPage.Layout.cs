// The media page's layout, built in code where MediaPage.xaml had it: the source and folder at the top, the filters
// below them and the folder's entries filling the rest. What it does is in MediaPage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using DashTheme = Silverdash360.Controls.Theme;

namespace Silverdash360.Pages
{
    public sealed partial class MediaPage
    {
        private readonly TextBlock SourceText = new Adk360.Controls.TextLabel { FontSize = 26, Foreground = DashTheme.SubText };
        private readonly TextBlock FolderText = new Adk360.Controls.TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };
        private readonly StackPanel Filters = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 16, 0, 14) };
        private readonly TileGrid Items = new TileGrid();
        private readonly PageChrome chrome = new PageChrome("Auto,Auto,*", null, "MediaPage.Legend");
        private TextBlock StatusText { get { return chrome.Status; } }

        private void InitializeLayout()
        {
            chrome.Add(new StackPanel { Children = { SourceText, FolderText } }, 0);
            chrome.Add(Filters, 1);
            chrome.Add(Items, 2);
            Content = chrome.Root;
        }
    }
}
