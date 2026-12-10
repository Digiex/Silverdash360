// {p:Str Key} in a page's XAML: the string Strings.Get gives for the key, in the language shown, read as the page is
// made (as Silverlight's core:Strings.Key was).
using System;
using Avalonia.Markup.Xaml;
using Silverdash360.Core;

namespace Silverdash360.Pages
{
    public sealed class StrExtension : MarkupExtension
    {
        public StrExtension(string key)
        {
            Key = key;
        }

        public string Key { get; set; }

        public override object ProvideValue(IServiceProvider services)
        {
            return Strings.Get(Key);
        }
    }
}
