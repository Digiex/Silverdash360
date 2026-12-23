// A shell that works, with one page and nothing on it, in two versions that differ in their sections: for
// tests/pc_plugin_tests.py, which picks it, replaces its file and takes it away while Silverdash runs.
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia.Controls;
using Silverdash360.Modules;
using Silverdash360.Shells;

[assembly: DashboardShell("testhotshell", typeof(Silverdash360.Tests.HotShell), ShellRegistry.ApiVersion)]

namespace Silverdash360.Tests
{
    public sealed class HotShell : IDashboardShell
    {
        private const string Home = "/Tests/HotShell";
#if RELOAD_V2
        private static readonly string[] Sections = { "one", "two" };
#else
        private static readonly string[] Sections = { "one" };
#endif

        private AppFrame frame;

        public HotShell(DashboardContext context)
        {
        }

        public string Id => "testhotshell";
        public string HomeAddress => Home;
        public bool IsHomeShown => frame != null && frame.Page != null && frame.Page.Address == Home;
        public IList<string> SectionIds => Sections;
        public string CurrentSection => IsHomeShown ? Sections[0] : null;
        public bool IsBuilding => false;
        public string StatusText => null;

        public void Register(AppFrame frame)
        {
            this.frame = frame;
            frame.Register(Home, () => new AppPage { Content = new TextBlock { Text = "The test shell, " + Sections.Length + " sections" } });
        }

        public void Refresh()
        {
        }

        public string SectionHeader(string id) => Sections.Contains(id) ? id : null;
        public bool ShowSection(string id) => Sections.Contains(id);

        public bool TryGetPart(string name, out Control part)
        {
            part = null;
            return false;
        }
    }
}
