using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Silverdash360.Core;
using Silverdash360.Native;
using Silverlight360;

namespace Silverdash360.Services
{
    /// <summary>How a console setting takes effect once it's changed.</summary>
    public enum SettingEffect
    {
        /// <summary>At once.</summary>
        Now,
        /// <summary>When Silverdash360 starts again, which it does at once.</summary>
        RestartDashboard,
        /// <summary>
        /// When Silverdash360 starts again, which it does at once, and kept
        /// only if confirmed then: the display may show nothing.
        /// </summary>
        TestDisplay,
        /// <summary>When the console restarts, which it does at once.</summary>
        RestartConsole,
        /// <summary>The next time the console starts.</summary>
        NextStart,
        /// <summary>A field of a page's own, taken when the page is done (Date and Time's).</summary>
        Draft,
        /// <summary>
        /// A display setting shown at once, while Silverdash360 runs; where
        /// the display can't change while it runs, when it starts again,
        /// which it does at once.
        /// </summary>
        ChangeDisplay,
    }

    /// <summary>A choice of a console setting: what it's called and the value stored.</summary>
    public sealed class SettingChoice
    {
        public string Name;
        public uint Value;
        /// <summary>Shown greyed and not taken, as a resolution the display doesn't take.</summary>
        public bool Unavailable;
        /// <summary>The text beside the setting when this is chosen, if not its name.</summary>
        public string Label;
        /// <summary>What A does in place of taking the value, as Custom... asks for a name.</summary>
        public Action<ISettingHost> Run;
        /// <summary>For a resolution: interlaced, as 1080i.</summary>
        public bool Interlaced;
    }

    /// <summary>What a setting's action asks of the page showing it.</summary>
    public interface ISettingHost
    {
        /// <summary>
        /// The console's keyboard; done is called with what was typed, unless it was cancelled: as it was typed, so
        /// with the spaces at its ends, and empty when nothing was.
        /// </summary>
        void Ask(string title, string description, string text, Action<string> done);
        void Status(string text);
        /// <summary>Shows the settings again, as they are now.</summary>
        void Refresh();
        void Back();
        /// <summary>The Xbox Dashboard's message box: yes is called on Yes, nothing on No.</summary>
        void Confirm(string title, string text, Action yes);
    }

    /// <summary>
    /// An item of the Xbox Dashboard's Console Settings: a setting with
    /// choices, an action (<see cref="Run"/>) or a page of its own
    /// (<see cref="Opens"/>).
    /// </summary>
    public sealed class ConsoleSetting
    {
        /// <summary>The page it's on: one of <see cref="ConsoleSettings.Categories"/>, or a page an item opens.</summary>
        public string Group;
        public string Title;
        public string Description;
        public SettingEffect Effect;
        public List<SettingChoice> Choices;
        /// <summary>The value stored now.</summary>
        public Func<uint> Read;
        /// <summary>Stores a choice's value and does what takes it into use at once, if anything.</summary>
        public Action<uint> Write;
        /// <summary>The text beside it, when that isn't a choice's name.</summary>
        public Func<string> Value;
        /// <summary>Why it can't be changed now, or null when it can.</summary>
        public Func<string> Disabled;
        /// <summary>The page it opens.</summary>
        public string Opens;
        /// <summary>Done first when its page opens.</summary>
        public Action OnOpen;
        /// <summary>What A does, for an item that isn't a choice.</summary>
        public Action<ISettingHost> Run;
        /// <summary>A question asked before a choice is taken, as the Xbox Dashboard's restart questions.</summary>
        public string Confirm;
        /// <summary>A name that's the same in every language, for a setting on trial across a start; the title when null.</summary>
        public string Id;

        public SettingChoice Current()
        {
            if (Choices == null || Read == null)
            {
                return null;
            }
            uint value = Read();
            return Choices.FirstOrDefault(c => c.Value == value);
        }

        public string ValueText()
        {
            if (Value != null)
            {
                return Value();
            }
            if (Choices == null)
            {
                return "";
            }
            SettingChoice current = Current();
            return current == null ? Strings.Get("Console.Value.Other") : current.Label ?? current.Name;
        }

        /// <summary>For HDTV Settings: the AV pack and its screen size setting, which a trial tries timings for.</summary>
        public uint ResolutionPack = uint.MaxValue;
    }

    /// <summary>
    /// The Xbox Dashboard's Console Settings (2.0.17559), its pages, items
    /// and choices in its order, read and written as it does: XConfig
    /// settings in the user (3) and Xbox (7) categories, the video driver's
    /// options, the speaker setup, the clock and the system controller.
    /// The Xbox Dashboard resets its own display to take a video setting into
    /// use; Silverdash360 starts again instead. Connected Devices, System Info
    /// and Console Name, 3D aside the rest of what it has, aren't here.
    /// </summary>
    public static class ConsoleSettings
    {
        private const ushort User = XConfig.UserCategory;
        private const ushort Xbox = XConfig.XboxCategory;

        // User settings.
        private const ushort ZoneBias = 0x01;
        private const ushort ZoneStandardName = 0x02;
        private const ushort ZoneDaylightName = 0x03;
        private const ushort ZoneStandardDate = 0x04;
        private const ushort ZoneDaylightDate = 0x05;
        private const ushort ZoneStandardBias = 0x06;
        private const ushort ZoneDaylightBias = 0x07;
        private const ushort LanguageSetting = 0x09;
        private const ushort VideoFlags = 0x0A;
        private const ushort AudioFlags = 0x0B;
        private const ushort RetailFlags = 0x0C;
        private const ushort Country = 0x0E;
        private const ushort HdmiSize = 0x13;
        private const ushort ComponentSize = 0x14;
        private const ushort VgaSize = 0x15;
        private const ushort ReferenceLevels = 0x29;
        private const ushort VideoOptions = 0x2C;

        // Xbox settings.
        private const ushort ScreenSaver = 0x01;
        private const ushort AutoOff = 0x02;
        private const ushort AutoPlay = 0x06;
        private const ushort Keyboard = 0x07;
        private const ushort XboxFlags = 0x0B;
        private const ushort TvSize = 0x0D;

        // Video flags.
        private const uint Widescreen = 0x10000;
        private const uint Letterbox = 0x100000;
        private const uint Pal60 = 0x400000;

        // Retail flags.
        private const uint DaylightSavingOff = 0x2;
        private const uint Clock24 = 0x8;
        private const uint SoundEffectsMuted = 0x100;
        private const uint StartupDisc = 0x2000;
        private const uint StartupMediaCenter = 0x20000;
        private const uint BackgroundDownloads = 0x10000;

        // Xbox flags.
        private const uint RatingsSound = 0x1;
        private const uint AutoDownloads = 0x8;

        // AV packs (HalGetCurrentAVPack).
        private const uint PackComponentSd = 0;
        private const uint PackOther = 2;
        private const uint PackComponent = 3;
        private const uint PackHdmiAudio = 4;
        private const uint PackVga = 6;
        private const uint PackHdmi = 8;

