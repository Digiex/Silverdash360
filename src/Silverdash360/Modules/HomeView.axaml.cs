// The home section's view: its layout is HomeView.axaml; HomeModule.cs fills it.
using Silverdash360.Core;
using Avalonia.Controls;

namespace Silverdash360.Modules
{
    public sealed partial class HomeView : Grid
    {
        public HomeView()
        {
            InitializeComponent();
            if (Avalonia.Controls.Design.IsDesignMode)
            {
                DesignContent();
            }
        }

        /// <summary>For the XAML previewer: sample content in place of the module's.</summary>
        internal void DesignContent()
        {
            summary.Text = Strings.Format("Home.Summary", Strings.Count("Home.Summary.Games", 42), Strings.Count("Home.Summary.Apps", 7));
            Silverdash360.Pages.DesignSamples.Covers(recent, Silverdash360.Pages.DesignSamples.Titles("Starfall", "Star Garden", "Night Racer", "Puzzle Pier", "Tile Town", "Moon Base"));
            Silverdash360.Pages.DesignSamples.Rows(apps, 88, "Weather", "Stargazer", "Files", "Music", "Videos", "Pictures");
        }
    }
}
