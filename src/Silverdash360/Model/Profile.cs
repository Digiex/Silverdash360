using System;
using Silverdash360.Core;

namespace Silverdash360.Model
{
    /// <summary>A signed-in profile.</summary>
    public sealed class Gamer
    {
        public uint UserIndex { get; set; }
        public ulong Xuid { get; set; }

        /// <summary>
        /// The profile's own XUID, which its content and its package are
        /// stored under; the same as <see cref="Xuid"/> unless it's signed in
        /// to LIVE.
        /// </summary>
        public ulong OfflineXuid { get; set; }
        public string Gamertag { get; set; }
        public SigninState State { get; set; }
        public int Gamerscore { get; set; }
        public int AchievementsEarned { get; set; }
        public int TitlesPlayed { get; set; }
        public string Motto { get; set; }
        public int Zone { get; set; }

        public string ZoneName
        {
            get
            {
                switch (Zone)
                {
                    case 1: return Strings.Get("Profile.Zone.Recreation");
                    case 2: return Strings.Get("Profile.Zone.Pro");
                    case 3: return Strings.Get("Profile.Zone.Family");
                    case 4: return Strings.Get("Profile.Zone.Underground");
                    default: return "";
                }
            }
        }

        public string XuidText { get { return Xuid.ToString("X16"); } }

        /// <summary>
        /// Something of the profile couldn't be read: its gamer card, its
        /// offline XUID, its played titles or its own packages. It's read
        /// again a few times, as it can be when the profile isn't ready yet.
        /// </summary>
        public bool ReadFailed { get; set; }

        /// <summary>For the log: the gamertag, sign-in state and both XUIDs.</summary>
        public string Describe()
        {
            return string.Format("{0} on controller {1}, {2}, XUID {3:X16}, offline XUID {4:X16}{5}", Gamertag, UserIndex,
                                 State, Xuid, OfflineXuid, ReadFailed ? ", not all of it read" : "");
        }
    }

    public enum SigninState
    {
        NotSignedIn = 0,
        SignedInLocally = 1,
        SignedInToLive = 2,
    }

    /// <summary>A title in the profile's played list.</summary>
    public sealed class PlayedTitle
    {
        public uint TitleId { get; set; }
        public string Name { get; set; }
        public int AchievementsTotal { get; set; }
        public int AchievementsUnlocked { get; set; }
        public int GamerscoreTotal { get; set; }
        public int GamerscoreEarned { get; set; }
        public DateTime? LastPlayed { get; set; }

        public double Progress
        {
            get { return GamerscoreTotal > 0 ? (double)GamerscoreEarned / GamerscoreTotal : 0; }
        }
    }

    /// <summary>An achievement of a title, for one profile.</summary>
    public sealed class Achievement
    {
        public uint Id { get; set; }
        public string Label { get; set; }
        public string Description { get; set; }
        public string Unachieved { get; set; }
        public uint ImageId { get; set; }
        public int Gamerscore { get; set; }
        public DateTime? Unlocked { get; set; }
        public uint Flags { get; set; }

        public bool IsUnlocked { get { return (Flags & 0x00020000) != 0 || (Flags & 0x00010000) != 0; } }

        /// <summary>Secret achievements show only their locked text.</summary>
        public bool IsSecret { get { return (Flags & 0x8) == 0; } }
    }
}
