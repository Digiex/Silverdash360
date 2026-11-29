using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Silverdash360.Core;

namespace Silverdash360.Debugging
{
    /// <summary>
    /// Text that doesn't fit, for checking translations: each text on screen
    /// that's wider than the room it's shown in, so it's cut off.
    /// </summary>
    public sealed class LayoutCommands : IDebugCommands
    {
        public void Register(DebugCommandSet commands)
        {
            commands.Add("ui.clipped", "",
                         "The texts on screen that are cut off: wider than the room they have, with their string's key when the text is one.",
                         r => UiThread.Invoke(() => Clipped()));
            commands.Add("ui.textscroll", "<stick -1..1> [ms]",
                         "Pushes the page's scrolling text (a title's description) as the right stick would, for a time (500 ms), then lets go; says where it is.",
                         r =>
                         {
                             double stick = double.Parse(r.Arg(0, "stick", true), System.Globalization.CultureInfo.InvariantCulture);
                             int ms = r.Int(1, 500);
                             Silverdash360.Controls.ScrollingText text = UiThread.Invoke(() => Find<Silverdash360.Controls.ScrollingText>(App.Frame));
                             if (text == null)
                             {
                                 throw new DebugException("No scrolling text on the page.");
                             }
                             UiThread.Invoke(() => { text.Scroll(stick); return true; });
                             System.Threading.Thread.Sleep(ms);
                             return UiThread.Invoke(() =>
                             {
                                 text.Scroll(0);
                                 return new JsonObject { { "canScroll", text.CanScroll }, { "offset", Math.Round(text.Offset) }, { "most", Math.Round(text.MostOffset) } };
                             });
                         });
            commands.Add("ui.marquee", "on|off",
                         "Whether the selected tile's shortened text scrolls (off for screenshots); without an argument, says.",
                         r =>
                         {
                             string to = r.Arg(0, "");
                             if (to.Length > 0)
                             {
                                 Silverdash360.Controls.Marquee.Enabled = to == "on";
                             }
                             return new JsonObject { { "enabled", Silverdash360.Controls.Marquee.Enabled } };
                         });
        }

        private static JsonObject Clipped()
        {
            FrameworkElement root = App.Frame;
            List<object> found = new List<object>();
            Dictionary<string, List<string>> keys = KeysByText();
            if (root != null)
            {
                Walk(root, root, keys, found);
            }
            return new JsonObject
            {
                { "page", App.Frame != null && App.Frame.Content != null ? App.Frame.Content.GetType().Name : null },
                { "language", Strings.Language },
                { "clipped", found },
            };
        }

        private static void Walk(DependencyObject element, FrameworkElement root, Dictionary<string, List<string>> keys,
                                 List<object> found)
        {
            UIElement ui = element as UIElement;
            if (ui != null && (ui.Visibility != Visibility.Visible || ui.Opacity < 0.05))
            {
                return;
            }
            TextBlock text = element as TextBlock;
            if (text != null)
            {
                Check(text, root, keys, found);
            }
            int count = VisualTreeHelper.GetChildrenCount(element);
            for (int i = 0; i < count; i++)
            {
                Walk(VisualTreeHelper.GetChild(element, i), root, keys, found);
            }
        }

        private static void Check(TextBlock text, FrameworkElement root, Dictionary<string, List<string>> keys, List<object> found)
        {
            string shown = text.Text;
            if (string.IsNullOrEmpty(shown) || text.ActualWidth <= 0 || text.TextWrapping == TextWrapping.Wrap)
            {
                return;
            }
            Point at;
            try
            {
                at = text.TransformToVisual(root).Transform(new Point(0, 0));
            }
            catch (ArgumentException)
            {
                return;
            }
            // Off the screen, as a shelf's tiles beyond its edge are: not shown, so not cut.
            if (at.X >= root.ActualWidth || at.X + text.ActualWidth <= 0 || at.Y >= root.ActualHeight || at.Y + text.ActualHeight <= 0)
            {
                return;
            }
            // Its width with all the room it wants: measured as it is, without
            // its width limit for the moment (a text out of the tree measures 0).
            double maxWidth = text.MaxWidth;
            text.MaxWidth = double.PositiveInfinity;
            text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            // DesiredSize has the margin in it, ActualWidth hasn't.
            double wants = text.DesiredSize.Width - text.Margin.Left - text.Margin.Right;
            text.MaxWidth = maxWidth;
            text.InvalidateMeasure();
            // The room it has: its own width, and what a parent wholly on the
            // screen clips it to (a shelf scrolled past the edge isn't a text
            // that doesn't fit).
            double room = Math.Min(text.ActualWidth, maxWidth);
            DependencyObject parent = VisualTreeHelper.GetParent(text);
            while (parent != null && parent != root)
            {
                FrameworkElement frame = parent as FrameworkElement;
                if (frame != null && frame.ActualWidth > 0 && LayoutInformation.GetLayoutClip(frame) != null)
                {
                    try
                    {
                        Point corner = frame.TransformToVisual(root).Transform(new Point(0, 0));
                        if (corner.X >= 0 && corner.X + frame.ActualWidth <= root.ActualWidth + 1)
                        {
                            double left = text.TransformToVisual(frame).Transform(new Point(0, 0)).X;
                            room = Math.Min(room, frame.ActualWidth - left);
                        }
                    }
                    catch (ArgumentException)
                    {
                    }
                }
                parent = VisualTreeHelper.GetParent(parent);
            }
            if (room <= 0)
            {
                // Wholly outside what clips it, as a hub section scrolled away: not shown.
                return;
            }
            if (at.X < 0 || at.X + Math.Min(wants, room) > root.ActualWidth + 1)
            {
                // Partly off the screen, as a tile at a shelf's edge.
                return;
            }
            if (wants <= room + 1.5)
            {
                return;
            }
            List<string> keysOf;
            keys.TryGetValue(shown, out keysOf);
            found.Add(new JsonObject
            {
                { "text", shown },
                { "keys", keysOf },
                { "wants", Math.Round(wants) },
                { "room", Math.Round(Math.Max(0, room)) },
                { "x", Math.Round(at.X) },
                { "y", Math.Round(at.Y) },
                { "fontSize", text.FontSize },
            });
        }

        private static T Find<T>(DependencyObject element) where T : class
        {
            if (element == null)
            {
                return null;
            }
            T found = element as T;
            if (found != null)
            {
                return found;
            }
            int count = VisualTreeHelper.GetChildrenCount(element);
            for (int i = 0; i < count && found == null; i++)
            {
                found = Find<T>(VisualTreeHelper.GetChild(element, i));
            }
            return found;
        }

        // Each string's text in the language shown, and the keys that give it.
        private static Dictionary<string, List<string>> KeysByText()
        {
            Dictionary<string, List<string>> keys = new Dictionary<string, List<string>>();
            foreach (string key in Strings.Keys.ToList())
            {
                string text = Strings.Get(key);
                List<string> list;
                if (!keys.TryGetValue(text, out list))
                {
                    keys[text] = list = new List<string>();
                }
                list.Add(key);
            }
            return keys;
        }
    }
}
