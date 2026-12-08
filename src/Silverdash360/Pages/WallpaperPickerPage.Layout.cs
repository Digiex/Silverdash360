// The wallpaper picker's layout, built in code where WallpaperPickerPage.xaml had it: the heading and the slot or theme
// above the list of wallpapers, the one picked shown behind. What it does is in WallpaperPickerPage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace Silverdash360.Pages
{
    public sealed partial class WallpaperPickerPage
    {
        private readonly Image preview = new Image { Stretch = Stretch.UniformToFill };
        private readonly Rectangle previewShade = new Rectangle { Fill = Brushes.Black, Opacity = 0.45, IsVisible = false };
        private readonly TextBlock kindText = PageChrome.Heading("Wallpaper.Heading");
        private readonly TextBlock titleText = new Adk360.Controls.TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };
        private readonly TileGrid items = PageChrome.List(72, 8);
        private readonly PageChrome chrome = new PageChrome("Auto,*", null, "Wallpaper.Legend");

        private void InitializeLayout()
        {
            chrome.Add(new StackPanel { Margin = new Thickness(0, 0, 0, 18), Children = { kindText, titleText } }, 0);
            items.Width = 572;
            items.HorizontalAlignment = HorizontalAlignment.Left;
            chrome.Add(items, 1);
            // The preview goes behind the page's parts.
            chrome.Root.Children.Insert(0, previewShade);
            chrome.Root.Children.Insert(0, preview);
            Content = chrome.Root;
        }
    }
}
