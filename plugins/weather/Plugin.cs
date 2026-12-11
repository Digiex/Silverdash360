// The Weather plugin (PLUGINS.md, "An app built as pages"): one app in Apps whose A opens its page, the weather view
// the plugin draws itself; a setting for the city it opens on, and an entry in settings' own list saying it.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Silverdash360.Lists;
using Silverdash360.Model;
using Silverdash360.Plugins;

[assembly: SilverdashPlugin("weather", typeof(WeatherPlugin.Plugin), PluginHost.ApiVersion)]

namespace WeatherPlugin;

public sealed class Plugin : IPlugin
{
    const string FirstCity = "first";

    public void Start(PluginHost host)
    {
        host.AddTitles(new Titles(host));
        host.AddPage("main", args => PluginPageContent.Of(new MainView(First(host))));
        List<string> names = MainView.Cities.Select(c => c.Name).ToList();
        host.AddSetting(PluginSetting.Choice(FirstCity, host.Text("FirstCity", "First city"), names, null));
        host.AddMainSetting(() => new MenuEntry
        {
            Title = host.Name,
            Detail = host.Text("OpensOn", "Opens on {0}").Replace("{0}", names[First(host)]),
            Run = () => host.Navigate("main", null),
        });
    }

    public void Stop()
    {
    }

    static int First(PluginHost host)
    {
        string name = host.Settings.Get(FirstCity, null);
        int at = Array.FindIndex(MainView.Cities, c => c.Name == name);
        return at < 0 ? 0 : at;
    }

    sealed class Titles : ITitleSource
    {
        readonly PluginHost host;

        public Titles(PluginHost host) => this.host = host;

        public IEnumerable<PluginTitle> List()
        {
            yield return new PluginTitle
            {
                Key = "weather",
                Name = host.Name,
                Kind = TitleKind.App,
                Publisher = "open-meteo.com",
                Description = host.Text("Description", "The weather now, the next hours and the week in cities around the world. LB and RB go through the cities, A fetches again, Y finds another."),
                Icon = () => Asset("icon.png"),
                Start = () => host.Navigate("main", null),
            };
        }

        byte[] Asset(string name)
        {
            string path = System.IO.Path.Combine(host.Folder, "Assets", name);
            return System.IO.File.Exists(path) ? System.IO.File.ReadAllBytes(path) : null;
        }
    }
}

/// <summary>An icon's name (Sky.Icon) to its drawing in Icons.axaml, which the view's resources merge.</summary>
public sealed class IconConverter : IValueConverter
{
    public static readonly IconConverter Instance = new();

    /// <summary>The view whose resources have the icons.</summary>
    public static Control Owner;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is string name && Owner != null && Owner.TryFindResource("Icon." + name, out object icon) ? icon : null;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
