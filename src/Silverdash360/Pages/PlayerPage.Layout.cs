// The player page's layout, built in code: the video over black and, over it, controls laid out as a streaming
// service's are. At the top, on a scrim, the entry's kind and place in the queue, its title and artist; at the bottom,
// on another, a bar as wide as the screen with the time played and the time left under it, and a row of round buttons
// (previous, back 10 s, play or pause, on 10 s, next); in the middle, the icon of what a press just did, and the
// error. What it does is in PlayerPage.cs.
using System;
using Adk360.Controls;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using DashTheme = Silverdash360.Controls.Theme;

namespace Silverdash360.Pages
{
    public sealed partial class PlayerPage
    {
        // Icons on a 24 by 24 grid.
        private const string PlayIcon = "M7,4 L20,12 L7,20 Z";
        private const string PauseIcon = "M6,4 H10 V20 H6 Z M14,4 H18 V20 H14 Z";
        private const string PreviousIcon = "M4,4 H7 V20 H4 Z M20,4 V20 L8,12 Z";
        private const string NextIcon = "M17,4 H20 V20 H17 Z M4,4 V20 L16,12 Z";
        private const string BackIcon = "M11,5 V19 L2,12 Z M21,5 V19 L12,12 Z";
        private const string ForwardIcon = "M3,5 V19 L12,12 Z M13,5 V19 L22,12 Z";

        private const double SidePad = 80;
        private const double BarHeight = 4;
        private const double BarHeightFocused = 8;
        private const double KnobSize = 20;

        // The video, at its shape, as large as the screen allows (black for music).
        private readonly VideoView video = new VideoView();

        // The top: kind and place in the queue, title, artist.
        private readonly StackPanel info = new StackPanel { Margin = new Thickness(SidePad, 44, SidePad, 0), VerticalAlignment = VerticalAlignment.Top };
        private readonly TextBlock kindText = new TextLabel { FontSize = 20, Foreground = DashTheme.SubText };
        private readonly TextBlock titleText = new TextLabel { FontSize = 40, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) };
        private readonly TextBlock artistText = new TextLabel { FontSize = 24, Foreground = DashTheme.SubText, Margin = new Thickness(0, 4, 0, 0) };
        private readonly TextBlock queueText = new TextLabel { FontSize = 20, Foreground = DashTheme.SubText };

