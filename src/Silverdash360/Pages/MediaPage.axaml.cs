// The media page on Avalonia, from MediaPage.xaml.cs. Its layout, from MediaPage.xaml, is MediaPage.axaml.
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Modules;
using DashTheme = Silverdash360.Controls.Theme;
using Silverdash360.Services;
using Silverdash360.Services.Media;

namespace Silverdash360.Pages
{
    /// <summary>
    /// A folder of a media source: its folders, then its music, videos and
    /// pictures, filtered with LB/RB. A opens a folder, or plays the media
    /// with the rest of its kind in the folder queued after it.
    /// </summary>
    public sealed partial class MediaPage : AppPage
    {
        public const string Address = "/Pages/MediaPage.xaml";

        private static DashboardContext Context;

        private const int CachedFolders = 8;

        private static int lastFilter;
        // The last folders listed, so coming back from the player doesn't ask
        // a media server again.
        private static readonly List<KeyValuePair<string, List<MediaEntry>>> cache =
            new List<KeyValuePair<string, List<MediaEntry>>>();

        private sealed class Filter
        {
            public string Name;
            public MediaKind? Kind;
            // What the folder shows when it has none of the kind.
            public string Empty;
        }

        private readonly List<Filter> filters = new List<Filter>
        {
            new Filter { Name = Strings.Get("MediaPage.Filter.All"), Empty = Strings.Get("MediaPage.Empty.All") },
            new Filter { Name = Strings.Get("MediaPage.Filter.Music"), Kind = MediaKind.Music, Empty = Strings.Get("MediaPage.Empty.Music") },
            new Filter { Name = Strings.Get("MediaPage.Filter.Videos"), Kind = MediaKind.Video, Empty = Strings.Get("MediaPage.Empty.Videos") },
            new Filter { Name = Strings.Get("MediaPage.Filter.Pictures"), Kind = MediaKind.Picture, Empty = Strings.Get("MediaPage.Empty.Pictures") },
        };

        private readonly List<TextBlock> filterHeaders = new List<TextBlock>();
        private IMediaSource source;
        private MediaEntry folder;
        private List<MediaEntry> entries = new List<MediaEntry>();
        private int filter;
        private bool loading;

