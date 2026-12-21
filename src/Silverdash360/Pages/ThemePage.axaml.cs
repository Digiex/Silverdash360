// The theme page on Avalonia, from ThemePage.xaml.cs: picks the dashboard's theme: the one the console's dashboard uses
// for the profile, Silverdash's own, one built into the console's dashboard, or any installed theme package. Its layout,
// from ThemePage.xaml, is ThemePage.axaml.
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;

namespace Silverdash360.Pages
{
    public sealed partial class ThemePage : AppPage
    {
        public const string Address = "/Pages/ThemePage.xaml";

        private sealed class Choice
        {
            public string Setting;
            public string Title;
            public string Subtitle;
            public ContentItem Package;
            public ThemeService.SavedTheme Saved;
        }

        // Not a theme: the first row opens the editor.
        private const string EditSetting = "edit";

        private readonly DashboardContext context;

        // X was pressed once on this saved theme: a second press deletes it.
        private ThemeService.SavedTheme deleting;

        public ThemePage(DashboardContext context)
        {
            this.context = context;
            InitializeComponent();

            items.TileTemplate = new RowTemplate(o => Row((Choice)o));
            items.ItemInvoked += delegate(object sender, ItemEventArgs e)
            {
                Choice choice = (Choice)e.Item;
                if (choice.Setting == EditSetting)
                {
                    context.OpenThemeEditor();
                    return;
                }
                StatusText.Text = Strings.Format("Theme.Loading", choice.Title);
                Themes.Choose(choice.Setting, delegate
                {
                    StatusText.Text = "";
                    Show();
                });
            };
            items.ItemButton += delegate(object sender, ItemEventArgs e)
            {
                Choice choice = (Choice)e.Item;
                if (e.Button != GamePadButton.X || choice == null || choice.Saved == null)
                {
                    return;
                }
                e.Handled = true;
                if (deleting != choice.Saved)
                {
                    deleting = choice.Saved;
                    StatusText.Text = ButtonNames.Format("Theme.PressXToDelete", GamePadButton.X, choice.Saved.Name);
                    return;
                }
                deleting = null;
                StatusText.Text = Strings.Format("Theme.Deleting", choice.Saved.Name);
                Themes.DeleteSavedTheme(choice.Saved, delegate
                {
                    StatusText.Text = "";
                    Show();
                });
            };
            items.SelectionChanged += delegate
            {
                deleting = null;
                Choice selected = items.SelectedItem as Choice;
                Legend.Text = selected != null && selected.Saved != null ? Strings.Get("Theme.Legend.Delete") : Strings.Get("Theme.Legend");
                StatusText.Text = selected != null && selected.Package != null
                    ? selected.Package.TitleId.ToString("X8") + "  ·  " + selected.Package.FileName : "";
            };
        }

        private ThemeService Themes { get { return context.Themes; } }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            Show();
            FocusHelper.Focus(items);
            // The built-in themes are read when they're first wanted.
            Themes.FindBuiltInThemes(Show);
        }

        private void Show()
        {
            currentText.Text = Themes.Describe();
            List<Choice> choices = new List<Choice>
            {
                new Choice
                {
                    Setting = EditSetting,
                    Title = Strings.Get("Theme.Edit"),
                    Subtitle = Strings.Get("Theme.Edit.Subtitle"),
                },
#if !SILVERDASH_PC
                new Choice
                {
                    Setting = ThemeService.FollowDashboard,
                    Title = Strings.Get("Theme.Scheme.FollowDashboard"),
                    Subtitle = Strings.Get("Theme.Scheme.FollowDashboard.Subtitle"),
                },
#endif
                new Choice
                {
                    Setting = ThemeService.NoTheme,
                    Title = Strings.Get("Theme.Scheme.Silverdash"),
                    Subtitle = Strings.Get("Theme.Scheme.Silverdash.Subtitle"),
                },
            };
            if (Themes.HasCustomTheme())
            {
                choices.Add(new Choice
                {
                    Setting = ThemeService.CustomTheme,
                    Title = ThemeService.CustomThemeTitle,
                    Subtitle = context.Library.Gamer != null ? Strings.Format("Theme.Custom.SavedFor", context.Library.Gamer.Gamertag)
                        : Strings.Get("Theme.Custom.SavedForNobody"),
                });
            }
            foreach (ThemeService.SavedTheme saved in Themes.SavedThemes())
            {
                choices.Add(new Choice
                {
                    Setting = saved.Setting,
                    Title = saved.Name,
                    Subtitle = Strings.Get("Theme.Saved.Subtitle"),
                    Saved = saved,
                });
            }
            foreach (ColourScheme scheme in ColourScheme.All())
            {
                choices.Add(new Choice
                {
                    Setting = ThemeService.SettingFor(scheme),
                    Title = scheme.Name,
                    Subtitle = Strings.Get("Theme.Scheme.Blades.Subtitle"),
                });
            }
            foreach (int builtIn in Themes.BuiltInThemes)
            {
                choices.Add(new Choice
                {
                    Setting = ThemeService.SettingFor(builtIn),
                    Title = ThemeService.BuiltInName(builtIn),
                    Subtitle = Strings.Get("Theme.BuiltIn.Subtitle"),
                });
            }
            foreach (ContentItem package in Themes.Installed())
            {
                choices.Add(new Choice
                {
                    Setting = ThemeService.SettingFor(package),
                    Title = package.DisplayName.Length > 0 ? package.DisplayName : package.FileName,
                    Subtitle = package.TitleName,
                    Package = package,
                });
            }
            // The row the user is on stays selected, as when the built-in
            // themes come in; at first, the theme in use.
            Choice on = items.SelectedItem as Choice;
            string wanted = on != null ? on.Setting : Themes.Setting;
            Choice picked = choices.FirstOrDefault(c => c.Setting == wanted);
            int selected = picked != null ? choices.IndexOf(picked) : 0;
            items.Items = choices.Cast<object>().ToList();
            items.SelectedIndex = selected;
        }

        private RowData Row(Choice choice)
        {
            RowData row = new RowData
            {
                Title = choice.Title,
                Subtitle = choice.Subtitle,
                Detail = choice.Setting == Themes.Setting ? Strings.Get("Theme.InUse") : "",
                ArtSeed = choice.Package != null ? choice.Package.TitleId : 0,
            };
            // A theme package's thumbnail is a preview of the theme.
            if (choice.Package != null)
            {
                row.Art = done => context.Images.ContentArt(choice.Package, image => done(image));
            }
            return row;
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public ThemePage()
        {
            InitializeComponent();
            currentText.Text = Strings.Get("Theme.Scheme.Silverdash");
            DesignSamples.Rows(items, 72, Strings.Get("Theme.Edit") + "|" + Strings.Get("Theme.Edit.Subtitle"),
                               Strings.Get("Theme.Scheme.FollowDashboard") + "|" + Strings.Get("Theme.Scheme.FollowDashboard.Subtitle"),
                               Strings.Get("Theme.Scheme.Silverdash") + "|" + Strings.Get("Theme.Scheme.Silverdash.Subtitle"),
                               Strings.Format("Theme.BuiltInNumbered", 1) + "|" + Strings.Get("Theme.BuiltIn.Subtitle"),
                               Strings.Format("Theme.BuiltInNumbered", 2) + "|" + Strings.Get("Theme.BuiltIn.Subtitle"));
        }
    }
}
