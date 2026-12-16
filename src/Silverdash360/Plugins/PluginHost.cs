// A plugin's one handle on Silverdash (PLUGINS.md, "The code a plugin writes"): what it registers (titles, media
// sources, settings, pages, recent items), its own settings and files, and the app's services it may use.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Lists;
using Silverdash360.Modules;
using Silverdash360.Native;
using Silverdash360.Services;
using Silverdash360.Services.Files;
using Silverdash360.Services.Media;

namespace Silverdash360.Plugins
{
    public sealed class PluginHost
    {
        /// <summary>
        /// The version of what plugins are built against (this namespace, and the few app types it hands over); a
        /// plugin declaring another isn't loaded. Raise it when they change incompatibly.
        /// </summary>
        public const int ApiVersion = 1;
        /// <summary>The oldest version whose plugins still run: raise it only when one no longer would.</summary>
        public const int OldestApiVersion = 1;

        /// <summary>Whether a plugin built for a version runs here.</summary>
        public static bool Takes(int api)
        {
            return api >= OldestApiVersion && api <= ApiVersion;
        }

        private readonly PluginInfo info;
        private readonly DashboardContext context;
        private Dictionary<string, string> strings;

        internal PluginHost(PluginInfo info, DashboardContext context)
        {
            this.info = info;
            this.context = context;
            Settings = new PluginSettings("Plugins/" + info.Id + "/settings.txt");
        }

        internal PluginInfo Info { get { return info; } }

        internal readonly List<ITitleSource> TitleSources = new List<ITitleSource>();
        internal readonly List<IMediaSource> MediaSources = new List<IMediaSource>();
        internal readonly List<PluginSetting> PluginSettingsList = new List<PluginSetting>();
        internal readonly Dictionary<string, Func<PageArgs, PluginPageContent>> Pages =
            new Dictionary<string, Func<PageArgs, PluginPageContent>>(StringComparer.OrdinalIgnoreCase);
        internal readonly HashSet<uint> HiddenPlayed = new HashSet<uint>();
        internal Func<MenuEntry> MainSetting;

        public string Id { get { return info.Id; } }

        /// <summary>The plugin's name, from plugin.json.</summary>
        public string Name { get { return info.Name; } }

        /// <summary>The plugin's folder beside default.xex (Plugins\&lt;id&gt;), for System.IO.</summary>
        public string Folder { get { return info.Folder; } }

        /// <summary>The plugin's folder as the file browser names it, such as /Hdd1/Apps/Silverdash360/Plugins/retro; null when unknown.</summary>
        public string FolderPath
        {
            get
            {
                string app = AppFolder.Path(context.Ftp.Files);
                return app != null ? app + "/" + PluginRegistry.FolderName + "/" + info.Id : null;
            }
        }

        /// <summary>The plugin's own settings, kept in Data\Plugins\&lt;id&gt;\settings.txt.</summary>
        public PluginSettings Settings { get; private set; }

        /// <summary>The console's drives, as the file browser has them (/Hdd1, /Usb0...); calls block.</summary>
        public XboxFileSystem Files { get { return context.Ftp.Files; } }

        /// <summary>A file the plugin keeps in Data\Plugins\&lt;id&gt;\; null when it isn't there. Blocks: not on the UI thread.</summary>
        public byte[] ReadData(string name)
        {
            lock (AppStorage.Lock)
            {
                return AppStorage.ReadBytes(DataName(name));
            }
        }

        /// <summary>Writes a file the plugin keeps; whether it was written. Blocks: not on the UI thread.</summary>
        public bool WriteData(string name, byte[] bytes)
        {
            lock (AppStorage.Lock)
            {
                return AppStorage.WriteBytes(DataName(name), bytes, null);
            }
        }

        private string DataName(string name)
        {
            if (name.Contains("..") || name.StartsWith("/") || name.StartsWith("\\"))
            {
                throw new ArgumentException("A data file's name stays in the plugin's folder: " + name);
            }
            return "Plugins/" + info.Id + "/" + name.Replace('\\', '/');
        }

        /// <summary>
        /// Decodes a picture, through the queue and limits the dashboard's own pictures go through, and calls back on
        /// the UI thread; not at all when read gives null. Key keeps it decoded (unique within the plugin).
        /// </summary>
        public void Picture(string key, Func<byte[]> read, Action<IImage> done)
        {
            context.Images.Picture("plugin:" + info.Id + ":" + key, Guard(read), image => done(image));
        }

        /// <summary>
        /// An http://127.0.0.1 address the player can open, served by the dashboard's media server, which fetches uri
        /// (https too) with these request headers. An HLS playlist's segments and variants go through it too.
        /// </summary>
        public Uri Relay(Uri uri, IDictionary<string, string> headers)
        {
            return context.Media.LocalServer.RelayFor(uri, headers);
        }

