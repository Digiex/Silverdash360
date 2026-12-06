using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
#if !AVALONIA
using Microsoft.Xbox;
#endif
using Silverdash360.Services;

namespace Silverdash360.Core
{
    /// <summary>
    /// Which language Silverdash360 shows. Unless the user picked one in
    /// settings, it follows the console as the console's own apps do
    /// (Viaplay, Netflix): the console's locale first for the languages the
    /// console has no menus in (Swedish, Norwegian, Danish and Finnish), then
    /// its language, as its language and country (pt-br) and then the
    /// language alone (pt), and English when there's no translation for it.
    /// The SDK's own controls (Microsoft.Xbox.Controls) follow the same
    /// language, from the runtime's Microsoft.Xbox.Strings.&lt;culture&gt;.resources
    /// or Silverdash360's own.
    /// </summary>
    public static class Languages
    {
#if AVALONIA
        // The console's language and locale from XAM, as the SDK's RuntimeHelpers gave them.
        private static class RuntimeHelpers
        {
            public static uint GetLanguage() { return Silverdash360.Native.Xam.XGetLanguage(); }
            public static uint GetLocale() { return Silverdash360.Native.Xam.XGetLocale(); }
        }

#endif
        /// <summary>The setting: a language's code, or empty to follow the console.</summary>
        public const string Setting = "language";

        public sealed class Language
        {
            /// <summary>Such as "fi" or "pt-br".</summary>
            public string Code;
            /// <summary>Its own name for itself, such as "suomi".</summary>
            public string Name;
        }

        // XC_LANGUAGE_* (RuntimeHelpers.GetLanguage) to a language.
        private static readonly Dictionary<uint, string> ConsoleLanguages = new Dictionary<uint, string>
        {
            { 1, "en" }, { 2, "ja" }, { 3, "de" }, { 4, "fr" }, { 5, "es" }, { 6, "it" }, { 7, "ko" },
            { 8, "zh-hant" }, { 9, "pt" }, { 10, "zh-hans" }, { 11, "pl" }, { 12, "ru" }, { 13, "sv" },
            { 14, "tr" }, { 15, "nb" }, { 16, "nl" }, { 17, "zh-hans" },
        };

        // XC_LOCALE_* (RuntimeHelpers.GetLocale) to its country's code.
        private static readonly string[] ConsoleCountries =
        {
            null, "au", "at", "be", "br", "ca", "cl", "cn", "co", "cz", "dk", "fi", "fr", "de", "gr", "hk",
            "hu", "in", "ie", "it", "jp", "kr", "mx", "nl", "nz", "no", "pl", "pt", "sg", "sk", "za", "es",
            "se", "ch", "tw", "gb", "us", "ru", null, "tr", "ar", "sa", "il", "ae",
        };

        // The locales whose language comes before the console's, as Viaplay
        // reads them: Sweden's and Norway's, and the countries whose language
        // the console has no menus in (Denmark, Finland, Greece, Hungary,
        // Slovakia, the Czech Republic).
        private static readonly Dictionary<uint, string> LocaleLanguages = new Dictionary<uint, string>
        {
            { 32, "sv" }, { 25, "nb" }, { 10, "da" }, { 11, "fi" }, { 14, "el" }, { 16, "hu" }, { 29, "sk" }, { 9, "cs" },
        };

        // The languages looked for beside default.xex, with their countries'
        // variants; a file for any of them is listed.
        private static readonly string[] Known =
        {
            "ar", "bg", "ca", "cs", "da", "de", "el", "en-gb", "es", "es-es", "es-mx", "et", "fi", "fr", "fr-ca", "he",
            "hr", "hu", "id", "is", "it", "ja", "ko", "lt", "lv", "nb", "nl", "pl", "pt", "pt-br", "pt-pt",
            "ro", "ru", "sk", "sl", "sr", "sv", "th", "tr", "uk", "vi", "zh-hans", "zh-hant", "zh",
            // tools/strings.py pseudo's test language.
            "qps",
        };

        // The SDK's cultures for a language that has no country: its files
        // are named for one (Microsoft.Xbox.Strings.fi-fi.resources).
        private static readonly Dictionary<string, string> SdkCountries = new Dictionary<string, string>
        {
            { "en", "us" }, { "es", "mx" }, { "ja", "jp" }, { "ko", "kr" }, { "da", "dk" }, { "sv", "se" }, { "nb", "no" },
            { "pt", "br" }, { "cs", "cz" }, { "el", "gr" }, { "uk", "ua" }, { "he", "il" }, { "zh-hant", "hk" },
            { "zh-hans", "cn" }, { "zh", "hk" },
        };