        public static readonly string Display = Strings.Get("Console.Page.Display");
        public static readonly string Audio = Strings.Get("Console.Page.Audio");
        public static readonly string LanguageAndLocale = Strings.Get("Console.Page.LanguageAndLocale");
        public static readonly string Clock = Strings.Get("Console.Page.Clock");
        public static readonly string StartupAndShutdown = Strings.Get("Console.Page.StartupAndShutdown");
        public static readonly string AutoPlayPage = Strings.Get("Console.Page.AutoPlay");
        public static readonly string AutoDownloadsPage = Strings.Get("Console.Page.AutoDownloads");
        public static readonly string RemoteControl = Strings.Get("Console.Page.RemoteControl");
        public static readonly string DateAndTime = Strings.Get("Console.Page.DateAndTime");
        public static readonly string TvSizePage = Strings.Get("Console.Page.TvSize");
        public static readonly string ConsoleNamePage = Strings.Get("Console.Page.ConsoleName");
        public static readonly string SystemInfoPage = Strings.Get("Console.Page.SystemInfo");

        // The pages by a name that's the same in every language, for the
        // page Silverdash360 goes back to when it starts again.
        private static readonly KeyValuePair<string, string>[] PageIds =
        {
            new KeyValuePair<string, string>("Display", Display),
            new KeyValuePair<string, string>("Audio", Audio),
            new KeyValuePair<string, string>("LanguageAndLocale", LanguageAndLocale),
            new KeyValuePair<string, string>("Clock", Clock),
            new KeyValuePair<string, string>("StartupAndShutdown", StartupAndShutdown),
            new KeyValuePair<string, string>("AutoPlay", AutoPlayPage),
            new KeyValuePair<string, string>("AutoDownloads", AutoDownloadsPage),
            new KeyValuePair<string, string>("RemoteControl", RemoteControl),
            new KeyValuePair<string, string>("DateAndTime", DateAndTime),
            new KeyValuePair<string, string>("TvSize", TvSizePage),
            new KeyValuePair<string, string>("ConsoleName", ConsoleNamePage),
            new KeyValuePair<string, string>("SystemInfo", SystemInfoPage),
        };

        /// <summary>The top of Console Settings, in the Xbox Dashboard's order (0x9201EDB8), with what each is for.</summary>
        public static readonly KeyValuePair<string, string>[] Categories =
        {
            new KeyValuePair<string, string>(Display, Strings.Get("Console.Page.Display.Description")),
            new KeyValuePair<string, string>(Audio, Strings.Get("Console.Page.Audio.Description")),
            new KeyValuePair<string, string>(LanguageAndLocale, Strings.Get("Console.Page.LanguageAndLocale.Description")),
            new KeyValuePair<string, string>(Clock, Strings.Get("Console.Page.Clock.Description")),
            new KeyValuePair<string, string>(StartupAndShutdown, Strings.Get("Console.Page.StartupAndShutdown.Description")),
            new KeyValuePair<string, string>(AutoPlayPage, Strings.Get("Console.Page.AutoPlay.Description")),
            new KeyValuePair<string, string>(AutoDownloadsPage, Strings.Get("Console.Page.AutoDownloads.Description")),
            new KeyValuePair<string, string>(RemoteControl, Strings.Get("Console.Page.RemoteControl.Description")),
            new KeyValuePair<string, string>(SystemInfoPage, Strings.Get("Console.Page.SystemInfo.Description")),
            new KeyValuePair<string, string>(ConsoleNamePage, Strings.Get("Console.Page.ConsoleName.Description")),
            new KeyValuePair<string, string>(NetworkSettings.Page, Strings.Get("Console.Page.NetworkSettings.Description")),
        };

        // The Xbox Dashboard's names, in its order (dashSysCslSetConsoleName.xur).
        private static readonly string[] ConsoleNames = { "Xbox 360", "Living Room", "Family Room", "Game Room", "Bedroom" };
        private const uint CustomName = 0xFF;

        // The Xbox Dashboard's resolution tables (dash 17559, 0x92020164 and
        // 0x920201C0): width and height, a negative height for 1080p.
        private static readonly SettingChoice[] HdtvModes =
        {
            Mode("480p", 640, 480), Mode("720p", 1280, 720), Mode("1080i", 1920, 1080, true), Mode("1080p", 1920, -1080),
        };

        private static readonly SettingChoice[] VgaModes =
        {
            Mode("640 x 480", 640, 480), Mode("848 x 480", 848, 480), Mode("1024 x 768", 1024, 768),
            Mode("1280 x 720", 1280, 720), Mode("1280 x 768", 1280, 768), Mode("1280 x 1024", 1280, 1024),
            Mode("1360 x 768", 1360, 768), Mode("1440 x 900", 1440, 900), Mode("1680 x 1050", 1680, 1050),
            Mode("1920 x 1080", 1920, 1080),
        };

        private static SettingChoice Mode(string name, int width, int height, bool interlaced = false)
        {
            return new SettingChoice { Name = name, Value = ((uint)width << 16) | (ushort)(short)height, Interlaced = interlaced };
        }

        private static SettingChoice Choice(string name, uint value)
        {
            return new SettingChoice { Name = name, Value = value };
        }

        private static List<SettingChoice> Choices(params SettingChoice[] choices)
        {
            return choices.ToList();
        }

        /// <summary>Every item of every page this console has, for its cable, display and region.</summary>
        public static List<ConsoleSetting> All()
        {
            List<ConsoleSetting> all = new List<ConsoleSetting>();
            AddDisplay(all);
            AddAudio(all);
            AddLanguageAndLocale(all);
            AddClock(all);
            AddStartupAndShutdown(all);
            all.Add(new ConsoleSetting
            {
                Group = AutoPlayPage, Title = AutoPlayPage,
                Description = Strings.Get("Console.AutoPlay.Description"),
                Choices = Choices(Choice(Strings.Get("Console.AutoPlay.Enable"), 0), Choice(Strings.Get("Console.AutoPlay.Disable"), 1)),
                Read = () => XConfig.GetU16(Xbox, AutoPlay) == 1 ? 1u : 0u,
                Write = v => XConfig.SetU16(Xbox, AutoPlay, (ushort)v),
            });
            all.Add(new ConsoleSetting
            {
                Group = AutoDownloadsPage, Title = AutoDownloadsPage,
                Description = Strings.Get("Console.AutoDownloads.Description"),
                Choices = Choices(Choice(Strings.Get("Console.AutoDownloads.On"), AutoDownloads), Choice(Strings.Get("Console.AutoDownloads.Off"), 0)),
                Read = () => XConfig.GetU32(Xbox, XboxFlags) & AutoDownloads,
                Write = v => XConfig.SetBits(Xbox, XboxFlags, AutoDownloads, v),
            });
            all.Add(new ConsoleSetting
            {
                Group = RemoteControl, Title = RemoteControl,
                Description = Strings.Get("Console.RemoteControl.Description"),
                Choices = Choices(Choice(Strings.Get("Console.RemoteControl.Both"), 1), Choice(Strings.Get("Console.RemoteControl.MediaRemote"), 0xF)),
                // Kept in the system controller: asked with 0x16, set with 0x95.
                Read = () => (uint)(XConfig.Smc(0x16)[1] & 0xF),
                Write = v => XConfig.SmcSend(0x95, (byte)v),
            });
            // XamGet/SetConsoleFriendlyName, 23 characters at most; a name
            // that's none of the list is Custom... (dash 17559, 0x92280558).
            List<SettingChoice> names = ConsoleNames.Select((n, i) => Choice(n, (uint)i)).ToList();
            names.Add(new SettingChoice
            {
                Name = Strings.Get("Console.ConsoleName.Custom"), Value = CustomName,
                Run = host => host.Ask(ConsoleNamePage, Strings.Get("Console.ConsoleName.Enter"), XConfig.ConsoleName(), typed =>
                {
                    // No name typed leaves the name as it is.
                    typed = typed.Trim();
                    if (typed.Length == 0)
                    {
                        return;
                    }
                    XConfig.SetConsoleName(typed);
                    Log.Write("Console named {0}", typed);
                    host.Status(Strings.Format("Console.ConsoleName.Named", typed));
                    host.Back();
                }),
            });
            all.Add(new ConsoleSetting
            {
                Group = ConsoleNamePage, Title = ConsoleNamePage,
                Description = Strings.Get("Console.ConsoleName.Description"),
                Choices = names,
                Value = XConfig.ConsoleName,
                Read = () =>
                {
                    int preset = Array.IndexOf(ConsoleNames, XConfig.ConsoleName());
                    return preset >= 0 ? (uint)preset : CustomName;
                },
                Write = v => XConfig.SetConsoleName(ConsoleNames[v]),
            });
            foreach (KeyValuePair<string, string> line in SystemInfo.Lines())
            {
                string value = line.Value;
                all.Add(new ConsoleSetting { Group = SystemInfoPage, Title = line.Key, Value = () => value, Run = host => { } });
            }
            NetworkSettings.Add(all);
            return all;
        }

