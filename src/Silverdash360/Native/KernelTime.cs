using System.Runtime.InteropServices;

namespace Silverdash360.Native
{
    public static partial class Kernel
    {
        // 0xF9: NTSTATUS NtSetSystemTime(PLARGE_INTEGER SystemTime, PLARGE_INTEGER PreviousTime):
        //   sets the console's clock, UTC in 100 ns units from 1601 (a FILETIME), big-endian; PreviousTime may be
        //   null, else gets the time it had.
        [DllImport("xboxkrnl.exe", EntryPoint = "#249")]
        public static extern int NtSetSystemTime(uint systemTime, uint previousTime);
    }
}
