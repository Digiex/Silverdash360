using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Silverdash360.Core;
using Silverdash360.Native;
using Silverdash360.Services.Ftp;
using Silverlight360;

namespace Silverdash360.Services.Media
{
    /// <summary>
    /// Finds DLNA and UPnP media servers on the local network: an SSDP
    /// M-SEARCH to the multicast group, and the LOCATION of each answer.
    /// </summary>
    public static class Ssdp
    {
        private const uint Group = 0xEFFFFFFA; // 239.255.255.250
        private const int Port = 1900;
        public const string MediaServer = "urn:schemas-upnp-org:device:MediaServer:1";

        /// <summary>The description URLs of the media servers that answer within the time.</summary>
        public static List<Uri> Search(int milliseconds)
        {
            List<Uri> found = new List<Uri>();
            foreach (string answer in Ask(MediaServer, milliseconds, null))
            {
                Uri location = Location(answer);
                if (location != null && !found.Contains(location))
                {
                    found.Add(location);
                }
            }
            return found;
        }

        /// <summary>
        /// Every answer to an M-SEARCH for a search target (ssdp:all for any
        /// device) within the time; from, when given, hears who answered.
        /// </summary>
        public static List<string> Ask(string target, int milliseconds, Action<uint, int> from)
        {
            List<string> answers = new List<string>();
            using (System.Net.Sockets.Socket socket = NetSockets.Udp())
            {
                byte[] buffer = new byte[0x2000];
                System.Net.IPEndPoint group = new System.Net.IPEndPoint(NetSockets.FromNumber(Group), Port);
                byte[] search = Encoding.UTF8.GetBytes(
                    "M-SEARCH * HTTP/1.1\r\n" +
                    "HOST: 239.255.255.250:1900\r\n" +
                    "MAN: \"ssdp:discover\"\r\n" +
                    "MX: 2\r\n" +
                    "ST: " + target + "\r\n" +
                    "USER-AGENT: Silverdash360 UPnP/1.0 DLNADOC/1.50\r\n\r\n");
                // Twice: a datagram can go missing.
                socket.SendTo(search, group);
                socket.SendTo(search, group);
                int deadline = Environment.TickCount + milliseconds;
                int failed = 0;
                while (true)
                {
                    int left = deadline - Environment.TickCount;
                    if (left <= 0 || !socket.WaitReadable(left))
                    {
                        break;
                    }
                    System.Net.EndPoint sender = new System.Net.IPEndPoint(System.Net.IPAddress.Any, 0);
                    int received;
                    try
                    {
                        received = socket.ReceiveFrom(buffer, ref sender);
                        failed = 0;
                    }
                    catch (System.Net.Sockets.SocketException)
                    {
                        // One datagram that can't be read (too long, or a host's refusal of ours) costs that one,
                        // not the answers already in; a socket that only fails ends the search.
                        if (++failed >= 8)
                        {
                            break;
                        }
                        continue;
                    }
                    if (from != null)
                    {
                        System.Net.IPEndPoint answered = (System.Net.IPEndPoint)sender;
                        from(NetSockets.ToNumber(answered.Address), answered.Port);
                    }
                    answers.Add(Encoding.UTF8.GetString(buffer, 0, received));
                }
            }
            return answers;
        }

        private static Uri Location(string answer)
        {
            foreach (string line in answer.Split('\n'))
            {
                int colon = line.IndexOf(':');
                if (colon > 0 && string.Equals(line.Substring(0, colon).Trim(), "LOCATION", StringComparison.OrdinalIgnoreCase))
                {
                    Uri uri;
                    return Uri.TryCreate(line.Substring(colon + 1).Trim(), UriKind.Absolute, out uri) ? uri : null;
                }
            }
            return null;
        }
    }

    /// <summary>
    /// A media server's ContentDirectory, browsed with SOAP Browse actions;
    /// its folders and media come back as DIDL-Lite.
    /// </summary>
    public sealed class DlnaMediaSource : IMediaSource
    {
        private const int PageSize = 200;
        private const int MaxEntries = 5000;
        // The most pages asked of one folder, whatever the server says of its size.
        private const int MaxPages = 2 * MaxEntries / PageSize;
        private const string ContentDirectory = "urn:schemas-upnp-org:service:ContentDirectory:1";

