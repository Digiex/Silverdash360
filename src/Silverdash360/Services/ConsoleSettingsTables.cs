using Silverdash360.Core;

namespace Silverdash360.Services
{
    /// <summary>
    /// The Xbox Dashboard's lists for Console Settings (dash 2.0.17559): its time
    /// zones (0x9295C440) with what each writes to user settings 1 to 7, its
    /// locales (0x92021720) with the country XamSetCountry takes, and its
    /// language lists by game region, in the order it shows them.
    /// </summary>
    internal static class ConsoleSettingsTables
    {
        internal sealed class Zone
        {
            public string Name;
            /// <summary>Minutes added to local time for UTC (setting 1).</summary>
            public int Bias;
            /// <summary>The first four characters of the standard and daylight names (settings 2 and 3).</summary>
            public uint StandardName, DaylightName;
            /// <summary>When standard and daylight time start: month, week (5 the last), day of the week, hour (settings 4 and 5).</summary>
            public uint StandardDate, DaylightDate;
            /// <summary>Settings 6 and 7.</summary>
            public int StandardBias, DaylightBias;
            public bool UsesDaylightSaving;
        }

        internal sealed class Language
        {
            public string Name;
            /// <summary>User setting 9.</summary>
            public uint Value;
            /// <summary>Xbox setting 7, the keyboard, for the input method variants; 0 for none.</summary>
            public ushort Keyboard;
        }

