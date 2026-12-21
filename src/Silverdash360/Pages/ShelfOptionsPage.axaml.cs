// A shelf's options on Avalonia, from ShelfOptionsPage.xaml.cs: which kinds of title it shows, from which storage,
// sorted how, as covers or a list. A steps a setting on (or shows its choices, when it has more than two), X back; the
// shelf follows at once and keeps them. Opened with
// ?shelf=, the shelf's section id. Its layout, from ShelfOptionsPage.xaml, is ShelfOptionsPage.axaml.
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
using Silverdash360.Lists;

namespace Silverdash360.Pages
{
    public sealed partial class ShelfOptionsPage : AppPage
    {
        public const string Address = "/Pages/ShelfOptionsPage.xaml";

        private sealed class Setting
        {
            public string Title;
            public Func<List<ShelfOptions.Choice>> Choices;
            public Func<string> Get;
            public Action<string> Set;
        }

        private readonly DashboardContext context;
        private Shelf shelf;
        private List<Setting> settings = new List<Setting>();

        public ShelfOptionsPage(DashboardContext context)
        {
            this.context = context;
            InitializeComponent();
            items.TileTemplate = new RowTemplate(o => Row((Setting)o)) { IconSize = 0 };
            items.ItemInvoked += delegate(object sender, ItemEventArgs e) { Invoke((Setting)e.Item); };
            items.ItemButton += delegate(object sender, ItemEventArgs e)
            {
                if (e.Button == GamePadButton.X && e.Item != null)
                {
                    Step((Setting)e.Item, -1);
                    e.Handled = true;
                }
            };
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            string name;
            e.Query.TryGetValue("shelf", out name);
            shelf = context.Shelf(name);
            if (shelf == null)
            {
                return;
            }
            ShelfOptions options = shelf.Options;
            settings = new List<Setting>
            {
                new Setting
                {
                    Title = Strings.Get("Shelf.Option.Show"),
                    Choices = () => options.ShowChoices(shelf.AllTitles),
                    Get = () => options.Show,
                    Set = v => options.Show = v,
                },
                new Setting
                {
                    Title = Strings.Get("Shelf.Option.StoredOn"),
                    Choices = () => options.LocationChoices(shelf.AllTitles),
                    Get = () => options.Location,
                    Set = v => options.Location = v,
                },
                new Setting
                {
                    Title = Strings.Get("Shelf.Option.SortBy"),
                    Choices = () => ShelfOptions.Sorts,
                    Get = () => options.Sort,
                    Set = v => options.Sort = v,
                },
                new Setting
                {
                    Title = Strings.Get("Shelf.Option.View"),
                    Choices = () => new List<ShelfOptions.Choice>
                    {
                        new ShelfOptions.Choice { Key = "covers", Name = Strings.Get("Shelf.View.Covers") },
                        new ShelfOptions.Choice { Key = "list", Name = Strings.Get("Shelf.View.List") },
                    },
                    Get = () => options.ListView ? "list" : "covers",
                    Set = v => options.ListView = v == "list",
                },
                new Setting
                {
                    Title = Strings.Get("Shelf.Option.AButton"),
                    Choices = () => new List<ShelfOptions.Choice>
                    {
                        new ShelfOptions.Choice { Key = "details", Name = ButtonNames.Get("Shelf.AButton.Details", GamePadButton.Start) },
                        new ShelfOptions.Choice { Key = "play", Name = ButtonNames.Get("Shelf.AButton.Play", GamePadButton.Start) },
                    },
                    Get = () => options.APlays ? "play" : "details",
                    Set = v => options.APlays = v == "play",
                },
            };
            Show(e.Back ? items.SelectedIndex : 0);
            FocusHelper.Focus(items);
        }

        // More than two choices are a menu of them; two step.
        private void Invoke(Setting setting)
        {
            List<ShelfOptions.Choice> choices = setting.Choices();
            if (choices.Count <= 2)
            {
                Step(setting, 1);
                return;
            }
            context.OpenChoice(ChoiceMenu.Of(setting.Title, choices, setting.Get(), v =>
            {
                setting.Set(v);
                shelf.OnOptionsChanged();
            }));
        }

        // Moves a setting to the next or previous of its choices.
        private void Step(Setting setting, int direction)
        {
            List<ShelfOptions.Choice> choices = setting.Choices();
            string current = setting.Get();
            ShelfOptions.Choice chosen = choices.FirstOrDefault(c => c.Key == current);
            int index = chosen != null ? choices.IndexOf(chosen) : -1;
            index = ((index < 0 ? 0 : index) + direction + choices.Count) % choices.Count;
            setting.Set(choices[index].Key);
            shelf.OnOptionsChanged();
            Show(items.SelectedIndex);
        }

        private void Show(int selected)
        {
            shelfText.Text = shelf.Header;
            int shown = shelf.Options.Apply(shelf.AllTitles).Count;
            countText.Text = Strings.Count("Shelf.Titles", shown);
            items.Items = settings.Cast<object>().ToList();
            items.SelectedIndex = Math.Max(0, selected);
        }

        private static RowData Row(Setting setting)
        {
            ShelfOptions.Choice choice = setting.Choices().FirstOrDefault(c => c.Key == setting.Get());
            return new RowData { Title = setting.Title, Detail = choice != null ? choice.Name : setting.Get() };
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public ShelfOptionsPage()
        {
            InitializeComponent();
            shelfText.Text = Strings.Get("Hub.Section.Games");
            countText.Text = Strings.Count("Shelf.Titles", 42);
            DesignSamples.Rows(items, 0, Strings.Get("Shelf.Option.Show") + "||All", Strings.Get("Shelf.Option.StoredOn") + "||All drives",
                               Strings.Get("Shelf.Option.SortBy") + "||Name", Strings.Get("Shelf.Option.View") + "||Covers",
                               Strings.Get("Shelf.Option.AButton") + "||Play");
        }
    }
}
