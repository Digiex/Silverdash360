// A plugin whose Start throws: it's listed as failed, and nothing else is the worse for it.
using System;
using Silverdash360.Plugins;

[assembly: SilverdashPlugin("testthrows", typeof(Silverdash360.Tests.ThrowingPlugin), PluginHost.ApiVersion)]

namespace Silverdash360.Tests
{
    public sealed class ThrowingPlugin : IPlugin
    {
        public void Start(PluginHost host)
        {
            throw new InvalidOperationException("thrown by the test plugin");
        }

        public void Stop()
        {
        }
    }
}
