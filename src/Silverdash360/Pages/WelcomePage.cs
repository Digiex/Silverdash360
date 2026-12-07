// The welcome page on Avalonia, from WelcomePage.xaml and WelcomePage.xaml.cs: welcomes a new install with the basic
// settings, and comes back after an update that adds some, those marked new. Continue or B goes on to the hub; either
// way it isn't shown again until settings are added.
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
    public sealed class WelcomePage : AppPage
    {
        public const string Address = "/Pages/WelcomePage.xaml";

        private sealed class Continue
        {
        }

        private readonly DashboardContext context;
        private readonly TextBlock introText = new Adk360.Controls.TextLabel
        {
            FontSize = 20, Foreground = Silverdash360.Controls.Theme.SubText, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 24, 0, 0),
        };
        private readonly TileGrid rows = PageChrome.List(72, 8);
        private readonly PageChrome chrome = new PageChrome("Auto,*", null, "Welcome.Legend");

        // The welcome version seen before this showing, for what's new.
        private int seen;

        public WelcomePage(DashboardContext context)
        {
            this.context = context;
            StackPanel brought = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 10, 0, 0),
                Children =
                {
                    new Adk360.Controls.TextLabel { Text = Strings.Get("Welcome.BroughtBy"), FontSize = 22, Foreground = Silverdash360.Controls.Theme.SubText, VerticalAlignment = VerticalAlignment.Center },
                    new Image { Source = PageChrome.Asset("Digiex.png"), Height = 44, Margin = new Thickness(16, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center },
                    new Adk360.Controls.TextLabel { Text = "Digiex.net", FontSize = 22, Foreground = Silverdash360.Controls.Theme.Accent, VerticalAlignment = VerticalAlignment.Center },
                },
            };
            chrome.Add(new StackPanel
            {
                Margin = new Thickness(0, 0, 0, 24),
                Children = { new Adk360.Controls.TextLabel { Text = Strings.Get("Welcome.Title"), FontSize = 40, Foreground = Brushes.White }, brought, introText },
            }, 0);
            chrome.Add(rows, 1);
            Content = chrome.Root;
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
    }
}
