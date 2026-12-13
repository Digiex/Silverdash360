// The storage page on Avalonia, from StoragePage.xaml.cs: everything stored on the console, largest first, filtered by
// kind with LB/RB, like the console's system storage screen. Its layout, from StoragePage.xaml, is
// StoragePage.axaml.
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
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;

namespace Silverdash360.Pages
{
    public sealed partial class StoragePage : AppPage
    {
        public const string Address = "/Pages/StoragePage.xaml";

        private static int lastFilter;

        private sealed class Filter
        {
            public string Name;
            public Func<ContentItem, bool> Matches;
        }

        private readonly DashboardContext context;
        private readonly List<Filter> filters;
        private readonly List<TextBlock> filterHeaders = new List<TextBlock>();
        private int filter;

        public StoragePage(DashboardContext context)
        {
            this.context = context;
            filters = new List<Filter>
            {
                new Filter { Name = Strings.Get("Storage.Filter.All"), Matches = c => true },
                new Filter { Name = Strings.Get("Storage.Filter.Games"), Matches = c => c.IsLaunchable && Kind(c) == TitleKind.Game },
                new Filter { Name = Strings.Get("Storage.Filter.Apps"), Matches = c => c.IsLaunchable && Kind(c) == TitleKind.App },
                new Filter { Name = Strings.Get("Storage.Filter.AddOns"), Matches = c => c.Type == ContentType.MarketplaceContent },
                new Filter { Name = Strings.Get("Storage.Filter.Updates"), Matches = c => c.Type == ContentType.Installer },
                new Filter { Name = Strings.Get("Storage.Filter.Saves"), Matches = c => c.Type == ContentType.SavedGame },
                new Filter { Name = Strings.Get("Storage.Filter.Media"), Matches = c => c.Type >= ContentType.Video && c.Type != ContentType.Installer && !ContentType.IsLaunchable(c.Type) },
            };
            InitializeComponent();

            items.TileTemplate = new RowTemplate(o => Row((ContentItem)o));
            items.ItemInvoked += delegate(object sender, ItemEventArgs e)
            {
                ContentItem item = (ContentItem)e.Item;
                TitleEntry title = context.Library.Find(item.TitleId);
                if (title != null)
                {
                    context.OpenTitle(title);
                }
            };
            items.SelectionChanged += delegate
            {
                ContentItem item = items.SelectedItem as ContentItem;
                StatusText.Text = item != null ? item.TitleId.ToString("X8") + "  ·  " + item.FileName : "";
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
                TextBlock header = Silverdash360.Controls.Theme.TextBlock(f.Name, 24, Silverdash360.Controls.Theme.SubText);
                header.Margin = new Thickness(0, 0, 28, 0);
                filterHeaders.Add(header);
                filtersPanel.Children.Add(header);
            }
        }

        private TitleKind Kind(ContentItem item)
        {
            TitleEntry title = context.Library.Find(item.TitleId);
            return title != null ? title.Kind : TitleKind.Other;
        }

        private string pageKey;
        private int backRow = -1;

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            pageKey = e.Address;
            backRow = BackSelection.Arrived(pageKey);
            // The packages as saved; a full refresh lists them all again.
            context.Library.Changed += OnLibraryChanged;
            ShowFilter(lastFilter);
            FocusHelper.Focus(items);
        }

        protected override void OnNavigatedFrom()
        {
            BackSelection.Leaving(pageKey, items);
            context.Library.Changed -= OnLibraryChanged;
        }

        private void OnLibraryChanged(object sender, EventArgs e)
        {
            Core.Background.OnUi(() => ShowFilter(filter));
        }

        private void ShowFilter(int index)
        {
            filter = lastFilter = index;
            for (int i = 0; i < filterHeaders.Count; i++)
            {
                filterHeaders[i].Foreground = i == index ? Silverdash360.Controls.Theme.Text : Silverdash360.Controls.Theme.SubText;
                filterHeaders[i].FontWeight = i == index ? FontWeight.Bold : FontWeight.Normal;
            }
            List<ContentItem> shown = context.Library.AllContent.Where(filters[index].Matches)
                                             .OrderByDescending(c => c.BestSize).ToList();
            long total = shown.Sum(c => c.BestSize);
            totalText.Text = Strings.Count("Storage.Total", shown.Count,
                                           total > 0 ? SystemService.FormatSize(total) : Strings.Get("Storage.NoSize"));
            items.EmptyText = Strings.Get("Storage.Empty");
            items.Items = shown.Cast<object>().ToList();
            BackSelection.Restore(items, ref backRow);
        }

        private RowData Row(ContentItem item)
        {
            TitleEntry title = context.Library.Find(item.TitleId);
            string name = item.DisplayName.Length > 0 ? item.DisplayName : item.FileName;
            return new RowData
            {
                Title = name,
                Subtitle = item.TypeName + (title != null && title.Name != name ? "  ·  " + title.Name : ""),
                Detail = SystemService.FormatSize(item.BestSize),
                ArtSeed = item.TitleId,
                Art = done => context.Images.ContentArt(item, image => done(image)),
            };
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public StoragePage()
        {
            InitializeComponent();
            DesignSamples.Headers(filtersPanel, Strings.Get("Storage.Filter.All"), Strings.Get("Storage.Filter.Games"), Strings.Get("Storage.Filter.Apps"),
                                  Strings.Get("Storage.Filter.AddOns"), Strings.Get("Storage.Filter.Updates"), Strings.Get("Storage.Filter.Saves"),
                                  Strings.Get("Storage.Filter.Media"));
            totalText.Text = Strings.Count("Storage.Total", 4, "9.6 GB");
            DesignSamples.Rows(items, 72, "Starfall|Installed game|6.8 GB", "Star Garden|Add-on  ·  Starfall|1.9 GB", "Weather|App|820 MB",
                               "Starfall save|Saved game  ·  Starfall|96 KB");
            StatusText.Text = "5A0F00D1  ·  Starfall";
        }
    }
}
