using System;
using System.Runtime.InteropServices;
using SharpDX.Direct3D9;

namespace TF2Revamped.CheatCore;

public unsafe class D3D9Hook : IDisposable
{
    private const int D3D9_PRESENT_INDEX = 17;
    private const int D3D9_RESET_INDEX = 16;

    private delegate int PresentDelegate(IntPtr device, IntPtr sourceRect, IntPtr destRect, IntPtr destWindowOverride, IntPtr dirtyRegion);
    private delegate int ResetDelegate(IntPtr device, IntPtr presentParameters);

    private static IntPtr _originalPresent;
    private static IntPtr _originalReset;
    private static PresentDelegate _hookPresent;
    private static ResetDelegate _hookReset;
    private static IntPtr _vtablePtr;

    private Renderer _renderer;
    private Config _config;
    private Input _input;
    private PanicHandler _panic;
    private bool _hooked;
    private Device _device;

    public D3D9Hook(Renderer renderer, Config config, Input input, PanicHandler panic)
    {
        _renderer = renderer;
        _config = config;
        _input = input;
        _panic = panic;
    }

    public void Install()
    {
        if (_hooked) return;

        IntPtr d3d9Mod = NativeMethods.GetModuleHandle("d3d9.dll");
        if (d3d9Mod == IntPtr.Zero) return;

        var d3dCreate = Marshal.GetDelegateForFunctionPointer<Direct3DCreate9Delegate>(
            NativeMethods.GetProcAddress(d3d9Mod, "Direct3DCreate9"));

        IntPtr d3dPtr = d3dCreate(32);
        if (d3dPtr == IntPtr.Zero) return;

        IntPtr hWnd = NativeMethods.CreateWindowEx(0, "STATIC", "", 0, 0, 0, 100, 100,
            IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

        var presentParams = new PresentParameters
        {
            BackBufferWidth = 100,
            BackBufferHeight = 100,
            DeviceWindowHandle = hWnd,
            Windowed = true,
            SwapEffect = SwapEffect.Discard,
            PresentationInterval = PresentInterval.Default
        };

        var d3d = new Direct3D(d3dPtr);
        using var tempDevice = new Device(d3d, 0, DeviceType.Hardware, hWnd,
            CreateFlags.HardwareVertexProcessing, presentParams);
        IntPtr devicePtr = tempDevice.NativePointer;

        _vtablePtr = *(IntPtr*)devicePtr;

        _originalPresent = Marshal.ReadIntPtr((IntPtr)((byte*)_vtablePtr + D3D9_PRESENT_INDEX * IntPtr.Size));
        _originalReset = Marshal.ReadIntPtr((IntPtr)((byte*)_vtablePtr + D3D9_RESET_INDEX * IntPtr.Size));

        _hookPresent = HookedPresent;
        _hookReset = HookedReset;

        uint oldProtect;
        NativeMethods.VirtualProtect((IntPtr)((byte*)_vtablePtr + D3D9_PRESENT_INDEX * IntPtr.Size),
            new IntPtr(IntPtr.Size), 0x40, out oldProtect);
        Marshal.WriteIntPtr((IntPtr)((byte*)_vtablePtr + D3D9_PRESENT_INDEX * IntPtr.Size),
            Marshal.GetFunctionPointerForDelegate(_hookPresent));
        NativeMethods.VirtualProtect((IntPtr)((byte*)_vtablePtr + D3D9_PRESENT_INDEX * IntPtr.Size),
            new IntPtr(IntPtr.Size), oldProtect, out _);

        NativeMethods.VirtualProtect((IntPtr)((byte*)_vtablePtr + D3D9_RESET_INDEX * IntPtr.Size),
            new IntPtr(IntPtr.Size), 0x40, out oldProtect);
        Marshal.WriteIntPtr((IntPtr)((byte*)_vtablePtr + D3D9_RESET_INDEX * IntPtr.Size),
            Marshal.GetFunctionPointerForDelegate(_hookReset));
        NativeMethods.VirtualProtect((IntPtr)((byte*)_vtablePtr + D3D9_RESET_INDEX * IntPtr.Size),
            new IntPtr(IntPtr.Size), oldProtect, out _);

        tempDevice.Dispose();
        d3d.Dispose();
        NativeMethods.DestroyWindow(hWnd);
        _hooked = true;
    }

    private int HookedPresent(IntPtr devicePtr, IntPtr sourceRect, IntPtr destRect, IntPtr destWindowOverride, IntPtr dirtyRegion)
    {
        if (_device == null)
        {
            Marshal.AddRef(devicePtr);
            _device = new Device(devicePtr);
            _renderer.SetDevice(_device);
        }

        if (!_panic.IsPanicked)
        {
            _panic.Check();

            bool menuToggle = _input.WasMenuPressed(_config.MenuKey);
            if (menuToggle) _config.MenuVisible = !_config.MenuVisible;

            if (_config.MenuVisible)
                _renderer.DrawMenu(_config);
        }

        return CallOriginalPresent(devicePtr, sourceRect, destRect, destWindowOverride, dirtyRegion);
    }

    private int HookedReset(IntPtr devicePtr, IntPtr presentParameters)
    {
        _renderer.OnLostDevice();
        if (_device != null)
        {
            _device.Dispose();
            _device = null;
        }

        int result = CallOriginalReset(devicePtr, presentParameters);

        if (result >= 0)
        {
            Marshal.AddRef(devicePtr);
            _device = new Device(devicePtr);
            _renderer.OnResetDevice(_device);
        }
        return result;
    }

    private static int CallOriginalPresent(IntPtr device, IntPtr src, IntPtr dest, IntPtr hwnd, IntPtr dirty)
    {
        var original = Marshal.GetDelegateForFunctionPointer<PresentDelegate>(_originalPresent);
        return original(device, src, dest, hwnd, dirty);
    }

    private static int CallOriginalReset(IntPtr device, IntPtr pp)
    {
        var original = Marshal.GetDelegateForFunctionPointer<ResetDelegate>(_originalReset);
        return original(device, pp);
    }

    public void Uninstall()
    {
        if (!_hooked || _vtablePtr == IntPtr.Zero) return;
        uint oldProtect;
        NativeMethods.VirtualProtect((IntPtr)((byte*)_vtablePtr + D3D9_PRESENT_INDEX * IntPtr.Size),
            new IntPtr(IntPtr.Size), 0x40, out oldProtect);
        Marshal.WriteIntPtr((IntPtr)((byte*)_vtablePtr + D3D9_PRESENT_INDEX * IntPtr.Size), _originalPresent);
        NativeMethods.VirtualProtect((IntPtr)((byte*)_vtablePtr + D3D9_PRESENT_INDEX * IntPtr.Size),
            new IntPtr(IntPtr.Size), oldProtect, out _);
        _hooked = false;
    }

    public void Dispose()
    {
        Uninstall();
        _device?.Dispose();
    }

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr Direct3DCreate9Delegate(int sdkVersion);
}
