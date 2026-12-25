using System;
using System.Collections.Generic;
using System.Diagnostics;
using Silverdash360.Modules;
using Silverdash360.Native;
using Silverdash360.Model;
using Silverdash360.Services.Files;
using Silverdash360.Services.Install;
using Silverlight360;

namespace Silverdash360.Debugging
{
    /// <summary>The disc in the drive read as a device, under its file system.</summary>
    public sealed class DiscCommands : IDebugCommands
    {
        private const string Device = @"\Device\Cdrom0";
        private const int Sector = 0x800;

        private readonly DashboardContext context;

        public DiscCommands(DashboardContext context)
        {
            this.context = context;
        }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("disc.probe", "[megabytes] [options]",
                         "Opens the drive as a device, looks for the game volume's descriptor in its first sectors and " +
                         "times reading megabytes (16 by default) from it.", Probe);
            commands.Add("disc.tray", "[open|close]",
                         "Opens or closes the disc tray, and says what the drive holds: the tray's state, the " +
                         "media type and the kind of disc the dashboard takes it for.", Tray);
            commands.Add("disc.pretend", "<titleId>",
                         "Has the dashboard take the drive as holding a game disc of a title until it's started again, to " +
                         "try a disc's page and its actions out without one. Reading the disc still finds what's really there.",
                         r => UiThread.Invoke(() =>
                         {
                             context.Discs.Pretend(Convert.ToUInt32(r.Arg(0, "0"), 16));
                             return (object)new JsonObject { { "kind", context.Discs.Kind.ToString() }, { "titleId", context.Discs.TitleId.ToString("X8") } };
                         }));
            commands.Add("disc.install", "<package|files> <drive> <name> [source] [cancelAt]",
                         "Installs a game to a drive such as Hdd1 and waits for it: as a content package, from the disc " +
                         "in the drive or from a file holding a disc's volume (source), or as a folder of its files in " +
                         "Games, from the disc or from a folder standing in for one. With cancelAt (0 to 1) it's cancelled once it has " +
                         "got that far. Says where it went and how long it took.", Install);
            commands.Add("disc.verify", "<titleId> <image>",
                         "Opens the game package the library lists for a title as the console does, and compares every " +
                         "file in it with the same file of a disc's volume held in a file. Says what was compared.", Verify);
        }

        private const string VerifyMount = "sdinst";

        private object Verify(DebugRequest request)
        {
            uint titleId = Convert.ToUInt32(request.Arg(0, "0"), 16);
            string image = request.Arg(1, "");
            ContentItem item = null;
            foreach (ContentItem content in context.Library.AllContent)
            {
                if (content.TitleId == titleId && content.Type == GamePackage.ContentType)
                {
                    item = content;
                }
            }
            if (item == null)
            {
                throw new InvalidOperationException("The library lists no game package for the title.");
            }
            int compared = 0, different = 0, missing = 0;
            long bytes = 0;
            string firstProblem = null;
            using (IDiscReader disc = new KernelDiscReader(Files.OpenRead(image)))
            using (NativeBuffer record = new NativeBuffer(item.Record))
            using (NativeBuffer a = new NativeBuffer(0x40000))
            using (NativeBuffer b = new NativeBuffer(0x40000))
            {
                GdfVolume volume = GdfVolume.Open(disc);
                uint result = Xam.XamContentCreateInternal(VerifyMount, record.Address, 3, 0, 0, 0, 0, 0);
                if (result != Xam.ErrorSuccess)
                {
                    throw new InvalidOperationException("The package couldn't be opened: " + result);
                }
                try
                {
                    foreach (GdfEntry entry in volume.Entries)
                    {
                        if (entry.IsDirectory)
                        {
                            continue;
                        }
                        KernelFile file;
                        int status = KernelFile.TryOpen(@"\??\" + VerifyMount + @":\" + entry.Path.Replace('/', '\\'),
                                                        Kernel.GenericRead | Kernel.Synchronize, Kernel.FileShareRead,
                                                        Kernel.FileOpen, Kernel.FileNonDirectoryFile, out file);
                        if (status != Kernel.StatusSuccess)
                        {
                            missing++;
                            firstProblem = firstProblem ?? entry.Path + ": " + status.ToString("X8");
                            continue;
                        }
                        using (file)
                        {
                            bool same = true;
                            for (long at = 0; at < entry.Size && same; at += a.Length)
                            {
                                int count = (int)Math.Min(a.Length, entry.Size - at);
                                int read = file.Read(a, count, at);
                                // The volume is read in whole sectors.
                                disc.Read(b, 0, (count + GdfVolume.Sector - 1) / GdfVolume.Sector * GdfVolume.Sector,
                                          entry.Sector * GdfVolume.Sector + at);
                                same = read == count && new ReadOnlySpan<byte>(a.Bytes, 0, count).SequenceEqual(new ReadOnlySpan<byte>(b.Bytes, 0, count));
                                bytes += count;
                            }
                            compared++;
                            if (!same)
                            {
                                different++;
                                firstProblem = firstProblem ?? entry.Path + " differs";
                            }
                        }
                    }
                }
                finally
                {
                    Xam.XamContentClose(VerifyMount, 0);
                }
            }
            return new JsonObject
            {
                { "package", item.FileName },
                { "compared", compared },
                { "bytes", bytes },
                { "different", different },
                { "missing", missing },
                { "problem", firstProblem },
            };
        }

