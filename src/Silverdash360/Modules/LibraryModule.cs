using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services;

namespace Silverdash360.Modules
{
    /// <summary>
    /// A shelf of titles (games or apps) with a cover view and a list view.
    /// A opens a title's details, X searches, Y switches the view, Back
    /// opens the shelf's filters and order, and Start starts the selected
    /// title straight away. The view and filters are remembered. Sorted by
    /// name, a long shelf has each letter head its titles; A on a letter
    /// shows the letters alone, to jump through it, and A on one again shows
    /// all.
    /// </summary>
    public sealed class LibraryModule : DashboardModule
    {
        private readonly string id;
        private readonly string header;
        private readonly string countKey;
        private readonly int order;
        private readonly Func<Library, IEnumerable<TitleEntry>> select;
        private readonly string emptyText;
        private readonly ShelfOptions options;
        private TileGrid grid { get { return Grid; } set { Grid = value; } }
        private bool listView;

        /// <summary>The shelf shows rows rather than covers.</summary>
        public bool ListView { get { return listView; } }
        private TitleEntry lastSelected;
        private string lastLetter;
        private bool lettersOnly;

        // Letters head the titles only in a shelf at least this many screens
        // long: in a shorter one they take room and save little scrolling.
        private const int LetterScreens = 4;

        // A letter heading the titles that start with it; "#" for digits and
        // symbols.
        private sealed class LetterGroup
        {
            public string Letter;
            public int Count;
        }

        /// <summary>
        /// A shelf: id names it in English and keys its settings, header is
        /// what the hub shows, and countKey's .One and .Other count its
        /// titles ("12 games").
        /// </summary>
        public LibraryModule(DashboardContext context, string id, string header, string countKey, int order,
                             Func<Library, IEnumerable<TitleEntry>> select, string emptyText)
            : base(context)
        {
            this.id = id;
            this.header = header;
            this.countKey = countKey;
            this.order = order;
            this.select = select;
            this.emptyText = emptyText;
            options = new ShelfOptions(id);
            Settings.Loaded += delegate { OptionsChanged(); };
        }

        /// <summary>The shelf's filters, order and view.</summary>
        public ShelfOptions Options { get { return options; } }

        /// <summary>Every title the shelf has, before its filters.</summary>
        public IList<TitleEntry> AllTitles { get { return select(Context.Library).ToList(); } }

        /// <summary>Shows the shelf again after its options changed.</summary>
        public void OptionsChanged()
        {
            if (grid == null)
            {
                return;
            }
            if (listView != options.ListView)
            {
                ApplyView();
            }
            Refresh();
        }

        public override string Id { get { return id; } }
        public override string Header { get { return header; } }
        public override int Order { get { return order; } }

        public override string Legend
        {
            get
            {
                string a = grid != null && grid.SelectedItem is LetterGroup
                    ? (lettersOnly ? Strings.Format("Library.Legend.ShowShelf", header) : Strings.Get("Library.Legend.LettersOnly"))
                    : Strings.Get(options.APlays ? "Library.Legend.APlays" : "Library.Legend.ADetails");
                return Strings.Format("Library.Legend", a, Strings.Get(listView ? "Library.Legend.Covers" : "Library.Legend.List"));
            }
        }

