// Decompiled with JetBrains decompiler
// Type: System.Diagnostics.ProcessWrapper
// Assembly: StandardTypesWrappers, Version=1.0.0.0, Culture=neutral, PublicKeyToken=a5ab967c088e8330
// MVID: 5FFDD3FA-A8E7-4B55-AC8B-097D353693BF
// Assembly location: C:\Users\Piero\.nuget\packages\net4x.standardtypeswrappers\1.2.0.1\lib\net9.0\StandardTypesWrappers.dll

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Security;

namespace SpreadsheetLibrary.Diagnostics;

internal class ProcessWrapper : IProcess, IDisposable
{
    private IProcess? _interface;
    private readonly Process? _wrappedObject;

    public ProcessWrapper()
    {
    }

    public ProcessWrapper(Process objectToWrap)
    {
        _wrappedObject = objectToWrap;
    }

    public virtual Process? WrappedObject => _wrappedObject;

    public virtual IProcess? Interface
    {
        get => _interface;
        set => _interface = value;
    }

    public virtual IntPtr Handle
    {
        get
        {
            if (_interface != null)
            {
                return _interface.Handle;
            }

            return _wrappedObject == null ? IntPtr.Zero : _wrappedObject.Handle;
        }
    }

    public virtual int BasePriority
    {
        get
        {
            if (_interface != null)
            {
                return _interface.BasePriority;
            }

            return _wrappedObject == null ? 0 : _wrappedObject.BasePriority;
        }
    }

    public virtual int ExitCode
    {
        get
        {
            if (_interface != null)
            {
                return _interface.ExitCode;
            }

            return _wrappedObject == null ? 0 : _wrappedObject.ExitCode;
        }
    }

    public virtual bool HasExited
    {
        get
        {
            if (_interface != null)
            {
                return _interface.HasExited;
            }

            return _wrappedObject is { HasExited: true };
        }
    }

    public virtual DateTime StartTime
    {
        get
        {
            if (_interface != null)
            {
                return _interface.StartTime;
            }

            return _wrappedObject == null ? new DateTime() : _wrappedObject.StartTime;
        }
    }

    public virtual DateTime ExitTime
    {
        get
        {
            if (_interface != null)
            {
                return _interface.ExitTime;
            }

            return _wrappedObject == null ? new DateTime() : _wrappedObject.ExitTime;
        }
    }

    public virtual int Id
    {
        get
        {
            if (_interface != null)
            {
                return _interface.Id;
            }

            return _wrappedObject == null ? 0 : _wrappedObject.Id;
        }
    }

    public virtual string? MachineName
    {
        get
        {
            if (_interface != null)
            {
                return _interface.MachineName;
            }

            return _wrappedObject == null ? null : _wrappedObject.MachineName;
        }
    }

    public virtual IntPtr MaxWorkingSet
    {
        get
        {
            if (_interface != null)
            {
                return _interface.MaxWorkingSet;
            }

            return _wrappedObject == null ? IntPtr.Zero : _wrappedObject.MaxWorkingSet;
        }
        set
        {
            if (_interface != null)
            {
                _interface.MaxWorkingSet = value;
            }
            else
            {
                if (_wrappedObject == null)
                {
                    return;
                }

                _wrappedObject.MaxWorkingSet = value;
            }
        }
    }

    public virtual IntPtr MinWorkingSet
    {
        get
        {
            if (_interface != null)
            {
                return _interface.MinWorkingSet;
            }

            return _wrappedObject == null ? IntPtr.Zero : _wrappedObject.MinWorkingSet;
        }
        set
        {
            if (_interface != null)
            {
                _interface.MinWorkingSet = value;
            }
            else
            {
                if (_wrappedObject == null)
                {
                    return;
                }

                _wrappedObject.MinWorkingSet = value;
            }
        }
    }

    public virtual ProcessModuleCollection? Modules
    {
        get
        {
            if (_interface != null)
            {
                return _interface.Modules;
            }

            return _wrappedObject == null ? null : _wrappedObject.Modules;
        }
    }

