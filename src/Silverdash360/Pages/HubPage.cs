// The hub on Avalonia: the kit's Hub (Adk360.Controls.Hub, ported from HubPage.xaml.cs's moving parts), its sections
// the dashboard's modules, with the status line along the bottom. Still in HubPage.xaml.cs and not here yet: the
// profile, the clock, the logo swap, the progress bar, the legend from the modules and the theme's wallpapers.
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Silverdash360.Modules;

namespace Silverdash360.Pages
{
    public sealed class HubPage : AppPage
    {
        public const string Address = "/Pages/HubPage.xaml";

        private readonly DashboardContext context;
        private readonly TextBlock status;

        /// <summary>The kit's hub, for the debug server's ui commands.</summary>
        public Hub Hub { get; private set; }

        public HubPage(DashboardContext context, IList<IDashboardModule> modules)
        {
            this.context = context;
            List<HubSection> sections = modules.Select(module => new HubSection
            {
                Id = module.Id,
                Header = module.Header,
                Build = section =>
                {
                    Silverdash360.Core.Log.Write("Hub: building {0}", module.Id);
                    Control view = module.View;
                    section.Grid = module.Grid;
                    section.MoreGrids = module.MoreGrids;
                    return view;
                },
                Activate = module.Activate,
                // A section made on an earlier visit is shown at once.
                View = module.Grid != null ? module.View : null,
                Grid = module.Grid,
                MoreGrids = module.MoreGrids,
            }).ToList();
            status = Silverdash360.Controls.Theme.TextBlock("", 18, Silverdash360.Controls.Theme.SubText);
            status.HorizontalAlignment = HorizontalAlignment.Left;
            status.VerticalAlignment = VerticalAlignment.Bottom;
            status.Margin = new Thickness(64, 0, 420, 34);
            Content = new Panel
            {
                Background = Silverdash360.Controls.Theme.PageBackground,
                Children = { (Hub = new Hub(sections, new List<Avalonia.Media.IImage>())), status },
            };
            AttachedToVisualTree += (_, _) => context.Status += OnStatus;
            DetachedFromVisualTree += (_, _) => context.Status -= OnStatus;
        }

        private void OnStatus(object sender, StatusEventArgs e)
        {
            status.Text = e.Text ?? "";
        }
    }
}
