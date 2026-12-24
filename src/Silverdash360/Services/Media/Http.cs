using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Silverdash360.Core;
using Silverlight360;

namespace Silverdash360.Services.Media
{
    /// <summary>
    /// Plain HTTP for media servers on the local network (their descriptions and their SOAP actions), the relay of
    /// their streams and the Xbox Marketplace's images and catalog, over .NET's HttpClient. Each call blocks its
    /// thread until the status and headers are in; the body is read as it's asked for. Redirects are left to the
    /// caller, and the body comes as the server sent it, without the chunked framing.
    /// </summary>
    public static class Http
    {
        public const int Timeout = 15000;

        /// <summary>
        /// For testing, from the debug server's net.offline: how a request
        /// to the internet fails, as on a console without it. "dns": its
        /// name doesn't resolve, as with no network or no DNS server;
        /// "noroute": it goes to an address nothing answers, as when the
        /// router has no internet. Null for the real thing. Servers named by
        /// an address, as media servers on the network are, are left alone.
        /// </summary>
        public static string OfflineMode { get; set; }

        // What a request goes to instead under OfflineMode: a name the DNS
        // can't know (.invalid is reserved for that), and an address in a
        // private range that nothing on the network has.
        private const string NoSuchHost = "silverdash-offline.invalid";
        private const string NoRouteAddress = "10.255.255.1";

        /// <summary>The URL a request goes to under <see cref="OfflineMode"/>.</summary>
        public static Uri Offline(Uri url)
        {
            string mode = OfflineMode;
            IPAddress address;
            if (mode == null || IPAddress.TryParse(url.Host, out address))
            {
                return url;
            }
            UriBuilder offline = new UriBuilder(url) { Host = mode == "dns" ? NoSuchHost : NoRouteAddress };
            return offline.Uri;
        }

        /// <summary>The most bytes a whole body is read to when its reader names no limit, and the most as text.</summary>
        public const long MostBytes = 32L << 20;
        public const long MostText = 8L << 20;

        /// <summary>A body longer than its reader takes.</summary>
        public sealed class TooLargeException : IOException
        {
            public TooLargeException() : base("The server's answer is too large.")
            {
            }
        }

        public sealed class Response : IDisposable
        {
            private HttpResponseMessage message;
            private Stream body;

            public int Status;
            public Dictionary<string, string> Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            internal Response(HttpResponseMessage message, Stream body)
            {
                this.message = message;
                this.body = body;
                Status = (int)message.StatusCode;
                foreach (KeyValuePair<string, IEnumerable<string>> header in message.Headers)
                {
                    Headers[header.Key] = string.Join(", ", header.Value);
                }
                foreach (KeyValuePair<string, IEnumerable<string>> header in message.Content.Headers)
                {
                    Headers[header.Key] = string.Join(", ", header.Value);
                }
            }

            public string Header(string name)
            {
                string value;
                return Headers.TryGetValue(name, out value) ? value : null;
            }

            /// <summary>The body's length, or -1 when the server didn't say.</summary>
            public long ContentLength
            {
                get
                {
                    long length;
                    return long.TryParse(Header("Content-Length"), NumberStyles.Integer, CultureInfo.InvariantCulture, out length)
                        ? length : -1;
                }
            }

            /// <summary>Up to count bytes of the body; 0 at its end. Throws when the server sends nothing for a while.</summary>
            public int Read(byte[] target, int offset, int count)
            {
                using (CancellationTokenSource wait = new CancellationTokenSource(Timeout))
                {
                    try
                    {
                        return body.ReadAsync(target, offset, count, wait.Token).GetAwaiter().GetResult();
                    }
                    catch (OperationCanceledException)
                    {
                        throw new IOException(Strings.Get("MediaSource.Http.NoAnswer"));
                    }
                }
            }

            /// <summary>The whole body as text; throws <see cref="TooLargeException"/> past <see cref="MostText"/>.</summary>
            public string ReadText()
            {
                byte[] bytes = ReadBytes(MostText);
                return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
            }

            /// <summary>The whole body; throws <see cref="TooLargeException"/> past <see cref="MostBytes"/>.</summary>
            public byte[] ReadBytes()
            {
                return ReadBytes(MostBytes);
            }

