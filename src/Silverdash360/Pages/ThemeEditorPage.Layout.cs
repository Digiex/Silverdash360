// The theme editor's layout, built in code where ThemeEditorPage.xaml had it: the heading, the list of colours and
// wallpapers on the left, the swatches on the right, the wallpaper shown behind. What it does is in ThemeEditorPage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Silverdash360.Core;
using SilverTheme = Silverdash360.Controls.Theme;

namespace Silverdash360.Pages
{
    public sealed partial class ThemeEditorPage
    {
        private readonly Image wallpaper = new Image { Stretch = Stretch.UniformToFill };
        private readonly Rectangle wallpaperShade = new Rectangle { Fill = Brushes.Black, Opacity = 0.45, IsVisible = false };
        private readonly TileGrid rows = PageChrome.List(60, 6);
        private readonly TextBlock swatchTitle = new Adk360.Controls.TextLabel { FontSize = 22, Foreground = Brushes.White, Margin = new Thickness(0, 0, 0, 12) };
        private readonly TileGrid swatches = new TileGrid { Height = 420, IsVisible = false };
        private readonly TextBlock helpText = new Adk360.Controls.TextLabel
        {
            Text = Strings.Get("ThemeEditor.Help"), FontSize = 18, Foreground = SilverTheme.SubText, TextWrapping = TextWrapping.Wrap,
        };
        private readonly PageChrome chrome = new PageChrome("Auto,*", "572,*", "ThemeEditor.Legend");

        private void InitializeLayout()
        {
            chrome.Add(new StackPanel
            {
                Margin = new Thickness(0, 0, 0, 18),
                Children =
                {
                    PageChrome.Heading("ThemeEditor.Heading"),
                    new Adk360.Controls.TextLabel { Text = Strings.Get("ThemeEditor.Title"), FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) },
                },
            }, 0, 0, 2);
            chrome.Add(rows, 1);
            chrome.Add(new StackPanel { Margin = new Thickness(36, 0, 0, 0), Children = { swatchTitle, swatches, helpText } }, 1, 1);
            chrome.Root.Children.Insert(0, wallpaperShade);
            chrome.Root.Children.Insert(0, wallpaper);
            Content = chrome.Root;
        }
    }
}
