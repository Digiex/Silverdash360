// DashLaunch's settings, as list pages (Plugins/PluginApi.cs ListPage) at PluginPage's address with page=dashlaunch,
// which each shell draws in its own look: the file and what DashLaunch is doing, then a page for each group of options.
// Every change is written to launch.ini at once, and is in force the next time the console starts.
using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Debugging;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Plugins;
using Silverdash360.Services;
using Silverdash360.Services.DashLaunch;
using Silverdash360.Services.Files;

namespace Silverdash360.Lists
{
    public static class DashLaunchPages
    {
        public const string Page = "dashlaunch";
        /// <summary>Where the store puts DashLaunch plugins: a folder each in the hard drive's DashLaunch folder.</summary>
        public const string PluginFolder = "/Hdd1/DashLaunch";
        private const string TypeKey = "\u0001type";
        private const string NoneKey = "\u0001none";

        private static DashLaunchConfig Config(DashboardContext context)
        {
            return new DashLaunchConfig(context.Ftp.Files);
        }

        /// <summary>The Settings entry: there when DashLaunch runs or a drive has its file. Null otherwise.</summary>
        public static MenuEntry Entry(DashboardContext context)
        {
            try
            {
                string path = Config(context).ReadPath();
                if (path == null && !DashLaunchConfig.Running)
                {
                    return null;
                }
                return new MenuEntry
                {
                    Title = Strings.Get("DashLaunch.Title"),
                    Detail = path != null ? Strings.Format("DashLaunch.Entry.Detail", Shown(path)) : Strings.Get("DashLaunch.Entry.NoFile"),
                    Run = () => Open(context, null),
                };
            }
            catch (Exception e)
            {
                Log.Write("DashLaunch: its settings entry wasn't made: {0}", e.Message);
                return null;
            }
        }

        public static void Open(DashboardContext context, string group)
        {
            Dictionary<string, string> query = new Dictionary<string, string>();
            if (group != null)
            {
                query["group"] = group;
            }
            context.Navigate(new Uri(PluginPage.AddressOf("", Page, query), UriKind.Relative));
        }

        public static PluginPageContent Resolve(DashboardContext context, IReadOnlyDictionary<string, string> query)
        {
            string group;
            query.TryGetValue("group", out group);
            return PluginPageContent.Of(group != null && DashLaunchConfig.Groups.Contains(group) ? GroupPage(context, group) : MainPage(context));
        }

        // "/Hdd1/launch.ini" as "Hdd1:\launch.ini".
        private static string Shown(string treePath)
        {
            string[] parts = treePath.TrimStart('/').Split(new[] { '/' }, 2);
            return parts[0] + ":\\" + (parts.Length > 1 ? parts[1].Replace('/', '\\') : "");
        }