        private const string SdkStrings = "Microsoft.Xbox.Strings.";

        private static bool started;

        /// <summary>The language picked in settings, or null to follow the console.</summary>
        public static string Picked { get; private set; }

        /// <summary>The language the console's settings give, whether or not there's a translation.</summary>
        public static string ConsoleLanguage { get; private set; }

        /// <summary>The console's country, such as "fi"; null when it's unknown.</summary>
        public static string ConsoleCountry { get; private set; }

        /// <summary>
        /// Picks the language at the start, before anything is shown: the
        /// setting, read straight from the settings file, as the rest of the
        /// settings load later.
        /// </summary>
        public static void Start()
        {
            if (started)
            {
                return;
            }
            started = true;
            ReadConsole();
            string picked = null;
            try
            {
                picked = Settings.ReadNow(Setting);
            }
            catch (Exception e)
            {
                Log.Write("The language setting wasn't read: {0}", e.Message);
            }
            Picked = string.IsNullOrEmpty(picked) ? null : picked.ToLowerInvariant();
            string language = Resolve(Picked);
            Strings.Use(language);
            string sdk = UseForControls(language);
            Log.Write("Language {0} (picked {1}; the console's {2}, country {3}; controls {4})", language,
                      Picked ?? "none", ConsoleLanguage ?? "unknown", ConsoleCountry ?? "unknown", sdk);
        }

        // The font for Simplified Chinese, which the runtime's fonts (Xbox TC,
        // Xbox JK) lack many characters of: Noto Sans SC, cut down to the
        // characters the strings use (tools/cjk_font.py).
        private const string SimplifiedChineseFont = "/Silverdash360;component/Assets/Fonts/NotoSansSC-Silverdash360.ttf#Noto Sans SC";

        // The font for Traditional Chinese: the runtime's default font is Segoe
        // Xbox with Xbox JK for what it hasn't, and Xbox JK lacks some
        // Traditional Chinese characters Xbox TC has (tools/strings.py check).
        private const string TraditionalChineseFont = "Segoe Xbox Regular, Xbox TC";

        // The font for Turkish: Segoe Xbox has no ğ, Ğ or İ, which come from
        // Silverdash360 Latin, cut down from Selawik (tools/latin_font.py).
        private const string LatinFont = "Segoe Xbox Regular, /Silverdash360;component/Assets/Fonts/Silverdash360Latin.ttf#Silverdash360 Latin, Xbox JK";

#if !AVALONIA
        /// <summary>
        /// The font for the language, on the frame every page and its text are
        /// in, when the runtime's default doesn't have its characters.
        /// </summary>
        public static void UseFont(System.Windows.Controls.Control frame)
        {
            string font = Strings.Language == "zh-hans" ? SimplifiedChineseFont
                        : Strings.Language == "zh-hant" ? TraditionalChineseFont
                        : Strings.Language == "tr" ? LatinFont
                        : null;
            if (font == null)
            {
                return;
            }
            try
            {
                frame.FontFamily = new System.Windows.Media.FontFamily(font);
            }
            catch (Exception e)
            {
                Log.Write("The font {0} wasn't used: {1}", font, e.Message);
            }
        }
#endif

        /// <summary>The language shown: the picked one if it's there, else the console's.</summary>
        public static string Resolve(string picked)
        {
            if (picked != null && (picked == Strings.BaseLanguage || File.Exists(Strings.FileOf(picked))))
            {
                return picked;
            }
            return ForConsole();
        }

        /// <summary>The language that following the console gives.</summary>
        public static string ForConsole()
        {
            foreach (string candidate in ConsoleCandidates())
            {
                if (candidate == Strings.BaseLanguage || File.Exists(Strings.FileOf(candidate)))
                {
                    return candidate;
                }
            }
            return Strings.BaseLanguage;
        }

