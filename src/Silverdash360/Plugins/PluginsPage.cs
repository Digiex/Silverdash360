// Settings' pages about plugins (PLUGINS.md, "Settings"), as list pages: every plugin with its version and state, and
// a plugin's own page, with on or off first (from the next start) and the settings it declares after it.
using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Lists;
using Silverdash360.Modules;

namespace Silverdash360.Plugins
{
    public static class PluginsPage
    {
        /// <summary>Settings' entry for the plugins page; null when there are none.</summary>
        public static MenuEntry Entry(DashboardContext context)
        {
            IList<PluginInfo> all = PluginRegistry.All;
            if (all.Count == 0)
            {
                return null;
            }
            return new MenuEntry
            {
                Title = Strings.Get("Settings.Plugins"),
                Detail = Strings.Count("Settings.Plugins.Detail", all.Count(p => p.State == PluginState.Running)),
                Run = () => Open(context, "plugins", null),
            };
        }

        private static void Open(DashboardContext context, string page, string id)
        {
            Dictionary<string, string> query = new Dictionary<string, string>();
            if (id != null)
            {
                query["id"] = id;
            }
            context.Navigate(new Uri(PluginPage.AddressOf("", page, query), UriKind.Relative));
        }

        public static PluginPageContent List(DashboardContext context)
        {
            ListPage page = new ListPage
            {
                Title = Strings.Get("Settings.Plugins"),
                Subtitle = PluginRegistry.AllOff ? Strings.Get("Plugins.AllOff") : null,
                EmptyText = Strings.Get("Plugins.None"),
            };
            page.Rows = () => PluginRegistry.All.Select(p => new ListRow
            {
                Title = p.Name,
                Subtitle = string.Join("  ·  ", new[] { p.Version, p.Author }.Where(s => !string.IsNullOrEmpty(s))),
                Detail = StateText(p),
                Dimmed = p.State == PluginState.Off || p.State == PluginState.Failed,
                Run = () => Open(context, "settings", p.Id),
            }).ToList<ListRow>();
            EventHandler changed = delegate { page.OnChanged(); };
            PluginRegistry.StatesChanged += changed;
            return new PluginPageContent { List = page, Left = () => PluginRegistry.StatesChanged -= changed };
        }

        /// <summary>A plugin's state as its row says it: on, off, failed, or that a change waits for the next start.</summary>
        public static string StateText(PluginInfo info)
        {
            bool enabled = info.Enabled;
            switch (info.State)
            {
                case PluginState.Running:
                    return Strings.Get(enabled ? "Plugins.State.On" : "Plugins.State.OffNextStart");
                case PluginState.Off:
                    return Strings.Get(PluginRegistry.AllOff || !enabled ? "Plugins.State.Off" : "Plugins.State.OnNextStart");
                case PluginState.Failed:
                    return Strings.Get("Plugins.State.Failed");
                default:
                    return Strings.Get("Plugins.State.Starting");
            }
        }

        public static PluginPageContent Settings(DashboardContext context, string id)
        {
            PluginInfo info = PluginRegistry.Find(id);
            if (info == null)
            {
                return PluginPages.Resolve(context, new Dictionary<string, string> { { "page", "missing" } }, false);
            }
            ListPage page = new ListPage { Title = info.Name };
            page.Rows = () =>
            {
                // As it is now: where plugins are loaded while Silverdash runs, one turned on or off, or updated, is
                // taken off and read again.
                info = PluginRegistry.Find(id) ?? info;
                page.Title = info.Name;
                page.Subtitle = info.Error != null ? info.Error : info.Description;
                List<ListRow> rows = new List<ListRow>
                {
                    new ListRow
                    {
                        Title = Strings.Get("Plugins.On"),
                        Detail = Strings.Get(info.Enabled ? "Settings.On" : "Settings.Off"),
                        Subtitle = Strings.Get(PluginRegistry.HotReload ? "Plugins.On.DetailNow" : "Plugins.On.Detail"),
                        Run = () =>
                        {
                            PluginRegistry.SetEnabled(info, !info.Enabled);
                            page.OnChanged();
                        },
                    },
                };
                if (info.State == PluginState.Running)
                {
                    List<PluginSetting> settings;
                    lock (info.Host.PluginSettingsList)
                    {
                        settings = info.Host.PluginSettingsList.ToList();
                    }
                    rows.AddRange(settings.Select(s => SettingRow(context, info.Host, s, page)));
                    if (info.ListError != null)
                    {
                        rows.Add(new ListRow { Title = Strings.Get("Plugins.ListError"), Subtitle = info.ListError, Dimmed = true });
                    }
                }
                rows.Add(new ListRow
                {
                    Title = Strings.Get("Plugins.Version"),
                    Detail = info.Version,
                    Subtitle = info.Author,
                });
                return rows;
            };
            EventHandler changed = delegate { page.OnChanged(); };
            PluginRegistry.StatesChanged += changed;
            return new PluginPageContent { List = page, Left = () => PluginRegistry.StatesChanged -= changed };
        }

