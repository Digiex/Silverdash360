// The Me section's text, whatever shell draws it: the signed-in gamer's card, and the titles played with their
// achievements.
using System.Collections.Generic;
using System.Linq;
using Adk360.Input;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services;

namespace Silverdash360.Lists
{
    public sealed class ProfileCard
    {
        public string Gamertag;
        public string Gamerscore;
        public string Details;
        public string Motto;

        /// <summary>The card for a gamer, or for no one signed in (gamer null).</summary>
        public static ProfileCard For(Gamer gamer)
        {
            if (gamer == null)
            {
                return new ProfileCard
                {
                    Gamertag = Strings.Get("Me.NotSignedIn"),
                    Gamerscore = "",
                    Details = ButtonNames.Get("Me.PressYToSignIn", GamePadButton.Y),
                    Motto = "",
                };
            }
            return new ProfileCard
            {
                Gamertag = gamer.Gamertag,
                Gamerscore = Strings.Format("Me.Gamerscore", gamer.Gamerscore),
                Details = Strings.Format("Me.Details",
                                         Strings.Count("Me.AchievementsEarned", gamer.AchievementsEarned),
                                         Strings.Count("Me.TitlesPlayed", gamer.TitlesPlayed),
                                         Strings.Get(gamer.State == SigninState.SignedInToLive ? "Me.XboxLive" : "Me.Offline"),
                                         gamer.ZoneName.Length > 0 ? "  ·  " + gamer.ZoneName : ""),
                Motto = gamer.Motto ?? "",
            };
        }

        /// <summary>The titles played, the last played first.</summary>
        public static List<TitleEntry> Played(Library library)
        {
            return library.Titles.Where(t => t.Played != null && t.Plugin == null).OrderByDescending(t => t.LastPlayed).ToList();
        }

        /// <summary>"3 of 12 achievements", and when it was last played.</summary>
        public static string PlayedSubtitle(TitleEntry title)
        {
            PlayedTitle p = title.Played;
            return p.LastPlayed.HasValue
                ? Strings.Format("Me.LastPlayed", Achievements(p), Strings.Date(p.LastPlayed.Value))
                : Achievements(p);
        }

        /// <summary>The gamerscore earned of the title's.</summary>
        public static string PlayedDetail(TitleEntry title)
        {
            return Strings.Format("Me.TitleGamerscore", title.Played.GamerscoreEarned, title.Played.GamerscoreTotal);
        }

        private static string Achievements(PlayedTitle p)
        {
            return Strings.Count("Me.TitleAchievements", p.AchievementsTotal, p.AchievementsUnlocked);
        }
    }
}
