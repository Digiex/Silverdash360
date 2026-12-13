// The Me section's view: its layout is ProfileView.axaml; ProfileModule.cs fills it.
using Silverdash360.Core;
using Avalonia.Controls;

namespace Silverdash360.Modules
{
    public sealed partial class ProfileView : Grid
    {
        public ProfileView()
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
            initials.Text = "SF";
            gamertag.Text = Silverdash360.Pages.DesignSamples.Gamertag;
            gamerscore.Text = Strings.Format("Me.Gamerscore", 12345);
            details.Text = "Pro  ·  Finland";
            motto.Text = "Catching stars since 2005";
            Silverdash360.Pages.DesignSamples.Rows(played, 60, "Starfall|" + Strings.Format("Me.LastPlayed", "120 G", "yesterday"),
                                                   "Night Racer|" + Strings.Format("Me.LastPlayed", "450 G", "last week"),
                                                   "Puzzle Pier|" + Strings.Format("Me.LastPlayed", "35 G", "in March"));
        }
    }
}
