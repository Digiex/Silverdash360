using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia.Controls;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Services.Media;

namespace Silverdash360.Modules
{
    /// <summary>
    /// Music, videos and pictures: the disc, the drives and the media servers
    /// on the network, like the console's media section.
    /// </summary>
    public sealed class MediaModule : DashboardModule
    {
        private TileGrid list;
        private bool searched;
        private bool waiting;

        // How long the user stays on the section before its drives are read
        // and media servers looked for, so passing it on the way to another
        // section costs nothing.
        private const int StopMs = 500;
        private List<IMediaSource> drives = new List<IMediaSource>();
        private DiscKind disc;

        public MediaModule(DashboardContext context) : base(context)
        {
            context.Media.ServersChanged += delegate { Show(); };
        }

        public override string Id { get { return "media"; } }
        public override string Header { get { return Strings.Get("Hub.Section.Media"); } }
        public override int Order { get { return 35; } }

        private sealed class Entry
        {
            public string Title;
            public string Detail;
            public Action Run;
        }

        protected override Control CreateView()
        {
            list = new TileGrid
            {
                Direction = ScrollDirection.Vertical,
                Lines = 2,
                TileWidth = 566,
                TileHeight = 72,
                Spacing = 10,
                TileTemplate = new RowTemplate(o =>
                {
                    Entry e = (Entry)o;
                    return new RowData { Title = e.Title, Subtitle = e.Detail, ArtSeed = (uint)e.Title.GetHashCode(), Dimmed = e.Run == null };
                }) { IconSize = 52 },
            };
            ForwardEdges(list, Edge.Left, Edge.Right);
            Grid = list;
            list.ItemInvoked += delegate(object sender, ItemEventArgs e)
            {
                Entry entry = (Entry)e.Item;
                if (entry.Run != null)
                {
                    entry.Run();
                }
            };
            return list;
        }

        public override void Activate()
        {
            Focus(list);
            if (waiting)
            {
                return;
            }
            waiting = true;
            Core.UiIdle.Run(() =>
            {
                waiting = false;
                // Still on screen: the hub lets go of a section it moved on from.
                if (list != null && list.Parent != null)
                {
                    // A disc or a USB drive may have come or gone since.
                    Refresh();
                    if (!searched)
                    {
                        searched = true;
                        Context.Media.Search();
                    }
                }
                return false;
            }, StopMs);
        }

        /// <summary>Reads the drives and the disc again, off the UI thread: a disc can take a while to spin up.</summary>
        public override void Refresh()
        {
            Core.Background.Run(() =>
            {
                List<IMediaSource> found = Context.Media.Drives();
                DiscKind kind = Context.Media.Disc();
                return new KeyValuePair<List<IMediaSource>, DiscKind>(found, kind);
            }, delegate(KeyValuePair<List<IMediaSource>, DiscKind> result, Exception error)
            {
                if (error == null)
                {
                    drives = result.Key;
                    disc = result.Value;
                }
                Show();
            });
        }

        private void Show()
        {
            if (list == null)
            {
                return;
            }
            MediaService media = Context.Media;
            List<Entry> entries = new List<Entry>();
            string discText = DiscText(disc);
            if (discText != null)
            {
                entries.Add(new Entry { Title = Strings.Get("Media.PlayDisc"), Detail = discText, Run = PlayDisc });
            }
            foreach (IMediaSource drive in drives)
            {
                IMediaSource source = drive;
                entries.Add(new Entry { Title = drive.Name, Detail = Strings.Get("Media.Drive.Detail"), Run = () => Context.OpenMedia(source, null) });
            }
            int videos = media.Downloads != null ? media.Downloads.Packages().Count : 0;
            if (videos > 0)
            {
                IMediaSource source = media.Downloads;
                entries.Add(new Entry
                {
                    Title = source.Name,
                    Detail = Strings.Count("Media.Downloads.Detail", videos),
                    Run = () => Context.OpenMedia(source, null),
                });
            }
            foreach (DlnaMediaSource server in media.Servers)
            {
                IMediaSource source = server;
                entries.Add(new Entry { Title = server.Name, Detail = server.Description, Run = () => Context.OpenMedia(source, null) });
            }
            entries.Add(media.IsSearching
                ? new Entry { Title = Strings.Get("Media.Searching"), Detail = Strings.Get("Media.Searching.Detail") }
                : new Entry
                {
                    Title = Strings.Get("Media.Search"),
                    Detail = media.Servers.Count == 0 ? Strings.Get("Media.Search.NoneFound") : Strings.Count("Media.Search.Found", media.Servers.Count),
                    Run = media.Search,
                });
            int selected = Math.Max(0, list.SelectedIndex);
            list.Items = entries.Cast<object>().ToList();
            list.SelectedIndex = Math.Min(selected, entries.Count - 1);
        }

        private static string DiscText(DiscKind kind)
        {
            switch (kind)
            {
                case DiscKind.Video: return Strings.Get("Media.Disc.Video");
                case DiscKind.Game: return Strings.Get("Media.Disc.Game");
                case DiscKind.OriginalXboxGame: return Strings.Get("Media.Disc.OriginalXbox");
                default: return null;
            }
        }

        private void PlayDisc()
        {
            Context.ShowStatus(Strings.Get("Context.StartingDisc"));
            string error = Context.Media.PlayDisc();
            if (error != null)
            {
                Context.ShowStatus(error);
            }
        }
    }
}
