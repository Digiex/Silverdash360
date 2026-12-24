// A shelf of titles (games or apps), whatever shell draws it: its titles through its filters and order, headed by
// letters when sorted by name and long, or the letters alone, and what's said about a title or a letter. Lists\ has the
// dashboard's lists as every shell shows them; nothing here knows what they look like (no Avalonia, no kit controls).
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Input;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;

namespace Silverdash360.Lists
{
    /// <summary>A letter heading the titles that start with it; "#" for digits and symbols.</summary>
    public sealed class LetterGroup
    {
        public string Letter;
        public int Count;
    }

    public sealed class Shelf : IDisposable
    {
        // Letters head the titles only in a shelf at least this many screens long: in a shorter one they take room and
        // save little scrolling.
        private const int LetterScreens = 4;

        private readonly DashboardContext context;
        private readonly string countKey;
        private readonly Func<Library, IEnumerable<TitleEntry>> select;
        private readonly string emptyText;
        private readonly Func<int, string> countText;

        /// <summary>
        /// A shelf: id names it in English and keys its settings, header is what's shown, and countKey's .One and
        /// .Other count its titles ("12 games").
        /// </summary>
        public Shelf(DashboardContext context, string id, string header, string countKey, int order,
                     Func<Library, IEnumerable<TitleEntry>> select, string emptyText)
        {
            this.context = context;
            Id = id;
            Header = header;
            Order = order;
            this.countKey = countKey;
            this.select = select;
            this.emptyText = emptyText;
            Options = new ShelfOptions(id);
            Settings.Loaded += OnSettingsLoaded;
        }

        private void OnSettingsLoaded(object sender, EventArgs e)
        {
            OnOptionsChanged();
        }

        /// <summary>The shelf is no longer one of the shelves (they were made again): it stops following the settings.</summary>
        public void Dispose()
        {
            Settings.Loaded -= OnSettingsLoaded;
        }

        /// <summary>A plugin's shelf (PLUGINS.md, "A shelf of its own"): its count said as countText says it.</summary>
        public Shelf(DashboardContext context, string id, string header, Func<int, string> countText, int order,
                     Func<Library, IEnumerable<TitleEntry>> select, string emptyText)
            : this(context, id, header, (string)null, order, select, emptyText)
        {
            this.countText = countText;
        }

        public string Id { get; private set; }
        public string Header { get; private set; }

        /// <summary>Where the shelf goes among the sections, lowest first.</summary>
        public int Order { get; private set; }

        /// <summary>The shelf's filters, order and view.</summary>
        public ShelfOptions Options { get; private set; }

        /// <summary>The options changed (the shelf's options page, or the settings read): show the shelf again.</summary>
        public event EventHandler OptionsChanged;

        /// <summary>Says the options changed.</summary>
        public void OnOptionsChanged()
        {
            if (OptionsChanged != null)
            {
                OptionsChanged(this, EventArgs.Empty);
            }
        }

        /// <summary>Every title the shelf has, before its filters.</summary>
        public IList<TitleEntry> AllTitles { get { return select(context.Library).ToList(); } }

        /// <summary>Whether the letters are shown alone.</summary>
        public bool LettersOnly { get; set; }

        /// <summary>Whether the titles, as last arranged, have letters heading them.</summary>
        public bool Lettered { get; private set; }

        /// <summary>
        /// The titles as shown, through the filters and in order: sorted by name in a shelf of more than LetterScreens
        /// screens (itemsOnScreen a screen), each letter (a LetterGroup) before its titles, or the letters alone.
        /// </summary>
        public List<object> Arrange(int itemsOnScreen)
        {
            List<TitleEntry> titles = Options.Apply(select(context.Library));
            if (Options.Sort != "name" || titles.Count < LetterScreens * itemsOnScreen)
            {
                LettersOnly = false;
                Lettered = false;
                return titles.Cast<object>().ToList();
            }
            Lettered = true;
            List<object> items = new List<object>();
            foreach (IGrouping<string, TitleEntry> letter in titles.GroupBy(t => LetterOf(t.Name))
                         .OrderBy(g => g.Key == "#" ? "" : g.Key, StringComparer.Ordinal))
            {
                items.Add(new LetterGroup { Letter = letter.Key, Count = letter.Count() });
                if (!LettersOnly)
                {
                    items.AddRange(letter.Cast<object>());
                }
            }
            return items;
        }

