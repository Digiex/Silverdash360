using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Native;
using Silverdash360.Plugins;
using Silverdash360.Services;
using Silverlight360;

namespace Silverdash360.Modules
{
    /// <summary>
    /// How a shelf of titles is shown: which kinds of title, from which
    /// storage, in what order, and as covers or a list. Each shelf keeps its
    /// own, in <see cref="Settings"/>.
    /// </summary>
    public sealed class ShelfOptions
    {
        public const string All = "all";
        /// <summary>
        /// What a shelf shows unless set otherwise: titles there's something
        /// to start, without those only saves or add-ons are left of.
        /// </summary>
        public const string Installed = "installed";

        public sealed class Choice
        {
            public string Key;
            public string Name;
        }

        private sealed class Kind
        {
            public string Key;
            public string Name;
            public Func<TitleEntry, bool> Matches;
        }

        private static readonly List<Kind> Kinds = new List<Kind>
        {
            new Kind { Key = Installed, Name = Strings.Get("Shelf.Kind.Installed"), Matches = t => t.IsInstalled },
            new Kind { Key = "360", Name = Strings.Get("Shelf.Kind.Xbox360"), Matches = t => LaunchType(t) == ContentType.GameOnDemand || LaunchType(t) == ContentType.GameTitle },
            new Kind { Key = "arcade", Name = Strings.Get("Shelf.Kind.Arcade"), Matches = t => LaunchType(t) == ContentType.ArcadeTitle },
            new Kind { Key = "indie", Name = Strings.Get("Shelf.Kind.Indie"), Matches = t => LaunchType(t) == ContentType.Xna || LaunchType(t) == ContentType.CommunityGame },
            new Kind { Key = "demo", Name = Strings.Get("Shelf.Kind.Demos"), Matches = t => LaunchType(t) == ContentType.GameDemo },
            new Kind { Key = "xbox", Name = Strings.Get("Shelf.Kind.OriginalXbox"), Matches = t => t.Content.Any(c => c.Type == ContentType.XboxOriginalGame) || IsXbe(t) },
            new Kind { Key = "homebrew", Name = Strings.Get("Shelf.Kind.Homebrew"), Matches = t => t.LaunchItem == null && t.Executables.Count > 0 && !IsXbe(t) },
            new Kind { Key = "missing", Name = Strings.Get("Shelf.Kind.NotInstalled"), Matches = t => !t.IsInstalled },
        };

        public static readonly List<Choice> Sorts = new List<Choice>
        {
            new Choice { Key = "name", Name = Strings.Get("Shelf.Sort.Name") },
            new Choice { Key = "size", Name = Strings.Get("Shelf.Sort.Size") },
            new Choice { Key = "played", Name = Strings.Get("Shelf.Sort.Played") },
        };

        private static readonly Dictionary<uint, string> deviceNames = new Dictionary<uint, string>();
        private readonly string shelf;

        public ShelfOptions(string shelf)
        {
            this.shelf = shelf;
        }

        public string Shelf { get { return shelf; } }

        public string Show
        {
            get
            {
                string show = Settings.Get(shelf + ".show", Installed);
                // A plugin that's gone or off has no titles to show; the choice comes back with it.
                return IsOnePlugins(show) && !PluginRegistry.IsOn(show.Split(':')[1]) ? Installed : show;
            }
            set { Settings.Set(shelf + ".show", value); }
        }

        public string Location
        {
            get { return Settings.Get(shelf + ".location", All); }
            set { Settings.Set(shelf + ".location", value); }
        }

        public string Sort
        {
            get { return Settings.Get(shelf + ".sort", "name"); }
            set { Settings.Set(shelf + ".sort", value); }
        }

        /// <summary>A plays the title and Start shows its page; the other way round when off.</summary>
        public bool APlays
        {
            get { return Settings.GetBool(shelf + ".aplays", false); }
            set { Settings.SetBool(shelf + ".aplays", value); }
        }

        public bool ListView
        {
            get { return Settings.GetBool(shelf + ".list", false); }
            set { Settings.SetBool(shelf + ".list", value); }
        }

        public bool IsFiltered
        {
            get { return Show != Installed || Location != All; }
        }

