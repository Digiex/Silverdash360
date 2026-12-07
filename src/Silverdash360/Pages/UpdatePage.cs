// The update page on Avalonia, from UpdatePage.xaml and UpdatePage.xaml.cs: offers the update a check found: update now,
// later (B too), or skip this version, which isn't offered again. Updating downloads and installs it here and starts
// the new version; B waits meanwhile.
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
    public sealed class UpdatePage : AppPage
    {
        public const string Address = "/Pages/UpdatePage.xaml";

        // Lines of the release notes shown; the rest are counted.
        private const int NotesLines = 12;

        private sealed class Choice
        {
            public string Title;
            public string Detail;
            public Action Run;
        }

        private readonly DashboardContext context;
        private readonly TextBlock nameText = new Adk360.Controls.TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };
        private readonly TextBlock currentText = new Adk360.Controls.TextLabel { FontSize = 20, Foreground = Silverdash360.Controls.Theme.SubText, Margin = new Thickness(0, 6, 0, 0) };
        private readonly TextBlock notesText = new Adk360.Controls.TextLabel { FontSize = 18, Foreground = Silverdash360.Controls.Theme.SubText, TextWrapping = TextWrapping.Wrap };
        private readonly TileGrid actions = PageChrome.List(72, 8);
        private readonly PageChrome chrome = new PageChrome("Auto,*,Auto", null, "Update.Legend");
        private UpdateService.Release release;
        private bool installing;

        public UpdatePage(DashboardContext context)
        {
            this.context = context;
            chrome.Add(new StackPanel { Margin = new Thickness(0, 0, 0, 18), Children = { PageChrome.Heading("Update.Heading"), nameText, currentText } }, 0);
            chrome.Add(notesText, 1);
            actions.Height = 236;
            actions.Margin = new Thickness(0, 16, 0, 0);
            chrome.Add(actions, 2);
            chrome.Status.Margin = new Thickness(0, 0, 280, 0);
            Content = chrome.Root;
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
            notesText.Text = Notes(release.Notes);
            actions.Items = new List<object>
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
            chrome.Legend.Text = "";
            Updates.Install(release,
                            text => chrome.Status.Text = text,
                            problem =>
                            {
                                installing = false;
                                chrome.Legend.Text = Strings.Get("Update.Legend");
                                chrome.Status.Text = problem;
                            });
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
    }
}
