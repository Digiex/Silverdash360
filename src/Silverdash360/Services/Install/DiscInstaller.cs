using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Silverdash360.Core;
using Silverdash360.Native;
using Silverdash360.Services.Files;
using Silverlight360;

namespace Silverdash360.Services.Install
{
    /// <summary>How a game disc is installed.</summary>
    public enum InstallMethod
    {
        /// <summary>As a content package, the form Games on Demand titles have (SvodWriter, GamePackage).</summary>
        Package,
        /// <summary>Its files copied into a folder of the drive's Games folder.</summary>
        Files,
    }

    /// <summary>
    /// Installs the game disc in the drive to a drive, one at a time, in the background: either as a content package
    /// or as a folder of its files. Nothing already on the drive is written over: a game that's there is refused. What
    /// an install made is deleted again when it fails or is cancelled, and what one that was cut off left behind is
    /// deleted when the same game is installed again.
    /// </summary>
    public sealed class DiscInstaller
    {
        public const string DiscPath = "/Dvd";
        public const string DiscDevice = @"\Device\Cdrom0";
        private const string Executable = "default.xex";
        private const string GamesFolder = "Games";
        // The folder being filled, renamed when it's whole.
        private const string PartSuffix = ".part";
        // The longest name the drives' file system takes.
        private const int MaxName = 42;
        private const int CopyBuffer = 0x100000;
        // Left free on the drive, beyond what the game takes.
        private const long SpareSpace = 16L * 1024 * 1024;
        // The disc's folder of a system update, which a copy leaves out.
        private const string UpdateFolder = "$SystemUpdate";

        private readonly XboxFileSystem files;
        private volatile bool cancel;

        public DiscInstaller(XboxFileSystem files)
        {
            this.files = files;
        }

        /// <summary>An install is under way.</summary>
        public bool Running { get; private set; }

        /// <summary>The key of the title being installed, while one is.</summary>
        public string TitleKey { get; private set; }

        /// <summary>How far it's got, 0 to 1.</summary>
        public double Fraction { get; private set; }

        /// <summary>An install started, got further or ended; on the UI thread.</summary>
        public event EventHandler Changed;

        /// <summary>
        /// The drives a game can be installed to in a way. A package goes only where the console keeps its content
        /// and so lists it: not a USB drive as a PC formats one, where the package would be written and never found.
        /// </summary>
        public List<Drive> Drives(InstallMethod method)
        {
            return files.AvailableDrives.Where(d => !d.ReadOnly && !d.System && d.Listed &&
                                               !string.Equals(d.Name, "Dvd", StringComparison.OrdinalIgnoreCase) &&
                                               (method == InstallMethod.Files || !d.DevicePath.StartsWith(UsbDevice, StringComparison.OrdinalIgnoreCase))).ToList();
        }

        private const string UsbDevice = @"\Device\Mass";

        /// <summary>
        /// Installs the disc in the drive. done is told, on the UI thread, where the game went and null, or null and
        /// what went wrong (an empty text when it was cancelled).
        /// </summary>
        public void Start(InstallMethod method, string drive, string titleKey, string name, Action<string, string> done)
        {
            if (Running)
            {
                done(null, Strings.Get("Install.Busy"));
                return;
            }
            Running = true;
            cancel = false;
            TitleKey = titleKey;
            Fraction = 0;
            Raise();
            Thread thread = new Thread(delegate()
            {
                string made = null, problem = null;
                try
                {
                    Action<double> progress = Progress();
                    made = method == InstallMethod.Package ? InstallPackage(null, drive, name, DiscIcon(), progress)
                                                           : InstallFiles(DiscPath, drive, name, progress);
                }
                catch (OperationCanceledException)
                {
                    problem = "";
                }
                catch (Exception e)
                {
                    Log.Write("Installing the disc failed: {0}", e);
                    problem = e.Message;
                }
                Background.OnUi(delegate
                {
                    Running = false;
                    TitleKey = null;
                    Raise();
                    done(made, problem);
                });
            }) { IsBackground = true, Name = "Disc install" };
            thread.Start();
        }

        /// <summary>Stops the install under way; what it made is deleted.</summary>
        public void Cancel()
        {
            cancel = true;
        }

        /// <summary>For the debug server's own installs: forgets a Cancel left from the one before.</summary>
        public void Uncancel()
        {
            cancel = false;
        }

        // Tells the UI thread how far it's got, a whole percent at a time.
        private Action<double> Progress()
        {
            int shown = -1;
            return delegate(double fraction)
            {
                int percent = (int)(fraction * 100);
                if (percent == shown)
                {
                    return;
                }
                shown = percent;
                Background.OnUi(delegate
                {
                    if (Running)
                    {
                        Fraction = fraction;
                        Raise();
                    }
                });
            };
        }

        private void Raise()
        {
            if (Changed != null)
            {
                Changed(this, EventArgs.Empty);
            }
        }

        private byte[] DiscIcon()
        {
            try
            {
                return XexIcon.Read(files, DiscPath + "/" + Executable);
            }
            catch (Exception e)
            {
                Log.Write("No picture for the install: {0}", e.Message);
                return null;
            }
        }

