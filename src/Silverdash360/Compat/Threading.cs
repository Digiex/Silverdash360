// Silverlight's UI-thread names Silverdash's shared services use, on Avalonia's dispatcher.
using System;
using System.Runtime.ExceptionServices;
using AvaloniaDispatcher = Avalonia.Threading.Dispatcher;
using AvaloniaTimer = Avalonia.Threading.DispatcherTimer;

namespace System.Windows.Threading
{
    /// <summary>Queues work for the UI thread, from any thread.</summary>
    public sealed class Dispatcher
    {
        internal static readonly Dispatcher UI = new Dispatcher();

        public void BeginInvoke(Action action) => AvaloniaDispatcher.UIThread.Post(action);

        public bool CheckAccess() => AvaloniaDispatcher.UIThread.CheckAccess();
    }

    /// <summary>A timer whose Tick runs on the UI thread.</summary>
    public sealed class DispatcherTimer
    {
        private readonly AvaloniaTimer timer = new AvaloniaTimer();

        public DispatcherTimer()
        {
            // A tick's exception goes to Dispatcher.UIThread.UnhandledException (Core/Crashes.cs), and the timer goes
            // on, as Silverlight's did. Left to Avalonia's timer, it would be kept in the tick's task, which nothing
            // awaits, and the timer would stop for good.
            timer.Tick += (_, e) =>
            {
                try
                {
                    Tick?.Invoke(this, e);
                }
                catch (Exception error)
                {
                    AvaloniaDispatcher.UIThread.Post(ExceptionDispatchInfo.Capture(error).Throw, Avalonia.Threading.DispatcherPriority.Send);
                }
            };
        }

        public event EventHandler Tick;

        public TimeSpan Interval
        {
            get => timer.Interval;
            set => timer.Interval = value;
        }

        public bool IsEnabled => timer.IsEnabled;

        public void Start() => timer.Start();

        public void Stop() => timer.Stop();
    }
}

namespace System.Windows
{
    /// <summary>Deployment.Current.Dispatcher, the UI thread's.</summary>
    public sealed class Deployment
    {
        public static Deployment Current { get; } = new Deployment();

        public Threading.Dispatcher Dispatcher => Threading.Dispatcher.UI;
    }
}
