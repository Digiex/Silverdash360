// A setting with more than two choices, as a menu of them in place of a toggle that steps through them: each shell draws
// it as its own menus (ChoicePage, a shell's choice screen), the choice in use marked; A picks one and the page goes
// back. Opened with DashboardContext.OpenChoice; the page shows the menu last opened.
using System;
using System.Collections.Generic;

namespace Silverdash360.Lists
{
    public sealed class ChoiceMenu
    {
        public sealed class Item
        {
            public string Key;
            public string Name;
            /// <summary>A line under the name; null for none.</summary>
            public string Subtitle;
            /// <summary>What the row says at its end, such as On or Off; null for the mark of the choice in use.</summary>
            public string Detail;
        }

        /// <summary>The setting's name, heading the page.</summary>
        public string Title;
        public IList<Item> Items = new List<Item>();
        /// <summary>The key of the choice in use.</summary>
        public string Current;

        /// <summary>
        /// What picking a key does, on the UI thread. It returns null for the page to go back, or what to say while the
        /// page stays (such as the dashboard starting again). An empty text keeps the page open for another pick, its
        /// rows shown again as Items now has them: a list of things to switch on and off.
        /// </summary>
        public Func<string, string> Pick;

        /// <summary>What leaving the page without picking (B) does, on the UI thread; null for nothing.</summary>
        public Action Cancelled;

        private bool answered;

        /// <summary>For the page showing it: picks a key, as Pick, and returns what Pick says.</summary>
        public string Choose(string key)
        {
            answered = true;
            return Pick != null ? Pick(key) : null;
        }

        /// <summary>For the page showing it, when it's left: Cancelled, once, unless a key was picked.</summary>
        public void Left()
        {
            if (answered || Cancelled == null)
            {
                return;
            }
            Action cancelled = Cancelled;
            Cancelled = null;
            cancelled();
        }

        /// <summary>The menu last opened, for the page that shows it.</summary>
        public static ChoiceMenu Shown { get; private set; }

        internal static void Show(ChoiceMenu menu)
        {
            Shown = menu;
        }

        /// <summary>A shelf option's choices; picking another sets it.</summary>
        public static ChoiceMenu Of(string title, IEnumerable<Modules.ShelfOptions.Choice> choices, string current, Action<string> set)
        {
            ChoiceMenu menu = new ChoiceMenu { Title = title, Current = current };
            foreach (Modules.ShelfOptions.Choice choice in choices)
            {
                menu.Items.Add(new Item { Key = choice.Key, Name = choice.Name });
            }
            menu.Pick = picked =>
            {
                if (picked != current)
                {
                    set(picked);
                }
                return null;
            };
            return menu;
        }

        /// <summary>A key's name, or the key when it has none.</summary>
        public string NameOf(string key)
        {
            foreach (Item item in Items)
            {
                if (item.Key == key)
                {
                    return item.Name;
                }
            }
            return key;
        }
    }
}
