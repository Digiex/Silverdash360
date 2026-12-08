// The player page on Avalonia, from PlayerPage.xaml.cs: plays what's queued in MediaService, one entry after another,
// with the ADK's MediaPlayer (over FFmpeg, in adkmedia.dll) and its VideoView. Silverlight played it with MediaElement
// and the console's MediaTransport; here the page takes the controller itself, as a streaming service's player does:
// - The controls show with any button and fade 4 seconds after the last while a video plays.
// - On the bar (where the controls start), left and right move it, faster the longer they're held, and the video
//   plays from there once they're let go for a moment or A is pressed; B puts it back. Down goes to the buttons.
// - On the buttons, left and right move between them and A presses one; up goes back to the bar.
// - Anywhere: A, while the bar isn't being moved, plays and pauses; LB and RB go back and on 10 seconds; X and Y go to
//   the previous and next entry; B goes back.
// An entry plays to its end and the next one starts. Its layout is in PlayerPage.Layout.cs.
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
        private const double ControlsShownMs = 4000;
        // A moved bar plays from where it is once left alone this long.
        private const double ScrubSettleMs = 700;
        private const double FlashMs = 550;

        private enum Row { Bar, Buttons }
        private const int PlayButton = 2;

        private readonly DashboardContext context;
        private MediaPlayer player;
        // Counts the entries asked for, so an open that finishes after another was asked for is closed unseen.
        private int opening;
        private bool music;
        private double controlsUntil;
        private bool shown;
        private Row row = Row.Bar;
        private int focusedButton = PlayButton;
        // The bar moved and not yet played from: where to, when it was last moved, and the moves in a row.
        private bool scrubbing;
        private TimeSpan scrubTo;
        private double scrubLast;
        private int scrubMoves;
        private double flashUntil;
        private MediaState shownState;

        public PlayerPage(DashboardContext context)
        {
            this.context = context;
            InitializeLayout();
            overlay.Transitions = new Transitions { new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };
            ShowRow();
            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) => e.Handled = Press(e.Button, e.IsRepeat));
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

        // What a button does; false for one the page leaves to the frame (B goes back).
        private bool Press(GamePadButton button, bool repeat)
        {
            ShowControls();
            switch (button)
            {
                case GamePadButton.A:
                    if (scrubbing)
                    {
                        CommitScrub();
                    }
                    else if (row == Row.Buttons)
                    {
                        Invoke(focusedButton);
                    }
                    else
                    {
                        TogglePause();
                    }
                    return true;
                case GamePadButton.B:
                    if (scrubbing)
                    {
                        scrubbing = false;
                        LayoutBar();
                        return true;
                    }
                    return false;
                case GamePadButton.DPadLeft:
                case GamePadButton.DPadRight:
                    int direction = button == GamePadButton.DPadLeft ? -1 : 1;
                    if (row == Row.Bar)
                    {
                        Scrub(direction, repeat);
                    }
                    else
                    {
                        focusedButton = Math.Max(0, Math.Min(buttons.Length - 1, focusedButton + direction));
                        ShowRow();
                    }
                    return true;
                case GamePadButton.DPadDown:
                    row = Row.Buttons;
                    ShowRow();
                    return true;
                case GamePadButton.DPadUp:
                    row = Row.Bar;
                    ShowRow();
                    return true;
                case GamePadButton.LeftShoulder:
                    SeekBy(-SeekStep);
                    Flash(BackIcon, "10");
                    return true;
                case GamePadButton.RightShoulder:
                    SeekBy(SeekStep);
                    Flash(ForwardIcon, "10");
                    return true;
                case GamePadButton.X:
                    Next(-1, true);
                    return true;
                case GamePadButton.Y:
                    Next(1, true);
                    return true;
                default:
                    return false;
            }
        }

        // What each of the buttons does, by its place in the row.
        private void Invoke(int index)
        {
            switch (index)
            {
                case 0:
                    // Back to the start of the entry, as a player's previous does, unless it's only just started.
                    if (player != null && player.Position > TimeSpan.FromSeconds(5))
                    {
                        player.Seek(TimeSpan.Zero);
                    }
                    else
                    {
                        Next(-1, true);
                    }
                    break;
                case 1:
                    SeekBy(-SeekStep);
                    Flash(BackIcon, "10");
                    break;
                case PlayButton:
                    TogglePause();
                    break;
                case 3:
                    SeekBy(SeekStep);
                    Flash(ForwardIcon, "10");
                    break;
                case 4:
                    Next(1, true);
                    break;
            }
        }

        private void ShowRow()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].SetFocused(row == Row.Buttons && i == focusedButton);
            }
            LayoutBar();
        }

        // Moves the bar: 10 seconds a press, more the longer it's held, up to a 50th of the entry.
        private void Scrub(int direction, bool repeat)
        {
            if (player == null)
            {
                return;
            }
            if (!scrubbing)
            {
                scrubbing = true;
                scrubTo = player.Position;
                scrubMoves = 0;
            }
            scrubMoves = repeat ? scrubMoves + 1 : 0;
            double seconds = scrubMoves < 4 ? 10 : scrubMoves < 10 ? 30 : 60;
            if (player.Duration.HasValue)
            {
                seconds = Math.Max(seconds, scrubMoves < 10 ? 0 : player.Duration.Value.TotalSeconds / 50);
            }
            scrubTo = Clamp(scrubTo + TimeSpan.FromSeconds(direction * seconds));
            scrubLast = XboxApp.Now;
            LayoutBar();
        }

        private void CommitScrub()
        {
            scrubbing = false;
            if (player != null)
            {
                player.Seek(scrubTo);
            }
            LayoutBar();
        }

        private TimeSpan Clamp(TimeSpan to)
        {
            if (to < TimeSpan.Zero)
            {
                return TimeSpan.Zero;
            }
            if (player != null && player.Duration.HasValue && to > player.Duration.Value)
            {
                return player.Duration.Value;
            }
            return to;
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
                    ShowControls();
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
            artistText.IsVisible = artistText.Text.Length > 0;
            queueText.Text = Media.Queue.Count > 1 ? Strings.Format("Player.Queue", Media.Position + 1, Media.Queue.Count) : "";
            elapsedText.Text = "";
            remainingText.Text = "";
            errorText.Text = "";
            scrubbing = false;
            // Music keeps its details on screen, in the middle; a video's are at the top, and fade away.
            info.VerticalAlignment = music ? VerticalAlignment.Center : VerticalAlignment.Top;
            topScrim.IsVisible = !music;
            ShowControls();
            LayoutBar();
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
                Flash(PauseIcon, null);
            }
            else
            {
                if (player.State == MediaState.Ended)
                {
                    player.Seek(TimeSpan.Zero);
                }
                player.Play();
                Flash(PlayIcon, null);
            }
        }

        private void SeekBy(TimeSpan step)
        {
            if (player == null)
            {
                return;
            }
            scrubbing = false;
            player.Seek(Clamp(player.Position + step));
        }

        // Shows what a press did in the middle of the screen for a moment.
        private void Flash(string icon, string text)
        {
            flashIcon.Data = Geometry.Parse(icon);
            flashText.Text = text ?? "";
            flashText.IsVisible = text != null;
            flash.Opacity = 1;
            flashUntil = XboxApp.Now + FlashMs;
        }

        // Once a frame: the times and the bar, the play button's icon, a moved bar played from once it's left alone,
        // and a video's controls faded once they've been shown long enough.
        private void Tick()
        {
            double now = XboxApp.Now;
            if (scrubbing && now - scrubLast > ScrubSettleMs)
            {
                CommitScrub();
            }
            if (player != null)
            {
                TimeSpan position = scrubbing ? scrubTo : player.Position;
                TimeSpan? duration = player.Duration;
                elapsedText.Text = MediaPage.FormatTime(position);
                remainingText.Text = duration.HasValue ? "-" + MediaPage.FormatTime(duration.Value > position ? duration.Value - position : TimeSpan.Zero) : "";
                LayoutBar();
                MediaState state = player.State;
                if (state != shownState)
                {
                    shownState = state;
                    buttons[PlayButton].SetIcon(state == MediaState.Playing ? PauseIcon : PlayIcon);
                }
            }
            if (flash.Opacity > 0 && now > flashUntil)
            {
                flash.Opacity = 0;
            }
            bool keep = music || scrubbing || Error != null || player == null || player.State != MediaState.Playing;
            if (keep)
            {
                controlsUntil = Math.Max(controlsUntil, now + 1000);
            }
            if (now > controlsUntil && overlay.Opacity > 0)
            {
                overlay.Opacity = 0;
            }
        }

        // Places the bar's track, how far it's played (or moved to), its knob while the bar has focus, and the time
        // it's moved to over the knob.
        private void LayoutBar()
        {
            double width = bar.Bounds.Width;
            if (width <= 0)
            {
                return;
            }
            bool focused = row == Row.Bar;
            double height = focused ? BarHeightFocused : BarHeight;
            double middle = bar.Height / 2;
            double fraction = 0;
            if (player != null && player.Duration.HasValue && player.Duration.Value.TotalMilliseconds > 0)
            {
                TimeSpan at = scrubbing ? scrubTo : player.Position;
                fraction = Math.Max(0, Math.Min(1, at.TotalMilliseconds / player.Duration.Value.TotalMilliseconds));
            }
            double x = Math.Round(fraction * width);
            Set(barTrack, 0, middle - height / 2, width, height);
            Set(barFill, 0, middle - height / 2, x, height);
            barKnob.IsVisible = focused && player != null;
            Canvas.SetLeft(barKnob, x - KnobSize / 2);
            Canvas.SetTop(barKnob, middle - KnobSize / 2);
            scrubBubble.IsVisible = scrubbing;
            if (scrubbing)
            {
                scrubText.Text = MediaPage.FormatTime(scrubTo);
                double bubbleWidth = scrubBubble.Bounds.Width > 0 ? scrubBubble.Bounds.Width : 90;
                Canvas.SetLeft(scrubBubble, Math.Max(0, Math.Min(width - bubbleWidth, x - bubbleWidth / 2)));
                Canvas.SetTop(scrubBubble, middle - KnobSize / 2 - 46);
            }
        }

        private static void Set(Control control, double left, double top, double width, double height)
        {
            Canvas.SetLeft(control, left);
            Canvas.SetTop(control, top);
            control.Width = width;
            control.Height = height;
        }

        private void ShowControls()
        {
            controlsUntil = XboxApp.Now + ControlsShownMs;
            overlay.Opacity = 1;
        }

        private void ShowError(string text)
        {
            ShowControls();
            errorText.Text = text;
        }

        private void Close()
        {
            video.Player = null;
            shownState = 0;
            if (player != null)
            {
                player.Dispose();
                player = null;
            }
        }
    }
}
