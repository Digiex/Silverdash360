// The Media section's menu, whatever shell draws it: the disc, the drives, Xbox Live's downloaded videos and the media
// servers on the network, then a search for more. The drives and the disc are read off the UI thread (a disc can take a
// while to spin up); Changed says to show the entries again.
using System;
using System.Collections.Generic;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Services.Media;

namespace Silverdash360.Lists
{
    public sealed class MediaMenu : IDisposable
    {
        private readonly DashboardContext context;
        private List<IMediaSource> drives = new List<IMediaSource>();
        private DiscKind disc;

        public MediaMenu(DashboardContext context)
        {
            this.context = context;
            context.Media.ServersChanged += OnServersChanged;
            Plugins.PluginRegistry.MediaChanged += OnPluginMediaChanged;
        }

        private void OnServersChanged(object sender, EventArgs e)
        {
            OnChanged();
        }

        private void OnPluginMediaChanged(object sender, EventArgs e)
        {
            Background.OnUi(OnChanged);
        }

        /// <summary>The menu is no longer shown: it stops following the media servers and the plugins' sources.</summary>
        public void Dispose()
        {
            context.Media.ServersChanged -= OnServersChanged;
            Plugins.PluginRegistry.MediaChanged -= OnPluginMediaChanged;
        }

        /// <summary>The entries changed: the drives were read, or a media server came or went.</summary>
        public event EventHandler Changed;

        /// <summary>Reads the drives and the disc again, then says Changed.</summary>
        public void ReadDrives()
        {
            Background.Run(() =>
            {
                List<IMediaSource> found = context.Media.Drives();
                DiscKind kind = context.Media.Disc();
                return new KeyValuePair<List<IMediaSource>, DiscKind>(found, kind);
            }, delegate(KeyValuePair<List<IMediaSource>, DiscKind> result, Exception error)
            {
                if (error == null)
                {
                    drives = result.Key;
                    disc = result.Value;
                }
                OnChanged();
            });
        }

        private void OnChanged()
        {
            if (Changed != null)
            {
                Changed(this, EventArgs.Empty);
            }
        }

        /// <summary>The entries, from the drives as last read.</summary>
        public List<MenuEntry> Entries()
        {
            MediaService media = context.Media;
            List<MenuEntry> entries = new List<MenuEntry>();
            string discText = DiscText(disc);
            if (discText != null)
            {
                entries.Add(new MenuEntry { Title = Strings.Get("Media.PlayDisc"), Detail = discText, Run = PlayDisc });
            }
            foreach (IMediaSource drive in drives)
            {
                IMediaSource source = drive;
                entries.Add(new MenuEntry { Title = drive.Name, Detail = Strings.Get("Media.Drive.Detail"), Run = () => context.OpenMedia(source, null) });
            }
            int videos = media.Downloads != null ? media.Downloads.Packages().Count : 0;
            if (videos > 0)
            {
                IMediaSource source = media.Downloads;
                entries.Add(new MenuEntry
                {
                    Title = source.Name,
                    Detail = Strings.Count("Media.Downloads.Detail", videos),
                    Run = () => context.OpenMedia(source, null),
                });
            }
            foreach (DlnaMediaSource server in media.Servers)
            {
                IMediaSource source = server;
                entries.Add(new MenuEntry { Title = server.Name, Detail = server.Description, Run = () => context.OpenMedia(source, null) });
            }
            // The plugins' sources (PLUGINS.md, "Media").
            foreach (IMediaSource plugin in Plugins.PluginRegistry.MediaSources)
            {
                entries.Add(PluginEntry(plugin));
            }
            entries.Add(media.IsSearching
                ? new MenuEntry { Title = Strings.Get("Media.Searching"), Detail = Strings.Get("Media.Searching.Detail") }
                : new MenuEntry
                {
                    Title = Strings.Get("Media.Search"),
                    Detail = media.Servers.Count == 0 ? Strings.Get("Media.Search.NoneFound") : Strings.Count("Media.Search.Found", media.Servers.Count),
                    Run = media.Search,
                });
            return entries;
        }

        private MenuEntry PluginEntry(IMediaSource source)
        {
            Plugins.IMediaSourceState state = source as Plugins.IMediaSourceState;
            Plugins.PluginHost host = Plugins.PluginRegistry.HostOf(source);
            string name = host != null ? host.Name : "";
            string detail = null;
            bool opens = true;
            Action open = null;
            try
            {
                name = source.Name ?? name;
                detail = source.Description;
                if (state != null)
                {
                    detail = state.Detail ?? detail;
                    opens = state.CanOpen;
                    open = host != null ? host.Guard(state.Open) : state.Open;
                }
            }
            catch (Exception e)
            {
                Log.Write("Plugins: {0}'s state: {1}", name, e.Message);
            }
            return new MenuEntry
            {
                Title = name,
                Detail = detail,
                Run = opens ? () => context.OpenMedia(source, null) : open,
            };
        }

        private static string DiscText(DiscKind kind)
        {
            switch (kind)
            {
                case DiscKind.Video: return Strings.Get("Media.Disc.Video");
                case DiscKind.Game: return Strings.Get("Media.Disc.Game");
                case DiscKind.OriginalXboxGame: return Strings.Get("Media.Disc.OriginalXbox");
                default: return null;
            }
        }

        private void PlayDisc()
        {
            context.ShowStatus(Strings.Get("Context.StartingDisc"));
            string error = context.Media.PlayDisc();
            if (error != null)
            {
                context.ShowStatus(error);
            }
        }
    }
}
