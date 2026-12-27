using System;
using System.Threading.Tasks;
using Adk360.Platform;
using Silverdash360.Core;

namespace Silverdash360.Services
{
    /// <summary>
    /// The setting for the kit's ConsoleClock, which sets the console's clock from the internet when it's plainly wrong,
    /// as after the clock battery ran out: a wrong clock makes every HTTPS server's certificate look not yet valid, so
    /// art and updates fail. The kit would do it by itself from the start; Program.Main turns that off, as the settings
    /// aren't read yet then, and it's turned on here once they are, unless the user turned it off.
    /// </summary>
    public static class TimeSync
    {
        private const string EnabledSetting = "clock.sync";

        /// <summary>Whether the clock is set when it's wrong; on unless turned off.</summary>
        public static bool Enabled
        {
            get { return Settings.GetBool(EnabledSetting, true); }
            set { Settings.SetBool(EnabledSetting, value); }
        }

        /// <summary>Applies the setting once the settings are read: call before Settings.Load.</summary>
        public static void WatchSettings()
        {
            Settings.Loaded += delegate { Apply(); };
        }

        /// <summary>
        /// Lets the kit set the clock, and has it look now, in the background; or has it leave the clock alone. The kit
        /// logs what it does.
        /// </summary>
        public static void Apply()
        {
            bool on = Enabled;
            ConsoleClock.SetsItself = on;
            if (on)
            {
                _ = ConsoleClock.EnsureAsync();
            }
        }

        /// <summary>
        /// Calls back on the UI thread once HTTPS can work as far as the clock goes: at once when the clock is fine or
        /// the setting is off, else when it's set, or couldn't be (over two minutes with no network). After the settings
        /// are read, whenever it's called. Call it on the UI thread.
        /// </summary>
        public static void WhenReady(Action then)
        {
            if (!Settings.IsLoaded)
            {
                EventHandler loaded = null;
                loaded = delegate
                {
                    Settings.Loaded -= loaded;
                    WhenReady(then);
                };
                Settings.Loaded += loaded;
                return;
            }
            if (!Enabled)
            {
                then();
                return;
            }
            Task<bool> clock = ConsoleClock.EnsureAsync();
            if (clock.IsCompleted)
            {
                then();
                return;
            }
            clock.ContinueWith(delegate { Background.OnUi(then); }, TaskScheduler.Default);
        }
    }
}
