// The player page on Avalonia, from PlayerPage.xaml.cs: plays what's queued in MediaService, one entry after another,
// with the ADK's MediaPlayer (over FFmpeg, in adkmedia.dll) and its VideoView. Silverlight played it with MediaElement
// and the console's MediaTransport; here the page takes the controller itself, as a streaming service's player does:
// - The controls show with any button and fade 4 seconds after the last while a video plays.
// - On the bar (where the controls start), left and right move it, faster the longer they're held, and the video
//   plays from there once they're let go for a moment or A is pressed; B puts it back. Down goes to the buttons.
// - On the buttons, left and right move between them and A presses one; up goes back to the bar.
// - Anywhere: A, while the bar isn't being moved, plays and pauses; LB and RB go back and on 10 seconds; X and Y go to
//   the previous and next entry; B goes back.
// - The left stick, pushed left or right, and the triggers (left back, right on) move the bar smoothly, faster the
//   further they're pushed or pulled; the video plays from there once they're let go.
// - A media remote's buttons, and a keyboard's media keys, do what's on them.
// - The audio and the subtitle buttons open the entry's tracks (PlayerPage.Tracks.cs).
// - A click of the right stick shows and hides the statistics: codecs, bit rates, frame rates,
//   the buffers, and what the decoder skips to keep up.
// An entry plays to its end and the next one starts. A video waits while the Guide is open, and keeps the console from
// dimming the screen while it plays. Its layout is PlayerPage.axaml.
using System;
using System.Linq;
using System.Threading;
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
        private const int AudioButton = 5;
        private const int SubtitleButton = 6;

        // Icons on a 24 by 24 grid.
        public const string PlayIcon = "M7,4 L20,12 L7,20 Z";
        public const string PauseIcon = "M6,4 H10 V20 H6 Z M14,4 H18 V20 H14 Z";
        public const string PreviousIcon = "M4,4 H7 V20 H4 Z M20,4 V20 L8,12 Z";
        public const string NextIcon = "M17,4 H20 V20 H17 Z M4,4 V20 L16,12 Z";
        public const string BackIcon = "M11,5 V19 L2,12 Z M21,5 V19 L12,12 Z";
        public const string ForwardIcon = "M3,5 V19 L12,12 Z M13,5 V19 L22,12 Z";

        private const double BarHeight = 4;
        private const double BarHeightFocused = 8;
        private const double KnobSize = 20;

        // The row of buttons, in order.
        private readonly RoundButton[] buttons;

        private readonly DashboardContext context;
        private MediaPlayer player;
        // Counts the entries asked for, so an open that finishes after another was asked for is closed unseen.
        private int opening;
        // Cancelled when the entry being opened isn't wanted any more: a server that doesn't answer isn't waited for.
        private CancellationTokenSource openCancel;
        // The video was playing when the Guide opened: it goes on when the Guide closes.
        private bool pausedForGuide;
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
            InitializeComponent();
            buttons = new[] { previousButton, backButton, playButton, forwardButton, nextButton, audioButton, subtitleButton };
            bar.SizeChanged += (_, _) => LayoutBar();
            ShowRow();
            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) => e.Handled = Press(e.Button, e.IsRepeat));
            AddHandler(GamePad.ThumbStickMovedEvent, (object sender, GamePadThumbStickMovedEventArgs e) =>
            {
                if (e.Side == GamePadSide.Left)
                {
                    stickX = Math.Abs(e.XPosition) > Math.Abs(e.YPosition) ? e.XPosition : 0;
                    e.Handled = true;
                }
            });
            AddHandler(GamePad.TriggerMovedEvent, (object sender, GamePadTriggerMovedEventArgs e) =>
            {
                if (e.Side == GamePadSide.Left)
                {
                    leftTrigger = e.Position;
                }
                else
                {
                    rightTrigger = e.Position;
                }
                e.Handled = true;
            });
            AddHandler(GamePad.MediaCommandEvent, (object sender, GamePadMediaCommandEventArgs e) => e.Handled = Do(e.Command, e.IsRepeat));
        }

        // The left stick's push along the bar, -1 to 1, and when the bar last moved with it.
        private double stickX;
        private double leftTrigger;
        private double rightTrigger;
        private double stickLast;
        // On top of the controller's own.
        private const double StickDeadZone = 0.1;

        // Moves the bar with the left stick or the triggers, once a frame: at full push a 15th of the entry a second (2 minutes at
        // least), at the edge of the dead zone a 15th of that, with the push squared in between.
        private void StickScrub(double now)
        {
            double pushed = stickX != 0 ? stickX : rightTrigger - leftTrigger;
            double push = Math.Abs(pushed);
            double elapsed = stickLast > 0 ? Math.Min(100, now - stickLast) : 0;
            stickLast = now;
            if (push < StickDeadZone || player == null || choices != null)
            {
                return;
            }
            if (!scrubbing)
            {
                scrubbing = true;
                scrubTo = player.Position;
                scrubMoves = 0;
            }
            double full = Math.Max(120, player.Duration.HasValue ? player.Duration.Value.TotalSeconds / 15 : 0);
            double amount = (push - StickDeadZone) / (1 - StickDeadZone);
            double speed = full * (1.0 / 15 + 14.0 / 15 * amount * amount);
            scrubTo = Clamp(scrubTo + TimeSpan.FromSeconds(Math.Sign(pushed) * speed * elapsed / 1000));
            scrubLast = now;
            row = Row.Bar;
            ShowRow();
            ShowControls();
        }

        // The statistics, and the counts they're worked out from at the last update, twice a second.
        private double statsLast;
        private MediaStats statsBefore;
        private long readBefore;

        private void ToggleStats()
        {
            stats.IsVisible = !stats.IsVisible;
            statsLast = 0;
            statsPast.Clear();
        }

        // The counts of the last seconds, oldest first. Frames a second are worked out over all of them: over the half
        // second between two updates a steady 24 frames a second counts 12 frames or 13, and read 23.2 or 25.2.
        private readonly System.Collections.Generic.Queue<(double At, MediaStats Stats)> statsPast = new System.Collections.Generic.Queue<(double, MediaStats)>();
        private const double StatsSpanMs = 4000;

        private void UpdateStats(double now)
        {
            if (!stats.IsVisible || now - statsLast < 500)
            {
                return;
            }
            double seconds = statsLast > 0 ? (now - statsLast) / 1000 : 0;
            statsLast = now;
            if (player == null)
            {
                statsText.Text = Error ?? "…";
                return;
            }
            var d = player.Details();
            MediaStats s = player.Stats;
            long read = Long(d, "read_bytes");
            var text = new System.Text.StringBuilder();
            string Get(string key) => d.TryGetValue(key, out string value) ? value : "";
            if (Get("video").Length > 0)
            {
                text.AppendLine(Get("video"));
            }
            else if (player.Width > 0)
            {
                text.AppendLine(string.Format("Video: {0}x{1}", player.Width, player.Height));
            }
            if (player.Width > 0)
            {
                text.AppendLine(string.Format("  {0:0.###} fps{1}", player.FrameRate, Rate(Long(d, "video_bitrate"), " · ")));
            }
            if (Get("audio").Length > 0)
            {
                text.AppendLine(Get("audio") + Rate(Long(d, "audio_bitrate"), " · "));
            }
            text.AppendLine((Get("container").Length > 0 ? Get("container") : player.Codecs) + Rate(Long(d, "bitrate"), " · ", " overall"));
            while (statsPast.Count > 0 && (now - statsPast.Peek().At > StatsSpanMs || statsPast.Peek().Stats.FramesDecoded > s.FramesDecoded))
            {
                statsPast.Dequeue();
            }
            (double pastAt, MediaStats past) = statsPast.Count > 0 ? statsPast.Peek() : (statsLast - seconds * 1000, statsBefore);
            statsPast.Enqueue((now, s));
            double span = (now - pastAt) / 1000;
            if (seconds > 0)
            {
                text.AppendLine(string.Format("Read: {0} now, {1:0.0} MB so far", Rate((read - readBefore) * 8 / seconds, ""), read / 1048576.0));
                text.AppendLine(string.Format("Frames a second: {0:0.0} decoded, {1:0.0} shown, {2:0.0} dropped ({3} dropped in all)",
                    (s.FramesDecoded - past.FramesDecoded) / span, (s.FramesShown - past.FramesShown) / span,
                    (s.FramesDropped - past.FramesDropped) / span, s.FramesDropped));
            }
            text.AppendLine(string.Format("Buffered: video {0} packets, {1:0.0} MB; audio {2} packets, {3:0.0} MB",
                s.VideoPacketsQueued, Long(d, "video_queue_bytes") / 1048576.0, s.AudioPacketsQueued, Long(d, "audio_queue_bytes") / 1048576.0));
            if (d.ContainsKey("clock_ms") && player.Width > 0)
            {
                text.AppendLine(string.Format("Video behind the clock: {0} ms", Long(d, "clock_ms") - Long(d, "shown_ms")));
            }
            if (d.ContainsKey("skip"))
            {
                string[] skips = { "nothing", "the loop filter", "the loop filter and every other non-reference frame",
                    "the loop filter and all non-reference frames" };
                long skip = Math.Max(0, Math.Min(skips.Length - 1, Long(d, "skip")));
                text.AppendLine(string.Format("Decoder: {0} threads ({1}), {2} for the conversion; skipping {3}",
                    Get("decoder_threads"), Get("threading"), Get("scale_threads"), skips[skip]));
            }
            text.Append(string.Format("Output: {0}x{1} {2}", player.Width, player.Height,
                Get("output") == "planes" ? "8-bit 4:2:0 planes" : "BGRA"));
            statsText.Text = text.ToString();
            statsBefore = s;
            readBefore = read;
        }

        private static long Long(System.Collections.Generic.Dictionary<string, string> d, string key)
        {
            return d.TryGetValue(key, out string value) && long.TryParse(value, out long n) ? n : 0;
        }

        // A bit rate as "8.2 Mb/s" or "640 kb/s", after a separator; nothing when it isn't known.
        private static string Rate(double bits, string before, string after = "")
        {
            if (bits <= 0)
            {
                return "";
            }
            return before + (bits >= 1e6 ? string.Format("{0:0.0} Mb/s", bits / 1e6) : string.Format("{0:0} kb/s", bits / 1e3)) + after;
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
            Guide.IsSystemUiOpenChanged += OnGuide;
            PlayCurrent();
            FocusHelper.Focus(holder);
        }

        protected override void OnNavigatedFrom()
        {
            shown = false;
            XboxApp.Frame -= Tick;
            Guide.IsSystemUiOpenChanged -= OnGuide;
            opening++;
            Close();
            if (Current == this)
            {
                Current = null;
            }
        }

        // The Guide, or one of the console's dialogs, opened or closed over the page. Music goes on under it.
        private void OnGuide(bool open)
        {
            stickX = leftTrigger = rightTrigger = 0;
            if (player == null || music)
            {
                return;
            }
            if (open)
            {
                if (player.State == MediaState.Playing)
                {
                    pausedForGuide = true;
                    player.Pause();
                }
            }
            else if (pausedForGuide)
            {
                pausedForGuide = false;
                player.Play();
            }
        }

        // What a media remote's button does, or a keyboard's media key; false for one the page has no use for.
        private bool Do(MediaCommand command, bool repeat)
        {
            switch (command)
            {
                case MediaCommand.Play:
                    if (scrubbing)
                    {
                        CommitScrub();
                    }
                    if (player != null && player.State != MediaState.Playing)
                    {
                        TogglePause();
                    }
                    break;
                case MediaCommand.Pause:
                    if (player != null && player.State == MediaState.Playing)
                    {
                        TogglePause();
                    }
                    break;
                case MediaCommand.PlayPause:
                    TogglePause();
                    break;
                case MediaCommand.Stop:
                    Frame?.GoBack();
                    return true;
                case MediaCommand.FastForward:
                case MediaCommand.Rewind:
                    row = Row.Bar;
                    Scrub(command == MediaCommand.Rewind ? -1 : 1, repeat);
                    ShowRow();
                    break;
                case MediaCommand.Next:
                    Next(1, true);
                    break;
                case MediaCommand.Previous:
                    Invoke(0);
                    break;
                case MediaCommand.Info:
                    ToggleStats();
                    return true;
                case MediaCommand.Audio:
                case MediaCommand.Subtitle:
                    // The button's list, or the next in it while it's open.
                    if (choices != null)
                    {
                        PressInChoices(GamePadButton.DPadDown);
                    }
                    else if (command == MediaCommand.Audio ? audioButton.IsVisible : subtitleButton.IsVisible)
                    {
                        Invoke(command == MediaCommand.Audio ? AudioButton : SubtitleButton);
                    }
                    break;
                case MediaCommand.Display:
                case MediaCommand.Menu:
                    break;
                default:
                    return false;
            }
            ShowControls();
            return true;
        }

        // What a button does; false for one the page leaves to the frame (B goes back).
        private bool Press(GamePadButton button, bool repeat)
        {
            if (button == GamePadButton.RightStick)
            {
                ToggleStats();
                return true;
            }
            ShowControls();
            if (choices != null)
            {
                PressInChoices(button);
                return true;
            }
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
                        int next = focusedButton + direction;
                        while (next >= 0 && next < buttons.Length && !buttons[next].IsVisible)
                        {
                            next += direction;
                        }
                        if (next >= 0 && next < buttons.Length)
                        {
                            focusedButton = next;
                            ShowRow();
                        }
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
                case AudioButton:
                    OpenAudio();
                    break;
                case SubtitleButton:
                    OpenSubtitles();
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
            statsLast = 0;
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
            openCancel = new CancellationTokenSource();
            CancellationToken cancel = openCancel.Token;
            MediaOptions options = OptionsFor(entry);
            try
            {
                source = await Task.Run(() =>
                {
                    string found = entry.Source.PlayerSource(entry);
                    MediaKind kind;
                    string format;
                    if (MediaFormats.IsUnplayable(found, out kind, out format))
                    {
                        throw new NotSupportedException(Strings.Format("MediaPage.CantPlayFiles", format));
                    }
                    return found;
                });
                opened = await Media.OpenAsync(source, options, cancel);
            }
            catch (OperationCanceledException)
            {
                return;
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
                    ShowError(e.IsProtected ? Strings.Get("Player.Protected") : Strings.Format("Player.CantPlayBecause", e.Message));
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
            ShowTracks();
            Log.Write("Player: {0} from {1}: {2}x{3}, {4}", entry, source, opened.Width, opened.Height, opened.Codecs);
            if (!music && Guide.IsSystemUiOpen)
            {
                // Opened under the Guide: it starts when the Guide closes.
                pausedForGuide = true;
                return;
            }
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
            StickScrub(now);
            UpdateStats(now);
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
                    ScreenSaver.Suppressed = !music && state == MediaState.Playing;
                    buttons[PlayButton].SetIcon(state == MediaState.Playing ? PauseIcon : PlayIcon);
                }
            }
            if (flash.Opacity > 0 && now > flashUntil)
            {
                flash.Opacity = 0;
            }
            bool keep = music || scrubbing || choices != null || Error != null || player == null || player.State != MediaState.Playing;
            if (keep)
            {
                controlsUntil = Math.Max(controlsUntil, now + 1000);
            }
            if (now > controlsUntil && overlay.Opacity > 0)
            {
                overlay.Opacity = 0;
                video.SubtitleBottomMargin = SubtitlesAlone;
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
            video.SubtitleBottomMargin = SubtitlesOverControls;
        }

        private void ShowError(string text)
        {
            ShowControls();
            errorText.Text = text;
        }

        private void Close()
        {
            if (openCancel != null)
            {
                openCancel.Cancel();
                openCancel = null;
            }
            pausedForGuide = false;
            ScreenSaver.Suppressed = false;
            HideTracks();
            video.Player = null;
            shownState = 0;
            if (player != null)
            {
                player.Dispose();
                player = null;
            }
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public PlayerPage()
        {
            InitializeComponent();
            overlay.Opacity = 1;
            kindText.Text = Strings.Get("Player.Kind.Video");
            queueText.Text = Strings.Format("Player.Queue", 2, 5);
            titleText.Text = "Concert";
            artistText.Text = "Live at the park  ·  2025";
            elapsedText.Text = "12:04";
            remainingText.Text = "-1:20:06";
            bar.SizeChanged += delegate
            {
                double middle = bar.Height / 2;
                Set(barTrack, 0, middle - BarHeight / 2, bar.Bounds.Width, BarHeight);
                Set(barFill, 0, middle - BarHeight / 2, System.Math.Round(bar.Bounds.Width * 0.13), BarHeight);
            };
        }
    }
}
