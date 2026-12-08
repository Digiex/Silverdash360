// The player page on Avalonia, from PlayerPage.xaml.cs: plays what's queued in MediaService, one entry after another,
// with the ADK's MediaPlayer (over FFmpeg, in adkmedia.dll) and its VideoView. Silverlight played it with MediaElement
// and the console's MediaTransport; here the page takes the controller itself: A plays and pauses, LB and RB (or the
// D-pad's left and right) go back and on 10 seconds, X and Y go to the previous and next entry, B goes back. An entry
// plays to its end and the next one starts. A video's details fade after 4 seconds and come back with any button.
// Its layout, from PlayerPage.xaml, is in PlayerPage.Layout.cs.
using System;
using System.Linq;
using System.Threading.Tasks;
using Adk360.Controls;
using Adk360.Input;
using Adk360.Platform;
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

        private static readonly TimeSpan SeekStep = TimeSpan.FromSeconds(10);
        private const double InfoShownMs = 4000;

        private readonly DashboardContext context;
        private MediaPlayer player;
        // Counts the entries asked for, so an open that finishes after another was asked for is closed unseen.
        private int opening;
        private bool music;
        private double infoUntil;
        private bool shown;

        public PlayerPage(DashboardContext context)
        {
            this.context = context;
            InitializeLayout();
            overlay.Transitions = new Transitions { new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(600) } };
            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) =>
            {
                ShowInfo();
                switch (e.Button)
                {
                    case GamePadButton.X:
                        Next(-1, true);
                        break;
                    case GamePadButton.Y:
                        Next(1, true);
                        break;
                    case GamePadButton.A:
                        TogglePause();
                        break;
                    case GamePadButton.LeftShoulder:
                    case GamePadButton.DPadLeft:
                        SeekBy(-SeekStep);
                        break;
                    case GamePadButton.RightShoulder:
                    case GamePadButton.DPadRight:
                        SeekBy(SeekStep);
                        break;
                    default:
                        return;
                }
                e.Handled = true;
            });
        }

        /// <summary>The page while it's shown, for the debug server.</summary>
        public static PlayerPage Current { get; private set; }

        private MediaService Media { get { return context.Media; } }

        /// <summary>The player of the entry playing, or null while it opens or when it didn't.</summary>
        public MediaPlayer Player { get { return player; } }

        /// <summary>Why the current entry didn't play, or null.</summary>
        public string Error { get { return !string.IsNullOrEmpty(errorText.Text) ? errorText.Text : null; } }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            Current = this;
            shown = true;
            XboxApp.Frame += Tick;
            PlayCurrent();
            FocusHelper.Focus(holder);
        }

        protected override void OnNavigatedFrom()
        {
            shown = false;
            XboxApp.Frame -= Tick;
            opening++;
            Close();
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
            Close();
            int ask = ++opening;
            MediaEntry entry = Media.Current;
            if (entry == null)
            {
                ShowError(Strings.Get("Player.NothingToPlay"));
                return;
            }
            music = entry.Kind == MediaKind.Music;
            kindText.Text = music ? Strings.Get("Player.Kind.Music") : Strings.Get("Player.Kind.Video");
            titleText.Text = entry.Name;
            artistText.Text = string.Join("  ·  ", new[] { entry.Artist, entry.Album }.Where(s => !string.IsNullOrEmpty(s)).ToArray());
            queueText.Text = Strings.Format("Player.Queue", Media.Position + 1, Media.Queue.Count);
            timeText.Text = "";
            timeFill.Width = 0;
            errorText.Text = "";
            // Music keeps its details on screen, in the middle; a video's are at the top, and fade away.
            info.VerticalAlignment = music ? VerticalAlignment.Center : VerticalAlignment.Top;
            scrim.IsVisible = !music;
            ShowInfo();
            Open(entry, ask);
        }

        // Finds and opens the entry off the UI thread: mounting a package, or reading the start of a file over the
        // network, takes a while.
        private async void Open(MediaEntry entry, int ask)
        {
            MediaPlayer opened = null;
            string source = null;
            try
            {
                opened = await Task.Run(() =>
                {
                    source = entry.Source.PlayerSource(entry);
                    MediaKind kind;
                    string format;
                    if (MediaFormats.IsUnplayable(source, out kind, out format))
                    {
                        throw new NotSupportedException(Strings.Format("MediaPage.CantPlayFiles", format));
                    }
                    return MediaPlayer.Open(source);
                });
            }
            catch (NotSupportedException e)
            {
                Log.Write("Player: {0}: {1}", entry, e.Message);
                if (ask == opening)
                {
                    ShowError(e.Message);
                }
                return;
            }
            catch (MediaException e)
            {
                Log.Write("Player: {0} from {1}: {2}", entry, source, e.Message);
                if (ask == opening)
                {
                    ShowError(Strings.Format("Player.CantPlayBecause", e.Message));
                }
                return;
            }
            catch (Exception e)
            {
                Log.Write("Player: {0}: {1}", entry, e.Message);
                if (ask == opening)
                {
                    ShowError(Strings.Format("Player.CouldNotOpen", e.Message));
                }
                return;
            }
            if (ask != opening || !shown)
            {
                opened.Dispose();
                return;
            }
            player = opened;
            player.Ended += OnEnded;
            player.Failed += OnFailed;
            player.StateChanged += state => Log.Write("Player: {0} is {1}", entry, state);
            video.Player = opened.Width > 0 ? opened : null;
            Log.Write("Player: {0} from {1}: {2}x{3}, {4}", entry, source, opened.Width, opened.Height, opened.Codecs);
            player.Play();
        }

        private void OnEnded()
        {
            Next(1, false);
        }

        private void OnFailed()
        {
            ShowError(Strings.Get("Player.CantPlay"));
        }

        private void TogglePause()
        {
            if (player == null)
            {
                return;
            }
            if (player.State == MediaState.Playing)
            {
                player.Pause();
            }
            else
            {
                if (player.State == MediaState.Ended)
                {
                    player.Seek(TimeSpan.Zero);
                }
                player.Play();
            }
        }

        private void SeekBy(TimeSpan step)
        {
            if (player == null)
            {
                return;
            }
            TimeSpan to = player.Position + step;
            if (to < TimeSpan.Zero)
            {
                to = TimeSpan.Zero;
            }
            if (player.Duration.HasValue && to > player.Duration.Value)
            {
                to = player.Duration.Value;
            }
            player.Seek(to);
        }

        // Once a frame: the time and its bar, and a video's details faded once they've been shown long enough.
        private void Tick()
        {
            if (player != null)
            {
                TimeSpan position = player.Position;
                TimeSpan? duration = player.Duration;
                timeText.Text = duration.HasValue
                    ? MediaPage.FormatTime(position) + " / " + MediaPage.FormatTime(duration.Value)
                    : MediaPage.FormatTime(position);
                timeFill.Width = duration.HasValue && duration.Value.TotalMilliseconds > 0
                    ? Math.Min(1, position.TotalMilliseconds / duration.Value.TotalMilliseconds) * TimeBarWidth : 0;
            }
            bool keep = music || Error != null || player == null || player.State != MediaState.Playing;
            if (!keep && XboxApp.Now > infoUntil && overlay.Opacity > 0)
            {
                overlay.Opacity = 0;
            }
        }

        private void ShowInfo()
        {
            infoUntil = XboxApp.Now + InfoShownMs;
            overlay.Opacity = 1;
        }

        private void ShowError(string text)
        {
            ShowInfo();
            errorText.Text = text;
        }

        private void Close()
        {
            video.Player = null;
            if (player != null)
            {
                player.Dispose();
                player = null;
            }
        }
    }
}
