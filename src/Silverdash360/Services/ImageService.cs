using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Native;
using Silverdash360.Services.Files;
using Silverlight360;

namespace Silverdash360.Services
{
    /// <summary>
    /// Art for titles and profiles: box art and backdrops from the Xbox
    /// Marketplace (<see cref="MarketplaceArt"/>), the thumbnails in package
    /// headers, the game tiles a profile keeps for the titles it played, and
    /// gamer pictures. Art is read when a tile asks for it, which with the
    /// grids' virtualizing is the tiles on screen. Images are read in the
    /// background and decoded on the UI thread when the user is quiet
    /// (<see cref="UiIdle"/>), newest first, and the most recently used are
    /// kept, up to <see cref="MaxImages"/> of them and <see cref="MaxPixels"/>
    /// pixels in all.
    /// </summary>
    public sealed class ImageService
    {
        // XamReadTile tile types.
        public const uint TileAchievement = 0;
        public const uint TileGameIcon = 1;
        public const uint TileGamerPicture = 2;

        // The image ID of a title's own image in its achievement data.
        public const ulong TitleImageId = 0x8000;

        /// <summary>
        /// Decoded images kept: a games row of a few hundred titles has a box
        /// front and an icon for each, mostly small, so the pixels below are
        /// the real limit.
        /// </summary>
        public const int MaxImages = 400;

        /// <summary>
        /// Decoded pixels kept, at four bytes each (24 MB): about 90 box
        /// fronts, or fewer with a backdrop or two.
        /// </summary>
#if SILVERDASH_PC
        public const int MaxPixels = 96 * 1024 * 1024;
#else
        public const int MaxPixels = 6 * 1024 * 1024;
#endif

        // Requests waiting for the worker. Scrolling fast through thousands
        // of titles asks for far more art than can be read; the newest
        // requests (the tiles on screen now) go first and the oldest are
        // dropped.
        private const int MaxQueued = 96;

        // Images read and waiting to be decoded, which hold their pixels.
        private const int MaxDecodes = 40;

        private sealed class Request
        {
            public string Key;
            public Func<ArtImage> Read;
            // Read online when that has nothing.
            public Func<ArtImage> Next;
        }

        // A worker reading requests, newest first. The icons, the box fronts
        // and backdrops on the console's drives, which are far larger files,
        // and the Marketplace's have one each, so a download waiting for an
        // answer, as one does with no internet until it times out, doesn't
        // hold up the pictures that are there already.
        private sealed class Reader
        {
            public readonly object QueueLock = new object();
            public readonly LinkedList<Request> Queue = new LinkedList<Request>();
            public readonly AutoResetEvent Queued = new AutoResetEvent(false);
            public string Name;
            public Thread Worker;
            public volatile bool Reading;

            public bool Busy
            {
                get
                {
                    lock (QueueLock)
                    {
                        return Reading || Queue.Count > 0;
                    }
                }
            }
        }

        private readonly Reader local = new Reader { Name = "Images" };
        private readonly Reader fronts = new Reader { Name = "Box fronts" };
        private readonly Reader online = new Reader { Name = "Marketplace images" };

        private readonly IContentSource source;
        private readonly Dictionary<string, ImageSource> cache = new Dictionary<string, ImageSource>();
        private readonly Dictionary<string, int> pixels = new Dictionary<string, int>();
        private int keptPixels;
        // The keys whose read had nothing, and when (Environment.TickCount): kept as no picture for NothingMs only.
        // A read has nothing for a title with no picture, but as well when the server didn't answer, is being left
        // alone for a while or a drive gave an error, and those have one later.
        private readonly Dictionary<string, int> nothing = new Dictionary<string, int>();
        private const int NothingMs = 5 * 60 * 1000;
        private readonly LinkedList<string> recent = new LinkedList<string>();
        private readonly Dictionary<string, List<Action<ImageSource>>> pending = new Dictionary<string, List<Action<ImageSource>>>();

        // Images read and waiting to be decoded, on the UI thread.
        private readonly LinkedList<KeyValuePair<string, ArtImage>> decodes = new LinkedList<KeyValuePair<string, ArtImage>>();
        private bool decoding;
        private int firstWaiting;

        // Images are shown a batch at a time: a frame that changes the screen
        // costs far more to draw than the decode, so while the reader has more
        // coming, read images wait for this many more, or this long.
        private const int BatchSize = 12;
        private const int BatchWaitMs = 300;

