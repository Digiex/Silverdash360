using System.Runtime.InteropServices;

namespace Silverdash360.Native
{
    /// <summary>
    /// What Silverdash still asks XAM's network library directly: the console's address. Its sockets are .NET's
    /// (Services/NetSockets.cs), over xsdk's, which start the network and mark each socket insecure (plain TCP).
    /// </summary>
    public static class Net
    {
        public const uint CallerTitle = 1;

        // 0x49: DWORD XNetGetTitleXnAddr(DWORD caller, XNADDR*). The XNADDR
        //   starts with the console's IP address.
        [DllImport("xam.xex", EntryPoint = "#73")]
        public static extern uint XNetGetTitleXnAddr(uint caller, uint address);
    }
}