        /// <summary>
        /// The kinds of title the shelf has: installed ones first, then
        /// everything, installed or not, then each kind.
        /// </summary>
        public List<Choice> ShowChoices(IEnumerable<TitleEntry> titles)
        {
            List<TitleEntry> list = titles.ToList();
            List<Choice> choices = new List<Choice>
            {
                new Choice { Key = Installed, Name = Strings.Get("Shelf.Kind.Installed") },
                new Choice { Key = All, Name = Strings.Get("Shelf.Kind.Everything") },
            };
            choices.AddRange(Kinds.Where(k => k.Key != Installed && list.Any(k.Matches))
                                  .Select(k => new Choice { Key = k.Key, Name = k.Name }));
            choices.AddRange(SourceChoices(list));
            return choices;
        }

        // Where titles come from, when plugins add some (PLUGINS.md, "Shelf options"): the console's, then Silverdash's
        // (every plugin's), then each plugin's, then each plugin's collections where it has more than one.
        private const string ConsoleKey = "console";
        public const string PluginsKey = "plugins";
        private const string PluginPrefix = "plugin:";
        private const string CollectionPrefix = "collection:";

        /// <summary>
        /// Whether a show key is one plugin's or one of its collections: the shells' sections list Silverdash's titles
        /// together (<see cref="PluginsKey"/>) instead.
        /// </summary>
        public static bool IsOnePlugins(string key)
        {
            return key.StartsWith(PluginPrefix) || key.StartsWith(CollectionPrefix);
        }

        private IEnumerable<Choice> SourceChoices(List<TitleEntry> list)
        {
            List<TitleEntry> fromPlugins = list.Where(t => t.Plugin != null).ToList();
            if (fromPlugins.Count == 0)
            {
                yield break;
            }
            if (fromPlugins.Count < list.Count)
            {
                yield return new Choice { Key = ConsoleKey, Name = Strings.Get("Shelf.Kind.Console") };
                yield return new Choice { Key = PluginsKey, Name = Strings.Get(shelf == "apps" ? "Shelf.Kind.SilverdashApps" : "Shelf.Kind.SilverdashGames") };
            }
            foreach (IGrouping<string, TitleEntry> plugin in fromPlugins.GroupBy(t => t.Plugin.Host.Id))
            {
                yield return new Choice { Key = PluginPrefix + plugin.Key, Name = plugin.First().Plugin.Host.Name };
                List<string> collections = plugin.Select(t => t.Plugin.Title.Collection).Where(c => !string.IsNullOrEmpty(c))
                                                 .Distinct().OrderBy(c => c, StringComparer.OrdinalIgnoreCase).ToList();
                if (collections.Count > 1)
                {
                    foreach (string collection in collections)
                    {
                        yield return new Choice { Key = CollectionPrefix + plugin.Key + ":" + collection, Name = collection };
                    }
                }
            }
        }

        // What a show key keeps; null for every title.
        private static Func<TitleEntry, bool> MatcherFor(string key)
        {
            Kind kind = Kinds.FirstOrDefault(k => k.Key == key);
            if (kind != null)
            {
                return kind.Matches;
            }
            if (key == ConsoleKey)
            {
                return t => t.Plugin == null;
            }
            if (key == PluginsKey)
            {
                return t => t.Plugin != null;
            }
            if (key.StartsWith(PluginPrefix))
            {
                string plugin = key.Substring(PluginPrefix.Length);
                return t => t.Plugin != null && t.Plugin.Host.Id == plugin;
            }
            if (key.StartsWith(CollectionPrefix))
            {
                string rest = key.Substring(CollectionPrefix.Length);
                int colon = rest.IndexOf(':');
                if (colon > 0)
                {
                    string plugin = rest.Substring(0, colon), collection = rest.Substring(colon + 1);
                    return t => t.Plugin != null && t.Plugin.Host.Id == plugin && t.Plugin.Title.Collection == collection;
                }
            }
            return null;
        }

        /// <summary>The titles of one kind (a <see cref="ShowChoices"/> key); all of them for a key that isn't a kind.</summary>
        public static IEnumerable<TitleEntry> OfKind(IEnumerable<TitleEntry> titles, string key)
        {
            Func<TitleEntry, bool> matches = MatcherFor(key);
            return matches != null ? titles.Where(matches) : titles;
        }

