using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia.Controls;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Services.Media;
using Silverdash360.Lists;

namespace Silverdash360.Modules
{
    /// <summary>
    /// Music, videos and pictures: the disc, the drives and the media servers
    /// on the network, like the console's media section.
    /// </summary>
    public sealed class MediaModule : DashboardModule
    {
        private TileGrid list;
        private bool searched;
        private bool waiting;

        // How long the user stays on the section before its drives are read
        // and media servers looked for, so passing it on the way to another
        // section costs nothing.
        private const int StopMs = 500;
        private readonly MediaMenu menu;

        public MediaModule(DashboardContext context) : base(context)
        {
            menu = new MediaMenu(context);
            menu.Changed += delegate { Show(); };
        }

        public override string Id { get { return "media"; } }
        public override string Header { get { return Strings.Get("Hub.Section.Media"); } }
        public override int Order { get { return 35; } }

        protected override Control CreateView()
        {
            list = new TileGrid
            {
                Direction = ScrollDirection.Vertical,
                Lines = 2,
                TileWidth = 566,
                TileHeight = 72,
                Spacing = 10,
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
                // Still on screen: the hub lets go of a section it moved on from.
                if (list != null && list.Parent != null)
                {
                    // A disc or a USB drive may have come or gone since.
                    Refresh();
                    if (!searched)
                    {
                        searched = true;
                        Context.Media.Search();
                    }
                }
                return false;
            }, StopMs);
        }

        /// <summary>Reads the drives and the disc again, off the UI thread: a disc can take a while to spin up.</summary>
        public override void Refresh()
        {
            menu.ReadDrives();
        }

        private void Show()
        {
            if (list == null)
            {
                return;
            }
            List<MenuEntry> entries = menu.Entries();
            int selected = Math.Max(0, list.SelectedIndex);
            list.Items = entries.Cast<object>().ToList();
            list.SelectedIndex = Math.Min(selected, entries.Count - 1);
        }
    }
}