        private static ListPage MainPage(DashboardContext context)
        {
            ListPage page = new ListPage { Title = Strings.Get("DashLaunch.Title"), Subtitle = Strings.Get("DashLaunch.NextStart") };
            page.Rows = () =>
            {
                DashLaunchConfig config = Config(context);
                List<ListRow> rows = new List<ListRow>();
                List<string> found;
                try
                {
                    found = config.Found();
                }
                catch (Exception e)
                {
                    rows.Add(new ListRow { Title = Strings.Get("DashLaunch.CantRead"), Subtitle = e.Message });
                    return rows;
                }
                DashLaunchConfig.RunningInfo running = DashLaunchConfig.ReadRunning();
                rows.Add(new ListRow
                {
                    Title = Strings.Get("DashLaunch.Status"),
                    Subtitle = running != null ? Strings.Format("DashLaunch.Status.Running", running.Version)
                        : Strings.Get(DashLaunchConfig.Running ? "DashLaunch.Status.RunningUnknown" : "DashLaunch.Status.NotRunning"),
                });
                if (found.Count == 0)
                {
                    // No drive has one: the built-in file is shown as it is, and is what a drive's new file starts as.
                    string builtIn = config.BuiltIn();
                    LaunchIni template = null;
                    if (builtIn != null)
                    {
                        try
                        {
                            template = config.Load(builtIn);
                        }
                        catch (Exception e)
                        {
                            Log.Write("DashLaunch: {0} wasn't read: {1}", builtIn, e.Message);
                        }
                    }
                    if (template != null)
                    {
                        rows.Add(new ListRow { Title = Strings.Get("DashLaunch.File"), Detail = Shown(builtIn), Subtitle = Strings.Get("DashLaunch.BuiltIn.Detail") });
                    }
                    else
                    {
                        rows.Add(new ListRow
                        {
                            Title = Strings.Get("DashLaunch.NoFile"),
                            Subtitle = Strings.Get(builtIn != null || (running != null && running.IniOutOfReach) ? "DashLaunch.NoFile.Flash" : "DashLaunch.NoFile.Detail"),
                        });
                    }
                    if (config.NewDrives(template).Count > 0)
                    {
                        rows.Add(new ListRow
                        {
                            Title = Strings.Get(template != null ? "DashLaunch.MakeCopy" : "DashLaunch.MakeNew"),
                            Subtitle = Strings.Get(template != null ? "DashLaunch.MakeCopy.Detail" : "DashLaunch.Create.Detail"),
                            Run = () =>
                            {
                                // DashLaunch has settings this can't show (a built-in file that didn't read, or one
                                // on a memory unit): an empty file on a drive would be read in their place.
                                if (template == null && (builtIn != null || (running != null && running.IniOutOfReach)))
                                {
                                    Confirm(context, Strings.Get("DashLaunch.MakeNew"), Strings.Get("DashLaunch.Warn.Shadow"),
                                            () => PickNewDrive(context, page, null));
                                }
                                else
                                {
                                    PickNewDrive(context, page, template);
                                }
                            },
                        });
                    }
                    if (template != null)
                    {
                        AddGroups(context, rows);
                    }
                    return rows;
                }
                string active = found[0];
                string note = found.Count > 1 ? Strings.Format("DashLaunch.File.Several", string.Join(", ", found.Skip(1).Select(Shown).ToArray())) : null;
                // What it read as the console started, when that's another file than the one it reads next.
                if (running != null && (running.IniDrive != null || running.IniOutOfReach) && !string.Equals("/" + running.IniDrive + "/" + DashLaunchConfig.FileName, active, StringComparison.OrdinalIgnoreCase))
                {
                    note = Strings.Get("DashLaunch.File.Other") + (note != null ? "  " + note : "");
                }
                rows.Add(new ListRow { Title = Strings.Get("DashLaunch.File"), Detail = Shown(active), Subtitle = note });
                AddGroups(context, rows);
                return rows;
            };
            return page;
        }

        private static void AddGroups(DashboardContext context, List<ListRow> rows)
        {
            foreach (string group in DashLaunchConfig.Groups)
            {
                string opened = group;
                rows.Add(new ListRow
                {
                    Title = Strings.Get("DashLaunch.Group." + group),
                    Subtitle = Strings.Get("DashLaunch.Group." + group + ".Detail"),
                    Run = () => Open(context, opened),
                });
            }
        }

        // Which drive the new launch.ini goes on, the suggested one first and picked: where the plugins it names
        // are, else the hard drive, where the store puts plugins.
        private static void PickNewDrive(DashboardContext context, ListPage page, LaunchIni template)
        {
            DashLaunchConfig config = Config(context);
            List<string> drives = config.NewDrives(template);
            if (drives.Count == 0)
            {
                return;
            }
            string pluginDrive = DashLaunchConfig.PluginDrive(template);
            ChoiceMenu menu = new ChoiceMenu { Title = Strings.Get(template != null ? "DashLaunch.MakeCopy" : "DashLaunch.MakeNew"), Current = drives[0] };
            foreach (string drive in drives)
            {
                menu.Items.Add(new ChoiceMenu.Item
                {
                    Key = drive,
                    Name = Strings.Format("DashLaunch.Create", Shown("/" + drive + "/" + DashLaunchConfig.FileName)),
                    Subtitle = drive == pluginDrive ? Strings.Get("DashLaunch.Target.Plugins")
                        : drive == "Hdd1" ? Strings.Get("DashLaunch.Target.Hdd") : Strings.Get("DashLaunch.Target.Usb"),
                });
            }
            menu.Pick = drive =>
            {
                string made = null;
                if (Try(context, () => made = config.Create(drive, template)))
                {
                    context.ShowStatus(Strings.Format("DashLaunch.Made", Shown(made)));
                }
                page.OnChanged();
                return null;
            };
            context.OpenChoice(menu);
        }