        public ImageService(IContentSource source)
        {
            this.source = source;
        }

        /// <summary>Aurora's art, which comes before any other; set by the app, null where there's none to look for.</summary>
        public AuroraArt Aurora { get; set; }

        /// <summary>Art the user gave titles kept as folders, which comes before what's downloaded; set by the app.</summary>
        public CustomArt Custom { get; set; }

        /// <summary>The drives, for the icons in executables; set by the app.</summary>
        public XboxFileSystem Files { get; set; }

        /// <summary>Images decoded since the start, their pixels, and the time taken; for the debug server.</summary>
        public int Decoded { get; private set; }
        public long DecodedPixels { get; private set; }
        public long DecodeTicks { get; private set; }

        /// <summary>Images kept decoded and their pixels.</summary>
        public int Kept { get { return cache.Count; } }
        public int KeptPixels { get { return keptPixels; } }

        /// <summary>Images asked for and not shown yet; on the UI thread.</summary>
        public int Pending { get { return pending.Count; } }

        /// <summary>
        /// Pictures read and shown as soon as they can be, with none of the waits for the user to be still: set
        /// while the start's splash is up, which hides the screen and stays until the first page's pictures are in
        /// (2026-12-24: those waits were 0.2 s of every start, the covers' reads begun a quarter second late).
        /// </summary>
        public volatile bool Eager;

        // A traced start (app.txt's env:XSDK_START_TRACE=1) marks each picture asked for and shown under the splash.
        private static bool Tracing
        {
#if SILVERDASH_PC
            get { return false; }
#else
            get { return Adk360.Platform.XboxApp.StartTrace; }
#endif
        }

        /// <summary>The title's art; the callback isn't called when there is none.</summary>
        public void TitleArt(TitleEntry title, uint userIndex, Action<ImageSource> done)
        {
            if (title.Plugin != null)
            {
                PluginArt("title:", title, CustomArt.Icon, title.Plugin.Title.Icon, done);
                return;
            }
            Get("title:" + title.Key, () => TitleIcon(title, userIndex), done);
        }

        /// <summary>A picture someone else reads, such as a plugin's, kept decoded by its key; the callback isn't called for none.</summary>
        public void Picture(string key, Func<byte[]> read, Action<ImageSource> done)
        {
            Get(key, () => read(), done);
        }

        // A plugin's title: the art the user gave it, else the plugin's (PLUGINS.md, "Games and apps").
        private void PluginArt(string kind, TitleEntry title, string customFile, Func<byte[]> plugin, Action<ImageSource> done)
        {
            Func<byte[]> read = title.Plugin.Host.GuardRead(plugin);
            Get(kind + title.Key, () => (Custom != null && CustomArt.FolderOf(title) != null ? Custom.Image(title, customFile) : null) ??
                                       (read != null ? read() : null), done);
        }

        /// <summary>
        /// The title's box front, Aurora's, the user's, the game's own or the
        /// Marketplace's; the callback isn't called when there's none.
        /// </summary>
        public void BoxArt(TitleEntry title, Action<ImageSource> done)
        {
            if (title.Plugin != null)
            {
                PluginArt("boxart:", title, CustomArt.BoxArt, title.Plugin.Title.BoxArt, done);
                return;
            }
            if (UserArt("boxart:", title, CustomArt.BoxArt, done))
            {
                return;
            }
            TitleImage("boxart:", title, delegate
            {
                // Taking a cover's pixels out is work a scrolling shelf would feel, and it isn't shown before it stops.
                if (!Eager)
                {
                    UiIdle.WaitWhileMoving(UiIdle.QuietMs);
                }
                return Aurora.Cover(title, true);
            }, CustomArt.BoxArt, MarketplaceArt.BoxArt,
                       () => NxeArt.BoxArt(Files, title), done);
        }

        /// <summary>
        /// Aurora's box front at its own size, twice a tile's, for the title's
        /// page; the callback isn't called when Aurora has none.
        /// </summary>
        public void LargeBoxArt(TitleEntry title, Action<ImageSource> done)
        {
            if (TitleOptions.ArtVersion(title.Key, CustomArt.BoxArt) == null && Aurora != null && Aurora.MayHave(title))
            {
                Get("front:" + title.ArtTitleId.ToString("X8"), () => Aurora.Cover(title, false), done, fronts);
            }
        }