    public virtual long NonpagedSystemMemorySize64
    {
        get
        {
            if (_interface != null)
            {
                return _interface.NonpagedSystemMemorySize64;
            }

            return _wrappedObject == null ? 0L : _wrappedObject.NonpagedSystemMemorySize64;
        }
    }

    public virtual long PagedMemorySize64
    {
        get
        {
            if (_interface != null)
            {
                return _interface.PagedMemorySize64;
            }

            return _wrappedObject == null ? 0L : _wrappedObject.PagedMemorySize64;
        }
    }

    public virtual long PagedSystemMemorySize64
    {
        get
        {
            if (_interface != null)
            {
                return _interface.PagedSystemMemorySize64;
            }

            return _wrappedObject == null ? 0L : _wrappedObject.PagedSystemMemorySize64;
        }
    }

    public virtual long PeakPagedMemorySize64
    {
        get
        {
            if (_interface != null)
            {
                return _interface.PeakPagedMemorySize64;
            }

            return _wrappedObject == null ? 0L : _wrappedObject.PeakPagedMemorySize64;
        }
    }

    public virtual long PeakWorkingSet64
    {
        get
        {
            if (_interface != null)
            {
                return _interface.PeakWorkingSet64;
            }

            return _wrappedObject == null ? 0L : _wrappedObject.PeakWorkingSet64;
        }
    }

    public virtual long PeakVirtualMemorySize64
    {
        get
        {
            if (_interface != null)
            {
                return _interface.PeakVirtualMemorySize64;
            }

            return _wrappedObject == null ? 0L : _wrappedObject.PeakVirtualMemorySize64;
        }
    }

    public virtual bool PriorityBoostEnabled
    {
        get
        {
            if (_interface != null)
            {
                return _interface.PriorityBoostEnabled;
            }

            return _wrappedObject is { PriorityBoostEnabled: true };
        }
        set
        {
            if (_interface != null)
            {
                _interface.PriorityBoostEnabled = value;
            }
            else
            {
                if (_wrappedObject == null)
                {
                    return;
                }

                _wrappedObject.PriorityBoostEnabled = value;
            }
        }
    }

    public virtual ProcessPriorityClass PriorityClass
    {
        get
        {
            if (_interface != null)
            {
                return _interface.PriorityClass;
            }

            return _wrappedObject == null ? 0 : _wrappedObject.PriorityClass;
        }
        set
        {
            if (_interface != null)
            {
                _interface.PriorityClass = value;
            }
            else
            {
                if (_wrappedObject == null)
                {
                    return;
                }

                _wrappedObject.PriorityClass = value;
            }
        }
    }

    public virtual long PrivateMemorySize64
    {
        get
        {
            if (_interface != null)
            {
                return _interface.PrivateMemorySize64;
            }

            return _wrappedObject == null ? 0L : _wrappedObject.PrivateMemorySize64;
        }
    }

    public virtual IntPtr ProcessorAffinity
    {
        get
        {
            if (_interface != null)
            {
                return _interface.ProcessorAffinity;
            }

            return _wrappedObject == null ? IntPtr.Zero : _wrappedObject.ProcessorAffinity;
        }
        set
        {
            if (_interface != null)
            {
                _interface.ProcessorAffinity = value;
            }
            else
            {
                if (_wrappedObject == null)
                {
                    return;
                }

                _wrappedObject.ProcessorAffinity = value;
            }
        }
    }

    public virtual int SessionId
    {
        get
        {
            if (_interface != null)
            {
                return _interface.SessionId;
            }

            return _wrappedObject == null ? 0 : _wrappedObject.SessionId;
        }
    }

    public virtual ProcessStartInfo? StartInfo
    {
        get
        {
            if (_interface != null)
            {
                return _interface.StartInfo;
            }

            return _wrappedObject == null ? null : _wrappedObject.StartInfo;
        }
        set
        {
            if (_interface != null)
            {
                _interface.StartInfo = value;
            }
            else
            {
                if (_wrappedObject == null)
                {
                    return;
                }

                if (value != null)
                {
                    _wrappedObject.StartInfo = value;
                }
            }
        }
    }

