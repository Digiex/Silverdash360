// Every plugin page at one address (PLUGINS.md, "Pages"): /Pages/PluginPage.xaml?plugin=<id>&page=<name>&..., the
// plugin's page made when it's opened, so a plugin that started late still has its pages. A list page is drawn as
// Silverdash's list pages are (a shell that is an IShellPages may draw it its own way, from PluginPages.Resolve); a
// view fills the page, B going back unless the view takes it. Silverdash's own pages about plugins are here too: the
// list of plugins (page=plugins) and a plugin's settings (page=settings&id=<id>).
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Modules;

namespace Silverdash360.Plugins
{
    public sealed class PluginPage : AppPage
    {
        public const string Address = "/Pages/PluginPage.xaml";

        private readonly DashboardContext context;
        private readonly Panel root = new Panel();
        private PluginPageContent content;
        private TileGrid items;
        private TextLabel header, subtitle, status;
        private ButtonLegend legend;

        public PluginPage(DashboardContext context)
        {
            this.context = context;
            Content = root;
        }

        /// <summary>The address of a plugin's page, with its query.</summary>
        public static string AddressOf(string plugin, string page, IDictionary<string, string> query)
        {
            string address = Address + "?plugin=" + Uri.EscapeDataString(plugin ?? "") + "&page=" + Uri.EscapeDataString(page ?? "");
            if (query != null)
            {
                foreach (KeyValuePair<string, string> pair in query)
                {
                    address += "&" + Uri.EscapeDataString(pair.Key) + "=" + Uri.EscapeDataString(pair.Value ?? "");
                }
            }
            return address;
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            context.Status += OnStatus;
            content = PluginPages.Resolve(context, e.Query, e.Back);
            root.Children.Clear();
            if (content.View != null)
            {
                // A plugin may give the control it gave before, which the page shown then still has.
                Panel had = content.View.Parent as Panel;
                if (had != null)
                {
                    had.Children.Remove(content.View);
                }
                root.Children.Add(content.View);
                FocusHelper.Focus(content.View);
                return;
            }
            Build();
            ListPage list = content.List;
            list.Changed += OnListChanged;
            Show(list);
            FocusHelper.Focus(items);
        }

        // A plugin's message (PluginHost.ShowStatus) or a failure of its, in the page's own footer.
        private void OnStatus(object sender, StatusEventArgs e)
        {
            if (status != null)
            {
                status.Text = e.Text ?? "";
            }
        }

        protected override void OnNavigatedFrom()
        {
            context.Status -= OnStatus;
            if (content == null)
            {
                return;
            }
            if (content.List != null)
            {
                content.List.Changed -= OnListChanged;
            }
            if (content.Left != null)
            {
                try
                {
                    content.Left();
                }
                catch (Exception e)
                {
                    Log.Write("Plugins: leaving a page: {0}", e.Message);
                }
            }
        }

        private void OnListChanged(object sender, EventArgs e)
        {
            Show(content.List);
        }

