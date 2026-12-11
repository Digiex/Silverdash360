// The home section's lists, whatever shell draws them: the titles played most recently, the disc in the drive first in
// place of its own title, and the apps installed.
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;

namespace Silverdash360.Lists
{
    public static class HomeLists
    {
        /// <summary>How many of the titles played most recently are shown.</summary>
        public const int RecentCount = 12;

        /// <summary>The disc in the drive (as a title), then the titles played most recently.</summary>
        public static List<TitleEntry> Recent(DashboardContext context)
        {
            Library library = context.Library;
            List<TitleEntry> items = new List<TitleEntry>();
            TitleEntry disc = context.Discs.AsTitle(library);
            if (disc != null)
            {
                items.Add(disc);
            }
            // The profile's played titles with Silverdash's own recent list, which has the plugins' (PLUGINS.md, "Recents").
            items.AddRange(Plugins.RecentStore.Merge(library.Recent.Where(t => disc == null || disc.TitleId == 0 || t.TitleId != disc.TitleId),
                                                     RecentCount));
            return items;
        }

        /// <summary>What the recent titles say when there are none: nothing played, or still reading.</summary>
        public static string RecentEmptyText(Library library)
        {
            return Strings.Get(library.IsLoaded ? "Home.NothingPlayed" : "Home.Loading");
        }

        /// <summary>The apps installed.</summary>
        public static List<TitleEntry> Apps(Library library)
        {
            return library.Apps.Where(a => a.IsInstalled).ToList();
        }

        /// <summary>"12 games, 3 apps"; empty while the library is read.</summary>
        public static string Summary(Library library)
        {
            return library.IsLoaded
                ? Strings.Format("Home.Summary", Strings.Count("Home.Summary.Games", library.Games.Count()),
                                 Strings.Count("Home.Summary.Apps", library.Apps.Count()))
                : "";
        }
    }
}
