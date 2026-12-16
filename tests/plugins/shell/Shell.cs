// A shell that throws as it's made: Silverdash starts with the hub instead.
using System;
using System.Collections.Generic;
using Adk360.Controls;
using Avalonia.Controls;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Shells;

[assembly: DashboardShell("testshell", typeof(Silverdash360.Tests.ThrowingShell), ShellRegistry.ApiVersion)]

namespace Silverdash360.Tests
{
    public sealed class ThrowingShell : IDashboardShell
    {
        public ThrowingShell(DashboardContext context)
        {
            throw new InvalidOperationException("thrown by the test shell");
        }

        public string Id => "testshell";
        public string HomeAddress => "/";
        public bool IsHomeShown => false;
        public IList<string> SectionIds => Array.Empty<string>();
        public string CurrentSection => null;
        public bool IsBuilding => false;
        public string StatusText => null;
        public void Register(AppFrame frame) { }
        public void Refresh() { }
        public string SectionHeader(string id) => null;
        public bool ShowSection(string id) => false;

        public bool TryGetPart(string name, out Control part)
        {
            part = null;
            return false;
        }
    }
}
