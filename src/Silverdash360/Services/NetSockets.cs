using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Silverdash360.Services
{
    /// <summary>
    /// The servers' (debug, media, FTP) and the network checks' use of .NET's sockets, blocking. No call waits on a
    /// socket for long: waits are Poll in slices of <see cref="Slice"/> ms, then the call. On the console a socket
    /// closed while another thread is in a call on it is closed in XAM only once that call returns, and .NET's
    /// Dispose waits for it, so a server stopped by closing its sockets stops within a slice.
    /// </summary>
    public static class NetSockets
    {
        public const int Slice = 250;

        // The ports ListenAnywhere takes in turn, the first by the time, so a new start doesn't begin where the last did.
        private const int FirstOwnPort = 50000, OwnPorts = 10000;
        private static int nextOwnPort = (Environment.TickCount & int.MaxValue) % OwnPorts;

        /// <summary>
        /// A TCP socket listening on every address at a port of its own, for one connection a client is told of
        /// (<see cref="LocalPort"/> says which). Port 0 isn't used for it: .NET binds with SO_REUSEADDR, and the
        /// console then gives out ports that are in use too, whose connections go to whatever had them first. On a
        /// retail console 1025 is one, and one FTP transfer in 230 got it and stalled.
        /// </summary>
        public static Socket ListenAnywhere(int backlog)
        {
            for (int tries = 1; ; tries++)
            {
                int port = FirstOwnPort + (int)((uint)System.Threading.Interlocked.Increment(ref nextOwnPort) % OwnPorts);
                try
                {
                    return Listen(port, backlog);
                }
                catch (IOException) when (tries < 20)
                {
                    // Taken: the next one.
                }
            }
        }

        /// <summary>A TCP socket listening on every address at port.</summary>
        public static Socket Listen(int port, int backlog)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
#if SILVERDASH_PC
                // The debug server is all that listens on a PC, for tests on the same one.
                socket.Bind(new IPEndPoint(IPAddress.Loopback, port));
#else
                socket.Bind(new IPEndPoint(IPAddress.Any, port));
#endif
                socket.Listen(backlog);
                return socket;
            }
            catch (SocketException e)
            {
                socket.Dispose();
                throw new IOException("Couldn't listen on port " + port + ": " + e.Message, e);
            }
        }

        /// <summary>A TCP socket connected to address and port.</summary>
        public static Socket Connect(IPAddress address, int port)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                socket.Connect(new IPEndPoint(address, port));
                return socket;
            }
            catch (SocketException e)
            {
                socket.Dispose();
                throw new IOException("Couldn't connect to " + address + ":" + port + ": " + e.Message, e);
            }
        }

        /// <summary>A UDP socket bound to a free port, for datagrams and the replies to them.</summary>
        public static Socket Udp()
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            try
            {
                socket.Bind(new IPEndPoint(IPAddress.Any, 0));
                return socket;
            }
            catch (SocketException e)
            {
                socket.Dispose();
                throw new IOException("Couldn't make a UDP socket: " + e.Message, e);
            }
        }

        /// <summary>
        /// Waits up to milliseconds (-1: for ever) until socket has something to read, a connection to accept or has
        /// been closed by the other side; false when the time ran out or stop said so. Throws once it's disposed.
        /// </summary>
        public static bool WaitReadable(this Socket socket, int milliseconds, Func<bool> stop = null)
        {
            long until = milliseconds < 0 ? long.MaxValue : Environment.TickCount64 + milliseconds;
            while (true)
            {
                if (stop != null && stop())
                {
                    return false;
                }
                long left = until - Environment.TickCount64;
                if (left <= 0)
                {
                    return false;
                }
                try
                {
                    if (socket.Poll((int)Math.Min(left, Slice) * 1000, SelectMode.SelectRead))
                    {
                        return true;
                    }
                }
                catch (ObjectDisposedException e)
                {
                    throw new IOException("The socket was closed.", e);
                }
                catch (SocketException e)
                {
                    throw new IOException(e.Message, e);
                }
            }
        }

        /// <summary>The next connection, or null once stop says so. Throws once the listener is closed.</summary>
        public static Socket AcceptWaiting(this Socket listener, Func<bool> stop)
        {
            if (!listener.WaitReadable(-1, stop))
            {
                return null;
            }
            try
            {
                return listener.Accept();
            }
            catch (ObjectDisposedException e)
            {
                throw new IOException("The socket was closed.", e);
            }
            catch (SocketException e)
            {
                throw new IOException("accept failed: " + e.Message, e);
            }
        }

        /// <summary>
        /// Up to count bytes into buffer from offset: 0 once the other side has closed, or stop says so, or nothing
        /// came for milliseconds (-1: no limit) when timeout is false; with timeout true that throws instead.
        /// </summary>
        public static int ReceiveWaiting(this Socket socket, byte[] buffer, int offset, int count, Func<bool> stop = null,
                                         int milliseconds = -1)
        {
            if (!socket.WaitReadable(milliseconds, stop))
            {
                if (milliseconds >= 0 && (stop == null || !stop()))
                {
                    throw new IOException("Nothing came for " + milliseconds / 1000 + " s.");
                }
                return 0;
            }
            try
            {
                return socket.Receive(buffer, offset, count, SocketFlags.None);
            }
            catch (ObjectDisposedException e)
            {
                throw new IOException("The socket was closed.", e);
            }
            catch (SocketException e)
            {
                throw new IOException("recv failed: " + e.Message, e);
            }
        }

        /// <summary>Sends all of count bytes from offset.</summary>
        public static void SendAll(this Socket socket, byte[] buffer, int offset, int count)
        {
            try
            {
                while (count > 0)
                {
                    int sent = socket.Send(buffer, offset, count, SocketFlags.None);
                    if (sent <= 0)
                    {
                        throw new IOException("send failed.");
                    }
                    offset += sent;
                    count -= sent;
                }
            }
            catch (ObjectDisposedException e)
            {
                throw new IOException("The socket was closed.", e);
            }
            catch (SocketException e)
            {
                throw new IOException("send failed: " + e.Message, e);
            }
        }

        /// <summary>Sends text as UTF-8.</summary>
        public static void SendText(this Socket socket, string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            socket.SendAll(bytes, 0, bytes.Length);
        }

        /// <summary>The local port.</summary>
        public static int LocalPort(this Socket socket)
        {
            IPEndPoint local = socket.LocalEndPoint as IPEndPoint;
            return local != null ? local.Port : 0;
        }

        /// <summary>The local IPv4 address as a number (big-endian order), 0 when it's unknown or any.</summary>
        public static uint LocalAddress(this Socket socket)
        {
            IPEndPoint local = socket.LocalEndPoint as IPEndPoint;
            return local != null ? ToNumber(local.Address) : 0;
        }

        /// <summary>An IPv4 address as a number, the first byte highest.</summary>
        public static uint ToNumber(IPAddress address)
        {
            byte[] bytes = address.GetAddressBytes();
            return bytes.Length == 4 ? (uint)(bytes[0] << 24 | bytes[1] << 16 | bytes[2] << 8 | bytes[3]) : 0;
        }

        /// <summary>An IPv4 address from a number, the first byte highest.</summary>
        public static IPAddress FromNumber(uint ip)
        {
            return new IPAddress(new[] { (byte)(ip >> 24), (byte)(ip >> 16), (byte)(ip >> 8), (byte)ip });
        }

        /// <summary>A host's IPv4 address: as written, or looked up with the console's DNS.</summary>
        public static IPAddress Resolve(string host)
        {
            IPAddress address;
            if (IPAddress.TryParse(host, out address))
            {
                return address;
            }
            try
            {
                foreach (IPAddress found in Dns.GetHostAddresses(host))
                {
                    if (found.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return found;
                    }
                }
            }
            catch (SocketException e)
            {
                throw new IOException("Couldn't look up " + host + ": " + e.Message, e);
            }
            throw new IOException("Couldn't find an IPv4 address for " + host + ".");
        }
    }

    /// <summary>Reads lines and bytes from a socket through a buffer, each wait limited (Http's timeout).</summary>
    internal sealed class SocketReader : IDisposable
    {
        private readonly Socket socket;
        private readonly byte[] buffer = new byte[0x10000];
        private readonly int timeout;
        private int start;
        private int end;

        public SocketReader(Socket socket, int timeout)
        {
            this.socket = socket;
            this.timeout = timeout;
        }

        private bool Fill()
        {
            start = 0;
            end = socket.ReceiveWaiting(buffer, 0, buffer.Length, null, timeout);
            return end > 0;
        }

        /// <summary>A line without its CRLF; throws at the end of the stream.</summary>
        public string ReadLine()
        {
            StringBuilder line = new StringBuilder();
            while (true)
            {
                if (start == end && !Fill())
                {
                    throw new IOException("The connection closed.");
                }
                int newline = Array.IndexOf(buffer, (byte)'\n', start, end - start);
                int stop = newline < 0 ? end : newline;
                line.Append(Encoding.UTF8.GetString(buffer, start, stop - start));
                if (newline >= 0)
                {
                    start = newline + 1;
                    return line.ToString().TrimEnd('\r');
                }
                start = end;
                if (line.Length > 16384)
                {
                    throw new IOException("A line too long.");
                }
            }
        }

        public void Dispose()
        {
            socket.Dispose();
        }
    }
}
