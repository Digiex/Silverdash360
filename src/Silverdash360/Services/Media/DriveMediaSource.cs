using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Services.Files;

namespace Silverdash360.Services.Media
{
    /// <summary>The media on one of the console's drives, browsed by folder.</summary>
    public sealed class DriveMediaSource : IMediaSource
    {
        private readonly XboxFileSystem files;
        private readonly Drive drive;
        private readonly LocalMediaServer server;

        public DriveMediaSource(XboxFileSystem files, Drive drive, LocalMediaServer server)
        {
            this.files = files;
            this.drive = drive;
            this.server = server;
        }

        public string Key { get { return "drive:" + drive.Name; } }

        public string Name
        {
            get { return NameOf(drive.Name); }
        }

        /// <summary>What a drive of the file tree is called, such as "Hard drive" for Hdd1.</summary>
        public static string NameOf(string drive)
        {
            switch (drive)
            {
                case "Hdd1": return Strings.Get("MediaSource.Drive.HardDrive");
                case "Dvd": return Strings.Get("MediaSource.Drive.Disc");
                case "FlashMu":
                case "IntMu":
                case "MmcMu": return Strings.Get("MediaSource.Drive.BuiltInMemoryUnit");
                case "Flash": return Strings.Get("MediaSource.Drive.Flash");
                default:
                    // Usb0 is the first USB drive: USB storage 1.
                    int number;
                    if (drive.StartsWith("Usb") && int.TryParse(drive.Substring(3), out number))
                    {
                        return Strings.Format("MediaSource.Drive.Usb", number + 1);
                    }
                    return drive.StartsWith("Mu") ? Strings.Get("MediaSource.Drive.MemoryUnit") : drive;
            }
        }

        public string Description { get { return "/" + drive.Name; } }

        public List<MediaEntry> List(MediaEntry folder)
        {
            string path = folder != null ? folder.Id : "/" + drive.Name;
            List<MediaEntry> entries = new List<MediaEntry>();
            List<FileEntry> all = files.List(path);
            List<string> subtitles = all.Where(f => !f.IsDirectory && MediaFormats.IsSubtitles(f.Name)).Select(f => f.Name).ToList();
            foreach (FileEntry entry in all)
            {
                string child = XboxFileSystem.Combine(path, entry.Name);
                if (entry.IsDirectory)
                {
                    entries.Add(new MediaEntry { Source = this, Id = child, Name = entry.Name, Kind = MediaKind.Folder });
                    continue;
                }
                MediaKind? kind = MediaFormats.OfFile(entry.Name);
                MediaKind unplayableKind;
                string format;
                if (kind.HasValue)
                {
                    entries.Add(new MediaEntry
                    {
                        Source = this, Id = child, Name = entry.Name, Kind = kind.Value, Size = entry.Size,
                        SubtitleFiles = kind.Value == MediaKind.Video ? SubtitlesOf(path, entry.Name, subtitles) : null,
                    });
                }
                else if (MediaFormats.IsUnplayable(entry.Name, out unplayableKind, out format))
                {
                    entries.Add(new MediaEntry { Source = this, Id = child, Name = entry.Name, Kind = unplayableKind, Size = entry.Size, Unplayable = format });
                }
            }
            // Folders first, each group by name; a key sort, not a comparison lambda.
            return entries.OrderBy(e => e.IsFolder ? 0 : 1).ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        // The folder's subtitle files named as the video is: "Film.srt" and "Film.en.srt" for "Film.mkv".
        private List<string> SubtitlesOf(string folder, string video, List<string> subtitles)
        {
            string name = video.Substring(0, video.LastIndexOf('.')) + ".";
            List<string> mine = subtitles.Where(s => s.StartsWith(name, StringComparison.OrdinalIgnoreCase))
                .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
                .Select(s => PlayerPath(files, XboxFileSystem.Combine(folder, s))).ToList();
            return mine.Count > 0 ? mine : null;
        }

        /// <summary>The file through the dashboard's own media server.</summary>
        public Uri Locate(MediaEntry entry)
        {
            return server.UrlFor(entry.Id);
        }

        /// <summary>The file itself, by its kernel path: FFmpeg reads it and seeks in it directly.</summary>
        public string PlayerSource(MediaEntry entry)
        {
            return PlayerPath(files, entry.Id);
        }

        /// <summary>A path in the file tree as MediaPlayer opens it: its kernel path, with forward slashes.</summary>
        public static string PlayerPath(XboxFileSystem files, string path)
        {
            return files.DevicePath(path).Replace('\\', '/');
        }
    }
}