    public virtual ProcessThreadCollection? Threads
    {
        get
        {
            if (_interface != null)
            {
                return _interface.Threads;
            }

            return _wrappedObject == null ? null : _wrappedObject.Threads;
        }
    }

    public virtual int HandleCount
    {
        get
        {
            if (_interface != null)
            {
                return _interface.HandleCount;
            }

            return _wrappedObject == null ? 0 : _wrappedObject.HandleCount;
        }
    }

    public virtual long VirtualMemorySize64
    {
        get
        {
            if (_interface != null)
            {
                return _interface.VirtualMemorySize64;
            }

            return _wrappedObject == null ? 0L : _wrappedObject.VirtualMemorySize64;
        }
    }

    public virtual bool EnableRaisingEvents
    {
        get
        {
            if (_interface != null)
            {
                return _interface.EnableRaisingEvents;
            }

            return _wrappedObject is { EnableRaisingEvents: true };
        }
        set
        {
            if (_interface != null)
            {
                _interface.EnableRaisingEvents = value;
            }
            else
            {
                if (_wrappedObject == null)
                {
                    return;
                }

                _wrappedObject.EnableRaisingEvents = value;
            }
        }
    }

    public virtual StreamWriter? StandardInput
    {
        get
        {
            if (_interface != null)
            {
                return _interface.StandardInput;
            }

            return _wrappedObject == null ? null : _wrappedObject.StandardInput;
        }
    }

    public virtual StreamReader? StandardOutput
    {
        get
        {
            if (_interface != null)
            {
                return _interface.StandardOutput;
            }

            return _wrappedObject == null ? null : _wrappedObject.StandardOutput;
        }
    }

    public virtual StreamReader? StandardError
    {
        get
        {
            if (_interface != null)
            {
                return _interface.StandardError;
            }

            return _wrappedObject == null ? null : _wrappedObject.StandardError;
        }
    }

    public virtual long WorkingSet64
    {
        get
        {
            if (_interface != null)
            {
                return _interface.WorkingSet64;
            }

            return _wrappedObject == null ? 0L : _wrappedObject.WorkingSet64;
        }
    }

    public virtual ISynchronizeInvoke? SynchronizingObject
    {
        get
        {
            if (_interface != null)
            {
                return _interface.SynchronizingObject;
            }

            return _wrappedObject == null ? null : _wrappedObject.SynchronizingObject;
        }
        set
        {
            if (_interface != null)
            {
                _interface.SynchronizingObject = value;
            }
            else
            {
                if (_wrappedObject == null)
                {
                    return;
                }

                _wrappedObject.SynchronizingObject = value;
            }
        }
    }

    public virtual ProcessModule? MainModule
    {
        get
        {
            if (_interface != null)
            {
                return _interface.MainModule;
            }

            return _wrappedObject == null ? null : _wrappedObject.MainModule;
        }
    }

    public virtual TimeSpan PrivilegedProcessorTime
    {
        get
        {
            if (_interface != null)
            {
                return _interface.PrivilegedProcessorTime;
            }

            return _wrappedObject == null ? new TimeSpan() : _wrappedObject.PrivilegedProcessorTime;
        }
    }

    public virtual TimeSpan TotalProcessorTime
    {
        get
        {
            if (_interface != null)
            {
                return _interface.TotalProcessorTime;
            }

            return _wrappedObject == null ? new TimeSpan() : _wrappedObject.TotalProcessorTime;
        }
    }

    public virtual TimeSpan UserProcessorTime
    {
        get
        {
            if (_interface != null)
            {
                return _interface.UserProcessorTime;
            }

            return _wrappedObject == null ? new TimeSpan() : _wrappedObject.UserProcessorTime;
        }
    }

