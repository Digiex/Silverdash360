using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Model;

namespace Silverdash360.Services
{
    /// <summary>
    /// Who's playing on a PC: Steam's account, or the Windows user without
    /// Steam. What was played, for "jump back in", is by Steam's own times and
    /// by what was started from here. The console's class of this name reads
    /// its profiles.
    /// </summary>
    public sealed class ProfileService
    {
        // For a Windows user, in place of an account's ID.
        private const ulong LocalUser = 1;

        public List<Gamer> SignedIn()
        {
            return new List<Gamer> { Read(0) };
        }

        public Gamer Read(uint userIndex)
        {
            ulong id = LocalUser;
            string name = null;
            try
            {
                if (!SteamLibrary.User(out id, out name))
                {
                    id = LocalUser;
                }
            }
            catch (Exception e)
            {
                Log.Write("Steam's account can't be read: {0}", e.Message);
                id = LocalUser;
            }
            return new Gamer
            {
                Xuid = id,
                OfflineXuid = id,
                Gamertag = name ?? Environment.UserName,
                State = SigninState.SignedInLocally,
                Motto = "",
            };
        }

        /// <summary>The account's picture, or null.</summary>
        public static byte[] Picture(Gamer gamer)
        {
            return gamer.Xuid != LocalUser ? SteamLibrary.Avatar(gamer.Xuid) : null;
        }

        public List<PlayedTitle> PlayedTitles(Gamer gamer)
        {
            Dictionary<uint, DateTime> times = PcTitles.Times();
            List<PlayedTitle> played = new List<PlayedTitle>();
            try
            {
                foreach (SteamLibrary.Game game in SteamLibrary.Games())
                {
                    Add(played, PcTitles.OfSteam(game.AppId), game.LastPlayed, times);
                }
            }
            catch (Exception e)
            {
                Log.Write("Steam's played games can't be read: {0}", e.Message);
            }
            return played;
        }

        /// <summary>
        /// What was played of the titles a scan found: Steam's games in played, and the others by when they were last
        /// started from here. One that isn't there any more is left out, as it would be listed as not installed.
        /// </summary>
        internal static List<PlayedTitle> PlayedOf(List<PlayedTitle> played, IEnumerable<ExecutableItem> found)
        {
            Dictionary<uint, DateTime> times = PcTitles.Times();
            Dictionary<uint, PlayedTitle> known = played.ToDictionary(p => p.TitleId);
            List<PlayedTitle> kept = new List<PlayedTitle>();
            foreach (uint titleId in found.Select(f => f.TitleId).Distinct())
            {
                PlayedTitle title;
                if (known.TryGetValue(titleId, out title))
                {
                    kept.Add(title);
                }
                else
                {
                    Add(kept, titleId, null, times);
                }
            }
            return kept;
        }

        private static void Add(List<PlayedTitle> played, uint titleId, DateTime? last, Dictionary<uint, DateTime> times)
        {
            DateTime here;
            if (times.TryGetValue(titleId, out here) && (last == null || here > last.Value))
            {
                last = here;
            }
            if (last != null)
            {
                // The name is the title's own.
                played.Add(new PlayedTitle { TitleId = titleId, Name = "", LastPlayed = last.Value.ToLocalTime() });
            }
        }

        public List<Achievement> Achievements(Gamer gamer, uint titleId)
        {
            return new List<Achievement>();
        }

        // The console's own screens.
        public void ShowSignin() { }
        public void ShowGamerCard(Gamer gamer) { }
        public void ShowFriends(Gamer gamer) { }
    }
}
