// The files page on Avalonia, from FilesPage.xaml.cs. Its layout, from FilesPage.xaml, is FilesPage.axaml.
using System;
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
using Silverdash360.Services.Files;
using Silverdash360.Services.Media;

namespace Silverdash360.Pages
{
    /// <summary>
    /// The console's drives and every file on them, opened with ?path=/Hdd1/...
    /// (the drives at /). A opens a folder, plays music, videos and pictures
    /// with the rest of their kind in the folder queued after them, starts an
    /// executable with its folder as its D: drive, and starts a content
    /// package the library knows as one that starts a title. Y on an
    /// executable adds it to the library's games or apps, or takes it out;
    /// Y on a folder has the library scan it for games or apps, as a drive's
    /// Games and Apps folders are, or stop. Opened with ?scan=1 it lists the
    /// folders scanned instead, with one to add more. Packages are listed by
    /// the name and thumbnail in their header.
    /// </summary>
    public sealed partial class FilesPage : AppPage
    {
        public const string Address = "/Pages/FilesPage.xaml";

        private readonly DashboardContext context;

        private enum Kind
        {
            Folder,
            Media,
            Executable,
            Package,
            Other,
            // In the list of scanned folders: opens the drives to pick one.
            AddFolder,
        }

        private sealed class Item
        {
            public string Name;
            public string Path;
            public Kind Kind;
            public long Size;
            public MediaKind Media;
#if SILVERDASH_PC
            /// <summary>What a place at the root says in place of what kind of thing it is.</summary>
            public string Subtitle;
            /// <summary>A packaged app's picture file (ExecutableScanner.StoreApps).</summary>
            public string Icon;
#endif
            public PackageHeader Package;
            // For a folder: Games or Apps when the library scans it.
            public string ScannedFor;
            // In the list of scanned folders: one on a drive that isn't there.
            public bool Missing;

            public override string ToString()
            {
                return Package != null && Package.DisplayName.Length > 0 ? Package.DisplayName + " (" + Name + ")" : Name;
            }
        }

        // A choice of where to add an executable or folder in the library.
        private sealed class Choice
        {
            public string Text;
            public string Detail;
            // Apps or Games, or null to take it out.
            public string Collection;
        }

        private static string FolderLegend { get { return Strings.Get("Files.Legend"); } }
        private static string ExecutableLegend { get { return Strings.Get("Files.Legend.Executable"); } }
        private static string ScanLegend { get { return Strings.Get("Files.Legend.Scan"); } }
        private static string ChoiceLegend { get { return Strings.Get("Files.Legend.Choice"); } }

        // Whether a collection is the apps rather than the games.
        private static bool IsApps(string collection)
        {
            return string.Equals(collection, "Apps", StringComparison.OrdinalIgnoreCase);
        }

        private string path;
        // Picking a wallpaper for the theme editor: A on a picture takes it.
        private bool picking;
        // Picking a picture for something else, such as a title's box front (PicturePick).
        private bool pickingPicture;
        // Listing the folders the library scans rather than a folder.
        private bool scanList;
        // The executable or folder being added to the library, while the
        // choices show.
        private Item adding;
        private IList<object> folderItems;
        // A choice made is being saved: the folder is listed again when it
        // is, so no other choices are shown meanwhile.
        private bool changing;
        // How many times the page was left: work begun before isn't acted
        // on after.
        private int left;

