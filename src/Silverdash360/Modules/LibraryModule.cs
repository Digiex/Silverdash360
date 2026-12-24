using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Lists;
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
        private readonly Shelf shelf;
        private readonly ShelfOptions options;
        private TileGrid grid { get { return Grid; } set { Grid = value; } }
        private bool listView;

        /// <summary>The shelf shows rows rather than covers.</summary>
        public bool ListView { get { return listView; } }
        private TitleEntry lastSelected;
        private string lastLetter;

        /// <summary>The hub's section for a shelf (Lists\Shelf.cs: its titles, letters and what's said of them).</summary>
        public LibraryModule(DashboardContext context, Shelf shelf)
            : base(context)
        {
            this.shelf = shelf;
            options = shelf.Options;
            shelf.OptionsChanged += delegate { OptionsChanged(); };
        }

        // Shows the shelf again after its options changed.
        private void OptionsChanged()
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

        public override string Id { get { return shelf.Id; } }
        public override string Header { get { return shelf.Header; } }
        public override int Order { get { return shelf.Order; } }

        public override string Legend
        {
            get
            {
                string a = grid != null && grid.SelectedItem is LetterGroup
                    ? (shelf.LettersOnly ? Strings.Format("Library.Legend.ShowShelf", shelf.Header) : Strings.Get("Library.Legend.LettersOnly"))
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
            // An empty shelf says which button changes its filter.
            LastInput.DeviceChanged += delegate { grid.EmptyText = shelf.EmptyText; };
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
            // The right mouse button on a title: its page, with what can be done with it, as Start shows.
            grid.ItemMenu += delegate(object sender, ItemEventArgs e)
            {
                TitleEntry title = e.Item as TitleEntry;
                if (title != null)
                {
                    Context.ShowDetails(title);
                    e.Handled = true;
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
                        Context.OpenShelfOptions(shelf.Id);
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
                                                                    o => shelf.CountText(((LetterGroup)o).Count));
                grid.TileTemplate = new MixedTileTemplate(o => o is LetterGroup ? (ITileTemplate)letters : covers);
            }
        }

        private RowData Row(TitleEntry title)
        {
            return new RowData
            {
                Title = title.Name,
                Subtitle = TitleText.Subtitle(title),
                Detail = SystemService.FormatSize(title.TotalSize),
                Progress = title.Played != null && title.Played.GamerscoreTotal > 0 ? title.Played.Progress : (double?)null,
                ArtSeed = title.TitleId,
                Art = done => Context.Images.TitleArt(title, Context.UserIndex, image => done(image)),
                Dimmed = !title.IsInstalled,
            };
        }

        private RowData LetterRow(LetterGroup group)
        {
            return new RowData { Title = group.Letter, Subtitle = shelf.CountText(group.Count) };
        }

        // The titles as shown (Shelf.Arrange); a letter selected before goes, with the letters.
        private List<object> Arrange()
        {
            List<object> items = shelf.Arrange(grid.ItemsOnScreen);
            if (!shelf.Lettered)
            {
                lastLetter = null;
            }
            return items;
        }

        // Shows the letters alone, or everything again, with the letter where
        // it was on screen.
        private void ToggleLetters(LetterGroup group)
        {
            double place = grid.PlaceOf(grid.SelectedIndex);
            shelf.LettersOnly = !shelf.LettersOnly;
            List<object> items = Arrange();
            int at = items.IndexOf(items.OfType<LetterGroup>().FirstOrDefault(g => g.Letter == group.Letter));
            // The letters close up into a row of their own, or open out to their places among the titles.
            grid.ShowItems(items, Math.Max(0, at), place, o => o is LetterGroup letter ? letter.Letter : null);
            lastLetter = group.Letter;
            Context.RefreshLegend();
        }

        public override void Activate()
        {
            Focus(grid);
            ShowSelected();
        }

        private void ShowSelected()
        {
            string text = shelf.Describe(grid.SelectedItem);
            if (text != null)
            {
                Context.ShowStatus(text);
            }
        }

        public override void Refresh()
        {
            if (grid == null)
            {
                return;
            }
            grid.EmptyText = shelf.EmptyText;
            // Showing the new items selects one, so what was selected is kept first.
            string letter = lastLetter;
            TitleEntry selected = lastSelected;
            List<object> items = Arrange();
            grid.Items = items;
            if (selected != null)
            {
                // By its key: several titles can share a title ID, as homebrew does. A title no longer listed
                // under its key leaves the selection on one with its ID.
                TitleEntry same = items.OfType<TitleEntry>().FirstOrDefault(t => t.Key == selected.Key)
                                  ?? items.OfType<TitleEntry>().FirstOrDefault(t => t.TitleId == selected.TitleId);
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
