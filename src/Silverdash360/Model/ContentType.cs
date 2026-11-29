using Silverdash360.Core;

namespace Silverdash360.Model
{
    /// <summary>What a package holds, from the folder it's stored in.</summary>
    public static class ContentType
    {
        public const uint SavedGame = 0x00000001;
        public const uint MarketplaceContent = 0x00000002;
        public const uint Publisher = 0x00000003;
        public const uint InstalledGame = 0x00004000;
        public const uint XboxOriginalGame = 0x00005000;
        public const uint GameOnDemand = 0x00007000;
        public const uint AvatarItem = 0x00009000;
        public const uint Profile = 0x00010000;
        public const uint GamerPicture = 0x00020000;
        public const uint Theme = 0x00030000;
        public const uint StorageDownload = 0x00050000;
        public const uint XboxSavedGame = 0x00060000;
        public const uint XboxDownload = 0x00070000;
        public const uint GameDemo = 0x00080000;
        public const uint Video = 0x00090000;
        public const uint GameTitle = 0x000A0000;
        public const uint Installer = 0x000B0000;
        public const uint GameTrailer = 0x000C0000;
        public const uint ArcadeTitle = 0x000D0000;
        public const uint Xna = 0x000E0000;
        public const uint LicenseStore = 0x000F0000;
        public const uint Movie = 0x00100000;
        public const uint Tv = 0x00200000;
        public const uint MusicVideo = 0x00300000;
        public const uint GameVideo = 0x00400000;
        public const uint PodcastVideo = 0x00500000;
        public const uint ViralVideo = 0x00600000;
        public const uint CommunityGame = 0x02000000;

        /// <summary>Every type, for enumerating all content.</summary>
        public const uint Any = 0xFFFFFFFF;

        /// <summary>The type's name, in the language shown.</summary>
        public static string NameOf(uint type)
        {
            switch (type)
            {
                case SavedGame: return Strings.Get("Content.Type.SavedGame");
                case MarketplaceContent: return Strings.Get("Content.Type.MarketplaceContent");
                case Publisher: return Strings.Get("Content.Type.Publisher");
                case InstalledGame: return Strings.Get("Content.Type.InstalledGame");
                case XboxOriginalGame: return Strings.Get("Content.Type.XboxOriginalGame");
                case GameOnDemand: return Strings.Get("Content.Type.GameOnDemand");
                case AvatarItem: return Strings.Get("Content.Type.AvatarItem");
                case Profile: return Strings.Get("Content.Type.Profile");
                case GamerPicture: return Strings.Get("Content.Type.GamerPicture");
                case Theme: return Strings.Get("Content.Type.Theme");
                case StorageDownload: return Strings.Get("Content.Type.StorageDownload");
                case XboxSavedGame: return Strings.Get("Content.Type.XboxSavedGame");
                case XboxDownload: return Strings.Get("Content.Type.XboxDownload");
                case GameDemo: return Strings.Get("Content.Type.GameDemo");
                case Video: return Strings.Get("Content.Type.Video");
                case GameTitle: return Strings.Get("Content.Type.GameTitle");
                case Installer: return Strings.Get("Content.Type.Installer");
                case GameTrailer: return Strings.Get("Content.Type.GameTrailer");
                case ArcadeTitle: return Strings.Get("Content.Type.ArcadeTitle");
                case Xna: return Strings.Get("Content.Type.Xna");
                case LicenseStore: return Strings.Get("Content.Type.LicenseStore");
                case Movie: return Strings.Get("Content.Type.Movie");
                case Tv: return Strings.Get("Content.Type.Tv");
                case MusicVideo: return Strings.Get("Content.Type.MusicVideo");
                case GameVideo: return Strings.Get("Content.Type.GameVideo");
                case PodcastVideo: return Strings.Get("Content.Type.PodcastVideo");
                case ViralVideo: return Strings.Get("Content.Type.ViralVideo");
                case CommunityGame: return Strings.Get("Content.Type.CommunityGame");
                default: return Strings.Format("Content.Type.Unknown", type.ToString("X8"));
            }
        }

        /// <summary>
        /// Videos downloaded from Xbox Live: movies, TV, music videos and a
        /// game's trailers and features. The console's dashboard lists them
        /// under its videos, not with the titles they're filed under.
        /// </summary>
        public static bool IsVideo(uint type)
        {
            switch (type)
            {
                case Video:
                case GameTrailer:
                case Movie:
                case Tv:
                case MusicVideo:
                case GameVideo:
                case PodcastVideo:
                case ViralVideo:
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Content that starts a title of its own. An original Xbox game's
        /// package starts as a Games on Demand one does: the launch request
        /// goes to the system with the package's record whatever its type.
        /// </summary>
        public static bool IsLaunchable(uint type)
        {
            switch (type)
            {
                case GameOnDemand:
                case XboxOriginalGame:
                case ArcadeTitle:
                case GameDemo:
                case GameTitle:
                case Xna:
                case CommunityGame:
                    return true;
            }
            return false;
        }
    }
}
