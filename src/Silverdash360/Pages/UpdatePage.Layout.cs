// The update page's layout, built in code where UpdatePage.xaml had it: the version offered and the one running, the
// release notes, and the choices below them. What it does is in UpdatePage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Silverdash360.Pages
{
    public sealed partial class UpdatePage
    {
        private readonly TextBlock nameText = new Adk360.Controls.TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };
        private readonly TextBlock currentText = new Adk360.Controls.TextLabel { FontSize = 20, Foreground = Silverdash360.Controls.Theme.SubText, Margin = new Thickness(0, 6, 0, 0) };
        private readonly TextBlock notesText = new Adk360.Controls.TextLabel { FontSize = 18, Foreground = Silverdash360.Controls.Theme.SubText, TextWrapping = TextWrapping.Wrap };
        private readonly TileGrid actions = PageChrome.List(72, 8);
        private readonly PageChrome chrome = new PageChrome("Auto,*,Auto", null, "Update.Legend");

        private void InitializeLayout()
        {
            chrome.Add(new StackPanel { Margin = new Thickness(0, 0, 0, 18), Children = { PageChrome.Heading("Update.Heading"), nameText, currentText } }, 0);
            chrome.Add(notesText, 1);
            actions.Height = 236;
            actions.Margin = new Thickness(0, 16, 0, 0);
            chrome.Add(actions, 2);
            chrome.Status.Margin = new Thickness(0, 0, 280, 0);
            Content = chrome.Root;
        }
    }
}
