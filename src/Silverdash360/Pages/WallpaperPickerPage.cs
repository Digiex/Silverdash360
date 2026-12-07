// The wallpaper picker on Avalonia, from WallpaperPickerPage.xaml and WallpaperPickerPage.xaml.cs: picks a wallpaper for
// the slot the theme editor asked for (ThemeDraft.Slot): none, a picture on the console's drives (the files page
// picking), or one of a theme's, the dashboard's built-in themes and the installed ones. With ?theme= it lists that
// theme's wallpapers, each shown behind the list once the user stops.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media.Imaging;
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;

namespace Silverdash360.Pages
{
    public sealed class WallpaperPickerPage : AppPage
    {
        public const string Address = "/Pages/WallpaperPickerPage.xaml";

        // Showing a wallpaper decodes it: it waits until the user stops.
        private const int PreviewQuietMs = 400;

        private sealed class Choice
        {
            public string Title;
            public string Subtitle;
            public Action Run;
            public byte[] Wallpaper;
        }

        private readonly DashboardContext context;
        private readonly Image preview = new Image { Stretch = Stretch.UniformToFill };
        private readonly Rectangle previewShade = new Rectangle { Fill = Brushes.Black, Opacity = 0.45, IsVisible = false };
        private readonly TextBlock kindText = PageChrome.Heading("Wallpaper.Heading");
        private readonly TextBlock titleText = new Adk360.Controls.TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };
        private readonly TileGrid items = PageChrome.List(72, 8);
        private readonly PageChrome chrome = new PageChrome("Auto,*", null, "Wallpaper.Legend");
        private string theme;
        private bool previewWaiting;

        public WallpaperPickerPage(DashboardContext context)
        {
            this.context = context;
            chrome.Add(new StackPanel { Margin = new Thickness(0, 0, 0, 18), Children = { kindText, titleText } }, 0);
            items.Width = 572;
            items.HorizontalAlignment = HorizontalAlignment.Left;
            chrome.Add(items, 1);
            // The preview goes behind the page's parts.
            chrome.Root.Children.Insert(0, previewShade);
            chrome.Root.Children.Insert(0, preview);
            Content = chrome.Root;
            items.TileTemplate = new RowTemplate(o => new RowData { Title = ((Choice)o).Title, Subtitle = ((Choice)o).Subtitle })
            {
                IconSize = 0,
            };
            items.ItemInvoked += delegate(object sender, ItemEventArgs e) { ((Choice)e.Item).Run(); };
            items.SelectionChanged += delegate { PreviewLater(); };
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            // A wallpaper was picked on a page this one opened: back to the
            // editor, once this navigation is over.
            if (ThemeDraft.Picked)
            {
                Core.Background.OnUi(() => Frame?.GoBack());
                return;
            }
            string query;
            theme = e.Query.TryGetValue("theme", out query) ? query : null;
            string name;
            e.Query.TryGetValue("name", out name);
            titleText.Text = theme == null ? Strings.Format("Wallpaper.Slot", ThemeDraft.Slot + 1) : name;
            FocusHelper.Focus(items);
            if (theme == null)
            {
                ShowSources();
                context.Themes.FindBuiltInThemes(ShowSources);
            }
            else
            {
                ShowThemeWallpapers();
            }
        }

        // None, a picture, or a theme to take one from.
        private void ShowSources()
        {
            int selected = Math.Max(0, items.SelectedIndex);
            List<Choice> choices = new List<Choice>
            {
                new Choice { Title = Strings.Get("Wallpaper.None"), Subtitle = Strings.Get("Wallpaper.None.Subtitle"), Run = () => Pick(null) },
                new Choice
                {
                    Title = Strings.Get("Wallpaper.Picture"),
                    Subtitle = Strings.Format("Wallpaper.Picture.Subtitle", ThemeDraft.MaxPictureSize / (1024 * 1024)),
                    Run = () => context.OpenFiles("/", true),
                },
            };
            ThemeService themes = context.Themes;
            foreach (int builtIn in themes.BuiltInThemes)
            {
                string setting = ThemeService.SettingFor(builtIn);
                string name = ThemeService.BuiltInName(builtIn);
                choices.Add(new Choice
                {
                    Title = name,
                    Subtitle = Strings.Get("Wallpaper.BuiltIn.Subtitle"),
                    Run = () => context.OpenWallpaperPicker(setting, name),
                });
            }
            foreach (ContentItem package in themes.Installed())
            {
                string setting = ThemeService.SettingFor(package);
                string name = package.DisplayName.Length > 0 ? package.DisplayName : package.FileName;
                choices.Add(new Choice
                {
                    Title = name,
                    Subtitle = package.TitleName,
                    Run = () => context.OpenWallpaperPicker(setting, name),
                });
            }
            items.Items = choices.Cast<object>().ToList();
            items.SelectedIndex = Math.Min(selected, choices.Count - 1);
        }

        private void ShowThemeWallpapers()
        {
            kindText.Text = Strings.Format("Wallpaper.SlotFrom", ThemeDraft.Slot + 1);
            items.EmptyText = Strings.Get("Wallpaper.Reading");
            items.Items = null;
            context.Themes.ReadWallpapers(theme, delegate(List<byte[]> wallpapers)
            {
                items.EmptyText = Strings.Get("Wallpaper.NoneInTheme");
                List<Choice> choices = new List<Choice>();
                for (int i = 0; i < wallpapers.Count; i++)
                {
                    byte[] wallpaper = wallpapers[i];
                    choices.Add(new Choice
                    {
                        Title = Strings.Format("Wallpaper.Numbered", i + 1),
                        Subtitle = Strings.Format("Wallpaper.SizeKb", wallpaper.Length / 1024),
                        Wallpaper = wallpaper,
                        Run = () => Pick(wallpaper),
                    });
                }
                items.Items = choices.Cast<object>().ToList();
                PreviewLater();
            });
        }

        private void Pick(byte[] wallpaper)
        {
            ThemeDraft.Pick(wallpaper);
            Frame?.GoBack();
        }

        private void PreviewLater()
        {
            if (previewWaiting)
            {
                return;
            }
            previewWaiting = true;
            Core.UiIdle.Run(() =>
            {
                previewWaiting = false;
                Choice choice = items.SelectedItem as Choice;
                ShowPreview(choice != null ? choice.Wallpaper : null);
                return false;
            }, PreviewQuietMs);
        }

        private void ShowPreview(byte[] wallpaper)
        {
            WallpaperImage.Load(wallpaper, delegate(BitmapSource image)
            {
                // The selection moved on while a raw one was made ready.
                Choice choice = items.SelectedItem as Choice;
                if ((choice != null ? choice.Wallpaper : null) != wallpaper)
                {
                    return;
                }
                preview.Source = image;
                previewShade.IsVisible = image != null;
            });
        }
    }
}