        public MediaPage(DashboardContext context)
        {
            Context = context;
            InitializeComponent();
            Items.TileTemplate = new RowTemplate(o => Row((MediaEntry)o)) { IconSize = 52 };
            Items.ItemInvoked += delegate(object sender, ItemEventArgs e) { Open((MediaEntry)e.Item); };
            Items.SelectionChanged += delegate
            {
                MediaEntry entry = Items.SelectedItem as MediaEntry;
                StatusText.Text = entry == null ? "" : entry.Size > 0 ? SystemService.FormatSize(entry.Size) : "";
            };
            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) =>
            {
                if (e.Button == GamePadButton.LeftShoulder || e.Button == GamePadButton.RightShoulder)
                {
                    ShowFilter((filter + (e.Button == GamePadButton.RightShoulder ? 1 : filters.Count - 1)) % filters.Count);
                    e.Handled = true;
                }
            });
            foreach (Filter f in filters)
            {
                TextBlock header = DashTheme.TextBlock(f.Name, 24, DashTheme.SubText);
                header.Margin = new Thickness(0, 0, 28, 0);
                filterHeaders.Add(header);
                Filters.Children.Add(header);
            }
        }

        private string pageKey;
        private int backRow = -1;

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            pageKey = e.Address;
            backRow = BackSelection.Arrived(pageKey);
            IReadOnlyDictionary<string, string> query = e.Query;
            string key, id, name;
            query.TryGetValue("source", out key);
            query.TryGetValue("id", out id);
            query.TryGetValue("name", out name);
            source = key != null ? Context.Media.Find(key) : null;
            FocusHelper.Focus(Items);
            if (source == null)
            {
                SourceText.Text = Strings.Get("MediaPage.Media");
                FolderText.Text = Strings.Get("MediaPage.NotAvailable");
                Items.EmptyText = Strings.Get("MediaPage.SourceGone");
                Items.Items = null;
                return;
            }
            folder = id != null ? new MediaEntry { Source = source, Id = id, Name = name, Kind = MediaKind.Folder } : null;
            SourceText.Text = source.Name;
            FolderText.Text = folder != null ? folder.Name : source.Name;
            filter = lastFilter;
            Load(key + "|" + id);
            Context.Library.Changed += LibraryChanged;
        }

        protected override void OnNavigatedFrom()
        {
            BackSelection.Leaving(pageKey, Items);
            Context.Library.Changed -= LibraryChanged;
        }

        // The downloaded videos come from the library, which may still be
        // reading the drives when the page opens.
        private void LibraryChanged(object sender, EventArgs e)
        {
            if (source is DownloadedVideoSource)
            {
                Silverdash360.Core.Background.OnUi(() => Load(null));
            }
        }

        private void Load(string cacheKey)
        {
            // Only a media server's folders are kept: the console's own are
            // quick to list again, and change as the library does.
            if (!(source is DlnaMediaSource))
            {
                cacheKey = null;
            }
            List<MediaEntry> cached = cache.Where(c => c.Key == cacheKey).Select(c => c.Value).FirstOrDefault();
            if (cached != null)
            {
                entries = cached;
                ShowFilter(filter);
                return;
            }
            loading = true;
            entries = new List<MediaEntry>();
            ShowFilter(filter);
            IMediaSource listing = source;
            MediaEntry at = folder;
            Silverdash360.Core.Background.Run(() => listing.List(at), delegate(List<MediaEntry> result, Exception error)
            {
                loading = false;
                if (error != null)
                {
                    Items.EmptyText = Strings.Format("MediaPage.CouldNotRead", error.Message);
                    Items.Items = null;
                    return;
                }
                entries = result;
                if (cacheKey != null)
                {
                    cache.Add(new KeyValuePair<string, List<MediaEntry>>(cacheKey, result));
                    if (cache.Count > CachedFolders)
                    {
                        cache.RemoveAt(0);
                    }
                }
                ShowFilter(filter);
            });
        }

        private void ShowFilter(int index)
        {
            filter = lastFilter = index;
            for (int i = 0; i < filterHeaders.Count; i++)
            {
                filterHeaders[i].Foreground = i == index ? DashTheme.Text : DashTheme.SubText;
                filterHeaders[i].FontWeight = i == index ? FontWeight.Bold : FontWeight.Normal;
            }
            MediaKind? kind = filters[index].Kind;
            List<MediaEntry> shown = entries.Where(e => e.IsFolder || kind == null || e.Kind == kind).ToList();
            Items.EmptyText = loading ? Strings.Get("MediaPage.Loading") : filters[index].Empty;
            Items.Items = shown.Cast<object>().ToList();
            // Once the folder is listed; while loading it has no rows.
            if (!loading)
            {
                BackSelection.Restore(Items, ref backRow);
            }
        }

        private void Open(MediaEntry entry)
        {
            if (entry.IsFolder)
            {
                Context.OpenMedia(source, entry);
                return;
            }
            if (entry.Unplayable != null)
            {
                StatusText.Text = Strings.Format("MediaPage.CantPlayFiles", entry.Unplayable);
                return;
            }
            List<MediaEntry> shown = Items.Items.Cast<MediaEntry>().Where(e => e.Unplayable == null).ToList();
            Context.PlayMedia(shown, entry);
        }

        private static RowData Row(MediaEntry entry)
        {
            List<string> details = new List<string>();
            if (!entry.IsFolder)
            {
                details.Add(entry.Unplayable != null ? Strings.Format("MediaPage.Unplayable", entry.Unplayable)
                                                     : MediaFormats.NameOf(entry.Kind));
            }
            if (!string.IsNullOrEmpty(entry.Artist))
            {
                details.Add(entry.Artist);
            }
            if (!string.IsNullOrEmpty(entry.Album))
            {
                details.Add(entry.Album);
            }
            return new RowData
            {
                Title = entry.Name,
                Subtitle = entry.IsFolder ? Strings.Get("MediaPage.Folder") : string.Join("  ·  ", details.ToArray()),
                Detail = entry.Duration.HasValue ? FormatTime(entry.Duration.Value)
                    : entry.Size > 0 ? SystemService.FormatSize(entry.Size) : "",
                ArtSeed = (uint)entry.Name.GetHashCode(),
                Dimmed = entry.Unplayable != null,
                // A downloaded video's own thumbnail, as the console's dashboard shows it.
                Art = entry.Package != null ? (Action<Action<IImage>>)(done => Context.Images.ContentArt(entry.Package, image => done(image)))
                    : PluginArt(entry),
            };
        }

        // A plugin source's picture for the entry (PLUGINS.md, "Media"); null for none.
        private static Action<Action<IImage>> PluginArt(MediaEntry entry)
        {
            Plugins.IMediaSourceArt art = entry.Source as Plugins.IMediaSourceArt;
            Plugins.PluginHost host = art != null ? Plugins.PluginRegistry.HostOf(entry.Source) : null;
            if (host == null)
            {
                return null;
            }
            return done => host.Picture("media:" + entry.Source.Key + ":" + entry.Id, () => art.Art(entry), done);
        }

        public static string FormatTime(TimeSpan time)
        {
            return time.TotalHours >= 1
                ? string.Format("{0}:{1:00}:{2:00}", (int)time.TotalHours, time.Minutes, time.Seconds)
                : string.Format("{0}:{1:00}", time.Minutes, time.Seconds);
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public MediaPage()
        {
            InitializeComponent();
            SourceText.Text = "Hdd1";
            FolderText.Text = "Videos";
            DesignSamples.Headers(Filters, Strings.Get("MediaPage.Filter.All"), Strings.Get("MediaPage.Filter.Videos"),
                                  Strings.Get("MediaPage.Filter.Music"), Strings.Get("MediaPage.Filter.Pictures"));
            DesignSamples.Rows(Items, 52, "Holidays|" + Strings.Get("MediaPage.Folder"), "Concert.mp4|MP4  ·  1280 x 720|1:32:10",
                               "Garden timelapse.mkv|MKV  ·  1920 x 1080|4:05", "Theme song.mp3|MP3  ·  320 kbit/s|3:41");
            StatusText.Text = "1.2 GB";
        }
    }
}
