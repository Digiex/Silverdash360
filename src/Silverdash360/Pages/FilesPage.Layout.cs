// The files page's layout, built in code where FilesPage.xaml had it: the heading and the folder's name above the list of
// drives, folders and files. What it does is in FilesPage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Silverdash360.Pages
{
    public sealed partial class FilesPage
    {
        private readonly TextBlock FolderText = new Adk360.Controls.TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };
        private readonly TileGrid Items = new TileGrid();
        private readonly PageChrome chrome = new PageChrome("Auto,*", null, "Files.Legend");
        private TextBlock StatusText { get { return chrome.Status; } }
        private ButtonLegend Legend { get { return chrome.Legend; } }

        private void InitializeLayout()
        {
            chrome.Add(new StackPanel { Margin = new Thickness(0, 0, 0, 16), Children = { PageChrome.Heading("Files.Heading"), FolderText } }, 0);
            chrome.Add(Items, 1);
            Content = chrome.Root;
            Items.Direction = ScrollDirection.Vertical;
            Items.Lines = 1;
            Items.TileWidth = 0;
            Items.TileHeight = 72;
            Items.Spacing = 8;
        }
    }
}
