using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;

namespace Silverdash360.Services.Media
{
    public enum MediaKind
    {
        Folder,
        Music,
        Video,
        Picture,
    }

    /// <summary>A folder or a piece of media in a <see cref="IMediaSource"/>.</summary>
    public sealed class MediaEntry
    {
        public IMediaSource Source;
        /// <summary>The source's name for it: a path on a drive, an object ID on a media server.</summary>
        public string Id;
        public string Name;
        public MediaKind Kind;
        /// <summary>In bytes, or -1 when not known.</summary>
        public long Size = -1;
        public string Artist;
        public string Album;
        public TimeSpan? Duration;
        /// <summary>Where a media server serves it.</summary>
        public Uri Url;
        /// <summary>
        /// For media the console can't play, the format it's in, such as MKV;
        /// it's listed so a folder of it isn't empty, but not played.
        /// </summary>
        public string Unplayable;

        /// <summary>The package it's in, for a downloaded video: its thumbnail is the entry's icon.</summary>
        public Model.ContentItem Package;

        /// <summary>A media server's picture for it, such as an album cover.</summary>
        public Uri ArtUrl;

        /// <summary>Subtitle files that go with it, as the player opens them (<see cref="IMediaSource.PlayerSource"/>'s
        /// paths and URLs); null for none.</summary>
        public IReadOnlyList<string> SubtitleFiles;

        public bool IsFolder { get { return Kind == MediaKind.Folder; } }

        public override string ToString()
        {
            return Name;
        }
    }

    /// <summary>
    /// Where media comes from: a drive, or a media server on the network.
    /// Calls block, so make them off the UI thread.
    /// </summary>
    public interface IMediaSource
    {
        /// <summary>Unique among the sources, for pages to find it by.</summary>
        string Key { get; }
        string Name { get; }
        /// <summary>What it is, such as "Hard drive" or "Media server".</summary>
        string Description { get; }

        /// <summary>A folder's entries, or the top level's for null.</summary>
        List<MediaEntry> List(MediaEntry folder);

        /// <summary>
        /// Where the image decoder fetches the entry from, as a URI (the
        /// dashboard's own server for a file on a drive).
        /// </summary>
        Uri Locate(MediaEntry entry);

        /// <summary>
        /// What the player opens (the ADK's MediaPlayer, over FFmpeg): a file's
        /// kernel path with forward slashes (/Device/Harddisk0/Partition1/...),
        /// or a media server's http:// URL.
        /// </summary>
        string PlayerSource(MediaEntry entry);
    }

    /// <summary>What the console plays, by file name and by MIME type.</summary>
    public static class MediaFormats
    {
        // What the player decodes (the ADK's MediaPlayer, over FFmpeg-xenon's
        // decoders and demuxers), and what the image decoder reads.
        private static readonly Dictionary<string, MediaKind> Extensions = new Dictionary<string, MediaKind>(StringComparer.OrdinalIgnoreCase)
        {
            { ".mp3", MediaKind.Music }, { ".m4a", MediaKind.Music }, { ".aac", MediaKind.Music },
            { ".flac", MediaKind.Music }, { ".ogg", MediaKind.Music }, { ".oga", MediaKind.Music },
            { ".opus", MediaKind.Music }, { ".wav", MediaKind.Music }, { ".ac3", MediaKind.Music },
            { ".wma", MediaKind.Music }, { ".mka", MediaKind.Music }, { ".aif", MediaKind.Music },
            { ".aiff", MediaKind.Music }, { ".caf", MediaKind.Music }, { ".dts", MediaKind.Music },
            { ".mp4", MediaKind.Video }, { ".m4v", MediaKind.Video }, { ".mov", MediaKind.Video },
            { ".mkv", MediaKind.Video }, { ".webm", MediaKind.Video }, { ".avi", MediaKind.Video },
            { ".ts", MediaKind.Video }, { ".m2ts", MediaKind.Video }, { ".mpg", MediaKind.Video },
            { ".mpeg", MediaKind.Video }, { ".vob", MediaKind.Video }, { ".wmv", MediaKind.Video },
            { ".asf", MediaKind.Video }, { ".flv", MediaKind.Video }, { ".ogv", MediaKind.Video },
            { ".3gp", MediaKind.Video },
            { ".jpg", MediaKind.Picture }, { ".jpeg", MediaKind.Picture }, { ".png", MediaKind.Picture },
            { ".divx", MediaKind.Video }, { ".mts", MediaKind.Video }, { ".m2v", MediaKind.Video },
            { ".ogm", MediaKind.Video }, { ".mp2", MediaKind.Music }, { ".m4b", MediaKind.Music },
            { ".weba", MediaKind.Music },
        };

        // Media FFmpeg-xenon doesn't decode (RealMedia): listed, dimmed, with
        // the format's name.
        private static readonly Dictionary<string, KeyValuePair<MediaKind, string>> Unplayables =
            new Dictionary<string, KeyValuePair<MediaKind, string>>(StringComparer.OrdinalIgnoreCase)
        {
            { ".rm", new KeyValuePair<MediaKind, string>(MediaKind.Video, "RealMedia") },
            { ".rmvb", new KeyValuePair<MediaKind, string>(MediaKind.Video, "RealMedia") },
            { ".ra", new KeyValuePair<MediaKind, string>(MediaKind.Music, "RealAudio") },
        };

