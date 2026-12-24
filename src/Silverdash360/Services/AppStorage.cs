using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using Silverdash360.Core;
using Silverdash360.Native;
using Silverdash360.Services.Files;
using Silverlight360;

namespace Silverdash360.Services
{
    /// <summary>
    /// The dashboard's own files (settings, the library cache), kept in a Data
    /// folder in the folder it's installed in. Its executable declares no
    /// title (the SDK's runtime profile takes the donor's out), so it has no
    /// title storage to keep them in. A build started from the staging folder
    /// deploy.py uses keeps them in the folder above it. One caller at a time:
    /// hold <see cref="Lock"/> around a read or write. Call it from a
    /// background thread: the disk blocks. A file name can have folders, as
    /// in Art/415607F7/boxartlg.jpg.
    /// </summary>
    public static class AppStorage
    {
        public const string FolderName = "Data";
        private const int BlockSize = 0x10000;
        // A save is written beside the file as .new, renamed to .saved once
        // it's all there, and only then put in the old file's place. Starting
        // a game ends the dashboard wherever it is, so a save can stop at any
        // step: a .new may be half written and is dropped, and a .saved is
        // whole and newer than the file (Recover).
        private const string NewSuffix = ".new";
        private const string SavedSuffix = ".saved";

        /// <summary>
        /// The longest name a file kept here can have on the console, whose
        /// drives take 42 characters: a save's .saved has to fit as well.
        /// </summary>
        public const int LongestName = 42 - 6;

        public static readonly object Lock = new object();
        // The files being saved now, by path: each one's .new is written
        // with the lock let go of, so that a long save doesn't hold up every
        // other file's readers. Read and changed under the lock.
        private static readonly HashSet<string> writing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // A file that's there and can't be read is, at the third such read
        // in a row, moved aside under this in place of its extension
        // (settings.txt to settings.bad, over one moved before), and nothing
        // is kept in it from then on: its store would otherwise never be
        // saved again. Only the reads that tell a failure from an absent
        // file count (TryReadBytes): a store's own, when it loads and each
        // time it's about to save. The name is no longer than a save's.
        private const string BadSuffix = ".bad";
        private const int ReadsBeforeSetAside = 3;
        // The failed reads counted so far, by path. Under the lock.
        private static readonly Dictionary<string, int> failedReads = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private static XboxFileSystem files;
        private static string folder;

        /// <summary>Where the files are kept, such as /Hdd1/Apps/Silverdash/Data.</summary>
        public static string Folder
        {
            get
            {
                lock (Lock)
                {
                    Init();
                    return folder;
                }
            }
        }

        private static void Init()
        {
            if (folder != null)
            {
                return;
            }
            files = new XboxFileSystem();
#if SILVERDASH_PC
            folder = files.PathOf(PcOptions.DataFolder);
#else
            string install = null;
            try
            {
                install = AppFolder.Path(files);
                if (install != null && install.EndsWith("/" + AppFolder.StagingFolder, StringComparison.OrdinalIgnoreCase))
                {
                    install = install.Substring(0, install.Length - AppFolder.StagingFolder.Length - 1);
                }
                if (install != null && files.IsReadOnly(install))
                {
                    install = null;
                }
            }
            catch (Exception e)
            {
                Log.Write("App storage: where the dashboard runs from is unknown: {0}", e.Message);
                install = null;
            }
            folder = (install ?? AppFolder.KeptIn(files)) + "/" + FolderName;
#endif
            Log.Write("App storage in {0}", folder);
        }

        /// <summary>A file's bytes, or null when it isn't there or can't be read.</summary>
        public static byte[] ReadBytes(string fileName)
        {
            byte[] bytes;
            Read(fileName, false, out bytes);
            return bytes;
        }

        /// <summary>
        /// A file's bytes, null when it isn't there. False when it couldn't
        /// be read: what's kept in it is then unknown rather than nothing,
        /// and mustn't be saved over.
        /// </summary>
        public static bool TryReadBytes(string fileName, out byte[] bytes)
        {
            return Read(fileName, true, out bytes);
        }

        // counted: a failed read of a file that's there counts towards moving it aside (SetAside).
        private static bool Read(string fileName, bool counted, out byte[] bytes)
        {
            bytes = null;
            try
            {
                lock (Lock)
                {
                    Init();
                    string path = folder + "/" + fileName;
                    try
                    {
                        Recover(path);
                    }
                    catch (Exception e)
                    {
                        // What's left of a save that was cut short stays: the file itself may still be read.
                        Log.Write("App storage: a save of {0} that was cut short couldn't be finished: {1}", fileName, e.Message);
                    }
                    // A saved one still there after that is whole and newer
                    // than the file, or all there is: what's kept is in it.
                    string saved = path + SavedSuffix;
                    if (files.Stat(saved) != null)
                    {
                        bytes = files.ReadAllBytes(saved);
                        return true;
                    }
                    FileEntry entry = files.Stat(path);
                    if (entry == null || entry.IsDirectory)
                    {
                        return true;
                    }
                    try
                    {
                        bytes = files.ReadAllBytes(path);
                    }
                    catch (Exception e)
                    {
                        Log.Write("App storage: {0} unreadable: {1}", fileName, e.Message);
                        return counted && SetAside(path, fileName);
                    }
                    failedReads.Remove(path);
                    return true;
                }
            }
            catch (Exception e)
            {
                Log.Write("App storage: {0} unreadable: {1}", fileName, e.Message);
                return false;
            }
        }

