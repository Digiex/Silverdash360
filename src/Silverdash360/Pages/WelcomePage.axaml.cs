// The welcome page on Avalonia, from WelcomePage.xaml.cs: welcomes a new install with the basic settings, and comes
// back after an update that adds some, those marked new. Continue or B goes on to the hub; either way it isn't shown
// again until settings are added. Its layout, from WelcomePage.xaml, is WelcomePage.axaml.
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Modules;

namespace Silverdash360.Pages
{
    public sealed partial class WelcomePage : AppPage
    {
        public const string Address = "/Pages/WelcomePage.xaml";

        private sealed class Continue
        {
        }

        private readonly DashboardContext context;

        // The welcome version seen before this showing, for what's new.
        private int seen;

        public WelcomePage(DashboardContext context)
        {
            this.context = context;
            InitializeComponent();
            digiexImage.Source = PageChrome.Asset("Digiex.png");
            rows.TileTemplate = new RowTemplate(Describe) { IconSize = 0 };
            rows.ItemInvoked += delegate(object sender, ItemEventArgs e)
            {
                BasicSetting setting = e.Item as BasicSetting;
                if (setting != null)
                {
                    setting.Change(Show);
                }
                else
                {
                    Frame?.GoBack();
                }
            };
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            seen = BasicSettings.Seen;
            introText.Text = seen < 0
                ? Strings.Get("Welcome.IntroFirst")
                : Strings.Get("Welcome.IntroUpdate");
            Show();
            FocusHelper.Focus(rows);
        }

        protected override void OnNavigatedFrom()
        {
            // Going on to pick a language isn't leaving: a new language starts
            // Silverdash360 again, and the welcome screen shows again in it.
            if (Frame != null && Frame.NextAddress != null && Frame.NextAddress.Contains("LanguagePage"))
            {
                return;
            }
            BasicSettings.MarkSeen(context);
        }

        // Shows the settings as they are now, keeping the row selected. The
        // FTP server's user and password show once it's set to start.
        private void Show()
        {
            int selected = rows.SelectedIndex;
            List<object> items = BasicSettings.All(context).Where(s => s.Shown == null || s.Shown()).Cast<object>().ToList();
            items.Add(new Continue());
            rows.Items = items;
            rows.SelectedIndex = Math.Max(0, Math.Min(selected, items.Count - 1));
        }

        private RowData Describe(object item)
        {
            BasicSetting setting = item as BasicSetting;
            if (setting == null)
            {
                return new RowData { Title = Strings.Get("Welcome.Continue"), Subtitle = Strings.Get("Welcome.Continue.Detail") };
            }
            return new RowData
            {
                Title = setting.Title,
                Subtitle = setting.Description,
                Detail = setting.Value(),
                NewMark = BasicSettings.IsNew(setting, seen) ? Strings.Get("Controls.Row.New") : null,
            };
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public WelcomePage()
        {
            InitializeComponent();
            introText.Text = Strings.Get("Welcome.IntroFirst");
            DesignSamples.Rows(rows, 0, Strings.Get("Settings.Language") + "|" + Strings.Get("Settings.Language.Description") + "|English",
                               Strings.Get("Settings.ClockSync") + "|" + Strings.Get("Settings.ClockSync.Description") + "|On",
                               Strings.Get("Settings.FtpAutoStart") + "|" + Strings.Get("Settings.FtpAutoStart.Description") + "|Off",
                               Strings.Get("Welcome.Continue") + "|" + Strings.Get("Welcome.Continue.Detail"));
        }
    }
}
