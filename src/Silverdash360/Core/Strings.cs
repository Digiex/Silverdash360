using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
#endif

namespace Silverdash360.Core
{
    /// <summary>
    /// The text Silverdash360 shows, in the language <see cref="Languages"/>
    /// picked, as the console's own apps do it (Viaplay's
    /// Microsoft.Xbox.Samples.Video.Common.Resources.Localization): English is
    /// built into the assembly from Strings\Strings.resx, and each
    /// translation is a Strings.&lt;language&gt;.resources file beside
    /// default.xex, made from Strings\Strings.&lt;language&gt;.resx. A string a
    /// translation lacks is shown in English.
    /// </summary>
    public static class Strings
    {
        /// <summary>The language built in, which every other falls back to.</summary>
        public const string BaseLanguage = "en";

        private const string BuiltInResource = "Silverdash360.Strings.resources";

        private static Dictionary<string, string> english;
        private static Dictionary<string, string> chosen;

        /// <summary>The language the strings are in, such as "en" or "pt-br".</summary>
        public static string Language { get; private set; }

        /// <summary>Uses a language's strings, English where it has none.</summary>
        internal static void Use(string language)
        {
            Language = language ?? BaseLanguage;
            // English now, on the UI thread, as background work looks strings up too.
            english = null;
            english = English;
            chosen = Language == BaseLanguage ? null : ReadWithParent(Language);
            // An English file beside default.xex, if there's one, corrects the built-in strings.
            Dictionary<string, string> overrides = Language == BaseLanguage ? Read(BaseLanguage) : null;
            if (overrides != null && overrides.Count > 0)
            {
                chosen = overrides;
            }
        }

        /// <summary>
        /// A regional variant over its language: es-es's own strings over es's,
        /// so a variant's file has only what it says differently. Then English.
        /// </summary>
        private static Dictionary<string, string> ReadWithParent(string language)
        {
            Dictionary<string, string> own = Read(language);
            string parent = ParentOf(language);
            Dictionary<string, string> under = parent != null ? Read(parent) : null;
            if (under == null)
            {
                return own;
            }
            if (own != null)
            {
                foreach (KeyValuePair<string, string> pair in own)
                {
                    under[pair.Key] = pair.Value;
                }
            }
            return under;
        }

        /// <summary>The language a regional variant is of (es for es-es); null for a language.</summary>
        internal static string ParentOf(string language)
        {
            int dash = language.IndexOf('-');
            return dash > 0 ? language.Substring(0, dash) : null;
        }

        /// <summary>A string by its key, such as "Settings.Theme".</summary>
        public static string Get(string key)
        {
            string text;
            if (chosen != null && chosen.TryGetValue(key, out text))
            {
                return text;
            }
            if (English.TryGetValue(key, out text))
            {
                return text;
            }
            Log.Write("No string {0}", key);
            return key;
        }

        /// <summary>A string with its {0}, {1}... filled in.</summary>
        public static string Format(string key, params object[] args)
        {
            string format = Get(key);
            try
            {
                return string.Format(CultureInfo.InvariantCulture, format, args);
            }
            catch (FormatException)
            {
                Log.Write("String {0} in {1} doesn't fit its values: {2}", key, Language, format);
                return string.Format(CultureInfo.InvariantCulture, English.ContainsKey(key) ? English[key] : key, args);
            }
        }

        /// <summary>
        /// A string for a count, its {0} the count: the key's .One, .Few,
        /// .Many or .Other form, as the language's plural rule picks.
        /// </summary>
        public static string Count(string key, long count, params object[] more)
        {
            string form = key + "." + Plurals.Form(Language, count);
            if (!Has(form))
            {
                form = key + ".Other";
            }
            object[] args = new object[more.Length + 1];
            args[0] = count;
            Array.Copy(more, 0, args, 1, more.Length);
            return Format(form, args);
        }

        /// <summary>A date, as the language writes one (Format.Date).</summary>
        public static string Date(DateTime date)
        {
            return date.ToString(Get("Format.Date"), CultureInfo.InvariantCulture);
        }

        /// <summary>A date and time, as the language writes one (Format.DateTime).</summary>
        public static string DateAndTime(DateTime date)
        {
            return date.ToString(Get("Format.DateTime"), CultureInfo.InvariantCulture);
        }

        /// <summary>A string in English, whichever language is shown.</summary>
        internal static string InEnglish(string key)
        {
            string text;
            return English.TryGetValue(key, out text) ? text : key;
        }

        /// <summary>Whether the language, or English, has the key.</summary>
        public static bool Has(string key)
        {
            return (chosen != null && chosen.ContainsKey(key)) || English.ContainsKey(key);
        }

        /// <summary>The keys English has, for the debug server's check.</summary>
        internal static ICollection<string> Keys
        {
            get { return English.Keys; }
        }

        /// <summary>The keys the chosen language has, for the debug server's check.</summary>
        internal static ICollection<string> TranslatedKeys
        {
            get { return chosen != null ? chosen.Keys : (ICollection<string>)new string[0]; }
        }

