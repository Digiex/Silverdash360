// The system settings page's layout, built in code where SystemSettingsPage.xaml had it: the title and its
// introduction above the rows of categories, settings or choices. What it does is in SystemSettingsPage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Silverdash360.Core;

namespace Silverdash360.Pages
{
    public sealed partial class SystemSettingsPage
    {
        private readonly TextBlock TitleText = new Adk360.Controls.TextLabel { Text = Strings.Get("SystemSettings.Title"), FontSize = 40, Foreground = Brushes.White };
        private readonly TextBlock IntroText = new Adk360.Controls.TextLabel
        {
            FontSize = 20, Foreground = Silverdash360.Controls.Theme.SubText, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 0),
        };
        private readonly TileGrid Rows = new TileGrid();
        private readonly PageChrome chrome = new PageChrome("Auto,*", null, "SystemSettings.Legend");
        private ButtonLegend Legend { get { return chrome.Legend; } }

        private void InitializeLayout()
        {
            chrome.Add(new StackPanel { Margin = new Thickness(0, 0, 0, 24), Children = { TitleText, IntroText } }, 0);
            chrome.Add(Rows, 1);
            Content = chrome.Root;
        }
    }
}
