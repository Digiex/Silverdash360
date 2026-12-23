// Watches the Plugins and Shells folders beside the program, so that a plugin or a shell copied there, replaced or
// deleted while Silverdash runs is in use, or gone, without a restart: by hand, by a build, or by the store. A change
// is acted on once the folder has been quiet for a moment, as a copy is many changes; a file still half written then
// fails to load, and is read again at the change that finishes it.
using System;
using System.IO;
using System.Threading;
using Silverdash360.Core;
using Silverdash360.Plugins;
using Silverdash360.Shells;

namespace Silverdash360.Services
{
    public static class PluginWatcher
    {
        private const int QuietMs = 700;

        private static FileSystemWatcher watcher;
        private static Timer quiet;

        /// <summary>Starts watching; what to do with the shell when it's to be made again is the caller's (on the UI thread).</summary>
        public static void Start(Action remakeShell)
        {
            if (watcher != null)
            {
                return;
            }
            string root = AppContext.BaseDirectory;
            string plugins = Path.Combine(root, PluginRegistry.FolderName) + Path.DirectorySeparatorChar;
            string shells = Path.Combine(root, ShellRegistry.PluginFolder) + Path.DirectorySeparatorChar;
            quiet = new Timer(delegate
            {
                PluginRegistry.Rescan();
                Background.OnUi(delegate
                {
                    if (ShellRegistry.NeedsRemake)
                    {
                        remakeShell();
                    }
                });
            });
            FileSystemEventHandler changed = (sender, e) =>
            {
                // The two folders themselves, made or deleted, and all that's in them.
                string path = e.FullPath + Path.DirectorySeparatorChar;
                if (path.StartsWith(plugins, StringComparison.OrdinalIgnoreCase) || path.StartsWith(shells, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(e.Name, PluginRegistry.OffFile, StringComparison.OrdinalIgnoreCase) || string.Equals(e.Name, "shell-hub", StringComparison.OrdinalIgnoreCase))
                {
                    quiet.Change(QuietMs, Timeout.Infinite);
                }
            };
            try
            {
                // One watcher for the program's folder: the two folders needn't be there yet.
                watcher = new FileSystemWatcher(root) { IncludeSubdirectories = true, InternalBufferSize = 64 * 1024 };
                watcher.Created += changed;
                watcher.Changed += changed;
                watcher.Deleted += changed;
                watcher.Renamed += (sender, e) =>
                {
                    changed(sender, new FileSystemEventArgs(WatcherChangeTypes.Renamed, Path.GetDirectoryName(e.OldFullPath), Path.GetFileName(e.OldFullPath)));
                    changed(sender, e);
                };
                // More changes than the watcher kept: look anyway.
                watcher.Error += (sender, e) => quiet.Change(QuietMs, Timeout.Infinite);
                watcher.EnableRaisingEvents = true;
            }
            catch (Exception e)
            {
                Log.Write("Plugins: {0} isn't watched, so a plugin changed by hand is in use after a restart: {1}", root, e.Message);
            }
        }
    }
}
