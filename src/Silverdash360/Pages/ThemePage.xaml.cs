using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using System.Windows.Navigation;
using Microsoft.Xbox.Controls;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;

namespace Silverdash360.Pages
{
    /// <summary>
    /// Picks the dashboard's theme: the one the console's dashboard uses for
    /// the profile, Silverdash's own, one built into the console's dashboard,
    /// or any installed theme package.
    /// </summary>
    public partial class ThemePage : XboxApplicationPage
    {
        private sealed class Choice
        {
            public string Setting;
            public string Title;
            public string Subtitle;
            public ContentItem Package;
            public ThemeService.SavedTheme Saved;
        }

        // X was pressed once on this saved theme: a second press deletes it.
        private ThemeService.SavedTheme deleting;

        public ThemePage()
        {
            InitializeComponent();
            Motion.UsePageTransitions(this);
            Items.Direction = ScrollDirection.Vertical;
            Items.Lines = 1;
            Items.TileWidth = 0;
            Items.TileHeight = 72;
            Items.Spacing = 8;
            Items.TileTemplate = new RowTemplate(o => Row((Choice)o));
            Items.ItemInvoked += delegate(object sender, ItemEventArgs e)
            {
                Choice choice = (Choice)e.Item;
                if (choice.Setting == EditSetting)
                {
                    Context.OpenThemeEditor();
                    return;
                }
                StatusText.Text = Strings.Format("Theme.Loading", choice.Title);
                Themes.Choose(choice.Setting, delegate
                {
                    StatusText.Text = "";
                    Show();
                });
            };
            Items.ItemButton += delegate(object sender, ItemEventArgs e)
            {
                Choice choice = (Choice)e.Item;
                if (e.Button != GamePadButton.X || choice.Saved == null)
                {
                    return;
                }
                e.Handled = true;
                if (deleting != choice.Saved)
                {
                    deleting = choice.Saved;
                    StatusText.Text = Strings.Format("Theme.PressXToDelete", choice.Saved.Name);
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
            Items.SelectionChanged += delegate
            {
                deleting = null;
                Choice selected = Items.SelectedItem as Choice;
                Legend.Text = selected != null && selected.Saved != null ? Strings.Get("Theme.Legend.Delete") : Strings.Get("Theme.Legend");
            };
            Items.SelectionChanged += delegate
            {
                Choice choice = Items.SelectedItem as Choice;
                StatusText.Text = choice != null && choice.Package != null
                    ? choice.Package.TitleId.ToString("X8") + "  ·  " + choice.Package.FileName : "";
            };
        }

        private static ThemeService Themes { get { return App.Context.Themes; } }

        private static DashboardContext Context { get { return App.Context; } }

        // Not a theme: the first row opens the editor.
        private const string EditSetting = "edit";

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            Show();
            FocusHelper.Focus(Items);
            // The built-in themes are read when they're first wanted.
            Themes.FindBuiltInThemes(Show);
        }

        private void Show()
        {
            CurrentText.Text = Themes.Describe();
            List<Choice> choices = new List<Choice>
            {
                new Choice
                {
                    Setting = EditSetting,
                    Title = Strings.Get("Theme.Edit"),
                    Subtitle = Strings.Get("Theme.Edit.Subtitle"),
                },
                new Choice
                {
                    Setting = ThemeService.FollowDashboard,
                    Title = Strings.Get("Theme.Scheme.FollowDashboard"),
                    Subtitle = Strings.Get("Theme.Scheme.FollowDashboard.Subtitle"),
                },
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
                    Subtitle = Context.Library.Gamer != null ? Strings.Format("Theme.Custom.SavedFor", Context.Library.Gamer.Gamertag)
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
            Choice on = Items.SelectedItem as Choice;
            string wanted = on != null ? on.Setting : Themes.Setting;
            Choice picked = choices.FirstOrDefault(c => c.Setting == wanted);
            int selected = picked != null ? choices.IndexOf(picked) : 0;
            Items.Items = choices.Cast<object>().ToList();
            Items.SelectedIndex = selected;
        }

        private static RowData Row(Choice choice)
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
                row.Art = done => App.Context.Images.ContentArt(choice.Package, done);
            }
            return row;
        }
    }
}
