// The player's round buttons: an icon, and a label under the icon (the seconds a skip goes); white on a ring when
// focused, as on a streaming service's player. Laid out in PlayerPage.axaml.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace Silverdash360.Pages
{
    public sealed class RoundButton : Border
    {
        private readonly Path icon = new Path { Stretch = Stretch.Uniform };
        private readonly StackPanel content = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
        private TextBlock label;
        private double diameter;

        public RoundButton()
        {
            BorderThickness = new Thickness(2);
            VerticalAlignment = VerticalAlignment.Center;
            content.Children.Add(icon);
            Child = content;
            SetFocused(false);
        }

        /// <summary>The button's size; the icon is 0.42 of it.</summary>
        public double Diameter
        {
            get { return diameter; }
            set
            {
                diameter = value;
                Width = value;
                Height = value;
                CornerRadius = new CornerRadius(value / 2);
                icon.Width = value * 0.42;
                icon.Height = value * 0.42;
            }
        }

        /// <summary>The icon's path data, on a 24 by 24 grid.</summary>
        public string Icon
        {
            set { SetIcon(value); }
        }

        /// <summary>Text under the icon, or null for none.</summary>
        public string Label
        {
            get { return label != null ? label.Text : null; }
            set
            {
                if (label == null)
                {
                    label = new TextLabel { FontSize = 13, HorizontalAlignment = HorizontalAlignment.Center };
                    content.Children.Add(label);
                    SetFocused(focused);
                }
                label.Text = value;
            }
        }

        private bool focused;

        public void SetIcon(string data)
        {
            icon.Data = Geometry.Parse(data);
        }

        public void SetFocused(bool focused)
        {
            this.focused = focused;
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
