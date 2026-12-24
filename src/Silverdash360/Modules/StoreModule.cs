// The store (Lists/StorePages.cs) as the hub's section after apps: updates, the store's categories, each feed's own
// section and what's installed. The index is read when the section is first stayed on, and again after half an hour.
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia.Controls;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Lists;

namespace Silverdash360.Modules
{
    public sealed class StoreModule : DashboardModule, IDisposable
    {
        private const int StopMs = 500;
        private TileGrid list;
        private bool waiting;

        public StoreModule(DashboardContext context) : base(context)
        {
            context.Store.Changed += OnStoreChanged;
        }

        private void OnStoreChanged(object sender, EventArgs e)
        {
            Show();
        }

        /// <summary>The section is no longer shown (the shell was made again): it stops following the store.</summary>
        public void Dispose()
        {
            Context.Store.Changed -= OnStoreChanged;
        }

        public override string Id { get { return "store"; } }
        public override string Header { get { return Strings.Get("Hub.Section.Store"); } }
        public override int Order { get { return 32; } }

        protected override Control CreateView()
        {
            // The list's layout is MenuList.axaml.
            list = new MenuList
            {
                TileHeight = 72,
                TileTemplate = new RowTemplate(o =>
                {
                    MenuEntry e = (MenuEntry)o;
                    return new RowData { Title = e.Title, Subtitle = e.Detail, ArtSeed = (uint)e.Title.GetHashCode(), Dimmed = e.Run == null };
                }) { IconSize = 52 },
            };
            ForwardEdges(list, Edge.Left, Edge.Right);
            Grid = list;
            list.ItemInvoked += delegate(object sender, ItemEventArgs e)
            {
                MenuEntry entry = (MenuEntry)e.Item;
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
                // Still on screen: passing the section on the way to another reads nothing.
                if (list != null && list.Parent != null)
                {
                    Context.Store.RefreshIfStale();
                }
                return false;
            }, StopMs);
        }

        public override void Refresh()
        {
            Show();
        }

        private void Show()
        {
            if (list == null)
            {
                return;
            }
            List<MenuEntry> entries = StorePages.Entries(Context);
            int selected = Math.Max(0, list.SelectedIndex);
            list.Items = entries.Cast<object>().ToList();
            list.SelectedIndex = Math.Min(selected, entries.Count - 1);
        }
    }
}