            /// <summary>
            /// The whole body, up to most bytes: a longer one, by its Content-Length or as it comes, throws
            /// <see cref="TooLargeException"/>, so no server can have the console's memory filled.
            /// </summary>
            public byte[] ReadBytes(long most)
            {
                long length = ContentLength;
                if (length > most)
                {
                    throw new TooLargeException();
                }
                MemoryStream all = new MemoryStream(length > 0 && length < int.MaxValue ? (int)length : 0x4000);
                byte[] block = new byte[0x4000];
                int got;
                while ((got = Read(block, 0, block.Length)) > 0)
                {
                    if (all.Length + got > most)
                    {
                        throw new TooLargeException();
                    }
                    all.Write(block, 0, got);
                }
                if (length >= 0 && all.Length < length)
                {
                    throw new IOException(Strings.Get("MediaSource.Http.ClosedEarly"));
                }
                return all.ToArray();
            }

            public void Dispose()
            {
                if (body != null)
                {
                    body.Dispose();
                    body = null;
                }
                if (message != null)
                {
                    message.Dispose();
                    message = null;
                }
            }
        }

        private static readonly object ClientLock = new object();
        private static HttpClient client;

        // One client for every server: few connections, soon closed, as a title has 32 TCP sockets in all.
        private static HttpClient Client
        {
            get
            {
                lock (ClientLock)
                {
                    if (client == null)
                    {
                        client = new HttpClient(new SocketsHttpHandler
                        {
                            AllowAutoRedirect = false,
                            AutomaticDecompression = DecompressionMethods.None,
                            UseCookies = false,
                            UseProxy = false,
                            ConnectTimeout = TimeSpan.FromMilliseconds(Timeout),
                            MaxConnectionsPerServer = 4,
                            PooledConnectionIdleTimeout = TimeSpan.FromSeconds(10),
                        })
                        { Timeout = System.Threading.Timeout.InfiniteTimeSpan };
                        client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Silverdash360 UPnP/1.0 DLNADOC/1.50");
                    }
                    return client;
                }
            }
        }

        /// <summary>Sends a request and reads the status line and headers; the body is left to read.</summary>
        public static Response Send(string method, Uri url, IDictionary<string, string> headers, byte[] body)
        {
            url = Offline(url);
            Activity.Art = "connecting to " + url.Host;
            using (HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(method), url))
            {
                string type = null;
                if (headers != null)
                {
                    foreach (KeyValuePair<string, string> header in headers)
                    {
                        if (string.Equals(header.Key, "Content-Type", StringComparison.OrdinalIgnoreCase))
                        {
                            type = header.Value;
                        }
                        else
                        {
                            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                        }
                    }
                }
                if (body != null)
                {
                    request.Content = new ByteArrayContent(body);
                    if (type != null)
                    {
                        request.Content.Headers.TryAddWithoutValidation("Content-Type", type);
                    }
                }
                HttpResponseMessage message = null;
                Stream stream = null;
                using (CancellationTokenSource wait = new CancellationTokenSource(Timeout * 2))
                {
                    try
                    {
                        message = Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, wait.Token).GetAwaiter().GetResult();
                        stream = message.Content.ReadAsStreamAsync(wait.Token).GetAwaiter().GetResult();
                        return new Response(message, stream);
                    }
                    catch (Exception e)
                    {
                        if (stream != null)
                        {
                            stream.Dispose();
                        }
                        if (message != null)
                        {
                            message.Dispose();
                        }
                        if (e is OperationCanceledException)
                        {
                            throw new IOException(Strings.Get("MediaSource.Http.NoAnswer"));
                        }
                        if (e is HttpRequestException)
                        {
                            throw new IOException(e.GetBaseException().Message, e);
                        }
                        throw;
                    }
                }
            }
        }

        /// <summary>A GET's body as text; throws for a status other than 200.</summary>
        public static string GetText(Uri url)
        {
            using (Response response = Send("GET", url, null, null))
            {
                if (response.Status != 200)
                {
                    throw new IOException(Strings.Format("MediaSource.Http.Answered", url, response.Status));
                }
                return response.ReadText();
            }
        }
    }
}