        // Counts a failed read of a file that's there. True once the file
        // was moved aside, which leaves nothing kept under its name. Under
        // the lock.
        private static bool SetAside(string path, string fileName)
        {
            int failed;
            failedReads.TryGetValue(path, out failed);
            failed++;
            failedReads[path] = failed;
            if (failed < ReadsBeforeSetAside)
            {
                return false;
            }
            try
            {
                int dot = path.LastIndexOf('.');
                string bad = (dot > path.LastIndexOf('/') + 1 ? path.Substring(0, dot) : path) + BadSuffix;
                if (files.Stat(bad) != null)
                {
                    files.Delete(bad, false);
                }
                files.Rename(path, bad);
                failedReads.Remove(path);
                Log.Write("App storage: {0} couldn't be read {1} times and was moved aside as {2}", fileName, failed, bad);
                return true;
            }
            catch (Exception e)
            {
                Log.Write("App storage: {0} couldn't be moved aside: {1}", fileName, e.Message);
                return false;
            }
        }

        /// <summary>
        /// Saves a file; false when it couldn't be. pace, when given, is
        /// called between blocks so a background save leaves the console to
        /// the UI.
        /// </summary>
        public static bool WriteBytes(string fileName, byte[] bytes, Action pace)
        {
            string path = null;
            try
            {
                string written;
                lock (Lock)
                {
                    Init();
                    string target = folder + "/" + fileName;
                    // One save of a file at a time: two would write the same .new.
                    while (writing.Contains(target))
                    {
                        Monitor.Wait(Lock);
                    }
                    writing.Add(target);
                    path = target;
                    CreateFolders(path.Substring(0, path.LastIndexOf('/')));
                    written = path + NewSuffix;
                }
                // Not under the lock: pace can wait a long time, and for work
                // that itself reads a file here.
                using (Stream file = files.CreateStream(written))
                {
                    for (int at = 0; at < bytes.Length; at += BlockSize)
                    {
                        file.Write(bytes, at, Math.Min(BlockSize, bytes.Length - at));
                        if (pace != null)
                        {
                            pace();
                        }
                    }
                }
                lock (Lock)
                {
                    string saved = path + SavedSuffix;
                    if (files.Stat(saved) != null)
                    {
                        files.Delete(saved, false);
                    }
                    files.Rename(written, saved);
                    if (files.Stat(path) != null)
                    {
                        files.Delete(path, false);
                    }
                    files.Rename(saved, path);
                    return true;
                }
            }
            catch (Exception e)
            {
                Log.Write("App storage: {0} not saved: {1}", fileName, e.Message);
                return false;
            }
            finally
            {
                if (path != null)
                {
                    lock (Lock)
                    {
                        writing.Remove(path);
                        Monitor.PulseAll(Lock);
                    }
                }
            }
        }

        /// <summary>A file's size and time, or null when it isn't there.</summary>
        public static FileEntry Stat(string fileName)
        {
            try
            {
                lock (Lock)
                {
                    Init();
                    return files.Stat(folder + "/" + fileName);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>A small file's text, or null when it isn't there or can't be read.</summary>
        public static string ReadText(string fileName)
        {
            byte[] bytes = ReadBytes(fileName);
            return bytes != null ? Encoding.UTF8.GetString(bytes, 0, bytes.Length) : null;
        }

        /// <summary>A small file's text, null when it isn't there. False when it couldn't be read (TryReadBytes).</summary>
        public static bool TryReadText(string fileName, out string text)
        {
            byte[] bytes;
            bool read = TryReadBytes(fileName, out bytes);
            text = bytes != null ? Encoding.UTF8.GetString(bytes, 0, bytes.Length) : null;
            return read;
        }

        public static void WriteText(string fileName, string text)
        {
            WriteBytes(fileName, Encoding.UTF8.GetBytes(text), null);
        }

        public static void Delete(string fileName)
        {
            try
            {
                lock (Lock)
                {
                    Init();
                    string path = folder + "/" + fileName;
                    // A save of it under way would put it back when it ends: after that one.
                    while (writing.Contains(path))
                    {
                        Monitor.Wait(Lock);
                    }
                    if (files.Stat(path) != null)
                    {
                        files.Delete(path, false);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write("App storage: {0} not deleted: {1}", fileName, e.Message);
            }
        }

        // Finishes a save that was cut short: a whole .saved goes in the
        // file's place, and a .new, which may not be whole, goes. A .new
        // that's being written now is a save's own, and is left to it.
        private static void Recover(string path)
        {
            string saved = path + SavedSuffix;
            if (files.Stat(saved) != null)
            {
                if (files.Stat(path) != null)
                {
                    files.Delete(path, false);
                }
                files.Rename(saved, path);
                Log.Write("App storage: finished saving {0}", path);
            }
            string written = path + NewSuffix;
            if (!writing.Contains(path) && files.Stat(written) != null)
            {
                files.Delete(written, false);
                Log.Write("App storage: dropped an unfinished save of {0}", path);
            }
        }

        // The folders of a path that are missing, from the top down.
        private static void CreateFolders(string path)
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
    }
}
