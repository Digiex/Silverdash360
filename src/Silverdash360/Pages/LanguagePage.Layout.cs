// The language page's layout, built in code where LanguagePage.xaml had it: the heading and the language in use above
// the list of languages. What it does is in LanguagePage.cs.
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Silverdash360.Pages
{
    public sealed partial class LanguagePage
    {
        private readonly TextBlock currentText = new Adk360.Controls.TextLabel { FontSize = 36, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };
        private readonly TileGrid items = PageChrome.List(72, 8);
        private readonly PageChrome chrome = new PageChrome("Auto,*", null, "Language.Legend");

        private void InitializeLayout()
        {
            chrome.Add(new StackPanel { Margin = new Thickness(0, 0, 0, 18), Children = { PageChrome.Heading("Language.Header"), currentText } }, 0);
            chrome.Add(items, 1);
            Content = chrome.Root;
        }
    }
}