        /// <summary>
        /// The title's backdrop, Aurora's, the user's, the game's own or the
        /// Marketplace's; the callback isn't called when there's none.
        /// </summary>
        public void Backdrop(TitleEntry title, Action<ImageSource> done)
        {
            if (title.Plugin != null)
            {
                PluginArt("backdrop:", title, CustomArt.Background, title.Plugin.Title.Backdrop, done);
                return;
            }
            if (UserArt("backdrop:", title, CustomArt.Background, done))
            {
                return;
            }
            TitleImage("backdrop:", title, () => Aurora.Background(title), CustomArt.Background, MarketplaceArt.Background,
                       () => NxeArt.Background(Files, title), done);
        }

        // The picture the user picked for the title on its page (TitleOptions) comes before any other. It's kept under
        // a key of its own that changes with the picture, so that another picked is shown at once.
        private bool UserArt(string kind, TitleEntry title, string file, Action<ImageSource> done)
        {
            string version = TitleOptions.ArtVersion(title.Key, file);
            if (version == null)
            {
                return false;
            }
            string key = title.Key;
            Get("user:" + kind + key + ":" + version, () => TitleOptions.Art(key, file), done);
            return true;
        }

        // A title with an art folder of its own is kept by its key, as
        // homebrew often shares a title ID; others by the ID their art is under.
        // What's on the drives comes first: Aurora's, the user's, then what the game brings beside its executable. It's
        // read apart from the downloads, so one that waits doesn't hold it up.
        private void TitleImage(string kind, TitleEntry title, Func<ArtImage> aurora, string customFile, string marketplaceFile,
                                Func<ArtImage> game, Action<ImageSource> done)
        {
            uint artId = title.ArtTitleId;
            bool own = Custom != null && CustomArt.FolderOf(title) != null;
            string key = kind + (own ? title.Key : artId.ToString("X8"));
            bool inAurora = Aurora != null && Aurora.MayHave(title);
#if SILVERDASH_PC
            // A launcher's game with no picture on this PC: its store's own (PcOnlineArt).
            Func<ArtImage> downloaded = delegate
            {
                byte[] fetched = PcOnlineArt.Image(title, customFile);
                return fetched != null ? (ArtImage)fetched : null;
            };
#else
            Func<ArtImage> downloaded = () => MarketplaceArt.Image(artId, marketplaceFile);
#endif
            if (inAurora || own)
            {
                Get(key, () => (inAurora ? aurora() : null) ?? (own ? Custom.Image(title, customFile) ?? game() : null),
                    done, fronts, downloaded);
                return;
            }
            Get(key, downloaded, done, online);
        }

        /// <summary>A package's own thumbnail, such as an add-on's.</summary>
        public void ContentArt(ContentItem item, Action<ImageSource> done)
        {
            Get("content:" + item.TitleId.ToString("X8") + "/" + item.FileName, () => PackagePng(item, false), done);
        }

        /// <summary>The thumbnail in a package file's header, for the file browser.</summary>
        public void PackageThumbnail(XboxFileSystem files, string path, Action<ImageSource> done)
        {
            Get("file:" + path, () => PackageHeader.ReadThumbnail(files, path), done);
        }

#if !SILVERDASH_PC
        // The executables with no icon on the console, by path, and the title ID theirs is asked for by online.
        private readonly Dictionary<string, uint> onlineIcons = new Dictionary<string, uint>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// An executable's icon, for the file browser: its own, or a disc's
        /// beside it; else the picture the library has for its title; else
        /// the one online, by its title ID, as most games' executables are
        /// encrypted. The callback isn't called when there's none.
        /// </summary>
        public void ExecutableIcon(string path, IList<TitleEntry> titles, uint userIndex, Action<ImageSource> done)
        {
            uint known;
            if (onlineIcons.TryGetValue(path, out known))
            {
                OnlineIcon(known, done);
                return;
            }
            Get("xex:" + path, delegate
            {
                byte[] png = path.EndsWith(".xex", StringComparison.OrdinalIgnoreCase) ? XexIcon.Read(Files, path) : null;
                if (png != null)
                {
                    return png;
                }
                // Homebrew and the system share their title IDs, so those are only looked for by their path.
                uint titleId = ExecutableScanner.TitleIdOf(Files, path);
                bool own = MarketplaceArt.Covers(titleId);
                TitleEntry title = titles.FirstOrDefault(
                    t => t.Executables.Any(e => string.Equals(e.Path, path, StringComparison.OrdinalIgnoreCase))) ??
                    (own ? titles.FirstOrDefault(t => t.TitleId == titleId) : null);
                ArtImage icon = title != null ? TitleIcon(title, userIndex) : null;
                if (icon == null && own)
                {
                    Background.OnUi(delegate
                    {
                        onlineIcons[path] = titleId;
                        OnlineIcon(titleId, done);
                    });
                }
                return icon;
            }, done);
        }

