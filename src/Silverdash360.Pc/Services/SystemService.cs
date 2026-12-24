using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using Adk360.Platform;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services.Sources;

namespace Silverdash360.Services
{
    /// <summary>
    /// Starting games and apps on a PC, by Windows' own shell: a Steam game by
    /// its steam:// address, so that Steam starts it as from its own library,
    /// and a program or shortcut as a double click does. Silverdash360 goes on
    /// running meanwhile, where on the console the title replaces it.
    /// </summary>
    public sealed class SystemService
    {
        // A second press while the first is still starting something is let go by.
        private const int AgainMs = 3000;
        // How long a start may take to fail and still be said by Launch's answer.
        private const int AnswerMs = 1500;
        private const int CancelledByUser = 1223;

        private string startedPath;
        private long startedAt;

        /// <summary>A start failed after Launch answered: what to show, on the UI thread.</summary>
        public event Action<string> Failed;

        /// <summary>Settings are saved before the action; nothing has to stop for it on a PC.</summary>
        public static void Leave(Action launch)
        {
            Settings.SaveNow();
            launch();
        }

        public string Launch(ContentItem item)
        {
            return Strings.Format("System.Launch.Failed", item.DisplayName);
        }

        /// <summary>Starts a game or app; null once it's starting, else what to show.</summary>
        public string Launch(ExecutableItem executable)
        {
            return Launch(executable, null);
        }

        /// <summary>
        /// How Windows' shell starts a game or app with the parameters the user gave it (null for none): a source's
        /// game as its launcher wants it (PcGame), a program or shortcut as a double click does.
        /// </summary>
        public static ProcessStartInfo StartInfo(ExecutableItem executable, string parameters)
        {
            PcGame game = ExecutableScanner.GameOf(executable);
            if (game != null)
            {
                return game.StartInfo(parameters);
            }
            string path = executable.DevicePath;
            ProcessStartInfo start = new ProcessStartInfo(path) { UseShellExecute = true };
            if (!string.IsNullOrWhiteSpace(parameters))
            {
                start.Arguments = parameters.Trim();
            }
            // A shortcut has its own folder to start in.
            if (path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                start.WorkingDirectory = executable.DeviceFolder;
            }
            return start;
        }

        /// <summary>Whether the user's parameters can be passed to a game or app: to a program, a shortcut, and the sources' games whose launcher takes them.</summary>
        public static bool TakesParameters(ExecutableItem executable)
        {
            // Asked on the UI thread, for a title's menu: without waiting for a scan. A source's game that the first
            // scan of a run hasn't found yet takes none until it's known.
            PcGame game = ExecutableScanner.GameNow(executable);
            return game != null ? game.TakesParameters : !ExecutableScanner.IsSourceItem(executable);
        }

        /// <summary>What was last started, or with --dry-run would have been: the program or address, a tab and its arguments. For the tests.</summary>
        public static string LastStarted { get; private set; }

        /// <summary>Starts a game or app with the user's parameters; null once it's starting, else what to show.</summary>
        public string Launch(ExecutableItem executable, string parameters)
        {
            // What it's listed as: several games can start through one launcher's program.
            string path = executable.Path ?? executable.DevicePath;
            if (path == startedPath && Environment.TickCount64 - startedAt < AgainMs)
            {
                return null;
            }
            startedPath = path;
            startedAt = Environment.TickCount64;
            uint titleId = executable.TitleId != 0 ? executable.TitleId : PcTitles.OfFile(executable.Path);
            return OnShell(executable.Name, () =>
            {
                // On the shell's thread, not the UI thread: how a source's game starts is the scan's to tell, and
                // before the first scan of a run is done this waits for it.
                ProcessStartInfo start = StartInfo(executable, parameters);
                LastStarted = start.FileName + "\t" + start.Arguments;
                Log.Write("Launching {0} {1}{2}", start.FileName, start.Arguments, PcOptions.DryRun ? " (dry run: not started)" : "");
                // An address is the launcher's to answer; a program has to be there.
                if (PcGame.IsFile(start.FileName) && !File.Exists(start.FileName))
                {
                    throw new FileNotFoundException("The program isn't there", start.FileName);
                }
                if (!PcOptions.DryRun)
                {
                    using (Process.Start(start))
                    {
                    }
                }
                PcTitles.Played(titleId);
            }, ExecutableScanner.IsScanned || !ExecutableScanner.IsSourceItem(executable) ? AnswerMs : 0);
        }

