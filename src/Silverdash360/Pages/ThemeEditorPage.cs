// The theme editor on Avalonia, from ThemeEditorPage.xaml and ThemeEditorPage.xaml.cs: edits the theme shown: its
// colours, each from a grid of swatches with the dashboard taking it on as the selection moves, and four wallpapers,
// from other themes or pictures on the console's drives (WallpaperPickerPage). Saving makes it the custom theme of the
// profile signed in, or of nobody signed in, and can save it for nobody signed in too. B leaves without saving and puts
// the colours back.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media.Imaging;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;
using Color = System.Windows.Media.Color;
using SilverTheme = Silverdash360.Controls.Theme;

namespace Silverdash360.Pages
{
    public sealed class ThemeEditorPage : AppPage
    {
        public const string Address = "/Pages/ThemeEditorPage.xaml";

        private sealed class Row
        {
            public string Title;
            public string Subtitle;
            public Func<string> Detail;
            public Action Run;
        }

        // A colour of the draft, by its place in the palette.
        private sealed class ColourSetting
        {
            public string Name;
            public int Index;

            public Color Get(SilverTheme.Palette p)
            {
                switch (Index)
                {
                    case 0: return p.Accent;
                    case 1: return p.SubText;
                    case 2: return p.Panel;
                    case 3: return p.PanelHighlight;
                    default: return p.Background[Index - 4];
                }
            }

            public void Set(SilverTheme.Palette p, Color c)
            {
                switch (Index)
                {
                    case 0: p.Accent = c; break;
                    case 1: p.SubText = c; break;
                    case 2: p.Panel = c; break;
                    case 3: p.PanelHighlight = c; break;
                    default: p.Background[Index - 4] = c; break;
                }
            }
        }

        // The sections each wallpaper shows in, as the first dashboard's
        // blades had them (ThemeService.WallpaperSlot); string keys.
        private static readonly string[] SlotSections =
        {
            "ThemeEditor.Slot.Live",
            "ThemeEditor.Slot.Games",
            "ThemeEditor.Slot.Media",
            "ThemeEditor.Slot.System",
        };

        private readonly DashboardContext context;
        private readonly Image wallpaper = new Image { Stretch = Stretch.UniformToFill };
        private readonly Rectangle wallpaperShade = new Rectangle { Fill = Brushes.Black, Opacity = 0.45, IsVisible = false };
        private readonly TileGrid rows = PageChrome.List(60, 6);
        private readonly TextBlock swatchTitle = new Adk360.Controls.TextLabel { FontSize = 22, Foreground = Brushes.White, Margin = new Thickness(0, 0, 0, 12) };
        private readonly TileGrid swatches = new TileGrid { Height = 420, IsVisible = false };
        private readonly TextBlock helpText = new Adk360.Controls.TextLabel
        {
            Text = Strings.Get("ThemeEditor.Help"), FontSize = 18, Foreground = SilverTheme.SubText, TextWrapping = TextWrapping.Wrap,
        };
        private readonly PageChrome chrome = new PageChrome("Auto,*", "572,*", "ThemeEditor.Legend");

        private ColourSetting picking;
        private Color before;
        private bool saving;
        private bool saved;
        private bool rowsShown;

        public ThemeEditorPage(DashboardContext context)
        {
            this.context = context;
            chrome.Add(new StackPanel
            {
                Margin = new Thickness(0, 0, 0, 18),
                Children =
                {
                    PageChrome.Heading("ThemeEditor.Heading"),
                    new Adk360.Controls.TextLabel { Text = Strings.Get("ThemeEditor.Title"), FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) },
                },
            }, 0, 0, 2);
            chrome.Add(rows, 1);
            chrome.Add(new StackPanel { Margin = new Thickness(36, 0, 0, 0), Children = { swatchTitle, swatches, helpText } }, 1, 1);
            chrome.Root.Children.Insert(0, wallpaperShade);
            chrome.Root.Children.Insert(0, wallpaper);
            Content = chrome.Root;

            rows.TileTemplate = new RowTemplate(o =>
            {
                Row row = (Row)o;
                return new RowData { Title = row.Title, Subtitle = row.Subtitle, Detail = row.Detail != null ? row.Detail() : null };
            }) { IconSize = 0 };
            rows.ItemInvoked += delegate(object sender, ItemEventArgs e)
            {
                if (!saving)
                {
                    ((Row)e.Item).Run();
                }
            };