        private static void AddDisplay(List<ConsoleSetting> all)
        {
            uint pack = XConfig.AVPack();
            bool hdmi = pack == PackHdmi || pack == PackHdmiAudio;
            bool digital = hdmi || pack == PackVga;
            byte[] discovery = XConfig.DisplayDiscovery();
            // The Xbox Dashboard shows TV Size, with 3D TV, only for a TV that
            // takes 3D: bit 0 at 4 is the 3D_present bit of the TV's HDMI
            // vendor block (kernel 17559, 0x800C3D40), and the size is for
            // 3D. It's here for any TV that gives its size too.
            bool takes3D = discovery != null && (BigEndian.U32(discovery, 4) & 1) != 0;
            bool tvTells = takes3D || (discovery != null && DetectedTvSize(discovery) != 0);
            bool colorSpaces = discovery != null && BigEndian.U32(discovery, 0x1D) == 3;
            // The AV region: 1 NTSC-M, 2 NTSC-J, 3 PAL.
            uint region = (XConfig.GetU32(XConfig.ConsoleCategory, 2) >> 8) & 0xFF;

            ushort sizeSetting = hdmi ? HdmiSize : pack == PackVga ? VgaSize
                : pack == PackComponent || pack == PackComponentSd ? ComponentSize : (ushort)0;
            if (sizeSetting != 0)
            {
                bool hdtv;
                List<SettingChoice> modes = Resolutions(pack, discovery, out hdtv);
                all.Add(new ConsoleSetting
                {
                    Group = Display, Title = hdtv ? Strings.Get("Console.Resolution.Hdtv") : Strings.Get("Console.Resolution.Title"), Id = "Resolution",
                    Description = Strings.Get("Console.Resolution.Description"),
                    Effect = SettingEffect.TestDisplay,
                    Choices = modes,
                    Read = () => XConfig.GetU32(User, sizeSetting),
                    Write = v => XConfig.SetU32(User, sizeSetting, v),
                    ResolutionPack = pack,
                });
            }
            all.Add(new ConsoleSetting
            {
                Group = Display, Title = Strings.Get("Console.ScreenFormat"),
                Description = Strings.Get("Console.ScreenFormat.Description"),
                Effect = SettingEffect.ChangeDisplay,
                Choices = Choices(Choice(Strings.Get("Console.ScreenFormat.Normal"), 0), Choice(Strings.Get("Console.ScreenFormat.Widescreen"), Widescreen)),
                Read = () => XConfig.GetU32(User, VideoFlags) & Widescreen,
                Write = v => XConfig.SetBits(User, VideoFlags, Widescreen | Letterbox, v),
                Disabled = () => sizeSetting != 0 && IsWideOnly(XConfig.GetU32(User, sizeSetting))
                    ? Strings.Get("Console.ScreenFormat.WideOnly") : null,
            });
            if (digital || region == 1)
            {
                // Two bits a cable, HDMI's in the fifth pair.
                int shift = 2 * (int)(pack == PackHdmi ? 4 : pack);
                all.Add(new ConsoleSetting
                {
                    Group = Display, Title = digital ? Strings.Get("Console.ReferenceLevels") : Strings.Get("Console.BlackLevel"),
                    Description = Strings.Get("Console.ReferenceLevels.Description"),
                    Effect = SettingEffect.ChangeDisplay,
                    Choices = Choices(Choice(Strings.Get("Console.ReferenceLevels.Standard"), 3), Choice(Strings.Get("Console.ReferenceLevels.Intermediate"), 2), Choice(digital ? Strings.Get("Console.ReferenceLevels.Expanded") : Strings.Get("Console.BlackLevel.Extended"), 1)),
                    Read = () =>
                    {
                        uint level = (XConfig.GetU32(User, ReferenceLevels) >> shift) & 3;
                        return level == 0 ? 3 : level;
                    },
                    Write = v => XConfig.SetBits(User, ReferenceLevels, 3u << shift, v << shift),
                });
            }
            if (region != 1 && region != 2)
            {
                all.Add(new ConsoleSetting
                {
                    Group = Display, Title = Strings.Get("Console.Pal"), Id = "PalSettings",
                    Description = Strings.Get("Console.Pal.Description"),
                    Effect = SettingEffect.TestDisplay,
                    Choices = Choices(Choice("PAL-60", Pal60), Choice("PAL-50", 0)),
                    Read = () => XConfig.GetU32(User, VideoFlags) & Pal60,
                    Write = v => XConfig.SetBits(User, VideoFlags, Pal60, v),
                });
            }
            if (colorSpaces)
            {
                all.Add(new ConsoleSetting
                {
                    Group = Display, Title = Strings.Get("Console.ColorSpace"),
                    Description = Strings.Get("Console.ColorSpace.Description"),
                    Effect = SettingEffect.ChangeDisplay,
                    Choices = Choices(Choice(Strings.Get("Console.ColorSpace.Auto"), 7), Choice(Strings.Get("Console.ColorSpace.Source"), 6), Choice("RGB", 0), Choice("YCbCr709", 2), Choice("YCbCr601", 1)),
                    Read = () => XConfig.GetU32(User, VideoOptions) & 7,
                    Write = v => XConfig.SetVideoOption(1, v),
                });
            }
            if (hdmi)
            {
                all.Add(new ConsoleSetting
                {
                    Group = Display, Title = Strings.Get("Console.DisplayDiscovery"),
                    Description = Strings.Get("Console.DisplayDiscovery.Description"),
                    Effect = SettingEffect.RestartConsole,
                    Confirm = Strings.Get("Console.DisplayDiscovery.Confirm"),
                    Choices = Choices(Choice(Strings.Get("Console.DisplayDiscovery.Enabled"), 0), Choice(Strings.Get("Console.DisplayDiscovery.Disabled"), 1)),
                    Read = () => (XConfig.GetU32(User, VideoOptions) >> 3) & 1,
                    Write = v =>
                    {
                        XConfig.SetVideoOption(3, v);
                        if (v == 1)
                        {
                            // As the Xbox Dashboard: 640 x 480, normal, digital stereo.
                            XConfig.SetU32(User, HdmiSize, HdtvModes[0].Value);
                            XConfig.SetU32(User, VideoFlags, 0);
                            WriteDigitalOutput(0);
                        }
                    },
                });
            }
            all.Add(new ConsoleSetting
            {
                Group = Display, Title = Strings.Get("Console.ScreenSaver"),
                Description = Strings.Get("Console.ScreenSaver.Description"),
                Choices = Choices(Choice(Strings.Get("Console.ScreenSaver.Enabled"), 0x000A), Choice(Strings.Get("Console.ScreenSaver.Disabled"), 0x1000)),
                // Nothing stored yet is on.
                Read = () => XConfig.GetU16(Xbox, ScreenSaver) == 0x1000 ? 0x1000u : 0x000Au,
                Write = v =>
                {
                    XConfig.SetU16(Xbox, ScreenSaver, (ushort)v);
                    XConfig.ApplyInactivityTime(false);
                },
            });
            if (takes3D)
            {
                all.Add(new ConsoleSetting
                {
                    Group = Display, Title = Strings.Get("Console.Tv3D"),
                    Description = Strings.Get("Console.Tv3D.Description"),
                    Effect = SettingEffect.RestartConsole,
                    Confirm = Strings.Get("Console.Tv3D.Confirm"),
                    Choices = Choices(Choice(Strings.Get("Console.Tv3D.Enabled"), 0), Choice(Strings.Get("Console.Tv3D.Disabled"), 1)),
                    // Video option 5, bit 21 of user setting 0x2C: 1 is off.
                    Read = () => (XConfig.GetU32(User, VideoOptions) >> 21) & 1,
                    Write = v => XConfig.SetVideoOption(5, v),
                });
            }
            if (tvTells)
            {
                AddTvSize(all, discovery);
            }
        }

