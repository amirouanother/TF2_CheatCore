using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace TF2Revamped.CheatCore;

public static class InGameConsole
{
    private static IntPtr _engineBase;
    private static IntPtr _cbufAddText;
    private static List<string> _messageQueue = new();
    private static bool _initialized;
    private static bool _initAttempted;

    public static void Initialize()
    {
        if (_initAttempted) return;
        _initAttempted = true;

        try
        {
            _engineBase = Memory.GetModuleBase("engine.dll");
            if (_engineBase == IntPtr.Zero) return;

            _cbufAddText = Memory.FindPattern(_engineBase,
                "55 8B EC 81 EC ? ? ? ? 53 56 57 8D BD ? ? ? ? B9 ? ? ? ? 33 C0 F3 AB 8B 45 08");
            if (_cbufAddText != IntPtr.Zero)
                _initialized = true;
        }
        catch { }
    }

    public static void Write(string message)
    {
        if (!_initialized || !Memory.IsAttached)
        {
            _messageQueue.Add(message);
            return;
        }

        try
        {
            string formatted = $"[TF2Rev] {message}\n\0";
            IntPtr allocated = NativeMethods.VirtualAllocEx(
                Process.GetCurrentProcess().Handle,
                IntPtr.Zero, (uint)formatted.Length * 2, 0x1000, 0x04);
            if (allocated != IntPtr.Zero)
            {
                byte[] data = Encoding.Unicode.GetBytes(formatted);
                Marshal.Copy(data, 0, allocated, data.Length);
                IntPtr hThread = NativeMethods.CreateRemoteThread(
                    Process.GetCurrentProcess().Handle,
                    IntPtr.Zero, 0, _cbufAddText, allocated, 0, IntPtr.Zero);
                if (hThread != IntPtr.Zero)
                    NativeMethods.CloseHandle(hThread);
                NativeMethods.VirtualFreeEx(
                    Process.GetCurrentProcess().Handle,
                    allocated, 0, 0x8000);
            }
        }
        catch { }
    }

    public static void FlushQueue()
    {
        if (!_initialized) return;
        foreach (string msg in _messageQueue)
            Write(msg);
        _messageQueue.Clear();
    }

    public static void EnableDeveloper()
    {
        if (!Memory.IsAttached) return;
        IntPtr engineBase = Memory.GetModuleBase("engine.dll");
        if (engineBase == IntPtr.Zero) return;

        byte[] patch = new byte[] { 0xB0, 0x01, 0xC3 };
        IntPtr pattern = Memory.FindPattern(engineBase,
            "80 3D ? ? ? ? ? 74 ? A1 ? ? ? ? 8B 48 1C");
        if (pattern != IntPtr.Zero)
            Memory.WriteBytes(pattern, patch);
    }
}