        /// <summary>The letter a title goes under.</summary>
        public static string LetterOf(string name)
        {
            char first = string.IsNullOrEmpty(name) ? ' ' : name[0];
            return char.IsLetter(first) ? char.ToUpperInvariant(first).ToString() : "#";
        }

        /// <summary>"12 games", "1 app".</summary>
        public string CountText(int count)
        {
            return countText != null ? countText(count) : Strings.Count(countKey, count);
        }

        /// <summary>What an empty shelf says: still reading, nothing through the filters, or none at all.</summary>
        public string EmptyText
        {
            get
            {
                // Still reading, with nothing for this shelf yet: loading, not empty (a first start lists every package).
                return !context.Library.IsLoaded || context.Library.IsLoading ? Strings.Get("Library.Loading")
                    : Options.IsFiltered ? ButtonNames.Get("Library.NoMatch", GamePadButton.Back) : emptyText;
            }
        }

        /// <summary>What the status line says of a title or a letter; null for anything else.</summary>
        public string Describe(object item)
        {
            TitleEntry title = item as TitleEntry;
            if (title != null)
            {
                return title.LastPlayed.HasValue
                    ? Strings.Format("Library.LastPlayed", title.Name, Strings.Date(title.LastPlayed.Value))
                    : title.Name;
            }
            LetterGroup group = item as LetterGroup;
            return group != null ? group.Letter + "  ·  " + CountText(group.Count) : null;
        }
    }

    /// <summary>What's said of a title in a list, whatever draws it.</summary>
    public static class TitleText
    {
        /// <summary>Its gamerscore, else that it isn't installed, else its publisher or where it's from.</summary>
        public static string State(TitleEntry title)
        {
            if (title.Played != null && title.Played.GamerscoreTotal > 0)
            {
                return Strings.Format("Controls.Tile.Gamerscore", title.Played.GamerscoreEarned, title.Played.GamerscoreTotal);
            }
            if (!title.IsInstalled)
            {
                return Strings.Get("Controls.Tile.NotInstalled");
            }
            return title.Publisher.Length > 0 ? title.Publisher : title.Source;
        }

        /// <summary>Its publisher and its state, as a row of a shelf shows them.</summary>
        public static string Subtitle(TitleEntry title)
        {
            string text = title.Publisher;
            string state = State(title);
            return string.IsNullOrEmpty(text) ? state : text + "  ·  " + state;
        }
    }

    /// <summary>The shelves there are.</summary>
    public static class Shelves
    {
        public static List<Shelf> Create(DashboardContext context)
        {
            List<Shelf> shelves = new List<Shelf>
            {
                new Shelf(context, "games", Strings.Get("Hub.Section.Games"), "Library.Games", 20, l => l.Games,
                          Strings.Get("Library.NoGames")),
                new Shelf(context, "apps", Strings.Get("Hub.Section.Apps"), "Library.Apps", 30, l => l.Apps,
                          Strings.Get("Library.NoApps")),
            };
            // The shelves plugins declare in their plugin.json, an id taken once.
            foreach (KeyValuePair<Plugins.PluginInfo, Plugins.PluginShelf> declared in Plugins.PluginRegistry.DeclaredShelves)
            {
                string plugin = declared.Key.Id, shelf = declared.Value.Id;
                if (shelves.Any(s => string.Equals(s.Id, shelf, StringComparison.OrdinalIgnoreCase)) ||
                    new[] { "home", "media", "store", "me", "settings" }.Contains(shelf, StringComparer.OrdinalIgnoreCase))
                {
                    Log.Write("Plugins: {0}'s shelf {1} has an id already taken", plugin, shelf);
                    continue;
                }
                shelves.Add(new Shelf(context, shelf, declared.Value.Name, n => Strings.Count("Library.Titles", n), declared.Value.Order,
                                      l => Plugins.PluginRegistry.ShelfTitles(l, plugin, shelf), Strings.Get("Library.NoTitles")));
            }
            return shelves;
        }
    }
}
