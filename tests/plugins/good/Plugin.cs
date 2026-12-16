// A plugin that does each thing once, for tests/suites/plugins.py: a game, an app, a setting and a page.
using System.Collections.Generic;
using Avalonia.Controls;
using Silverdash360.Model;
using Silverdash360.Plugins;

[assembly: SilverdashPlugin("testgood", typeof(Silverdash360.Tests.GoodPlugin), PluginHost.ApiVersion)]

namespace Silverdash360.Tests
{
    public sealed class GoodPlugin : IPlugin, ITitleSource
    {
        private PluginHost host;

        public void Start(PluginHost host)
        {
            this.host = host;
            host.AddTitles(this);
            host.AddSetting(PluginSetting.Switch("switch", "A switch", true));
            host.AddPage("page", args => PluginPageContent.Of(new TextBlock { Text = "The test plugin's page" }));
        }

        public void Stop()
        {
        }

        public IEnumerable<PluginTitle> List()
        {
            yield return new PluginTitle { Key = "game", Name = "Zz Test Game", Kind = TitleKind.Game, Start = () => host.Navigate("page", null) };
            yield return new PluginTitle { Key = "app", Name = "Zz Test App", Kind = TitleKind.App, Start = () => host.Navigate("page", null) };
        }
    }
}
