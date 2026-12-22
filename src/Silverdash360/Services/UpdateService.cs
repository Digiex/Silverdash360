using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Resources;
using Silverdash360.Core;
using Silverdash360.Native;
using Silverdash360.Services.Files;
using Silverdash360.Services.Media;
using Silverlight360;
using Silverlight360.Https;

namespace Silverdash360.Services
{
    /// <summary>
    /// The AutoUpdate build's updater: the last Silverlight build, which moves
    /// a console to the Avalonia build. Every release carries it as
    /// AutoUpdate.zip, the same file each time; older Silverlight builds
    /// (0.5.0 and before) take a release's first zip by name, which is that
    /// one, and install it as they would any update. At its start, this build
    /// asks GitHub for the latest release, takes its
    /// Silverdash360-Xbox360-*.zip (never AutoUpdate.zip, nor a version
    /// compared with its own, which never changes) and installs it at once,
    /// on the update screen. The zip is downloaded to the drive
    /// (_release in the dashboard's folder), checked against the release's
    /// size and SHA-256, and unpacked there a file at a time; each file is
    /// then renamed into place, the one there into the bak folder (the system
    /// lets a file in use be renamed) with the Silverlight DLLs the new build
    /// doesn't have, and the dashboard starts again as the Avalonia build. The
    /// older builds held the whole zip and every file in memory, which the
    /// Avalonia package, 65 MB unpacked, only just fits. A failure part way
    /// puts the old files back and the dashboard carries on as it is.
    /// </summary>
    public sealed class UpdateService
    {
        private const string LatestUrl = "https://api.github.com/repos/Digiex/Silverdash360/releases/latest";
        private const string SkipSetting = "update.skip";
        private const string NewSuffix = ".new";
        private const string OldSuffix = ".old";
        // Where the swap moves this build's files: the Avalonia build's UpdateService.RetiredFolder.
        private const string RetiredFolder = "bak";
        private const string AttemptSetting = "update.attempted";
        // What the first check that read GitHub's answer found: FoundNewer or FoundCurrent.
        private const string FirstSetting = "update.first";
        private const string FoundNewer = "newer";
        private const string FoundCurrent = "current";
        private const int BlockSize = 0x10000;

        // The release's zip for the console: the Avalonia build's package.
        private const string ZipPrefix = "Silverdash360-Xbox360-";

        // What the package must have: the host and the dashboard's assembly.
        private static readonly string[] Required = { "default.xex", "Silverdash360.dll" };

        // Where an update is downloaded and unpacked, in the dashboard's folder; xsdk's game: drive (https360's
        // downloads) is that folder.
        private const string StageFolder = "_release";
        private const string ZipName = "release.zip";
        private const string UnpackedFolder = "files";

        /// <summary>Another URL for the latest release, as GitHub's API answers it (the debug server's update.url, to
        /// try the update against a server on the PC), kept until it's cleared; null for GitHub's.</summary>
        public static string LatestOverride
        {
            get
            {
                string url = Settings.Get(UrlSetting, "");
                return url.Length > 0 ? url : null;
            }
            set { Settings.Set(UrlSetting, value ?? ""); }
        }

        private const string UrlSetting = "update.url";

        // Files an older release had that a newer one replaced, with what
        // replaced them: deleted once the replacement is there. Silverlight360.Https
        // 0.1.1 is https360.dll, where 0.1.0 was https360.xex.
        private static readonly string[][] Retired = { new[] { "https360.xex", "https360.dll" } };

        // Files in a release's zip that aren't the dashboard's to install.
        private static readonly string[] NotInstalled = { "LICENSE.md", "INSTALL.txt" };

        private readonly XboxFileSystem files;

        public UpdateService(XboxFileSystem files)
        {
            this.files = files;
        }

        /// <summary>A published release.</summary>
        public sealed class Release
        {
            public Version Version;
            public string Tag;
            public string Name;
            /// <summary>Its notes, as the release has them (Markdown).</summary>
            public string Notes;
            /// <summary>The API's URL for the zip, which answers with the file.</summary>
            public string ZipUrl;
            public long ZipSize;
            /// <summary>The zip's SHA-256 in hex, or null when GitHub gives none.</summary>
            public string ZipSha256;
            /// <summary>Installed as the update screen opens, without asking (the check at the start).</summary>
            public bool Automatic;
        }

        /// <summary>This build's version.</summary>
        public static Version Current
        {
            get { return new Version(BuildInfo.Version); }
        }

        /// <summary>The release found to offer, until the user answers it.</summary>
        public Release Offered { get; set; }