        // The resolutions the Xbox Dashboard offers for the cable and display
        // (dash 17559, 0x9227F858, 0x9227EF18 and the VdEnumerateVideoModes
        // callback 0x9227E398). Component: the HDTV list, all of it. HDMI,
        // DVI and VGA by what the display says (the word at 0x1D): a PC
        // monitor, the VGA list, all of it; an HDMI TV, the HDTV list, with
        // what the display takes not greyed; a DVI one, only what it takes.
        // The display's own best mode heads it as Optimal Resolution, and
        // others it takes, at 60 Hz and in the VGA list's sizes, follow by
        // width.
        private static List<SettingChoice> Resolutions(uint pack, byte[] discovery, out bool hdtv)
        {
            hdtv = true;
            if (pack == PackComponent || pack == PackComponentSd)
            {
                return HdtvModes.ToList();
            }
            uint sink = discovery != null ? BigEndian.U32(discovery, 0x1D) : 0;
            bool hdmiSink = discovery != null && (BigEndian.U32(discovery, 4) & 0x100) != 0;
            if (sink == 1 || (pack == PackVga && sink != 2 && sink != 3))
            {
                hdtv = false;
                return VgaModes.ToList();
            }
            if (sink != 2 && sink != 3)
            {
                // The display said nothing: the HDTV list as for component.
                return HdtvModes.ToList();
            }
            hdtv = hdmiSink;
            List<SettingChoice> list = hdmiSink
                ? HdtvModes.Select(m => new SettingChoice { Name = m.Name, Value = m.Value, Interlaced = m.Interlaced, Unavailable = true }).ToList()
                : new List<SettingChoice>();
            int fixedCount = list.Count;
            List<XConfig.VideoMode> modes;
            try
            {
                modes = XConfig.VideoModes();
            }
            catch (Exception e)
            {
                // The runtime may refuse VdEnumerateVideoModes' callback:
                // then the HDTV list, as for a display that says nothing.
                Log.Write("Video modes can't be listed: {0}", e.Message);
                hdtv = true;
                return HdtvModes.ToList();
            }
            foreach (XConfig.VideoMode mode in modes)
            {
                if (list.Count >= 20)
                {
                    break;
                }
                if (Math.Abs((int)mode.Refresh - 60) > 1 || (mode.Interlaced && !hdmiSink) ||
                    !VgaModes.Any(m => (m.Value >> 16) == mode.Width && (short)m.Value == mode.Height))
                {
                    continue;
                }
                int height = mode.Height == 1080 && !mode.Interlaced ? -1080 : mode.Height;
                uint value = ((uint)mode.Width << 16) | (ushort)(short)height;
                if (mode.Preferred)
                {
                    list.Insert(0, new SettingChoice
                    {
                        Name = Strings.Get("Console.Resolution.Optimal"), Value = value, Label = string.Format("{0} x {1}", mode.Width, mode.Height),
                        Interlaced = mode.Interlaced,
                    });
                    fixedCount++;
                }
                SettingChoice same = list.Skip(mode.Preferred ? 1 : 0).FirstOrDefault(c => c.Value == value);
                if (same != null)
                {
                    same.Unavailable = false;
                    continue;
                }
                int at = fixedCount;
                while (at < list.Count && (list[at].Value >> 16) <= (uint)mode.Width)
                {
                    at++;
                }
                list.Insert(at, new SettingChoice
                {
                    Name = string.Format("{0} x {1}", mode.Width, mode.Height), Value = value, Interlaced = mode.Interlaced,
                });
            }
            return list;
        }

        private static bool IsWideOnly(uint mode)
        {
            return HdtvModes.Skip(1).Any(m => m.Value == mode);
        }

        // TV Size: the screen's diagonal in cm (Xbox setting 0xD, 0 for none
        // set), entered in inches or centimetres or worked out from what the
        // display says (dash 17559, 0x9228B1C0).
        private static bool tvSizeInInches = true;

        private static void AddTvSize(List<ConsoleSetting> all, byte[] discovery)
        {
            Func<string> size = () =>
            {
                uint cm = XConfig.GetU16(Xbox, TvSize);
                return cm == 0 ? Strings.Get("Console.TvSize.NotSet") : Strings.Format("Console.TvSize.Value", (uint)(cm * 0.3937008 + 0.5), cm);
            };
            all.Add(new ConsoleSetting
            {
                Group = Display, Title = TvSizePage,
                Description = Strings.Get("Console.TvSize.Description"),
                Opens = TvSizePage,
                Value = size,
                // A size not set yet is worked out when the page opens.
                OnOpen = () =>
                {
                    ushort detected = DetectedTvSize(discovery);
                    if (XConfig.GetU16(Xbox, TvSize) == 0 && detected != 0)
                    {
                        XConfig.SetU16(Xbox, TvSize, detected);
                    }
                },
            });
            all.Add(new ConsoleSetting
            {
                Group = TvSizePage, Title = Strings.Get("Console.TvSize.Enter"),
                Description = Strings.Get("Console.TvSize.Enter.Description"),
                Value = size,
                Run = host =>
                {
                    uint cm = XConfig.GetU16(Xbox, TvSize);
                    uint shown = Math.Min(9999, tvSizeInInches ? (uint)(cm * 0.3937008 + 0.5) : cm);
                    host.Ask(TvSizePage, tvSizeInInches ? Strings.Get("Console.TvSize.AskInches") : Strings.Get("Console.TvSize.AskCentimeters"),
                             shown == 0 ? "" : shown.ToString(), typed =>
                    {
                        // Nothing typed leaves the size as it is.
                        typed = typed.Trim();
                        if (typed.Length == 0)
                        {
                            return;
                        }
                        uint entered;
                        if (!uint.TryParse(typed, out entered) || entered == 0 || entered > 9999)
                        {
                            host.Status(Strings.Get("Console.TvSize.NotANumber"));
                            return;
                        }
                        XConfig.SetU16(Xbox, TvSize, (ushort)Math.Min(9999, tvSizeInInches ? (uint)(entered * 2.54 + 0.5) : entered));
                        host.Refresh();
                    });
                },
            });
            all.Add(new ConsoleSetting
            {
                Group = TvSizePage, Title = Strings.Get("Console.TvSize.Units"),
                Description = Strings.Get("Console.TvSize.Units.Description"),
                Effect = SettingEffect.Draft,
                Choices = Choices(Choice(Strings.Get("Console.TvSize.Inches"), 1), Choice(Strings.Get("Console.TvSize.Centimeters"), 0)),
                Read = () => tvSizeInInches ? 1u : 0u,
                Write = v => tvSizeInInches = v == 1,
            });
            all.Add(new ConsoleSetting
            {
                Group = TvSizePage, Title = Strings.Get("Console.TvSize.Detect"),
                Description = Strings.Get("Console.TvSize.Detect.Description"),
                Run = host =>
                {
                    ushort detected = DetectedTvSize(XConfig.DisplayDiscovery());
                    if (detected == 0)
                    {
                        host.Status(Strings.Get("Console.TvSize.NotDetected"));
                        return;
                    }
                    XConfig.SetU16(Xbox, TvSize, detected);
                    host.Refresh();
                },
            });
        }