        /// <summary>The storage the shelf's titles are on, after "all".</summary>
        public List<Choice> LocationChoices(IEnumerable<TitleEntry> titles)
        {
            List<Choice> choices = new List<Choice> { new Choice { Key = All, Name = Strings.Get("Shelf.AllStorage") } };
            choices.AddRange(titles.Select(t => LocationOf(t)).Where(l => l != null).Distinct()
                                   .Select(l => new Choice { Key = l, Name = LocationName(l) })
                                   .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase));
            return choices;
        }

        /// <summary>The shelf's titles, filtered and in order.</summary>
        public List<TitleEntry> Apply(IEnumerable<TitleEntry> titles)
        {
            IEnumerable<TitleEntry> shown = titles;
            Func<TitleEntry, bool> matches = MatcherFor(Show);
            if (matches != null)
            {
                shown = shown.Where(matches);
            }
            string location = Location;
            if (location != All)
            {
                shown = shown.Where(t => LocationOf(t) == location);
            }
            switch (Sort)
            {
                case "size":
                    return shown.OrderByDescending(t => t.TotalSize)
                                .ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ToList();
                case "played":
                    // Never played last, by name.
                    return shown.OrderBy(t => t.LastPlayed.HasValue ? 0 : 1)
                                .ThenByDescending(t => t.LastPlayed.HasValue ? t.LastPlayed.Value.Ticks : 0)
                                .ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ToList();
                default:
                    return shown.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ToList();
            }
        }

        /// <summary>The choices, for the legend: such as "Arcade · Hard Drive · Size".</summary>
        public string Describe(IEnumerable<TitleEntry> titles)
        {
            List<string> parts = new List<string>();
            if (Show != All)
            {
                Choice show = ShowChoices(titles).FirstOrDefault(c => c.Key == Show);
                parts.Add(show != null ? show.Name : Show);
            }
            if (Location != All)
            {
                parts.Add(LocationName(Location));
            }
            parts.Add((Sorts.FirstOrDefault(s => s.Key == Sort) ?? Sorts[0]).Name);
            return string.Join("  ·  ", parts.ToArray());
        }

        private static uint LaunchType(TitleEntry title)
        {
            ContentItem launch = title.LaunchItem;
            return launch != null ? launch.Type : 0;
        }

        // An original Xbox game kept as a folder, started from its default.xbe.
        private static bool IsXbe(TitleEntry title)
        {
            return title.LaunchItem == null && title.Executable != null && title.Executable.IsOriginalXbox;
        }

        // A package's storage device, or an executable's drive; null when it
        // isn't installed.
        private static string LocationOf(TitleEntry title)
        {
            ContentItem launch = title.LaunchItem;
            if (launch != null)
            {
                return "device:" + launch.DeviceId.ToString("X8");
            }
            ExecutableItem executable = title.Executable;
            return executable != null ? "drive:" + executable.Drive : null;
        }

        private static string LocationName(string location)
        {
            if (location.StartsWith("drive:"))
            {
                string drive = location.Substring(6);
                int number;
                if (drive == "Hdd1")
                {
                    return Strings.Get("Shelf.HardDrive");
                }
                if (drive.StartsWith("Usb") && int.TryParse(drive.Substring(3), out number))
                {
                    return Strings.Format("Shelf.UsbStorage", number + 1);
                }
                return drive;
            }
            uint device;
            if (location.StartsWith("device:") &&
                uint.TryParse(location.Substring(7), System.Globalization.NumberStyles.HexNumber, null, out device))
            {
                return DeviceName(device);
            }
            return location;
        }

        // What the console calls a storage device, asked once each.
        private static string DeviceName(uint device)
        {
            string name;
            if (deviceNames.TryGetValue(device, out name))
            {
                return name;
            }
            name = device == TestLibrary.Device ? Strings.Get("Shelf.TestLibrary") : Strings.Format("Shelf.Storage", device);
            try
            {
                using (NativeBuffer buffer = new NativeBuffer(2 * 64))
                {
                    if (Xam.XamContentGetDeviceName(device, buffer.Address, 64) == Xam.ErrorSuccess)
                    {
                        string read = buffer.Utf16(0, 64).Trim();
                        if (read.Length > 0)
                        {
                            name = read;
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            deviceNames[device] = name;
            return name;
        }
    }
}
