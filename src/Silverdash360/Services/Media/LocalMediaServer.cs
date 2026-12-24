using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using Adk360.Platform;
using Silverdash360.Core;
using Silverdash360.Native;
using Silverdash360.Services.Files;
using Silverdash360.Services.Ftp;
using Silverlight360;

namespace Silverdash360.Services.Media
{
    /// <summary>
    /// Serves files on the console's drives over HTTP, for the media player:
    /// the platform's MediaElement plays only from a URI (SetSource with a
    /// stream isn't implemented on the console), so a file on a drive is
    /// given to it as http://127.0.0.1:port/token/path. Byte ranges are
    /// served, so the player can seek. Each URL carries a token made up at
    /// start, so another machine can't read the drives through it.
    /// </summary>
    public sealed class LocalMediaServer
    {
        public const int Port = 4602;
        private const int BlockSize = 0x10000;

        private static readonly Dictionary<string, string> Types = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { ".mp3", "audio/mpeg" }, { ".wma", "audio/x-ms-wma" }, { ".m4a", "audio/mp4" },
            { ".wmv", "video/x-ms-wmv" }, { ".asf", "video/x-ms-asf" }, { ".mp4", "video/mp4" },
            { ".m4v", "video/mp4" }, { ".mov", "video/quicktime" },
            { ".jpg", "image/jpeg" }, { ".jpeg", "image/jpeg" }, { ".png", "image/png" },
        };

        private readonly XboxFileSystem files;
        private readonly object sync = new object();
        private readonly string token;
        private System.Net.Sockets.Socket listener;
        // Requests being served, and the most at once: more are closed unanswered, so a machine on the network
        // can't take all of the title's sockets and threads through this port.
        private int serving;
        private const int MaxConnections = 16;
        // The most header lines, and characters in them, a request may have.
        private const int MaxHeaderLines = 100;
        private const int MaxHeaderChars = 0x8000;

        public LocalMediaServer(XboxFileSystem files)
        {
            this.files = files;
            Random random = new Random();
            token = random.Next(0x10000000, int.MaxValue).ToString("x8") + random.Next(0x10000000, int.MaxValue).ToString("x8");
            Host = "127.0.0.1";
        }

        /// <summary>
        /// The address the player is pointed at: the loopback address, or the
        /// console's own address where loopback doesn't reach the server.
        /// </summary>
        public string Host { get; set; }

        /// <summary>The URL of a file, a path in the file system's tree; starts the server if need be.</summary>
        public Uri UrlFor(string path)
        {
            Start();
            StringBuilder url = new StringBuilder("http://").Append(Host).Append(':').Append(Port).Append('/').Append(token);
            foreach (string part in path.Split('/'))
            {
                if (part.Length > 0)
                {
                    url.Append('/').Append(Uri.EscapeDataString(part));
                }
            }
            return new Uri(url.ToString(), UriKind.Absolute);
        }

        /// <summary>
        /// A URL for media on another machine, such as a media server's: the
        /// player is pointed here and the server fetches it. The console's
        /// player won't play from another machine on the network itself (it
        /// fails at once with 4001), only from the console.
        /// </summary>
        public Uri RelayFor(Uri remote)
        {
            Start();
            // The remote URL in hex as one path segment (escaped, its slashes
            // could come back as slashes), then its file name: the player
            // goes by the name's extension.
            string name = remote.AbsolutePath.Substring(remote.AbsolutePath.LastIndexOf('/') + 1);
            StringBuilder hex = new StringBuilder();
            foreach (byte b in Encoding.UTF8.GetBytes(remote.ToString()))
            {
                hex.Append(b.ToString("x2"));
            }
            return new Uri("http://" + Host + ":" + Port + "/" + token + RelayPrefix + hex + "/" +
                           Uri.EscapeDataString(name.Length > 0 ? name : "media"), UriKind.Absolute);
        }

        // The name a folder of pieces is asked for as a whole by.
        private const string Joined = "joined.wmv";