        // An original Xbox game not sold for the Xbox 360 has only a cover there.
        private void OnlineIcon(uint titleId, Action<ImageSource> done)
        {
            Get("icon:" + titleId.ToString("X8"),
                () => MarketplaceArt.Image(titleId, MarketplaceArt.Icon) ??
                      (TitleEntry.IsOriginalXboxTitleId(titleId) ? MarketplaceArt.Image(titleId, MarketplaceArt.BoxArt) : null),
                done, online);
        }
#endif

        public void GamerPicture(Gamer gamer, Action<ImageSource> done)
        {
            Get("gamer:" + gamer.XuidText, () =>
#if SILVERDASH_PC
                ProfileService.Picture(gamer), done);
#else
                ReadTile(TileGamerPicture, 0, 0, gamer.UserIndex), done);
#endif
        }

        /// <summary>
        /// An achievement's icon, from the profile's data for the title. The
        /// profile has the icons of unlocked achievements.
        /// </summary>
        public void AchievementArt(uint titleId, Achievement achievement, uint userIndex, Action<ImageSource> done)
        {
            Get(string.Format("achievement:{0:X8}/{1}", titleId, achievement.ImageId),
                () => ReadTile(TileAchievement, titleId, achievement.ImageId, userIndex), done);
        }

        private ArtImage TitleIcon(TitleEntry title, uint userIndex)
        {
            return (Aurora != null && Aurora.MayHave(title) ? Aurora.Icon(title) : null) ?? TitlePng(title, userIndex);
        }

        private byte[] TitlePng(TitleEntry title, uint userIndex)
        {
            // The icon the user gave it, then the package's.
            byte[] png = Custom != null ? Custom.Image(title, CustomArt.Icon) : null;
            if (png != null)
            {
                return png;
            }
            ContentItem launch = title.LaunchItem;
            png = launch != null ? PackagePng(launch, true) : null;
            if (png != null)
            {
                return png;
            }
            // The tile the profile has for a played game, then another
            // package's art. Saves rarely have art worth a read.
            png = title.Played != null ? ReadTile(TileGameIcon, title.TitleId, TitleImageId, userIndex) : null;
            if (png != null)
            {
                return png;
            }
            ContentItem other = title.Content.FirstOrDefault(c => c != launch && c.Type != ContentType.SavedGame);
            png = other != null ? PackagePng(other, true) : null;
#if !SILVERDASH_PC
            // Homebrew's is in the executable itself.
            for (int i = 0; png == null && i < title.Executables.Count; i++)
            {
                png = Files != null && title.Executables[i] != Library.XboxDashboard ? XexIcon.Read(Files, title.Executables[i].Path) : null;
            }
#endif
            return png;
        }

        // A package's thumbnail, preferring the title's or its own.
        private byte[] PackagePng(ContentItem item, bool titleFirst)
        {
            ContentMetadata metadata = source.ReadMetadata(item, true);
            if (metadata == null)
            {
                return null;
            }
            return titleFirst ? metadata.TitleThumbnailPng ?? metadata.ThumbnailPng
                              : metadata.ThumbnailPng ?? metadata.TitleThumbnailPng;
        }

        /// <summary>A tile's PNG from XamReadTile, or null.</summary>
        public static byte[] ReadTile(uint type, uint titleId, ulong imageId, uint userIndex)
        {
#if SILVERDASH_PC
            return null;
#else
            using (NativeBuffer size = new NativeBuffer(4))
            {
                // A null buffer asks for the size.
                Xam.XamReadTile(type, titleId, imageId, userIndex, 0, size.Address, 0);
                uint length = size.U32(0);
                if (length == 0 || length > 0x100000)
                {
                    return null;
                }
                using (NativeBuffer png = new NativeBuffer((int)length))
                {
                    size.SetU32(0, length);
                    if (Xam.XamReadTile(type, titleId, imageId, userIndex, png.Address, size.Address, 0) != Xam.ErrorSuccess)
                    {
                        return null;
                    }
                    return png.Slice(0, (int)Math.Min(length, size.U32(0)));
                }
            }
#endif
        }

