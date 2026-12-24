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
    /// art and updates fail. It asks Windows' time server over SNTP (RFC 4330) and sets the clock as the Xbox
    /// Dashboard does: in UTC, the time zone applied only when it's shown (DateTime.Now), then telling the
    /// network stack. Not when Xbox Live sets the clock. A setting turns it off.
    /// </summary>
    public static class TimeSync
    {
        public const string Server = "time.windows.com";
        private const int Port = 123;
        private const string EnabledSetting = "clock.sync";
        // Tries, and the wait before each after the first (ms), doubling: a little over two minutes in all, as the
        // dashboard can start before the network is up, when even the server's name can't be looked up.
        private const int Attempts = 7;
        private const int FirstRetryWaitMs = 2000;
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
            if (!Enabled || !ClockIsWrong || XConfig.ClockSetByLive())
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
            Exception last = null;
            for (int attempt = 0; attempt < Attempts; attempt++)
            {
                if (attempt > 0)
                {
                    System.Threading.Thread.Sleep(FirstRetryWaitMs << (attempt - 1));
                    if (!ClockIsWrong)
                    {
                        throw new InvalidOperationException("something else set the clock meanwhile");
                    }
                }
                try
                {
                    // Looked up each time: it fails too while the network isn't up.
                    DateTime now = Ask(NetSockets.Resolve(Server));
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

        private static DateTime Ask(System.Net.IPAddress ip)
        {
            using (System.Net.Sockets.Socket socket = NetSockets.Udp())
            {
                byte[] reply = new byte[48];
                // A client's request: no leap warning, version 3, mode 3 (client); the rest zero.
                byte[] request = new byte[48];
                request[0] = 0x1B;
                // The request's transmit time is any number: the server sends it back as the answer's originate
                // time, which tells its answer to this request from anything else sent to the port.
                byte[] sentAs = new byte[8];
                new Random().NextBytes(sentAs);
                Buffer.BlockCopy(sentAs, 0, request, 40, 8);
                long sent = Environment.TickCount64;
                socket.SendTo(request, new System.Net.IPEndPoint(ip, Port));
                int length;
                while (true)
                {
                    int left = (int)(sent + ReplyWaitMs - Environment.TickCount64);
                    if (left <= 0 || !socket.WaitReadable(left))
                    {
                        throw new TimeoutException("no answer in " + ReplyWaitMs + " ms");
                    }
                    System.Net.EndPoint from = new System.Net.IPEndPoint(System.Net.IPAddress.Any, 0);
                    length = socket.ReceiveFrom(reply, ref from);
                    bool ours = length >= 48;
                    for (int i = 0; ours && i < 8; i++)
                    {
                        ours = reply[24 + i] == sentAs[i];
                    }
                    if (ours)
                    {
                        break;
                    }
                    // Someone else's datagram, or an answer to an earlier try: the wait goes on.
                }
                int roundTrip = (int)(Environment.TickCount64 - sent);
                byte mode = (byte)(reply[0] & 7), stratum = reply[1];
                // The transmit time: seconds from 1900, then a 32-bit fraction.
                long seconds = BigEndian.U32(reply, 40);
                uint fraction = BigEndian.U32(reply, 44);
                if (mode != 4 || stratum == 0 || stratum > 15 || seconds == 0)
                {
                    throw new InvalidOperationException(string.Format(
                        "not a server's answer ({0} bytes, mode {1}, stratum {2})", length, mode, stratum));
                }
                // The seconds wrap in 2036. This build is from after 1968, so a count in the lower half is from after
                // the wrap.
                if (seconds < 0x80000000L)
                {
                    seconds += 1L << 32;
                }
                long ticks = (SecondsFrom1601To1900 + seconds) * TimeSpan.TicksPerSecond +
                    (long)((ulong)fraction * TimeSpan.TicksPerSecond >> 32);
                // The answer is half the round trip old by the time it's in.
                return DateTime.FromFileTimeUtc(ticks).AddMilliseconds(roundTrip / 2);
            }
        }

        private static void Set(DateTime utc)
        {
            XConfig.SetSystemTime(utc);
            XConfig.NoteSystemTime();
        }
    }
}