        // The diagonal from the width and height the display gives in cm
        // (bytes 0x15 and 0x16), 0 when it doesn't give them.
        private static ushort DetectedTvSize(byte[] discovery)
        {
            if (discovery == null || discovery[0x15] == 0 || discovery[0x16] == 0)
            {
                return 0;
            }
            double width = discovery[0x15];
            double height = discovery[0x16];
            return (ushort)Math.Sqrt(width * width + height * height);
        }

        private static void AddAudio(List<ConsoleSetting> all)
        {
            if (XConfig.AVPack() != PackOther)
            {
                all.Add(new ConsoleSetting
                {
                    Group = Audio, Title = Strings.Get("Console.DigitalOutput"),
                    Description = Strings.Get("Console.DigitalOutput.Description"),
                    Choices = Choices(Choice(Strings.Get("Console.DigitalOutput.Stereo"), 0), Choice(Strings.Get("Console.DigitalOutput.Dolby"), 0x10000), Choice(Strings.Get("Console.DigitalOutput.DolbyWmaPro"), 0x30000)),
                    Read = () => AudioFlagsInUse() & 0x30000,
                    Write = WriteDigitalOutput,
                });
            }
            all.Add(new ConsoleSetting
            {
                Group = Audio, Title = Strings.Get("Console.SoundEffects"),
                Description = Strings.Get("Console.SoundEffects.Description"),
                Choices = Choices(Choice(Strings.Get("Console.SoundEffects.Enabled"), 0), Choice(Strings.Get("Console.SoundEffects.Disabled"), SoundEffectsMuted)),
                Read = () => XConfig.GetU32(User, RetailFlags) & SoundEffectsMuted,
                Write = v =>
                {
                    XConfig.SetBits(User, RetailFlags, SoundEffectsMuted, v);
                    XConfig.MuteSound(v != 0);
                },
            });
            all.Add(new ConsoleSetting
            {
                Group = Audio, Title = Strings.Get("Console.RatingsSound"),
                Description = Strings.Get("Console.RatingsSound.Description"),
                Choices = Choices(Choice(Strings.Get("Console.RatingsSound.On"), RatingsSound), Choice(Strings.Get("Console.RatingsSound.Off"), 0)),
                Read = () => XConfig.GetU32(Xbox, XboxFlags) & RatingsSound,
                Write = v => XConfig.SetBits(Xbox, XboxFlags, RatingsSound, v),
            });
        }

        // The audio flags as the system uses them: nothing stored is Dolby
        // Digital with Dolby Pro Logic II (XGetAudioFlags).
        private static uint AudioFlagsInUse()
        {
            uint flags = XConfig.GetU32(User, AudioFlags);
            return flags == 0 ? 0x00010001 : flags;
        }

        // Digital output in bits 16 and 17, the analog setting kept, and the
        // speakers set up at once (dash 17559, 0x92283970).
        private static void WriteDigitalOutput(uint output)
        {
            uint flags = (AudioFlagsInUse() & ~0x30000u) | output;
            XConfig.SetU32(User, AudioFlags, flags);
            XConfig.SetSpeakerConfig(flags);
        }

        private static void AddLanguageAndLocale(List<ConsoleSetting> all)
        {
            // The list depends on the game region (0x92285E40), not the locale.
            uint gameRegion = XConfig.GameRegion();
            int set = (gameRegion & 0xFF00) != 0x100 ? 0 : gameRegion == 0x101 ? 1 : gameRegion == 0x102 ? 3 : 2;
            ConsoleSettingsTables.Language[] languages = ConsoleSettingsTables.Languages[set];
            all.Add(new ConsoleSetting
            {
                Group = LanguageAndLocale, Title = Strings.Get("Console.Language"),
                Description = Strings.Get("Console.Language.Description"),
                // An input method variant: its place in the list with a bit
                // to tell it from the plain language.
                Choices = languages.Select((l, i) => Choice(l.Name, l.Keyboard != 0 ? 0x80000000u | (uint)i : l.Value)).ToList(),
                Read = () =>
                {
                    uint language = XConfig.GetU32(User, LanguageSetting);
                    ushort keyboard = XConfig.GetU16(Xbox, Keyboard);
                    for (int i = 0; i < languages.Length; i++)
                    {
                        if (languages[i].Keyboard != 0 && languages[i].Value == language && languages[i].Keyboard == keyboard)
                        {
                            return 0x80000000u | (uint)i;
                        }
                    }
                    return language;
                },
                Write = v =>
                {
                    ConsoleSettingsTables.Language chosen = (v & 0x80000000) != 0
                        ? languages[v & 0xFF] : languages.First(l => l.Value == v && l.Keyboard == 0);
                    XConfig.SetU32(User, LanguageSetting, chosen.Value);
                    if (chosen.Keyboard != 0)
                    {
                        XConfig.SetU16(Xbox, Keyboard, chosen.Keyboard);
                    }
                    XConfig.NotifyLanguageChanged();
                },
            });
            all.Add(new ConsoleSetting
            {
                Group = LanguageAndLocale, Title = Strings.Get("Console.Locale"),
                Description = Strings.Get("Console.Locale.Description"),
                Choices = ConsoleSettingsTables.Countries.Select(c => Choice(c.Key, (uint)c.Value)).ToList(),
                Read = () =>
                {
                    byte[] country = XConfig.Get(User, Country, 1);
                    return country != null ? country[0] : 0u;
                },
                Write = v =>
                {
                    XConfig.SetCountry(v);
                    XConfig.NotifyLanguageChanged();
                },
            });
        }

