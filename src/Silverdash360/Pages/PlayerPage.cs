// The player page on Avalonia, from PlayerPage.xaml.cs: what's queued in MediaService, one entry after another; X and
// Y go to the previous and next entry, B goes back. Silverlight played it with MediaElement and the console's
// MediaTransport; the kit has no audio or video playback yet, so this page shows the entry and says it can't be
// played. The queue, its details and the moves through it are the same, ready for a player. Its layout, from
// PlayerPage.xaml, is in PlayerPage.Layout.cs.
using System;
using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Services.Media;
using DashTheme = Silverdash360.Controls.Theme;

namespace Silverdash360.Pages
{
    public sealed partial class PlayerPage : AppPage
    {
        public const string Address = "/Pages/PlayerPage.xaml";

        private readonly DashboardContext context;

        public PlayerPage(DashboardContext context)
        {
            this.context = context;
            InitializeLayout();
            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) =>
            {
                if (e.Button == GamePadButton.X)
                {
                    Next(-1, true);
                    e.Handled = true;
                }
                else if (e.Button == GamePadButton.Y)
                {
                    Next(1, true);
                    e.Handled = true;
                }
            });
        }

        /// <summary>The page while it's shown, for the debug server.</summary>
        public static PlayerPage Current { get; private set; }

        private MediaService Media { get { return context.Media; } }

        /// <summary>Why the current entry didn't play, or null.</summary>
        public string Error { get { return !string.IsNullOrEmpty(errorText.Text) ? errorText.Text : null; } }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            Current = this;
            PlayCurrent();
            FocusHelper.Focus(holder);
        }

        protected override void OnNavigatedFrom()
        {
            if (Current == this)
            {
                Current = null;
            }
        }

        /// <summary>Moves along the queue; at its end, stops there unless asked to wrap.</summary>
        public void Next(int step, bool wrap)
        {
            if (Media.Queue == null || Media.Queue.Count == 0)
            {
                return;
            }
            int next = Media.Position + step;
            if (next < 0 || next >= Media.Queue.Count)
            {
                if (!wrap)
                {
                    queueText.Text = Strings.Get("Player.EndOfQueue");
                    return;
                }
                next = (next + Media.Queue.Count) % Media.Queue.Count;
            }
            Media.Position = next;
            PlayCurrent();
        }

        private void PlayCurrent()
        {
            MediaEntry entry = Media.Current;
            if (entry == null)
            {
                errorText.Text = Strings.Get("Player.NothingToPlay");
                return;
            }
            bool music = entry.Kind == MediaKind.Music;
            kindText.Text = music ? Strings.Get("Player.Kind.Music") : Strings.Get("Player.Kind.Video");
            titleText.Text = entry.Name;
            artistText.Text = string.Join("  ·  ", new[] { entry.Artist, entry.Album }.Where(s => !string.IsNullOrEmpty(s)).ToArray());
            queueText.Text = Strings.Format("Player.Queue", Media.Position + 1, Media.Queue.Count);
            info.VerticalAlignment = music ? VerticalAlignment.Center : VerticalAlignment.Top;
            Log.Write("Player: no playback on Avalonia yet: {0}", entry);
            errorText.Text = Strings.Get("Player.CantPlay");
        }
    }
}