        // The bottom: the bar, the times and the buttons.
        private readonly StackPanel controls = new StackPanel { Margin = new Thickness(SidePad, 0, SidePad, 40), VerticalAlignment = VerticalAlignment.Bottom };
        private readonly Canvas bar = new Canvas { Height = 36, ClipToBounds = false };
        private readonly Border barTrack = new Border { Background = new SolidColorBrush(Color.FromArgb(0x50, 0xFF, 0xFF, 0xFF)), CornerRadius = new CornerRadius(4) };
        private readonly Border barFill = new Border { CornerRadius = new CornerRadius(4) };
        private readonly Ellipse barKnob = new Ellipse { Width = KnobSize, Height = KnobSize, Fill = Brushes.White };
        // Over the knob while the bar is moved: the time it will play from.
        private readonly Border scrubBubble = new Border
        {
            Background = new SolidColorBrush(Color.FromArgb(0xE0, 0x10, 0x10, 0x10)), CornerRadius = new CornerRadius(6),
            Padding = new Thickness(12, 4), IsVisible = false,
        };
        private readonly TextBlock scrubText = new TextLabel { FontSize = 22, Foreground = Brushes.White };
        private readonly TextBlock elapsedText = new TextLabel { FontSize = 20, Foreground = Brushes.White };
        private readonly TextBlock remainingText = new TextLabel { FontSize = 20, Foreground = DashTheme.SubText, HorizontalAlignment = HorizontalAlignment.Right };
        private readonly StackPanel buttonRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Spacing = 28, Margin = new Thickness(0, 14, 0, 0) };
        private RoundButton[] buttons;

        // In the middle: what a press just did, and why an entry didn't play.
        private readonly Border flash = new Border
        {
            Width = 112, Height = 112, CornerRadius = new CornerRadius(56), HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center, Background = new SolidColorBrush(Color.FromArgb(0x90, 0, 0, 0)), Opacity = 0,
        };
        private readonly Path flashIcon = new Path { Width = 48, Height = 48, Fill = Brushes.White, Stretch = Stretch.Uniform };
        private readonly TextBlock flashText = new TextLabel { FontSize = 20, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center };
        private readonly TextBlock errorText = new TextLabel
        {
            FontSize = 24, Foreground = new SolidColorBrush(Color.FromRgb(0xFF, 0x8A, 0x80)), TextWrapping = TextWrapping.Wrap,
            TextAlignment = TextAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(160, 0),
        };

        // The statistics, at the top right, shown and hidden with the right stick's click.
        private readonly Border stats = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 36, 48, 0), Padding = new Thickness(16, 12), MaxWidth = 640,
            Background = new SolidColorBrush(Color.FromArgb(0xC0, 0, 0, 0)), CornerRadius = new CornerRadius(6), IsVisible = false,
        };
        private readonly TextBlock statsText = new TextLabel { FontSize = 16, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, LineHeight = 22 };

        // Darken the top and the bottom of a video under the controls, so they read over a bright frame.
        private readonly Border topScrim = Scrim(260, true);
        private readonly Border bottomScrim = Scrim(300, false);
        // Everything above, which fades as one.
        private readonly Panel overlay = new Panel();
        // Holds focus, so the controller's buttons reach the page.
        private readonly Border holder = new Border { Focusable = true, Background = Brushes.Transparent };

        private static Border Scrim(double height, bool top)
        {
            return new Border
            {
                Height = height, VerticalAlignment = top ? VerticalAlignment.Top : VerticalAlignment.Bottom, IsHitTestVisible = false,
                Background = new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, top ? 0 : 1, RelativeUnit.Relative),
                    EndPoint = new RelativePoint(0, top ? 1 : 0, RelativeUnit.Relative),
                    GradientStops =
                    {
                        new GradientStop(Color.FromArgb(0xC8, 0, 0, 0), 0),
                        new GradientStop(Color.FromArgb(0x60, 0, 0, 0), 0.55),
                        new GradientStop(Color.FromArgb(0, 0, 0, 0), 1),
                    },
                },
            };
        }

        private void InitializeLayout()
        {
            var topLine = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14 };
            topLine.Children.Add(kindText);
            topLine.Children.Add(queueText);
            info.Children.Add(topLine);
            info.Children.Add(titleText);
            info.Children.Add(artistText);

            bar.Children.Add(barTrack);
            bar.Children.Add(barFill);
            bar.Children.Add(barKnob);
            scrubBubble.Child = scrubText;
            bar.Children.Add(scrubBubble);
            barFill.Background = DashTheme.Accent;
            bar.SizeChanged += (_, _) => LayoutBar();

            var times = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*"), Margin = new Thickness(0, 2, 0, 0) };
            Grid.SetColumn(remainingText, 1);
            times.Children.Add(elapsedText);
            times.Children.Add(remainingText);

            buttons = new[]
            {
                new RoundButton(PreviousIcon, 56, null),
                new RoundButton(BackIcon, 56, "10"),
                new RoundButton(PauseIcon, 72, null),
                new RoundButton(ForwardIcon, 56, "10"),
                new RoundButton(NextIcon, 56, null),
            };
            foreach (RoundButton button in buttons)
            {
                buttonRow.Children.Add(button);
            }
            controls.Children.Add(bar);
            controls.Children.Add(times);
            controls.Children.Add(buttonRow);

            var flashContent = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            flashContent.Children.Add(flashIcon);
            flashContent.Children.Add(flashText);
            flash.Child = flashContent;
            flash.Transitions = new Transitions { new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(220) } };

            overlay.Children.Add(topScrim);
            overlay.Children.Add(bottomScrim);
            overlay.Children.Add(info);
            overlay.Children.Add(controls);
            overlay.Children.Add(errorText);
            stats.Child = statsText;
            Content = new Panel { Background = Brushes.Black, Children = { video, holder, overlay, flash, stats } };
        }

        // A round button with an icon, and a label under the icon (the seconds a skip goes); white on a ring when
        // focused, as on a streaming service's player.
        private sealed class RoundButton : Border
        {
            private readonly Path icon;
            private readonly TextBlock label;

            public RoundButton(string data, double size, string text)
            {
                Width = size;
                Height = size;
                CornerRadius = new CornerRadius(size / 2);
                BorderThickness = new Thickness(2);
                VerticalAlignment = VerticalAlignment.Center;
                icon = new Path { Data = Geometry.Parse(data), Width = size * 0.42, Height = size * 0.42, Stretch = Stretch.Uniform };
                var content = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
                content.Children.Add(icon);
                if (text != null)
                {
                    label = new TextLabel { Text = text, FontSize = 13, HorizontalAlignment = HorizontalAlignment.Center };
                    content.Children.Add(label);
                }
                Child = content;
                SetFocused(false);
            }

            public void SetIcon(string data)
            {
                icon.Data = Geometry.Parse(data);
            }

            public void SetFocused(bool focused)
            {
                Background = focused ? Brushes.White : new SolidColorBrush(Color.FromArgb(0x40, 0, 0, 0));
                BorderBrush = focused ? Brushes.White : new SolidColorBrush(Color.FromArgb(0x80, 0xFF, 0xFF, 0xFF));
                icon.Fill = focused ? Brushes.Black : Brushes.White;
                if (label != null)
                {
                    label.Foreground = focused ? Brushes.Black : Brushes.White;
                }
            }
        }
    }
}
