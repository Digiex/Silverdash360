// The picture page's layout, built in code where PicturePage.xaml had it: the picture over black, with its name and
// status along the bottom. What it does is in PicturePage.cs.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Silverdash360.Pages
{
    public sealed partial class PicturePage
    {
        private readonly Image picture = new Image { Stretch = Stretch.Uniform };
        // Holds focus, so the controller's buttons reach the page.
        private readonly Border holder = new Border { Focusable = true, Background = Brushes.Transparent };
        private readonly TextBlock nameText = new Adk360.Controls.TextLabel { FontSize = 24, Foreground = Brushes.White };
        private readonly TextBlock statusText = new Adk360.Controls.TextLabel
        {
            FontSize = 18, Foreground = Silverdash360.Controls.Theme.SubText, Margin = new Thickness(0, 4, 0, 0),
        };

        private void InitializeLayout()
        {
            holder.Child = picture;
            Content = new Panel
            {
                Background = Brushes.Black,
                Children =
                {
                    holder,
                    new StackPanel { Margin = new Thickness(64, 36), VerticalAlignment = VerticalAlignment.Bottom, Children = { nameText, statusText } },
                },
            };
        }
    }
}
