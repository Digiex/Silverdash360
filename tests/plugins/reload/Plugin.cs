// A plugin in two versions with the same assembly name, for tests/pc_plugin_tests.py: what the second lists and shows
// differs from the first, so that a test can tell which one runs after the first was replaced while Silverdash ran.
using System.Collections.Generic;
using Avalonia.Controls;
using Silverdash360.Model;
using Silverdash360.Plugins;

[assembly: SilverdashPlugin("testreload", typeof(Silverdash360.Tests.ReloadPlugin), PluginHost.ApiVersion)]

namespace Silverdash360.Tests
{
    public sealed class ReloadPlugin : IPlugin, ITitleSource
    {
#if RELOAD_V2
        public const int Version = 2;
#else
        public const int Version = 1;
#endif

        private PluginHost host;

        public void Start(PluginHost host)
        {
            this.host = host;
            host.AddTitles(this);
            host.AddPage("page", args => PluginPageContent.Of(new TextBlock { Text = "The reload test plugin's page, version " + Version }));
            host.Log("started version {0}", Version);
        }

        public void Stop()
        {
            host.Log("stopped version {0}", Version);
        }

        public IEnumerable<PluginTitle> List()
        {
#if RELOAD_V2
            yield return new PluginTitle { Key = "two", Name = "Zz Reload Two", Kind = TitleKind.Game, Start = () => host.Navigate("page", null) };
            // On the shelf the test's plugin.json for this version declares.
            yield return new PluginTitle { Key = "three", Name = "Zz Reload Three", Kind = TitleKind.Game, Shelf = "reloadshelf", Start = () => host.Navigate("page", null) };
#else
            yield return new PluginTitle { Key = "one", Name = "Zz Reload One", Kind = TitleKind.Game, Start = () => host.Navigate("page", null) };
#endif
        }
    }
}
