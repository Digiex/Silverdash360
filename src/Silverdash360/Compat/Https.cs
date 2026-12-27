// Silverlight360.Https's client, as Silverdash's shared services call it, over .NET's own HttpClient: TLS through the
// OpenSSL the host already links (the runtime's crypto shim), so the package has no https360.dll (curl and Mbed TLS,
// 1.7 MB) to load. Servers are checked against Mozilla's roots staged as game:\ssl\cert.pem, OpenSSL's default file.
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;

namespace Silverlight360.Https
{
    /// <summary>HTTP and HTTPS requests; each blocks until its response is in, so make them on a thread of their own.</summary>
    public sealed class HttpsClient : IDisposable
    {
        private const int MaxRedirects = 10;

        private HttpClient client;
        private SocketsHttpHandler handler;
        private bool configuredInsecure;
        private bool configuredUncheckable;
        private volatile string certificateProblem;
        private int configuredConnect = -1;
        private CancellationTokenSource cancel = new CancellationTokenSource();
        private long received, total = -1;

        public HttpsClient()
        {
            FollowRedirects = true;
            ConnectTimeoutSeconds = 30;
        }

        // The Https360 caller's CA file is staged as OpenSSL's default instead (the project's ssl\cert.pem).
        public HttpsClient(string caFile) : this()
        {
        }

        /// <summary>Https360 set its DLL's heap up here; HttpClient needs nothing.</summary>
        public static void Start(uint heapBytes)
        {
        }

        public static uint Version => 0;

        public static uint HeapCommitted => 0;

        public static uint HeapPeak => 0;

        public bool FollowRedirects { get; set; }

        public int TimeoutSeconds { get; set; }

        public int ConnectTimeoutSeconds { get; set; }

        /// <summary>The most a response may hold, a Download's too: the rest isn't read, and the request fails.</summary>
        public long MaxResponseBytes { get; set; }

        public bool Insecure { get; set; }

        /// <summary>Goes on when a server's certificate can't be checked, as it's out of its dates or from an authority
        /// that isn't known here (<see cref="HttpsResponse.CertificateProblem"/> says so). One for another server, revoked
        /// or damaged still fails. Whoever is between the console and the server can then answer as the server.</summary>
        public bool AllowUncheckable { get; set; }

        public bool Verbose { get; set; }

        public void Resolve(string entry) => throw new NotSupportedException("Resolve isn't supported over HttpClient");

        public HttpsResponse Get(string url) => Send("GET", url, null, null);

        public HttpsResponse Post(string url, string contentType, byte[] body) =>
            Send("POST", url, new[] { "Content-Type: " + contentType }, body);

        public HttpsResponse Send(string method, string url, string[] headers, byte[] body) =>
            Perform(method, url, headers, body, null, false, null);

        public HttpsResponse Download(string url, string path, bool resume) =>
            Perform("GET", url, null, null, path, resume, null);

        /// <summary>Downloads into a stream (a file on any drive, through XboxFileSystem.CreateStream), with headers such as a
        /// User-Agent; the body isn't kept. BytesReceived and BytesTotal say how far it has got.</summary>
        public HttpsResponse Download(string url, string[] headers, Stream target) =>
            Perform("GET", url, headers, null, null, false, target);

        public void Cancel() => cancel.Cancel();

        public long BytesReceived => Interlocked.Read(ref received);

        public long BytesTotal => Interlocked.Read(ref total);

        private HttpClient Client()
        {
            if (client != null && configuredInsecure == Insecure && configuredUncheckable == AllowUncheckable && configuredConnect == ConnectTimeoutSeconds)
                return client;
            client?.Dispose();
            handler = new SocketsHttpHandler
            {
                // Redirects are followed here, to count them and keep the final URL.
                AllowAutoRedirect = false,
                AutomaticDecompression = DecompressionMethods.None,
                ConnectTimeout = ConnectTimeoutSeconds > 0 ? TimeSpan.FromSeconds(ConnectTimeoutSeconds) : Timeout.InfiniteTimeSpan,
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            };
            if (Insecure)
                handler.SslOptions.RemoteCertificateValidationCallback = (_, _, _, _) => true;
            else if (AllowUncheckable)
                handler.SslOptions.RemoteCertificateValidationCallback = (_, _, chain, errors) => CheckedOrUncheckable(chain, errors);
            client = new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };
            configuredInsecure = Insecure;
            configuredUncheckable = AllowUncheckable;
            configuredConnect = ConnectTimeoutSeconds;
            return client;
        }