        private XboxFileSystem Files { get { return context.Ftp.Files; } }

        private object Install(DebugRequest request)
        {
            string method = request.Arg(0, "");
            string drive = request.Arg(1, "");
            string name = request.Arg(2, "");
            string source = request.Arg(3, "");
            source = source.Length == 0 || source == "-" ? null : source;
            if ((method != "package" && method != "files") || drive.Length == 0 || name.Length == 0)
            {
                throw new ArgumentException("disc.install <package|files> <drive> <name> [source]");
            }
            Stopwatch watch = Stopwatch.StartNew();
            double last = 0;
            double cancelAt = double.Parse(request.Arg(4, "2"), System.Globalization.CultureInfo.InvariantCulture);
            Action<double> progress = fraction =>
            {
                last = fraction;
                if (fraction >= cancelAt)
                {
                    context.Installs.Cancel();
                }
            };
            string made = null;
            bool cancelled = false;
            context.Installs.Uncancel();
            try
            {
                made = method == "package"
                    ? context.Installs.InstallPackage(source, drive, name, null, progress)
                    : context.Installs.InstallFiles(source ?? Services.Install.DiscInstaller.DiscPath, drive, name, progress);
            }
            catch (OperationCanceledException)
            {
                cancelled = true;
            }
            return new JsonObject
            {
                { "made", made },
                { "cancelled", cancelled },
                { "milliseconds", watch.ElapsedMilliseconds },
                { "progress", last },
            };
        }

        private object Tray(DebugRequest request)
        {
            string what = request.Arg(0, "");
            if (what == "open" || what == "close")
            {
                Kernel.HalOpenCloseODDTray(what == "open" ? 1u : 0u);
            }
            uint mediaType, mediaTitle;
            Xam.XamLoaderGetMediaInfo(out mediaType, out mediaTitle);
            return new JsonObject
            {
                { "tray", Xam.XamLoaderGetDvdTrayState() },
                { "mediaType", mediaType },
                { "mediaTitle", mediaTitle.ToString("X8") },
                { "kind", context.Discs.Kind.ToString() },
                { "titleId", context.Discs.TitleId.ToString("X8") },
            };
        }

        private object Probe(DebugRequest request)
        {
            int megabytes = int.Parse(request.Arg(0, "16"));
            uint options = Convert.ToUInt32(request.Arg(1, "0"), 16);
            const long start = 0;
            JsonObject result = new JsonObject();
            uint mediaType, mediaTitle;
            Xam.XamLoaderGetMediaInfo(out mediaType, out mediaTitle);
            result.Add("mediaType", mediaType);
            result.Add("tray", Xam.XamLoaderGetDvdTrayState());
            KernelFile disc;
            int status = KernelFile.TryOpen(Device, Kernel.GenericRead | Kernel.Synchronize, Kernel.FileShareRead,
                                            Kernel.FileOpen, options, out disc);
            result.Add("open", status.ToString("X8"));
            if (status != Kernel.StatusSuccess)
            {
                return result;
            }
            using (disc)
            using (NativeBuffer buffer = new NativeBuffer(0x100000))
            using (NativeBuffer id = new NativeBuffer(16))
            {
                result.Add("mediaId", Kernel.XeKeysGetMediaID(id.Address, 1).ToString("X8"));
                List<string> found = new List<string>();
                try
                {
                    int read = disc.Read(buffer, buffer.Length, start);
                    result.Add("firstRead", read);
                    for (int at = 0; at + 0x20 <= read; at += Sector)
                    {
                        if (buffer.Ansi(at, 20) == "MICROSOFT*XBOX*MEDIA")
                        {
                            found.Add(string.Format("sector {0}: root at sector {1}, {2} bytes", at / Sector,
                                                    LittleEndian(buffer.Bytes, at + 20), LittleEndian(buffer.Bytes, at + 24)));
                        }
                    }
                    result.Add("descriptors", string.Join("; ", found.ToArray()));
                    Stopwatch watch = Stopwatch.StartNew();
                    long total = 0;
                    for (int i = 0; i < megabytes; i++)
                    {
                        int got = disc.Read(buffer, buffer.Length, start + (long)(i + 1) * buffer.Length);
                        total += got;
                        if (got < buffer.Length)
                        {
                            break;
                        }
                    }
                    result.Add("bytes", total);
                    result.Add("milliseconds", watch.ElapsedMilliseconds);
                }
                catch (Exception e)
                {
                    result.Add("error", e.Message);
                }
            }
            return result;
        }

        private static uint LittleEndian(byte[] bytes, int at)
        {
            return (uint)(bytes[at] | bytes[at + 1] << 8 | bytes[at + 2] << 16 | bytes[at + 3] << 24);
        }
    }
}
