using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Threading;

namespace Silverdash360.Controls
{
    /// <summary>
    /// Wrapped text in at most <see cref="MaxTextHeight"/>, with a thin
    /// scrollbar at its right when it's taller, scrolled with
    /// <see cref="Scroll"/> (the right stick, on the title page). A
    /// ScrollViewer would take focus and draw the PC's scrollbar. It lays its
    /// text out itself, in the layout pass: the text at its whole height,
    /// moved up by how far it's scrolled, and clipped to its box.
    /// </summary>
    public sealed class ScrollingText : Panel
    {
        private const double BarWidth = 4;
        private const double BarGap = 12;
        // At the stick's full push, a few lines a second.
        private const double PixelsPerSecond = 140;
        private const double DeadZone = 0.25;
        private const double MinThumb = 16;

        private readonly TextBlock text = new Adk360.Controls.TextLabel { TextWrapping = TextWrapping.Wrap, FontSize = 18, Foreground = Silverdash360.Controls.Theme.Text };
        private readonly Rectangle track = new Rectangle { RadiusX = 2, RadiusY = 2 };
        private readonly Rectangle thumb = new Rectangle { RadiusX = 2, RadiusY = 2 };
        // The compat timer (Compat/Threading.cs), not Avalonia's: Avalonia's stops for good after a Tick that throws.
        private readonly System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        private double offset;
        private double speed;
        private long last;
        private double textHeight;
        private double boxHeight;

        public ScrollingText()
        {
            MaxTextHeight = 96;
            track.Fill = Silverdash360.Controls.Theme.PanelHighlight;
            thumb.Fill = Silverdash360.Controls.Theme.SubText;
            Children.Add(text);
            Children.Add(track);
            Children.Add(thumb);
            timer.Tick += delegate
            {
                // Not the clock, which jumps when it's set.
                long now = Environment.TickCount64;
                double seconds = Math.Min(0.1, (now - last) / 1000.0);
                last = now;
                double before = offset;
                offset = Clamp(offset + speed * PixelsPerSecond * seconds);
                if (offset != before)
                {
                    InvalidateArrange();
                }
                else
                {
                    // At the top or the bottom.
                    timer.Stop();
                }
            };
        }

        /// <summary>The tallest it gets before it scrolls.</summary>
        public double MaxTextHeight { get; set; }

        public string Text
        {
            get { return text.Text; }
            set
            {
                text.Text = value ?? "";
                offset = 0;
                InvalidateMeasure();
            }
        }

        /// <summary>Whether it's taller than it shows, so it scrolls.</summary>
        public bool CanScroll
        {
            get { return textHeight > boxHeight + 1; }
        }

        /// <summary>How far down it's scrolled, in pixels.</summary>
        public double Offset
        {
            get { return offset; }
        }

        /// <summary>How far down it scrolls at most.</summary>
        public double MostOffset
        {
            get { return Math.Max(0, textHeight - boxHeight); }
        }

        /// <summary>
        /// Scrolls while the stick is pushed: its position, -1 (down) to 1
        /// (up); about 0 stops.
        /// </summary>
        public void Scroll(double stick)
        {
            speed = Math.Abs(stick) < DeadZone || !CanScroll ? 0 : -Math.Sign(stick) * (Math.Abs(stick) - DeadZone) / (1 - DeadZone);
            if (speed == 0)
            {
                timer.Stop();
            }
            else if (!timer.IsEnabled)
            {
                last = Environment.TickCount64;
                timer.Start();
            }
        }

        private double Clamp(double value)
        {
            return Math.Max(0, Math.Min(MostOffset, value));
        }

        protected override Size MeasureOverride(Size available)
        {
            double width = double.IsInfinity(available.Width) ? 600 : available.Width;
            text.Measure(new Size(width, double.PositiveInfinity));
            textHeight = text.DesiredSize.Height;
            if (textHeight > MaxTextHeight + 1)
            {
                // Taller than it shows: narrower, for the bar beside it.
                text.Measure(new Size(Math.Max(0, width - BarWidth - BarGap), double.PositiveInfinity));
                textHeight = text.DesiredSize.Height;
            }
            boxHeight = Math.Min(textHeight, MaxTextHeight);
            track.IsVisible = thumb.IsVisible = CanScroll;
            track.Measure(new Size(BarWidth, boxHeight));
            thumb.Measure(new Size(BarWidth, boxHeight));
            offset = Clamp(offset);
            return new Size(width, boxHeight);
        }

        protected override Size ArrangeOverride(Size size)
        {
            bool scrolls = CanScroll;
            double textWidth = scrolls ? Math.Max(0, size.Width - BarWidth - BarGap) : size.Width;
            offset = Clamp(offset);
            text.Arrange(new Rect(0, -offset, textWidth, textHeight));
            if (scrolls)
            {
                double thumbHeight = Math.Max(MinThumb, boxHeight * boxHeight / textHeight);
                double most = MostOffset;
                double top = most > 0 ? (boxHeight - thumbHeight) * offset / most : 0;
                track.Arrange(new Rect(size.Width - BarWidth, 0, BarWidth, boxHeight));
                thumb.Arrange(new Rect(size.Width - BarWidth, top, BarWidth, thumbHeight));
            }
            else
            {
                track.Arrange(new Rect(0, 0, 0, 0));
                thumb.Arrange(new Rect(0, 0, 0, 0));
            }
            Clip = new RectangleGeometry(new Rect(0, 0, size.Width, boxHeight));
            return new Size(size.Width, boxHeight);
        }
    }
}
