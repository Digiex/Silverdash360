// A media remote's buttons (and a keyboard's media keys) away from the player. Its arrows, OK, Back and colour buttons
// are a controller's already (Adk360.Input); what's left is turned here into the controller's button that does the
// nearest thing, so every page, shell and plugin takes it with nothing of its own. A page with a use of its own for
// them, such as the player, handles GamePad.MediaCommandEvent first.
using System;
using Adk360.Controls;
using Adk360.Input;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Silverdash360.Core
{
    public static class Remote
    {
        public static void Attach(AppFrame frame, Func<string> homeAddress)
        {
            frame.AddHandler(GamePad.MediaCommandEvent, (object sender, GamePadMediaCommandEventArgs e) =>
            {
                Interactive target = e.Source as Interactive ?? frame;
                switch (e.Command)
                {
                    case MediaCommand.Play:
                    case MediaCommand.PlayPause:
                        if (!e.IsRepeat)
                        {
                            Press(target, GamePadButton.A);
                        }
                        break;
                    case MediaCommand.Next:
                        Press(target, GamePadButton.RightShoulder);
                        break;
                    case MediaCommand.Previous:
                        Press(target, GamePadButton.LeftShoulder);
                        break;
                    case MediaCommand.FastForward:
                        Pull(target, GamePadSide.Right);
                        break;
                    case MediaCommand.Rewind:
                        Pull(target, GamePadSide.Left);
                        break;
                    case MediaCommand.Info:
                    case MediaCommand.Display:
                        // The details of what's selected.
                        Press(target, GamePadButton.Start);
                        break;
                    case MediaCommand.Menu:
                        // The shelf's options.
                        Press(target, GamePadButton.Back);
                        break;
                    case MediaCommand.Title:
                        if (frame.CanGoBack)
                        {
                            frame.Navigate(homeAddress());
                        }
                        break;
                    default:
                        return;
                }
                e.Handled = true;
            });
        }

        private static void Press(Interactive target, GamePadButton button)
        {
            target.RaiseEvent(new GamePadButtonEventArgs(GamePad.ButtonDownEvent, button, false));
            target.RaiseEvent(new GamePadButtonEventArgs(GamePad.ButtonUpEvent, button, false));
        }

        // A list moves a screen for a pulled trigger.
        private static void Pull(Interactive target, GamePadSide side)
        {
            target.RaiseEvent(new GamePadTriggerMovedEventArgs(side, 1));
            target.RaiseEvent(new GamePadTriggerMovedEventArgs(side, 0));
        }
    }
}