        private static Dictionary<string, string> English
        {
            get
            {
                if (english == null)
                {
                    english = new Dictionary<string, string>();
                    try
                    {
                        using (Stream stream = typeof(Strings).Assembly.GetManifestResourceStream(BuiltInResource))
                        {
                            if (stream != null)
                            {
                                english = ReadSet(stream);
                            }
                            else
                            {
                                Log.Write("The built-in strings ({0}) aren't in the assembly", BuiltInResource);
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Write("The built-in strings didn't load: {0}", e.Message);
                    }
                }
                return english;
            }
        }

        /// <summary>The name of a language's file beside default.xex.</summary>
        internal static string FileOf(string language)
        {
            return "Strings." + language + ".resources";
        }

        /// <summary>A language's file beside default.xex; null when there's none.</summary>
        internal static Dictionary<string, string> Read(string language)
        {
            string path = FileOf(language);
            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }
                // Read whole, then parsed from memory: the reader takes the file a few
                // bytes at a time, and each read of a file took long enough that a
                // translation took 15 s to load in xenia, before anything is shown.
                MemoryStream memory = new MemoryStream();
                using (Stream stream = File.Open(path, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[64 * 1024];
                    int count;
                    while ((count = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        memory.Write(buffer, 0, count);
                    }
                }
                memory.Position = 0;
                return ReadSet(memory);
            }
            catch (Exception e)
            {
                Log.Write("{0} didn't load: {1}", path, e.Message);
                return null;
            }
        }

        // As the SDK's MxStringManager reads its .resources.
        private static Dictionary<string, string> ReadSet(Stream stream)
        {
            Dictionary<string, string> strings = new Dictionary<string, string>();
            using (ResourceSet set = new ResourceSet(stream))
            {
                foreach (DictionaryEntry entry in set)
                {
                    string key = entry.Key as string;
                    string value = entry.Value as string;
                    if (key != null && value != null)
                    {
                        strings[key] = value;
                    }
                }
            }
            return strings;
        }

#if !AVALONIA
        /// <summary>
        /// Strings.Key="..." in XAML: the element's text from the strings, as
        /// Viaplay's Localization.Key: a TextBlock's or a Run's Text, a
        /// button's Content, or the Text of a control that has one, such as
        /// ButtonLegend.
        /// </summary>
        public static readonly DependencyProperty KeyProperty =
            DependencyProperty.RegisterAttached("Key", typeof(string), typeof(Strings), new PropertyMetadata(null, KeyChanged));

        public static string GetKey(DependencyObject element)
        {
            return (string)element.GetValue(KeyProperty);
        }

        public static void SetKey(DependencyObject element, string value)
        {
            element.SetValue(KeyProperty, value);
        }

        private static void KeyChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
        {
            string key = e.NewValue as string;
            if (string.IsNullOrEmpty(key))
            {
                return;
            }
            string text = Get(key);
            TextBlock block = element as TextBlock;
            if (block != null)
            {
                block.Text = text;
                return;
            }
            Run run = element as Run;
            if (run != null)
            {
                run.Text = text;
                return;
            }
            ContentControl content = element as ContentControl;
            if (content != null)
            {
                content.Content = text;
                return;
            }
            PropertyInfo property = element.GetType().GetProperty("Text", typeof(string));
            if (property != null && property.CanWrite)
            {
                property.SetValue(element, text, null);
                return;
            }
            Log.Write("Strings.Key {0} is on a {1}, which has no text", key, element.GetType().Name);
        }
#endif
    }

    /// <summary>Which plural form a count takes in a language (CLDR's rules, for whole numbers).</summary>
    internal static class Plurals
    {
        public static string Form(string language, long count)
        {
            string code = (language ?? "en").ToLowerInvariant();
            int dash = code.IndexOf('-');
            string baseCode = dash > 0 ? code.Substring(0, dash) : code;
            long n = Math.Abs(count);
            long ones = n % 10;
            long tens = n % 100;
            switch (baseCode)
            {
                case "ja":
                case "ko":
                case "zh":
                case "tr":
                    return "Other";
                case "fr":
                    return n <= 1 ? "One" : "Other";
                case "pt":
                    return code == "pt-pt" ? (n == 1 ? "One" : "Other") : (n <= 1 ? "One" : "Other");
                case "pl":
                    if (n == 1) return "One";
                    return ones >= 2 && ones <= 4 && (tens < 12 || tens > 14) ? "Few" : "Many";
                case "ru":
                case "uk":
                    if (ones == 1 && tens != 11) return "One";
                    return ones >= 2 && ones <= 4 && (tens < 12 || tens > 14) ? "Few" : "Many";
                case "cs":
                case "sk":
                    if (n == 1) return "One";
                    return n >= 2 && n <= 4 ? "Few" : "Other";
                default:
                    return n == 1 ? "One" : "Other";
            }
        }
    }
}
