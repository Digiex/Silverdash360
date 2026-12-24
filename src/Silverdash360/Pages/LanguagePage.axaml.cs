// The language page on Avalonia, from LanguagePage.xaml.cs: picks Silverdash360's language, the console's, as its own
// apps pick it, or one of the translations beside default.xex. Silverdash360 starts again in the language picked. Its
// layout, from LanguagePage.xaml, is LanguagePage.axaml.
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
    public sealed partial class LanguagePage : AppPage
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
        private bool restarting;

        public LanguagePage(DashboardContext context)
        {
            this.context = context;
            InitializeComponent();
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
            StatusText.Text = text;
            context.ShowStatus(text);
            Log.Write("Language picked: {0}; starting again", choice.Code ?? "the console's");
            new Thread(delegate()
            {
                Thread.Sleep(500);
                try
                {
                    SystemService.RestartDashboard();
                }
                catch (System.Exception e)
                {
                    // Nothing catches above a thread: left alone, it would end Silverdash360.
                    Log.Write("Silverdash360 couldn't start again: {0}", e);
                }
                // It returns only when it couldn't start again.
                Core.Background.OnUi(delegate
                {
                    restarting = false;
                    StatusText.Text = Strings.Get("Language.StartAgainYourself");
                });
            }) { IsBackground = true, Name = "Restart" }.Start();
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public LanguagePage()
        {
            InitializeComponent();
            currentText.Text = "English";
            DesignSamples.Rows(items, 0, Strings.Get("Language.SameAsConsole") + "|English", "Deutsch", "English", "Español", "Français", "Suomi", "日本語");
        }
    }
}
