// Silverlight's UI-thread names Silverdash's shared services use, on Avalonia's dispatcher.
using System;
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
            timer.Tick += (_, e) => Tick?.Invoke(this, e);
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
