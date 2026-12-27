// What the dashboard does around its home page, whatever the shell: the welcome screen on a new install, a display
// setting on trial asked about after a restart from System settings, and the update check and offer. A shell makes one
// and says when its home page is shown and left; the flows open pages through DashboardContext and find the settings
// section by id.
using System;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Pages;
using Silverdash360.Services;

namespace Silverdash360.Shells
{
    public sealed class ShellFlows
    {
        // A Release build looks for an update once a start, when the user has left the controller alone this long.
        private const int UpdateCheckQuietMs = 3000;

        // The section System settings goes back to.
        private const string SettingsSection = "settings";

        private readonly DashboardContext context;
        private readonly IDashboardShell shell;
        private bool shown;
        private bool updateChecked;
        private bool trialChecked;

        public ShellFlows(DashboardContext context, IDashboardShell shell)
        {
            this.context = context;
            this.shell = shell;
        }

        /// <summary>The home page is shown: offer what waits for it.</summary>
        public void HomeShown()
        {
            shown = true;
            Settings.Loaded += OnSettingsLoaded;
            OfferWelcome();
#if !SILVERDASH_PC
            CheckDisplayTrial();
#endif
            CheckForUpdate();
            if (context.Updates.Offered != null)
            {
                OfferUpdate();
            }
        }

        /// <summary>The home page was left.</summary>
        public void HomeHidden()
        {
            shown = false;
            Settings.Loaded -= OnSettingsLoaded;
        }

        private void CheckForUpdate()
        {
#if !DEBUG_SERVER
            // Not in a build with uncommitted changes, nor on a PC run for tests (--debug-server): an offer would stand
            // in their way.
#if SILVERDASH_PC
            if (updateChecked || BuildInfo.Changed || PcOptions.DebugServer)
#else
            if (updateChecked || BuildInfo.Changed)
#endif
            {
                return;
            }
            updateChecked = true;
            // Once the clock is right: with a wrong one the check fails, and there's no other this start.
            TimeSync.WhenReady(() => UiIdle.Run(() =>
            {
                context.Updates.Check(UpdateService.Current, false, delegate(UpdateService.Release release, string why)
                {
                    if (release != null)
                    {
                        context.Updates.Offered = release;
                        OfferUpdate();
                    }
                });
                return false;
            }, UpdateCheckQuietMs));
#endif
        }

        // Started again from System settings, Silverdash360 goes back to the page it was on, from the Settings section,
        // so B comes back the way it went. A display setting it was started again in is asked about at once, before
        // anything else: it's put back unless kept within seconds.
        private void CheckDisplayTrial()
        {
            if (trialChecked)
            {
                return;
            }
            trialChecked = true;
            bool pending = false;
            Background.Run(() =>
            {
                string page = ConsoleSettings.TakeReturn();
                ConsoleSettings.Trial trial = ConsoleSettings.PendingTrial();
                pending = trial != null;
                return page ?? (pending ? trial.Setting.Group : null);
            }, delegate(string page, Exception error)
            {
                if (error != null)
                {
                    Log.Write("A display setting on trial can't be read: {0}", error.Message);
                }
                else if (page != null)
                {
                    if (shell.CurrentSection != SettingsSection)
                    {
                        shell.ShowSection(SettingsSection);
                    }
                    SystemSettingsPage.ResumeAt(page, pending);
                    context.OpenSystemSettings();
                }
            });
        }

        private void OnSettingsLoaded(object sender, EventArgs e)
        {
            Background.OnUi(OfferWelcome);
        }

        // On a new install, or after an update that added basic settings, the welcome screen opens once the settings
        // are read; an update found meanwhile waits for it.
        private void OfferWelcome()
        {
            UiIdle.Run(() =>
            {
                if (shown && BasicSettings.WelcomeDue(context))
                {
                    context.OpenWelcome();
                }
                return false;
            }, UiIdle.QuietMs);
        }

        // Shows the update found once the user is quiet on the home page; on another page, it's shown when that's back.
        private void OfferUpdate()
        {
            UiIdle.Run(() =>
            {
                if (shown && context.Updates.Offered != null && !BasicSettings.WelcomeDue(context))
                {
                    context.OpenUpdate();
                }
                return false;
            }, UiIdle.QuietMs);
        }
    }
}
