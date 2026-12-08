// The player page's layout, built in code where PlayerPage.xaml had it: the entry's kind, title, artist, place in the
// queue and error over black. What it does is in PlayerPage.cs.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using DashTheme = Silverdash360.Controls.Theme;

namespace Silverdash360.Pages
{
    public sealed partial class PlayerPage
    {
        private readonly StackPanel info = new StackPanel { Margin = new Thickness(64, 40), VerticalAlignment = VerticalAlignment.Top };
        private readonly TextBlock kindText = new Adk360.Controls.TextLabel { FontSize = 22, Foreground = DashTheme.SubText };
        private readonly TextBlock titleText = new Adk360.Controls.TextLabel { FontSize = 40, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0) };
        private readonly TextBlock artistText = new Adk360.Controls.TextLabel { FontSize = 26, Foreground = DashTheme.SubText, Margin = new Thickness(0, 6, 0, 0) };
        private readonly TextBlock queueText = new Adk360.Controls.TextLabel { FontSize = 20, Foreground = DashTheme.SubText, Margin = new Thickness(0, 18, 0, 0) };
        private readonly TextBlock errorText = new Adk360.Controls.TextLabel
        {
            FontSize = 22, Foreground = new SolidColorBrush(Color.FromRgb(0xFF, 0x8A, 0x80)), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 18, 0, 0),
        };
        // Holds focus, so the controller's buttons reach the page.
        private readonly Border holder = new Border { Focusable = true, Background = Brushes.Transparent };

        private void InitializeLayout()
        {
            info.Children.Add(kindText);
            info.Children.Add(titleText);
            info.Children.Add(artistText);
            info.Children.Add(queueText);
            info.Children.Add(errorText);
            Content = new Panel { Background = Brushes.Black, Children = { holder, info } };
        }
    }
}
