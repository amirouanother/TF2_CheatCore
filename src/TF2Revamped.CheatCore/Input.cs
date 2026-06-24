using System.Runtime.InteropServices;

namespace TF2Revamped.CheatCore;

public class Input
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private bool _prevMenuKey;
    private bool _prevPanicKey;

    public bool WasMenuPressed(int menuKey)
    {
        bool down = (GetAsyncKeyState(menuKey) & 0x8000) != 0;
        bool result = down && !_prevMenuKey;
        _prevMenuKey = down;
        return result;
    }

    public bool WasPanicPressed(int panicKey)
    {
        bool down = (GetAsyncKeyState(panicKey) & 0x8000) != 0;
        bool result = down && !_prevPanicKey;
        _prevPanicKey = down;
        return result;
    }

    public bool IsKeyDown(int key)
    {
        return (GetAsyncKeyState(key) & 0x8000) != 0;
    }
}