        /// <summary>Opens a file, such as a picture or a video, in the program Windows has for it; as Launch answers.</summary>
        public string OpenFile(string path, string name)
        {
            Log.Write("Opening {0}{1}", path, PcOptions.DryRun ? " (dry run: not opened)" : "");
            return OnShell(name, () =>
            {
                if (!PcOptions.DryRun)
                {
                    using (Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }))
                    {
                    }
                }
            }, AnswerMs);
        }

        // Windows' shell can take its time, as while it asks whether a program may change the PC: on a thread of its own,
        // a single-threaded apartment as shell extensions want, with the window still drawn. A start that fails within
        // waitMs is said by the answer; one that's known to wait first (for a scan) isn't waited for at all.
        private string OnShell(string name, Action start, int waitMs)
        {
            string error = null;
            bool answered = false;
            object answer = new object();
            Thread thread = new Thread(() =>
            {
                string failed = null;
                try
                {
                    start();
                }
                catch (Win32Exception e) when (e.NativeErrorCode == CancelledByUser)
                {
                    Log.Write("{0}: cancelled", name);
                    failed = "";
                }
                catch (Exception e)
                {
                    Log.Write("{0} wasn't started: {1}", name, e.Message);
                    failed = Strings.Format("System.Launch.Failed", name);
                }
                lock (answer)
                {
                    error = failed;
                    if (!answered)
                    {
                        Monitor.Pulse(answer);
                        answered = true;
                        return;
                    }
                }
                if (failed != null)
                {
                    startedPath = null;
                    Background.OnUi(() => Failed?.Invoke(failed));
                }
            }) { IsBackground = true, Name = "Launch" };
            thread.SetApartmentState(ApartmentState.STA);
            lock (answer)
            {
                thread.Start();
                if (!answered)
                {
                    Monitor.Wait(answer, waitMs);
                }
                answered = true;
                if (error != null)
                {
                    startedPath = null;
                }
                return error;
            }
        }

        /// <summary>Starts Silverdash360 again, as for another language: the new run waits for this one to end.</summary>
        public static void RestartDashboard()
        {
            Leave(StartAgain);
            if (Deployment.Current.Dispatcher.CheckAccess())
            {
                // On the UI thread, as after an update: the window closes once this returns, and waiting here would
                // only hold it, and the run that waits for this one, up.
                XboxApp.Exit();
                return;
            }
            Background.OnUi(() => XboxApp.Exit());
            // The caller takes a return as a start that failed.
            Thread.Sleep(10000);
        }

        /// <summary>Starts another Silverdash360 with this one's arguments; it waits for this one to end.</summary>
        public static void StartAgain()
        {
            ProcessStartInfo start = new ProcessStartInfo(Environment.ProcessPath) { UseShellExecute = false };
            foreach (string argument in PcOptions.Arguments)
            {
                start.ArgumentList.Add(argument);
            }
            start.ArgumentList.Add("--restarted");
            using (Process.Start(start))
            {
            }
        }

        /// <summary>Closes Silverdash360.</summary>
        public void ExitToDashboard()
        {
            XboxApp.Exit();
        }

        public string SystemVersion { get { return Environment.OSVersion.Version.ToString(); } }

        public string CurrentTitleId { get { return ""; } }

        public string Language { get { return Languages.ConsoleLanguage ?? ""; } }

        public DateTime ConsoleTime { get { return DateTime.Now; } }

        public static string FormatSize(long bytes)
        {
            if (bytes <= 0)
            {
                return "";
            }
            string[] units = { "System.Size.Bytes", "System.Size.KB", "System.Size.MB", "System.Size.GB", "System.Size.TB" };
            double value = bytes;
            int unit = 0;
            while (value >= 1024 && unit < units.Length - 1)
            {
                value /= 1024;
                unit++;
            }
            return Strings.Format(units[unit], value.ToString(unit == 0 || value >= 100 ? "0" : "0.0"));
        }
    }
}
