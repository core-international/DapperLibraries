#nullable enable
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Security;

namespace SpreadsheetLibrary;

public interface IProcess : IDisposable
{
    IProcess CreateWrappedObject(Process process);

    Process? WrappedObject { get; }

    IProcess? Interface { get; set; }

    int BasePriority { get; }

    int ExitCode { get; }

    bool HasExited { get; }

    DateTime ExitTime { get; }

    IntPtr Handle { get; }

    int HandleCount { get; }

    int Id { get; }

    string? MachineName { get; }

    IntPtr MainWindowHandle { get; }

    string? MainWindowTitle { get; }

    ProcessModule? MainModule { get; }

    IntPtr MaxWorkingSet { get; set; }

    IntPtr MinWorkingSet { get; set; }

    ProcessModuleCollection? Modules { get; }

    long NonpagedSystemMemorySize64 { get; }

    long PagedMemorySize64 { get; }

    long PagedSystemMemorySize64 { get; }

    long PeakPagedMemorySize64 { get; }

    long PeakWorkingSet64 { get; }

    long PeakVirtualMemorySize64 { get; }

    bool PriorityBoostEnabled { get; set; }

    ProcessPriorityClass PriorityClass { get; set; }

    long PrivateMemorySize64 { get; }

    TimeSpan PrivilegedProcessorTime { get; }

    string? ProcessName { get; }

    IntPtr ProcessorAffinity { get; set; }

    bool Responding { get; }

    int SessionId { get; }

    ProcessStartInfo? StartInfo { get; set; }

    DateTime StartTime { get; }

    ISynchronizeInvoke? SynchronizingObject { get; set; }

    ProcessThreadCollection? Threads { get; }

    TimeSpan TotalProcessorTime { get; }

    TimeSpan UserProcessorTime { get; }

    long VirtualMemorySize64 { get; }

    bool EnableRaisingEvents { get; set; }

    StreamWriter? StandardInput { get; }

    StreamReader? StandardOutput { get; }

    StreamReader? StandardError { get; }

    long WorkingSet64 { get; }

    ISite? Site { get; set; }

    IContainer? Container { get; }

    IProcess CreateWrappedInstance(Process objectToWrap);

    Process? Start(string fileName, string userName, SecureString password, string domain);

    Process Start(
      string fileName,
      string arguments,
      string userName,
      SecureString password,
      string domain);

    Process? Start(string fileName);

    Process? Start(string fileName, string arguments);

    Process? Start(ProcessStartInfo startInfo);

    bool CloseMainWindow();

    void Close();

    void EnterDebugMode();

    void LeaveDebugMode();

    Process GetProcessById(int processId, string machineName);

    Process GetProcessById(int processId);

    Process[] GetProcesses();

    void Refresh();

    bool Start();

    void Kill();

    string? ToString();

    bool WaitForExit(int milliseconds);

    void WaitForExit();

    bool WaitForInputIdle(int milliseconds);

    bool WaitForInputIdle();

    void BeginOutputReadLine();

    void BeginErrorReadLine();

    void CancelOutputRead();

    void CancelErrorRead();

    Process[] GetProcessesByName(string processName);

    Process[] GetProcessesByName(string processName, string machineName);

    Process[] GetProcesses(string machineName);

    Process GetCurrentProcess();

}