        /// <summary>
        /// A URL for a file kept in pieces in a folder, Data0000, Data0001 and on, as the console keeps a downloaded
        /// video: the pieces one after another, as one file. Null when the folder has none.
        /// </summary>
        public Uri UrlForPieces(string folder)
        {
            return Pieces(folder).Count > 0 ? UrlFor(XboxFileSystem.Combine(folder, Joined)) : null;
        }

        // The pieces in the folder from Data0000, in order, up to the first that's missing.
        private List<FileEntry> Pieces(string folder)
        {
            List<FileEntry> pieces = new List<FileEntry>();
            FileEntry info = files.Stat(folder);
            if (info == null || !info.IsDirectory)
            {
                return pieces;
            }
            Dictionary<string, FileEntry> found = new Dictionary<string, FileEntry>(StringComparer.OrdinalIgnoreCase);
            foreach (FileEntry entry in files.List(folder))
            {
                if (!entry.IsDirectory)
                {
                    found[entry.Name] = entry;
                }
            }
            FileEntry piece;
            while (found.TryGetValue("Data" + pieces.Count.ToString("0000", CultureInfo.InvariantCulture), out piece))
            {
                pieces.Add(piece);
            }
            return pieces;
        }

        private const string RelayPrefix = "/relay/";
        private const string FetchPrefix = "/fetch/";
        // Request headers a relay sends, by number in its URLs: a plugin's token, say (PLUGINS.md, "Media").
        private readonly List<IDictionary<string, string>> headerSets = new List<IDictionary<string, string>>();
        private const int HeaderSetsKept = 64;
        private static HttpClient fetcher;

        /// <summary>
        /// A URL the player can open for media anywhere, https too, fetched with these request headers. An HLS
        /// playlist it fetches has its variants, segments and keys turned into such URLs too, with the same headers.
        /// </summary>
        public Uri RelayFor(Uri remote, IDictionary<string, string> headers)
        {
            Start();
            int set;
            lock (sync)
            {
                headerSets.Add(headers != null ? new Dictionary<string, string>(headers) : new Dictionary<string, string>());
                if (headerSets.Count > HeaderSetsKept)
                {
                    headerSets[headerSets.Count - HeaderSetsKept - 1] = null;
                }
                set = headerSets.Count - 1;
            }
            return FetchUrl(remote, set);
        }

        private Uri FetchUrl(Uri remote, int set)
        {
            string name = remote.AbsolutePath.Substring(remote.AbsolutePath.LastIndexOf('/') + 1);
            StringBuilder hex = new StringBuilder();
            foreach (byte b in Encoding.UTF8.GetBytes(remote.ToString()))
            {
                hex.Append(b.ToString("x2"));
            }
            return new Uri("http://" + Host + ":" + Port + "/" + token + FetchPrefix + set + "/" + hex + "/" +
                           Uri.EscapeDataString(name.Length > 0 ? name : "media"), UriKind.Absolute);
        }

