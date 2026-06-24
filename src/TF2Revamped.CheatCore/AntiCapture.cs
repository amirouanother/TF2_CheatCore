using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TF2Revamped.CheatCore;

public static class AntiCapture
{
    [DllImport("user32.dll")]
    private static extern bool SetWindowDisplayAffinity(IntPtr hwnd, uint dwAffinity);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, uint dwAttribute, ref int pvAttribute, uint cbAttribute);

    private const uint WDA_EXCLUDEFROMCAPTURE = 0x11;
    private const uint DWMWA_CLOAK = 14;

    private static bool _applied;

    public static void Apply()
    {
        if (_applied) return;

        try
        {
            var proc = Process.GetCurrentProcess();
            if (proc.MainWindowHandle != IntPtr.Zero)
            {
                SetWindowDisplayAffinity(proc.MainWindowHandle, WDA_EXCLUDEFROMCAPTURE);
                int cloak = 1;
                DwmSetWindowAttribute(proc.MainWindowHandle, DWMWA_CLOAK, ref cloak, sizeof(int));
            }
            _applied = true;
        }
        catch { }
    }

    public static void Remove()
    {
        if (!_applied) return;
        try
        {
            var proc = Process.GetCurrentProcess();
            if (proc.MainWindowHandle != IntPtr.Zero)
            {
                SetWindowDisplayAffinity(proc.MainWindowHandle, 0);
                int cloak = 0;
                DwmSetWindowAttribute(proc.MainWindowHandle, DWMWA_CLOAK, ref cloak, sizeof(int));
            }
            _applied = false;
        }
        catch { }
    }
}