        // The console's languages, best first: the locale's own (fi), then
        // the menus' language with the country (pt-br), then alone (pt).
        private static IEnumerable<string> ConsoleCandidates()
        {
            List<string> candidates = new List<string>();
            uint locale = SafeLocale();
            string localeLanguage;
            if (LocaleLanguages.TryGetValue(locale, out localeLanguage))
            {
                candidates.Add(localeLanguage);
            }
            if (ConsoleLanguage != null)
            {
                if (ConsoleCountry != null && ConsoleLanguage.IndexOf('-') < 0)
                {
                    candidates.Add(ConsoleLanguage + "-" + ConsoleCountry);
                }
                candidates.Add(ConsoleLanguage);
                int dash = ConsoleLanguage.IndexOf('-');
                if (dash > 0)
                {
                    candidates.Add(ConsoleLanguage.Substring(0, dash));
                }
            }
            return candidates.Distinct();
        }

        private static void ReadConsole()
        {
            uint language = 0;
            try
            {
                language = RuntimeHelpers.GetLanguage();
            }
            catch (Exception e)
            {
                Log.Write("The console's language wasn't read: {0}", e.Message);
            }
            string code;
            ConsoleLanguage = ConsoleLanguages.TryGetValue(language, out code) ? code : null;
            uint locale = SafeLocale();
            ConsoleCountry = locale < ConsoleCountries.Length ? ConsoleCountries[locale] : null;
        }

        private static uint SafeLocale()
        {
            try
            {
                return RuntimeHelpers.GetLocale();
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// <summary>
        /// The languages there's a translation for, English first, then by
        /// their own names.
        /// </summary>
        public static List<Language> Available()
        {
            List<Language> found = new List<Language>();
            foreach (string code in Known)
            {
                if (File.Exists(Strings.FileOf(code)))
                {
                    found.Add(new Language { Code = code, Name = NameOf(code) });
                }
            }
            found = found.OrderBy(l => l.Name, StringComparer.OrdinalIgnoreCase).ToList();
            found.Insert(0, new Language { Code = Strings.BaseLanguage, Name = NameOf(Strings.BaseLanguage) });
            return found;
        }

        /// <summary>A language's name for itself, from its own file's Language.Name.</summary>
        public static string NameOf(string code)
        {
            if (code == Strings.Language)
            {
                return Strings.Get("Language.Name");
            }
            if (code == Strings.BaseLanguage)
            {
                return Strings.InEnglish("Language.Name");
            }
            Dictionary<string, string> strings = Strings.Read(code);
            string name;
            return strings != null && strings.TryGetValue("Language.Name", out name) && name.Length > 0 ? name : code;
        }

        /// <summary>
        /// Saves the language picked (null to follow the console) at once,
        /// as Silverdash360 starts again to show it; whether that changes the
        /// language shown.
        /// </summary>
        public static bool Pick(string code)
        {
            string before = Strings.Language;
            Picked = code;
            Settings.Set(Setting, code ?? "");
            Settings.SaveNow();
            return Resolve(code) != before;
        }

        // The SDK's controls in the culture of the language, the console's
        // country first: their strings are Microsoft.Xbox.Strings.<culture>.resources,
        // the runtime's or Silverdash360's own; en-us when there's none.
        private static string UseForControls(string language)
        {
            string culture = SdkCulture(language, SdkStrings);
#if AVALONIA
            // No SDK controls to tell: the kit's take their text from the app.
            return culture;
#else
            try
            {
                Microsoft.Xbox.Controls.Localization.Culture = RuntimeHelpers.CreateCustomCultureInfoForResources(culture);
            }
            catch (Exception e)
            {
                Log.Write("The controls' language wasn't set: {0}", e.Message);
            }
            return culture;
#endif
        }

        private static string SdkCulture(string language, string prefix)
        {
            List<string> candidates = new List<string>();
            if (language.IndexOf('-') > 0 && !language.StartsWith("zh-"))
            {
                candidates.Add(language);
            }
            string baseCode = language.IndexOf('-') > 0 && !language.StartsWith("zh-") ? language.Substring(0, language.IndexOf('-')) : language;
            string bare = baseCode.StartsWith("zh") ? "zh" : baseCode;
            if (ConsoleCountry != null)
            {
                candidates.Add(bare + "-" + ConsoleCountry);
            }
            string country;
            candidates.Add(bare + "-" + (SdkCountries.TryGetValue(baseCode, out country) ? country : bare));
            foreach (string candidate in candidates)
            {
                if (File.Exists(prefix + candidate + ".resources"))
                {
                    return candidate;
                }
            }
            return "en-us";
        }
    }
}
