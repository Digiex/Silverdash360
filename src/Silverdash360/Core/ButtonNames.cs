// Sentences that name one of the controller's buttons, such as "Press Y to sign in to a profile.", naming the key or
// the remote's button that does the same instead when that's what was pressed last. The legends draw theirs themselves
// (the kit's ButtonLegend).
using System;
using Adk360.Controls;
using Adk360.Input;

namespace Silverdash360.Core
{
    public static class ButtonNames
    {
        /// <summary>A string that names a button, for the device pressed last.</summary>
        public static string Get(string key, GamePadButton button)
        {
            return In(Strings.Get(key), button, LastInput.Device);
        }

        /// <summary>The same with its {0} and the others filled in, which aren't looked at for the button.</summary>
        public static string Format(string key, GamePadButton button, params object[] args)
        {
            return string.Format(Get(key, button), args);
        }

        // Every translation writes the button as the controller does, in Latin capitals, with only a letter of another
        // script right beside it at times (Korean's particles).
        public static string In(string text, GamePadButton button, InputDevice device)
        {
            if (device == InputDevice.Controller)
            {
                return text;
            }
            string name = ButtonGlyph.NameOf(button);
            for (int at = text.IndexOf(name, StringComparison.Ordinal); at >= 0; at = text.IndexOf(name, at + 1, StringComparison.Ordinal))
            {
                int end = at + name.Length;
                if ((at == 0 || !char.IsAsciiLetter(text[at - 1])) && (end == text.Length || !char.IsAsciiLetter(text[end])))
                {
                    return text.Substring(0, at) + ButtonGlyph.NameOf(button, device) + text.Substring(end);
                }
            }
            return text;
        }
    }
}
