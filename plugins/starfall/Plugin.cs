// The Starfall plugin (PLUGINS.md, "Games and apps"): one game among the console's in Games, played on a page the
// plugin draws; its page has an action that has the game play itself, and a setting to always open that way.
using System.Collections.Generic;
using System.IO;
using Silverdash360.Lists;
using Silverdash360.Model;
using Silverdash360.Plugins;

[assembly: SilverdashPlugin("starfall", typeof(StarfallPlugin.Plugin), PluginHost.ApiVersion)]

namespace StarfallPlugin;

public sealed class Plugin : IPlugin
{
    const string DemoSetting = "demo";

    public void Start(PluginHost host)
    {
        MainView.BestFile = Path.GetFullPath(Path.Combine(host.Folder, "best.txt"));
        host.AddSetting(PluginSetting.Switch(DemoSetting, host.Text("Demo", "Plays itself"), false));
        host.AddPage("play", args => PluginPageContent.Of(new MainView(args.Arg("demo") == "1" || host.Settings.GetBool(DemoSetting, false))));
        host.AddTitles(new Titles(host));
    }

    public void Stop()
    {
    }

    sealed class Titles : ITitleSource
    {
        readonly PluginHost host;

        public Titles(PluginHost host) => this.host = host;

        public IEnumerable<PluginTitle> List()
        {
            yield return new PluginTitle
            {
                Key = "starfall",
                Name = host.Name,
                Kind = TitleKind.Game,
                Collection = host.Text("Collection", "ADK samples"),
                Publisher = "Digiex",
                Description = host.Text("Description", "Catch the falling stars and dodge the rocks. Every fifth star in a row raises the multiplier; a star missed resets it. The left stick or the D-pad steers, A starts, Start pauses."),
                Icon = () => Asset("icon.png"),
                Start = () => host.Navigate("play", null),
                Actions = new List<MenuEntry>
                {
                    new MenuEntry
                    {
                        Title = host.Text("WatchDemo", "Watch it play itself"),
                        Run = () => host.Navigate("play", new Dictionary<string, string> { { "demo", "1" } }),
                    },
                },
            };
        }

        byte[] Asset(string name)
        {
            string path = Path.Combine(host.Folder, "Assets", name);
            return File.Exists(path) ? File.ReadAllBytes(path) : null;
        }
    }
}
