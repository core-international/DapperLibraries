using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SpreadsheetLibrary.Excel;

extern alias bt;

public static class DeleteUtility
{
    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool MoveFileEx(string lpExistingFileName, string? lpNewFileName, MoveFileFlags dwFlags);

    [Flags]
    private enum MoveFileFlags : uint
    {
        MoveFileReplaceExisting = 0x1,
        MoveFileCopyAllowed = 0x2,
        MoveFileDelayUntilReboot = 0x4,
        MoveFileWriteThrough = 0x8
    }

    public static void RegisterFileForDeletion(string filePath)
    {

        if (
#if !NET35 && !NET40
            RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && 
#endif
            !MoveFileEx(filePath, null, MoveFileFlags.MoveFileDelayUntilReboot))
        {
            var error = Marshal.GetLastWin32Error();
            bt::System.Diagnostics.LoggerFactoryContainer.Instance.LoggerFactory.GetLogger().Log(bt::System.Diagnostics.DiagnosticLevel.Error,null,$"Failed to register file for deletion. Win32 Error: {error}", null);
        }
    }
}