            swatches.Direction = ScrollDirection.Vertical;
            swatches.Lines = 12;
            swatches.TileWidth = 40;
            swatches.TileHeight = 40;
            swatches.Spacing = 6;
            swatches.LeadTiles = 0;
            swatches.TileTemplate = new SwatchTemplate();
            swatches.Items = SwatchColours();
            swatches.SelectionChanged += delegate
            {
                if (picking != null && swatches.SelectedItem != null)
                {
                    Preview((Color)swatches.SelectedItem);
                }
            };
            swatches.ItemInvoked += delegate { EndPicking(true); };

            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) =>
            {
                if (e.Button != GamePadButton.B)
                {
                    return;
                }
                if (picking != null)
                {
                    // B puts back the colour it had.
                    EndPicking(false);
                    e.Handled = true;
                }
                else if (saving)
                {
                    e.Handled = true;
                }
            });
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            if (ThemeDraft.Fresh)
            {
                ThemeDraft.Opened();
            }
            ThemeDraft.PickTaken();
            SilverTheme.Apply(ThemeDraft.Palette, false);
            ShowRows();
            ShowWallpaper();
            FocusHelper.Focus(rows);
        }

        protected override void OnNavigatedFrom()
        {
            // Back to the theme page unsaved: the colours as they were. To
            // a picker, the draft stays as it is.
            string next = Frame != null ? Frame.NextAddress ?? "" : "";
            if (!saved && next.IndexOf("Picker", StringComparison.OrdinalIgnoreCase) < 0 &&
                next.IndexOf("FilesPage", StringComparison.OrdinalIgnoreCase) < 0)
            {
                SilverTheme.Apply(ThemeDraft.Original, ThemeDraft.OriginalIsDefault);
            }
        }

        private void ShowRows()
        {
            // Back from a picker on a page made anew: the row it was opened from.
            bool first = !rowsShown;
            int selected = first ? ThemeDraft.Row : Math.Max(0, rows.SelectedIndex);
            rowsShown = true;
            List<Row> list = new List<Row>();
            foreach (ColourSetting colour in Colours())
            {
                ColourSetting setting = colour;
                list.Add(new Row
                {
                    Title = setting.Name,
                    Detail = () => Hex(setting.Get(ThemeDraft.Palette)),
                    Run = () => StartPicking(setting),
                });
            }
            for (int i = 0; i < ThemeDraft.Slots; i++)
            {
                int slot = i;
                list.Add(new Row
                {
                    Title = Strings.Format("ThemeEditor.WallpaperSlot", slot + 1),
                    Subtitle = Strings.Get(SlotSections[slot]),
                    Detail = () => ThemeDraft.Wallpapers[slot] != null
                        ? Strings.Format("ThemeEditor.SizeKb", ThemeDraft.Wallpapers[slot].Length / 1024) : Strings.Get("ThemeEditor.NoWallpaper"),
                    Run = () =>
                    {
                        ThemeDraft.Slot = slot;
                        ThemeDraft.Row = rows.SelectedIndex;
                        context.OpenWallpaperPicker(null);
                    },
                });
            }
            Gamer gamer = context.Library.Gamer;
            list.Add(new Row
            {
                Title = Strings.Get("ThemeEditor.Save"),
                Subtitle = gamer != null ? Strings.Format("ThemeEditor.Save.ForGamer", gamer.Gamertag) : Strings.Get("ThemeEditor.Save.ForNobody"),
                Run = () => Save(false),
            });
            if (gamer != null)
            {
                list.Add(new Row
                {
                    Title = Strings.Get("ThemeEditor.SaveForNobodyToo"),
                    Subtitle = Strings.Format("ThemeEditor.SaveForNobodyToo.Subtitle", gamer.Gamertag),
                    Run = () => Save(true),
                });
            }
            list.Add(new Row
            {
                Title = Strings.Get("ThemeEditor.SaveAs"),
                Subtitle = Strings.Get("ThemeEditor.SaveAs.Subtitle"),
                Run = SaveAs,
            });
            if (first)
            {
                // Back from a picker: the row in view, as it was opened from.
                rows.ShowItems(list.Cast<object>().ToList(), Math.Min(selected, list.Count - 1), 0);
                return;
            }
            rows.Items = list.Cast<object>().ToList();
            rows.SelectedIndex = Math.Min(selected, list.Count - 1);
        }

        private static List<ColourSetting> Colours()
        {
            string[] names =
            {
                Strings.Get("ThemeEditor.Colour.Accent"), Strings.Get("ThemeEditor.Colour.SecondaryText"),
                Strings.Get("ThemeEditor.Colour.Panels"), Strings.Get("ThemeEditor.Colour.SelectedPanel"),
                Strings.Get("ThemeEditor.Colour.BackgroundTopLeft"), Strings.Get("ThemeEditor.Colour.BackgroundMiddle"),
                Strings.Get("ThemeEditor.Colour.BackgroundBottomRight"),
            };
            List<ColourSetting> colours = new List<ColourSetting>();
            for (int i = 0; i < names.Length; i++)
            {
                colours.Add(new ColourSetting { Name = names[i], Index = i });
            }
            return colours;
        }

        private void StartPicking(ColourSetting setting)
        {
            picking = setting;
            before = setting.Get(ThemeDraft.Palette);
            swatchTitle.Text = setting.Name;
            helpText.IsVisible = false;
            swatches.IsVisible = true;
            chrome.Legend.Text = Strings.Get("ThemeEditor.Legend.Picking");
            // The swatch nearest the colour it has.
            IList<object> colours = swatches.Items;
            int nearest = 0;
            int best = int.MaxValue;
            for (int i = 0; i < colours.Count; i++)
            {
                int d = Distance((Color)colours[i], before);
                if (d < best)
                {
                    best = d;
                    nearest = i;
                }
            }
            swatches.SelectedIndex = nearest;
            FocusHelper.Focus(swatches);
        }

        private void EndPicking(bool keep)
        {
            if (!keep)
            {
                Preview(before);
            }
            picking = null;
            swatchTitle.Text = "";
            swatches.IsVisible = false;
            helpText.IsVisible = true;
            chrome.Legend.Text = Strings.Get("ThemeEditor.Legend");
            ShowRows();
            FocusHelper.Focus(rows);
        }

        // The dashboard in the colour at once, so the pick is seen in place.
        private void Preview(Color colour)
        {
            picking.Set(ThemeDraft.Palette, colour);
            SilverTheme.Apply(ThemeDraft.Palette, false);
        }

        private void Save(bool forNobodyToo)
        {
            saving = true;
            chrome.Status.Text = Strings.Get("ThemeEditor.Saving");
            context.Themes.SaveCustomTheme(ThemeDraft.Palette.Copy(), ThemeDraft.SetWallpapers(), forNobodyToo, delegate
            {
                saving = false;
                saved = true;
                chrome.Status.Text = "";
                Frame?.GoBack();
            });
        }

        // Asks for a name with the console's keyboard, then saves it for everyone.
        private void SaveAs()
        {
            BasicSettings.Ask(context, Strings.Get("ThemeEditor.SaveAs.Title"), Strings.Get("ThemeEditor.SaveAs.Description"),
                              Strings.Get("ThemeEditor.SaveAs.DefaultName"),
                              delegate(string name)
                              {
                                  saving = true;
                                  chrome.Status.Text = Strings.Format("ThemeEditor.SavingName", name);
                                  context.Themes.SaveThemeAs(name, ThemeDraft.Palette.Copy(), ThemeDraft.SetWallpapers(), delegate
                                  {
                                      saving = false;
                                      saved = true;
                                      chrome.Status.Text = "";
                                      Frame?.GoBack();
                                  });
                              });
        }

        private void ShowWallpaper()
        {
            byte[] first = ThemeDraft.Wallpapers.FirstOrDefault(w => w != null);
            WallpaperImage.Load(first, delegate(BitmapSource image)
            {
                wallpaper.Source = image;
                wallpaperShade.IsVisible = image != null;
            });
        }

        // Greys, then twelve hues from dark to light; boxed, as above.
        private static List<object> SwatchColours()
        {
            List<object> colours = new List<object>();
            for (int i = 0; i < 12; i++)
            {
                byte v = (byte)(i * 255 / 11);
                colours.Add(Color.FromArgb(0xFF, v, v, v));
            }
            double[,] shades = { { 1, 0.25 }, { 1, 0.45 }, { 0.9, 0.65 }, { 0.8, 0.85 }, { 0.55, 1 }, { 0.25, 1 } };
            for (int s = 0; s < shades.GetLength(0); s++)
            {
                for (int h = 0; h < 12; h++)
                {
                    Avalonia.Media.Color c = Adk360.Controls.Palette.FromHsv(h * 30, shades[s, 0], shades[s, 1]);
                    colours.Add(Color.FromArgb(c.A, c.R, c.G, c.B));
                }
            }
            return colours;
        }

        private static int Distance(Color a, Color b)
        {
            int dr = a.R - b.R, dg = a.G - b.G, db = a.B - b.B;
            return dr * dr + dg * dg + db * db;
        }

        private static string Hex(Color c)
        {
            return string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
        }

        // A square of the colour, framed in white when selected.
        private sealed class SwatchTemplate : TileTemplateBase
        {
            public SwatchTemplate()
            {
                Grow = 1.15;
            }

            public override Control Create(object item)
            {
                Color colour = (Color)item;
                Grid tile = Finish(NewTile(new SolidColorBrush(Avalonia.Media.Color.FromArgb(colour.A, colour.R, colour.G, colour.B))));
                ((Border)tile.Children[tile.Children.Count - 1]).BorderBrush = Brushes.White;
                return tile;
            }
        }
    }
}