        // Fetches it over HttpClient (https too) with the set's headers and the player's range, and hands the answer
        // over as it comes; a playlist's URLs are turned into the relay's first.
        private void Fetch(Answer client, string rest, string method, string range)
        {
            string[] parts = rest.Split('/');
            int set;
            IDictionary<string, string> headers = null;
            if (parts.Length < 2 || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out set))
            {
                Reply(client, "404 Not Found", null);
                return;
            }
            lock (sync)
            {
                headers = set >= 0 && set < headerSets.Count ? headerSets[set] : null;
            }
            if (headers == null)
            {
                Reply(client, "404 Not Found", null);
                return;
            }
            Uri remote = new Uri(FromHex(parts[1]), UriKind.Absolute);
            lock (sync)
            {
                if (fetcher == null)
                {
                    // Few connections, soon closed: a title has 32 TCP sockets in all, the player's and this server's
                    // included, and a closed one is held for a while yet.
                    fetcher = new HttpClient(new SocketsHttpHandler
                    {
                        AllowAutoRedirect = true,
                        MaxConnectionsPerServer = 4,
                        PooledConnectionIdleTimeout = TimeSpan.FromSeconds(10),
                        ConnectCallback = ConnectWideAsync,
                    })
                    { Timeout = TimeSpan.FromSeconds(15) };
                }
            }
            using (HttpRequestMessage request = new HttpRequestMessage(method == "HEAD" ? HttpMethod.Head : HttpMethod.Get, remote))
            {
                foreach (KeyValuePair<string, string> header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
                if (range != null)
                {
                    request.Headers.TryAddWithoutValidation("Range", range);
                }
                HttpResponseMessage sent;
                try
                {
                    sent = fetcher.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult();
                }
                catch (Exception e)
                {
                    Log.Write("Media server: {0} {1}{2} failed: {3}", method, remote, range != null ? " " + range : "", e.GetBaseException().Message);
                    throw;
                }
                using (HttpResponseMessage response = sent)
                {
                    string type = response.Content.Headers.ContentType != null ? response.Content.Headers.ContentType.MediaType ?? "" : "";
                    bool playlist = type.IndexOf("mpegurl", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    remote.AbsolutePath.EndsWith(".m3u8", StringComparison.OrdinalIgnoreCase);
                    int status = (int)response.StatusCode;
                    StringBuilder header = new StringBuilder();
                    header.Append("HTTP/1.1 ").Append(status).Append(' ').Append(StatusText(status)).Append("\r\n");
                    if (playlist && response.IsSuccessStatusCode)
                    {
                        string text;
                        using (CancellationTokenSource wait = new CancellationTokenSource(Http.Timeout))
                        {
                            try
                            {
                                text = response.Content.ReadAsStringAsync(wait.Token).GetAwaiter().GetResult();
                            }
                            catch (OperationCanceledException)
                            {
                                throw new IOException(Strings.Get("MediaSource.Http.NoAnswer"));
                            }
                        }
                        byte[] body = Encoding.UTF8.GetBytes(RewritePlaylist(text, response.RequestMessage.RequestUri ?? remote, set));
                        header.Append("Content-Type: application/vnd.apple.mpegurl\r\nContent-Length: ").Append(body.Length).Append("\r\nConnection: close\r\n\r\n");
                        client.Send(header.ToString());
                        if (method != "HEAD")
                        {
                            SendBytes(client, body);
                        }
                        Log.Write("Media server: {0} {1}: {2}, a playlist of {3} bytes{4}", method, remote, status, body.Length, client.Via);
                        return;
                    }
                    if (type.Length > 0)
                    {
                        header.Append("Content-Type: ").Append(type).Append("\r\n");
                    }
                    long? length = response.Content.Headers.ContentLength;
                    if (length.HasValue)
                    {
                        header.Append("Content-Length: ").Append(length.Value).Append("\r\n");
                    }
                    if (response.Content.Headers.ContentRange != null)
                    {
                        header.Append("Content-Range: ").Append(response.Content.Headers.ContentRange).Append("\r\n");
                    }
                    if (response.Headers.AcceptRanges.Count > 0)
                    {
                        header.Append("Accept-Ranges: ").Append(string.Join(", ", response.Headers.AcceptRanges)).Append("\r\n");
                    }
                    header.Append("Connection: close\r\n\r\n");
                    client.Send(header.ToString());
                    if (method == "HEAD")
                    {
                        return;
                    }
                    long sentBytes = 0;
                    long started = Environment.TickCount64;
                    string ended = "done";
                    try
                    {
                        using (Stream stream = response.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
                        using (NativeBuffer block = new NativeBuffer(BlockSize))
                        {
                            int got;
                            while ((got = ReadUpstream(stream, block.Bytes, BlockSize)) > 0)
                            {
                                client.Send(block, got);
                                sentBytes += got;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        ended = e.GetBaseException().Message;
                        throw;
                    }
                    finally
                    {
                        Log.Write("Media server: {0} {1}{2}: {3}, {4} of {5} bytes in {6} ms, {7}{8}", method, remote,
                                  range != null ? " " + range : "", status, sentBytes, length.HasValue ? length.Value.ToString() : "?",
                                  Environment.TickCount64 - started, ended, client.Via);
                    }
                }
            }
        }

        // Up to count bytes of a fetched body; throws when the server sends nothing for a while, so a server that
        // stops mid-answer doesn't hold the request's thread and sockets for ever.
        private static int ReadUpstream(Stream stream, byte[] target, int count)
        {
            using (CancellationTokenSource wait = new CancellationTokenSource(Http.Timeout))
            {
                try
                {
                    return stream.ReadAsync(target, 0, count, wait.Token).GetAwaiter().GetResult();
                }
                catch (OperationCanceledException)
                {
                    throw new IOException(Strings.Get("MediaSource.Http.NoAnswer"));
                }
            }
        }

        // The relay's connections keep the title's receive buffer, 63 KB (4.2 MB/s from a host 15 ms away, where a
        // stream needs under 1). With 255 KB, the most a socket gets, the relay stalled: a segment went to the player
        // for a second, then the relay's send to it failed after 21 s (10060, XAM giving up on data never acknowledged)
        // and the picture froze. The upstream data the relay hadn't read yet filled XAM's network memory, one pool of
        // about 270 KB for all the title's sockets, so the segments to the player on loopback were dropped while the
        // relay, stuck sending, never read upstream.
        // Mux's test stream froze each time with 255 KB and played each time with 63 KB on the devkit (2026-12-12).
        // The player now takes the server's answers through its callback I/O (Fetch(MediaFetch)), with no loopback,
        // but several sockets above 64 KB still stall each other once their readers fall behind (the ADK's
        // docs/media.md, "Network memory"), so the title's buffer stays.
        /// <summary>The receive buffer the relay asks for on its connections, 0 for the title's; media.relaybuffer sets it.</summary>
        public static int UpstreamReceiveBuffer { get; set; }

        private static async System.Threading.Tasks.ValueTask<Stream> ConnectWideAsync(SocketsHttpConnectionContext context,
                                                                                     System.Threading.CancellationToken cancel)
        {
            System.Net.Sockets.Socket socket = new System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, System.Net.Sockets.ProtocolType.Tcp)
            {
                NoDelay = true,
            };
            try
            {
                if (UpstreamReceiveBuffer > 0)
                {
                    socket.ReceiveBufferSize = UpstreamReceiveBuffer;
                }
                await socket.ConnectAsync(context.DnsEndPoint, cancel).ConfigureAwait(false);
                return new System.Net.Sockets.NetworkStream(socket, true);
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }

        private static void SendBytes(Answer client, byte[] body)
        {
            using (NativeBuffer block = new NativeBuffer(BlockSize))
            {
                for (int at = 0; at < body.Length; at += BlockSize)
                {
                    int count = Math.Min(BlockSize, body.Length - at);
                    Buffer.BlockCopy(body, at, block.Bytes, 0, count);
                    client.Send(block, count);
                }
            }
        }

        // Variants up to this bandwidth are kept, the best of them; the player decodes in software.
        private const long MostBandwidth = 3000000;

        // An HLS playlist with each URL (a variant, a segment, a key or a map: a line of its own, or URI="...") made
        // absolute and turned into the relay's, with the same headers. A master playlist keeps one variant: the
        // player opens every variant listed at once, a connection each.
        private string RewritePlaylist(string text, Uri playlist, int set)
        {
            StringBuilder written = new StringBuilder();
            string[] lines = text.Replace("\r\n", "\n").Split('\n');
            int keep = ChooseVariant(lines);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (keep >= 0 && line.StartsWith("#EXT-X-STREAM-INF", StringComparison.Ordinal) && i != keep)
                {
                    // Another variant: this line and its URL, the next line that isn't a comment.
                    while (i + 1 < lines.Length && (lines[i + 1].Trim().Length == 0 || lines[i + 1].Trim().StartsWith("#")))
                    {
                        i++;
                    }
                    i++;
                    continue;
                }
                if (line.Length == 0)
                {
                    written.Append('\n');
                    continue;
                }
                if (line.StartsWith("#"))
                {
                    int at = line.IndexOf("URI=\"", StringComparison.Ordinal);
                    if (at >= 0)
                    {
                        int end = line.IndexOf('"', at + 5);
                        if (end > at)
                        {
                            string uri = line.Substring(at + 5, end - at - 5);
                            line = line.Substring(0, at + 5) + FetchUrl(new Uri(playlist, uri), set) + line.Substring(end);
                        }
                    }
                    written.Append(line).Append('\n');
                    continue;
                }
                written.Append(FetchUrl(new Uri(playlist, line), set)).Append('\n');
            }
            return written.ToString();
        }

        // The #EXT-X-STREAM-INF line of the variant to keep: the highest bandwidth up to MostBandwidth, else the lowest;
        // -1 in a playlist with no variants.
        private static int ChooseVariant(string[] lines)
        {
            int best = -1, lowest = -1;
            long bestRate = -1, lowestRate = long.MaxValue;
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (!line.StartsWith("#EXT-X-STREAM-INF", StringComparison.Ordinal))
                {
                    continue;
                }
                long rate = 0;
                int at = line.IndexOf("BANDWIDTH=", StringComparison.Ordinal);
                if (at >= 0)
                {
                    int end = at + 10;
                    while (end < line.Length && char.IsDigit(line[end]))
                    {
                        end++;
                    }
                    long.TryParse(line.Substring(at + 10, end - at - 10), NumberStyles.Integer, CultureInfo.InvariantCulture, out rate);
                }
                if (rate <= MostBandwidth && rate > bestRate)
                {
                    best = i;
                    bestRate = rate;
                }
                if (rate < lowestRate)
                {
                    lowest = i;
                    lowestRate = rate;
                }
            }
            return best >= 0 ? best : lowest;
        }

        private static string FromHex(string hex)
        {
            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = byte.Parse(hex.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            }
            return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
        }

        private void Start()
        {
            System.Net.Sockets.Socket started;
            lock (sync)
            {
                if (listener != null)
                {
                    return;
                }
                listener = started = NetSockets.Listen(Port, 4);
            }
            new Thread(Accept) { IsBackground = true, Name = "Media server" }.Start(started);
            Log.Write("Media server listening on port {0}", Port);
        }

        private void Accept(object state)
        {
            System.Net.Sockets.Socket socket = (System.Net.Sockets.Socket)state;
            while (true)
            {
                System.Net.Sockets.Socket client;
                try
                {
                    client = socket.AcceptWaiting(null);
                }
                catch (Exception e)
                {
                    Log.Write("Media server stopped: {0}", e.Message);
                    // Closed, so the port is free when the next URL asked for starts a new listener.
                    lock (sync)
                    {
                        if (ReferenceEquals(listener, socket))
                        {
                            listener = null;
                        }
                    }
                    socket.Dispose();
                    return;
                }
                if (client == null)
                {
                    continue;
                }
                if (Interlocked.Increment(ref serving) > MaxConnections)
                {
                    Interlocked.Decrement(ref serving);
                    client.Dispose();
                    continue;
                }
                try
                {
                    new Thread(Serve) { IsBackground = true, Name = "Media request" }.Start(client);
                }
                catch (Exception e)
                {
                    Log.Write("Media request dropped: {0}", e.Message);
                    Interlocked.Decrement(ref serving);
                    client.Dispose();
                }
            }
        }

        private void Serve(object state)
        {
            System.Net.Sockets.Socket client = (System.Net.Sockets.Socket)state;
            SocketReader reader = new SocketReader(client, Http.Timeout);
            try
            {
                string request = reader.ReadLine();
                string[] parts = request.Split(' ');
                // Without the token nothing is served, so nothing more is read either.
                if (parts.Length < 2 || !parts[1].StartsWith("/" + token + "/", StringComparison.Ordinal))
                {
                    Reply(new SocketAnswer(client), "404 Not Found", null);
                    return;
                }
                Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                string line;
                int lines = 0, chars = 0;
                while ((line = reader.ReadLine()).Length > 0)
                {
                    chars += line.Length;
                    if (++lines > MaxHeaderLines || chars > MaxHeaderChars)
                    {
                        throw new IOException("Too many headers.");
                    }
                    int colon = line.IndexOf(':');
                    if (colon > 0)
                    {
                        headers[line.Substring(0, colon).Trim()] = line.Substring(colon + 1).Trim();
                    }
                }
                if (parts[0] != "GET" && parts[0] != "HEAD")
                {
                    Reply(new SocketAnswer(client), "405 Method Not Allowed", null);
                    return;
                }
                string range;
                headers.TryGetValue("Range", out range);
                Route(new SocketAnswer(client), parts[1], parts[0], range);
            }
            catch (Exception e)
            {
                // A player that has what it wants closes the connection.
                Log.Write("Media request ended: {0}", e is IOException ? e.Message : e.ToString());
            }
            finally
            {
                reader.Dispose();
                Interlocked.Decrement(ref serving);
            }
        }

        // Answers a GET or HEAD of target (the path and query) with the Range asked for, if any.
        private void Route(Answer client, string target, string method, string range)
        {
            if (target.StartsWith("/" + token + FetchPrefix))
            {
                Fetch(client, target.Substring(token.Length + 1 + FetchPrefix.Length), method, range);
                return;
            }
            if (target.StartsWith("/" + token + RelayPrefix))
            {
                string hex = target.Substring(token.Length + 1 + RelayPrefix.Length);
                int slash = hex.IndexOf('/');
                Relay(client, new Uri(FromHex(slash >= 0 ? hex.Substring(0, slash) : hex), UriKind.Absolute), method, range);
                return;
            }
            string path = PathOf(target);
            if (path != null && path.EndsWith("/" + Joined, StringComparison.Ordinal))
            {
                string folder = path.Substring(0, path.Length - Joined.Length - 1);
                List<FileEntry> pieces = Pieces(folder);
                long whole = 0;
                foreach (FileEntry piece in pieces)
                {
                    whole += piece.Size;
                }
                if (pieces.Count > 0)
                {
                    Send(client, folder, whole, range, method == "HEAD", pieces);
                    return;
                }
            }
            FileEntry entry = path != null ? files.Stat(path) : null;
            if (entry == null || entry.IsDirectory)
            {
                Reply(client, "404 Not Found", null);
                return;
            }
            Send(client, path, entry.Size, range, method == "HEAD");
        }

        /// <summary>
        /// Whether source is one of this server's URLs, which <see cref="Fetch(MediaFetch)"/> serves to the player
        /// without a socket.
        /// </summary>
        public bool Serves(string source)
        {
            return source != null && source.StartsWith("http://" + Host + ":" + Port + "/" + token + "/", StringComparison.Ordinal);
        }

        /// <summary>
        /// Serves one of this server's URLs to the player through its callback I/O (MediaPlayer.Open(url, fetch)):
        /// the same answer a request over loopback gets, written into the fetch, with no socket between them. A
        /// playlist's URLs are this server's too, so its segments come this way as well.
        /// </summary>
        public void Fetch(MediaFetch request)
        {
            Uri url = new Uri(request.Url, UriKind.Absolute);
            string range = request.Offset > 0 || request.End > 0
                ? "bytes=" + request.Offset.ToString(CultureInfo.InvariantCulture) + "-" +
                  (request.End > 0 ? (request.End - 1).ToString(CultureInfo.InvariantCulture) : "")
                : null;
            Route(new FetchAnswer(request), url.PathAndQuery, "GET", range);
        }

        // Where a handler's answer goes: an HTTP response over a socket, or the player's fetch.
        private abstract class Answer
        {
            // How the answer goes, for the log: empty over a socket.
            public virtual string Via { get { return ""; } }

            // The status line and headers, as HTTP has them, ending in a blank line.
            public abstract void Send(string header);

            public abstract void Send(NativeBuffer block, int count);
        }

        private sealed class SocketAnswer : Answer
        {
            private readonly System.Net.Sockets.Socket socket;

            public SocketAnswer(System.Net.Sockets.Socket socket)
            {
                this.socket = socket;
            }

            public override void Send(string header)
            {
                socket.SendText(header);
            }

            public override void Send(NativeBuffer block, int count)
            {
                socket.SendAll(block.Bytes, 0, count);
            }
        }

        // Reads the status and the range from the header; a body from byte 0 where the fetch asked for more (a server
        // that ignored the Range) is skipped up to the offset asked.
        private sealed class FetchAnswer : Answer
        {
            private readonly MediaFetch fetch;
            private long skip;

            public FetchAnswer(MediaFetch fetch)
            {
                this.fetch = fetch;
            }

            public override string Via { get { return ", to the player directly"; } }

            public override void Send(string header)
            {
                string[] lines = header.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                string[] status = lines.Length > 0 ? lines[0].Split(' ') : new string[0];
                int code;
                if (status.Length < 2 || !int.TryParse(status[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out code))
                {
                    throw new IOException("no status in the answer");
                }
                if (code == 404)
                {
                    throw new FileNotFoundException(fetch.Url);
                }
                if (code >= 400)
                {
                    throw new IOException("status " + code);
                }
                long length = -1, total = -1;
                foreach (string line in lines)
                {
                    int colon = line.IndexOf(':');
                    if (colon <= 0)
                    {
                        continue;
                    }
                    string name = line.Substring(0, colon).Trim();
                    string value = line.Substring(colon + 1).Trim();
                    long number;
                    if (name.Equals("Content-Length", StringComparison.OrdinalIgnoreCase) &&
                        long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
                    {
                        length = number;
                    }
                    else if (name.Equals("Content-Range", StringComparison.OrdinalIgnoreCase))
                    {
                        int slash = value.LastIndexOf('/');
                        if (slash >= 0 && long.TryParse(value.Substring(slash + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
                        {
                            total = number;
                        }
                    }
                }
                if (code == 200)
                {
                    total = length;
                    skip = fetch.Offset;
                }
                fetch.Start(total);
            }

            public override void Send(NativeBuffer block, int count)
            {
                int from = (int)Math.Min(skip, count);
                skip -= from;
                if (count > from)
                {
                    fetch.Write(new ReadOnlySpan<byte>(block.Bytes, from, count - from));
                }
            }
        }

        // The file a request's path names, or null for one without the token.
        private string PathOf(string target)
        {
            string prefix = "/" + token + "/";
            if (!target.StartsWith(prefix))
            {
                return null;
            }
            StringBuilder path = new StringBuilder();
            foreach (string part in target.Substring(prefix.Length).Split('?')[0].Split('/'))
            {
                string name = Uri.UnescapeDataString(part);
                if (name.Length == 0 || name == "." || name == "..")
                {
                    continue;
                }
                path.Append('/').Append(name);
            }
            return path.Length > 0 ? path.ToString() : null;
        }

        private void Send(Answer client, string path, long size, string range, bool headOnly, List<FileEntry> pieces = null)
        {
            long start = 0, end = size - 1;
            bool partial = false;
            if (range != null && range.StartsWith("bytes="))
            {
                string[] bounds = range.Substring(6).Split(',')[0].Split('-');
                long value;
                if (bounds[0].Length > 0 && long.TryParse(bounds[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                {
                    start = value;
                    if (bounds.Length > 1 && long.TryParse(bounds[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                    {
                        end = Math.Min(value, size - 1);
                    }
                }
                else if (bounds.Length > 1 && long.TryParse(bounds[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                {
                    // bytes=-n: the last n bytes.
                    start = Math.Max(0, size - value);
                }
                partial = true;
            }
            // Past the end, or a range that ends before it starts.
            if (size > 0 && (start >= size || end < start))
            {
                Reply(client, "416 Range Not Satisfiable", "Content-Range: bytes */" + size + "\r\n");
                return;
            }
            string type;
            int dot = path.LastIndexOf('.');
            if (dot < 0 || !Types.TryGetValue(path.Substring(dot), out type))
            {
                type = "application/octet-stream";
            }
            StringBuilder header = new StringBuilder();
            header.Append("HTTP/1.1 ").Append(partial ? "206 Partial Content" : "200 OK").Append("\r\n");
            header.Append("Content-Type: ").Append(type).Append("\r\n");
            header.Append("Content-Length: ").Append(end - start + 1).Append("\r\n");
            header.Append("Accept-Ranges: bytes\r\n");
            if (partial)
            {
                header.Append("Content-Range: bytes ").Append(start).Append('-').Append(end).Append('/').Append(size).Append("\r\n");
            }
            header.Append("Connection: close\r\n\r\n");
            client.Send(header.ToString());
            if (headOnly)
            {
                return;
            }
            if (pieces != null)
            {
                SendPieces(client, path, pieces, start, end);
                return;
            }
            // Straight from the drive to the socket through one pinned buffer.
            using (KernelFile file = files.OpenRead(path))
            using (NativeBuffer block = new NativeBuffer(BlockSize))
            {
                long at = start;
                while (at <= end)
                {
                    int read = file.Read(block, (int)Math.Min(BlockSize, end - at + 1), at);
                    if (read <= 0)
                    {
                        break;
                    }
                    client.Send(block, read);
                    at += read;
                }
            }
        }

        // The bytes from start to end of the folder's pieces put together.
        private void SendPieces(Answer client, string folder, List<FileEntry> pieces, long start, long end)
        {
            long first = 0;
            using (NativeBuffer block = new NativeBuffer(BlockSize))
            {
                foreach (FileEntry piece in pieces)
                {
                    long last = Math.Min(end, first + piece.Size - 1);
                    if (start <= last)
                    {
                        using (KernelFile file = files.OpenRead(XboxFileSystem.Combine(folder, piece.Name)))
                        {
                            while (start <= last)
                            {
                                int read = file.Read(block, (int)Math.Min(BlockSize, last - start + 1), start - first);
                                if (read <= 0)
                                {
                                    return;
                                }
                                client.Send(block, read);
                                start += read;
                            }
                        }
                    }
                    first += piece.Size;
                    if (first > end)
                    {
                        return;
                    }
                }
            }
        }

        // Fetches the remote media with the player's range and hands the
        // answer over as it comes.
        private static void Relay(Answer client, Uri remote, string method, string range)
        {
            Dictionary<string, string> asked = new Dictionary<string, string>();
            if (range != null)
            {
                asked["Range"] = range;
            }
            using (Http.Response response = Http.Send(method, remote, asked, null))
            {
                StringBuilder header = new StringBuilder();
                header.Append("HTTP/1.1 ").Append(response.Status).Append(' ').Append(StatusText(response.Status)).Append("\r\n");
                foreach (string name in RelayedHeaders)
                {
                    string value = response.Header(name);
                    if (value != null)
                    {
                        header.Append(name).Append(": ").Append(value).Append("\r\n");
                    }
                }
                header.Append("Connection: close\r\n\r\n");
                client.Send(header.ToString());
                if (method == "HEAD")
                {
                    return;
                }
                long left = response.ContentLength;
                using (NativeBuffer block = new NativeBuffer(BlockSize))
                {
                    while (left != 0)
                    {
                        int want = left < 0 ? BlockSize : (int)Math.Min(BlockSize, left);
                        int got = response.Read(block.Bytes, 0, want);
                        if (got <= 0)
                        {
                            break;
                        }
                        client.Send(block, got);
                        if (left > 0)
                        {
                            left -= got;
                        }
                    }
                }
            }
        }

        private static readonly string[] RelayedHeaders =
        {
            // Not Transfer-Encoding: Http gives the body without the chunked framing, and the answer ends at the close.
            "Content-Type", "Content-Length", "Content-Range", "Accept-Ranges",
        };

        private static string StatusText(int status)
        {
            switch (status)
            {
                case 200: return "OK";
                case 206: return "Partial Content";
                case 404: return "Not Found";
                case 416: return "Range Not Satisfiable";
                default: return "Status";
            }
        }

        private static void Reply(Answer client, string status, string headers)
        {
            client.Send("HTTP/1.1 " + status + "\r\n" + (headers ?? "") + "Content-Length: 0\r\nConnection: close\r\n\r\n");
        }
    }
}