        public FilesPage(DashboardContext context)
        {
            this.context = context;
            InitializeComponent();
            Items.TileTemplate = new RowTemplate(o => o is Choice ? ChoiceRow((Choice)o) : Row((Item)o)) { IconSize = 52 };
            Items.ItemInvoked += delegate(object sender, ItemEventArgs e)
            {
                if (e.Item is Choice)
                {
                    Add((Choice)e.Item);
                }
                else
                {
                    Open((Item)e.Item);
                }
            };
            Items.ItemButton += delegate(object sender, ItemEventArgs e)
            {
                Item item = e.Item as Item;
                if (e.Button == GamePadButton.Y && item != null && !picking && !changing &&
                    (item.Kind == Kind.Executable || CanScan(item)))
                {
                    ShowChoices(item);
                    e.Handled = true;
                }
            };
            // The right mouse button on a row: what Y shows for it.
            Items.ItemMenu += delegate(object sender, ItemEventArgs e)
            {
                Item item = e.Item as Item;
                if (item != null && !picking && adding == null && !changing && (item.Kind == Kind.Executable || CanScan(item)))
                {
                    ShowChoices(item);
                    e.Handled = true;
                }
            };
            Items.SelectionChanged += delegate { ShowLegend(); };
            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) =>
            {
                // B leaves the choices for the folder.
                if (e.Button == GamePadButton.B && adding != null)
                {
                    EndChoices();
                    e.Handled = true;
                }
            });
        }

        private DashboardContext Context { get { return context; } }

        private XboxFileSystem Files { get { return context.Ftp.Files; } }

        private string pageKey;
        private int backRow = -1;

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            pageKey = e.Address;
            backRow = BackSelection.Arrived(pageKey);
            string query;
            pickingPicture = e.Query.TryGetValue("pick", out query) && query == "picture";
            picking = pickingPicture || (e.Query.TryGetValue("pick", out query) && query == "wallpaper");
            // Picked on a folder further in: back to the editor, once this
            // navigation is over.
            if (picking && (pickingPicture ? PicturePick.Picked : ThemeDraft.Picked))
            {
                Silverdash360.Core.Background.OnUi(GoBack);
                return;
            }
            if (picking)
            {
                StatusText.Text = pickingPicture ? PicturePick.Prompt : Strings.Get("Files.PickWallpaper");
            }
            scanList = e.Query.TryGetValue("scan", out query) && query == "1";
            path = e.Query.TryGetValue("path", out query) ? query : "/";
            FolderText.Text = Heading();
            FocusHelper.Focus(Items);
            Load(null);
        }

        private string Heading()
        {
#if SILVERDASH_PC
            if (!scanList && string.Equals(path, ExecutableScanner.StoreAppsPath, StringComparison.OrdinalIgnoreCase))
            {
                return Strings.Get("Pc.Files.StoreApps");
            }
            if (!scanList && path != "/")
            {
                return ExecutableScanner.LocationOf(path);
            }
#endif
            return scanList ? Strings.Get("Files.Heading.ScanFolders") : path == "/" ? Strings.Get("Files.Heading.Drives") : path;
        }

        // Lists the folder, or the scanned folders, again: the one at
        // select, when given, is selected; otherwise the one left at.
        private void Load(string select)
        {
            Items.EmptyText = Strings.Get("Files.Loading");
            Items.Items = null;
            string listing = path;
            bool scans = scanList;
            Silverdash360.Core.Background.Run(() => scans ? ListScanFolders() : List(listing), delegate(List<Item> result, Exception error)
            {
                if (error != null)
                {
                    Items.EmptyText = Strings.Format("Files.ReadFailed", error.Message);
                    return;
                }
                Items.EmptyText = Strings.Get("Files.Empty");
                Items.Items = result.Cast<object>().ToList();
                Item selected = select == null ? null
                    : result.FirstOrDefault(i => string.Equals(i.Path, select, StringComparison.OrdinalIgnoreCase));
                if (selected != null)
                {
                    Items.SelectItem(selected);
                }
                else
                {
                    BackSelection.Restore(Items, ref backRow);
                }
                ShowLegend();
            });
        }

        // On a background thread: the folders the library scans, after one
        // to add more.
        private List<Item> ListScanFolders()
        {
            List<Item> items = new List<Item> { new Item { Name = Strings.Get("Files.AddFolder"), Path = "", Kind = Kind.AddFolder } };
            foreach (KeyValuePair<string, string> folder in ExecutableScanner.ScanFolders())
            {
                Item item = new Item
                {
                    Name = ExecutableScanner.LocationOf(folder.Key),
                    Path = folder.Key,
                    Kind = Kind.Folder,
                    ScannedFor = folder.Value,
                };
                try
                {
                    FileEntry entry = Files.Stat(folder.Key);
                    item.Missing = entry == null || !entry.IsDirectory;
                }
                catch (Exception)
                {
                    // On a drive that isn't there.
                    item.Missing = true;
                }
                items.Add(item);
            }
            return items;
        }

        // A folder on a drive, not the drive itself.
        private bool CanScan(Item item)
        {
            return item.Kind == Kind.Folder && item.Path.LastIndexOf('/') > 0;
        }

        protected override void OnNavigatedFrom()
        {
            left++;
            BackSelection.Leaving(pageKey, Items);
        }

        // On a background thread: the folder's entries, folders first, with
        // what each file is.
        private List<Item> List(string folder)
        {
            List<Item> items = new List<Item>();
            List<KeyValuePair<string, string>> scanned = ExecutableScanner.ScanFolders();
#if SILVERDASH_PC
            List<KeyValuePair<string, string>> added = ExecutableScanner.Added();
            if (folder == "/")
            {
                return Places();
            }
            if (string.Equals(folder, ExecutableScanner.StoreAppsPath, StringComparison.OrdinalIgnoreCase))
            {
                return ExecutableScanner.StoreApps().Select(app => new Item
                {
                    Name = app.Name, Path = app.Path, Kind = Kind.Executable, Icon = app.Icon,
                    ScannedFor = added.Where(a => string.Equals(a.Key, app.Path, StringComparison.OrdinalIgnoreCase)).Select(a => a.Value).FirstOrDefault(),
                }).ToList();
            }
#endif
            foreach (FileEntry entry in Files.List(folder))
            {
                Item item = new Item
                {
                    Name = entry.Name,
                    Path = XboxFileSystem.Combine(folder, entry.Name),
                    Size = entry.Size,
                    Kind = entry.IsDirectory ? Kind.Folder : Kind.Other,
                };
                if (entry.IsDirectory)
                {
                    item.ScannedFor = scanned.Where(s => string.Equals(s.Key, item.Path, StringComparison.OrdinalIgnoreCase))
                                             .Select(s => s.Value).FirstOrDefault();
                }
                if (!entry.IsDirectory)
                {
                    MediaKind? media = MediaFormats.OfFile(entry.Name);
                    if (media.HasValue)
                    {
                        item.Kind = Kind.Media;
                        item.Media = media.Value;
                    }
#if SILVERDASH_PC
                    else if (ExecutableScanner.IsProgram(entry.Name))
                    {
                        item.Kind = Kind.Executable;
                        item.ScannedFor = added.Where(a => string.Equals(a.Key, item.Path, StringComparison.OrdinalIgnoreCase))
                                               .Select(a => a.Value).FirstOrDefault();
                    }
#else
                    else if (entry.Name.EndsWith(".xex", StringComparison.OrdinalIgnoreCase) ||
                             entry.Name.EndsWith(".xbe", StringComparison.OrdinalIgnoreCase))
                    {
                        // An original Xbox one (.xbe) starts in the console's emulator.
                        item.Kind = Kind.Executable;
                    }
#endif
                    else if (entry.Name.IndexOf('.') < 0 && entry.Size >= PackageHeader.MinimumSize)
                    {
                        // Packages are named without an extension.
                        item.Package = PackageHeader.Read(Files, item.Path);
                        if (item.Package != null)
                        {
                            item.Kind = Kind.Package;
                        }
                    }
                }
                items.Add(item);
            }
            return items.OrderBy(i => i.Kind == Kind.Folder ? 0 : 1).ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

#if SILVERDASH_PC
        // The PC's drives, and before them where its programs' shortcuts are: the desktop and the Start menu.
        private List<Item> Places()
        {
            List<Item> items = new List<Item>();
            foreach (Environment.SpecialFolder place in new[]
            {
                Environment.SpecialFolder.DesktopDirectory, Environment.SpecialFolder.CommonDesktopDirectory,
                Environment.SpecialFolder.Programs, Environment.SpecialFolder.CommonPrograms,
            })
            {
                string folder = Environment.GetFolderPath(place);
                string placePath = string.IsNullOrEmpty(folder) ? null : Files.PathOf(folder);
                if (placePath != null && System.IO.Directory.Exists(folder))
                {
                    // Explorer calls both of the Start menu's folders "Programs", which says little here.
                    string shown = place == Environment.SpecialFolder.Programs ? Strings.Get("Pc.Files.StartMenu")
                        : place == Environment.SpecialFolder.CommonPrograms ? Strings.Get("Pc.Files.StartMenu.All")
                        : PcArt.DisplayName(folder) ?? System.IO.Path.GetFileName(folder);
                    items.Add(new Item { Name = shown, Path = placePath, Kind = Kind.Folder, Subtitle = folder });
                }
            }
            // The packaged apps, which are in no folder: the Microsoft Store's and Windows' own.
            items.Add(new Item
            {
                Name = Strings.Get("Pc.Files.StoreApps"), Path = ExecutableScanner.StoreAppsPath, Kind = Kind.Folder,
                Subtitle = Strings.Get("Pc.Files.StoreApps.Detail"),
            });
            foreach (Drive drive in Files.AvailableDrives)
            {
                items.Add(new Item
                {
                    Name = PcArt.DisplayName(drive.DevicePath + "\\") ?? drive.Name, Path = "/" + drive.Name, Kind = Kind.Folder,
                    Subtitle = Strings.Format("Pc.Files.Free", SystemService.FormatSize(Files.FreeSpace(drive.Name))),
                });
            }
            return items;
        }
#endif

        private void Open(Item item)
        {
            if (picking)
            {
                PickWallpaper(item);
                return;
            }
            switch (item.Kind)
            {
                case Kind.AddFolder:
                    Context.OpenFiles("/");
                    break;
                case Kind.Folder:
                    if (item.Missing)
                    {
                        StatusText.Text = Strings.Format("Files.NotConnected", item.Name);
                        break;
                    }
                    Context.OpenFiles(item.Path);
                    break;
                case Kind.Media:
                    Play(item);
                    break;
                case Kind.Executable:
                    StartExecutable(item);
                    break;
                case Kind.Package:
                    StartPackage(item);
                    break;
                default:
#if SILVERDASH_PC
                    Play(item);
#else
                    StatusText.Text = Strings.Format("Files.CantOpen", item.Name);
#endif
                    break;
            }
        }

        private void PickWallpaper(Item item)
        {
            if (item.Kind == Kind.Folder)
            {
                if (pickingPicture)
                {
                    Context.OpenPicturePicker(item.Path);
                }
                else
                {
                    Context.OpenFiles(item.Path, true);
                }
                return;
            }
            if (!ThemeDraft.IsPicture(item.Name))
            {
                StatusText.Text = Strings.Get("Files.NotAPicture");
                return;
            }
            StatusText.Text = Strings.Format("Files.ReadingPicture", item.Name);
            string picture = item.Path;
            long size = item.Size;
            int leftAt = left;
            Silverdash360.Core.Background.Run(() => ThemeDraft.ReadPicture(Files, picture, size), delegate(byte[] bytes, Exception error)
            {
                // The page was left while the picture was read, as with B:
                // it isn't taken, and nothing goes back again.
                if (left != leftAt)
                {
                    return;
                }
                if (error != null || bytes == null)
                {
                    StatusText.Text = Strings.Format("Files.PictureFailed", item.Name, error != null ? error.Message : Strings.Get("Files.PictureEmpty"));
                    return;
                }
                if (pickingPicture)
                {
                    PicturePick.Take(bytes);
                }
                else
                {
                    ThemeDraft.Pick(bytes);
                }
                GoBack();
            });
        }

        private void GoBack()
        {
            Frame?.GoBack();
        }

        // With the folder's other media of the same kind after it, through
        // the drive's media source, which serves files to the player.
        private void Play(Item item)
        {
#if SILVERDASH_PC
            StatusText.Text = Context.System.OpenFile(Files.DevicePath(item.Path), item.Name) ?? Strings.Format("Context.Starting", item.Name);
#else
            string drive = item.Path.Split('/')[1];
            IMediaSource source = Context.Media.Find("drive:" + drive);
            if (source == null)
            {
                StatusText.Text = Strings.Get("Files.CantPlay");
                return;
            }
            List<MediaEntry> queue = new List<MediaEntry>();
            MediaEntry chosen = null;
            foreach (Item other in Items.Items.Cast<Item>())
            {
                if (other.Kind != Kind.Media || other.Media != item.Media)
                {
                    continue;
                }
                MediaEntry entry = new MediaEntry { Source = source, Id = other.Path, Name = other.Name, Kind = other.Media, Size = other.Size };
                queue.Add(entry);
                if (other == item)
                {
                    chosen = entry;
                }
            }
            Context.PlayMedia(queue, chosen);
#endif
        }

        private void StartExecutable(Item item)
        {
#if SILVERDASH_PC
            if (ExecutableScanner.IsStoreApp(item.Path))
            {
                // A packaged app starts as its package says, not as a file.
                ExecutableItem app = ExecutableScanner.StoreItem(item.Path);
                StatusText.Text = app == null ? Strings.Format("System.Launch.Failed", item.Name)
                    : Context.System.Launch(app) ?? Strings.Format("Context.Starting", item.Name);
                return;
            }
#endif
            string folder = item.Path.Substring(0, item.Path.LastIndexOf('/'));
            ExecutableItem executable = new ExecutableItem
            {
                Path = item.Path,
                DevicePath = Files.DevicePath(item.Path),
                DeviceFolder = Files.DevicePath(folder),
                Name = item.Name,
            };
#if SILVERDASH_PC
            string error = Context.System.Launch(executable);
            StatusText.Text = error ?? Strings.Format("Context.Starting", item.Name);
            if (error == null && item.ScannedFor != null)
            {
                Context.Library.Refresh();
            }
#else
            StatusText.Text = Context.System.Launch(executable);
#endif
        }

        // Started through the library's record of it, as a title's page
        // starts it; a package isn't started from its file alone.
        private void StartPackage(Item item)
        {
            string name = item.Name;
            uint titleId = item.Package.TitleId;
            ContentItem known = Context.Library.AllContent.FirstOrDefault(
                c => c.TitleId == titleId && string.Equals(c.FileName, name, StringComparison.OrdinalIgnoreCase));
            if (known == null || !known.IsLaunchable)
            {
                StatusText.Text = Strings.Format("Files.NotLaunchable", item.Package.DisplayName,
                                                 KindInSentence(ContentType.NameOf(item.Package.ContentType)));
                return;
            }
            StatusText.Text = Context.System.Launch(known) ?? "";
        }

        private void ShowLegend()
        {
            Item item = Items.SelectedItem as Item;
            Legend.Text = adding != null ? ChoiceLegend
                : item == null || picking ? FolderLegend
                : item.Kind == Kind.Executable ? ExecutableLegend
                : CanScan(item) ? ScanLegend
                : FolderLegend;
        }

        // Where to add the executable or folder: the games or the apps, or
        // out of the library when it's in it.
        private void ShowChoices(Item item)
        {
            bool folder = item.Kind == Kind.Folder;
            string itemPath = item.Path;
            int leftAt = left;
            Silverdash360.Core.Background.Run(() => folder ? ExecutableScanner.ScannedFor(itemPath) : ExecutableScanner.AddedTo(itemPath),
                                               delegate(string current, Exception error)
            {
                if (adding != null || changing || left != leftAt)
                {
                    return;
                }
                adding = item;
                folderItems = Items.Items;
                List<object> choices = folder
                    ? new List<object>
                    {
                        new Choice { Text = Strings.Get("Files.Choice.ScanGames"), Detail = Strings.Get("Files.Choice.ScanGames.Detail"), Collection = "Games" },
                        new Choice { Text = Strings.Get("Files.Choice.ScanApps"), Detail = Strings.Get("Files.Choice.ScanApps.Detail"), Collection = "Apps" },
                    }
                    : new List<object>
                    {
                        new Choice { Text = Strings.Get("Files.Choice.Games"), Detail = Strings.Get("Files.Choice.Games.Detail"), Collection = "Games" },
                        new Choice { Text = Strings.Get("Files.Choice.Apps"), Detail = Strings.Get("Files.Choice.Apps.Detail"), Collection = "Apps" },
                    };
                if (current != null)
                {
                    choices.Add(folder
                        ? new Choice
                        {
                            Text = Strings.Get("Files.Choice.StopScanning"),
                            Detail = IsApps(current) ? Strings.Get("Files.Choice.StopScanning.DetailApps") : Strings.Get("Files.Choice.StopScanning.DetailGames"),
                        }
                        : new Choice
                        {
                            Text = Strings.Get("Files.Choice.Remove"),
                            Detail = IsApps(current) ? Strings.Get("Files.Choice.Remove.DetailApps") : Strings.Get("Files.Choice.Remove.DetailGames"),
                        });
                }
                FolderText.Text = folder ? Strings.Format("Files.Heading.Scan", item.Name) : Strings.Format("Files.Heading.Add", item.Name);
                Items.Items = choices;
                // The collection as the list has it, however it's written there.
                Choice chosen = current == null ? null
                    : choices.Cast<Choice>().FirstOrDefault(c => string.Equals(c.Collection, current, StringComparison.OrdinalIgnoreCase));
                if (chosen != null)
                {
                    Items.SelectItem(chosen);
                }
                ShowLegend();
            });
        }

        private void EndChoices()
        {
            Item item = adding;
            adding = null;
            FolderText.Text = Heading();
            Items.Items = folderItems;
            Items.SelectItem(item);
            ShowLegend();
        }

        // Kept in the library's list of added executables or scanned
        // folders, then the library is read again, which lists what's in it.
        private void Add(Choice choice)
        {
            bool folder = adding.Kind == Kind.Folder;
            string itemPath = adding.Path;
            string name = adding.Name;
            string collection = choice.Collection;
            EndChoices();
            changing = true;
            Silverdash360.Core.Background.Run(() =>
            {
                if (folder)
                {
                    ExecutableScanner.SaveScanFolder(itemPath, collection);
                }
                else
                {
                    ExecutableScanner.SaveAdded(itemPath, collection);
                }
                return true;
            }, delegate(bool done, Exception error)
            {
                changing = false;
                if (error != null)
                {
                    StatusText.Text = Strings.Format("Files.ChangeFailed", error.Message);
                    return;
                }
                if (folder)
                {
                    StatusText.Text = collection == null ? Strings.Format("Files.Unscanned", name)
                        : IsApps(collection) ? Strings.Format("Files.ScannedApps", name)
                        : Strings.Format("Files.ScannedGames", name);
                }
                else
                {
                    StatusText.Text = collection == null ? Strings.Format("Files.Removed", name)
                        : IsApps(collection) ? Strings.Format("Files.AddedApps", name)
                        : Strings.Format("Files.AddedGames", name);
                }
                Context.Library.Refresh();
#if SILVERDASH_PC
                // The row says where it's listed.
                folder = true;
#endif
                if (folder)
                {
                    // Its row says whether it's scanned.
                    Load(itemPath);
                }
            });
        }

        private static RowData ChoiceRow(Choice choice)
        {
            return new RowData { Title = choice.Text, Subtitle = choice.Detail, ArtSeed = (uint)choice.Text.GetHashCode() };
        }

        private RowData Row(Item item)
        {
            RowData row = new RowData { Title = item.Name, ArtSeed = (uint)item.Name.GetHashCode() };
            switch (item.Kind)
            {
                case Kind.Folder:
                    row.Subtitle = item.Path.LastIndexOf('/') == 0 ? DriveMediaSource.NameOf(item.Name) : Strings.Get("Files.Row.Folder");
#if SILVERDASH_PC
                    row.Subtitle = item.Subtitle ?? Strings.Get("Files.Row.Folder");
#endif
                    if (item.ScannedFor != null)
                    {
                        string place = item.Missing ? Strings.Get("Files.Row.NotConnected") : row.Subtitle;
                        row.Subtitle = IsApps(item.ScannedFor) ? Strings.Format("Files.Row.ScannedApps", place)
                            : Strings.Format("Files.Row.ScannedGames", place);
                    }
                    break;
                case Kind.AddFolder:
                    row.Subtitle = Strings.Get("Files.Row.AddFolder");
                    break;
                case Kind.Media:
                    row.Subtitle = MediaFormats.NameOf(item.Media);
                    break;
                case Kind.Executable:
#if SILVERDASH_PC
                    bool packaged = ExecutableScanner.IsStoreApp(item.Path);
                    row.Subtitle = Strings.Get(packaged ? "Pc.Files.StoreApp"
                        : item.Name.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) ? "Pc.Files.Shortcut" : "Pc.Files.Program");
                    if (item.ScannedFor != null)
                    {
                        row.Subtitle = Strings.Format(IsApps(item.ScannedFor) ? "Pc.Files.InApps" : "Pc.Files.InGames", row.Subtitle);
                    }
                    if (packaged)
                    {
                        string picture = item.Icon;
                        if (picture != null)
                        {
                            row.Art = done => Context.Images.Picture("icon:" + picture, () => System.IO.File.ReadAllBytes(picture), image => done(image));
                        }
                        break;
                    }
                    string program = Files.DevicePath(item.Path);
                    row.Art = done => Context.Images.Picture("icon:" + program, () => PcArt.Icon(program), image => done(image));
#else
                    row.Subtitle = item.Name.EndsWith(".xbe", StringComparison.OrdinalIgnoreCase)
                        ? Strings.Get("Files.Row.OriginalXboxExecutable") : Strings.Get("Files.Row.Executable");
                    string executable = item.Path;
                    row.Art = done => Context.Images.ExecutableIcon(executable, Context.Library.Titles, Context.UserIndex, image => done(image));
#endif
                    break;
                case Kind.Package:
                    row.Title = item.Package.DisplayName.Length > 0 ? item.Package.DisplayName : item.Name;
                    row.Subtitle = Strings.Format("Files.Row.Package", ContentType.NameOf(item.Package.ContentType),
                                                  item.Package.TitleId.ToString("X8"), item.Name);
                    string packagePath = item.Path;
                    row.Art = done => Context.Images.PackageThumbnail(Files, packagePath, image => done(image));
                    break;
                default:
                    row.Subtitle = Strings.Get("Files.Row.File");
                    break;
            }
            row.Detail = item.Kind == Kind.Folder || item.Kind == Kind.AddFolder ? "" : SystemService.FormatSize(item.Size);
            return row;
        }

        // A kind of content inside a sentence: lower case in English ("is theme
        // content"); other languages keep it as their translation writes it,
        // as German nouns keep their capitals.
        private static string KindInSentence(string kind)
        {
            return Strings.Language == Strings.BaseLanguage ? kind.ToLowerInvariant() : kind;
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public FilesPage()
        {
            InitializeComponent();
            FolderText.Text = @"Hdd1:\Apps";
            DesignSamples.Rows(Items, 52, "Silverdash360|" + Strings.Get("Files.Row.Folder"), "Starfall|" + Strings.Get("Files.Row.Folder"),
                               "Weather|" + Strings.Get("Files.Row.Folder"), "default.xex|" + Strings.Get("Files.Row.Executable") + "|2.4 MB",
                               "readme.txt|" + Strings.Get("Files.Row.File") + "|4 KB");
        }
    }
}