        /// <summary>
        /// Asks GitHub for the latest release, and calls back on the UI thread
        /// with it, or with null and why: it isn't newer than the version
        /// given, is skipped (unless skipped ones count, as when the user asks),
        /// or couldn't be read.
        /// </summary>
        public void Check(Version than, bool offerSkipped, Action<Release, string> done)
        {
            Get(new Uri(LatestOverride ?? LatestUrl), null, delegate(byte[] body, Exception error)
            {
                Release release = null;
                string why = null;
                if (error != null)
                {
                    // curl's message, or GitHub's status: the log keeps it,
                    // settings says what it most likely means.
                    Log.Write("Update check failed: {0}", error.Message);
                    why = Strings.Get("Update.Check.Unreachable");
                }
                else
                {
                    try
                    {
                        release = Parse(Encoding.UTF8.GetString(body, 0, body.Length));
                        if (release == null)
                        {
                            why = Strings.Get("Update.Check.NotInstallable");
                        }
                        else
                        {
                            NoteFirst(release);
                            if (release.Version <= than)
                            {
                                why = Strings.Format("Update.Check.UpToDate", BuildInfo.Version);
                                release = null;
                            }
                            else if (release.ZipUrl == null)
                            {
                                Log.Write("Update check: {0} has no {1}*.zip", release.Tag, ZipPrefix);
                                why = Strings.Get("Update.Check.NotInstallable");
                                release = null;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Write("Update check: the answer is unreadable: {0}", e.Message);
                        why = Strings.Get("Update.Check.Unreadable");
                    }
                }
                if (release != null && !offerSkipped && IsSkipped(release))
                {
                    Log.Write("Update check: {0} is out, and skipped", release.Tag);
                    why = Strings.Format("Update.Check.Skipped", release.Version);
                    release = null;
                }
                else if (release != null)
                {
                    Log.Write("Update check: {0} is out", release.Tag);
                }
                done(release, why);
            });
        }

        /// <summary>Doesn't offer the release again.</summary>
        public void Skip(Release release)
        {
            Settings.Set(SkipSetting, release.Tag);
        }

        /// <summary>Whether the user chose to skip the release.</summary>
        public bool IsSkipped(Release release)
        {
            return release.Tag == Settings.Get(SkipSetting, "");
        }

        /// <summary>
        /// Whether the check at the start installs what it finds without asking: only when the first check that read
        /// GitHub's answer found a release newer than this build, as on a console that 0.5.0 updated after the
        /// Avalonia build came out. One that first found this build itself (installed while it was the latest) gets
        /// later releases offered as any update, with the choice.
        /// </summary>
        public bool InstallsAtOnce
        {
            get { return Settings.Get(FirstSetting, "") == FoundNewer; }
        }

        // Notes what the first readable answer found, against this build's own version (not a debug check's).
        private static void NoteFirst(Release release)
        {
            if (Settings.Get(FirstSetting, "").Length > 0)
            {
                return;
            }
            string found = release.Version > Current ? FoundNewer : FoundCurrent;
            Log.Write("Update: the first check found {0}, {1} than this build", release.Tag,
                      found == FoundNewer ? "newer" : "not newer");
            Settings.Set(FirstSetting, found);
            Settings.SaveNow();
        }

        /// <summary>
        /// Whether to install the release without asking: the first time only. An attempt is noted before it starts, so
        /// one that failed, or a console put back to this build from the bak folder, gets the update screen instead.
        /// </summary>
        public bool TakeAutomaticAttempt(Release release)
        {
            if (Settings.Get(AttemptSetting, "") == release.Tag)
            {
                Log.Write("Update: {0} was tried before, so it's offered, not installed at once", release.Tag);
                return false;
            }
            Settings.Set(AttemptSetting, release.Tag);
            Settings.SaveNow();
            return true;
        }

        private static Release Parse(string json)
        {
            IDictionary<string, object> latest = (IDictionary<string, object>)JsonReader.Parse(json);
            string tag = JsonReader.String(latest, "tag_name");
            Version version;
            try
            {
                version = new Version(tag.TrimStart('v'));
            }
            catch (Exception)
            {
                Log.Write("Update check: the latest release's tag {0} isn't a version", tag);
                return null;
            }
            Release release = new Release
            {
                Version = version,
                Tag = tag,
                Name = JsonReader.String(latest, "name") ?? "Silverdash360 " + version,
                Notes = JsonReader.String(latest, "body") ?? "",
            };
            object assets;
            if (latest.TryGetValue("assets", out assets) && assets is List<object>)
            {
                foreach (object item in (List<object>)assets)
                {
                    IDictionary<string, object> asset = item as IDictionary<string, object>;
                    string name = asset != null ? JsonReader.String(asset, "name") : null;
                    if (name != null && name.StartsWith(ZipPrefix, StringComparison.OrdinalIgnoreCase) &&
                        name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    {
                        release.ZipUrl = JsonReader.String(asset, "url");
                        release.ZipSize = (long)JsonReader.Number(asset, "size", -1);
                        string digest = JsonReader.String(asset, "digest");
                        if (digest != null && digest.StartsWith("sha256:"))
                        {
                            release.ZipSha256 = digest.Substring(7).ToLowerInvariant();
                        }
                        break;
                    }
                }
            }
            // One without the console's zip (this build's own release) is still read, for its version.
            return release;
        }

        /// <summary>
        /// Downloads the release and puts its files in place, telling how it
        /// goes on the UI thread (a text, and how much is done from 0 to 1),
        /// then starts the dashboard again. failed is
        /// called, on the UI thread, when it couldn't, with the files as they
        /// were.
        /// </summary>
        public void Install(Release release, Action<string, double> progress, Action<string> failed)
        {
            Run(release, progress, failed, (stage, done) => Download(release, stage, done));
        }

        /// <summary>Installs a release's zip from the console's drives, as Install does once it's downloaded (the
        /// debug server's update.install).</summary>
        public void InstallZip(Release release, string zipPath, Action<string, double> progress, Action<string> failed)
        {
            Run(release, progress, failed, (stage, done) => zipPath);
        }

        /// <summary>Downloads the release and checks it, without installing it; done gets its size, or what went
        /// wrong, on the UI thread.</summary>
        public void Verify(Release release, Action<long, string> done)
        {
            Background.Run(() =>
            {
                string stage = Stage(Folder());
                try
                {
                    return files.Stat(Download(release, stage, part => { })).Size;
                }
                finally
                {
                    DeleteTree(stage);
                }
            }, (size, error) => done(error == null ? size : -1, error != null ? error.Message : null));
        }

        // The download, the unpacking and the swap, on a worker thread (each file is inflated on the UI thread, as
        // the application's resource reader is), through the staging folder; zipOf puts the zip there, telling how
        // much of it is there (0 to 1). The download is the bar's first half, the unpacking its second.
        private void Run(Release release, Action<string, double> progress, Action<string> failed,
                         Func<string, Action<double>, string> zipOf)
        {
            string downloading = Strings.Format("Update.Downloading", release.Name);
            string installing = Strings.Format("Update.Installing", release.Name);
            progress(downloading, 0);
            Background.Run(() =>
            {
                string folder = Folder();
                string stage = Stage(folder);
                try
                {
                    string zip = zipOf(stage, done => Background.OnUi(() => progress(downloading, done / 2)));
                    Background.OnUi(() => progress(installing, 0.5));
                    string unpacked = stage + "/" + UnpackedFolder;
                    files.CreateDirectory(unpacked);
                    Unzip(zip, unpacked, done => Background.OnUi(() => progress(installing, 0.5 + done / 2)));
                    foreach (string required in Required)
                    {
                        if (files.Stat(unpacked + "/" + required) == null)
                        {
                            throw new InvalidOperationException(Strings.Get("Update.Zip.NoDll"));
                        }
                    }
                    return Swap(folder, unpacked);
                }
                finally
                {
                    try
                    {
                        DeleteTree(stage);
                    }
                    catch (Exception e)
                    {
                        Log.Write("Update: {0} not deleted: {1}", stage, e.Message);
                    }
                }
            }, delegate(int count, Exception error)
            {
                if (error != null)
                {
                    Log.Write("Update {0} not installed: {1}", release.Tag, error);
                    failed(Strings.Format("Update.InstallFailed", error.Message));
                    return;
                }
                Log.Write("Installed {0}: {1} files; starting it", release.Tag, count);
                progress(Strings.Format("Update.Starting", release.Name), 1);
                Restart();
            });
        }

        // Downloads the release's zip into the staging folder through https360, straight to the drive, and checks
        // its size and SHA-256; its path. GitHub's API answers the asset's URL, asked for application/octet-stream,
        // with a redirect to its file storage, which Download (which sends no headers of its own) then fetches.
        private string Download(Release release, string stage, Action<double> done)
        {
            string url = Http.Offline(new Uri(release.ZipUrl)).AbsoluteUri;
            using (HttpsClient client = new HttpsClient { ConnectTimeoutSeconds = 15, TimeoutSeconds = 600, FollowRedirects = false })
            {
                HttpsResponse asked = client.Send("GET", url,
                    new[] { "Accept: application/octet-stream", "User-Agent: Silverdash360/" + BuildInfo.Version }, null);
                string location = asked.Status >= 300 && asked.Status < 400 ? Header(asked, "Location") : null;
                if (location == null)
                {
                    throw new IOException(Strings.Format("Update.GitHubStatus", asked.Status));
                }
                // Not ToString, which writes GitHub's %20 as a space, and https360 turns the URL down.
                url = Http.Offline(new Uri(new Uri(url), location)).AbsoluteUri;
            }
            string path = stage + "/" + ZipName;
            // https360 writes the file without telling how far it's got, so how much of it is on the drive is the
            // progress, looked at each second.
            Timer watch = release.ZipSize > 0
                ? new Timer(state =>
                  {
                      FileEntry part = files.Stat(path);
                      if (part != null)
                      {
                          done(Math.Min(1.0, (double)part.Size / release.ZipSize));
                      }
                  }, null, 1000, 1000)
                : null;
            using (watch)
            using (HttpsClient client = new HttpsClient { ConnectTimeoutSeconds = 15, TimeoutSeconds = 600 })
            {
                HttpsResponse response = client.Download(url, @"game:\" + StageFolder + @"\" + ZipName, false);
                if (response.Status != 200)
                {
                    throw new IOException(Strings.Format("Update.DownloadFailed", response.Status));
                }
            }
            FileEntry zip = files.Stat(path);
            if (zip == null)
            {
                // game: isn't the dashboard's folder after all.
                throw new IOException(Strings.Format("Update.DownloadFailed", path));
            }
            if (release.ZipSize >= 0 && zip.Size != release.ZipSize)
            {
                throw new IOException(Strings.Format("Update.WrongSize", zip.Size, release.ZipSize));
            }
            if (release.ZipSha256 != null && Sha256(path) != release.ZipSha256)
            {
                throw new IOException(Strings.Get("Update.WrongHash"));
            }
            return path;
        }

        private static string Header(HttpsResponse response, string name)
        {
            foreach (string line in (response.Headers ?? "").Split('\n'))
            {
                int colon = line.IndexOf(':');
                if (colon > 0 && string.Equals(line.Substring(0, colon).Trim(), name, StringComparison.OrdinalIgnoreCase))
                {
                    return line.Substring(colon + 1).Trim();
                }
            }
            return null;
        }

        private string Sha256(string path)
        {
            SHA256Managed sha = new SHA256Managed();
            long size = files.Stat(path).Size;
            using (KernelFile file = files.OpenRead(path))
            using (NativeBuffer buffer = new NativeBuffer(BlockSize))
            {
                for (long at = 0; at < size; )
                {
                    int read = file.Read(buffer, (int)Math.Min(BlockSize, size - at), at);
                    if (read <= 0)
                    {
                        throw new IOException(Strings.Get("Update.WrongHash"));
                    }
                    sha.TransformBlock(buffer.Bytes, 0, read, buffer.Bytes, 0);
                    at += read;
                }
            }
            sha.TransformFinalBlock(new byte[0], 0, 0);
            StringBuilder hex = new StringBuilder(64);
            foreach (byte b in sha.Hash)
            {
                hex.Append(b.ToString("x2"));
            }
            return hex.ToString();
        }

        // A zip's entry, from its central directory.
        private sealed class Entry
        {
            public string Name;
            public byte[] NameBytes;
            public int Flags, Method, Time, Date;
            public uint Crc;
            public int Compressed, Size;
            public long Local;
        }

        // Unpacks the zip into a folder, a file at a time, each checked against its CRC. A stored file is copied; a
        // compressed one goes through the application's resource reader, which reads zips, as a zip of that one
        // file, so no more than one file is in memory at a time.
        private void Unzip(string zipPath, string folder, Action<double> done)
        {
            using (KernelFile zip = files.OpenRead(zipPath))
            using (NativeBuffer buffer = new NativeBuffer(BlockSize))
            {
                long length = files.Stat(zipPath).Size;
                List<Entry> entries = ReadDirectory(zip, length, buffer);
                long total = Math.Max(1, entries.Sum(e => e.Size));
                long written = 0;
                foreach (Entry entry in entries)
                {
                    done((double)written / total);
                    written += entry.Size;
                    string path = folder + "/" + entry.Name;
                    CreateFolders(path.Substring(0, path.LastIndexOf('/')));
                    byte[] header = ReadAt(zip, buffer, entry.Local, 30);
                    if (U32(header, 0) != 0x04034b50)
                    {
                        throw new InvalidOperationException(Strings.Get("Update.Zip.Damaged"));
                    }
                    long data = entry.Local + 30 + U16(header, 26) + U16(header, 28);
                    uint crc;
                    if (entry.Size == 0)
                    {
                        // The resource reader gives nothing for an empty file (the Avalonia build's debug-server).
                        crc = WriteFile(path, new byte[0], buffer);
                    }
                    else if (entry.Method == 0)
                    {
                        crc = Copy(zip, buffer, data, entry.Size, path);
                    }
                    else
                    {
                        byte[] single = SingleFileZip(entry, ReadAt(zip, buffer, data, entry.Compressed));
                        byte[] bytes = OnUi(() => Inflate(single, entry.Name));
                        single = null;
                        crc = WriteFile(path, bytes, buffer);
                    }
                    if (crc != entry.Crc)
                    {
                        throw new InvalidOperationException(Strings.Format("Update.Zip.Unreadable", entry.Name));
                    }
                }
            }
        }

        // The central directory's files, without folders and the ones not installed.
        private List<Entry> ReadDirectory(KernelFile zip, long length, NativeBuffer buffer)
        {
            int tail = (int)Math.Min(length, 22 + 0xFFFF);
            byte[] end = ReadAt(zip, buffer, length - tail, tail);
            int at = -1;
            for (int i = tail - 22; i >= 0; i--)
            {
                if (U32(end, i) == 0x06054b50)
                {
                    at = i;
                    break;
                }
            }
            if (at < 0)
            {
                throw new InvalidOperationException(Strings.Get("Update.Zip.NotZip"));
            }
            int count = U16(end, at + 10);
            byte[] directory = ReadAt(zip, buffer, U32(end, at + 16), (int)U32(end, at + 12));
            List<Entry> entries = new List<Entry>();
            int p = 0;
            for (int n = 0; n < count; n++)
            {
                if (U32(directory, p) != 0x02014b50)
                {
                    throw new InvalidOperationException(Strings.Get("Update.Zip.Damaged"));
                }
                int nameLength = U16(directory, p + 28);
                Entry entry = new Entry
                {
                    Flags = U16(directory, p + 8),
                    Method = U16(directory, p + 10),
                    Time = U16(directory, p + 12),
                    Date = U16(directory, p + 14),
                    Crc = U32(directory, p + 16),
                    Compressed = (int)U32(directory, p + 20),
                    Size = (int)U32(directory, p + 24),
                    Local = U32(directory, p + 42),
                    NameBytes = new byte[nameLength],
                };
                Buffer.BlockCopy(directory, p + 46, entry.NameBytes, 0, nameLength);
                entry.Name = Encoding.UTF8.GetString(entry.NameBytes, 0, nameLength).Replace('\\', '/');
                // The name with / as the resource reader asks for it, in the file's own zip too (a zip from Windows
                // PowerShell's Compress-Archive has \).
                entry.NameBytes = Encoding.UTF8.GetBytes(entry.Name);
                p += 46 + nameLength + U16(directory, p + 30) + U16(directory, p + 32);
                if (entry.Name.EndsWith("/") || Array.IndexOf(NotInstalled, entry.Name) >= 0)
                {
                    continue;
                }
                if (entry.Name.StartsWith("/") || entry.Name.Contains("..") || entry.Name.Contains(":") ||
                    entry.Name.StartsWith(StageFolder + "/", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(Strings.Format("Update.Zip.Outside", entry.Name));
                }
                if ((entry.Flags & 1) != 0 || (entry.Method != 0 && entry.Method != 8))
                {
                    throw new InvalidOperationException(Strings.Format("Update.Zip.Unreadable", entry.Name));
                }
                entries.Add(entry);
            }
            return entries;
        }

        // A zip of the one file, its compressed data as it is.
        private static byte[] SingleFileZip(Entry entry, byte[] data)
        {
            int name = entry.NameBytes.Length;
            byte[] zip = new byte[30 + name + data.Length + 46 + name + 22];
            int at = 0;
            Put32(zip, at, 0x04034b50);
            Put16(zip, at + 4, 20);
            Put16(zip, at + 6, entry.Flags & ~8);
            Put16(zip, at + 8, entry.Method);
            Put16(zip, at + 10, entry.Time);
            Put16(zip, at + 12, entry.Date);
            Put32(zip, at + 14, entry.Crc);
            Put32(zip, at + 18, (uint)data.Length);
            Put32(zip, at + 22, (uint)entry.Size);
            Put16(zip, at + 26, name);
            Buffer.BlockCopy(entry.NameBytes, 0, zip, at + 30, name);
            Buffer.BlockCopy(data, 0, zip, at + 30 + name, data.Length);
            int central = 30 + name + data.Length;
            at = central;
            Put32(zip, at, 0x02014b50);
            Put16(zip, at + 4, 20);
            Put16(zip, at + 6, 20);
            Put16(zip, at + 8, entry.Flags & ~8);
            Put16(zip, at + 10, entry.Method);
            Put16(zip, at + 12, entry.Time);
            Put16(zip, at + 14, entry.Date);
            Put32(zip, at + 16, entry.Crc);
            Put32(zip, at + 20, (uint)data.Length);
            Put32(zip, at + 24, (uint)entry.Size);
            Put16(zip, at + 28, name);
            Buffer.BlockCopy(entry.NameBytes, 0, zip, at + 46, name);
            at = central + 46 + name;
            Put32(zip, at, 0x06054b50);
            Put16(zip, at + 8, 1);
            Put16(zip, at + 10, 1);
            Put32(zip, at + 12, (uint)(46 + name));
            Put32(zip, at + 16, (uint)central);
            return zip;
        }

        // The file inflated by the application's resource reader; on the UI thread.
        private static byte[] Inflate(byte[] zip, string name)
        {
            StreamResourceInfo file = Application.GetResourceStream(
                new StreamResourceInfo(new MemoryStream(zip), null), new Uri(name, UriKind.Relative));
            if (file == null)
            {
                throw new InvalidOperationException(Strings.Format("Update.Zip.Unreadable", name));
            }
            using (Stream stream = file.Stream)
            {
                byte[] bytes = new byte[stream.Length];
                int at = 0;
                int read;
                while (at < bytes.Length && (read = stream.Read(bytes, at, bytes.Length - at)) > 0)
                {
                    at += read;
                }
                if (at != bytes.Length)
                {
                    throw new InvalidOperationException(Strings.Format("Update.Zip.Unreadable", name));
                }
                return bytes;
            }
        }

        // Runs work on the UI thread and waits for it.
        private static T OnUi<T>(Func<T> work)
        {
            T result = default(T);
            Exception error = null;
            ManualResetEvent done = new ManualResetEvent(false);
            Background.OnUi(() =>
            {
                try
                {
                    result = work();
                }
                catch (Exception e)
                {
                    error = e;
                }
                done.Set();
            });
            // Polled: WaitOne with a timeout isn't dependable on this runtime.
            while (!done.WaitOne(0))
            {
                Thread.Sleep(20);
            }
            if (error != null)
            {
                throw error;
            }
            return result;
        }

        private static byte[] ReadAt(KernelFile file, NativeBuffer buffer, long offset, int count)
        {
            byte[] bytes = new byte[count];
            for (int at = 0; at < count; )
            {
                int read = file.Read(buffer, Math.Min(BlockSize, count - at), offset + at);
                if (read <= 0)
                {
                    throw new InvalidOperationException(Strings.Get("Update.Zip.Damaged"));
                }
                Buffer.BlockCopy(buffer.Bytes, 0, bytes, at, read);
                at += read;
            }
            return bytes;
        }

        // Copies a stored file out of the zip; its CRC.
        private uint Copy(KernelFile zip, NativeBuffer buffer, long offset, int count, string path)
        {
            uint crc = 0xFFFFFFFF;
            DeleteIfThere(path);
            using (KernelFile file = files.OpenWrite(path))
            {
                for (int at = 0; at < count; )
                {
                    int read = zip.Read(buffer, Math.Min(BlockSize, count - at), offset + at);
                    if (read <= 0)
                    {
                        throw new InvalidOperationException(Strings.Get("Update.Zip.Damaged"));
                    }
                    crc = Crc32(crc, buffer.Bytes, 0, read);
                    file.Write(buffer, read, at);
                    at += read;
                }
            }
            return ~crc;
        }

        // Writes a file; its CRC.
        private uint WriteFile(string path, byte[] bytes, NativeBuffer buffer)
        {
            DeleteIfThere(path);
            using (KernelFile file = files.OpenWrite(path))
            {
                for (int at = 0; at < bytes.Length; at += BlockSize)
                {
                    int count = Math.Min(BlockSize, bytes.Length - at);
                    Buffer.BlockCopy(bytes, at, buffer.Bytes, 0, count);
                    file.Write(buffer, count, at);
                }
            }
            return ~Crc32(0xFFFFFFFF, bytes, 0, bytes.Length);
        }

        private static uint[] crcTable;

        private static uint Crc32(uint crc, byte[] bytes, int offset, int count)
        {
            uint[] table = crcTable;
            if (table == null)
            {
                table = new uint[256];
                for (uint n = 0; n < 256; n++)
                {
                    uint c = n;
                    for (int k = 0; k < 8; k++)
                    {
                        c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
                    }
                    table[n] = c;
                }
                crcTable = table;
            }
            for (int i = offset; i < offset + count; i++)
            {
                crc = table[(crc ^ bytes[i]) & 0xFF] ^ (crc >> 8);
            }
            return crc;
        }

        private static int U16(byte[] bytes, int at)
        {
            return bytes[at] | bytes[at + 1] << 8;
        }

        private static uint U32(byte[] bytes, int at)
        {
            return (uint)(bytes[at] | bytes[at + 1] << 8 | bytes[at + 2] << 16 | bytes[at + 3] << 24);
        }

        private static void Put16(byte[] bytes, int at, int value)
        {
            bytes[at] = (byte)value;
            bytes[at + 1] = (byte)(value >> 8);
        }

        private static void Put32(byte[] bytes, int at, uint value)
        {
            Put16(bytes, at, (int)(value & 0xFFFF));
            Put16(bytes, at + 2, (int)(value >> 16));
        }

        // A new, empty staging folder.
        private string Stage(string folder)
        {
            string stage = folder + "/" + StageFolder;
            DeleteTree(stage);
            files.CreateDirectory(stage);
            return stage;
        }

        private void DeleteTree(string path)
        {
            FileEntry entry = files.Stat(path);
            if (entry == null)
            {
                return;
            }
            if (entry.IsDirectory)
            {
                foreach (FileEntry child in files.List(path))
                {
                    DeleteTree(path + "/" + child.Name);
                }
            }
            files.Delete(path, entry.IsDirectory);
        }

        // Puts every unpacked file in place, the one there moved into the bak folder under its own path (the system lets
        // a file in use, the running default.xex and DLLs, be renamed), and moves the DLLs the new build doesn't have
        // there too, before it starts: its host loads every DLL in its folder. bak then holds the version replaced, to
        // go back to by hand; the one before it goes first. A failure part way puts everything back. The number of files.
        private int Swap(string folder, string unpacked)
        {
            List<string> paths = new List<string>();
            Collect(unpacked, "", paths);
            string retired = folder + "/" + RetiredFolder;
            // A file there that can't be deleted doesn't stop the update.
            Try(() => DeleteTree(retired), "emptying " + RetiredFolder);
            List<string> moved = new List<string>();
            List<string> placed = new List<string>();
            try
            {
                foreach (string relative in paths)
                {
                    string path = folder + "/" + relative;
                    CreateFolders(path.Substring(0, path.LastIndexOf('/')));
                    if (files.Stat(path) != null)
                    {
                        Retire(folder, relative);
                        moved.Add(relative);
                    }
                    files.Rename(unpacked + "/" + relative, path);
                    placed.Add(relative);
                }
                foreach (string name in Unlisted(folder))
                {
                    Retire(folder, name);
                    moved.Add(name);
                }
            }
            catch (Exception)
            {
                foreach (string relative in placed)
                {
                    Try(() => DeleteIfThere(folder + "/" + relative), "putting back " + relative);
                }
                foreach (string relative in moved)
                {
                    Try(() => files.Rename(retired + "/" + relative, folder + "/" + relative), "putting back " + relative);
                }
                throw;
            }
            Log.Write("Update: {0} files put in place, {1} moved into {2}", paths.Count, moved.Count, RetiredFolder);
            return paths.Count;
        }

        private static void Try(Action action, string what)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                Log.Write("Update: {0} failed: {1}", what, e.Message);
            }
        }

        // Moves one of the dashboard's files into the bak folder, under the same path there.
        private void Retire(string folder, string relative)
        {
            string path = folder + "/" + RetiredFolder + "/" + relative;
            CreateFolders(path.Substring(0, path.LastIndexOf('/')));
            DeleteIfThere(path);
            files.Rename(folder + "/" + relative, path);
        }

        // The DLLs beside the host that the new build's files.txt doesn't name, nor its ni.txt: the Silverlight runtime,
        // its framework and their .ni.dll images.
        private List<string> Unlisted(string folder)
        {
            List<string> names = new List<string>();
            List<string> listed = Names(folder + "/files.txt");
            if (listed == null)
            {
                return names;
            }
            listed.AddRange(Names(folder + "/ni.txt") ?? new List<string>());
            foreach (FileEntry entry in files.List(folder))
            {
                if (!entry.IsDirectory && entry.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) &&
                    !listed.Contains(entry.Name.ToLowerInvariant()))
                {
                    names.Add(entry.Name);
                }
            }
            return names;
        }

        // A list file's entries, in lower case: each line's first word; null when there's no file.
        private List<string> Names(string path)
        {
            FileEntry entry = files.Stat(path);
            if (entry == null || entry.IsDirectory || entry.Size > 1 << 20)
            {
                return null;
            }
            byte[] bytes;
            using (KernelFile file = files.OpenRead(path))
            using (NativeBuffer buffer = new NativeBuffer(BlockSize))
            {
                bytes = ReadAt(file, buffer, 0, (int)entry.Size);
            }
            List<string> names = new List<string>();
            foreach (string line in Encoding.UTF8.GetString(bytes, 0, bytes.Length).Split('\n'))
            {
                string name = line.Trim().Split(' ')[0].ToLowerInvariant();
                if (name.Length > 0)
                {
                    names.Add(name);
                }
            }
            return names;
        }

        // The files under a folder, as paths from it.
        private void Collect(string folder, string prefix, List<string> paths)
        {
            foreach (FileEntry entry in files.List(folder))
            {
                if (entry.IsDirectory)
                {
                    Collect(folder + "/" + entry.Name, prefix + entry.Name + "/", paths);
                }
                else
                {
                    paths.Add(prefix + entry.Name);
                }
            }
        }

        /// <summary>
        /// Deletes the files an update left (the ones it replaced, and any it
        /// didn't finish), and the ones an older release had that a newer one
        /// replaced under another name, on a background thread.
        /// </summary>
        public void CleanUp()
        {
            Background.Run(() =>
            {
                string folder = Folder();
                DeleteTree(folder + "/" + StageFolder);
                CleanUp(folder, 0);
                DeleteRetired(folder);
                return 0;
            }, (r, e) =>
            {
                if (e != null)
                {
                    Log.Write("Update: couldn't tidy the dashboard's folder: {0}", e.Message);
                }
            });
        }

        private void CleanUp(string folder, int depth)
        {
            foreach (FileEntry entry in files.List(folder))
            {
                string path = folder + "/" + entry.Name;
                if (entry.IsDirectory)
                {
                    // Not the dashboard's data or a staged build.
                    if (depth < 2 && entry.Name != AppStorage.FolderName && entry.Name != AppFolder.StagingFolder &&
                        entry.Name != RetiredFolder)
                    {
                        CleanUp(path, depth + 1);
                    }
                }
                else if (entry.Name.EndsWith(OldSuffix) || entry.Name.EndsWith(NewSuffix))
                {
                    files.Delete(path, false);
                    Log.Write("Update: deleted {0}", path);
                }
            }
        }

        private void DeleteRetired(string folder)
        {
            foreach (string[] retired in Retired)
            {
                string old = folder + "/" + retired[0];
                if (files.Stat(old) != null && files.Stat(folder + "/" + retired[1]) != null)
                {
                    files.Delete(old, false);
                    Log.Write("Update: deleted {0}, which {1} replaced", old, retired[1]);
                }
            }
        }

        private string Folder()
        {
            string folder = AppFolder.Path(files);
            if (folder == null || files.IsReadOnly(folder))
            {
                throw new IOException(Strings.Get("Update.FolderReadOnly"));
            }
            return folder;
        }

        private void DeleteIfThere(string path)
        {
            if (files.Stat(path) != null)
            {
                files.Delete(path, false);
            }
        }

        private void CreateFolders(string path)
        {
            if (files.Stat(path) != null)
            {
                return;
            }
            int slash = path.LastIndexOf('/');
            if (slash > 0)
            {
                CreateFolders(path.Substring(0, slash));
            }
            files.CreateDirectory(path);
        }

        // Starts the dashboard again from its folder, so the new files load.
        private static void Restart()
        {
            SystemService.RestartDashboard();
        }

        // A GET through Silverlight360.Https on a background thread, following the
        // release's redirect to GitHub's file storage; done is called on the
        // UI thread. The platform's HttpWebRequest reaches api.github.com,
        // but it knows only the console's old certificate authorities (it
        // can't reach github.com itself), so a change of GitHub's
        // certificates could cut updates off; Silverlight360.Https has Mozilla's roots.
        private static void Get(Uri url, string accept, Action<byte[], Exception> done)
        {
            url = Http.Offline(url);
            Background.Run(() =>
            {
                using (HttpsClient client = new HttpsClient { ConnectTimeoutSeconds = 15, TimeoutSeconds = 300 })
                {
                    // GitHub's API turns away a request with no User-Agent.
                    HttpsResponse response = client.Send("GET", url.ToString(),
                        new[] { "Accept: " + (accept ?? "application/vnd.github+json"), "User-Agent: Silverdash360/" + BuildInfo.Version },
                        null);
                    if (response.Status != 200)
                    {
                        throw new IOException(Strings.Format("Update.GitHubStatus", response.Status));
                    }
                    return response.Body;
                }
            }, done);
        }
    }
}
