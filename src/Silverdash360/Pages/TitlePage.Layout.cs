// The title page's layout, built in code where TitlePage.xaml had it: the art and actions on the left, the name,
// details and tabs on the right, over the title's backdrop. What it does is in TitlePage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Controls;
using Silverdash360.Core;

namespace Silverdash360.Pages
{
    public sealed partial class TitlePage
    {
        private readonly Image backdrop = new Image { Stretch = Stretch.UniformToFill, Opacity = 0.12 };
        private readonly Grid artFrame = new Grid { Width = 300, Height = 300 };
        private readonly TextBlock artInitials = new Adk360.Controls.TextLabel
        {
            FontSize = 96, Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
        };
        private readonly Image art = new Image { Stretch = Stretch.Uniform };
        private readonly TileGrid actions = new TileGrid { Height = 300, Margin = new Thickness(0, 18, 0, 0) };
        private readonly TextBlock nameText = new Adk360.Controls.TextLabel { FontSize = 40, Foreground = Brushes.White, TextTrimming = TextTrimming.CharacterEllipsis };
        private readonly TextBlock infoText = new Adk360.Controls.TextLabel { FontSize = 18, Foreground = Silverdash360.Controls.Theme.SubText, Margin = new Thickness(0, 4, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis };
        private readonly TextBlock statsText = new Adk360.Controls.TextLabel { FontSize = 18, Foreground = Silverdash360.Controls.Theme.Accent, Margin = new Thickness(0, 8, 0, 0) };
        private readonly ScrollingText descriptionText = new ScrollingText { Margin = new Thickness(0, 12, 0, 0) };
        private readonly StackPanel tabsPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 18, 0, 10) };
        private readonly TileGrid details = new TileGrid();
        private readonly TextBlock statusText = new Adk360.Controls.TextLabel { FontSize = 18, Foreground = Silverdash360.Controls.Theme.SubText, VerticalAlignment = VerticalAlignment.Center };

        // TitlePage.xaml's layout.
        private Control Layout()
        {
            Grid columns = new Grid
            {
                Margin = new Thickness(64, 40, 64, 28),
                ColumnDefinitions = new ColumnDefinitions("300,*"),
                RowDefinitions = new RowDefinitions("*,Auto"),
            };
            artFrame.Children.Add(artInitials);
            artFrame.Children.Add(art);
            StackPanel left = new StackPanel { Children = { artFrame, actions } };
            columns.Children.Add(left);

            Grid right = new Grid { Margin = new Thickness(40, 0, 0, 0), RowDefinitions = new RowDefinitions("Auto,Auto,*") };
            right.Children.Add(new StackPanel { Children = { nameText, infoText, statsText, descriptionText } });
            Grid.SetRow(tabsPanel, 1);
            right.Children.Add(tabsPanel);
            Grid.SetRow(details, 2);
            right.Children.Add(details);
            Grid.SetColumn(right, 1);
            columns.Children.Add(right);

            ButtonLegend legend = new ButtonLegend
            {
                Text = Strings.Get("Title.Legend"),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right,
            };
            Grid footer = new Grid { Height = 34, Children = { statusText, legend } };
            Grid.SetRow(footer, 1);
            Grid.SetColumnSpan(footer, 2);
            columns.Children.Add(footer);

            return new Panel { Background = Silverdash360.Controls.Theme.PageBackground, Children = { backdrop, columns } };
        }
    }
}