        private static readonly XNamespace Device = "urn:schemas-upnp-org:device-1-0";
        private static readonly XNamespace Didl = "urn:schemas-upnp-org:metadata-1-0/DIDL-Lite/";
        private static readonly XNamespace Dc = "http://purl.org/dc/elements/1.1/";
        private static readonly XNamespace Upnp = "urn:schemas-upnp-org:metadata-1-0/upnp/";

        private readonly Uri control;

        private DlnaMediaSource(Uri location, string name, string udn, Uri control)
        {
            Location = location;
            Name = name;
            Udn = udn;
            this.control = control;
        }

        public Uri Location { get; private set; }
        public string Udn { get; private set; }
        public string Key { get { return "dlna:" + Udn; } }
        public string Name { get; private set; }
        public string Description { get { return Strings.Format("MediaSource.Dlna.Description", Location.Host); } }

        /// <summary>Reads a server's description; null when it has no ContentDirectory.</summary>
        public static DlnaMediaSource Describe(Uri location)
        {
            XDocument description = XDocument.Parse(Http.GetText(location));
            XElement root = description.Root;
            XElement device = root.Element(Device + "device");
            if (device == null)
            {
                return null;
            }
            XElement service = device.Descendants(Device + "service")
                .FirstOrDefault(s => ((string)s.Element(Device + "serviceType") ?? "").StartsWith("urn:schemas-upnp-org:service:ContentDirectory:"));
            string controlUrl = service != null ? (string)service.Element(Device + "controlURL") : null;
            if (controlUrl == null)
            {
                return null;
            }
            string urlBase = (string)root.Element(Device + "URLBase");
            Uri baseUri = urlBase != null ? new Uri(urlBase, UriKind.Absolute) : location;
            string name = (string)device.Element(Device + "friendlyName") ?? location.Host;
            string udn = (string)device.Element(Device + "UDN") ?? location.ToString();
            return new DlnaMediaSource(location, name.Trim(), udn.Trim(), new Uri(baseUri, controlUrl.Trim()));
        }

        public List<MediaEntry> List(MediaEntry folder)
        {
            string id = folder != null ? folder.Id : "0";
            List<MediaEntry> entries = new List<MediaEntry>();
            int start = 0;
            for (int page = 0; page < MaxPages && entries.Count < MaxEntries; page++)
            {
                int returned, total;
                string didl = Browse(id, start, out returned, out total);
                // The children in the answer are counted, not NumberReturned taken for it: a wrong one would skip
                // or repeat entries, or never end. TotalMatches may be 0 for "not known": then a page that isn't
                // full is the last.
                int children = Parse(didl, entries);
                start += children;
                if (children == 0 || (total > 0 ? start >= total : children < PageSize))
                {
                    break;
                }
            }
            // The server's order is kept: albums list tracks in track order.
            return entries;
        }

        /// <summary>The server's own URL: the player fetches from it directly.</summary>
        /// <summary>Through the console's own media server, which the player plays from.</summary>
        public Uri Locate(MediaEntry entry)
        {
            return Relay != null ? Relay.RelayFor(entry.Url) : entry.Url;
        }

        /// <summary>The server's own URL: FFmpeg fetches from it over HTTP, with no relay.</summary>
        public string PlayerSource(MediaEntry entry)
        {
            return entry.Url.AbsoluteUri;
        }

        /// <summary>The console's media server, set by the media service.</summary>
        public LocalMediaServer Relay { get; set; }

