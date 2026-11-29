using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Silverdash360.Core;
using Silverdash360.Model;

namespace Silverdash360.Services
{
    /// <summary>
    /// A made-up library for trying the UI: packages for real titles, from
    /// TestLibrary.tsv beside default.xex (tests/library, in Debug builds),
    /// listed with the console's own. Each is a package record as the
    /// console's enumeration gives, on a device of its own
    /// (<see cref="Device"/>), so the shelves, filters, search and title pages
    /// treat them as they would real ones, and their box art comes from
    /// x360db and xdb by title ID. Nothing is on a drive: starting one says
    /// so. The test library setting (the debug server's library.test) says
    /// how many titles of each kind: Xbox 360 games, Arcade, Indie, original
    /// Xbox games and apps; empty or 0 for none. The first games have an
    /// add-on, a title update and a save, for their pages' content.
    /// </summary>
    public sealed class TestLibrary : IContentSource
    {
        public const string Setting = "testlibrary";
        public const string FileName = "TestLibrary.tsv";

        /// <summary>The device the test packages are on, which no console has.</summary>
        public const uint Device = 0x7E57AB1E;

        // How many of the first games get an add-on, a title update and a save.
        private const int GamesWithContent = 12;

        private readonly IContentSource console;
        private List<ContentItem> items;
        private string itemsFor;

        public TestLibrary(IContentSource console)
        {
            this.console = console;
        }

        /// <summary>How many packages the test library added the last time it was listed.</summary>
        public static int Packages { get; private set; }

        /// <summary>Whether a package is one of the test library's.</summary>
        public static bool IsTest(ContentItem item)
        {
            return item != null && item.DeviceId == Device;
        }

        /// <summary>The setting: titles of each kind, 0 for none, int.MaxValue for all.</summary>
        public static int Count
        {
            get
            {
                string value = Settings.IsLoaded ? Settings.Get(Setting, "") : Settings.ReadNow(Setting) ?? "";
                int count;
                return value == "all" ? int.MaxValue : int.TryParse(value, out count) && count > 0 ? count : 0;
            }
        }

        public List<ContentItem> Enumerate(ulong xuid, Action<int> found, Action pace)
        {
            bool complete;
            return Enumerate(xuid, found, pace, out complete);
        }

        public List<ContentItem> Enumerate(ulong xuid, Action<int> found, Action pace, out bool complete)
        {
            List<ContentItem> listed = console.Enumerate(xuid, found, pace, out complete);
            return xuid == 0 ? listed.Concat(Items()).ToList() : listed;
        }

        public List<ContentItem> EnumerateTitle(ulong xuid, uint titleId)
        {
            List<ContentItem> listed = console.EnumerateTitle(xuid, titleId);
            return xuid == 0 ? listed.Concat(Items().Where(i => i.TitleId == titleId)).ToList() : listed;
        }

        public List<ContentItem> EnumerateType(ulong xuid, uint contentType, uint titleId)
        {
            List<ContentItem> listed = console.EnumerateType(xuid, contentType, titleId);
            if (xuid != 0)
            {
                return listed;
            }
            return listed.Concat(Items().Where(i => (contentType == ContentType.Any || i.Type == contentType) &&
                                                     (titleId == 0 || i.TitleId == titleId))).ToList();
        }

        public ContentMetadata ReadMetadata(ContentItem item, bool thumbnails)
        {
            return IsTest(item) ? null : console.ReadMetadata(item, thumbnails);
        }

        public bool HoldsApp(ContentItem item)
        {
            return !IsTest(item) && console.HoldsApp(item);
        }

        public void LookInside(ContentItem item)
        {
            if (IsTest(item))
            {
                item.Inside = ContentItem.InsideNothing;
                return;
            }
            console.LookInside(item);
        }

        // The packages for the setting, made once for each value of it.
        private List<ContentItem> Items()
        {
            int count = Count;
            string key = count.ToString();
            lock (this)
            {
                if (items != null && itemsFor == key)
                {
                    return items;
                }
                items = count == 0 ? new List<ContentItem>() : Make(count);
                itemsFor = key;
                Packages = items.Count;
                if (count > 0)
                {
                    Log.Write("Test library: {0} packages", items.Count);
                }
                return items;
            }
        }