    public virtual string? ProcessName
    {
        get
        {
            if (_interface != null)
            {
                return _interface.ProcessName;
            }

            return _wrappedObject == null ? null : _wrappedObject.ProcessName;
        }
    }

    public virtual IntPtr MainWindowHandle
    {
        get
        {
            if (_interface != null)
            {
                return _interface.MainWindowHandle;
            }

            return _wrappedObject == null ? IntPtr.Zero : _wrappedObject.MainWindowHandle;
        }
    }

    public virtual string? MainWindowTitle
    {
        get
        {
            if (_interface != null)
            {
                return _interface.MainWindowTitle;
            }

            return _wrappedObject == null ? null : _wrappedObject.MainWindowTitle;
        }
    }

    public virtual bool Responding
    {
        get
        {
            if (_interface != null)
            {
                return _interface.Responding;
            }

            return _wrappedObject is { Responding: true };
        }
    }

    public virtual ISite? Site
    {
        get
        {
            if (_interface != null)
            {
                return _interface.Site;
            }

            return _wrappedObject == null ? null : _wrappedObject.Site;
        }
        set
        {
            if (_interface != null)
            {
                _interface.Site = value;
            }
            else
            {
                if (_wrappedObject == null)
                {
                    return;
                }

                _wrappedObject.Site = value;
            }
        }
    }

    public virtual IContainer? Container
    {
        get
        {
            if (_interface != null)
            {
                return _interface.Container;
            }

            return _wrappedObject == null ? null : _wrappedObject.Container;
        }
    }

    public virtual IProcess CreateWrappedInstance(Process objectToWrap)
    {
        return new ProcessWrapper(objectToWrap);
    }

    public virtual bool CloseMainWindow()
    {
        if (_interface != null)
        {
            return _interface.CloseMainWindow();
        }

        return _wrappedObject != null && _wrappedObject.CloseMainWindow();
    }

    public virtual bool WaitForInputIdle()
    {
        if (_interface != null)
        {
            return _interface.WaitForInputIdle();
        }

        return _wrappedObject != null && _wrappedObject.WaitForInputIdle();
    }

    public virtual bool WaitForInputIdle(int milliseconds)
    {
        if (_interface != null)
        {
            return _interface.WaitForInputIdle(milliseconds);
        }

        return _wrappedObject != null && _wrappedObject.WaitForInputIdle(milliseconds);
    }

    public virtual void Close()
    {
        if (_interface != null)
        {
            _interface.Close();
        }
        else
        {
            if (_wrappedObject == null)
            {
                return;
            }

            _wrappedObject.Close();
        }
    }

    public virtual Process GetProcessById(int processId, string machineName)
    {
        return _interface != null
            ? _interface.GetProcessById(processId, machineName)
            : Process.GetProcessById(processId, machineName);
    }

    public virtual Process GetProcessById(int processId)
    {
        return _interface != null ? _interface.GetProcessById(processId) : Process.GetProcessById(processId);
    }

    public virtual Process[] GetProcessesByName(string processName)
    {
        return _interface != null
            ? _interface.GetProcessesByName(processName)
            : Process.GetProcessesByName(processName);
    }

    public virtual Process[] GetProcesses()
    {
        return _interface != null ? _interface.GetProcesses() : Process.GetProcesses();
    }

    public virtual Process[] GetProcesses(string machineName)
    {
        return _interface != null ? _interface.GetProcesses(machineName) : Process.GetProcesses(machineName);
    }

    public virtual Process GetCurrentProcess()
    {
        return _interface != null ? _interface.GetCurrentProcess() : Process.GetCurrentProcess();
    }

    public virtual void Refresh()
    {
        if (_interface != null)
        {
            _interface.Refresh();
        }
        else
        {
            if (_wrappedObject == null)
            {
                return;
            }

            _wrappedObject.Refresh();
        }
    }

    public virtual bool Start()
    {
        if (_interface != null)
        {
            return _interface.Start();
        }

        return _wrappedObject != null && _wrappedObject.Start();
    }