        private string Browse(string id, int start, out int returned, out int total)
        {
            string body =
                "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                "<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\" s:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\">" +
                "<s:Body><u:Browse xmlns:u=\"" + ContentDirectory + "\">" +
                "<ObjectID>" + Escape(id) + "</ObjectID>" +
                "<BrowseFlag>BrowseDirectChildren</BrowseFlag>" +
                "<Filter>*</Filter>" +
                "<StartingIndex>" + start.ToString(CultureInfo.InvariantCulture) + "</StartingIndex>" +
                "<RequestedCount>" + PageSize.ToString(CultureInfo.InvariantCulture) + "</RequestedCount>" +
                "<SortCriteria></SortCriteria>" +
                "</u:Browse></s:Body></s:Envelope>";
            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "Content-Type", "text/xml; charset=\"utf-8\"" },
                { "SOAPACTION", "\"" + ContentDirectory + "#Browse\"" },
            };
            string text;
            int status;
            using (Http.Response response = Http.Send("POST", control, headers, Encoding.UTF8.GetBytes(body)))
            {
                status = response.Status;
                text = response.ReadText();
            }
            if (status != 200)
            {
                throw new IOException(Strings.Format("MediaSource.Dlna.Refused", Name, status));
            }
            XDocument answer = XDocument.Parse(text);
            XElement result = answer.Descendants().FirstOrDefault(e => e.Name.LocalName == "Result");
            returned = Number(answer, "NumberReturned");
            total = Number(answer, "TotalMatches");
            return result != null ? result.Value : "";
        }

        private static int Number(XDocument answer, string name)
        {
            XElement element = answer.Descendants().FirstOrDefault(e => e.Name.LocalName == name);
            int value;
            return element != null && int.TryParse(element.Value, out value) ? value : 0;
        }

        // Adds the folders and media in a Browse result; the number of children it had, listed or not.
        private int Parse(string didl, List<MediaEntry> entries)
        {
            if (didl.Length == 0)
            {
                return 0;
            }
            XElement root = XDocument.Parse(didl).Root;
            int children = 0;
            foreach (XElement node in root.Elements())
            {
                children++;
                string id = (string)node.Attribute("id");
                string title = (string)node.Element(Dc + "title") ?? "";
                if (node.Name == Didl + "container")
                {
                    entries.Add(new MediaEntry { Source = this, Id = id, Name = title, Kind = MediaKind.Folder });
                    continue;
                }
                if (node.Name != Didl + "item")
                {
                    continue;
                }
                MediaEntry item = Item(node, id, title);
                if (item != null)
                {
                    entries.Add(item);
                }
            }
            return children;
        }

        // An item with a resource the console plays; media in a format it
        // doesn't is listed as unplayable, and anything else is null.
        private MediaEntry Item(XElement node, string id, string title)
        {
            string upnpClass = (string)node.Element(Upnp + "class") ?? "";
            MediaKind? classKind = upnpClass.StartsWith("object.item.videoItem") ? MediaKind.Video
                : upnpClass.StartsWith("object.item.audioItem") ? MediaKind.Music
                : upnpClass.StartsWith("object.item.imageItem") ? MediaKind.Picture : (MediaKind?)null;
            // The first the console decodes in time, else the first it plays at all: a server with a heavy original (4K, or
            // a rate the console can't keep up with) often offers a lighter copy after it.
            MediaEntry heavy = null;
            foreach (XElement res in node.Elements(Didl + "res").Where(r => !IsCaption(r)))
            {
                // protocolInfo: protocol:network:contentFormat:additionalInfo
                string[] info = ((string)res.Attribute("protocolInfo") ?? "").Split(':');
                Uri url;
                if (info.Length < 3 || info[0] != "http-get" || !Uri.TryCreate(res.Value.Trim(), UriKind.Absolute, out url))
                {
                    continue;
                }
                // FFmpeg finds the format in the stream itself, so the MIME
                // type (servers name MKV video/x-matroska, video/x-mkv or
                // video/mkv, and DivX video/divx) only rules out what it can't
                // decode: the type, the file's extension, then any video or
                // music item goes to the player.
                MediaKind? kind = MediaFormats.OfType(info[2]) ?? MediaFormats.OfFile(url.AbsolutePath) ?? MediaFormats.OfFile(title);
                MediaKind unplayableKind;
                string unplayableFormat;
                if (!kind.HasValue && classKind != MediaKind.Picture && !MediaFormats.IsUnplayableType(info[2])
                    && !MediaFormats.IsUnplayable(url.AbsolutePath, out unplayableKind, out unplayableFormat))
                {
                    kind = classKind;
                }
                if (!kind.HasValue)
                {
                    continue;
                }
                MediaEntry entry = new MediaEntry
                {
                    Source = this, Id = id, Name = title, Kind = kind.Value, Url = url,
                    Artist = (string)node.Element(Upnp + "artist") ?? (string)node.Element(Dc + "creator"),
                    Album = (string)node.Element(Upnp + "album"),
                };
                long size;
                if (long.TryParse((string)res.Attribute("size"), NumberStyles.Integer, CultureInfo.InvariantCulture, out size))
                {
                    entry.Size = size;
                }
                TimeSpan duration;
                string durationText = (string)res.Attribute("duration");
                if (durationText != null && TimeSpan.TryParse(durationText.Split('.')[0], out duration))
                {
                    entry.Duration = duration;
                }
                Uri art;
                if (Uri.TryCreate((string)node.Element(Upnp + "albumArtURI") ?? "", UriKind.Absolute, out art))
                {
                    entry.ArtUrl = art;
                }
                entry.SubtitleFiles = SubtitlesOf(node);
                if (entry.Kind != MediaKind.Video || IsLight(res))
                {
                    return entry;
                }
                heavy = heavy ?? entry;
            }
            if (heavy != null)
            {
                return heavy;
            }
            XElement first = node.Element(Didl + "res");
            if (!classKind.HasValue || first == null)
            {
                return null;
            }
            string[] firstInfo = ((string)first.Attribute("protocolInfo") ?? "").Split(':');
            MediaEntry unplayable = new MediaEntry
            {
                Source = this, Id = id, Name = title, Kind = classKind.Value,
                Unplayable = FormatName(firstInfo.Length > 2 ? firstInfo[2] : ""),
            };
            long bytes;
            if (long.TryParse((string)first.Attribute("size"), NumberStyles.Integer, CultureInfo.InvariantCulture, out bytes))
            {
                unplayable.Size = bytes;
            }
            TimeSpan length;
            string lengthText = (string)first.Attribute("duration");
            if (lengthText != null && TimeSpan.TryParse(lengthText.Split('.')[0], out length))
            {
                unplayable.Duration = length;
            }
            return unplayable;
        }

        // Whether the console decodes a video in time, by what the server says of the resource: up to 1080 lines, at up to
        // 12 Mb/s, or 20 for 720 lines. One it says nothing of counts as light: most items have just the one.
        private static bool IsLight(XElement res)
        {
            int width = 0, height = 0;
            string[] size = ((string)res.Attribute("resolution") ?? "").ToLowerInvariant().Split('x');
            if (size.Length == 2)
            {
                int.TryParse(size[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out width);
                int.TryParse(size[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out height);
            }
            // In bytes a second, as UPnP has it.
            long rate;
            long.TryParse((string)res.Attribute("bitrate"), NumberStyles.Integer, CultureInfo.InvariantCulture, out rate);
            return width <= 1920 && height <= 1088 && rate * 8 <= (height > 720 ? 12000000 : 20000000);
        }

        private static bool IsCaption(XElement res)
        {
            string type = ((string)res.Attribute("protocolInfo") ?? "").ToLowerInvariant();
            return new[] { "text/srt", "subrip", "text/vtt", "x-ass", "x-ssa" }.Any(type.Contains);
        }

        // The subtitles a server offers for an item: resources of their own, or the caption elements some use.
        private static List<string> SubtitlesOf(XElement node)
        {
            List<string> urls = new List<string>();
            foreach (XElement element in node.Elements())
            {
                string name = element.Name.LocalName;
                Uri url;
                if ((name == "CaptionInfoEx" || name == "CaptionInfo" || name == "res" && IsCaption(element))
                    && Uri.TryCreate(element.Value.Trim(), UriKind.Absolute, out url) && !urls.Contains(url.AbsoluteUri))
                {
                    urls.Add(url.AbsoluteUri);
                }
            }
            return urls.Count > 0 ? urls : null;
        }

        // A short name for a MIME type the console doesn't play.
        private static string FormatName(string mime)
        {
            switch (mime.ToLowerInvariant())
            {
                case "application/vnd.rn-realmedia": case "application/vnd.rn-realmedia-vbr": return "RealMedia";
                case "audio/vnd.rn-realaudio": case "audio/x-pn-realaudio": return "RealAudio";
                case "video/x-matroska": return "MKV";
                case "video/x-msvideo": case "video/avi": return "AVI";
                case "video/mp2t": case "video/vnd.dlna.mpeg-tts": case "video/mpeg": return "MPEG";
                case "video/x-flv": return "FLV";
                case "audio/flac": case "audio/x-flac": return "FLAC";
                case "audio/ogg": case "audio/vorbis": return "Ogg";
            }
            int slash = mime.IndexOf('/');
            string subtype = slash >= 0 ? mime.Substring(slash + 1) : mime;
            return subtype.Length > 0 ? subtype.ToUpperInvariant() : Strings.Get("MediaSource.ThisFormat");
        }

        private static string Escape(string text)
        {
            // Line breaks too: the request's body stays one line, whatever a server puts in an object's id.
            return text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;")
                       .Replace("\r", "&#13;").Replace("\n", "&#10;");
        }
    }
}
