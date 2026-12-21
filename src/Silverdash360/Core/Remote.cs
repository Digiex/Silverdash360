// The media remote's Title button: the first page. Its other buttons, and the keys of a USB keyboard, are the
// controller's in the kit (Adk360.Input, docs/input.md there), so every page, shell and plugin takes them with nothing
// of its own. A page with a use of its own for the media buttons, such as the player, handles GamePad.MediaCommandEvent.
using System;
using Adk360.Controls;
using Adk360.Input;

namespace Silverdash360.Core
{
    public static class Remote
    {
        public static void Attach(AppFrame frame, Func<string> homeAddress)
        {
            frame.AddHandler(GamePad.MediaCommandEvent, (object sender, GamePadMediaCommandEventArgs e) =>
            {
                if (e.Command != MediaCommand.Title)
                {
                    return;
                }
                if (frame.CanGoBack)
                {
                    frame.Navigate(homeAddress());
                }
                e.Handled = true;
            });
        }
    }
}