        /// <summary>A string in the language shown, from Assets\Strings\&lt;language&gt;.txt (key=value), else en.txt, else fallback.</summary>
        public string Text(string key, string fallback)
        {
            if (strings == null)
            {
                Dictionary<string, string> read = new Dictionary<string, string>();
                ReadStrings(read, "en");
                if (Strings.Language != null && Strings.Language != "en")
                {
                    ReadStrings(read, Strings.Language);
                }
                strings = read;
            }
            string value;
            return strings.TryGetValue(key, out value) ? value : fallback;
        }

        private void ReadStrings(Dictionary<string, string> into, string language)
        {
            string file = Path.Combine(info.Folder, "Assets", "Strings", language + ".txt");
            if (!File.Exists(file))
            {
                int dash = language.IndexOf('-');
                file = dash > 0 ? Path.Combine(info.Folder, "Assets", "Strings", language.Substring(0, dash) + ".txt") : file;
                if (!File.Exists(file))
                {
                    return;
                }
            }
            foreach (string line in File.ReadAllLines(file, Encoding.UTF8))
            {
                int equals = line.IndexOf('=');
                if (equals > 0 && !line.StartsWith("#"))
                {
                    into[line.Substring(0, equals).Trim()] = line.Substring(equals + 1).Trim().Replace("\\n", "\n");
                }
            }
        }

        // What it registers.

        /// <summary>Adds games or apps; Silverdash lists them now and when TitlesChanged is called.</summary>
        public void AddTitles(ITitleSource source)
        {
            lock (TitleSources)
            {
                TitleSources.Add(source);
            }
        }

        /// <summary>Adds a source to media, after the media servers.</summary>
        public void AddMediaSource(IMediaSource source)
        {
            lock (MediaSources)
            {
                MediaSources.Add(source);
            }
            PluginRegistry.OnMediaChanged();
        }

        /// <summary>Adds a setting to the plugin's page in settings (Settings, Plugins, its name).</summary>
        public void AddSetting(PluginSetting setting)
        {
            lock (PluginSettingsList)
            {
                PluginSettingsList.Add(setting);
            }
        }

        /// <summary>
        /// Adds one entry to settings' own list, after Dashboard style, made each time settings is shown: for something
        /// the user changes often, such as signing in. A second call replaces the first.
        /// </summary>
        public void AddMainSetting(Func<MenuEntry> entry)
        {
            MainSetting = entry;
        }

        /// <summary>Adds a page by name, made each time it's opened (on the UI thread) through Navigate.</summary>
        public void AddPage(string name, Func<PageArgs, PluginPageContent> make)
        {
            lock (Pages)
            {
                Pages[name] = make;
            }
        }

        /// <summary>
        /// Puts an item at the top of the recent list, such as a video to go on watching: a TitleEntry of kind Media
        /// that A starts. A key already there moves up.
        /// </summary>
        public void AddRecent(string key, string name, Func<byte[]> art, Action start)
        {
            PluginRegistry.AddRecentItem(this, new PluginTitle
            {
                Key = key, Name = name, Kind = Model.TitleKind.Media, Icon = art, Start = start,
            });
        }

        /// <summary>Keeps a title ID off the recent list, such as an emulator's own.</summary>
        public void HidePlayed(uint titleId)
        {
            lock (HiddenPlayed)
            {
                HiddenPlayed.Add(titleId);
            }
        }

        /// <summary>The plugin's titles changed: Silverdash lists them again.</summary>
        public void TitlesChanged()
        {
            PluginRegistry.ListTitles(info);
        }

        /// <summary>What a media source lists, or whether it opens, changed: media is drawn again.</summary>
        public void MediaChanged()
        {
            PluginRegistry.OnMediaChanged();
        }

        // Going places.

        /// <summary>Opens one of the plugin's pages, with a query its PageArgs has; on the UI thread.</summary>
        public void Navigate(string page, IDictionary<string, string> query)
        {
            context.Navigate(new Uri(PluginPage.AddressOf(info.Id, page, query), UriKind.Relative));
        }

        /// <summary>Opens a title's page, one of the plugin's by its Key; on the UI thread.</summary>
        public void OpenTitle(string key)
        {
            Model.TitleEntry title = context.Library.Find(info.Id + ":" + key);
            if (title != null)
            {
                context.OpenTitle(title);
            }
        }

        /// <summary>Shows a short message in the footer.</summary>
        public void ShowStatus(string text)
        {
            context.ShowStatus(text);
        }

        /// <summary>Plays media through Silverdash's player: the entry, with the rest of its kind in the list after it.</summary>
        public void Play(IList<MediaEntry> list, MediaEntry entry)
        {
            context.PlayMedia(list, entry);
        }

