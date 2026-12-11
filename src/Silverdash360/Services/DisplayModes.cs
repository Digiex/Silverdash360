using System;
using System.Globalization;
using Silverdash360.Core;
using Silverdash360.Native;

namespace Silverdash360.Services
{
    /// <summary>
    /// The display mode Silverdash360 set, taken into use again at each
    /// start. The kernel forgets a mode override when a title starts, and
    /// then reports the mode the settings give while the output stays in the
    /// one set: from 60 Hz to 576p at 50 Hz on HDMI it reported 1080p at
    /// 60 Hz, a display opened for that showed nothing, and no vblank came.
    /// At a console start it doesn't take the HDMI resolution setting either,
    /// only the display's preferred mode.
    /// </summary>
    public static class DisplayModes
    {
        private const string File = "display-mode.txt";

        /// <summary>The saved mode, as the file holds it, or null.</summary>
        public static string Saved()
        {
            return AppStorage.ReadText(File);
        }

        /// <summary>Puts back a mode Saved returned (null: none).</summary>
        public static void PutBack(string saved)
        {
            if (saved == null)
            {
                AppStorage.Delete(File);
            }
            else
            {
                AppStorage.WriteText(File, saved);
            }
        }

        /// <summary>Saves the mode just set with an override, for the cable now connected.</summary>
        public static void Save(int width, int height, bool interlaced, int timing, float refresh)
        {
            AppStorage.WriteText(File, string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} {3} {4} {5}",
                XConfig.AVPack(), width, height, interlaced ? 1 : 0, timing, refresh));
        }

        public static void Clear()
        {
            AppStorage.Delete(File);
        }

        /// <summary>
        /// Drops the saved mode where the settings alone now give it, as the
        /// kernel works the mode out for the next title; the override in
        /// force stays.
        /// </summary>
        public static void ClearIfSettingsGiveIt()
        {
            string text = Saved();
            if (text == null)
            {
                return;
            }
            string[] f = text.Trim().Split(' ');
            if (f.Length < 6)
            {
                return;
            }
            int width = int.Parse(f[1], CultureInfo.InvariantCulture);
            int height = int.Parse(f[2], CultureInfo.InvariantCulture);
            bool interlaced = f[3] == "1";
            int timing = int.Parse(f[4], CultureInfo.InvariantCulture);
            bool hiDef;
            uint standard;
            float refresh = XConfig.CurrentVideoMode(out hiDef, out standard).Refresh;
            XConfig.ClearDisplayModeOverride();
            XConfig.VideoMode alone = XConfig.CurrentVideoMode(out hiDef, out standard);
            XConfig.OverrideDisplayMode(width, height, interlaced, timing, float.Parse(f[5], CultureInfo.InvariantCulture));
            if (alone.Width == width && alone.Height == height && alone.Interlaced == interlaced &&
                Math.Abs(alone.Refresh - refresh) < 0.5f)
            {
                Clear();
            }
        }

        /// <summary>
        /// At a start, before the display opens: the saved mode's override
        /// again, and the output put in it. A mode saved on another cable is
        /// dropped, as is one the kernel no longer has a timing for. With
        /// apply false, only the override: the caller sets the mode.
        /// </summary>
        public static void Restore(bool apply = true)
        {
            string text = Saved();
            if (text == null)
            {
                return;
            }
            try
            {
                string[] f = text.Trim().Split(' ');
                if (f.Length < 6 || uint.Parse(f[0], CultureInfo.InvariantCulture) != XConfig.AVPack())
                {
                    Log.Write("Display mode {0}: for another cable, dropped", text.Trim());
                    Clear();
                    return;
                }
                int width = int.Parse(f[1], CultureInfo.InvariantCulture);
                int height = int.Parse(f[2], CultureInfo.InvariantCulture);
                bool interlaced = f[3] == "1";
                int timing = int.Parse(f[4], CultureInfo.InvariantCulture);
                float refresh = float.Parse(f[5], CultureInfo.InvariantCulture);
                if (!XConfig.OverrideDisplayMode(width, height, interlaced, timing, refresh))
                {
                    XConfig.ClearDisplayModeOverride();
                    Log.Write("Display mode {0}: no timing for it now, dropped", text.Trim());
                    Clear();
                    return;
                }
                Log.Write("Display mode {0}x{1}{2} at {3} Hz again{4}", width, height, interlaced ? "i" : "", refresh,
                    apply ? string.Format(": VdSetDisplayMode {0:X8}", XConfig.ApplyDisplayMode()) : "");
            }
            catch (Exception e)
            {
                Log.Write("Display mode {0} not taken: {1}", text.Trim(), e.Message);
                Clear();
            }
        }
    }
}
