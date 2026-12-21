using System;
using System.Globalization;
using Silverdash360.Services;

namespace Silverdash360.Core
{
    /// <summary>
    /// The shown language's culture: how it writes numbers, dates and times. The console's .NET has no ICU, so it has
    /// only the invariant culture; this makes the language's from CultureData and has every thread use it. What a file
    /// or a protocol holds is written and read with CultureInfo.InvariantCulture, as anywhere.
    /// </summary>
    public static class Cultures
    {
        /// <summary>The clock's format: the language's own, or 24 or 12 hours in its manner.</summary>
        private static string time24 = "HH:mm", time12 = "h:mm tt";
        private static bool languageHas24 = true;

        /// <summary>Makes the language's culture the app's; before any other thread starts.</summary>
        public static void Use(string language, string country)
        {
            string[] row = RowOf(language == "en" && country != null && country != "us" && country != "ca" ? "en-gb" : language)
                           ?? RowOf(language.Split('-')[0]) ?? RowOf("en");
            // A copy of the invariant culture: one by name isn't there to be made.
            CultureInfo culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            NumberFormatInfo number = culture.NumberFormat;
            number.NumberDecimalSeparator = number.PercentDecimalSeparator = number.CurrencyDecimalSeparator = row[1];
            number.NumberGroupSeparator = number.PercentGroupSeparator = number.CurrencyGroupSeparator = row[2];
            DateTimeFormatInfo date = culture.DateTimeFormat;
            date.ShortTimePattern = row[3];
            date.LongTimePattern = row[3].Replace("mm", "mm" + row[10] + "ss");
            date.AMDesignator = row[5];
            date.PMDesignator = row[6];
            date.ShortDatePattern = row[7];
            date.LongDatePattern = row[8];
            date.DateSeparator = row[9];
            date.TimeSeparator = row[10];
            date.MonthNames = Months(row[11]);
            date.AbbreviatedMonthNames = Months(row[12]);
            date.MonthGenitiveNames = Months(row[13]);
            date.AbbreviatedMonthGenitiveNames = Months(row[14]);
            date.DayNames = row[15].Split('|');
            date.AbbreviatedDayNames = date.ShortestDayNames = row[16].Split('|');
            date.FirstDayOfWeek = (DayOfWeek)(row[17][0] - '0');
            languageHas24 = row[3].IndexOf('H') >= 0;
            time24 = languageHas24 ? row[3] : "HH:mm";
            time12 = row[4];
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.CurrentCulture = culture;
        }

        /// <summary>
        /// A time of day as the language writes it, with 24 hours where the language or the console's Time Format
        /// setting has them.
        /// </summary>
        public static string Time(DateTime time)
        {
            return time.ToString(languageHas24 || Clock24Hour() ? time24 : time12);
        }

        // The twelve months, and the empty thirteenth .NET's calendars take.
        // Whether the console, or Windows, is set to a 24-hour clock.
        private static bool Clock24Hour()
        {
#if SILVERDASH_PC
            return Languages.WindowsClock24Hour;
#else
            return ConsoleSettings.Clock24Hour();
#endif
        }

        private static string[] Months(string names)
        {
            return (names + "|").Split('|');
        }

        private static string[] RowOf(string language)
        {
            foreach (string[] row in CultureData.Rows)
            {
                if (row[0] == language)
                {
                    return row;
                }
            }
            return null;
        }
    }
}
