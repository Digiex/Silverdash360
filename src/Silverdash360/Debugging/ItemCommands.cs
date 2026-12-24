using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Silverdash360.Lists;
using Silverdash360.Modules;
using Silverdash360.Pages;
using Silverdash360.Services;

namespace Silverdash360.Debugging
{
    /// <summary>
    /// What's done with one item, for the tests: a title's actions on its page, the menu of choices shown, the settings
    /// entries by their ids, the links opened, and on a PC run without a window the mouse.
    /// </summary>
    public sealed class ItemCommands : IDebugCommands
    {
        private readonly DashboardContext context;

        public ItemCommands(DashboardContext context)
        {
            this.context = context;
        }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("title.actions", "", "The actions the title's page shows, by their ids.", r => UiThread.Invoke(() =>
            {
                TitlePage page = Page();
                return new JsonObject { { "actions", page.ActionIds.ToList() } };
            }));
            commands.Add("title.action", "<id>", "Does one of the title page's actions, as A on it does.", r =>
            {
                string id = r.Arg(0, "id", true);
                return UiThread.Invoke(() =>
                {
                    if (!Page().RunAction(id))
                    {
                        throw new DebugException("The title has no action " + id + ".");
                    }
                    return new JsonObject { { "done", id } };
                });
            });
            commands.Add("title.options", "<key>", "What the user set for a title: hidden, its parameters and which pictures.", r =>
            {
                string key = r.Arg(0, "key", true);
                return new JsonObject
                {
                    { "hidden", TitleOptions.IsHidden(key) },
                    { "parameters", TitleOptions.Parameters(key) },
                    { "boxart", TitleOptions.ArtVersion(key, CustomArt.BoxArt) != null },
                    { "background", TitleOptions.ArtVersion(key, CustomArt.Background) != null },
                    { "hiddenCount", TitleOptions.Hidden().Count },
                };
            });
            commands.Add("title.picture", "<path>", "Gives the picture being picked (PicturePick) a file of the file tree, as A on it in the file browser does.", r =>
            {
                string path = r.Arg(0, "path", true);
                // A PC's own path, such as C:\Pictures\front.png, as the file tree names it.
                path = path.StartsWith("/", StringComparison.Ordinal) ? path : context.Ftp.Files.PathOf(path);
                byte[] bytes = context.Ftp.Files.ReadAllBytes(path);
                return UiThread.Invoke(() =>
                {
                    PicturePick.Take(bytes);
                    // As the files page does once a picture is taken.
                    if (Dashboard.Frame.Page is FilesPage)
                    {
                        Dashboard.Frame.GoBack();
                    }
                    return new JsonObject { { "bytes", bytes.Length } };
                });
            });
            commands.Add("settings.entries", "", "The settings entries that have ids, with what each says.", r => UiThread.Invoke(() =>
            {
                List<object> entries = new List<object>();
                foreach (MenuEntry entry in SettingsMenu.Entries(context, delegate { }).Where(e => e.Id != null))
                {
                    entries.Add(new JsonObject { { "id", entry.Id }, { "title", entry.Title }, { "detail", entry.Detail }, { "runs", entry.Run != null } });
                }
                return new JsonObject { { "entries", entries } };
            }));
            commands.Add("settings.run", "<id>", "Does a settings entry, as A on it does.", r =>
            {
                string id = r.Arg(0, "id", true);
                return UiThread.Invoke(() =>
                {
                    MenuEntry entry = SettingsMenu.Entries(context, delegate { }).FirstOrDefault(e => e.Id == id);
                    if (entry == null || entry.Run == null)
                    {
                        throw new DebugException("No settings entry " + id + " that does anything.");
                    }
                    entry.Run();
                    return new JsonObject { { "done", id } };
                });
            });
            commands.Add("ui.choices", "", "The menu of choices shown (ChoicePage): each one's key, name and what its row says.", r => UiThread.Invoke(() =>
            {
                ChoiceMenu menu = ChoiceMenu.Shown;
                List<object> items = new List<object>();
                foreach (ChoiceMenu.Item item in menu != null ? menu.Items : new List<ChoiceMenu.Item>())
                {
                    items.Add(new JsonObject { { "key", item.Key }, { "name", item.Name }, { "subtitle", item.Subtitle }, { "detail", item.Detail } });
                }
                return new JsonObject
                {
                    { "open", Dashboard.Frame.Page is ChoicePage },
                    { "title", menu != null ? menu.Title : null },
                    { "items", items },
                };
            }));
            commands.Add("update.offer", "<version>", "Offers a made-up release of a version on the update page: nothing is looked up or downloaded.", r =>
            {
                Version version = new Version(r.Arg(0, "version", true));
                UpdateService.Release release = new UpdateService.Release
                {
                    Version = version,
                    Tag = "v" + version,
                    Name = "Silverdash360 " + version,
                    Notes = "Made up for a test.",
                    Page = UpdateService.PageOf(null, "v" + version),
                };
                return UiThread.Invoke(() =>
                {
                    context.Updates.Offered = release;
                    context.OpenUpdate();
                    return new JsonObject { { "offered", release.Tag }, { "page", release.Page } };
                });
            });
            commands.Add("update.choose", "<readmore>", "On the update page, does one of its choices by what the code knows it by: only the ones that install nothing.", r =>
            {
                string id = r.Arg(0, "id", true);
                return UiThread.Invoke(() =>
                {
                    UpdatePage page = Dashboard.Frame.Page as UpdatePage;
                    if (page == null || id != UpdatePage.ReadMoreId || !page.RunChoice(id))
                    {
                        throw new DebugException("The update page isn't shown, or has no choice " + id + ".");
                    }
                    return new JsonObject { { "done", id } };
                });
            });
            commands.Add("ui.links", "", "Whether links open in a browser here, and the page last opened.", r => new JsonObject
            {
                { "canOpen", Browser.CanOpen },
                { "last", Browser.LastOpened },
            });
            commands.Add("ui.open", "<address>", "Opens an address as a link does (Browser.Open): whether it was taken for a web page's, and the page last opened. With --dry-run nothing opens.", r =>
            {
                bool opened = Browser.Open(string.Join(" ", r.Args.ToArray()));
                return new JsonObject { { "opened", opened }, { "last", Browser.LastOpened } };
            });
            commands.Add("update.page", "<address> [tag]", "The page Read more opens for a release that names an address as its own (UpdateService.PageOf): the address when it's one of the project's release pages, else the tag's page.", r => new JsonObject
            {
                { "page", UpdateService.PageOf(r.Arg(0, "address", true), r.Arg(1, "v1.0.0")) },
            });
            commands.Add("ui.tiles", "", "Where the focused grid's tiles shown are on the 1280 by 720 screen: each one's centre, and whether it's the selected one.", r => UiThread.Invoke(() => Tiles()));
#if SILVERDASH_PC
            commands.Add("pc.started", "", "What was last started, or with --dry-run would have been: the program or address, a tab and its arguments.", r => new JsonObject
            {
                { "last", SystemService.LastStarted },
            });
            commands.Add("pc.scan", "", "Whether the sources have been asked for their games this run, and whether they're being asked now.", r => new JsonObject
            {
                { "scanned", ExecutableScanner.IsScanned },
                { "scanning", ExecutableScanner.IsScanning },
            });
            commands.Add("pc.game", "<path>", "The source's game the library lists under a path, such as /Steam/440/440: what starts it and its cover's file.", r =>
            {
                Services.Sources.PcGame game = ExecutableScanner.GameOf(new Model.ExecutableItem { Path = r.Args.Count > 0 ? r.Args[0] : null });
                return new JsonObject
                {
                    { "found", game != null },
                    { "target", game != null ? game.Target : null },
                    { "cover", game != null ? game.Cover : null },
                };
            });
            commands.Add("pc.art", "<source> <id> [background]", "A source's game's cover (or backdrop) from its launcher's servers, kept or fetched now (PcOnlineArt): its size, and this run's counts.", r =>
            {
                Services.Sources.PcGame game = ExecutableScanner.Find(r.Arg(0, "source", true), r.Arg(1, "id", true));
                byte[] picture = game != null ? PcOnlineArt.Image(game, r.Arg(2, "") != "background") : null;
                return new JsonObject
                {
                    { "found", game != null }, { "bytes", picture != null ? picture.Length : 0 }, { "on", PcOnlineArt.IsOn },
                    { "fetched", PcOnlineArt.Fetched }, { "missing", PcOnlineArt.Missing }, { "failed", PcOnlineArt.Failed },
                };
            });
            commands.Add("pc.covers", "", "Each source's games: how many there are, how many have a cover the launcher keeps on this PC, and how many a cover from its servers, fetched now where it isn't kept (which takes a while).", r =>
            {
                JsonObject sources = new JsonObject();
                foreach (IGrouping<string, Services.Sources.PcGame> source in ExecutableScanner.Games.Where(g => !g.IsApp || g.Source == "store").GroupBy(g => g.Source))
                {
                    int local = source.Count(g => g.Cover != null && System.IO.File.Exists(g.Cover));
                    int online = source.Count(g => !(g.Cover != null && System.IO.File.Exists(g.Cover)) && PcOnlineArt.Image(g, true) != null);
                    sources.Add(source.Key, new JsonObject { { "games", source.Count() }, { "local", local }, { "online", online } });
                }
                return sources;
            });
            commands.Add("ui.type", "<text>", "In a run without a window (--headless): text typed on the PC's keyboard, as into the on-screen keyboard that's open.", r =>
            {
                if (!PcOptions.Headless)
                {
                    throw new DebugException("ui.type needs a run with --headless.");
                }
                string text = string.Join(" ", r.Args.ToArray());
                UiThread.Invoke(() =>
                {
                    Avalonia.Headless.HeadlessWindowExtensions.KeyTextInput(Adk360.Platform.XboxApp.Window, text);
                    return 0;
                });
                System.Threading.Thread.Sleep(200);
                return new JsonObject { { "typed", text } };
            });
            commands.Add("ui.mouse", "<x> <y> [left|right]", "In a run without a window (--headless): a mouse button pressed and let go at a place on the 1280 by 720 screen.", r =>
            {
                if (!PcOptions.Headless)
                {
                    throw new DebugException("ui.mouse needs a run with --headless.");
                }
                double x = double.Parse(r.Arg(0, "x", true), System.Globalization.CultureInfo.InvariantCulture);
                double y = double.Parse(r.Arg(1, "y", true), System.Globalization.CultureInfo.InvariantCulture);
                Avalonia.Input.MouseButton button = r.Arg(2, "left") == "right" ? Avalonia.Input.MouseButton.Right : Avalonia.Input.MouseButton.Left;
                UiThread.Invoke(() =>
                {
                    Window window = Adk360.Platform.XboxApp.Window;
                    Point at = new Point(x, y);
                    Avalonia.Headless.HeadlessWindowExtensions.MouseMove(window, at);
                    Avalonia.Headless.HeadlessWindowExtensions.MouseDown(window, at, button);
                    Avalonia.Headless.HeadlessWindowExtensions.MouseUp(window, at, button);
                    return 0;
                });
                System.Threading.Thread.Sleep(300);
                return UiThread.Invoke(() => new JsonObject
                {
                    { "page", Dashboard.Frame.Page != null ? Dashboard.Frame.Page.GetType().Name : null },
                    { "uri", Dashboard.Frame.Page != null ? Dashboard.Frame.Page.Address : null },
                });
            });
#endif
        }

