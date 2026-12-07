using System;
using Silverdash360.Core;
using Silverdash360.Native;
using Silverdash360.Services.Ftp;
using Silverlight360;

namespace Silverdash360.Services
{
    /// <summary>
    /// Sets the console's clock from the internet when it's plainly wrong: older than this build of Silverdash, as
    /// after the clock battery ran out. A wrong clock makes every HTTPS server's certificate look not yet valid, so
    /// art and updates fail. It asks Windows' time server over SNTP (RFC 4330) and sets the clock with the kernel's
    /// NtSetSystemTime. A setting turns it off.
    /// </summary>
    public static class TimeSync
    {
        public const string Server = "time.windows.com";
        private const int Port = 123;
        private const string EnabledSetting = "clock.sync";
        private const int Attempts = 3;
        private const int ReplyWaitMs = 3000;
        // Seconds from 1601, FILETIME's epoch, to 1900, NTP's.
        private const long SecondsFrom1601To1900 = 9435484800L;
        private static readonly object runLock = new object();
        private static bool running;

        /// <summary>Whether Silverdash sets the clock when it's older than the build; on unless turned off.</summary>
        public static bool Enabled
        {
            get { return Settings.GetBool(EnabledSetting, true); }
            set { Settings.SetBool(EnabledSetting, value); }
        }

        /// <summary>When this build was made, UTC.</summary>
        public static DateTime Built
        {
            get { return new DateTime(BuildInfo.BuiltTicks, DateTimeKind.Utc); }
        }

        /// <summary>Whether the clock is older than the build, so can't be right.</summary>
        public static bool ClockIsWrong
        {
            get { return DateTime.UtcNow < Built; }
        }

        /// <summary>Checks once the settings are read: call before Settings.Load.</summary>
        public static void WatchSettings()
        {
            Settings.Loaded += delegate { CheckSoon(); };
        }

        /// <summary>Sets the clock in the background if it's on and the clock is wrong.</summary>
        public static void CheckSoon()
        {
            if (!Enabled || !ClockIsWrong)
            {
                return;
            }
            lock (runLock)
            {
                if (running)
                {
                    return;
                }
                running = true;
            }
            Log.Write("Clock: {0:u} is older than this build ({1:u}); asking {2}", DateTime.UtcNow, Built, Server);
            Background.Run(() => Sync(), delegate(DateTime set, Exception error)
            {
                lock (runLock)
                {
                    running = false;
                }
                if (error != null)
                {
                    Log.Write("Clock: not set: {0}", error.Message);
                }
                else
                {
                    Log.Write("Clock: set to {0:u} from {1}", set, Server);
                }
            });
        }

        // The server's time, then the clock set to it; on a worker thread.
        private static DateTime Sync()
        {
            uint ip = NativeSocket.Resolve(Server);
            Exception last = null;
            for (int attempt = 0; attempt < Attempts; attempt++)
            {
                try
                {
                    DateTime now = Ask(ip);
                    if (now < Built)
                    {
                        throw new InvalidOperationException("the server's time, " + now.ToString("u") + ", is older than the build");
                    }
                    Set(now);
                    return now;
                }
                catch (Exception e)
                {
                    last = e;
                }
            }
            throw last;
        }

        private static DateTime Ask(uint ip)
        {
            using (NativeSocket socket = NativeSocket.Udp())
            using (NativeBuffer reply = new NativeBuffer(48))
            {
                // A client's request: no leap warning, version 3, mode 3 (client); the rest zero.
                byte[] request = new byte[48];
                request[0] = 0x1B;
                int sent = Environment.TickCount;
                socket.SendTo(request, ip, Port);
                if (!socket.WaitReadable(ReplyWaitMs))
                {
                    throw new TimeoutException("no answer in " + ReplyWaitMs + " ms");
                }
                uint from;
                int port;
                int length = socket.ReceiveFrom(reply, out from, out port);
                int roundTrip = Environment.TickCount - sent;
                byte mode = (byte)(reply.Bytes[0] & 7), stratum = reply.Bytes[1];
                // The transmit time: seconds from 1900, then a 32-bit fraction.
                uint seconds = reply.U32(40), fraction = reply.U32(44);
                if (length < 48 || mode != 4 || stratum == 0 || stratum > 15 || seconds == 0)
                {
                    throw new InvalidOperationException(string.Format(
                        "not a server's answer ({0} bytes, mode {1}, stratum {2})", length, mode, stratum));
                }
                long ticks = (SecondsFrom1601To1900 + seconds) * TimeSpan.TicksPerSecond +
                    (long)((ulong)fraction * TimeSpan.TicksPerSecond >> 32);
                // The answer is half the round trip old by the time it's in.
                return DateTime.FromFileTimeUtc(ticks).AddMilliseconds(roundTrip / 2);
            }
        }

        private static void Set(DateTime utc)
        {
            using (NativeBuffer time = new NativeBuffer(8))
            {
                time.SetU64(0, (ulong)utc.ToFileTimeUtc());
                int status = Kernel.NtSetSystemTime(time.Address, 0);
                if (status < 0)
                {
                    throw new InvalidOperationException("NtSetSystemTime failed: 0x" + status.ToString("X8"));
                }
            }
        }
    }
}
