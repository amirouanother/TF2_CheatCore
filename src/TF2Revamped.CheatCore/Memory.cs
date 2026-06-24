using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TF2Revamped.CheatCore;

public static unsafe class Memory
{
    private static Process _process;
    private static IntPtr _baseAddress;
    private static bool _initialized;

    public static bool IsAttached => _initialized && _process != null && !_process.HasExited;
    public static IntPtr BaseAddress => _baseAddress;
    public static Process Process => _process;

    public static bool Attach()
    {
        var procs = Process.GetProcessesByName("tf_win64");
        if (procs.Length == 0) return false;

        _process = procs[0];
        _baseAddress = _process.MainModule.BaseAddress;
        _initialized = true;
        return true;
    }

    public static void Detach()
    {
        _initialized = false;
        _process = null;
    }

    public static T Read<T>(IntPtr address) where T : unmanaged
    {
        return *(T*)address;
    }

    public static void Write<T>(IntPtr address, T value) where T : unmanaged
    {
        *(T*)address = value;
    }

    public static int ReadInt(IntPtr address) => Read<int>(address);
    public static float ReadFloat(IntPtr address) => Read<float>(address);
    public static bool ReadBool(IntPtr address) => ReadInt(address) != 0;

    public static void WriteInt(IntPtr address, int value) => Write(address, value);
    public static void WriteFloat(IntPtr address, float value) => Write(address, value);
    public static void WriteBool(IntPtr address, bool value) => Write(address, value ? 1 : 0);

    public static IntPtr ReadPtr(IntPtr address)
    {
        if (IntPtr.Size == 8)
            return (IntPtr)Read<long>(address);
        return (IntPtr)Read<int>(address);
    }

    public static string ReadString(IntPtr address, int maxLength = 256)
    {
        if (address == IntPtr.Zero) return "";
        var bytes = new byte[maxLength];
        Marshal.Copy(address, bytes, 0, maxLength);
        int len = Array.IndexOf(bytes, (byte)0);
        if (len < 0) len = maxLength;
        return System.Text.Encoding.UTF8.GetString(bytes, 0, len);
    }

    public static Vector3 ReadVector3(IntPtr address)
    {
        return new Vector3
        {
            X = ReadFloat(address),
            Y = ReadFloat(address + 4),
            Z = ReadFloat(address + 8)
        };
    }

    public static void WriteVector3(IntPtr address, Vector3 value)
    {
        WriteFloat(address, value.X);
        WriteFloat(address + 4, value.Y);
        WriteFloat(address + 8, value.Z);
    }

    public static void WriteBytes(IntPtr address, byte[] data)
    {
        Marshal.Copy(data, 0, address, data.Length);
    }

    public static byte[] ReadBytes(IntPtr address, int size)
    {
        var buf = new byte[size];
        Marshal.Copy(address, buf, 0, size);
        return buf;
    }

    public static IntPtr GetModuleBase(string moduleName)
    {
        if (_process == null || _process.HasExited) return IntPtr.Zero;
        foreach (ProcessModule mod in _process.Modules)
        {
            if (mod.ModuleName.Equals(moduleName, StringComparison.OrdinalIgnoreCase))
                return mod.BaseAddress;
        }
        return IntPtr.Zero;
    }

    public static IntPtr GetProcAddress(string moduleName, string procName)
    {
        IntPtr mod = GetModuleBase(moduleName);
        if (mod == IntPtr.Zero) return IntPtr.Zero;
        return NativeMethods.GetProcAddress(mod, procName);
    }

    public static IntPtr FindPattern(IntPtr moduleBase, string pattern)
    {
        try
        {
            if (_process == null || _process.HasExited) return IntPtr.Zero;
            foreach (ProcessModule mod in _process.Modules)
            {
                if (mod.BaseAddress != moduleBase) continue;
                byte[] data = ReadBytes(moduleBase, mod.ModuleMemorySize);
                string[] bytes = pattern.Split(' ');
                for (int i = 0; i < data.Length - bytes.Length; i++)
                {
                    bool found = true;
                    for (int j = 0; j < bytes.Length; j++)
                    {
                        if (bytes[j] != "?" && bytes[j] != "??" &&
                            data[i + j] != Convert.ToByte(bytes[j], 16))
                        { found = false; break; }
                    }
                    if (found) return moduleBase + i;
                }
            }
        }
        catch { }
        return IntPtr.Zero;
    }

    public static IntPtr GetAbsoluteAddress(IntPtr address, int offset = 3, int instructionSize = 7)
    {
        int rel = ReadInt(address + offset);
        return address + instructionSize + rel;
    }
}