        protected override Control CreateView()
        {
            grid = new TileGrid();
            // A refresh remakes only the tiles that changed.
            grid.TileKey = o =>
            {
                LetterGroup group = o as LetterGroup;
                return group != null
                    ? Context.Themes.Version + "|letter|" + group.Letter + "|" + group.Count
                    : listView ? TileKeys.Row((TitleEntry)o, Context.Themes.Version)
                               : TileKeys.Cover((TitleEntry)o, Context.Themes.Version);
            };
            ApplyView();
            ForwardEdges(grid, Edge.Left, Edge.Right);
            grid.ItemInvoked += delegate(object sender, ItemEventArgs e)
            {
                LetterGroup group = e.Item as LetterGroup;
                if (group != null)
                {
                    ToggleLetters(group);
                    return;
                }
                TitleEntry title = (TitleEntry)e.Item;
                if (options.APlays)
                {
                    Context.Play(title);
                }
                else
                {
                    Context.OpenTitle(title);
                }
            };
            grid.SelectionChanged += delegate
            {
                bool wasLetter = lastLetter != null;
                LetterGroup group = grid.SelectedItem as LetterGroup;
                lastSelected = grid.SelectedItem as TitleEntry;
                lastLetter = group != null ? group.Letter : null;
                // Only the shelf in view: the hub builds and refreshes the others out of sight, and their selections
                // change as their titles are shown.
                if (grid.IsKeyboardFocusWithin)
                {
                    ShowSelected();
                }
                if (wasLetter != (group != null))
                {
                    Context.RefreshLegend();
                }
            };
            grid.ItemButton += delegate(object sender, ItemEventArgs e)
            {
                switch (e.Button)
                {
                    case GamePadButton.X:
                        Context.OpenSearch();
                        e.Handled = true;
                        break;
                    case GamePadButton.Y:
                        options.ListView = !listView;
                        ApplyView();
                        Refresh();
                        Focus(grid);
                        Context.RefreshLegend();
                        e.Handled = true;
                        break;
                    case GamePadButton.Back:
                        Context.OpenShelfOptions(id);
                        e.Handled = true;
                        break;
                    case GamePadButton.Start:
                        TitleEntry title = e.Item as TitleEntry;
                        if (title != null && options.APlays)
                        {
                            Context.ShowDetails(title);
                        }
                        else if (title != null)
                        {
                            Context.Launch(title);
                        }
                        e.Handled = true;
                        break;
                }
            };
            return grid;
        }

        private void ApplyView()
        {
            listView = options.ListView;
            if (listView)
            {
                grid.Direction = ScrollDirection.Vertical;
                grid.Lines = 2;
                grid.TileWidth = 560;
                grid.TileHeight = 84;
                grid.Spacing = 12;
                grid.LeadTiles = 1;
                grid.PadOutside = 6;
                grid.Margin = new Thickness(0);
                grid.TileTemplate = new RowTemplate(o => o is LetterGroup ? LetterRow((LetterGroup)o) : Row((TitleEntry)o));
            }
            else
            {
                grid.Direction = ScrollDirection.Horizontal;
                grid.Lines = 2;
                grid.TileWidth = 176;
                grid.TileHeight = 232;
                grid.Spacing = 18;
                grid.LeadTiles = 1;
                grid.PadOutside = 24;
                grid.Margin = Theme.GrowRoom;
                CoverTileTemplate covers = new CoverTileTemplate(Context.Images, () => Context.UserIndex);
                LetterTileTemplate letters = new LetterTileTemplate(o => ((LetterGroup)o).Letter,
                                                                    o => CountText(((LetterGroup)o).Count));
                grid.TileTemplate = new MixedTileTemplate(o => o is LetterGroup ? (ITileTemplate)letters : covers);
            }
        }

        private RowData Row(TitleEntry title)
        {
            return new RowData
            {
                Title = title.Name,
                Subtitle = Subtitle(title),
                Detail = SystemService.FormatSize(title.TotalSize),
                Progress = title.Played != null && title.Played.GamerscoreTotal > 0 ? title.Played.Progress : (double?)null,
                ArtSeed = title.TitleId,
                Art = done => Context.Images.TitleArt(title, Context.UserIndex, image => done(image)),
                Dimmed = !title.IsInstalled,
            };
        }

        private RowData LetterRow(LetterGroup group)
        {
            return new RowData { Title = group.Letter, Subtitle = CountText(group.Count) };
        }

        // "12 games", "1 app".
        private string CountText(int count)
        {
            return Strings.Count(countKey, count);
        }