        private static void AddClock(List<ConsoleSetting> all)
        {
            Func<string> liveSet = () => XConfig.ClockSetByLive()
                ? Strings.Get("Console.Clock.SetByLive") : null;
            all.Add(new ConsoleSetting
            {
                Group = Clock, Title = DateAndTime,
                Description = Strings.Get("Console.DateAndTime.Description"),
                Opens = DateAndTime,
                Value = () => DateTime.Now.ToString("d MMM yyyy") + "  " + Cultures.Time(DateTime.Now),
                Disabled = liveSet,
                OnOpen = () => draft = DateTime.Now,
            });
            all.Add(new ConsoleSetting
            {
                Group = Clock, Title = Strings.Get("Console.TimeFormat"),
                Description = Strings.Get("Console.TimeFormat.Description"),
                Choices = Choices(Choice(Strings.Get("Console.TimeFormat.Hour12"), 0), Choice(Strings.Get("Console.TimeFormat.Hour24"), Clock24)),
                Read = () => XConfig.GetU32(User, RetailFlags) & Clock24,
                Write = v => XConfig.SetBits(User, RetailFlags, Clock24, v),
            });
            all.Add(new ConsoleSetting
            {
                Group = Clock, Title = Strings.Get("Console.TimeZone"),
                Description = Strings.Get("Console.TimeZone.Description"),
                Choices = ConsoleSettingsTables.Zones.Select((z, i) => Choice(z.Name, (uint)i)).ToList(),
                Read = CurrentZone,
                Write = v => SetZone(ConsoleSettingsTables.Zones[v]),
            });
            all.Add(new ConsoleSetting
            {
                Group = Clock, Title = Strings.Get("Console.DaylightSaving"),
                Description = Strings.Get("Console.DaylightSaving.Description"),
                Choices = Choices(Choice(Strings.Get("Console.DaylightSaving.On"), 0), Choice(Strings.Get("Console.DaylightSaving.Off"), DaylightSavingOff)),
                Read = () => XConfig.GetU32(User, RetailFlags) & DaylightSavingOff,
                Write = v => KeepingTheTime(() => XConfig.SetBits(User, RetailFlags, DaylightSavingOff, v)),
                Disabled = () =>
                {
                    uint zone = CurrentZone();
                    return zone < ConsoleSettingsTables.Zones.Length && !ConsoleSettingsTables.Zones[zone].UsesDaylightSaving
                        ? Strings.Get("Console.DaylightSaving.None") : null;
                },
            });
            AddDateAndTime(all);
        }

        // Date and Time's fields, a date being set, taken by Set.
        private static DateTime draft;

        private static readonly string[] MonthNames =
        {
            Strings.Get("Console.Month.January"),
            Strings.Get("Console.Month.February"),
            Strings.Get("Console.Month.March"),
            Strings.Get("Console.Month.April"),
            Strings.Get("Console.Month.May"),
            Strings.Get("Console.Month.June"),
            Strings.Get("Console.Month.July"),
            Strings.Get("Console.Month.August"),
            Strings.Get("Console.Month.September"),
            Strings.Get("Console.Month.October"),
            Strings.Get("Console.Month.November"),
            Strings.Get("Console.Month.December"),
        };

        private static void AddDateAndTime(List<ConsoleSetting> all)
        {
            all.Add(Field(Strings.Get("Console.DateAndTime.Day"), Enumerable.Range(1, 31).Select(d => Choice(d.ToString(), (uint)d)), () => draft.Day,
                          v => draft = new DateTime(draft.Year, draft.Month, Math.Min((int)v, DateTime.DaysInMonth(draft.Year, draft.Month)),
                                                    draft.Hour, draft.Minute, draft.Second)));
            all.Add(Field(Strings.Get("Console.DateAndTime.Month"), MonthNames.Select((m, i) => Choice(m, (uint)i + 1)), () => draft.Month,
                          v => draft = new DateTime(draft.Year, (int)v, Math.Min(draft.Day, DateTime.DaysInMonth(draft.Year, (int)v)),
                                                    draft.Hour, draft.Minute, draft.Second)));
            // The Xbox Dashboard stops at 2025 (0x9294B9F0), which has gone.
            all.Add(Field(Strings.Get("Console.DateAndTime.Year"), Enumerable.Range(2005, 95).Select(y => Choice(y.ToString(), (uint)y)), () => draft.Year,
                          v => draft = new DateTime((int)v, draft.Month, Math.Min(draft.Day, DateTime.DaysInMonth((int)v, draft.Month)),
                                                    draft.Hour, draft.Minute, draft.Second)));
            bool clock24 = Clock24Hour();
            all.Add(Field(Strings.Get("Console.DateAndTime.Hour"), Enumerable.Range(0, 24).Select(h => Choice(HourName(h, clock24), (uint)h)), () => draft.Hour,
                          v => draft = draft.AddHours((int)v - draft.Hour)));
            all.Add(Field(Strings.Get("Console.DateAndTime.Minute"), Enumerable.Range(0, 60).Select(m => Choice(m.ToString("00"), (uint)m)), () => draft.Minute,
                          v => draft = draft.AddMinutes((int)v - draft.Minute)));
            all.Add(new ConsoleSetting
            {
                Group = DateAndTime, Title = Strings.Get("Console.DateAndTime.Set"),
                Description = Strings.Get("Console.DateAndTime.Set.Description"),
                Value = () => draft.ToString("d MMM yyyy") + "  " + Cultures.Time(draft),
                Run = host =>
                {
                    try
                    {
                        SetLocalTime(draft);
                        XConfig.NoteSystemTime();
                        Log.Write("Console clock set to {0}", draft);
                        host.Status(Strings.Get("Console.DateAndTime.Done"));
                        host.Back();
                    }
                    catch (Exception e)
                    {
                        Log.Write("Console clock wasn't set: {0}", e);
                        host.Status(Strings.Format("Console.DateAndTime.Failed", e.Message));
                    }
                },
            });
        }

        private static string HourName(int hour, bool clock24)
        {
            return clock24 ? hour.ToString("00") : Strings.Format(hour < 12 ? "Console.Hour.Am" : "Console.Hour.Pm", (hour + 11) % 12 + 1);
        }

        private static ConsoleSetting Field(string title, IEnumerable<SettingChoice> choices, Func<int> read, Action<uint> write)
        {
            return new ConsoleSetting
            {
                Group = DateAndTime, Title = title, Effect = SettingEffect.Draft,
                Choices = choices.ToList(), Read = () => (uint)read(), Write = write,
            };
        }

        /// <summary>Whether the console's Time Format setting is 24 hours.</summary>
        internal static bool Clock24Hour()
        {
            return (XConfig.GetU32(User, RetailFlags) & Clock24) != 0;
        }

        private static void AddStartupAndShutdown(List<ConsoleSetting> all)
        {
            all.Add(new ConsoleSetting
            {
                Group = StartupAndShutdown, Title = Strings.Get("Console.Startup"),
                Description = Strings.Get("Console.Startup.Description"),
                Effect = SettingEffect.NextStart,
                Choices = Choices(Choice(Strings.Get("Console.Startup.Disc"), StartupDisc), Choice(Strings.Get("Console.Startup.Dashboard"), 0), Choice(Strings.Get("Console.Startup.MediaCenter"), StartupMediaCenter)),
                Read = () =>
                {
                    uint flags = XConfig.GetU32(User, RetailFlags);
                    return (flags & StartupDisc) != 0 ? StartupDisc : (flags & StartupMediaCenter) != 0 ? StartupMediaCenter : 0;
                },
                // The Xbox Dashboard's masks for each (dash 17559).
                Write = v => XConfig.ReadModifyWrite(User, RetailFlags,
                                                     v == StartupDisc ? 0xFFFDF77F : v == StartupMediaCenter ? 0xFFFFD77F : 0xFFFDD7FF, v),
            });
            all.Add(new ConsoleSetting
            {
                Group = StartupAndShutdown, Title = Strings.Get("Console.AutoOff"),
                Description = Strings.Get("Console.AutoOff.Description"),
                Choices = Choices(Choice(Strings.Get("Console.AutoOff.Hour1"), 60), Choice(Strings.Get("Console.AutoOff.Hours6"), 360), Choice(Strings.Get("Console.AutoOff.Disabled"), 0)),
                Read = () => (uint)(XConfig.GetU16(Xbox, AutoOff) & 0x7FFF),
                Write = v =>
                {
                    XConfig.SetU16(Xbox, AutoOff, (ushort)(0x8000 | v));
                    XConfig.ApplyInactivityTime(true);
                },
            });
            all.Add(new ConsoleSetting
            {
                Group = StartupAndShutdown, Title = Strings.Get("Console.BackgroundDownloads"),
                Description = Strings.Get("Console.BackgroundDownloads.Description"),
                Choices = Choices(Choice(Strings.Get("Console.BackgroundDownloads.On"), BackgroundDownloads), Choice(Strings.Get("Console.BackgroundDownloads.Off"), 0)),
                Read = () => XConfig.GetU32(User, RetailFlags) & BackgroundDownloads,
                Write = v => XConfig.SetBits(User, RetailFlags, BackgroundDownloads, v),
            });
        }

