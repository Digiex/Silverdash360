// The hub: the dashboard's sections side by side in the kit's Hub (HubPage), LB/RB or the D-pad past a section's edge
// moving between them, each section a module (Modules\) drawing its lists as grids.
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia.Controls;
using Silverdash360.Modules;
using Silverdash360.Pages;

namespace Silverdash360.Shells
{
    public sealed class HubShell : IDashboardShell
    {
        public const string ShellId = "hub";

        private readonly DashboardContext context;
        private AppFrame frame;
        private HubPage hub;
        private int hubTheme = -1;
        private readonly ShellFlows flows;

        public HubShell(DashboardContext context)
        {
            this.context = context;
            Modules = ModuleRegistry.CreateAll(context);
            flows = new ShellFlows(context, this);
        }

        /// <summary>The hub's sections.</summary>
        public IList<IDashboardModule> Modules { get; private set; }

        public string Id { get { return ShellId; } }

        public string HomeAddress { get { return HubPage.Address; } }

        public void Register(AppFrame frame)
        {
            this.frame = frame;
            // The hub is kept between visits: made again it took about 150 ms of B back to it, most of it the page's
            // own parts (its sections' views outlive it anyway). It's made again after a theme change, which its parts
            // took brushes from.
            frame.Register(HubPage.Address, () =>
            {
                if (hub == null || hubTheme != context.Themes.Version)
                {
                    hub = new HubPage(context, Modules, flows);
                    hubTheme = context.Themes.Version;
                }
                return hub;
            });
        }

        public void Refresh()
        {
            foreach (IDashboardModule module in Modules)
            {
                module.Refresh();
            }
        }

        // The hub page, when it's the one shown.
        private HubPage Shown { get { return frame != null ? frame.Page as HubPage : null; } }

        public bool IsHomeShown { get { return Shown != null; } }

        public IList<string> SectionIds { get { return Modules.Select(m => m.Id).ToList(); } }

        public string SectionHeader(string id)
        {
            IDashboardModule module = Find(id);
            return module != null ? module.Header : null;
        }

        public string CurrentSection
        {
            get
            {
                HubPage page = Shown;
                return page != null ? Modules[page.Hub.Current].Id : null;
            }
        }

        public bool ShowSection(string id)
        {
            IDashboardModule module = Find(id);
            HubPage page = Shown;
            if (module == null || page == null)
            {
                return false;
            }
            page.Hub.ShowSection(Modules.IndexOf(module));
            return true;
        }

        public bool IsBuilding
        {
            get
            {
                HubPage page = Shown;
                return page != null && page.Hub.IsBuilding;
            }
        }

        public string StatusText
        {
            get
            {
                HubPage page = Shown;
                return page != null ? page.StatusText : null;
            }
        }

        public bool TryGetPart(string name, out Control part)
        {
            part = null;
            HubPage page = Shown;
            if (page == null)
            {
                return false;
            }
            Hub hub = page.Hub;
            switch (name)
            {
                case "wallpaper":
                    part = (Control)typeof(Hub).GetField("wallpaper", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(hub);
                    return true;
                case "headers": part = hub.Headers; return true;
                case "topright": part = hub.TopRight; return true;
                case "footer": part = hub.Footer; return true;
                // The footer's own grid: the status line (with the library's progress) left, the legend right.
                case "status": part = (hub.Footer.Children[0] as Grid)?.Children[0] as Control; return true;
                case "legend": part = (hub.Footer.Children[0] as Grid)?.Children[1] as Control; return true;
                case "logo": part = hub.Logo; return true;
                default: return false;
            }
        }

        private IDashboardModule Find(string id)
        {
            return Modules.FirstOrDefault(m => string.Equals(m.Id, id, System.StringComparison.OrdinalIgnoreCase));
        }
    }
}