        /// <summary>
        /// Installs a disc's volume as a content package on a drive ("Hdd1") and returns the header file's path.
        /// image is a file holding the volume, or null for the disc in the drive.
        /// </summary>
        public string InstallPackage(string image, string drive, string name, byte[] picture, Action<double> progress)
        {
            using (IDiscReader disc = image != null ? (IDiscReader)new KernelDiscReader(files.OpenRead(image))
                                                    : KernelDiscReader.Drive())
            {
                GdfVolume volume = GdfVolume.Open(disc);
                GdfEntry executable = volume.Find(Executable);
                if (executable == null || executable.IsDirectory)
                {
                    throw new InvalidDataException(Strings.Get("Install.NotAGameDisc"));
                }
                GameInfo game = GameInfo.Read(disc, executable);
                SvodWriter.Result plan = SvodWriter.Plan(volume);
                string folder = "/" + drive + "/" + GamePackage.Folder(game.TitleId);
                string header = folder + "/" + GamePackage.FileName(game);
                string data = header + GamePackage.DataFolderSuffix;
                if (files.Stat(header) != null)
                {
                    throw new IOException(Strings.Get("Install.AlreadyInstalled"));
                }
                NeedSpace(drive, plan.Size + GamePackage.HeaderSize);
                Log.Write("Installing title {0:X8} as a package: {1} data files, {2} bytes, to {3}", game.TitleId, plan.Files, plan.Size, header);
                // What an install that was cut off left: data files and no header.
                RemovePackageData(data, plan.Files);
                List<string> made = MakeFolders(folder);
                files.CreateDirectory(data);
                try
                {
                    long total = (long)(plan.DataBlocks + 1) * SvodWriter.Block;
                    SvodWriter.Result written = SvodWriter.Write(disc, volume, new KernelInstallFolder(files, data),
                                                                 done => progress((double)done / total), () => cancel);
                    byte[] bytes = GamePackage.Header(game, written, name, picture);
                    using (KernelFile file = files.OpenWrite(header))
                    using (NativeBuffer buffer = new NativeBuffer(bytes))
                    {
                        file.Write(buffer, bytes.Length, 0);
                    }
                }
                catch
                {
                    Quietly(() => { if (files.Stat(header) != null) files.Delete(header, false); });
                    Quietly(() => RemovePackageData(data, plan.Files));
                    Quietly(() => RemoveEmpty(made));
                    throw;
                }
                return header;
            }
        }

        /// <summary>
        /// Copies a disc's files (source is "/Dvd", or a folder standing in for one) into a folder of a drive's Games
        /// folder named after the game, and returns the folder's path.
        /// </summary>
        public string InstallFiles(string source, string drive, string name, Action<double> progress)
        {
            if (files.Stat(source + "/" + Executable) == null)
            {
                throw new InvalidDataException(Strings.Get("Install.NotAGameDisc"));
            }
            List<KeyValuePair<string, FileEntry>> entries = new List<KeyValuePair<string, FileEntry>>();
            long total = 0;
            Collect(source, "", entries, ref total);
            string games = "/" + drive + "/" + GamesFolder;
            string target = games + "/" + FolderName(name);
            string part = target + PartSuffix;
            if (files.Stat(target) != null)
            {
                throw new IOException(Strings.Get("Install.AlreadyInstalled"));
            }
            NeedSpace(drive, total);
            Log.Write("Installing {0} files, {1} bytes, from {2} to {3}", entries.Count(e => !e.Value.IsDirectory), total, source, target);
            if (files.Stat(part) != null)
            {
                RemoveTree(part);
            }
            MakeFolders(games);
            files.CreateDirectory(part);
            try
            {
                long done = 0;
                using (NativeBuffer buffer = new NativeBuffer(CopyBuffer))
                {
                    foreach (KeyValuePair<string, FileEntry> entry in entries)
                    {
                        if (entry.Value.IsDirectory)
                        {
                            files.CreateDirectory(part + "/" + entry.Key);
                            continue;
                        }
                        using (KernelFile input = files.OpenRead(source + "/" + entry.Key))
                        using (KernelFile output = files.OpenWrite(part + "/" + entry.Key))
                        {
                            long at = 0;
                            while (true)
                            {
                                if (cancel)
                                {
                                    throw new OperationCanceledException();
                                }
                                int read = input.Read(buffer, buffer.Length, at);
                                if (read <= 0)
                                {
                                    break;
                                }
                                output.Write(buffer, read, at);
                                at += read;
                                done += read;
                                progress(total > 0 ? (double)done / total : 1);
                            }
                            if (at != entry.Value.Size)
                            {
                                throw new IOException(Strings.Format("Install.ReadShort", entry.Key));
                            }
                        }
                    }
                }
                files.Rename(part, target);
            }
            catch
            {
                Quietly(() => RemoveTree(part));
                throw;
            }
            return target;
        }

