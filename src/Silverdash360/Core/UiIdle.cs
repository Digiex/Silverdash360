namespace Silverdash360.Core
{
    /// <summary>
    /// On Avalonia, the kit's UiIdle (Adk360.Controls), which its controls tell of the user's moves: the services'
    /// work (decoding art, reading the drives) waits on the same moves the grids and the hub see.
    /// </summary>
    public static class UiIdle
    {
        public const int QuietMs = Adk360.Controls.UiIdle.QuietMs;
        public const int BackgroundQuietMs = Adk360.Controls.UiIdle.BackgroundQuietMs;

        public static void Input() { Adk360.Controls.UiIdle.Input(); }
        public static void WaitWhileMoving(int quietMs) { Adk360.Controls.UiIdle.WaitWhileMoving(quietMs); }
        public static int SinceInput { get { return Adk360.Controls.UiIdle.SinceInput; } }
        public static bool HasTime { get { return Adk360.Controls.UiIdle.HasTime; } }
        public static void Post(System.Action action) { Adk360.Controls.UiIdle.Post(action); }
        public static void Run(System.Func<bool> step, int quietMs) { Adk360.Controls.UiIdle.Run(step, quietMs); }
    }
}
