using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TF2Revamped.CheatCore;

public static class VACBypass
{
    [DllImport("ntdll.dll", SetLastError = true)]
    private static extern int NtSetInformationProcess(IntPtr hProcess, int infoClass, ref int info, int length);

    [DllImport("ntdll.dll", SetLastError = true)]
    private static extern int NtSetInformationThread(IntPtr hThread, int infoClass, ref int info, int length);

    [DllImport("kernel32.dll")]
    private static extern IntPtr OpenThread(uint dwDesiredAccess, bool bInheritHandle, uint dwThreadId);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr hObject);

    private const int ProcessDebugFlags = 31;
    private const int ThreadHideFromDebugger = 0x11;
    private const uint THREAD_ALL_ACCESS = 0x1F03FF;

    public static bool HideFromDebugger()
    {
        try
        {
            int flags = 1;
            return NtSetInformationProcess(
                Process.GetCurrentProcess().Handle,
                ProcessDebugFlags, ref flags, sizeof(int)) == 0;
        }
        catch { return false; }
    }

    public static bool HideAllThreads()
    {
        try
        {
            var proc = Process.GetCurrentProcess();
            foreach (ProcessThread thread in proc.Threads)
            {
                try
                {
                    IntPtr hThread = OpenThread(THREAD_ALL_ACCESS, false, (uint)thread.Id);
                    if (hThread != IntPtr.Zero)
                    {
                        int info = 0;
                        NtSetInformationThread(hThread, ThreadHideFromDebugger, ref info, sizeof(int));
                        CloseHandle(hThread);
                    }
                }
                catch { }
            }
            return true;
        }
        catch { return false; }
    }

    public static void Initialize()
    {
        HideFromDebugger();
        HideAllThreads();
    }
}
