#if NET6_0_OR_GREATER
using System;
using System.Runtime.InteropServices;

namespace DapperLibrary.Docker;

internal static class NativeMethods
{
    public const int TokenQuery = 0x0008;
    public const int TokenGroups = 2;

    [DllImport("advapi32.dll", SetLastError = true)]
    public static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, 
        out IntPtr TokenHandle);

    [DllImport("kernel32.dll")]
    public static extern IntPtr GetCurrentProcess();

    [DllImport("advapi32.dll", SetLastError = true)]
    public static extern bool GetTokenInformation(
        IntPtr TokenHandle,
        int TokenInformationClass,
        IntPtr TokenInformation,
        int TokenInformationLength,
        out int ReturnLength);

    [DllImport("advapi32.dll", SetLastError = true)]
    public static extern bool AllocateAndInitializeSid(
        ref SidIdentifierAuthority pIdentifierAuthority,
        byte nSubAuthorityCount,
        int nSubAuthority0,
        int nSubAuthority1,
        int nSubAuthority2,
        int nSubAuthority3,
        int nSubAuthority4,
        int nSubAuthority5,
        int nSubAuthority6,
        int nSubAuthority7,
        out IntPtr pSid);

    [DllImport("advapi32.dll", SetLastError = true)]
    public static extern bool EqualSid(IntPtr pSid1, IntPtr pSid2);

    [DllImport("advapi32.dll", SetLastError = true)]
    public static extern void FreeSid(IntPtr pSid);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool CloseHandle(IntPtr handle);

    [StructLayout(LayoutKind.Sequential)]
    public struct SidIdentifierAuthority
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
        public byte[] Value;
    }

}
#endif