        /// <summary>Opens a media source at a folder (null for its top) on Silverdash's media page.</summary>
        public void OpenMedia(IMediaSource source, MediaEntry folder)
        {
            context.OpenMedia(source, folder);
        }

        /// <summary>
        /// Starts an executable, path as the file browser names it (/Hdd1/...), with its folder (null: the
        /// executable's) as D: and a command line (null for none). Silverdash ends; this returns only when it can't
        /// start it, with why.
        /// </summary>
        public string Launch(string path, string folder, string commandLine)
        {
            XboxFileSystem files = context.Ftp.Files;
            string device, deviceFolder;
            try
            {
                device = files.DevicePath(path);
                deviceFolder = files.DevicePath(folder ?? path.Substring(0, path.LastIndexOf('/')));
            }
            catch (Exception e)
            {
                return e.Message;
            }
            Log("launching {0} ({1})", path, commandLine ?? "no command line");
            SystemService.Leave(() => Xam.XamLoaderLaunchTitleEx(device, deviceFolder, commandLine, 0));
            return Strings.Format("System.Launch.Failed", Path.GetFileName(path));
        }

        /// <summary>A line in Silverdash's log, after the plugin's id.</summary>
        public void Log(string format, params object[] args)
        {
            Core.Log.Write("Plugin " + info.Id + ": " + (args.Length > 0 ? string.Format(format, args) : format));
        }

        // What the plugin does when the player chooses something of its, on the UI thread: an exception goes to the log
        // and the footer. Null stays null, for an entry that does nothing.
        internal Action Guard(Action run)
        {
            return run == null ? null : (Action)(() =>
            {
                try
                {
                    run();
                }
                catch (Exception e)
                {
                    Log("{0}", e);
                    ShowStatus(Strings.Format("Plugins.Failed", info.Name, e.Message));
                }
            });
        }

        // A plugin's reader that throws gives no picture, not an error in the image queue.
        private Func<byte[]> Guard(Func<byte[]> read)
        {
            return () =>
            {
                try
                {
                    return read != null ? read() : null;
                }
                catch (Exception e)
                {
                    Log("a picture failed: {0}", e.Message);
                    return null;
                }
            };
        }

        internal Func<byte[]> GuardRead(Func<byte[]> read)
        {
            return read == null ? null : Guard(read);
        }
    }

    /// <summary>A plugin's settings: keys and values in a file of its own, read once, written in the background.</summary>
    public sealed class PluginSettings
    {
        private readonly string file;
        private readonly object sync = new object();
        private Dictionary<string, string> values;
        private bool saving, saveAgain;

        internal PluginSettings(string file)
        {
            this.file = file;
        }

        private Dictionary<string, string> Values
        {
            get
            {
                lock (sync)
                {
                    if (values == null)
                    {
                        values = new Dictionary<string, string>();
                        string text;
                        lock (AppStorage.Lock)
                        {
                            text = AppStorage.ReadText(file);
                        }
                        foreach (string line in (text ?? "").Split('\n'))
                        {
                            int equals = line.IndexOf('=');
                            if (equals > 0)
                            {
                                values[line.Substring(0, equals).Trim()] = line.Substring(equals + 1).Trim();
                            }
                        }
                    }
                    return values;
                }
            }
        }

        public string Get(string key, string fallback)
        {
            Dictionary<string, string> all = Values;
            lock (sync)
            {
                string value;
                return all.TryGetValue(key, out value) ? value : fallback;
            }
        }

        public bool GetBool(string key, bool fallback)
        {
            string value = Get(key, null);
            return value == null ? fallback : value == "on" || value == "true" || value == "1";
        }

        public void Set(string key, string value)
        {
            Dictionary<string, string> all = Values;
            lock (sync)
            {
                if (value == null)
                {
                    all.Remove(key);
                }
                else
                {
                    all[key] = value.Replace('\n', ' ').Replace('\r', ' ');
                }
                if (saving)
                {
                    saveAgain = true;
                    return;
                }
                saving = true;
            }
            System.Threading.ThreadPool.QueueUserWorkItem(delegate { Save(); });
        }

        public void SetBool(string key, bool value)
        {
            Set(key, value ? "on" : "off");
        }

        private void Save()
        {
            while (true)
            {
                string text;
                lock (sync)
                {
                    saveAgain = false;
                    text = string.Concat(values.Select(p => p.Key + "=" + p.Value + "\n"));
                }
                lock (AppStorage.Lock)
                {
                    AppStorage.WriteText(file, text);
                }
                lock (sync)
                {
                    if (!saveAgain)
                    {
                        saving = false;
                        return;
                    }
                }
            }
        }
    }
}