        // A certificate that's right, or whose only faults are its dates and a root that isn't known.
        private bool CheckedOrUncheckable(X509Chain chain, SslPolicyErrors errors)
        {
            if (errors == SslPolicyErrors.None)
                return true;
            if (errors != SslPolicyErrors.RemoteCertificateChainErrors || chain == null)
                return false;
            const X509ChainStatusFlags uncheckable = X509ChainStatusFlags.NotTimeValid | X509ChainStatusFlags.UntrustedRoot |
                X509ChainStatusFlags.PartialChain;
            X509ChainStatusFlags found = X509ChainStatusFlags.NoError;
            foreach (X509ChainStatus status in chain.ChainStatus)
                found |= status.Status;
            if (found == X509ChainStatusFlags.NoError || (found & ~uncheckable) != 0)
                return false;
            certificateProblem = found.ToString();
            return true;
        }

        private HttpsResponse Perform(string method, string url, string[] headers, byte[] body, string path, bool resume, Stream target)
        {
            if (cancel.IsCancellationRequested)
                cancel = new CancellationTokenSource();
            Interlocked.Exchange(ref received, 0);
            Interlocked.Exchange(ref total, -1);
            // certificateProblem stays from request to request: a connection kept open isn't checked again.
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancel.Token);
            if (TimeoutSeconds > 0)
                limit.CancelAfter(TimeSpan.FromSeconds(TimeoutSeconds));
            int started = Environment.TickCount;
            var uri = new Uri(url);
            int redirects = 0;
            try
            {
                while (true)
                {
                    long have = 0;
                    using var request = new HttpRequestMessage(new HttpMethod(method), uri);
                    if (body != null && body.Length > 0)
                        request.Content = new ByteArrayContent(body);
                    foreach (string line in headers ?? Array.Empty<string>())
                    {
                        int colon = line.IndexOf(':');
                        if (colon <= 0)
                            continue;
                        string name = line.Substring(0, colon).Trim(), value = line.Substring(colon + 1).Trim();
                        if (!request.Headers.TryAddWithoutValidation(name, value))
                        {
                            request.Content ??= new ByteArrayContent(Array.Empty<byte>());
                            request.Content.Headers.Remove(name);
                            request.Content.Headers.TryAddWithoutValidation(name, value);
                        }
                    }
                    if (path != null && resume && File.Exists(path))
                    {
                        have = new FileInfo(path).Length;
                        if (have > 0)
                            request.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(have, null);
                    }

                    using HttpResponseMessage response = Client().Send(request, HttpCompletionOption.ResponseHeadersRead, limit.Token);
                    int status = (int)response.StatusCode;
                    if (FollowRedirects && status >= 300 && status < 400 && response.Headers.Location != null)
                    {
                        if (++redirects > MaxRedirects)
                            throw new HttpsException(HttpsException.TooManyRedirects, "too many redirects");
                        var next = new Uri(uri, response.Headers.Location);
                        // What was asked for over HTTPS isn't asked for again in the clear.
                        if (uri.Scheme == Uri.UriSchemeHttps && next.Scheme != Uri.UriSchemeHttps)
                            throw new HttpsException(HttpsException.UnsupportedProtocol, "redirected from https to " + next.Scheme);
                        uri = next;
                        if (status == 303 || ((status == 301 || status == 302) && method == "POST"))
                        {
                            method = "GET";
                            body = null;
                        }
                        continue;
                    }

                    var result = new HttpsResponse
                    {
                        Status = status,
                        Url = uri.ToString(),
                        Redirects = redirects,
                        CertificateProblem = certificateProblem,
                        Headers = HeaderText(response),
                        TlsVersion = uri.Scheme == "https" ? "TLS" : "",
                        Cipher = "",
                    };
                    long? length = response.Content.Headers.ContentLength;
                    using Stream stream = response.Content.ReadAsStream(limit.Token);
                    if (target != null)
                    {
                        Interlocked.Exchange(ref total, length ?? -1);
                        if (status >= 200 && status < 300)
                            Copy(stream, target, MaxResponseBytes > 0 ? MaxResponseBytes : long.MaxValue, limit.Token);
                    }
                    else if (path != null)
                    {
                        // A server that sends the whole file again starts it over.
                        bool append = have > 0 && status == 206;
                        if (!append)
                            have = 0;
                        Interlocked.Exchange(ref received, have);
                        Interlocked.Exchange(ref total, length.HasValue ? have + length.Value : -1);
                        using var file = new FileStream(path, append ? FileMode.Append : FileMode.Create, FileAccess.Write);
                        Copy(stream, file, long.MaxValue, limit.Token);
                    }
                    else
                    {
                        Interlocked.Exchange(ref total, length ?? -1);
                        long max = MaxResponseBytes > 0 ? MaxResponseBytes : 64L << 20;
                        using var memory = new MemoryStream(length.HasValue && length.Value <= max ? (int)length.Value : 0);
                        Copy(stream, memory, max, limit.Token);
                        result.Body = memory.ToArray();
                    }
                    result.ElapsedMilliseconds = Environment.TickCount - started;
                    return result;
                }
            }
            catch (OperationCanceledException) when (cancel.IsCancellationRequested)
            {
                throw new HttpsException(HttpsException.Cancelled, "cancelled");
            }
            catch (OperationCanceledException e)
            {
                throw new HttpsException(HttpsException.TimedOut, "timed out: " + e.Message);
            }
            catch (Exception) when (cancel.IsCancellationRequested)
            {
                // Copy closed the connection under a read that was waiting.
                throw new HttpsException(HttpsException.Cancelled, "cancelled");
            }
            catch (Exception e) when (limit.IsCancellationRequested && !(e is HttpsException))
            {
                throw new HttpsException(HttpsException.TimedOut, "timed out: " + e.Message);
            }
            catch (HttpRequestException e)
            {
                throw new HttpsException(Code(e), Message(e));
            }
        }

        private void Copy(Stream from, Stream to, long max, CancellationToken token)
        {
            var buffer = new byte[64 * 1024];
            long written = 0;
            int read;
            // A read takes no token, so one waiting on a server that stopped sending is ended by closing its connection.
            using CancellationTokenRegistration closing = token.Register(from.Dispose);
            while ((read = from.Read(buffer, 0, buffer.Length)) > 0)
            {
                token.ThrowIfCancellationRequested();
                written += read;
                if (written > max)
                    throw new HttpsException(HttpsException.WriteError, "response larger than " + max + " bytes");
                to.Write(buffer, 0, read);
                Interlocked.Add(ref received, read);
            }
        }

        private static string HeaderText(HttpResponseMessage response)
        {
            var text = new StringBuilder();
            text.Append("HTTP/").Append(response.Version).Append(' ').Append((int)response.StatusCode).Append(' ')
                .Append(response.ReasonPhrase).Append("\r\n");
            foreach (var header in response.Headers.Concat(response.Content.Headers))
                foreach (string value in header.Value)
                    text.Append(header.Key).Append(": ").Append(value).Append("\r\n");
            return text.ToString();
        }

        // curl's codes, as Https360's callers know them.
        private static int Code(HttpRequestException e)
        {
            for (Exception inner = e; inner != null; inner = inner.InnerException)
            {
                if (inner is AuthenticationException)
                    return HttpsException.BadCertificate;
                if (inner is SocketException socket)
                    return socket.SocketErrorCode == SocketError.HostNotFound || socket.SocketErrorCode == SocketError.NoData
                        ? HttpsException.CouldNotResolve
                        : HttpsException.CouldNotConnect;
            }
            return e.HttpRequestError switch
            {
                HttpRequestError.NameResolutionError => HttpsException.CouldNotResolve,
                HttpRequestError.ConnectionError => HttpsException.CouldNotConnect,
                HttpRequestError.SecureConnectionError => HttpsException.TlsFailed,
                _ => HttpsException.CouldNotConnect,
            };
        }

        private static string Message(Exception e)
        {
            while (e.InnerException != null)
                e = e.InnerException;
            return e.Message;
        }

        public void Dispose()
        {
            client?.Dispose();
            client = null;
            cancel.Dispose();
        }
    }

    public sealed class HttpsResponse
    {
        public int Status { get; internal set; }

        /// <summary>The final response's header lines, its status line first.</summary>
        public string Headers { get; internal set; }

        /// <summary>The body; null for a Download, which wrote it to its file.</summary>
        public byte[] Body { get; internal set; }

        public string Url { get; internal set; }

        /// <summary>"TLS" over HTTPS (HttpClient doesn't say which version), empty over HTTP.</summary>
        public string TlsVersion { get; internal set; }

        public string Cipher { get; internal set; }

        public int Redirects { get; internal set; }

        /// <summary>What kept a server's certificate from being checked, by .NET's names (NotTimeValid, UntrustedRoot), this
        /// client's earlier requests' too; null when each was right. Only with <see cref="HttpsClient.AllowUncheckable"/>.</summary>
        public string CertificateProblem { get; internal set; }

        public int ElapsedMilliseconds { get; internal set; }

        public string Text => Body == null ? null : Encoding.UTF8.GetString(Body, 0, Body.Length);

        /// <summary>The first value of a header, its name in any case; null if there's none.</summary>
        public string Header(string name)
        {
            foreach (string line in Headers.Split('\n'))
            {
                int colon = line.IndexOf(':');
                if (colon > 0 && string.Compare(line.Substring(0, colon).Trim(), name, StringComparison.OrdinalIgnoreCase) == 0)
                    return line.Substring(colon + 1).Trim();
            }
            return null;
        }
    }

    /// <summary>A request that got no response; Code is the curl code Https360 gave for it.</summary>
    public sealed class HttpsException : Exception
    {
        public const int UnsupportedProtocol = 1;
        public const int CouldNotResolve = 6;
        public const int CouldNotConnect = 7;
        public const int WriteError = 23;
        public const int TimedOut = 28;
        public const int Cancelled = 42;
        public const int TooManyRedirects = 47;
        public const int TlsFailed = 35;
        public const int BadCertificate = 60;

        public HttpsException(int code, string message) : base(message + " (curl " + code + ")")
        {
            Code = code;
        }

        public int Code { get; private set; }
    }
}
