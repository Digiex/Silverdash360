using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Navigation;
using Microsoft.Xbox.Controls;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Services;

namespace Silverdash360.Pages
{
    /// <summary>
    /// Picks Silverdash360's language: the console's, as its own apps pick
    /// it, or one of the translations beside default.xex. Silverdash360
    /// starts again in the language picked.
    /// </summary>
    public partial class LanguagePage : XboxApplicationPage
    {
        private sealed class Choice
        {
            /// <summary>A language's code; null to follow the console.</summary>
            public string Code;
            public string Title;
            public string Subtitle;
        }

        private bool restarting;

        public LanguagePage()
        {
            InitializeComponent();
            Motion.UsePageTransitions(this);
            Items.Direction = ScrollDirection.Vertical;
            Items.Lines = 1;
            Items.TileWidth = 0;
            Items.TileHeight = 72;
            Items.Spacing = 8;
            Items.TileTemplate = new RowTemplate(o => Row((Choice)o)) { IconSize = 0 };
            Items.ItemInvoked += delegate(object sender, ItemEventArgs e) { Pick((Choice)e.Item); };
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            Show();
            FocusHelper.Focus(Items);
        }

        private void Show()
        {
            CurrentText.Text = Languages.NameOf(Strings.Language);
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
            Items.Items = choices.Cast<object>().ToList();
            Choice current = choices.FirstOrDefault(c => c.Code == Languages.Picked) ?? choices[0];
            Items.SelectedIndex = choices.IndexOf(current);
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
                if (NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }
                return;
            }
            // Starts again in the language, as the display settings do.
            restarting = true;
            string text = Strings.Get("Language.Restarting");
            StatusText.Text = text;
            App.Context.ShowStatus(text);
            Log.Write("Language picked: {0}; starting again", choice.Code ?? "the console's");
            new Thread(delegate()
            {
                Thread.Sleep(500);
                SystemService.RestartDashboard();
                // It returns only when it couldn't start again.
                Core.Background.OnUi(delegate
                {
                    restarting = false;
                    StatusText.Text = Strings.Get("Language.StartAgainYourself");
                });
            }) { IsBackground = true, Name = "Restart" }.Start();
        }
    }
}
