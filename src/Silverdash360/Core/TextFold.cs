using System.Collections.Generic;
using System.Text;

namespace Silverdash360.Core
{
    /// <summary>
    /// Text as search compares it: lower case, without accents, so "pokemon"
    /// finds "Pokémon" and "paa" or "pää" finds "Pää". The framework here has
    /// no String.Normalize, so the Latin and Greek letters with accents, the
    /// letters written as two (ß, æ, œ), Russian's ё and Ukrainian's ї and ґ are
    /// mapped by a table.
    /// </summary>
    public static class TextFold
    {
        private static readonly Dictionary<char, string> Letters = Build();

        public static string Fold(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return "";
            }
            string lower = text.ToLowerInvariant();
            StringBuilder folded = null;
            for (int i = 0; i < lower.Length; i++)
            {
                string plain;
                if (lower[i] >= 0xC0 && Letters.TryGetValue(lower[i], out plain))
                {
                    if (folded == null)
                    {
                        folded = new StringBuilder(lower.Length + 4);
                        folded.Append(lower, 0, i);
                    }
                    folded.Append(plain);
                }
                else if (folded != null)
                {
                    folded.Append(lower[i]);
                }
            }
            return folded != null ? folded.ToString() : lower;
        }

        private static Dictionary<char, string> Build()
        {
            Dictionary<char, string> letters = new Dictionary<char, string>();
            // Each plain letter, then its letters with accents (lower case).
            string[] groups =
            {
                "a àáâãäåāăą", "c çćĉċč", "d ďđð", "e èéêëēĕėęě", "g ĝğġģ", "h ĥħ", "i ìíîïĩīĭįı", "j ĵ",
                "k ķ", "l ĺļľŀł", "n ñńņňŉ", "o òóôõöøōŏő", "r ŕŗř", "s śŝşšș", "t ţťŧț", "u ùúûüũūŭůűų",
                "w ŵ", "y ýÿŷ", "z źżž",
                // Greek's accents (tonos, dialytika), and its final sigma.
                "α ά", "ε έ", "η ή", "ι ίϊΐ", "ο ό", "υ ύϋΰ", "ω ώ", "σ ς",
                // Russian's ё, written е as often as not.
                "е ё",
                // Ukrainian's ї and ґ, often typed і and г.
                "і ї", "г ґ",
            };
            foreach (string group in groups)
            {
                string plain = group.Substring(0, 1);
                foreach (char accented in group.Substring(2))
                {
                    letters[accented] = plain;
                }
            }
            letters['ß'] = "ss";
            letters['æ'] = "ae";
            letters['œ'] = "oe";
            letters['þ'] = "th";
            return letters;
        }
    }
}