        public static readonly Zone[] Zones =
        {
            new Zone { Name = Strings.Get("Console.Zone.Tokelau"), Bias = 720, StandardName = 0x49444C57, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Samoa"), Bias = 660, StandardName = 0x4E540000, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Hawaii"), Bias = 600, StandardName = 0x48535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Alaska"), Bias = 540, StandardName = 0x59535400, DaylightName = 0x59445400, StandardDate = 0x0B010002, DaylightDate = 0x03020002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.PacificUSCanada"), Bias = 480, StandardName = 0x50535400, DaylightName = 0x50445400, StandardDate = 0x0B010002, DaylightDate = 0x03020002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.BajaCalifornia"), Bias = 480, StandardName = 0x5053544D, DaylightName = 0x5044544D, StandardDate = 0x0A050002, DaylightDate = 0x04010002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Arizona"), Bias = 420, StandardName = 0x414D5354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.MountainUSCanada"), Bias = 420, StandardName = 0x4D535400, DaylightName = 0x4D445400, StandardDate = 0x0B010002, DaylightDate = 0x03020002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Chihuahua"), Bias = 420, StandardName = 0x4D53544D, DaylightName = 0x4D44544D, StandardDate = 0x0A050002, DaylightDate = 0x04010002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.CentralAmerica"), Bias = 360, StandardName = 0x43415354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.CentralUSCanada"), Bias = 360, StandardName = 0x43535400, DaylightName = 0x43445400, StandardDate = 0x0B010002, DaylightDate = 0x03020002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.MexicoCity"), Bias = 360, StandardName = 0x4D535400, DaylightName = 0x4D445400, StandardDate = 0x0A050002, DaylightDate = 0x04010002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Saskatchewan"), Bias = 360, StandardName = 0x43435354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.EasternUSCanada"), Bias = 300, StandardName = 0x45535400, DaylightName = 0x45445400, StandardDate = 0x0B010002, DaylightDate = 0x03020002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Bogota"), Bias = 300, StandardName = 0x53505354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Caracas"), Bias = 270, StandardName = 0x53575354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.AtlanticUSCanada"), Bias = 240, StandardName = 0x41535400, DaylightName = 0x41445400, StandardDate = 0x0B010002, DaylightDate = 0x03020002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Santiago"), Bias = 240, StandardName = 0x50535354, DaylightName = 0x50534454, StandardDate = 0x03020600, DaylightDate = 0x0A020600, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Newfoundland"), Bias = 210, StandardName = 0x4E535400, DaylightName = 0x4E445400, StandardDate = 0x0B010002, DaylightDate = 0x03020002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Brasilia"), Bias = 180, StandardName = 0x45535354, DaylightName = 0x45534454, StandardDate = 0x02020600, DaylightDate = 0x0A030600, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.BuenosAires"), Bias = 180, StandardName = 0x53455354, DaylightName = 0x53454454, StandardDate = 0x03020600, DaylightDate = 0x0A030600, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Greenland"), Bias = 180, StandardName = 0x47535400, DaylightName = 0x47445400, StandardDate = 0x0A050002, DaylightDate = 0x04010002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.MidAtlantic"), Bias = 120, StandardName = 0x4D415354, DaylightName = 0x4D414454, StandardDate = 0x09050002, DaylightDate = 0x03050002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Azores"), Bias = 60, StandardName = 0x41535400, DaylightName = 0x41445400, StandardDate = 0x0A050003, DaylightDate = 0x03050002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.CapeVerdeIs"), Bias = 60, StandardName = 0x57415400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Casablanca"), Bias = 0, StandardName = 0x47535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.London"), Bias = 0, StandardName = 0x474D5400, DaylightName = 0x42535400, StandardDate = 0x0A050002, DaylightDate = 0x03050001, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Berlin"), Bias = -60, StandardName = 0x57455354, DaylightName = 0x57454454, StandardDate = 0x0A050003, DaylightDate = 0x03050002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Belgrade"), Bias = -60, StandardName = 0x43455354, DaylightName = 0x43454454, StandardDate = 0x0A050003, DaylightDate = 0x03050002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.ParisMadrid"), Bias = -60, StandardName = 0x52535400, DaylightName = 0x52445400, StandardDate = 0x0A050003, DaylightDate = 0x03050002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Sarajevo"), Bias = -60, StandardName = 0x53435354, DaylightName = 0x53434454, StandardDate = 0x0A050003, DaylightDate = 0x03050002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.WCentralAfrica"), Bias = -60, StandardName = 0x57415354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Athens"), Bias = -120, StandardName = 0x47545354, DaylightName = 0x47544454, StandardDate = 0x0A050003, DaylightDate = 0x03050002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Bucharest"), Bias = -120, StandardName = 0x45455354, DaylightName = 0x45454454, StandardDate = 0x09050001, DaylightDate = 0x03050000, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Cairo"), Bias = -120, StandardName = 0x45535400, DaylightName = 0x45445400, StandardDate = 0x09050302, DaylightDate = 0x05010502, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Pretoria"), Bias = -120, StandardName = 0x53415354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Helsinki"), Bias = -120, StandardName = 0x464C5354, DaylightName = 0x464C4454, StandardDate = 0x0A050004, DaylightDate = 0x03050003, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Kaliningrad"), Bias = -120, StandardName = 0x55535A31, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Jerusalem"), Bias = -120, StandardName = 0x4A535400, DaylightName = 0x4A445400, StandardDate = 0x09050002, DaylightDate = 0x03050502, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Baghdad"), Bias = -180, StandardName = 0x41535400, DaylightName = 0x41445400, StandardDate = 0x0A010004, DaylightDate = 0x04010003, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Kuwait"), Bias = -180, StandardName = 0x41535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Nairobi"), Bias = -180, StandardName = 0x45415354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Moscow"), Bias = -180, StandardName = 0x4D534B00, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Tehran"), Bias = -210, StandardName = 0x49535400, DaylightName = 0x49445400, StandardDate = 0x09030100, DaylightDate = 0x03030600, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.AbuDhabi"), Bias = -240, StandardName = 0x41535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Baku"), Bias = -240, StandardName = 0x43535400, DaylightName = 0x43445400, StandardDate = 0x0A050003, DaylightDate = 0x03050002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Samara"), Bias = -240, StandardName = 0x53414D54, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Kabul"), Bias = -270, StandardName = 0x41535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Islamabad"), Bias = -300, StandardName = 0x57415354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Ekaterinburg"), Bias = -300, StandardName = 0x454B5354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.NewDelhi"), Bias = -330, StandardName = 0x49535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Kathmandu"), Bias = -345, StandardName = 0x4E535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Almaty"), Bias = -360, StandardName = 0x4E435354, DaylightName = 0x4E434454, StandardDate = 0x0A050003, DaylightDate = 0x03050002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Dhaka"), Bias = -360, StandardName = 0x43415354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.SriLanka"), Bias = -360, StandardName = 0x53525354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Omsk"), Bias = -360, StandardName = 0x4F4D5354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Yangon"), Bias = -390, StandardName = 0x4D535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Bangkok"), Bias = -420, StandardName = 0x53415354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Krasnoyarsk"), Bias = -420, StandardName = 0x4E415354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Beijing"), Bias = -480, StandardName = 0x43535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.HongKongSAR"), Bias = -480, StandardName = 0x484B5354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Singapore"), Bias = -480, StandardName = 0x4D505354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Perth"), Bias = -480, StandardName = 0x41575354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Taipei"), Bias = -480, StandardName = 0x54535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Irkutsk"), Bias = -480, StandardName = 0x4E455354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Tokyo"), Bias = -540, StandardName = 0x54535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Seoul"), Bias = -540, StandardName = 0x4B535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Yakutsk"), Bias = -540, StandardName = 0x594B5354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Adelaide"), Bias = -570, StandardName = 0x41435354, DaylightName = 0x41434454, StandardDate = 0x04010003, DaylightDate = 0x0A010002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Darwin"), Bias = -570, StandardName = 0x41435354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Brisbane"), Bias = -600, StandardName = 0x41455354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Sydney"), Bias = -600, StandardName = 0x41455354, DaylightName = 0x41454454, StandardDate = 0x04010003, DaylightDate = 0x0A010002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Guam"), Bias = -600, StandardName = 0x57505354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Hobart"), Bias = -600, StandardName = 0x54535400, DaylightName = 0x54445400, StandardDate = 0x04010003, DaylightDate = 0x0A010002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.Vladivostok"), Bias = -600, StandardName = 0x56535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Srednekolymsk"), Bias = -660, StandardName = 0x53524554, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.SolomonIslands"), Bias = -660, StandardName = 0x43505354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Kamchatka"), Bias = -720, StandardName = 0x50455454, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Magadan"), Bias = -720, StandardName = 0x4D475354, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Auckland"), Bias = -720, StandardName = 0x4E5A5354, DaylightName = 0x4E5A4454, StandardDate = 0x04010003, DaylightDate = 0x09050002, StandardBias = 0, DaylightBias = -60, UsesDaylightSaving = true },
            new Zone { Name = Strings.Get("Console.Zone.FijiIslands"), Bias = -720, StandardName = 0x46535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Nukualofa"), Bias = -780, StandardName = 0x54535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
            new Zone { Name = Strings.Get("Console.Zone.Kiribati"), Bias = -840, StandardName = 0x4B535400, DaylightName = 0x00000000, StandardDate = 0x00000000, DaylightDate = 0x00000000, StandardBias = 0, DaylightBias = 0, UsesDaylightSaving = false },
        };

        /// <summary>Each locale's name and the country byte XamSetCountry takes.</summary>
        public static readonly KeyValuePairs Countries = new KeyValuePairs
        {
            { Strings.Get("Console.Country.Argentina"), 4 },
            { Strings.Get("Console.Country.Australia"), 6 },
            { Strings.Get("Console.Country.Austria"), 5 },
            { Strings.Get("Console.Country.Belgium"), 8 },
            { Strings.Get("Console.Country.Brazil"), 13 },
            { Strings.Get("Console.Country.Canada"), 16 },
            { Strings.Get("Console.Country.Chile"), 19 },
            { Strings.Get("Console.Country.Colombia"), 21 },
            { Strings.Get("Console.Country.CzechRepublic"), 23 },
            { Strings.Get("Console.Country.Denmark"), 25 },
            { Strings.Get("Console.Country.Finland"), 32 },
            { Strings.Get("Console.Country.France"), 34 },
            { Strings.Get("Console.Country.Germany"), 24 },
            { Strings.Get("Console.Country.Greece"), 37 },
            { Strings.Get("Console.Country.HongKongSAR"), 39 },
            { Strings.Get("Console.Country.Hungary"), 42 },
            { Strings.Get("Console.Country.India"), 46 },
            { Strings.Get("Console.Country.Ireland"), 44 },
            { Strings.Get("Console.Country.Israel"), 45 },
            { Strings.Get("Console.Country.Italy"), 50 },
            { Strings.Get("Console.Country.Japan"), 53 },
            { Strings.Get("Console.Country.Korea"), 56 },
            { Strings.Get("Console.Country.Mexico"), 71 },
            { Strings.Get("Console.Country.Netherlands"), 74 },
            { Strings.Get("Console.Country.NewZealand"), 76 },
            { Strings.Get("Console.Country.Norway"), 75 },
            { Strings.Get("Console.Country.Poland"), 82 },
            { Strings.Get("Console.Country.Portugal"), 84 },
            { Strings.Get("Console.Country.Russia"), 88 },
            { Strings.Get("Console.Country.SaudiArabia"), 89 },
            { Strings.Get("Console.Country.Singapore"), 91 },
            { Strings.Get("Console.Country.Slovakia"), 93 },
            { Strings.Get("Console.Country.SouthAfrica"), 109 },
            { Strings.Get("Console.Country.Spain"), 31 },
            { Strings.Get("Console.Country.Sweden"), 90 },
            { Strings.Get("Console.Country.Switzerland"), 18 },
            { Strings.Get("Console.Country.Taiwan"), 101 },
            { Strings.Get("Console.Country.Turkey"), 99 },
            { Strings.Get("Console.Country.UnitedArabEmirates"), 1 },
            { Strings.Get("Console.Country.UnitedKingdom"), 35 },
            { Strings.Get("Console.Country.UnitedStates"), 103 },
            { Strings.Get("Console.Country.Other"), 111 },
        };

        /// <summary>The language lists, by the set XGetGameRegion picks (0x92285E40).</summary>
        public static readonly Language[][] Languages =
        {
            new[]
            {
                new Language { Name = "English", Value = 1, Keyboard = 0 },
                new Language { Name = "Deutsch", Value = 3, Keyboard = 0 },
                new Language { Name = "Español", Value = 5, Keyboard = 0 },
                new Language { Name = "Français", Value = 4, Keyboard = 0 },
                new Language { Name = "Italiano", Value = 6, Keyboard = 0 },
                new Language { Name = "Nederlands", Value = 16, Keyboard = 0 },
                new Language { Name = "Norsk (Bokmål)", Value = 15, Keyboard = 0 },
                new Language { Name = "Polski", Value = 11, Keyboard = 0 },
                new Language { Name = "Português", Value = 9, Keyboard = 0 },
                new Language { Name = "Pусский", Value = 12, Keyboard = 0 },
                new Language { Name = "Svenska", Value = 13, Keyboard = 0 },
                new Language { Name = "Türkçe", Value = 14, Keyboard = 0 },
                new Language { Name = "日本語 (スマート フォン式入力)", Value = 2, Keyboard = 5 },
                new Language { Name = "日本語 (50 音入力)", Value = 2, Keyboard = 6 },
                new Language { Name = "한국어", Value = 7, Keyboard = 0 },
                new Language { Name = "中文(繁體-英文)", Value = 8, Keyboard = 2 },
                new Language { Name = "中文(繁體-注音)", Value = 8, Keyboard = 3 },
                new Language { Name = "中文(繁體-倉頡)", Value = 8, Keyboard = 4 },
                new Language { Name = "中文(简体)", Value = 17, Keyboard = 0 },
            },
            new[]
            {
                new Language { Name = "日本語 (スマート フォン式入力)", Value = 2, Keyboard = 5 },
                new Language { Name = "日本語 (50 音入力)", Value = 2, Keyboard = 6 },
                new Language { Name = "한국어", Value = 7, Keyboard = 0 },
                new Language { Name = "中文(繁體-英文)", Value = 8, Keyboard = 2 },
                new Language { Name = "中文(繁體-注音)", Value = 8, Keyboard = 3 },
                new Language { Name = "中文(繁體-倉頡)", Value = 8, Keyboard = 4 },
                new Language { Name = "中文(简体)", Value = 17, Keyboard = 0 },
                new Language { Name = "English", Value = 1, Keyboard = 0 },
                new Language { Name = "Deutsch", Value = 3, Keyboard = 0 },
                new Language { Name = "Español", Value = 5, Keyboard = 0 },
                new Language { Name = "Français", Value = 4, Keyboard = 0 },
                new Language { Name = "Italiano", Value = 6, Keyboard = 0 },
                new Language { Name = "Nederlands", Value = 16, Keyboard = 0 },
                new Language { Name = "Norsk (Bokmål)", Value = 15, Keyboard = 0 },
                new Language { Name = "Polski", Value = 11, Keyboard = 0 },
                new Language { Name = "Português", Value = 9, Keyboard = 0 },
                new Language { Name = "Pусский", Value = 12, Keyboard = 0 },
                new Language { Name = "Svenska", Value = 13, Keyboard = 0 },
                new Language { Name = "Türkçe", Value = 14, Keyboard = 0 },
            },
            new[]
            {
                new Language { Name = "한국어", Value = 7, Keyboard = 0 },
                new Language { Name = "日本語 (スマート フォン式入力)", Value = 2, Keyboard = 5 },
                new Language { Name = "日本語 (50 音入力)", Value = 2, Keyboard = 6 },
                new Language { Name = "中文(繁體-英文)", Value = 8, Keyboard = 2 },
                new Language { Name = "中文(繁體-注音)", Value = 8, Keyboard = 3 },
                new Language { Name = "中文(繁體-倉頡)", Value = 8, Keyboard = 4 },
                new Language { Name = "中文(简体)", Value = 17, Keyboard = 0 },
                new Language { Name = "English", Value = 1, Keyboard = 0 },
                new Language { Name = "Deutsch", Value = 3, Keyboard = 0 },
                new Language { Name = "Español", Value = 5, Keyboard = 0 },
                new Language { Name = "Français", Value = 4, Keyboard = 0 },
                new Language { Name = "Italiano", Value = 6, Keyboard = 0 },
                new Language { Name = "Nederlands", Value = 16, Keyboard = 0 },
                new Language { Name = "Norsk (Bokmål)", Value = 15, Keyboard = 0 },
                new Language { Name = "Polski", Value = 11, Keyboard = 0 },
                new Language { Name = "Português", Value = 9, Keyboard = 0 },
                new Language { Name = "Pусский", Value = 12, Keyboard = 0 },
                new Language { Name = "Svenska", Value = 13, Keyboard = 0 },
                new Language { Name = "Türkçe", Value = 14, Keyboard = 0 },
            },
            new[]
            {
                new Language { Name = "中文(简体)", Value = 17, Keyboard = 0 },
                new Language { Name = "中文(繁體-英文)", Value = 8, Keyboard = 2 },
                new Language { Name = "中文(繁體-注音)", Value = 8, Keyboard = 3 },
                new Language { Name = "中文(繁體-倉頡)", Value = 8, Keyboard = 4 },
                new Language { Name = "日本語 (スマート フォン式入力)", Value = 2, Keyboard = 5 },
                new Language { Name = "日本語 (50 音入力)", Value = 2, Keyboard = 6 },
                new Language { Name = "한국어", Value = 7, Keyboard = 0 },
                new Language { Name = "English", Value = 1, Keyboard = 0 },
                new Language { Name = "Deutsch", Value = 3, Keyboard = 0 },
                new Language { Name = "Español", Value = 5, Keyboard = 0 },
                new Language { Name = "Français", Value = 4, Keyboard = 0 },
                new Language { Name = "Italiano", Value = 6, Keyboard = 0 },
                new Language { Name = "Nederlands", Value = 16, Keyboard = 0 },
                new Language { Name = "Norsk (Bokmål)", Value = 15, Keyboard = 0 },
                new Language { Name = "Polski", Value = 11, Keyboard = 0 },
                new Language { Name = "Português", Value = 9, Keyboard = 0 },
                new Language { Name = "Pусский", Value = 12, Keyboard = 0 },
                new Language { Name = "Svenska", Value = 13, Keyboard = 0 },
                new Language { Name = "Türkçe", Value = 14, Keyboard = 0 },
            },
        };
    }

    /// <summary>Names with numbers, in order.</summary>
    internal sealed class KeyValuePairs : System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, int>>
    {
        public void Add(string key, int value)
        {
            Add(new System.Collections.Generic.KeyValuePair<string, int>(key, value));
        }
    }
}