    public Process Start(string fileName, string arguments, string userName, SecureString password, string domain)
    {
        throw new NotImplementedException();
    }

    public virtual Process? Start(string fileName)
    {
        return _interface != null ? _interface.Start(fileName) : Process.Start(fileName);
    }

    public virtual Process? Start(string fileName, string arguments)
    {
        return _interface != null ? _interface.Start(fileName, arguments) : Process.Start(fileName, arguments);
    }

    public virtual Process? Start(ProcessStartInfo startInfo)
    {
        return _interface != null ? _interface.Start(startInfo) : Process.Start(startInfo);
    }

    public new virtual string? ToString()
    {
        if (_interface != null)
        {
            return _interface.ToString();
        }

        return _wrappedObject == null ? null : _wrappedObject.ToString();
    }

    public virtual void WaitForExit()
    {
        if (_interface != null)
        {
            _interface.WaitForExit();
        }
        else
        {
            if (_wrappedObject == null)
            {
                return;
            }

            _wrappedObject.WaitForExit();
        }
    }

    public virtual bool WaitForExit(int milliseconds)
    {
        if (_interface != null)
        {
            return _interface.WaitForExit(milliseconds);
        }

        return _wrappedObject != null && _wrappedObject.WaitForExit(milliseconds);
    }

    public virtual void BeginOutputReadLine()
    {
        if (_interface != null)
        {
            _interface.BeginOutputReadLine();
        }
        else
        {
            if (_wrappedObject == null)
            {
                return;
            }

            _wrappedObject.BeginOutputReadLine();
        }
    }

    public virtual void BeginErrorReadLine()
    {
        if (_interface != null)
        {
            _interface.BeginErrorReadLine();
        }
        else
        {
            if (_wrappedObject == null)
            {
                return;
            }

            _wrappedObject.BeginErrorReadLine();
        }
    }

    public virtual void CancelOutputRead()
    {
        if (_interface != null)
        {
            _interface.CancelOutputRead();
        }
        else
        {
            if (_wrappedObject == null)
            {
                return;
            }

            _wrappedObject.CancelOutputRead();
        }
    }

    public virtual void CancelErrorRead()
    {
        if (_interface != null)
        {
            _interface.CancelErrorRead();
        }
        else
        {
            if (_wrappedObject == null)
            {
                return;
            }

            _wrappedObject.CancelErrorRead();
        }
    }

    public virtual Process[] GetProcessesByName(string processName, string machineName)
    {
        return _interface != null
            ? _interface.GetProcessesByName(processName, machineName)
            : Process.GetProcessesByName(processName, machineName);
    }

    public virtual Process? Start(
        string fileName,
        string userName,
        SecureString password,
        string domain)
    {
        return _interface != null
            ? _interface.Start(fileName, userName, password, domain)
            : Process.Start(fileName, userName, password, domain);
    }

    public virtual void EnterDebugMode()
    {
        if (_interface != null)
        {
            _interface.EnterDebugMode();
        }
        else
        {
            Process.EnterDebugMode();
        }
    }

    public virtual void LeaveDebugMode()
    {
        if (_interface != null)
        {
            _interface.LeaveDebugMode();
        }
        else
        {
            Process.LeaveDebugMode();
        }
    }

    public virtual void Kill()
    {
        if (_interface != null)
        {
            _interface.Kill();
        }
        else
        {
            if (_wrappedObject == null)
            {
                return;
            }

            _wrappedObject.Kill();
        }
    }

    public virtual void Dispose()
    {
        if (_interface != null)
        {
            _interface.Dispose();
        }
        else
        {
            if (_wrappedObject == null)
            {
                return;
            }

            _wrappedObject.Dispose();
            GC.SuppressFinalize(_wrappedObject);
        }
    }

    public IProcess CreateWrappedObject(Process process)
    {
        return new ProcessWrapper(process);
    }

    public static implicit operator ProcessWrapper(Process value)
    {
        return new ProcessWrapper(value);
    }
}