// The update page on Avalonia, from UpdatePage.xaml.cs: offers the update a check found: update now, later (B too), or
// skip this version, which isn't offered again. Updating downloads and installs it here and starts the new version; B
// waits meanwhile. Its layout, from UpdatePage.xaml, is UpdatePage.axaml.
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Services;

namespace Silverdash360.Pages
{
    public sealed partial class UpdatePage : AppPage
    {
        public const string Address = "/Pages/UpdatePage.xaml";

        // Lines of the release notes shown; the rest are counted.
        private const int NotesLines = 12;

        private sealed class Choice
        {
            public string Id;
            public string Title;
            public string Detail;
            public Action Run;
        }

        private readonly DashboardContext context;
        private UpdateService.Release release;
        private bool installing;

        public UpdatePage(DashboardContext context)
        {
            this.context = context;
            InitializeComponent();
            actions.TileTemplate = new RowTemplate(o => new RowData { Title = ((Choice)o).Title, Subtitle = ((Choice)o).Detail })
            {
                IconSize = 0,
            };
            actions.ItemInvoked += delegate(object sender, ItemEventArgs e)
            {
                if (!installing)
                {
                    ((Choice)e.Item).Run();
                }
            };
            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) =>
            {
                // No going back from an install half done.
                if (installing && e.Button == GamePadButton.B)
                {
                    e.Handled = true;
                }
            });
        }

        private UpdateService Updates { get { return context.Updates; } }

        /// <summary>What the code knows the choice that opens the release's page by.</summary>
        public const string ReadMoreId = "readmore";

        /// <summary>Does the choice with an id, as A on it does; false when it isn't shown.</summary>
        public bool RunChoice(string id)
        {
            Choice choice = (actions.Items ?? new List<object>()).Cast<Choice>().FirstOrDefault(c => c.Id == id);
            if (choice == null || installing)
            {
                return false;
            }
            choice.Run();
            return true;
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            release = Updates.Offered;
            if (release == null)
            {
                nameText.Text = Strings.Get("Update.NoUpdate");
                actions.Items = null;
                return;
            }
            nameText.Text = Strings.Format("Update.IsOut", release.Name);
            currentText.Text = Strings.Format("Update.YouHave", BuildInfo.Version);
            certificateText.IsVisible = release.CertificateUnchecked;
            notesText.Text = Notes(release.Notes);
            List<object> choices = new List<object>
            {
                new Choice { Title = Strings.Get("Update.Now"), Detail = Strings.Get("Update.Now.Detail"), Run = Update },
                new Choice { Title = Strings.Get("Update.Later"), Detail = Strings.Get("Update.Later.Detail"), Run = Later },
                new Choice
                {
                    Title = Strings.Get("Update.Skip"),
                    Detail = Strings.Format("Update.Skip.Detail", release.Version),
                    Run = Skip,
                },
            };
            // Where there's a browser (a PC): the release's own page, with the notes as the web shows them.
            if (Browser.CanOpen && release.Page != null)
            {
                string page = release.Page;
                choices.Insert(1, new Choice
                {
                    Id = ReadMoreId,
                    Title = Strings.Get("Update.ReadMore"),
                    Detail = Strings.Get("Update.ReadMore.Detail"),
                    Run = () => { StatusText.Text = Strings.Get(Browser.Open(page) ? "Link.Opened" : "Link.Failed"); },
                });
            }
            actions.Items = choices;
            FocusHelper.Focus(actions);
        }

        protected override void OnNavigatedFrom()
        {
            // Leaving it unanswered is later.
            if (!installing)
            {
                Updates.Offered = null;
            }
        }

        private void Update()
        {
            installing = true;
            Legend.Text = "";
            StatusText.Text = "";
            // The choices go: there's nothing to choose while it installs, and no going back.
            actions.IsVisible = false;
            progressPanel.IsVisible = true;
            Updates.Install(release, ShowProgress,
                            problem =>
                            {
                                installing = false;
                                progressPanel.IsVisible = false;
                                if (Updates.Installed)
                                {
                                    // It's in place and only wasn't started: nothing is left to choose, and B goes back.
                                    Updates.Offered = null;
                                    StatusText.Text = problem;
                                    return;
                                }
                                actions.IsVisible = true;
                                // The download may have found out.
                                certificateText.IsVisible = release.CertificateUnchecked;
                                FocusHelper.Focus(actions);
                                Legend.Text = Strings.Get("Update.Legend");
                                StatusText.Text = problem;
                            });
        }

        // What the update is doing, and how far it's got (0 to 1; below 0 leaves the bar as it is).
        private void ShowProgress(string text, double fraction)
        {
            progressText.Text = text;
            if (fraction >= 0)
            {
                progressFill.Width = Math.Round(Math.Min(1, fraction) * progressTrack.Bounds.Width);
            }
        }

        private void Later()
        {
            Updates.Offered = null;
            Frame?.GoBack();
        }

        private void Skip()
        {
            Updates.Skip(release);
            Updates.Offered = null;
            Frame?.GoBack();
        }

        // The notes as plain text: headings and list marks of the Markdown
        // tools/Release.ps1 writes made plain, cut to a screen.
        private static string Notes(string markdown)
        {
            List<string> lines = new List<string>();
            foreach (string raw in markdown.Replace("\r", "").Split('\n'))
            {
                string line = raw.Trim();
                if (line.StartsWith("#"))
                {
                    line = line.TrimStart('#').Trim();
                }
                else if (line.StartsWith("- "))
                {
                    line = "• " + line.Substring(2);
                }
                if (line.Length > 0)
                {
                    lines.Add(line);
                }
            }
            if (lines.Count > NotesLines)
            {
                int more = lines.Count - NotesLines + 1;
                lines = lines.Take(NotesLines - 1).ToList();
                lines.Add(Strings.Count("Update.NotesMore", more));
            }
            return string.Join("\n", lines.ToArray());
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public UpdatePage()
        {
            InitializeComponent();
            nameText.Text = Strings.Format("Update.IsOut", "Silverdash360 1.1.0");
            currentText.Text = Strings.Format("Update.YouHave", "1.0.0");
            notesText.Text = "What's new: a sample of the release's notes, as GitHub has them, shortened to fit.";
            DesignSamples.Rows(actions, 0, Strings.Get("Update.Now") + "|" + Strings.Get("Update.Now.Detail"),
                               Strings.Get("Update.Later") + "|" + Strings.Get("Update.Later.Detail"),
                               Strings.Get("Update.Skip") + "|" + Strings.Format("Update.Skip.Detail", "1.1.0"));
        }
    }
}