        // The letter a title goes under.
        private static string LetterOf(string name)
        {
            char first = string.IsNullOrEmpty(name) ? ' ' : name[0];
            return char.IsLetter(first) ? char.ToUpperInvariant(first).ToString() : "#";
        }

        // The titles as shown: sorted by name in a long shelf, each letter
        // before its titles, or the letters alone.
        private List<object> Arrange(List<TitleEntry> titles)
        {
            if (options.Sort != "name" || titles.Count < LetterScreens * grid.ItemsOnScreen)
            {
                lettersOnly = false;
                lastLetter = null;
                return titles.Cast<object>().ToList();
            }
            List<object> items = new List<object>();
            foreach (IGrouping<string, TitleEntry> letter in titles.GroupBy(t => LetterOf(t.Name))
                         .OrderBy(g => g.Key == "#" ? "" : g.Key, StringComparer.Ordinal))
            {
                items.Add(new LetterGroup { Letter = letter.Key, Count = letter.Count() });
                if (!lettersOnly)
                {
                    items.AddRange(letter.Cast<object>());
                }
            }
            return items;
        }

        // Shows the letters alone, or everything again, with the letter where
        // it was on screen.
        private void ToggleLetters(LetterGroup group)
        {
            double place = grid.PlaceOf(grid.SelectedIndex);
            lettersOnly = !lettersOnly;
            List<object> items = Arrange(options.Apply(select(Context.Library)));
            int at = items.IndexOf(items.OfType<LetterGroup>().FirstOrDefault(g => g.Letter == group.Letter));
            // The letters close up into a row of their own, or open out to their places among the titles.
            grid.ShowItems(items, Math.Max(0, at), place, o => o is LetterGroup letter ? letter.Letter : null);
            lastLetter = group.Letter;
            Context.RefreshLegend();
        }

        private static string Subtitle(TitleEntry title)
        {
            string text = title.Publisher;
            string state = CoverTileTemplate.Subtitle(title);
            return string.IsNullOrEmpty(text) ? state : text + "  ·  " + state;
        }

        private static string Describe(TitleEntry title)
        {
            return title.LastPlayed.HasValue
                ? Strings.Format("Library.LastPlayed", title.Name, Strings.Date(title.LastPlayed.Value))
                : title.Name;
        }

        public override void Activate()
        {
            Focus(grid);
            ShowSelected();
        }

        private void ShowSelected()
        {
            LetterGroup group = grid.SelectedItem as LetterGroup;
            TitleEntry title = grid.SelectedItem as TitleEntry;
            if (title != null)
            {
                Context.ShowStatus(Describe(title));
            }
            else if (group != null)
            {
                Context.ShowStatus(group.Letter + "  ·  " + CountText(group.Count));
            }
        }

        public override void Refresh()
        {
            if (grid == null)
            {
                return;
            }
            // Still reading, with nothing for this shelf yet: loading, not empty (a first start lists every package).
            grid.EmptyText = !Context.Library.IsLoaded || Context.Library.IsLoading ? Strings.Get("Library.Loading")
                : options.IsFiltered ? Strings.Get("Library.NoMatch") : emptyText;
            // Showing the new items selects one, so what was selected is kept first.
            string letter = lastLetter;
            TitleEntry selected = lastSelected;
            List<object> items = Arrange(options.Apply(select(Context.Library)));
            grid.Items = items;
            if (selected != null)
            {
                TitleEntry same = items.OfType<TitleEntry>().FirstOrDefault(t => t.TitleId == selected.TitleId);
                if (same != null)
                {
                    grid.SelectItem(same);
                }
            }
            else if (letter != null)
            {
                LetterGroup same = items.OfType<LetterGroup>().FirstOrDefault(g => g.Letter == letter);
                if (same != null)
                {
                    grid.SelectItem(same);
                }
            }
        }
    }
}
