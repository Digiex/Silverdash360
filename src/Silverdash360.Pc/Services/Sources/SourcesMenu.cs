using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Lists;
using Silverdash360.Modules;

namespace Silverdash360.Services.Sources
{
    /// <summary>
    /// Settings > Game and app sources: each launcher and store the library reads (GameSources), and the list of the
    /// launchers themselves, switched on and off. A picks one and the list stays open; the library is read again with
    /// what's on.
    /// </summary>
    public static class SourcesMenu
    {
        /// <summary>The settings entry's detail: how many sources are on, of those this PC has.</summary>
        public static string Describe()
        {
            // As the last scan found them: nothing is read here, on the UI thread.
            HashSet<string> installed = ExecutableScanner.LastInstalled;
            return installed == null ? "" : Strings.Format("Settings.Sources.Detail", installed.Count(GameSources.IsOn), installed.Count);
        }

        /// <summary>The ids of what the menu lists, in its order: the sources, then the launchers.</summary>
        public static IList<string> Ids
        {
            get { return GameSources.All.Select(s => s.Id).Concat(new[] { GameSources.LaunchersId }).ToList(); }
        }

        public static ChoiceMenu Create(DashboardContext context)
        {
            ChoiceMenu menu = new ChoiceMenu { Title = Strings.Get("Settings.Sources") };
            foreach (string id in Ids)
            {
                menu.Items.Add(Item(id));
            }
            menu.Items.Add(CoversItem());
            menu.Pick = id =>
            {
                if (id == CoversId)
                {
                    Settings.Set(PcOnlineArt.SettingKey, PcOnlineArt.IsOn ? "0" : "1");
                    menu.Items[menu.Items.Count - 1] = CoversItem();
                    // The games without a cover are asked about again, or no more.
                    context.Images.Clear();
                    context.Library.Refresh();
                    return "";
                }
                GameSources.SetOn(id, !GameSources.IsOn(id));
                int at = menu.Items.IndexOf(menu.Items.First(i => i.Key == id));
                menu.Items[at] = Item(id);
                // Read again with what's on now.
                context.Library.Refresh();
                return "";
            };
            return menu;
        }

        /// <summary>The last row: whether covers the launchers don't keep on this PC are fetched from their servers.</summary>
        public const string CoversId = "covers";

        private static ChoiceMenu.Item CoversItem()
        {
            return new ChoiceMenu.Item
            {
                Key = CoversId,
                Name = Strings.Get("Settings.Sources.Covers"),
                Subtitle = Strings.Get("Settings.Sources.Covers.Detail"),
                Detail = Strings.Get(PcOnlineArt.IsOn ? "Settings.Sources.On" : "Settings.Sources.Off"),
            };
        }

        private static ChoiceMenu.Item Item(string id)
        {
            IGameSource source = GameSources.Find(id);
            bool on = GameSources.IsOn(id);
            GameSources.Found found = ExecutableScanner.LastFound;
            int count;
            bool counted = found != null && found.Counts.TryGetValue(id, out count);
            count = counted ? found.Counts[id] : 0;
            HashSet<string> installed = ExecutableScanner.LastInstalled;
            string subtitle = source != null && installed != null && !installed.Contains(id) ? Strings.Get("Settings.Sources.NotInstalled")
                : !on ? null
                : counted ? Strings.Count("Settings.Sources.Found", count)
                : null;
            return new ChoiceMenu.Item
            {
                Key = id,
                Name = source != null ? source.Name : Strings.Get("Settings.Sources.Launchers"),
                Subtitle = subtitle ?? (source == null ? Strings.Get("Settings.Sources.Launchers.Detail") : null),
                Detail = Strings.Get(on ? "Settings.Sources.On" : "Settings.Sources.Off"),
            };
        }
    }
}
