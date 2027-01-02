using System;
using System.Collections.Generic;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services.Files;
using Silverlight360;

namespace Silverdash360.Services
{
    /// <summary>
    /// Games on Demand and Arcade titles are sometimes kept one folder too
    /// deep, under a name, where the console's own listing never looks.
    /// A title folder <c>Content\0000000000000000\Some Game\4D530919\00007000</c>
    /// is moved up beside the others, and a package filed only as
    /// <c>Some Game\00007000</c> or <c>Some Game\000D0000</c> is put under the
    /// title its header names. Nothing already in place is replaced, and a
    /// demo or anything else left under a name stays where it is: a button
    /// in DashLaunch often points straight at one.
    /// </summary>
    public static class NestedContent
    {
        /// <summary>The shared content directory, XUID 0, on every drive.</summary>
        public const string PublicContent = "0000000000000000";

        // A package header: the mark, the content type at 0x344 and the title at 0x360.
        private const int HeaderBytes = 0x364;
        private const uint MagicLive = 0x4C495645; // "LIVE"
        private const uint MagicPirs = 0x50495253; // "PIRS"
        private const uint MagicCon = 0x434F4E20;  // "CON "

        // The folder a package is stored in. A title id is eight hex digits
        // that isn't one of these: 00007000 is a Games on Demand folder, not a title.
        private static readonly uint[] ContentTypes =
        {
            ContentType.SavedGame, ContentType.MarketplaceContent, ContentType.Publisher,
            ContentType.InstalledGame, ContentType.XboxOriginalGame, ContentType.GameOnDemand,
            ContentType.AvatarItem, ContentType.Profile, ContentType.GamerPicture, ContentType.Theme,
            ContentType.StorageDownload, ContentType.XboxSavedGame, ContentType.XboxDownload,
            ContentType.GameDemo, ContentType.Video, ContentType.GameTitle, ContentType.Installer,
            ContentType.GameTrailer, ContentType.ArcadeTitle, ContentType.Xna, ContentType.LicenseStore,
            ContentType.Movie, ContentType.Tv, ContentType.MusicVideo, ContentType.GameVideo,
            ContentType.PodcastVideo, ContentType.ViralVideo, ContentType.CommunityGame,
        };

        /// <summary>
        /// Moves nested games into the content directory on every drive that's
        /// present and writable. Returns how many folders were moved.
        /// </summary>
        public static int Lift()
        {
            return Lift(new XboxFileSystem());
        }

        /// <summary>As <see cref="Lift()"/>, on one file system.</summary>
        public static int Lift(XboxFileSystem files)
        {
            int moved = 0;
            foreach (Drive drive in files.AvailableDrives)
            {
                if (drive.System || drive.ReadOnly)
                {
                    continue;
                }
                string root = "/" + drive.Name + "/Content/" + PublicContent;
                List<FileEntry> entries;
                try
                {
                    entries = files.List(root);
                }
                catch (Exception)
                {
                    // The drive has no shared content directory.
                    continue;
                }
                foreach (FileEntry entry in entries)
                {
                    if (!entry.IsDirectory || IsTitleId(entry.Name))
                    {
                        continue;
                    }
                    try
                    {
                        moved += LiftWrapper(files, root, root + "/" + entry.Name);
                    }
                    catch (Exception e)
                    {
                        Log.Write("Nested content: left {0} as it is: {1}", entry.Name, e.Message);
                    }
                }
            }
            return moved;
        }

        // One folder named for a game. Its title folders are lifted, and a
        // Games on Demand or Arcade package with no title folder is filed
        // from its header. The name is removed once nothing is left in it.
        private static int LiftWrapper(XboxFileSystem files, string root, string wrapper)
        {
            int moved = 0;
            foreach (FileEntry child in files.List(wrapper))
            {
                if (!child.IsDirectory)
                {
                    continue;
                }
                string from = wrapper + "/" + child.Name;
                if (IsTitleId(child.Name))
                {
                    if (HoldsContent(files, from))
                    {
                        moved += LiftTitle(files, root, from);
                    }
                    continue;
                }
                uint type;
                if (TryContentType(child.Name, out type) && (type == ContentType.GameOnDemand || type == ContentType.ArcadeTitle))
                {
                    moved += FileFromHeader(files, root, from, child.Name, type);
                }
            }
            RemoveIfEmpty(files, wrapper);
            return moved;
        }

