// The player page's layout, built in code where PlayerPage.xaml had it: the video over black, and over it, on a scrim,
// the entry's kind, title, artist, place in the queue, the time and its bar, and the error. What it does is in
// PlayerPage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using DashTheme = Silverdash360.Controls.Theme;

namespace Silverdash360.Pages
{
    public sealed partial class PlayerPage
    {
        // The video, at its shape, as large as the screen allows (black for music).
        private readonly VideoView video = new VideoView();
        private readonly StackPanel info = new StackPanel { Margin = new Thickness(64, 40), VerticalAlignment = VerticalAlignment.Top };
        private readonly TextBlock kindText = new Adk360.Controls.TextLabel { FontSize = 22, Foreground = DashTheme.SubText };
        private readonly TextBlock titleText = new Adk360.Controls.TextLabel { FontSize = 40, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0) };
        private readonly TextBlock artistText = new Adk360.Controls.TextLabel { FontSize = 26, Foreground = DashTheme.SubText, Margin = new Thickness(0, 6, 0, 0) };
        private readonly TextBlock queueText = new Adk360.Controls.TextLabel { FontSize = 20, Foreground = DashTheme.SubText, Margin = new Thickness(0, 18, 0, 0) };
        // Where it's playing, "1:23 / 4:56" and a bar under it.
        private readonly TextBlock timeText = new Adk360.Controls.TextLabel { FontSize = 20, Foreground = Brushes.White, Margin = new Thickness(0, 18, 0, 0) };
        private readonly Border timeTrack = new Border
        {
            Height = 4, Width = TimeBarWidth, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 8, 0, 0),
            Background = new SolidColorBrush(Color.FromArgb(0x50, 0xFF, 0xFF, 0xFF)),
        };
        private readonly Border timeFill = new Border { Height = 4, Width = 0, HorizontalAlignment = HorizontalAlignment.Left, Background = Brushes.White };
        private readonly TextBlock errorText = new Adk360.Controls.TextLabel
        {
            FontSize = 22, Foreground = new SolidColorBrush(Color.FromRgb(0xFF, 0x8A, 0x80)), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 18, 0, 0),
        };
        // Darkens the top of a video under the details, so they read over a bright frame; it fades with them.
        private readonly Border scrim = new Border
        {
            Height = 380, VerticalAlignment = VerticalAlignment.Top,
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops = { new GradientStop(Color.FromArgb(0xC0, 0, 0, 0), 0), new GradientStop(Color.FromArgb(0, 0, 0, 0), 1) },
            },
        };
        // The details and the scrim, which fade together.
        private readonly Panel overlay = new Panel();
        // Holds focus, so the controller's buttons reach the page.
        private readonly Border holder = new Border { Focusable = true, Background = Brushes.Transparent };

        private const double TimeBarWidth = 480;

        private void InitializeLayout()
        {
            timeTrack.Child = timeFill;
            info.Children.Add(kindText);
            info.Children.Add(titleText);
            info.Children.Add(artistText);
            info.Children.Add(queueText);
            info.Children.Add(timeText);
            info.Children.Add(timeTrack);
            info.Children.Add(errorText);
            overlay.Children.Add(scrim);
            overlay.Children.Add(info);
            Content = new Panel { Background = Brushes.Black, Children = { video, holder, overlay } };
        }
    }
}
