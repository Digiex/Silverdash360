// Exceptions nothing caught. On the UI thread (Avalonia's Dispatcher.UIThread.UnhandledException, which the kit's
// frame loop also hands the exceptions of the controller's events and XboxApp.Frame to) a dashboard keeps running, as
// the Silverlight build did: the exception is logged and shown in the footer (App.SomethingWentWrong). On another
// thread the process ends, so the exception is only logged; a task that failed with nothing awaiting it is logged too.
// A job posted to the dispatcher that throws also faults the job's own task, which nothing awaits: its exception,
// already logged on the UI thread, isn't logged again when the task is collected.
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Threading;
using Silverdash360.Modules;

namespace Silverdash360.Core
{
    public static class Crashes
    {
        // The same exception again within this many milliseconds of its last logging isn't logged or shown again, only
        // counted, and the count logged with the next one that is: one thrown every frame would otherwise fill the log.
        private const long RepeatMs = 2000;

        private static DashboardContext context;
        private static string lastText;
        private static long lastAt;
        private static int repeats;
        // The UI thread's exceptions, seen there: the unobserved tasks they fault aren't logged again.
        private static readonly ConditionalWeakTable<Exception, object> seen = new ConditionalWeakTable<Exception, object>();

        /// <summary>Logs exceptions on other threads and unobserved tasks' exceptions. Call it first in Main.</summary>
        public static void Watch()
        {
            AppDomain.CurrentDomain.UnhandledException += OnProcessException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTask;
        }

        /// <summary>
        /// Keeps the dashboard running after an exception on the UI thread, logged and shown in the footer through
        /// <paramref name="dashboard"/>. Call it once Avalonia is set up (in Dashboard.Start).
        /// </summary>
        public static void WatchUiThread(DashboardContext dashboard)
        {
            context = dashboard;
            Dispatcher.UIThread.UnhandledException += OnUiThreadException;
        }

        private static void OnUiThreadException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            e.Handled = true;
            try
            {
                Exception error = e.Exception;
                seen.AddOrUpdate(error, null);
                string text = error.ToString();
                long now = Environment.TickCount64;
                if (text == lastText && now - lastAt < RepeatMs)
                {
                    repeats++;
                    return;
                }
                if (repeats > 0)
                {
                    Log.Write("Unhandled: the last one {0} more times", repeats);
                }
                lastText = text;
                lastAt = now;
                repeats = 0;
                Log.Write("Unhandled: {0}", text);
                if (context != null)
                {
                    context.ShowStatus(Strings.Format("App.SomethingWentWrong", error.Message));
                }
            }
            catch (Exception failed)
            {
                // The footer itself failed: the exception stays handled, so the dashboard keeps running.
                Log.Write("Unhandled: showing it failed: {0}", failed);
            }
        }

        private static void OnProcessException(object sender, UnhandledExceptionEventArgs e)
        {
            Log.Write("Unhandled on thread {0} ({1}), the process ends: {2}",
                      Environment.CurrentManagedThreadId, System.Threading.Thread.CurrentThread.Name, e.ExceptionObject);
        }

        private static void OnUnobservedTask(object sender, UnobservedTaskExceptionEventArgs e)
        {
            bool allSeen = e.Exception.InnerExceptions.Count > 0;
            foreach (Exception inner in e.Exception.InnerExceptions)
            {
                allSeen &= seen.TryGetValue(inner, out _);
            }
            if (allSeen)
            {
                return;
            }
            Log.Write("A task failed with nothing awaiting it: {0}", e.Exception);
        }
    }
}
