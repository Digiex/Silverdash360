// The media and settings sections' list: its layout is MenuList.axaml.
using Silverdash360.Core;
using Adk360.Controls;

namespace Silverdash360.Modules
{
    public sealed partial class MenuList : TileGrid
    {
        public MenuList()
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
            TileHeight = 64;
            Silverdash360.Pages.DesignSamples.Rows(this, 0, Strings.Get("Settings.Theme") + "||Silverdash",
                                                   Strings.Get("Settings.SystemSettings") + "||" + Strings.Get("Settings.SystemSettings.Detail"),
                                                   Strings.Get("Settings.Storage") + "||9.6 GB", Strings.Get("Settings.Search") + "||" + Strings.Get("Settings.Search.Detail"),
                                                   Strings.Get("Settings.FileBrowser") + "||" + Strings.Get("Settings.FileBrowser.Detail"),
                                                   Strings.Get("Settings.FtpServer") + "||Off");
        }
    }
}
