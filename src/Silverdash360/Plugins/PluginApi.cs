// What a plugin is built against (PLUGINS.md): the attribute that marks its assembly, IPlugin, and what it hands
// Silverdash through its PluginHost: titles, media sources, settings, pages and recent items. A plugin takes nothing
// else of the app's but TitleEntry, MenuEntry, IMediaSource and MediaEntry, which the shells share too, and the ADK's
// controls for its pages. PluginHost.ApiVersion covers that and nothing more.
using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Media;
using Silverdash360.Lists;
using Silverdash360.Model;
using Silverdash360.Services.Media;

namespace Silverdash360.Plugins
{
    /// <summary>
    /// Marks a plugin's assembly: its id (as in plugin.json), the IPlugin type, made with no arguments, and the
    /// PluginHost.ApiVersion it was built against. One per assembly.
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly)]
    public sealed class SilverdashPluginAttribute : Attribute
    {
        public SilverdashPluginAttribute(string id, Type plugin, int apiVersion)
        {
            Id = id;
            Plugin = plugin;
            ApiVersion = apiVersion;
        }

        public string Id { get; }
        public Type Plugin { get; }
        public int ApiVersion { get; }
    }

    public interface IPlugin
    {
        /// <summary>
        /// On a worker thread, once the shell's home is shown: register what the plugin adds through the host. Slow
        /// work (a scan, a fetch) belongs in what's registered, which Silverdash calls when it needs it.
        /// </summary>
        void Start(PluginHost host);

        /// <summary>Silverdash is about to start a title, or to start again: stop threads and write what's kept.</summary>
        void Stop();
    }

    /// <summary>Games and apps a plugin has, listed among the console's.</summary>
    public interface ITitleSource
    {
        /// <summary>Every title the plugin has, on a worker thread; it may take seconds.</summary>
        IEnumerable<PluginTitle> List();
    }

    /// <summary>A game or app of a plugin's. Silverdash makes a TitleEntry of it, whose key is "&lt;id&gt;:&lt;Key&gt;".</summary>
    public sealed class PluginTitle
    {
        /// <summary>Unique within the plugin, and the same from one run to the next (the recent list keeps it).</summary>
        public string Key;
        public string Name;
        /// <summary>Game or App: the shelf it joins, unless Shelf names one of the plugin's own.</summary>
        public TitleKind Kind = TitleKind.Game;
        /// <summary>A shelf the plugin's plugin.json declares, by id; null for the games or apps shelf.</summary>
        public string Shelf;
        /// <summary>Such as "Mega Drive": its source line, and a choice in its shelf's filter.</summary>
        public string Collection;
        public string Publisher;
        public string Description;
        /// <summary>Its icon, square; asked when it's shown, on a worker thread. Null for none.</summary>
        public Func<byte[]> Icon;
        /// <summary>Its box front; null for none.</summary>
        public Func<byte[]> BoxArt;
        /// <summary>A picture behind its page; null for none.</summary>
        public Func<byte[]> Backdrop;
        /// <summary>What A on it does: host.Launch for an executable, host.Navigate for a page. On the UI thread.</summary>
        public Action Start;
        /// <summary>More on its page, after Play; null for none.</summary>
        public IList<MenuEntry> Actions;
        /// <summary>A title ID the recent list takes as this title when it's played, such as an emulator's; 0 for none.</summary>
        public uint PlayedAs;
    }

    /// <summary>A setting on the plugin's page in settings, drawn by the shell; its value in the plugin's settings.</summary>
    public sealed class PluginSetting
    {
        public enum Types
        {
            Switch,
            Choice,
            Text,
            Action,
        }

        public Types Type;
        public string Key;
        public string Title;
        public string Description;
        /// <summary>A switch's value when it isn't set; a choice's or text's.</summary>
        public string Default;
        /// <summary>A choice's values, as stored, and their names (Names may be null to show the values).</summary>
        public IList<string> Values;
        public IList<string> Names;
        /// <summary>An action's: what A does, on the UI thread.</summary>
        public Action Run;
        /// <summary>Called on the UI thread once the value changed; null for nothing.</summary>
        public Action Changed;

        public static PluginSetting Switch(string key, string title, bool on)
        {
            return new PluginSetting { Type = Types.Switch, Key = key, Title = title, Default = on ? "on" : "off" };
        }

        public static PluginSetting Choice(string key, string title, IList<string> values, IList<string> names)
        {
            return new PluginSetting
            {
                Type = Types.Choice, Key = key, Title = title, Values = values, Names = names,
                Default = values.Count > 0 ? values[0] : "",
            };
        }

        public static PluginSetting Text(string key, string title, string description)
        {
            return new PluginSetting { Type = Types.Text, Key = key, Title = title, Description = description, Default = "" };
        }

        public static PluginSetting Action(string title, Action run)
        {
            return new PluginSetting { Type = Types.Action, Title = title, Run = run };
        }
    }

    /// <summary>A row of a list page.</summary>
    public sealed class ListRow
    {
        public string Title;
        public string Subtitle;
        /// <summary>Text at the right; null for none.</summary>
        public string Detail;
        /// <summary>Its icon; asked when it's shown, on a worker thread. Null for none.</summary>
        public Func<byte[]> Art;
        /// <summary>What A does, on the UI thread; null for a row that only says something.</summary>
        public Action Run;
        public bool Dimmed;
    }

    /// <summary>
    /// A page of rows, each shell drawing it in its own look: a heading, a line under it, the rows, and the controller's
    /// legend. Rows is asked again when Changed is raised.
    /// </summary>
    public sealed class ListPage
    {
        public string Title;
        public string Subtitle;
        public Func<IList<ListRow>> Rows;
        /// <summary>What the buttons do, such as "A Select  B Back"; null for Silverdash's.</summary>
        public string Legend;
        /// <summary>What the page says while there are no rows.</summary>
        public string EmptyText;

        /// <summary>The rows changed: raise it on the UI thread.</summary>
        public event EventHandler Changed;

        public void OnChanged()
        {
            if (Changed != null)
            {
                Changed(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>What a page is opened with: its name and the query given to Navigate.</summary>
    public sealed class PageArgs
    {
        public string Name;
        public IReadOnlyDictionary<string, string> Query;
        /// <summary>Whether it's shown again by going back to it.</summary>
        public bool Back;

        public string Arg(string name)
        {
            string value;
            return Query != null && Query.TryGetValue(name, out value) ? value : null;
        }
    }

    /// <summary>A page of a plugin's: a list page the shell draws, or a control the plugin draws (filling the screen).</summary>
    public sealed class PluginPageContent
    {
        public ListPage List;
        public Control View;
        /// <summary>The page is left: stop what runs for it. Null for nothing.</summary>
        public Action Left;

        public static PluginPageContent Of(ListPage list)
        {
            return new PluginPageContent { List = list };
        }

        public static PluginPageContent Of(Control view)
        {
            return new PluginPageContent { View = view };
        }
    }

    /// <summary>Optional, on an IMediaSource: a picture for an entry, on a worker thread; null for none.</summary>
    public interface IMediaSourceArt
    {
        byte[] Art(MediaEntry entry);
    }

    /// <summary>Optional, on an IMediaSource: its line in media (signed in as..., not signed in), and whether it opens.</summary>
    public interface IMediaSourceState
    {
        string Detail { get; }
        bool CanOpen { get; }
        /// <summary>What A does when it can't be opened, such as the plugin's sign-in page; null for nothing.</summary>
        Action Open { get; }
    }

    /// <summary>Optional, on an IMediaSource: one of the plugin's pages, opened in place of Silverdash's media page.</summary>
    public interface IMediaSourcePage
    {
        string PageName { get; }
    }
}
