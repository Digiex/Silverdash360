using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Silverdash360.Controls
{
    /// <summary>
    /// A tile's text that may not fit: shortened with "…" to the room it has,
    /// and on the selected tile, after a moment, scrolled to show the rest,
    /// then back to the start, again and again. <see cref="Root"/> goes in the
    /// layout in the text's place, with its layout properties (column, margin,
    /// alignment, MaxWidth).
    /// </summary>
    public sealed class Marquee
    {
        /// <summary>Off for screenshots, which want the text still.</summary>
        public static bool Enabled = true;

        // How long the selected text waits before it scrolls, and at its end.
        private static readonly TimeSpan Wait = TimeSpan.FromSeconds(2);
        private static readonly TimeSpan Hold = TimeSpan.FromSeconds(1.5);
        private const double PixelsPerSecond = 55;

        private static readonly DependencyProperty MarqueesProperty =
            DependencyProperty.RegisterAttached("Marquees", typeof(List<Marquee>), typeof(Marquee), null);

        private readonly Border root;
        private readonly TextBlock text;
        private readonly string full;
        private double room = double.PositiveInfinity;
        private Canvas track;
        private Storyboard story;
        private bool selected;

        public Marquee(TextBlock text)
        {
            this.text = text;
            full = text.Text;
            root = new Border { Child = text };
        }

        public FrameworkElement Root
        {
            get { return root; }
        }

        /// <summary>The marquee for a tile's text, started and stopped with its selection.</summary>
        public static Marquee On(FrameworkElement tile, TextBlock text)
        {
            Marquee marquee = new Marquee(text);
            List<Marquee> list = (List<Marquee>)tile.GetValue(MarqueesProperty);
            if (list == null)
            {
                tile.SetValue(MarqueesProperty, list = new List<Marquee>());
            }
            list.Add(marquee);
            return marquee;
        }

        /// <summary>Fits the text to the width its own (stretched) root is given.</summary>
        public Marquee FitToRoot()
        {
            root.SizeChanged += delegate(object sender, SizeChangedEventArgs e)
            {
                if (track == null && Math.Abs(e.NewSize.Width - room) > 1)
                {
                    Fit(e.NewSize.Width);
                }
            };
            return this;
        }

        /// <summary>Shortens the text with "…" to the width.</summary>
        public void Fit(double width)
        {
            Stop();
            room = width;
            Theme.Ellipsize(text, full, width);
            // Selected before it was laid out.
            if (selected && Enabled)
            {
                Start();
            }
        }

        public static void Select(FrameworkElement tile, bool selected)
        {
            List<Marquee> list = (List<Marquee>)tile.GetValue(MarqueesProperty);
            if (list == null)
            {
                return;
            }
            foreach (Marquee marquee in list)
            {
                marquee.selected = selected;
                if (selected && Enabled)
                {
                    marquee.Start();
                }
                else
                {
                    marquee.Stop();
                }
            }
        }

        private void Start()
        {
            if (track != null || text.Text == full || double.IsInfinity(room))
            {
                return;
            }
            // The text, whole, on a canvas the root's clip shows the room of:
            // the root keeps the size it had, and the text moves under it.
            double width = root.ActualWidth;
            double height = root.ActualHeight;
            if (width <= 0 || height <= 0)
            {
                return;
            }
            text.Text = full;
            text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double distance = text.DesiredSize.Width - text.Margin.Left - text.Margin.Right - room;
            if (distance <= 0)
            {
                Theme.Ellipsize(text, full, room);
                return;
            }
            root.Width = width;
            root.Height = height;
            root.Clip = new RectangleGeometry { Rect = new Rect(0, 0, width, height) };
            root.Child = null;
            TranslateTransform move = new TranslateTransform();
            text.RenderTransform = move;
            track = new Canvas();
            track.Children.Add(text);
            root.Child = track;

            TimeSpan scroll = TimeSpan.FromSeconds(distance / PixelsPerSecond);
            DoubleAnimationUsingKeyFrames slide = new DoubleAnimationUsingKeyFrames();
            slide.KeyFrames.Add(new LinearDoubleKeyFrame { KeyTime = TimeSpan.Zero, Value = 0 });
            slide.KeyFrames.Add(new LinearDoubleKeyFrame { KeyTime = Wait, Value = 0 });
            slide.KeyFrames.Add(new LinearDoubleKeyFrame { KeyTime = Wait + scroll, Value = -distance });
            slide.KeyFrames.Add(new LinearDoubleKeyFrame { KeyTime = Wait + scroll + Hold, Value = -distance });
            Storyboard.SetTarget(slide, move);
            Storyboard.SetTargetProperty(slide, new PropertyPath("X"));
            story = new Storyboard { RepeatBehavior = RepeatBehavior.Forever };
            story.Children.Add(slide);
            story.Begin();
        }

        private void Stop()
        {
            if (track == null)
            {
                return;
            }
            story.Stop();
            story = null;
            track.Children.Clear();
            track = null;
            text.RenderTransform = null;
            root.Child = text;
            root.ClearValue(FrameworkElement.WidthProperty);
            root.ClearValue(FrameworkElement.HeightProperty);
            root.Clip = null;
            Theme.Ellipsize(text, full, room);
        }
    }
}