        private static TitlePage Page()
        {
            TitlePage page = Dashboard.Frame.Page as TitlePage;
            if (page == null)
            {
                throw new DebugException("No title's page is shown.");
            }
            return page;
        }

        private static JsonObject Tiles()
        {
            TopLevel top = TopLevel.GetTopLevel(Dashboard.Frame);
            Visual focused = top != null && top.FocusManager != null ? top.FocusManager.GetFocusedElement() as Visual : null;
            TileGrid grid = focused as TileGrid ?? (focused != null ? focused.FindAncestorOfType<TileGrid>() : null);
            List<object> tiles = new List<object>();
            Control selected = grid != null ? grid.SelectedTile : null;
            Visual screen = top;
            if (selected != null && selected.GetVisualParent() != null && screen != null)
            {
                foreach (Visual tile in selected.GetVisualParent().GetVisualChildren())
                {
                    Point? centre = tile.IsVisible ? tile.TranslatePoint(new Point(tile.Bounds.Width / 2, tile.Bounds.Height / 2), screen) : null;
                    if (centre.HasValue && tile.Bounds.Width > 0 && centre.Value.X > 0 && centre.Value.Y > 0 && centre.Value.X < 1280 && centre.Value.Y < 720)
                    {
                        tiles.Add(new JsonObject { { "x", Math.Round(centre.Value.X) }, { "y", Math.Round(centre.Value.Y) }, { "selected", tile == selected } });
                    }
                }
            }
            return new JsonObject
            {
                { "grid", grid != null },
                { "items", grid != null && grid.Items != null ? grid.Items.Count : 0 },
                { "selected", grid != null ? grid.SelectedIndex : -1 },
                { "tiles", tiles },
            };
        }
    }
}