        private static ListRow SettingRow(DashboardContext context, PluginHost host, PluginSetting setting, ListPage page)
        {
            PluginSettings values = host.Settings;
            Action changed = () =>
            {
                page.OnChanged();
                if (setting.Changed != null)
                {
                    try
                    {
                        setting.Changed();
                    }
                    catch (Exception e)
                    {
                        host.Log("setting {0}: {1}", setting.Key, e.Message);
                    }
                }
            };
            switch (setting.Type)
            {
                case PluginSetting.Types.Switch:
                {
                    bool on = values.GetBool(setting.Key, setting.Default == "on");
                    return new ListRow
                    {
                        Title = setting.Title,
                        Subtitle = setting.Description,
                        Detail = Strings.Get(on ? "Settings.On" : "Settings.Off"),
                        Run = () =>
                        {
                            values.SetBool(setting.Key, !values.GetBool(setting.Key, setting.Default == "on"));
                            changed();
                        },
                    };
                }
                case PluginSetting.Types.Choice:
                {
                    IList<string> choices = setting.Values ?? new List<string>();
                    string value = values.Get(setting.Key, setting.Default);
                    int at = choices.IndexOf(value);
                    return new ListRow
                    {
                        Title = setting.Title,
                        Subtitle = setting.Description,
                        Detail = NameOf(setting, at, value),
                        Run = () =>
                        {
                            if (choices.Count == 0)
                            {
                                return;
                            }
                            string now = values.Get(setting.Key, setting.Default);
                            // Two choices step, as a switch does; more are a menu of them.
                            if (choices.Count <= 2)
                            {
                                values.Set(setting.Key, choices[(choices.IndexOf(now) + 1) % choices.Count]);
                                changed();
                                return;
                            }
                            context.OpenChoice(new ChoiceMenu
                            {
                                Title = setting.Title,
                                Items = choices.Select((c, i) => new ChoiceMenu.Item { Key = c, Name = NameOf(setting, i, c) }).ToList(),
                                Current = now,
                                Pick = picked =>
                                {
                                    if (picked != now)
                                    {
                                        values.Set(setting.Key, picked);
                                        changed();
                                    }
                                    return null;
                                },
                            });
                        },
                    };
                }
                case PluginSetting.Types.Text:
                {
                    string value = values.Get(setting.Key, setting.Default);
                    return new ListRow
                    {
                        Title = setting.Title,
                        Subtitle = string.IsNullOrEmpty(value) ? setting.Description : value,
                        Run = () => BasicSettings.Ask(context, setting.Title, setting.Description ?? "", values.Get(setting.Key, setting.Default), text =>
                        {
                            values.Set(setting.Key, text);
                            changed();
                        }),
                    };
                }
                default:
                    return new ListRow
                    {
                        Title = setting.Title,
                        Subtitle = setting.Description,
                        Run = () =>
                        {
                            Action run = host.Guard(setting.Run);
                            if (run != null)
                            {
                                run();
                            }
                            page.OnChanged();
                        },
                    };
            }
        }

        private static string NameOf(PluginSetting setting, int at, string value)
        {
            if (at >= 0 && setting.Names != null && at < setting.Names.Count)
            {
                return setting.Names[at];
            }
            return value;
        }
    }
}