        // The files and folders below a folder, each folder before what's in it, with paths from the folder.
        private void Collect(string source, string below, List<KeyValuePair<string, FileEntry>> entries, ref long total)
        {
            foreach (FileEntry entry in files.List(below.Length > 0 ? source + "/" + below : source))
            {
                if (below.Length == 0 && string.Equals(entry.Name, UpdateFolder, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                string path = below.Length > 0 ? below + "/" + entry.Name : entry.Name;
                if (entry.Name.Length > MaxName)
                {
                    throw new IOException(Strings.Format("Install.NameTooLong", path));
                }
                entries.Add(new KeyValuePair<string, FileEntry>(path, entry));
                if (entry.IsDirectory)
                {
                    Collect(source, path, entries, ref total);
                }
                else
                {
                    total += entry.Size;
                }
            }
        }

        /// <summary>A folder name for a game: its name without what a file name can't have, short enough for the part suffix too.</summary>
        public static string FolderName(string name)
        {
            StringBuilder text = new StringBuilder();
            foreach (char c in name ?? "")
            {
                if (c >= 0x20 && c < 0x7F && "<>:\"/\\|?*".IndexOf(c) < 0)
                {
                    text.Append(c);
                }
            }
            string folder = text.ToString().Trim().TrimEnd('.');
            if (folder.Length > MaxName - PartSuffix.Length)
            {
                folder = folder.Substring(0, MaxName - PartSuffix.Length).Trim();
            }
            return folder.Length > 0 ? folder : "Game";
        }

        private void NeedSpace(string drive, long bytes)
        {
            long free = files.FreeSpace(drive);
            if (free >= 0 && free < bytes + SpareSpace)
            {
                throw new IOException(Strings.Format("Install.NoSpace", SystemService.FormatSize(bytes), SystemService.FormatSize(free)));
            }
        }

        // Makes a folder and the ones above it that aren't there, and returns the ones it made.
        private List<string> MakeFolders(string path)
        {
            List<string> made = new List<string>();
            string[] parts = path.TrimStart('/').Split('/');
            string at = "/" + parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                at += "/" + parts[i];
                if (files.Stat(at) == null)
                {
                    files.CreateDirectory(at);
                    made.Add(at);
                }
            }
            return made;
        }

        // The folders an install made, the deepest first, as long as nothing is in them.
        private void RemoveEmpty(List<string> made)
        {
            for (int i = made.Count - 1; i >= 0; i--)
            {
                if (files.Stat(made[i]) == null || files.List(made[i]).Count > 0)
                {
                    return;
                }
                files.Delete(made[i], true);
            }
        }

        // The data folder of a package this makes: its data files, and the folder once it's empty. Anything else in
        // it stays, and so does the folder then.
        private void RemovePackageData(string data, int count)
        {
            if (files.Stat(data) == null)
            {
                return;
            }
            foreach (FileEntry entry in files.List(data))
            {
                if (!entry.IsDirectory && entry.Name.StartsWith("Data", StringComparison.OrdinalIgnoreCase) && entry.Name.Length == 8)
                {
                    files.Delete(data + "/" + entry.Name, false);
                }
            }
            if (files.List(data).Count == 0)
            {
                files.Delete(data, true);
            }
        }

        private void RemoveTree(string folder)
        {
            foreach (FileEntry entry in files.List(folder))
            {
                if (entry.IsDirectory)
                {
                    RemoveTree(folder + "/" + entry.Name);
                }
                else
                {
                    files.Delete(folder + "/" + entry.Name, false);
                }
            }
            files.Delete(folder, true);
        }

        private static void Quietly(Action action)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                Log.Write("Couldn't clear up after an install: {0}", e.Message);
            }
        }
    }

    /// <summary>A disc's volume through the kernel: the drive itself, under its file system, or an image file.</summary>
    public sealed class KernelDiscReader : IDiscReader
    {
        private readonly KernelFile file;

        public KernelDiscReader(KernelFile file)
        {
            this.file = file;
        }

        /// <summary>The disc in the drive.</summary>
        public static KernelDiscReader Drive()
        {
            return new KernelDiscReader(KernelFile.Open(DiscInstaller.DiscDevice, Kernel.GenericRead | Kernel.Synchronize,
                                                        Kernel.FileShareRead, Kernel.FileOpen, 0));
        }

        public int Read(NativeBuffer buffer, int at, int count, long position)
        {
            return file.Read(buffer, at, count, position);
        }

        public void Dispose()
        {
            file.Dispose();
        }
    }

    /// <summary>A folder of a drive, through the kernel.</summary>
    public sealed class KernelInstallFolder : IInstallFolder
    {
        private readonly XboxFileSystem files;
        private readonly string folder;

        public KernelInstallFolder(XboxFileSystem files, string folder)
        {
            this.files = files;
            this.folder = folder;
        }

        public IInstallFile Create(string name)
        {
            return new File(files.OpenWrite(folder + "/" + name));
        }

        public IInstallFile Open(string name)
        {
            return new File(files.OpenWrite(folder + "/" + name, true));
        }

        private sealed class File : IInstallFile
        {
            private readonly KernelFile file;

            public File(KernelFile file)
            {
                this.file = file;
            }

            public void Write(NativeBuffer buffer, int at, int count, long position)
            {
                file.Write(buffer, at, count, position);
            }

            public void Dispose()
            {
                file.Dispose();
            }
        }
    }
}
