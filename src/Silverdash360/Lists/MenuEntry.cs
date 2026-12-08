// A line of a menu (Settings, Media): what it's called, what it says beside that, and what choosing it does.
using System;

namespace Silverdash360.Lists
{
    public sealed class MenuEntry
    {
        /// <summary>Finds the entry, whatever language its title is in; null for most.</summary>
        public string Id;
        public string Title;
        public string Detail;

        /// <summary>What choosing it does; null for an entry that only says something.</summary>
        public Action Run;
    }
}