        private void Build()
        {
            header = new TextLabel { FontSize = 26, Foreground = Silverdash360.Controls.Theme.SubText };
            subtitle = new TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis };
            StackPanel top = new StackPanel { Margin = new Thickness(0, 0, 0, 18) };
            top.Children.Add(header);
            top.Children.Add(subtitle);
            items = new TileGrid { Direction = ScrollDirection.Vertical, Lines = 1, TileWidth = 0, TileHeight = 72, Spacing = 8 };
            items.TileTemplate = new RowTemplate(o => Row((ListRow)o));
            items.ItemInvoked += delegate(object sender, ItemEventArgs e) { Run((ListRow)e.Item); };
            Grid.SetRow(items, 1);
            status = new TextLabel { FontSize = 18, Foreground = Silverdash360.Controls.Theme.SubText, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            legend = new ButtonLegend { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
            Grid foot = new Grid { Height = 34 };
            foot.Children.Add(status);
            foot.Children.Add(legend);
            Grid.SetRow(foot, 2);
            Grid layout = new Grid { Margin = new Thickness(64, 40, 64, 28), RowDefinitions = new RowDefinitions("Auto,*,Auto") };
            layout.Children.Add(top);
            layout.Children.Add(items);
            layout.Children.Add(foot);
            Panel page = new Panel { Background = Silverdash360.Controls.Theme.PageBackground };
            page.Children.Add(layout);
            root.Children.Add(page);
        }

        private void Show(ListPage list)
        {
            header.Text = list.Title ?? "";
            subtitle.Text = list.Subtitle ?? "";
            subtitle.IsVisible = !string.IsNullOrEmpty(list.Subtitle);
            legend.Text = list.Legend ?? Strings.Get("Plugins.Page.Legend");
            IList<ListRow> rows;
            try
            {
                rows = list.Rows != null ? list.Rows() : null;
            }
            catch (Exception e)
            {
                Log.Write("Plugins: a list page's rows: {0}", e);
                rows = null;
                status.Text = e.Message;
            }
            int selected = Math.Max(0, items.SelectedIndex);
            items.EmptyText = list.EmptyText ?? "";
            items.Items = (rows ?? new List<ListRow>()).Cast<object>().ToList();
            if (items.Items.Count > 0)
            {
                items.SelectedIndex = Math.Min(selected, items.Items.Count - 1);
            }
        }

        private RowData Row(ListRow row)
        {
            Func<byte[]> art = row.Art;
            return new RowData
            {
                Title = row.Title,
                Subtitle = row.Subtitle,
                Detail = row.Detail,
                Dimmed = row.Dimmed,
                ArtSeed = (uint)(row.Title ?? "").GetHashCode(),
                Art = art == null ? null : (Action<Action<IImage>>)(done => context.Images.Picture("row:" + row.Title + ":" + art.GetHashCode(), art, image => done(image))),
            };
        }

        private void Run(ListRow row)
        {
            if (row.Run == null)
            {
                return;
            }
            try
            {
                row.Run();
            }
            catch (Exception e)
            {
                Log.Write("Plugins: a row: {0}", e);
                status.Text = e.Message;
            }
        }
    }

    /// <summary>What a plugin page's address makes, for Silverdash's page and for a shell that draws them itself.</summary>
    public static class PluginPages
    {
        /// <summary>The page an address's query names; a list page saying what went wrong when it can't be made.</summary>
        public static PluginPageContent Resolve(DashboardContext context, IReadOnlyDictionary<string, string> query, bool back)
        {
            string plugin, page;
            query.TryGetValue("plugin", out plugin);
            query.TryGetValue("page", out page);
            if (string.IsNullOrEmpty(plugin))
            {
                string id;
                query.TryGetValue("id", out id);
                switch (page)
                {
                    case "plugins": return PluginsPage.List(context);
                    case "settings": return PluginsPage.Settings(context, id);
                    case Lists.StorePages.Page: return Lists.StorePages.Resolve(context, query);
                    case Lists.DashLaunchPages.Page: return Lists.DashLaunchPages.Resolve(context, query);
                }
                return Problem(Strings.Get("Plugins.Page.Missing"), page);
            }
            PluginInfo info = PluginRegistry.Find(plugin);
            if (info == null || info.State != PluginState.Running)
            {
                return Problem(info != null ? info.Name : plugin, Strings.Get("Plugins.Page.NotRunning"));
            }
            Func<PageArgs, PluginPageContent> make;
            lock (info.Host.Pages)
            {
                info.Host.Pages.TryGetValue(page ?? "", out make);
            }
            if (make == null)
            {
                return Problem(info.Name, Strings.Get("Plugins.Page.Missing"));
            }
            try
            {
                PluginPageContent made = make(new PageArgs { Name = page, Query = query, Back = back });
                if (made != null && (made.List != null || made.View != null))
                {
                    return made;
                }
                return Problem(info.Name, Strings.Get("Plugins.Page.Missing"));
            }
            catch (Exception e)
            {
                info.Host.Log("page {0}: {1}", page, e);
                return Problem(info.Name, Strings.Format("Plugins.Page.Failed", e.Message));
            }
        }

        private static PluginPageContent Problem(string title, string text)
        {
            return PluginPageContent.Of(new ListPage
            {
                Title = title,
                Subtitle = text,
                Rows = () => new List<ListRow>(),
                Legend = Strings.Get("Plugins.Page.BackLegend"),
            });
        }
    }
}
