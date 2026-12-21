using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Avalonia.Controls;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Lists;

namespace Silverdash360.Modules
{
    /// <summary>Console information and system actions (Lists\SettingsMenu.cs), as the hub's list.</summary>
    public sealed class SettingsModule : DashboardModule
    {
        private TileGrid list;

        public SettingsModule(DashboardContext context) : base(context)
        {
        }

        public override string Id { get { return "settings"; } }
        public override string Header { get { return Strings.Get("Hub.Section.Settings"); } }
        public override int Order { get { return 50; } }

        protected override Control CreateView()
        {
            // The list's layout is MenuList.axaml.
            list = new MenuList
            {
                TileHeight = 64,
                TileTemplate = new RowTemplate(o =>
                {
                    MenuEntry e = (MenuEntry)o;
                    return new RowData { Title = e.Title, Detail = e.Detail, Dimmed = false };
                }) { IconSize = 0 },
            };
            // Some of the entries' details name a button.
            LastInput.DeviceChanged += Refresh;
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
        }

        public override void Refresh()
        {
            if (list == null)
            {
                return;
            }
            List<MenuEntry> entries = SettingsMenu.Entries(Context, Refresh);
            int selected = Math.Max(0, list.SelectedIndex);
            list.Items = entries.Cast<object>().ToList();
            list.SelectedIndex = selected;
        }
    }
}