        // The title folder, whole, or each part the title doesn't have yet.
        private static int LiftTitle(XboxFileSystem files, string root, string from)
        {
            string name = from.Substring(from.LastIndexOf('/') + 1);
            string dest = root + "/" + name;
            if (files.Stat(dest) == null)
            {
                files.Rename(from, dest);
                Log.Write("Nested content: {0} moved to {1}", from, dest);
                return 1;
            }
            int moved = 0;
            foreach (FileEntry child in files.List(from))
            {
                string target = dest + "/" + child.Name;
                if (files.Stat(target) != null)
                {
                    Log.Write("Nested content: {0} already has {1}, so {2} stays", name, child.Name, from);
                    continue;
                }
                files.Rename(from + "/" + child.Name, target);
                Log.Write("Nested content: {0} moved to {1}", from + "/" + child.Name, target);
                moved++;
            }
            RemoveIfEmpty(files, from);
            return moved;
        }

        // A 00007000 or 000D0000 folder whose packages agree on a title.
        private static int FileFromHeader(XboxFileSystem files, string root, string folder, string typeName, uint type)
        {
            uint titleId;
            if (!TryTitle(files, folder, type, out titleId))
            {
                return 0;
            }
            string title = root + "/" + titleId.ToString("X8");
            bool created = files.Stat(title) == null;
            if (created)
            {
                files.CreateDirectory(title);
            }
            string dest = title + "/" + typeName;
            if (files.Stat(dest) != null)
            {
                Log.Write("Nested content: {0} already has {1}, so {2} stays", titleId.ToString("X8"), typeName, folder);
                if (created)
                {
                    RemoveIfEmpty(files, title);
                }
                return 0;
            }
            try
            {
                files.Rename(folder, dest);
            }
            catch
            {
                if (created)
                {
                    RemoveIfEmpty(files, title);
                }
                throw;
            }
            Log.Write("Nested content: {0} moved to {1}", folder, dest);
            return 1;
        }

        // True when every package header in the folder names one title, and
        // there is one. A file that isn't a package is skipped. Two titles,
        // or none, leaves the folder where it is.
        private static bool TryTitle(XboxFileSystem files, string folder, uint type, out uint titleId)
        {
            titleId = 0;
            bool saw = false;
            foreach (FileEntry entry in files.List(folder))
            {
                if (entry.IsDirectory)
                {
                    continue;
                }
                uint id;
                if (!TryHeader(files, folder + "/" + entry.Name, type, out id))
                {
                    continue;
                }
                if (saw && id != titleId)
                {
                    Log.Write("Nested content: {0} names more than one title, so it stays", folder);
                    return false;
                }
                titleId = id;
                saw = true;
            }
            return saw;
        }

        private static bool TryHeader(XboxFileSystem files, string path, uint type, out uint titleId)
        {
            titleId = 0;
            try
            {
                using (KernelFile file = files.OpenRead(path))
                using (NativeBuffer buffer = new NativeBuffer(HeaderBytes))
                {
                    if (file.Read(buffer, HeaderBytes, 0) < HeaderBytes)
                    {
                        return false;
                    }
                    uint magic = buffer.U32(0);
                    if (magic != MagicLive && magic != MagicPirs && magic != MagicCon)
                    {
                        return false;
                    }
                    if (buffer.U32(0x344) != type || buffer.U32(0x360) == 0)
                    {
                        return false;
                    }
                    titleId = buffer.U32(0x360);
                    return true;
                }
            }
            catch (Exception e)
            {
                Log.Write("Nested content: couldn't read {0}: {1}", path, e.Message);
                return false;
            }
        }

        // A title folder holds a content folder, such as 00007000. An
        // eight-digit name with ordinary files in it is left alone.
        private static bool HoldsContent(XboxFileSystem files, string folder)
        {
            foreach (FileEntry entry in files.List(folder))
            {
                if (entry.IsDirectory && IsContentType(entry.Name))
                {
                    return true;
                }
            }
            return false;
        }

        private static void RemoveIfEmpty(XboxFileSystem files, string folder)
        {
            if (files.List(folder).Count == 0)
            {
                files.Delete(folder, true);
            }
        }

        private static bool IsTitleId(string name)
        {
            uint value;
            return TryHex(name, out value) && !IsContentType(value);
        }

        private static bool IsContentType(string name)
        {
            uint value;
            return TryHex(name, out value) && IsContentType(value);
        }

        private static bool TryContentType(string name, out uint type)
        {
            return TryHex(name, out type) && IsContentType(type);
        }

        private static bool IsContentType(uint value)
        {
            foreach (uint type in ContentTypes)
            {
                if (type == value)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool TryHex(string name, out uint value)
        {
            value = 0;
            if (name == null || name.Length != 8)
            {
                return false;
            }
            for (int i = 0; i < 8; i++)
            {
                char c = name[i];
                int digit = c >= '0' && c <= '9' ? c - '0'
                    : c >= 'A' && c <= 'F' ? c - 'A' + 10
                    : c >= 'a' && c <= 'f' ? c - 'a' + 10
                    : -1;
                if (digit < 0)
                {
                    return false;
                }
                value = (value << 4) | (uint)digit;
            }
            return true;
        }
    }
}
