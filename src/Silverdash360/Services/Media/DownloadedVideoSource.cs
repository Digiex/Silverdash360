using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Native;
using Silverdash360.Services.Files;
using Silverlight360;

namespace Silverdash360.Services.Media
{
    /// <summary>
    /// Videos downloaded from Xbox Live: movies, TV episodes, trailers and a
    /// game's videos, which the console keeps as packages under the title they
    /// came with. Playing one mounts its package, as the console's dashboard
    /// does, and serves the video inside to the player.
    /// </summary>
    public sealed class DownloadedVideoSource : IMediaSource
    {
        private const string MountName = "sdvideo";
        private const string DriveName = "VideoPackage";
        private const uint OpenExisting = 3;

        private readonly Library library;
        private readonly XboxFileSystem files;
        private readonly LocalMediaServer server;
        private readonly object mountLock = new object();
        private string mounted;

        public DownloadedVideoSource(Library library, XboxFileSystem files, LocalMediaServer server)
        {
            this.library = library;
            this.files = files;
            this.server = server;
            files.Drives.Add(new Drive(DriveName, @"\??\" + MountName + ":", true) { Listed = false });
        }

        public string Key { get { return "downloads"; } }
        public string Name { get { return Strings.Get("MediaSource.Downloads.Name"); } }
        public string Description { get { return Strings.Get("MediaSource.Downloads.Description"); } }

        /// <summary>The video packages, read from the library.</summary>
        public List<ContentItem> Packages()
        {
            return library.AllContent.Where(c => ContentType.IsVideo(c.Type) && !c.IsPartial && !c.IsCorrupt).ToList();
        }

        public List<MediaEntry> List(MediaEntry folder)
        {
            if (folder != null)
            {
                return new List<MediaEntry>();
            }
            return Packages()
                .Select(c => new MediaEntry
                {
                    Source = this,
                    Id = LibraryCache.KeyOf(c),
                    Name = c.DisplayName.Length > 0 ? c.DisplayName : c.FileName,
                    Kind = MediaKind.Video,
                    Size = c.BestSize,
                    Album = c.Metadata != null && c.Metadata.TitleName.Length > 0 ? c.Metadata.TitleName : c.TitleName,
                    Package = c,
                })
                .OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// Mounts the package, closing the one mounted before, and gives the
        /// first video in it through the dashboard's media server.
        /// </summary>
        public Uri Locate(MediaEntry entry)
        {
            return server.UrlFor(Mount(entry));
        }

        /// <summary>Mounts the package, as Locate does, and gives the video in it by its kernel path.</summary>
        public string PlayerSource(MediaEntry entry)
        {
            return DriveMediaSource.PlayerPath(files, Mount(entry));
        }

        // Mounts the package, closing the one mounted before; the first video in it, by its path in the file tree.
        private string Mount(MediaEntry entry)
        {
            ContentItem package = Packages().FirstOrDefault(c => LibraryCache.KeyOf(c) == entry.Id);
            if (package == null)
            {
                throw new InvalidOperationException(Strings.Format("MediaSource.Downloads.Gone", entry.Name));
            }
            lock (mountLock)
            {
                if (mounted != entry.Id)
                {
                    if (mounted != null)
                    {
                        Xam.XamContentClose(MountName, 0);
                        mounted = null;
                    }
                    using (NativeBuffer record = new NativeBuffer(package.Record))
                    {
                        uint result = Xam.XamContentCreateInternal(MountName, record.Address, OpenExisting, 0, 0, 0, 0, 0);
                        if (result != Xam.ErrorSuccess)
                        {
                            throw new InvalidOperationException(Strings.Format("MediaSource.Downloads.NotOpened", result));
                        }
                    }
                    mounted = entry.Id;
                }
                string video = FindVideo("/" + DriveName, 2) ?? LargestFile("/" + DriveName, 2);
                if (video == null)
                {
                    Log.Write("No video in {0}", package);
                    throw new InvalidOperationException(Strings.Format("MediaSource.Downloads.NoVideo", entry.Name));
                }
                return video;
            }
        }

        // The first video file in the folder or one below it: one the player takes, or one it doesn't (RealMedia), whose
        // format the player then names.
        private string FindVideo(string folder, int depth)
        {
            List<FileEntry> entries = files.List(folder);
            foreach (FileEntry file in entries.Where(e => !e.IsDirectory))
            {
                MediaKind kind;
                string format;
                if (MediaFormats.OfFile(file.Name) == MediaKind.Video ||
                    MediaFormats.IsUnplayable(file.Name, out kind, out format) && kind == MediaKind.Video)
                {
                    return XboxFileSystem.Combine(folder, file.Name);
                }
            }
            if (depth > 1)
            {
                foreach (FileEntry child in entries.Where(e => e.IsDirectory))
                {
                    string video = FindVideo(XboxFileSystem.Combine(folder, child.Name), depth - 1);
                    if (video != null)
                    {
                        return video;
                    }
                }
            }
            return null;
        }

        // A package with no file named as a video (some keep theirs under another extension, or none): its largest
        // file of more than a megabyte, for FFmpeg to tell by its content, after logging what's there.
        private string LargestFile(string folder, int depth)
        {
            string best = null;
            long bestSize = 1024 * 1024;
            Largest(folder, depth, ref best, ref bestSize);
            if (best != null)
            {
                Log.Write("Downloads: no file named as a video; trying {0} ({1} bytes)", best, bestSize);
            }
            return best;
        }

        private void Largest(string folder, int depth, ref string best, ref long bestSize)
        {
            foreach (FileEntry entry in files.List(folder))
            {
                string path = XboxFileSystem.Combine(folder, entry.Name);
                if (entry.IsDirectory)
                {
                    Log.Write("Downloads: {0}/", path);
                    if (depth > 1)
                    {
                        Largest(path, depth - 1, ref best, ref bestSize);
                    }
                    continue;
                }
                Log.Write("Downloads: {0}, {1} bytes", path, entry.Size);
                if (entry.Size > bestSize)
                {
                    best = path;
                    bestSize = entry.Size;
                }
            }
        }
    }
}
