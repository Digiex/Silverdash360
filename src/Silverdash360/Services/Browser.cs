using System;

namespace Silverdash360.Services
{
    /// <summary>
    /// Opens a web page in the user's own browser, where there is one: on a PC (PcBrowser). The console has none, and
    /// what offers a link there shows its address instead. What opens the page can be replaced, so that the tests see
    /// what would have opened.
    /// </summary>
    public static class Browser
    {
        /// <summary>Opens an address and says whether it could; null where there's no browser.</summary>
        public static Func<string, bool> Opener;

        /// <summary>Whether there's a browser to open pages in.</summary>
        public static bool CanOpen { get { return Opener != null; } }

        /// <summary>The page last asked for, for the tests.</summary>
        public static string LastOpened { get; private set; }

        /// <summary>Whether it's a web page's address: only http and https ones are opened, never a file or a program.</summary>
        public static bool IsWebAddress(string url)
        {
            return WebAddress(url) != null;
        }

        /// <summary>
        /// A web page's address as it was understood, or null when it isn't one. What's opened is this, never the
        /// text given: the two can differ, and what was checked is what Windows gets.
        /// </summary>
        public static Uri WebAddress(string url)
        {
            Uri uri;
            return !string.IsNullOrEmpty(url) && Uri.TryCreate(url, UriKind.Absolute, out uri) &&
                   (uri.Scheme == "https" || uri.Scheme == "http") && uri.Host.Length > 0 ? uri : null;
        }

        /// <summary>Opens a page; false when there's no browser, the address isn't a web page's or it didn't open.</summary>
        public static bool Open(string url)
        {
            Uri address = WebAddress(url);
            if (Opener == null || address == null)
            {
                return false;
            }
            url = address.AbsoluteUri;
            LastOpened = url;
            try
            {
                return Opener(url);
            }
            catch (Exception e)
            {
                Core.Log.Write("Couldn't open {0}: {1}", url, e.Message);
                return false;
            }
        }
    }
}