        private static List<ContentItem> Make(int count)
        {
            List<ContentItem> made = new List<ContentItem>();
            string text;
            try
            {
                if (!File.Exists(FileName))
                {
                    Log.Write("Test library: there's no {0} beside default.xex (Debug builds have it)", FileName);
                    return made;
                }
                text = File.ReadAllText(FileName, Encoding.UTF8);
            }
            catch (Exception e)
            {
                Log.Write("Test library: {0} wasn't read: {1}", FileName, e.Message);
                return made;
            }
            Dictionary<string, int> taken = new Dictionary<string, int>();
            int games = 0;
            int number = 0;
            foreach (string line in text.Split('\n'))
            {
                string[] parts = line.TrimEnd('\r').Split('\t');
                uint titleId;
                if (parts.Length < 3 || line.StartsWith("#") ||
                    !uint.TryParse(parts[1], System.Globalization.NumberStyles.HexNumber, null, out titleId))
                {
                    continue;
                }
                string kind = parts[0];
                uint type = TypeOf(kind);
                int already;
                taken.TryGetValue(kind, out already);
                if (type == 0 || already >= count)
                {
                    continue;
                }
                taken[kind] = already + 1;
                string name = parts[2];
                number++;
                made.Add(Package(type, titleId, name, name, number, 0x20000000L + (number % 97) * 0x1000000L));
                if (kind == "game" && games++ < GamesWithContent)
                {
                    made.Add(Package(ContentType.MarketplaceContent, titleId, name + " Add-on", name, ++number, 0x4000000));
                    made.Add(Package(ContentType.Installer, titleId, name + " Title Update", name, ++number, 0x800000));
                    made.Add(Package(ContentType.SavedGame, titleId, name + " Save", name, ++number, 0x40000));
                }
            }
            return made;
        }

        private static uint TypeOf(string kind)
        {
            switch (kind)
            {
                case "game": return ContentType.GameOnDemand;
                case "arcade": return ContentType.ArcadeTitle;
                case "indie": return ContentType.CommunityGame;
                case "xbox": return ContentType.XboxOriginalGame;
                case "app": return ContentType.GameOnDemand;
                default: return 0;
            }
        }

        // An XCONTENT_DATA record (ContentItem's layout), as the console's
        // enumeration fills one in.
        private static ContentItem Package(uint type, uint titleId, string displayName, string titleName, int number, long size)
        {
            byte[] record = new byte[ContentItem.RecordSize];
            PutU32(record, 0x00, Device);
            PutU32(record, 0x04, type);
            PutUtf16(record, 0x08, displayName, 0x80);
            PutAnsi(record, 0x108, "TEST" + number.ToString("X8"), 42);
            PutU32(record, 0x140, titleId);
            PutU64(record, 0x148, (ulong)size);
            PutU64(record, 0x150, (ulong)new DateTime(2012, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(number % 3000).ToFileTimeUtc());
            PutUtf16(record, 0x158, titleName, 0x40);
            return new ContentItem(record);
        }

        private static void PutU32(byte[] record, int at, uint value)
        {
            record[at] = (byte)(value >> 24);
            record[at + 1] = (byte)(value >> 16);
            record[at + 2] = (byte)(value >> 8);
            record[at + 3] = (byte)value;
        }

        private static void PutU64(byte[] record, int at, ulong value)
        {
            PutU32(record, at, (uint)(value >> 32));
            PutU32(record, at + 4, (uint)value);
        }

        // Big-endian UTF-16, as many characters as fit before the last, which stays 0.
        private static void PutUtf16(byte[] record, int at, string text, int chars)
        {
            for (int i = 0; i < text.Length && i < chars - 1; i++)
            {
                record[at + i * 2] = (byte)(text[i] >> 8);
                record[at + i * 2 + 1] = (byte)text[i];
            }
        }

        private static void PutAnsi(byte[] record, int at, string text, int length)
        {
            for (int i = 0; i < text.Length && i < length - 1; i++)
            {
                record[at + i] = (byte)text[i];
            }
        }
    }
}
