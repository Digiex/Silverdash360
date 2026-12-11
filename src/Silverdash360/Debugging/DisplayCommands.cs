using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Silverdash360.Native;
using Silverdash360.Services;
using Silverdash360.Core;

namespace Silverdash360.Debugging
{
    /// <summary>
    /// The console's video output: what it is now, and any mode the kernel
    /// has a timing for, set as the Xbox Dashboard sets a resolution (the
    /// cable's resolution setting, the screen format and a mode override,
    /// which VdSetDisplayMode takes), then Silverdash360 started again to show
    /// it at the new size. Unlike
    /// the Display settings there's no trial: the mode stays until set again.
    /// </summary>
    public sealed class DisplayCommands : IDebugCommands
    {
        private const ushort User = XConfig.UserCategory;
        private const ushort VideoFlags = 0x0A;
        private const ushort HdmiSize = 0x13;
        private const ushort ComponentSize = 0x14;
        private const ushort VgaSize = 0x15;
        private const uint Widescreen = 0x10000;
        private const uint Letterbox = 0x100000;
        private const uint Pal60 = 0x400000;

        public void Register(DebugCommandSet commands)
        {
            commands.Add("display.state", "", "The output's mode now (VdQueryVideoMode), the cable, the video flags, the cable's resolution " +
                         "setting and the modes the display says it takes.", r => State());
            commands.Add("display.set", "<width>x<height>[i|p] [wide|normal|letterbox] [pal60|pal50] [test]",
                         "Sets the output's mode for the next start, as the Display settings do, and starts Silverdash360 again. " +
                         "Sizes are progressive unless i is given. With test, only asks the kernel whether it has a timing for the mode.", Set);
            commands.Add("display.regs", "<index> [count]", "Display controller registers by index (in hex, as 1964 for the scaler's enable), read " +
                         "straight from the GPU's registers.", Registers);
            commands.Add("display.clear", "", "Clears the mode override, so the next start takes the cable's resolution setting.", r =>
            {
                XConfig.ClearDisplayModeOverride();
                return null;
            });
        }

        private static object State()
        {
            bool hiDef;
            uint standard;
            XConfig.VideoMode mode = XConfig.CurrentVideoMode(out hiDef, out standard);
            uint pack = XConfig.AVPack();
            ushort size = SizeSetting(pack);
            List<JsonObject> modes = new List<JsonObject>();
            try
            {
                foreach (XConfig.VideoMode m in XConfig.VideoModes())
                {
                    modes.Add(Describe(m));
                }
            }
            catch (Exception e)
            {
                modes.Add(new JsonObject { { "error", e.Message } });
            }
            JsonObject output = Describe(mode);
            output.Add("hiDef", hiDef);
            output.Add("standard", standard);
            return new JsonObject
            {
                { "output", output },
                { "avPack", pack },
                { "videoFlags", XConfig.GetU32(User, VideoFlags).ToString("X8") },
                { "sizeSetting", size == 0 ? null : XConfig.GetU32(User, size).ToString("X8") },
                { "displayModes", modes },
            };
        }

        private static JsonObject Describe(XConfig.VideoMode mode)
        {
            return new JsonObject
            {
                { "width", mode.Width },
                { "height", mode.Height },
                { "interlaced", mode.Interlaced },
                { "widescreen", mode.Widescreen },
                { "refresh", Math.Round(mode.Refresh, 3) },
                { "preferred", mode.Preferred },
            };
        }

        // The resolution setting the cable reads (ConsoleSettings.AddDisplay).
        private static ushort SizeSetting(uint pack)
        {
            switch (pack)
            {
                case 4:
                case 8:
                    return HdmiSize;
                case 6:
                    return VgaSize;
                case 0:
                case 3:
                    return ComponentSize;
                default:
                    return 0;
            }
        }

        // The GPU's registers, mapped uncached at this address in every title.
        private const uint GpuRegisters = 0x7FC80000;
        private const int MaxRegisters = 256;

        private static unsafe object Registers(DebugRequest r)
        {
            int first = Convert.ToInt32(r.Arg(0, "index", true), 16);
            int count = Math.Min(Math.Max(r.Int(1, 1), 1), MaxRegisters);
            if (first < 0 || first + count > 0x2000)
            {
                throw new DebugException("Out of the display's registers.");
            }
            JsonObject values = new JsonObject();
            uint* registers = (uint*)GpuRegisters;
            for (int i = first; i < first + count; i++)
            {
                values.Add(i.ToString("X4"), registers[i].ToString("X8"));
            }
            return values;
        }

        private object Set(DebugRequest r)
        {
            string text = r.Arg(0, "mode", true).ToLowerInvariant();
            bool interlaced = text.EndsWith("i");
            string[] parts = text.TrimEnd('i', 'p').Split('x');
            int width, height;
            if (parts.Length != 2 || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out width) ||
                !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out height))
            {
                throw new DebugException("Not a mode: " + text + " (as 1280x720 or 1920x1080i).");
            }
            uint flags = uint.MaxValue;
            uint palFlag = uint.MaxValue;
            bool test = false;
            for (int i = 1; i < r.Args.Count; i++)
            {
                switch (r.Args[i].ToLowerInvariant())
                {
                    case "wide": flags = Widescreen; break;
                    case "letterbox": flags = Letterbox; break;
                    case "normal": flags = 0; break;
                    case "pal60": palFlag = Pal60; break;
                    case "pal50": palFlag = 0; break;
                    case "test": test = true; break;
                    default: throw new DebugException("Not an option: " + r.Args[i]);
                }
            }
            if (!XConfig.OverrideDisplayMode(width, height, interlaced, 0, palFlag == 0 ? 50f : 59.94f))
            {
                XConfig.ClearDisplayModeOverride();
                throw new DebugException("The kernel has no timing for " + text + ".");
            }
            if (test)
            {
                XConfig.ClearDisplayModeOverride();
                return "The kernel has a timing for " + text;
            }
            ushort size = SizeSetting(XConfig.AVPack());
            if (size != 0)
            {
                int stored = height == 1080 && !interlaced ? -1080 : height;
                XConfig.SetU32(User, size, ((uint)width << 16) | (ushort)(short)stored);
            }
            if (flags != uint.MaxValue)
            {
                XConfig.SetBits(User, VideoFlags, Widescreen | Letterbox, flags);
            }
            if (palFlag != uint.MaxValue)
            {
                XConfig.SetBits(User, VideoFlags, Pal60, palFlag);
            }
            Log.Write("Display mode set to {0} ({1}), starting again", text, r.Text);
            new Thread(delegate()
            {
                Thread.Sleep(500);
                // A start alone keeps the output's mode: the kernel takes the new one here,
                // and Silverdash360 opens the display again at its size.
                Log.Write("VdSetDisplayMode: {0:X8}", XConfig.ApplyDisplayMode());
                SystemService.RestartDashboard();
            }) { IsBackground = true, Name = "Restart" }.Start();
            return "Starting again at " + text;
        }
    }
}