        private static ListPage GroupPage(DashboardContext context, string group)
        {
            ListPage page = new ListPage
            {
                Title = Strings.Get("DashLaunch.Group." + group),
                Subtitle = Strings.Get("DashLaunch.NextStart"),
                EmptyText = Strings.Get("DashLaunch.NoFile"),
            };
            page.Rows = () =>
            {
                DashLaunchConfig config = Config(context);
                List<ListRow> rows = new List<ListRow>();
                string path;
                LaunchIni ini;
                try
                {
                    path = config.ReadPath();
                    if (path == null)
                    {
                        return rows;
                    }
                    ini = config.Load(path);
                }
                catch (Exception e)
                {
                    rows.Add(new ListRow { Title = Strings.Get("DashLaunch.CantRead"), Subtitle = e.Message });
                    return rows;
                }
                foreach (DashLaunchOption option in DashLaunchConfig.Options.Where(o => o.Group == group))
                {
                    DashLaunchOption changing = option;
                    string value = DashLaunchConfig.ValueOf(ini, option);
                    rows.Add(new ListRow
                    {
                        Title = option.Key,
                        Subtitle = Strings.Get("DashLaunch.Opt." + option.Key.ToLowerInvariant()),
                        Detail = ValueShown(option, value),
                        // The built-in file is only shown: a drive's copy of it is what's changed.
                        Run = DashLaunchConfig.IsBuiltIn(path) ? (Action)(() => context.ShowStatus(Strings.Get("DashLaunch.ReadOnly")))
                            : () => Change(context, page, path, changing, value),
                    });
                }
                return rows;
            };
            return page;
        }

        private static string ValueShown(DashLaunchOption option, string value)
        {
            if (option.Kind == DashLaunchKind.Switch)
            {
                return Strings.Get(value == "true" ? "DashLaunch.On" : "DashLaunch.Off");
            }
            return string.IsNullOrEmpty(value) ? Strings.Get("DashLaunch.Nothing") : value;
        }

        private static void Change(DashboardContext context, ListPage page, string path, DashLaunchOption option, string value)
        {
            Action<string> set = chosen =>
            {
                if (Try(context, () => Config(context).Set(path, option, chosen)))
                {
                    context.ShowStatus(Strings.Format("DashLaunch.Saved", option.Key));
                }
                page.OnChanged();
            };
            switch (option.Kind)
            {
                case DashLaunchKind.Switch:
                    string next = value == "true" ? "false" : "true";
                    if (option.AskBefore == next)
                    {
                        Confirm(context, Strings.Format(next == "true" ? "DashLaunch.TurnOn" : "DashLaunch.TurnOff", option.Key),
                                Strings.Get("DashLaunch.Warn." + option.Key.ToLowerInvariant()), () => set(next));
                    }
                    else
                    {
                        set(next);
                    }
                    break;
                case DashLaunchKind.Number:
                case DashLaunchKind.Hex:
                    BasicSettings.Ask(context, option.Key, Strings.Get("DashLaunch.Opt." + option.Key.ToLowerInvariant()), value, typed =>
                    {
                        string number = DashLaunchConfig.NumberValue(option, typed);
                        if (number == null)
                        {
                            context.ShowStatus(Strings.Format("DashLaunch.BadNumber", typed));
                            return;
                        }
                        set(number);
                    });
                    break;
                default:
                    PickPath(context, option, value, set);
                    break;
            }
        }