        private static readonly Dictionary<string, MediaKind> Types = new Dictionary<string, MediaKind>(StringComparer.OrdinalIgnoreCase)
        {
            { "audio/mpeg", MediaKind.Music }, { "audio/mp3", MediaKind.Music }, { "audio/mp4", MediaKind.Music },
            { "audio/x-m4a", MediaKind.Music }, { "audio/aac", MediaKind.Music }, { "audio/flac", MediaKind.Music },
            { "audio/x-flac", MediaKind.Music }, { "audio/ogg", MediaKind.Music }, { "audio/vorbis", MediaKind.Music },
            { "audio/opus", MediaKind.Music }, { "audio/wav", MediaKind.Music }, { "audio/x-wav", MediaKind.Music },
            { "audio/l16", MediaKind.Music }, { "audio/ac3", MediaKind.Music }, { "audio/x-ms-wma", MediaKind.Music },
            { "audio/aiff", MediaKind.Music }, { "audio/x-aiff", MediaKind.Music },
            { "video/x-ms-wmv", MediaKind.Video }, { "video/x-ms-asf", MediaKind.Video }, { "video/x-flv", MediaKind.Video },
            { "video/ogg", MediaKind.Video }, { "video/3gpp", MediaKind.Video },
            { "video/mp4", MediaKind.Video }, { "video/x-m4v", MediaKind.Video }, { "video/quicktime", MediaKind.Video },
            { "video/x-matroska", MediaKind.Video }, { "video/webm", MediaKind.Video }, { "video/x-msvideo", MediaKind.Video },
            { "video/avi", MediaKind.Video }, { "video/mp2t", MediaKind.Video }, { "video/vnd.dlna.mpeg-tts", MediaKind.Video },
            { "video/mpeg", MediaKind.Video },
            // The other names media servers give the same formats.
            { "video/x-mkv", MediaKind.Video }, { "video/mkv", MediaKind.Video }, { "audio/x-matroska", MediaKind.Music },
            { "video/divx", MediaKind.Video }, { "video/x-divx", MediaKind.Video }, { "video/x-xvid", MediaKind.Video },
            { "video/x-mpeg", MediaKind.Video }, { "video/mpeg2", MediaKind.Video }, { "video/x-mpeg2", MediaKind.Video },
            { "video/mp2p", MediaKind.Video }, { "video/x-mp2t", MediaKind.Video }, { "video/m2ts", MediaKind.Video },
            { "video/x-m2ts", MediaKind.Video }, { "video/x-mp4", MediaKind.Video }, { "video/x-webm", MediaKind.Video },
            { "audio/x-mpeg", MediaKind.Music }, { "audio/x-mp3", MediaKind.Music }, { "audio/mpeg3", MediaKind.Music },
            { "audio/x-aac", MediaKind.Music }, { "audio/x-ogg", MediaKind.Music }, { "audio/webm", MediaKind.Music },
            { "audio/x-ac3", MediaKind.Music }, { "audio/eac3", MediaKind.Music }, { "audio/wave", MediaKind.Music },
            { "audio/vnd.wave", MediaKind.Music }, { "audio/x-opus", MediaKind.Music },
            { "image/jpeg", MediaKind.Picture }, { "image/png", MediaKind.Picture },
        };

        /// <summary>Whether a file is subtitles the player shows with a video.</summary>
        public static bool IsSubtitles(string name)
        {
            int dot = name.LastIndexOf('.');
            return dot >= 0 && new[] { ".srt", ".ass", ".ssa", ".vtt" }.Contains(name.Substring(dot), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>The kind of a file the console plays, or null.</summary>
        public static MediaKind? OfFile(string name)
        {
            int dot = name.LastIndexOf('.');
            MediaKind kind;
            return dot >= 0 && Extensions.TryGetValue(name.Substring(dot), out kind) ? kind : (MediaKind?)null;
        }

        /// <summary>
        /// For a file of media the player doesn't decode, its kind and the
        /// format's name (RealMedia); false for any other file.
        /// </summary>
        public static bool IsUnplayable(string name, out MediaKind kind, out string format)
        {
            int dot = name.LastIndexOf('.');
            KeyValuePair<MediaKind, string> found = default(KeyValuePair<MediaKind, string>);
            bool unplayable = dot >= 0 && Unplayables.TryGetValue(name.Substring(dot), out found);
            kind = unplayable ? found.Key : MediaKind.Folder;
            format = unplayable ? found.Value : null;
            return unplayable;
        }

        // MIME types of media FFmpeg-xenon doesn't decode.
        private static readonly HashSet<string> UnplayableTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "application/vnd.rn-realmedia", "application/vnd.rn-realmedia-vbr", "audio/vnd.rn-realaudio",
            "audio/x-pn-realaudio",
        };

        /// <summary>Whether a MIME type is of media the player doesn't decode (RealMedia).</summary>
        public static bool IsUnplayableType(string mime)
        {
            return mime != null && UnplayableTypes.Contains(mime.Split(';')[0].Trim());
        }

        /// <summary>The kind of a MIME type the console plays, or null.</summary>
        public static MediaKind? OfType(string mime)
        {
            MediaKind kind;
            return mime != null && Types.TryGetValue(mime.Split(';')[0].Trim(), out kind) ? kind : (MediaKind?)null;
        }

        public static string NameOf(MediaKind kind)
        {
            switch (kind)
            {
                case MediaKind.Music: return Strings.Get("MediaSource.Kind.Music");
                case MediaKind.Video: return Strings.Get("MediaSource.Kind.Video");
                case MediaKind.Picture: return Strings.Get("MediaSource.Kind.Picture");
                default: return Strings.Get("MediaSource.Kind.Folder");
            }
        }
    }
}
