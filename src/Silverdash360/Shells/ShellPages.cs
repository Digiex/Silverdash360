// A shell's own pages in place of Silverdash's: a shell that is also an IShellPages is asked, for each of the pages
// Silverdash has (a title, settings, files, the player and the rest, by their addresses), for a page of its own; where
// it has none, Silverdash's page is used. A shell's page gets what Silverdash's would: the DashboardContext the shell
// was made with, and the address's query (NavigationArgs.Query), so it can open where Silverdash's opens. It is the
// shell's own beyond that, its look and its logic.
//
// A shell's page that fails to be made gives Silverdash's, and the failure is logged.
using System;
using Adk360.Controls;
using Silverdash360.Core;

namespace Silverdash360.Shells
{
    public interface IShellPages
    {
        /// <summary>
        /// The shell's own page for one of Silverdash's addresses (such as TitlePage.Address), made afresh each time
        /// it's called; null where Silverdash's page is to be used.
        /// </summary>
        Func<AppPage> PageFor(string address);
    }

    public static class ShellPages
    {
        /// <summary>Puts a page in the frame at its address: the shell's own when it has one, else Silverdash's.</summary>
        public static void Register(AppFrame frame, IDashboardShell shell, string address, Func<AppPage> builtIn)
        {
            Func<AppPage> own = null;
            IShellPages pages = shell as IShellPages;
            if (pages != null)
            {
                try
                {
                    own = pages.PageFor(address);
                }
                catch (Exception e)
                {
                    Log.Write("Shell: {0} failed to give a page for {1}, Silverdash's instead: {2}", shell.Id, address, e);
                }
            }
            if (own == null)
            {
                frame.Register(address, builtIn);
                return;
            }
            string id = shell.Id;
            frame.Register(address, () =>
            {
                try
                {
                    AppPage page = own();
                    if (page != null)
                    {
                        return page;
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Shell: {0}'s page for {1} failed, Silverdash's instead: {2}", id, address, e);
                }
                return builtIn();
            });
        }
    }
}
