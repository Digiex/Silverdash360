using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Adk360.Platform;
using Silverdash360.Services;
using Silverdash360.Modules;
using Silverdash360.Pages;
using Silverdash360.Services.Media;

namespace Silverdash360.Debugging
{
    /// <summary>
    /// The media section: its sources, folders, playing and what the player is
    /// doing. The Silverlight build's, with the player's state read from the
    /// ADK's MediaPlayer (the disc commands aren't here).
    /// </summary>
    public sealed class MediaCommands : IDebugCommands
    {
        private readonly DashboardContext context;

        public MediaCommands(DashboardContext context)
        {
            this.context = context;
        }

        private MediaService Media { get { return context.Media; } }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("media.sources", "", "The drives with media, the disc and the media servers found.", r => Sources());
            commands.Add("media.search", "[timeoutMs]", "Looks for media servers and waits for the search to end.", Search);
            commands.Add("media.ssdp", "[target] [ms]", "An SSDP M-SEARCH (ssdp:all by default): who answers, and with what.", r =>
            {
                List<string> who = new List<string>();
                List<string> answers = Ssdp.Ask(r.Arg(0, "ssdp:all"), r.Int(1, 4000),
                                                (ip, port) => who.Add(NetSockets.FromNumber(ip).ToString() + ":" + port));
                return new JsonObject { { "from", who }, { "answers", answers.Select(a => a.Length > 300 ? a.Substring(0, 300) : a).ToList() } };
            });
            commands.Add("media.add", "<descriptionUrl>", "Adds a media server by the URL of its description.", r =>
            {
                Uri location;
                if (!Uri.TryCreate(r.Arg(0, "URL", true), UriKind.Absolute, out location))
                {
                    throw new DebugException("Not a URL.");
                }
                DlnaMediaSource server = Media.AddServer(location);
                // It's listed on the UI thread.
                int start = Environment.TickCount;
                while (Media.Find(server.Key) == null && Environment.TickCount - start < 5000)
                {
                    Thread.Sleep(20);
                }
                return Source(server);
            });
            commands.Add("media.list", "<source> [id]", "A folder of a source (its top level without an ID).", List);
            commands.Add("media.play", "<source> <folderId|-> <index>", "Plays or shows an entry of a folder, as A on it does.", Play);
            commands.Add("media.state", "", "What the player or picture viewer is doing.", r => UiThread.Invoke(() => State()));
            commands.Add("media.relaybuffer", "[bytes]", "The receive buffer of the relay's connections (0: the title's).", r =>
            {
                if (r.Args.Count > 0)
                {
                    LocalMediaServer.UpstreamReceiveBuffer = int.Parse(r.Args[0]);
                }
                return LocalMediaServer.UpstreamReceiveBuffer;
            });
            commands.Add("media.next", "[step]", "Moves along the queue, as Y and X do.", Next);
            commands.Add("media.control", "<pause|play|seek> [ms]", "Pauses, plays, or seeks the player to ms, as its buttons do.", Control);
            commands.Add("media.track", "<audio|subtitle> <index>", "Plays another of the audio tracks, or shows other subtitles (-1: none), as the player's lists do, without keeping the choice.", PickTrack);
            commands.Add("media.open", "<drivePath|url> [playMs] [seekMs]",
                         "Opens a drive file or a URL through the media server as the player page does (MediaService.Open), " +
                         "without a page: the time the open took, or its error, then the position after playMs (from seekMs).", OpenDirect);
            commands.Add("media.url", "<drivePath|url> [relay]",
                         "The media server's URL for a drive file (%-escaped) or a URL, for a client on the network: /fetch/ " +
                         "(HttpClient, https too), or /relay/ (plain HTTP, as DLNA's) with relay.", r =>
            {
                string what = r.Arg(0, "what", true);
                Uri url = what.StartsWith("/")
                    ? Media.LocalServer.UrlFor(Uri.UnescapeDataString(what))
                    : r.Arg(1, "") == "relay"
                        ? Media.LocalServer.RelayFor(new Uri(what, UriKind.Absolute))
                        : Media.LocalServer.RelayFor(new Uri(what, UriKind.Absolute), null);
                return url.ToString();
            });
        }

        private JsonObject Sources()
        {
            return new JsonObject
            {
                { "disc", Media.Disc().ToString() },
                { "drives", Media.Drives().Select(s => Source(s)).ToList() },
                { "servers", Media.Servers.Select(s => Source(s)).ToList() },
                { "searching", Media.IsSearching },
                { "lastSearch", Media.LastSearch },
            };
        }

        private static JsonObject Source(IMediaSource source)
        {
            return new JsonObject { { "key", source.Key }, { "name", source.Name }, { "description", source.Description } };
        }

