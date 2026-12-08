// The hub's layout, built in code where HubPage.xaml had it: the kit's Hub with the dashboard's sections, the logo,
// the profile and clock at the top right, and the status line, the library's progress and the legend along the
// bottom. What it does is in HubPage.cs.
using System.Collections.Generic;
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using DashTheme = Silverdash360.Controls.Theme;

namespace Silverdash360.Pages
{
    public sealed partial class HubPage
    {
        private TextBlock status;
        private readonly Grid progressPanel = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), VerticalAlignment = VerticalAlignment.Center, IsVisible = false };
        private readonly Grid progressTrack = new Grid { Width = 240, Height = 6, VerticalAlignment = VerticalAlignment.Center, ClipToBounds = true };
        private readonly Rectangle progressFill = new Rectangle { HorizontalAlignment = HorizontalAlignment.Left, Width = 0 };
        private readonly TranslateTransform progressSlide = new TranslateTransform();
        private TextBlock progressText;
        private readonly ButtonLegend legend = new ButtonLegend { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
        private TextBlock gamertagText;
        private TextBlock gamerscoreText;
        private TextBlock gamerInitials;
        private readonly Image gamerPicture = new Image { Stretch = Stretch.UniformToFill };
        private TextBlock clockText;
        private StackPanel silverdashLogo;
        private StackPanel digiexLogo;

        private void InitializeLayout(List<HubSection> sections)
        {
            // The wallpapers are the page's to show: decoded in idle time, and changed with the theme.
            Hub = new Hub(sections, null)
            {
                PageBackground = DashTheme.PageBackground,
                HeaderBrush = DashTheme.SubText,
                SelectedHeaderBrush = DashTheme.Text,
            };

            // The logo, which turns into Digiex's now and then; Digiex's on a canvas, so its width doesn't move the
            // sections' names.
            silverdashLogo = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    new Adk360.Controls.TextLabel { Text = "silverdash", FontSize = 30, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.FromRgb(0xC8, 0xCC, 0xD2)) },
                    new Adk360.Controls.TextLabel { Text = "360", FontSize = 30, FontWeight = FontWeight.Bold, Foreground = DashTheme.Accent },
                },
            };
            digiexLogo = new StackPanel { Orientation = Orientation.Horizontal, Height = 44, Opacity = 0 };
            Avalonia.Media.Imaging.Bitmap digiex = PageChrome.Asset("Digiex.png");
            if (digiex != null)
            {
                digiexLogo.Children.Add(new Image { Source = digiex, Height = 44, Stretch = Stretch.Uniform });
            }
            TextBlock domain = DashTheme.TextBlock("digiex.net", 20, DashTheme.Accent);
            domain.VerticalAlignment = VerticalAlignment.Center;
            domain.Margin = new Thickness(10, 0, 0, 0);
            digiexLogo.Children.Add(domain);
            Hub.Logo = new Grid
            {
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    silverdashLogo,
                    new Canvas { Width = 0, Height = 44, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Children = { digiexLogo } },
                },
            };

            // The profile and the clock.
            gamertagText = DashTheme.TextBlock("", 20, DashTheme.Text);
            gamertagText.HorizontalAlignment = HorizontalAlignment.Right;
            gamerscoreText = DashTheme.TextBlock("", 16, DashTheme.SubText);
            gamerscoreText.HorizontalAlignment = HorizontalAlignment.Right;
            gamerInitials = DashTheme.TextBlock("", 20, DashTheme.Text);
            gamerInitials.HorizontalAlignment = HorizontalAlignment.Center;
            gamerInitials.VerticalAlignment = VerticalAlignment.Center;
            clockText = DashTheme.TextBlock("", 24, DashTheme.Text);
            clockText.VerticalAlignment = VerticalAlignment.Center;
            clockText.Margin = new Thickness(22, 0, 0, 0);
            Hub.TopRight.Children.Add(new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Children =
                {
                    new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0), Children = { gamertagText, gamerscoreText } },
                    new Grid { Width = 48, Height = 48, Background = DashTheme.Panel, Children = { gamerInitials, gamerPicture } },
                    clockText,
                },
            });

            // The status line, the library's progress while it's read, and the section's legend.
            status = DashTheme.TextBlock("", 18, DashTheme.SubText);
            status.VerticalAlignment = VerticalAlignment.Center;
            status.TextTrimming = TextTrimming.CharacterEllipsis;
            progressFill.Fill = DashTheme.Accent;
            progressFill.RenderTransform = progressSlide;
            progressTrack.Background = DashTheme.Panel;
            progressTrack.Children.Add(progressFill);
            progressText = DashTheme.TextBlock("", 18, DashTheme.SubText);
            progressText.Margin = new Thickness(14, 0, 0, 0);
            progressText.VerticalAlignment = VerticalAlignment.Center;
            progressText.TextTrimming = TextTrimming.CharacterEllipsis;
            Grid.SetColumn(progressText, 1);
            progressPanel.Children.Add(progressTrack);
            progressPanel.Children.Add(progressText);
            // Silverlight kept 420 px on the right for the legend; the legend here is wider, so the status and the
            // progress get a column of their own, left of it, and trim to fit.
            Grid footer = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            Panel left = new Panel { Margin = new Thickness(0, 0, 32, 0), Children = { status, progressPanel } };
            Grid.SetColumn(legend, 1);
            footer.Children.Add(left);
            footer.Children.Add(legend);
            Hub.Footer.Children.Clear();
            Hub.Footer.Children.Add(footer);

            Content = Hub;
        }
    }
}
