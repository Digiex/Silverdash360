// A setting's choices as a list (ChoiceMenu), in place of a toggle stepping through them: the setting's name and the
// choice in use above, the choices below with the one in use marked. A picks one; the page goes back unless picking
// says something to show instead (the dashboard starting again). Its layout is ChoicePage.axaml.
using System.Linq;
using Adk360.Controls;
using Silverdash360.Core;
using Silverdash360.Lists;
using Silverdash360.Modules;

namespace Silverdash360.Pages
{
    public sealed partial class ChoicePage : AppPage
    {
        public const string Address = "/Pages/ChoicePage.xaml";

        private readonly DashboardContext context;
        private ChoiceMenu menu;
        private bool picked;

        public ChoicePage(DashboardContext context)
        {
            this.context = context;
            InitializeComponent();
            items.TileTemplate = new RowTemplate(o => Row((ChoiceMenu.Item)o)) { IconSize = 0 };
            items.ItemInvoked += delegate(object sender, ItemEventArgs e) { Pick((ChoiceMenu.Item)e.Item); };
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            menu = ChoiceMenu.Shown;
            if (menu == null)
            {
                Frame?.GoBack();
                return;
            }
            picked = false;
            StatusText.Text = "";
            titleText.Text = menu.Title;
            currentText.Text = menu.NameOf(menu.Current);
            items.Items = menu.Items.Cast<object>().ToList();
            ChoiceMenu.Item current = menu.Items.FirstOrDefault(i => i.Key == menu.Current);
            items.SelectedIndex = current != null ? menu.Items.IndexOf(current) : 0;
            FocusHelper.Focus(items);
        }

        private RowData Row(ChoiceMenu.Item item)
        {
            return new RowData
            {
                Title = item.Name,
                Subtitle = item.Subtitle,
                Detail = item.Detail ?? (item.Key == menu.Current ? Strings.Get("SystemSettings.Current") : null),
            };
        }

        protected override void OnNavigatedFrom()
        {
            base.OnNavigatedFrom();
            menu?.Left();
        }

        private void Pick(ChoiceMenu.Item item)
        {
            if (picked)
            {
                return;
            }
            string said = menu.Choose(item.Key);
            if (said == null)
            {
                Frame?.GoBack();
                return;
            }
            if (said.Length == 0)
            {
                // Still open: the rows as they are now, the one picked still selected.
                int at = System.Math.Min(items.SelectedIndex, menu.Items.Count - 1);
                if (menu.Items.Count == 0)
                {
                    Frame?.GoBack();
                    return;
                }
                currentText.Text = menu.NameOf(menu.Current);
                items.Items = menu.Items.Cast<object>().ToList();
                items.SelectedIndex = System.Math.Max(0, at);
                return;
            }
            picked = true;
            StatusText.Text = said;
            context.ShowStatus(said);
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public ChoicePage()
        {
            InitializeComponent();
            titleText.Text = "Resolution";
            currentText.Text = "1280 x 720";
            DesignSamples.Rows(items, 0, "640 x 480|Standard definition", "1280 x 720|HD|" + Strings.Get("SystemSettings.Current"), "1920 x 1080|Full HD");
            items.SelectedIndex = 1;
        }
    }
}