        private object Search(DebugRequest request)
        {
            int timeout = request.Int(0, 15000);
            UiThread.Invoke(() => Media.Search());
            int start = Environment.TickCount;
            Thread.Sleep(100);
            while (Media.IsSearching && Environment.TickCount - start < timeout)
            {
                Thread.Sleep(50);
            }
            JsonObject result = Sources();
            result.Add("searchMs", Environment.TickCount - start);
            return result;
        }

        private IMediaSource FindSource(DebugRequest request)
        {
            string key = request.Arg(0, "source", true);
            IMediaSource source = Media.Find(key);
            if (source == null)
            {
                throw new DebugException("No source " + key + ". \"media.sources\" lists them.");
            }
            return source;
        }

        private static MediaEntry Folder(IMediaSource source, string id)
        {
            return id == null || id == "-" ? null : new MediaEntry { Source = source, Id = id, Name = id, Kind = MediaKind.Folder };
        }

        private object List(DebugRequest request)
        {
            IMediaSource source = FindSource(request);
            int start = Environment.TickCount;
            List<MediaEntry> entries = source.List(Folder(source, request.Arg(1, null)));
            return new JsonObject
            {
                { "listMs", Environment.TickCount - start },
                { "count", entries.Count },
                { "entries", entries.Take(500).Select(e => Entry(e)).ToList() },
            };
        }

        private object Play(DebugRequest request)
        {
            IMediaSource source = FindSource(request);
            List<MediaEntry> entries = source.List(Folder(source, request.Arg(1, "folder ID or -", true)));
            int index = request.Int(2, 0);
            if (index < 0 || index >= entries.Count || entries[index].IsFolder)
            {
                throw new DebugException("Entry " + index + " isn't media.");
            }
            UiThread.Invoke(() => context.PlayMedia(entries, entries[index]));
            Thread.Sleep(600);
            return UiThread.Invoke(() => State());
        }

        private object Next(DebugRequest request)
        {
            int step = request.Int(0, 1);
            UiThread.Invoke(() =>
            {
                if (PlayerPage.Current == null)
                {
                    throw new DebugException("The player isn't shown.");
                }
                PlayerPage.Current.Next(step, true);
            });
            Thread.Sleep(300);
            return UiThread.Invoke(() => State());
        }

        private object Control(DebugRequest request)
        {
            string what = request.Arg(0, "pause|play|seek", true);
            int ms = request.Int(1, 0);
            UiThread.Invoke(() =>
            {
                // A shell's own player screen isn't a PlayerPage: then the kit's one open player.
                MediaPlayer player = PlayerPage.Current != null ? PlayerPage.Current.Player : OpenPlayer();
                if (player == null)
                {
                    throw new DebugException("Nothing is playing.");
                }
                switch (what)
                {
                    case "pause": player.Pause(); break;
                    case "play": player.Play(); break;
                    case "seek": player.Seek(TimeSpan.FromMilliseconds(ms)); break;
                    default: throw new DebugException("pause, play or seek.");
                }
            });
            Thread.Sleep(300);
            return UiThread.Invoke(() => State());
        }

        private object PickTrack(DebugRequest request)
        {
            bool audio = request.Arg(0, "audio|subtitle", true) == "audio";
            int index = request.Int(1, -1);
            UiThread.Invoke(() =>
            {
                MediaPlayer player = PlayerPage.Current != null ? PlayerPage.Current.Player : OpenPlayer();
                if (player == null)
                {
                    throw new DebugException("Nothing is playing.");
                }
                if (audio)
                {
                    player.AudioTrack = index;
                }
                else
                {
                    player.SubtitleTrack = index;
                }
            });
            Thread.Sleep(300);
            return UiThread.Invoke(() => State());
        }

        private object OpenDirect(DebugRequest request)
        {
            string what = request.Arg(0, "drivePath|url", true);
            int playMs = request.Int(1, 5000);
            int seekMs = request.Int(2, -1);
            if (OpenPlayer() != null)
            {
                throw new DebugException("A player is open: close it first (ui.back).");
            }
            // A drive path %-escaped, as the debug server's arguments can't hold spaces. A URL goes as a plugin's
            // stream does (/fetch/, over HttpClient: https and HLS too); /relay/ is plain HTTP, for DLNA servers.
            string source = what.StartsWith("/")
                ? Media.LocalServer.UrlFor(Uri.UnescapeDataString(what)).ToString()
                : Media.LocalServer.RelayFor(new Uri(what, UriKind.Absolute), null).ToString();
            JsonObject result = new JsonObject();
            long started = Environment.TickCount64;
            MediaPlayer player;
            try
            {
                player = Media.Open(source);
            }
            catch (Exception e)
            {
                result.Add("openMs", Environment.TickCount64 - started);
                result.Add("error", e.GetType().Name + ": " + e.Message);
                return result;
            }
            using (player)
            {
                result.Add("openMs", Environment.TickCount64 - started);
                result.Add("durationMs", player.Duration.HasValue ? (long)player.Duration.Value.TotalMilliseconds : -1);
                result.Add("codecs", player.Codecs);
                UiThread.Invoke(() =>
                {
                    if (seekMs >= 0)
                    {
                        player.Seek(TimeSpan.FromMilliseconds(seekMs));
                    }
                    player.Play();
                });
                Thread.Sleep(playMs);
                UiThread.Invoke(() =>
                {
                    result.Add("state", player.State.ToString());
                    result.Add("positionMs", (long)player.Position.TotalMilliseconds);
                    // The position goes on with the sound alone, or with neither decoded: these say what was.
                    result.Add("framesDecoded", player.Stats.FramesDecoded);
                    result.Add("audioFramesPlayed", player.Stats.AudioFramesPlayed);
                });
            }
            return result;
        }

