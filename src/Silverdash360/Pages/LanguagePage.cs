// The language page on Avalonia, from LanguagePage.xaml and LanguagePage.xaml.cs: picks Silverdash360's language, the
// console's, as its own apps pick it, or one of the translations beside default.xex. Silverdash360 starts again in the
// language picked.
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Services;

namespace Silverdash360.Pages
{
    public sealed class LanguagePage : AppPage
    {
        public const string Address = "/Pages/LanguagePage.xaml";

        private sealed class Choice
        {
            /// <summary>A language's code; null to follow the console.</summary>
            public string Code;
            public string Title;
            public string Subtitle;
        }

        private readonly DashboardContext context;
        private readonly TextBlock currentText = new Adk360.Controls.TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };
        private readonly TileGrid items = PageChrome.List(72, 8);
        private readonly PageChrome chrome = new PageChrome("Auto,*", null, "Language.Legend");
        private bool restarting;

        public LanguagePage(DashboardContext context)
        {
            this.context = context;
            chrome.Add(new StackPanel { Margin = new Thickness(0, 0, 0, 18), Children = { PageChrome.Heading("Language.Header"), currentText } }, 0);
            chrome.Add(items, 1);
            Content = chrome.Root;
            items.TileTemplate = new RowTemplate(o => Row((Choice)o)) { IconSize = 0 };
            items.ItemInvoked += delegate(object sender, ItemEventArgs e) { Pick((Choice)e.Item); };
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            Show();
            FocusHelper.Focus(items);
        }

        private void Show()
        {
            currentText.Text = Languages.NameOf(Strings.Language);
            string console = Languages.ForConsole();
            List<Choice> choices = new List<Choice>
            {
                new Choice
                {
                    Code = null,
                    Title = Strings.Get("Language.SameAsConsole"),
                    Subtitle = Languages.NameOf(console),
                },
            };
            choices.AddRange(Languages.Available().Select(l => new Choice
            {
                Code = l.Code,
                Title = l.Name,
                Subtitle = l.Code == Strings.BaseLanguage ? null : l.Code,
            }));
            items.Items = choices.Cast<object>().ToList();
            Choice current = choices.FirstOrDefault(c => c.Code == Languages.Picked) ?? choices[0];
            items.SelectedIndex = choices.IndexOf(current);
        }

        private RowData Row(Choice choice)
        {
            bool picked = choice.Code == Languages.Picked;
            return new RowData
            {
                Title = choice.Title,
                Subtitle = choice.Subtitle,
                Detail = picked ? Strings.Get("Language.Picked") : null,
            };
        }

        private void Pick(Choice choice)
        {
            if (restarting)
            {
                return;
            }
            if (!Languages.Pick(choice.Code))
            {
                Frame?.GoBack();
                return;
            }
            // Starts again in the language, as the display settings do.
            restarting = true;
            string text = Strings.Get("Language.Restarting");
            chrome.Status.Text = text;
            context.ShowStatus(text);
            Log.Write("Language picked: {0}; starting again", choice.Code ?? "the console's");
            new Thread(delegate()
            {
                Thread.Sleep(500);
                SystemService.RestartDashboard();
                // It returns only when it couldn't start again.
                Core.Background.OnUi(delegate
                {
                    restarting = false;
                    chrome.Status.Text = Strings.Get("Language.StartAgainYourself");
                });
            }) { IsBackground = true, Name = "Restart" }.Start();
        }
    }
}