        private void Get(string key, Func<ArtImage> read, Action<ImageSource> done)
        {
            Get(key, read, done, local);
        }

        // next is asked online when read, which isn't, has nothing.
        private void Get(string key, Func<ArtImage> read, Action<ImageSource> done, Reader reader, Func<ArtImage> next = null)
        {
            ImageSource image;
            if (cache.TryGetValue(key, out image))
            {
                int since;
                if (image != null || !nothing.TryGetValue(key, out since) || Environment.TickCount - since < NothingMs)
                {
                    recent.Remove(key);
                    recent.AddLast(key);
                    if (image != null)
                    {
                        done(image);
                    }
                    return;
                }
                // A read that had nothing, long enough ago: it's read again, below.
                Forget(key);
            }
            List<Action<ImageSource>> waiting;
            if (pending.TryGetValue(key, out waiting))
            {
                waiting.Add(done);
                return;
            }
            pending.Add(key, new List<Action<ImageSource>> { done });
            if (Eager && Tracing)
            {
                Dashboard.Trace("picture asked: " + key);
            }
            Enqueue(new Request { Key = key, Read = read, Next = next }, reader);
        }

        // On the UI thread, when the worker has read one: it's decoded when
        // the user is quiet. Past MaxDecodes the oldest are dropped, as reads
        // are, to be asked for again if their tiles come back.
        private void Arrived(string key, ArtImage read)
        {
            if (!pending.ContainsKey(key))
            {
                read?.Release();
                return;
            }
            if (Eager)
            {
                Finish(key, read);
                if (Tracing)
                {
                    Dashboard.Trace("picture in: " + key + ", " + pending.Count + " pending");
                }
                return;
            }
            if (decodes.Count == 0)
            {
                firstWaiting = Environment.TickCount;
            }
            decodes.AddLast(new KeyValuePair<string, ArtImage>(key, read));
            while (decodes.Count > MaxDecodes)
            {
                pending.Remove(decodes.First.Value.Key);
                decodes.First.Value.Value?.Release();
                decodes.RemoveFirst();
            }
            if (!decoding)
            {
                decoding = true;
                UiIdle.Run(DecodeNext, UiIdle.QuietMs);
            }
        }

        // A batch of the images read, newest first, as they're likely on
        // screen.
        private bool DecodeNext()
        {
            if (decodes.Count == 0)
            {
                decoding = false;
                return false;
            }
            if (ReaderBusy && decodes.Count < BatchSize && Environment.TickCount - firstWaiting < BatchWaitMs)
            {
                return true;
            }
            while (decodes.Count > 0 && UiIdle.HasTime)
            {
                KeyValuePair<string, ArtImage> next = decodes.Last.Value;
                decodes.RemoveLast();
                Finish(next.Key, next.Value);
            }
            firstWaiting = Environment.TickCount;
            decoding = decodes.Count > 0;
            return decoding;
        }

        private bool ReaderBusy
        {
            get { return local.Busy || fronts.Busy || online.Busy; }
        }

        private void Finish(string key, ArtImage read)
        {
            List<Action<ImageSource>> callbacks;
            if (!pending.TryGetValue(key, out callbacks))
            {
                read?.Release();
                return;
            }
            pending.Remove(key);
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            ImageSource image = Decode(key, read);
            DecodeTicks += System.Diagnostics.Stopwatch.GetTimestamp() - start;
            Decoded++;
            BitmapSource decoded = image as BitmapSource;
            if (decoded != null)
            {
                DecodedPixels += decoded.PixelWidth * decoded.PixelHeight;
            }
            Keep(key, image);
            if (read == null)
            {
                // What was read and can't be shown stays so; a read with nothing is tried again in a while.
                nothing[key] = Environment.TickCount;
            }
            if (image != null)
            {
                foreach (Action<ImageSource> callback in callbacks)
                {
                    callback(image);
                }
            }
        }

