using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SpreadsheetLibrary.Excel
{
    public static class DeleteUtility
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool MoveFileEx(string lpExistingFileName, string? lpNewFileName, MoveFileFlags dwFlags);

        [Flags]
        private enum MoveFileFlags : uint
        {
            MOVEFILE_REPLACE_EXISTING = 0x1,
            MOVEFILE_COPY_ALLOWED = 0x2,
            MOVEFILE_DELAY_UNTIL_REBOOT = 0x4,
            MOVEFILE_WRITE_THROUGH = 0x8
        }

        public static void RegisterFileForDeletion(string filePath)
        {

            if (
#if !NET35 && !NET40
                RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && 
#endif
                !MoveFileEx(filePath, null, MoveFileFlags.MOVEFILE_DELAY_UNTIL_REBOOT))
            {
                int error = Marshal.GetLastWin32Error();
                LoggerFactoryContainer.Instance.LoggerFactory.GetLogger().Error($"Failed to register file for deletion. Win32 Error: {error}");
            }
        }
    }
}