        // The time zone stored, as a place in the Xbox Dashboard's list, or
        // past its end when it's none of them.
        private static uint CurrentZone()
        {
            int bias = (int)XConfig.GetU32(User, ZoneBias);
            uint standardName = XConfig.GetU32(User, ZoneStandardName);
            uint daylightName = XConfig.GetU32(User, ZoneDaylightName);
            uint standardDate = XConfig.GetU32(User, ZoneStandardDate);
            uint daylightDate = XConfig.GetU32(User, ZoneDaylightDate);
            for (int i = 0; i < ConsoleSettingsTables.Zones.Length; i++)
            {
                ConsoleSettingsTables.Zone zone = ConsoleSettingsTables.Zones[i];
                if (zone.Bias == bias && zone.StandardName == standardName && zone.DaylightName == daylightName &&
                    zone.StandardDate == standardDate && zone.DaylightDate == daylightDate)
                {
                    return (uint)i;
                }
            }
            return uint.MaxValue;
        }

        // As the Xbox Dashboard (0x92282A78): the zone into user settings 1
        // to 7, daylight saving off for a zone without it, and the clock kept
        // at the same local time unless Xbox Live sets it.
        private static void SetZone(ConsoleSettingsTables.Zone zone)
        {
            KeepingTheTime(delegate
            {
                XConfig.SetU32(User, ZoneBias, (uint)zone.Bias);
                XConfig.SetU32(User, ZoneStandardName, zone.StandardName);
                XConfig.SetU32(User, ZoneDaylightName, zone.DaylightName);
                XConfig.SetU32(User, ZoneStandardDate, zone.StandardDate);
                XConfig.SetU32(User, ZoneDaylightDate, zone.DaylightDate);
                XConfig.SetU32(User, ZoneStandardBias, (uint)zone.StandardBias);
                XConfig.SetU32(User, ZoneDaylightBias, (uint)zone.DaylightBias);
                XConfig.SetBits(User, RetailFlags, DaylightSavingOff, zone.UsesDaylightSaving ? 0 : DaylightSavingOff);
            });
        }

        // A change to how local time is worked out, after which the clock
        // shows the local time it showed before, unless Xbox Live sets it.
        private static void KeepingTheTime(Action change)
        {
            DateTime local = DateTime.Now;
            change();
            // The runtime's local zone (TimeZoneInfo.Local, DateTime.Now) is read once and kept: read it again.
            TimeZoneInfo.ClearCachedData();
            if (!XConfig.ClockSetByLive())
            {
                SetLocalTime(local);
                XConfig.NoteSystemTime();
            }
        }

        // Sets the clock to a local time.
        private static void SetLocalTime(DateTime local)
        {
            XConfig.SetSystemTime(DateTime.SpecifyKind(local, DateTimeKind.Local).ToUniversalTime());
        }

        // A display setting on trial: kept in a file of the dashboard's,
        // written before it starts again, so the start in the new setting can
        // put the old one back if nobody confirms it. A resolution is tried as
        // the Xbox Dashboard tries it (dash 17559, 0x92280238): recorded with
        // VdSetDisplayModeOverride at timing 0, which the display takes up at
        // its next start (the Xbox Dashboard resets its display; Silverdash360
        // starts again); kept, the timing goes into the cable's two bits of
        // user setting 0x2B; turned down on HDMI, DVI or VGA, the next timing
        // is tried, until the kernel has none.
        private const string TrialFile = "display-trial.txt";
        private const ushort Timings = 0x2B;

        /// <summary>How long the start in a new display setting waits to be told to keep it.</summary>
        public const int TrialSeconds = 10;

        // The page Silverdash360 was started again from, to go back to.
        private const string ReturnFile = "settings-return.txt";

        /// <summary>Notes the page of settings to open when Silverdash360 starts again.</summary>
        public static void SaveReturn(string group)
        {
            // A page of these by its name in every language: the language may be another at the next start.
            KeyValuePair<string, string> page = PageIds.FirstOrDefault(p => p.Value == group);
            AppStorage.WriteText(ReturnFile, page.Key ?? group ?? "");
        }

        /// <summary>
        /// The page of settings Silverdash360 was started again from ("" for
        /// their categories), or null; it's forgotten once read.
        /// </summary>
        public static string TakeReturn()
        {
            string group = AppStorage.ReadText(ReturnFile);
            if (group != null)
            {
                AppStorage.Delete(ReturnFile);
            }
            if (group == null)
            {
                return null;
            }
            group = group.Trim();
            KeyValuePair<string, string> page = PageIds.FirstOrDefault(p => p.Key == group);
            return page.Value ?? group;
        }

