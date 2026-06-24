using System;
using System.Threading;
using EasyHook;

namespace TF2Revamped.CheatCore;

public class EntryPoint
{
    private static CheatEngine _engine;

    public static void Run(
        RemoteHooking.IContext context,
        string channelName)
    {
        try
        {
            _engine = new CheatEngine();
            _engine.Initialize();

            while (true)
                Thread.Sleep(1000);
        }
        catch (Exception ex)
        {
            try { _engine?.Dispose(); } catch { }
            NativeMethods.MessageBox(IntPtr.Zero,
                $"Cheat initialization failed:\n{ex}",
                "TF2 Revamped Error", 0);
        }
    }
}