        private void Enqueue(Request request, Reader reader)
        {
            List<string> dropped = new List<string>();
            lock (reader.QueueLock)
            {
                reader.Queue.AddLast(request);
                while (reader.Queue.Count > MaxQueued)
                {
                    dropped.Add(reader.Queue.First.Value.Key);
                    reader.Queue.RemoveFirst();
                }
                if (reader.Worker == null)
                {
                    reader.Worker = new Thread(() => Work(reader)) { IsBackground = true, Name = reader.Name };
                    reader.Worker.Start();
                }
            }
            // Asked for again, a dropped image is read then.
            foreach (string key in dropped)
            {
                pending.Remove(key);
            }
            reader.Queued.Set();
        }

        // A reader's worker, newest request first.
        private void Work(Reader reader)
        {
            while (true)
            {
                Request request = null;
                lock (reader.QueueLock)
                {
                    if (reader.Queue.Count > 0)
                    {
                        request = reader.Queue.Last.Value;
                        reader.Queue.RemoveLast();
                    }
                    reader.Reading = request != null;
                }
                if (request == null)
                {
                    Activity.Images = "idle";
                    reader.Queued.WaitOne();
                    continue;
                }
                ArtImage read = null;
                Activity.Images = request.Key;
                try
                {
                    read = request.Read();
                }
                catch (Exception e)
                {
                    Log.Write("Couldn't read art for {0}: {1}", request.Key, e.Message);
                }
                Activity.Images = request.Key + " (done)";
                if (read == null && request.Next != null)
                {
                    Background.OnUi(delegate
                    {
                        if (pending.ContainsKey(request.Key))
                        {
                            Enqueue(new Request { Key = request.Key, Read = request.Next }, online);
                        }
                    });
                    continue;
                }
                Background.OnUi(() => Arrived(request.Key, read));
            }
        }

        // Icons up to this size are checked for having anything to show.
        private const int CheckedPixels = 128 * 128;

        // A PNG, a JPEG or pixels; null for an icon with nothing to show, such as
        // the fully transparent thumbnail some packages carry.
        private static ImageSource Decode(string key, ArtImage read)
        {
            if (read == null || (read.File != null && read.File.Length < 8))
            {
                return null;
            }
            try
            {
                if (read.Pixels != null)
                {
                    PixelImage image = new PixelImage(read.Width, read.Height, read.Pixels);
                    read.Release();
                    return image;
                }
                BitmapImage bitmap = new BitmapImage();
                bitmap.SetSource(new MemoryStream(read.File));
                if (bitmap.PixelWidth * bitmap.PixelHeight <= CheckedPixels && IsBlank(bitmap))
                {
                    return null;
                }
                return bitmap;
            }
            catch (Exception e)
            {
                Log.Write("Couldn't decode the image for {0}: {1}", key, e.Message);
                return null;
            }
        }

        // No pixel that isn't fully transparent. Every pixel is looked at, so
        // an icon with only a little drawn on it isn't taken for blank.
        private static bool IsBlank(BitmapSource bitmap)
        {
            return !BitmapSource.AnyAlpha(bitmap.Bitmap);
        }

        // Keeps an image, dropping the least recently used past the limits.
        private void Keep(string key, ImageSource image)
        {
            Forget(key);
            BitmapSource bitmap = image as BitmapSource;
            int size = bitmap != null ? bitmap.PixelWidth * bitmap.PixelHeight : 0;
            cache[key] = image;
            pixels[key] = size;
            keptPixels += size;
            recent.AddLast(key);
            while (recent.Count > 1 && (recent.Count > MaxImages || keptPixels > MaxPixels))
            {
                Forget(recent.First.Value);
            }
        }

        private void Forget(string key)
        {
            int size;
            if (pixels.TryGetValue(key, out size))
            {
                keptPixels -= size;
                pixels.Remove(key);
            }
            cache.Remove(key);
            recent.Remove(key);
            nothing.Remove(key);
        }

        /// <summary>Forgets a plugin's pictures (its titles' and those it asked for itself), as when it's loaded again.</summary>
        public void ForgetPlugin(string id)
        {
            // "boxart:<id>:<key>", "plugin:<id>:<key>": after the kind, the plugin's id.
            foreach (string key in cache.Keys.ToList())
            {
                int kind = key.IndexOf(':');
                if (kind >= 0 && string.Compare(key, kind + 1, id + ":", 0, id.Length + 1, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    Forget(key);
                }
            }
        }

        /// <summary>Forgets everything, for when the library is read again.</summary>
        public void Clear()
        {
            cache.Clear();
            pixels.Clear();
            keptPixels = 0;
            recent.Clear();
            nothing.Clear();
        }
    }
}
