using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.GamerServices;
using Silverdash360.Core;

namespace Silverdash360.Controls
{
    /// <summary>
    /// A letter grid for typing with the controller. A types the selected key,
    /// X deletes, and Y opens the console's own keyboard, with every letter and
    /// symbol, to type or change the text there. <see cref="TextChanged"/>
    /// follows every key, so results can update as the user types.
    /// </summary>
    public sealed class OnScreenKeyboard : TileGrid
    {
        private const string Space = "space";
        private const string Delete = "del";
        private const string Clear = "clear";

        private string text = "";

        public OnScreenKeyboard()
        {
            Direction = ScrollDirection.Vertical;
            Lines = 10;
            TileWidth = 50;
            TileHeight = 50;
            Spacing = 6;
            LeadTiles = 0;
            TileTemplate = new KeyTemplate();
            List<object> keys = new List<object>();
            // The language's letters, as the SDK's Rune keyboard has its
            // Rune_AlphaRunes: Finnish adds ÅÄÖ, German ÄÖÜß. Search finds
            // accented names from plain letters too (SearchText).
            foreach (char c in Strings.Get("Controls.Keyboard.Letters"))
            {
                string letter = c.ToString();
                if (!char.IsWhiteSpace(c) && !keys.Contains(letter))
                {
                    keys.Add(letter);
                }
            }
            keys.Add(Space);
            keys.Add(Delete);
            keys.Add(Clear);
            Items = keys;
            ItemInvoked += delegate(object sender, ItemEventArgs e) { Press((string)e.Item); };
            ItemButton += delegate(object sender, ItemEventArgs e)
            {
                if (e.Button == GamePadButton.X)
                {
                    Press(Delete);
                    e.Handled = true;
                }
                else if (e.Button == GamePadButton.Y)
                {
                    OpenSystemKeyboard();
                    e.Handled = true;
                }
            };
        }

        public event EventHandler TextChanged;

        /// <summary>The console's keyboard's title and description, when Y opens it.</summary>
        public string SystemKeyboardTitle { get; set; }
        public string SystemKeyboardDescription { get; set; }

        private bool systemKeyboardOpen;

        // The console's keyboard, starting from the text typed so far; what's
        // typed there replaces it, unless it's cancelled.
        private void OpenSystemKeyboard()
        {
            if (systemKeyboardOpen)
            {
                return;
            }
            SoftwareKeyboardInput keyboard = new SoftwareKeyboardInput
            {
                Title = SystemKeyboardTitle ?? "",
                Description = SystemKeyboardDescription ?? "",
                DefaultText = text,
            };
            keyboard.Completed += delegate(object sender, SoftwareKeyboardInputCompletedEventArgs e)
            {
                string typed = e.Error == null && !e.Cancelled ? e.Result : null;
                Core.Background.OnUi(delegate
                {
                    systemKeyboardOpen = false;
                    if (typed != null)
                    {
                        Text = typed;
                    }
                });
            };
            try
            {
                systemKeyboardOpen = true;
                keyboard.OpenAsync(PlayerIndex.One);
            }
            catch (Exception e)
            {
                systemKeyboardOpen = false;
                Log.Write("The console's keyboard didn't open: {0}", e.Message);
            }
        }

        public string Text
        {
            get { return text; }
            set
            {
                text = value ?? "";
                if (TextChanged != null)
                {
                    TextChanged(this, EventArgs.Empty);
                }
            }
        }

        private void Press(string key)
        {
            switch (key)
            {
                case Space: Text = text + " "; break;
                case Delete: Text = text.Length > 0 ? text.Substring(0, text.Length - 1) : ""; break;
                case Clear: Text = ""; break;
                default: Text = text + key; break;
            }
        }

        private sealed class KeyTemplate : TileTemplateBase
        {
            public KeyTemplate()
            {
                Grow = 1.1;
            }

            public override FrameworkElement Create(object item)
            {
                string key = (string)item;
                Grid tile = NewTile(Theme.Panel);
                string shown = key == Space ? Strings.Get("Controls.Keyboard.Space")
                    : key == Delete ? Strings.Get("Controls.Keyboard.Delete")
                    : key == Clear ? Strings.Get("Controls.Keyboard.Clear")
                    : key;
                TextBlock label = Theme.TextBlock(shown, key.Length == 1 ? 24 : 14, Theme.Text);
                label.HorizontalAlignment = HorizontalAlignment.Center;
                label.VerticalAlignment = VerticalAlignment.Center;
                tile.Children.Add(label);
                return Finish(tile);
            }

            protected override void OnSelected(FrameworkElement tile, bool selected)
            {
                ((Grid)tile).Background = selected ? Theme.Accent : Theme.Panel;
            }
        }
    }
}