        // A path option's choices: nothing, what the console has that fits, and typing one.
        private static void PickPath(DashboardContext context, DashLaunchOption option, string value, Action<string> set)
        {
            ChoiceMenu menu = new ChoiceMenu { Title = option.Key, Current = string.IsNullOrEmpty(value) ? NoneKey : value };
            menu.Items.Add(new ChoiceMenu.Item { Key = NoneKey, Name = Strings.Get("DashLaunch.Nothing"), Subtitle = Strings.Get("DashLaunch.Nothing." + option.Kind) });
            HashSet<string> listed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Action<string, string> add = (path, name) =>
            {
                if (path != null && listed.Add(path))
                {
                    menu.Items.Add(new ChoiceMenu.Item { Key = path, Name = name, Subtitle = path });
                }
            };
            if (option.Kind == DashLaunchKind.Program)
            {
                string home = AppFolder.Path(context.Ftp.Files);
                add(home != null ? DashLaunchConfig.ToDashLaunch(home + "/default.xex") : null, "Silverdash360");
                add(DashLaunchConfig.XboxDashboard, Strings.Get("DashLaunch.XboxDashboard"));
                foreach (TitleEntry title in context.Library.Titles.Where(t => t.Executables.Count > 0).OrderBy(t => t.Name, StringComparer.CurrentCultureIgnoreCase))
                {
                    add(DashLaunchConfig.ToDashLaunch(title.Executables[0].Path), title.Name);
                }
            }
            else if (option.Kind == DashLaunchKind.Plugin)
            {
                foreach (string plugin in PluginFiles(context))
                {
                    add(DashLaunchConfig.ToDashLaunch(plugin), plugin.Substring(plugin.LastIndexOf('/') + 1));
                }
            }
            // What it's set to, when that's none of the above.
            if (!string.IsNullOrEmpty(value))
            {
                add(value, value.Substring(value.LastIndexOf('\\') + 1));
            }
            menu.Items.Add(new ChoiceMenu.Item { Key = TypeKey, Name = Strings.Get("DashLaunch.TypePath"), Subtitle = Strings.Get("DashLaunch.TypePath.Detail") });
            menu.Pick = picked =>
            {
                if (picked == TypeKey)
                {
                    BasicSettings.Ask(context, option.Key, Strings.Get("DashLaunch.TypePath.Detail"), value, typed =>
                    {
                        if (!LaunchIni.ValidValue(typed))
                        {
                            context.ShowStatus(Strings.Get("DashLaunch.BadPath"));
                            return;
                        }
                        set(typed);
                    });
                    return null;
                }
                string chosen = picked == NoneKey ? "" : picked;
                if (chosen != (value ?? ""))
                {
                    set(chosen);
                }
                return null;
            };
            context.OpenChoice(menu);
        }

        /// <summary>The .xex files in the store's DashLaunch folder, a folder deep.</summary>
        public static List<string> PluginFiles(DashboardContext context)
        {
            List<string> found = new List<string>();
            XboxFileSystem files = context.Ftp.Files;
            try
            {
                foreach (FileEntry folder in files.List(PluginFolder).Where(e => e.IsDirectory))
                {
                    foreach (FileEntry file in files.List(PluginFolder + "/" + folder.Name))
                    {
                        if (!file.IsDirectory && file.Name.EndsWith(".xex", StringComparison.OrdinalIgnoreCase))
                        {
                            found.Add(PluginFolder + "/" + folder.Name + "/" + file.Name);
                        }
                    }
                }
            }
            catch (Exception)
            {
                // No such folder: nothing installed.
            }
            return found;
        }

        private static void Confirm(DashboardContext context, string title, string why, Action yes)
        {
            ChoiceMenu menu = new ChoiceMenu { Title = title, Current = "no" };
            menu.Items.Add(new ChoiceMenu.Item { Key = "no", Name = Strings.Get("SystemSettings.No") });
            menu.Items.Add(new ChoiceMenu.Item { Key = "yes", Name = Strings.Get("SystemSettings.Yes"), Subtitle = why });
            menu.Pick = picked =>
            {
                if (picked == "yes")
                {
                    yes();
                }
                return null;
            };
            context.OpenChoice(menu);
        }

        private static bool Try(DashboardContext context, Action write)
        {
            try
            {
                write();
                return true;
            }
            catch (Exception e)
            {
                Log.Write("DashLaunch: not written: {0}", e);
                context.ShowStatus(Strings.Format("DashLaunch.NotSaved", e.Message));
                return false;
            }
        }
    }
}
