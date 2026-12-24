using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services.Files;

namespace Silverdash360.Services
{
    /// <summary>
    /// The art the Aurora dashboard keeps for its games, which comes before
    /// any other. Aurora has a folder for each game in Data\GameData, named by
    /// the title ID and Aurora's own number for the game (4D5307E6_00000012),
    /// with the cover, the background and the icon in .asset files
    /// (<see cref="AuroraAsset"/>). Aurora is looked for on the hard drive and
    /// the USB drives: in their folders, in Apps and in the scan folders.
    /// Nothing of Aurora's is written. Call it from a background thread, but
    /// for MayHave: it reads the drives.
    /// </summary>
    public sealed class AuroraArt
    {
        private const string GameData = "/Data/GameData";

        private readonly XboxFileSystem files;
        private readonly object scanning = new object();
        // The games' folders by title ID; null until Aurora has been looked for.
        private volatile Dictionary<uint, List<string>> games;

        public AuroraArt(XboxFileSystem files)
        {
            this.files = files;
            Roots = new List<string>();
        }

        /// <summary>Aurora's GameData folders, the games in them, and the time looking for them and reading pictures took; for the debug server.</summary>
        public List<string> Roots { get; private set; }
        public int Games { get { return games != null ? games.Count : 0; } }
        public int ScanMs { get; private set; }
        public int Pictures { get; private set; }
        public int PicturesMs { get; private set; }

        /// <summary>
        /// Whether there may be art for the title: a folder for it, or Aurora
        /// not looked for yet. From any thread.
        /// </summary>
        public bool MayHave(TitleEntry title)
        {
            Dictionary<uint, List<string>> known = games;
            uint titleId = IdOf(title);
            return titleId != 0 && (known == null || known.ContainsKey(titleId));
        }

        /// <summary>The front of the title's cover, or null; at half its size (212 by 300) for a tile.</summary>
        public ArtImage Cover(TitleEntry title, bool half)
        {
            return Image(title, "GC", AuroraAsset.Cover, half);
        }

        /// <summary>The title's background, or null.</summary>
        public ArtImage Background(TitleEntry title)
        {
            return Image(title, "BK", AuroraAsset.Background, false);
        }

        /// <summary>The title's icon, or null, also for one with nothing to see.</summary>
        public ArtImage Icon(TitleEntry title)
        {
            ArtImage icon = Image(title, "GL", AuroraAsset.Icon, false);
            if (icon == null)
            {
                return null;
            }
            // Width times Height of them: a rented array is longer.
            for (int i = 0, count = icon.Width * icon.Height; i < count; i++)
            {
                if ((icon.Pixels[i] >> 24) != 0)
                {
                    return icon;
                }
            }
            icon.Release();
            return null;
        }

        /// <summary>Looks for Aurora again; whether what's there has changed.</summary>
        public bool Refresh()
        {
            lock (scanning)
            {
                Dictionary<uint, List<string>> before = games;
                Scan();
                return before != null &&
                       (before.Count != games.Count ||
                        before.Any(g => !games.ContainsKey(g.Key) || !g.Value.SequenceEqual(games[g.Key])));
            }
        }

        // Homebrew shares its title IDs, so what's under one can be another's: it has none here.
        private static uint IdOf(TitleEntry title)
        {
            uint titleId = title.Plugin == null ? title.ArtTitleId : 0;
            return TitleEntry.IsSystemTitle(titleId) || TitleEntry.IsHomebrewTitle(titleId) ? 0 : titleId;
        }

        private ArtImage Image(TitleEntry title, string prefix, int entry, bool half)
        {
            if (games == null)
            {
                lock (scanning)
                {
                    if (games == null)
                    {
                        Scan();
                    }
                }
            }
            uint titleId = IdOf(title);
            List<string> folders;
            if (titleId == 0 || !games.TryGetValue(titleId, out folders))
            {
                return null;
            }
            // A game that's there twice, such as one of two discs, may have art only once.
            foreach (string folder in folders)
            {
                string path = folder + "/" + prefix + titleId.ToString("X8") + ".asset";
                try
                {
                    if (files.Stat(path) == null)
                    {
                        continue;
                    }
                    int start = Environment.TickCount;
                    ArtImage image;
                    using (Stream file = files.OpenStream(path))
                    {
                        image = AuroraAsset.Read(file, entry, half);
                    }
                    if (image != null)
                    {
                        Pictures++;
                        PicturesMs += Environment.TickCount - start;
                        return image;
                    }
                }
                catch (Exception e)
                {
                    Log.Write("{0} unreadable: {1}", path, e.Message);
                }
            }
            return null;
        }

        private void Scan()
        {
            int start = Environment.TickCount;
            Dictionary<uint, List<string>> found = new Dictionary<uint, List<string>>();
            List<string> roots = new List<string>();
            try
            {
                foreach (string place in Places())
                {
                    foreach (FileEntry folder in Folders(place))
                    {
                        string root = place + "/" + folder.Name + GameData;
                        if (!roots.Contains(root, StringComparer.OrdinalIgnoreCase) && IsFolder(root))
                        {
                            roots.Add(root);
                        }
                    }
                }
                foreach (string root in roots)
                {
                    foreach (FileEntry game in Folders(root))
                    {
                        uint titleId;
                        if (game.Name.Length != 17 || game.Name[8] != '_' ||
                            !uint.TryParse(game.Name.Substring(0, 8), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture,
                                           out titleId))
                        {
                            continue;
                        }
                        List<string> folders;
                        if (!found.TryGetValue(titleId, out folders))
                        {
                            found[titleId] = folders = new List<string>();
                        }
                        folders.Add(root + "/" + game.Name);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write("Aurora: looking for its art failed: {0}", e.Message);
            }
            Roots = roots;
            ScanMs = Environment.TickCount - start;
            games = found;
            if (roots.Count > 0)
            {
                Log.Write("Aurora: folders for {0} games in {1}, found in {2} ms", found.Count, string.Join(", ", roots), ScanMs);
            }
        }

        // The folders one of whose folders can be Aurora's.
        private IEnumerable<string> Places()
        {
            foreach (Drive drive in files.AvailableDrives.Where(d => !d.System && !d.ReadOnly))
            {
                yield return "/" + drive.Name;
                yield return "/" + drive.Name + "/Apps";
            }
            foreach (KeyValuePair<string, string> scanned in ExecutableScanner.ScanFolders())
            {
                yield return scanned.Key.TrimEnd('/');
            }
        }

        private List<FileEntry> Folders(string path)
        {
            try
            {
                return files.List(path).Where(e => e.IsDirectory).ToList();
            }
            catch (IOException)
            {
                // The drive has no such folder.
                return new List<FileEntry>();
            }
        }

        private bool IsFolder(string path)
        {
            FileEntry entry = files.Stat(path);
            return entry != null && entry.IsDirectory;
        }
    }
}