        /// <summary>
        /// Changes a display setting on trial: the old value is kept to put back. True when the output changed while
        /// Silverdash360 runs; false when it has to start again to show it.
        /// </summary>
        public static bool StartTrial(ConsoleSetting setting, SettingChoice choice)
        {
            uint old = setting.Read();
            bool resolution = setting.ResolutionPack != uint.MaxValue;
            if (resolution && !Override(choice.Value, choice.Interlaced, 0))
            {
                XConfig.ClearDisplayModeOverride();
                throw new InvalidOperationException(Strings.Format("Console.Resolution.CantShow", choice.Name));
            }
            Trial trial = new Trial { Setting = setting, Old = old, New = choice.Value, Interlaced = choice.Interlaced, Timing = 0,
                                      OldMode = DisplayModes.Saved() };
            // The record before the setting: a setting written with no record of the old one couldn't be put back by
            // the next start, after the power went or on a drive that's full. Without the record nothing is changed.
            if (!SaveTrial(trial))
            {
                if (resolution)
                {
                    XConfig.ClearDisplayModeOverride();
                }
                throw new System.IO.IOException(TrialFile + " can't be written.");
            }
            try
            {
                setting.Write(choice.Value);
                if (resolution)
                {
                    SaveMode(trial);
                }
            }
            catch (Exception)
            {
                // Not on trial after all: as it was, with no record left to ask about at the next start.
                try
                {
                    setting.Write(old);
                    if (resolution)
                    {
                        XConfig.ClearDisplayModeOverride();
                        DisplayModes.PutBack(trial.OldMode);
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Console setting {0} wasn't put back: {1}", setting.Title, e.Message);
                }
                AppStorage.Delete(TrialFile);
                throw;
            }
            Log.Write("Console setting {0} on trial: {1:X8}, was {2:X8}", setting.Title, choice.Value, old);
            return ApplyDisplay();
        }

        // The mode on trial, taken again at each start (DisplayModes).
        private static void SaveMode(Trial trial)
        {
            DisplayModes.Save((int)(trial.New >> 16), Math.Abs((short)trial.New), trial.Interlaced, trial.Timing, 59.94f);
        }

        private static bool Override(uint mode, bool interlaced, int timing)
        {
            int height = Math.Abs((short)mode);
            return XConfig.OverrideDisplayMode((int)(mode >> 16), height, interlaced, timing);
        }

        // False when the record couldn't be written.
        private static bool SaveTrial(Trial trial)
        {
            string text = (trial.Setting.Id ?? trial.Setting.Title) + "\n" + trial.Old.ToString("X8") + "\n" + trial.New.ToString("X8") +
                          "\n" + trial.Timing + "\n" + (trial.Interlaced ? 1 : 0) + "\n" + (trial.OldMode == null ? "-" : trial.OldMode.Trim());
            return AppStorage.WriteBytes(TrialFile, Encoding.UTF8.GetBytes(text), null);
        }

        /// <summary>The setting on trial and its old value, or null.</summary>
        public static Trial PendingTrial()
        {
            string text = AppStorage.ReadText(TrialFile);
            if (text == null)
            {
                return null;
            }
            string[] lines = text.Split('\n');
            string id = lines[0].Trim();
            ConsoleSetting setting = All().FirstOrDefault(s => (s.Id ?? s.Title) == id);
            if (setting == null)
            {
                AppStorage.Delete(TrialFile);
                return null;
            }
            uint old = 0, tried = 0;
            int timing = 0;
            bool oldRead = lines.Length >= 2 && TryHex(lines[1], out old);
            if (!oldRead || lines.Length < 5 || !TryHex(lines[2], out tried) ||
                !int.TryParse(lines[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out timing) || timing < 0)
            {
                // A record that can't be read says nothing to ask about, and would fail the same way at every start:
                // the old value goes back where the record still gives it, the mode saved for the trial is dropped so
                // the next start doesn't take it again, and the record goes.
                Log.Write("Console setting {0}: its trial's record can't be read, so it isn't kept", setting.Title);
                try
                {
                    if (oldRead)
                    {
                        setting.Write(old);
                    }
                    if (setting.ResolutionPack != uint.MaxValue)
                    {
                        DisplayModes.Clear();
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Console setting {0} wasn't put back: {1}", setting.Title, e.Message);
                }
                AppStorage.Delete(TrialFile);
                return null;
            }
            return new Trial
            {
                Setting = setting, Old = old, New = tried,
                Timing = timing, Interlaced = lines[4].Trim() == "1",
                OldMode = lines.Length >= 6 && lines[5].Trim() != "-" && lines[5].Trim() != "" ? lines[5].Trim() : null,
            };
        }

        private static bool TryHex(string text, out uint value)
        {
            return uint.TryParse(text.Trim(), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>
        /// Forgets a display setting on trial and the display mode taken again at each start, without changing a
        /// setting: for when the console's settings are all cleared.
        /// </summary>
        public static void ForgetDisplay()
        {
            AppStorage.Delete(TrialFile);
            DisplayModes.Clear();
        }

        /// <summary>Keeps the setting on trial, and for a resolution the timing it was shown at.</summary>
        public static void KeepTrial(Trial trial)
        {
            uint pack = trial.Setting.ResolutionPack;
            try
            {
                if (pack != uint.MaxValue)
                {
                    // Two bits a cable, HDMI's in the fifth pair (0x9227E858).
                    int shift = 2 * (int)(pack == PackHdmi ? 4 : pack);
                    XConfig.SetBits(User, Timings, 3u << shift, (uint)trial.Timing << shift);
                    DisplayModes.ClearIfSettingsGiveIt();
                }
            }
            finally
            {
                // Kept is kept, even where the timing couldn't be noted: the record left would put it back at the
                // next start.
                AppStorage.Delete(TrialFile);
            }
        }

        /// <summary>
        /// Turns the setting on trial down: the old value back, or for a
        /// resolution on HDMI, DVI or VGA the next timing to try, which is
        /// then on trial (true). live says whether the output changed while
        /// Silverdash360 runs; when it didn't, Silverdash360 is started again.
        /// </summary>
        public static bool RevertTrial(Trial trial, out bool live)
        {
            return RevertTrial(trial, true, out live);
        }

        /// <summary>
        /// Turns the setting on trial down for good: the old value back, with no further timing tried, as when the
        /// page asking about it is left and nobody would see the next one. True when the output changed while
        /// Silverdash360 runs; false when Silverdash360 has to start again to show the old setting.
        /// </summary>
        public static bool PutTrialBack(Trial trial)
        {
            bool live;
            RevertTrial(trial, false, out live);
            return live;
        }

        private static bool RevertTrial(Trial trial, bool tryNext, out bool live)
        {
            trial.Setting.Write(trial.Old);
            uint pack = trial.Setting.ResolutionPack;
            if (pack != uint.MaxValue)
            {
                XConfig.ClearDisplayModeOverride();
                bool timings = pack == PackHdmi || pack == PackHdmiAudio || pack == PackVga;
                if (tryNext && timings && Override(trial.New, trial.Interlaced, trial.Timing + 1))
                {
                    trial.Timing++;
                    trial.Setting.Write(trial.New);
                    SaveMode(trial);
                    SaveTrial(trial);
                    Log.Write("Console setting {0}: trying timing {1}", trial.Setting.Title, trial.Timing);
                    live = ApplyDisplay();
                    return true;
                }
                XConfig.ClearDisplayModeOverride();
                // The mode before the trial, as the kernel forgets the override at the next start.
                DisplayModes.PutBack(trial.OldMode);
                if (trial.OldMode != null)
                {
                    DisplayModes.Restore(false);
                }
            }
            AppStorage.Delete(TrialFile);
            Log.Write("Console setting {0} put back: {1:X8}", trial.Setting.Title, trial.Old);
            live = ApplyDisplay();
            return false;
        }

        // The output put in the mode the settings and the override give now,
        // as the Xbox Dashboard does it, while Silverdash360 runs: the kit
        // changes it between frames, and the Guide follows (true). Where it
        // can't (no display, or a monitor size the kit scales to itself), or
        // the kernel refuses the mode, the kernel takes the settings and the
        // override now (VdSetDisplayMode), and Silverdash360 has to start again
        // to open its display at the new size (false).
        private static bool ApplyDisplay()
        {
            Adk360.Platform.XsdkGpu gpu = Adk360.Platform.XboxApp.Gpu;
            if (gpu != null && gpu.HasDisplay)
            {
                Adk360.Platform.DisplayReset reset = gpu.ResetDisplay();
                Log.Write("The display changed while running: {0}", reset);
                if (reset == Adk360.Platform.DisplayReset.Changed || reset == Adk360.Platform.DisplayReset.ChangedSizeKept)
                {
                    return true;
                }
            }
            Log.Write("VdSetDisplayMode: {0:X8}", XConfig.ApplyDisplayMode());
            return false;
        }

        /// <summary>Whether display settings can change while Silverdash360 runs: the kit's display is the console's.</summary>
        public static bool DisplayChangesLive
        {
            get
            {
                Adk360.Platform.XsdkGpu gpu = Adk360.Platform.XboxApp.Gpu;
                return gpu != null && gpu.HasDisplay;
            }
        }

        /// <summary>
        /// Shows a display setting just written, while Silverdash360 runs
        /// (true), or takes it into the kernel's mode for a start again (false).
        /// </summary>
        public static bool ChangeDisplay()
        {
            return ApplyDisplay();
        }

        public sealed class Trial
        {
            public ConsoleSetting Setting;
            public uint Old;
            public uint New;
            public bool Interlaced;
            public int Timing;
            // The mode DisplayModes held before the trial, or null.
            public string OldMode;
        }
    }
}