        private static object Track(MediaTrack track)
        {
            return string.Join(" ", new[] { track.Index.ToString(), track.Language, track.Codec, track.Title,
                                            track.IsDefault ? "default" : null, track.IsForced ? "forced" : null }
                .Where(s => !string.IsNullOrEmpty(s)));
        }

        private static MediaPlayer OpenPlayer()
        {
            var field = typeof(MediaPlayer).GetField("open", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return field != null ? field.GetValue(null) as MediaPlayer : null;
        }

        private JsonObject State()
        {
            MediaEntry current = Media.Current;
            JsonObject state = new JsonObject
            {
                { "page", Dashboard.Frame.Page != null ? Dashboard.Frame.Page.GetType().Name : null },
                { "current", current != null ? Entry(current) : null },
                { "position", Media.Position },
                { "queue", Media.Queue != null ? Media.Queue.Count : 0 },
            };
            PlayerPage page = PlayerPage.Current;
            // A shell's own player screen isn't a PlayerPage: then the kit's one open player, which it doesn't name.
            MediaPlayer openPlayer = page == null ? OpenPlayer() : null;
            if (page != null || openPlayer != null)
            {
                MediaPlayer player = page != null ? page.Player : openPlayer;
                JsonObject shown = new JsonObject
                {
                    // Opening until the player is there (Silverlight's MediaElement said Opening too).
                    { "state", player != null ? player.State.ToString() : page.Error != null ? "Failed" : "Opening" },
                    { "positionMs", player != null ? (long)player.Position.TotalMilliseconds : 0 },
                    { "durationMs", player != null && player.Duration.HasValue ? (long?)player.Duration.Value.TotalMilliseconds : null },
                    { "error", page != null ? page.Error : null },
                };
                if (player != null)
                {
                    MediaStats stats = player.Stats;
                    shown.Add("width", player.Width);
                    shown.Add("height", player.Height);
                    shown.Add("codecs", player.Codecs);
                    shown.Add("aspect", player.AspectRatio);
                    shown.Add("audioTracks", player.AudioTracks.Select(Track).ToList());
                    shown.Add("audioTrack", player.AudioTrack);
                    shown.Add("subtitleTracks", player.SubtitleTracks.Select(Track).ToList());
                    shown.Add("subtitleTrack", player.SubtitleTrack);
                    shown.Add("subtitle", player.SubtitleText);
                    shown.Add("screenSaverOff", ScreenSaver.Suppressed);
                    shown.Add("framesShown", stats.FramesShown);
                    shown.Add("framesDropped", stats.FramesDropped);
                    shown.Add("audioFramesPlayed", stats.AudioFramesPlayed);
                    shown.Add("audioFramesSilent", stats.AudioFramesSilent);
                    shown.Add("framesDecoded", stats.FramesDecoded);
                    // The player's own figures: its skip level, the frames decoded ahead, drops for want of a buffer.
                    var details = new JsonObject();
                    foreach (var pair in player.Details())
                        if (pair.Key is "skip" or "frames_ahead" or "frames_ahead_limit" or "dropped_no_buffer" or "resyncs" or
                            "video_queue_bytes" or "read_bytes" or "clock_ms" or "shown_ms")
                            details.Add(pair.Key, pair.Value);
                    shown.Add("details", details);
                }
                state.Add("player", shown);
            }
            PicturePage picture = PicturePage.Current;
            if (picture != null)
            {
                state.Add("picture", new JsonObject
                {
                    { "width", picture.PictureSize.Width },
                    { "height", picture.PictureSize.Height },
                    { "status", picture.Status },
                });
            }
            return state;
        }

        private static JsonObject Entry(MediaEntry e)
        {
            return new JsonObject
            {
                { "id", e.Id },
                { "name", e.Name },
                { "kind", e.Kind.ToString() },
                { "size", e.Size },
                { "artist", e.Artist },
                { "album", e.Album },
                { "durationMs", e.Duration.HasValue ? (long?)e.Duration.Value.TotalMilliseconds : null },
                { "url", e.Url != null ? e.Url.ToString() : null },
                { "unplayable", e.Unplayable },
            };
        }
    }
}
