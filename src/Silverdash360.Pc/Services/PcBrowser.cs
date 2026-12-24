using System.Diagnostics;
using Silverdash360.Core;

namespace Silverdash360.Services
{
    /// <summary>The PC's browser for Browser: a web address given to Windows opens in the browser the user has set.</summary>
    public static class PcBrowser
    {
        /// <summary>Makes links open on this PC; with --dry-run they're only logged.</summary>
        public static void Use()
        {
            Browser.Opener = Open;
        }

        private static bool Open(string url)
        {
            Log.Write("Opening {0} in the browser{1}", url, PcOptions.DryRun ? " (dry run: not opened)" : "");
            if (!PcOptions.DryRun)
            {
                // Browser.Open lets only http and https addresses through, and gives the address as it understood it,
                // so Windows starts a browser and nothing else.
                using (Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }))
                {
                }
            }
            return true;
        }
    }
}
