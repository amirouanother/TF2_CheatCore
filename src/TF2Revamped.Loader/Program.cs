using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using EasyHook;

namespace TF2Revamped.Loader;

internal static class Program
{
    private static void Main()
    {
        Console.Title = "CheatCore Loader";
        Console.WriteLine("[CheatCore] Waiting for TF2 (tf_win64)...");

        Process tf2 = null;
        while (tf2 == null)
        {
            var procs = Process.GetProcessesByName("tf_win64");
            if (procs.Length > 0)
                tf2 = procs[0];
            else
                System.Threading.Thread.Sleep(1000);
        }

        Console.WriteLine($"[CheatCore] Found TF2 (PID: {tf2.Id}). Injecting...");

        string cheatDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        string cheatDll = Path.Combine(cheatDir, "TF2Revamped.CheatCore.dll");

        if (!File.Exists(cheatDll))
        {
            Console.Error.WriteLine($"[CheatCore] ERROR: Cheat DLL not found at: {cheatDll}");
            Console.ReadKey();
            return;
        }

        try
        {
            RemoteHooking.Inject(
                tf2.Id,
                cheatDll,
                null,
                null
            );
            Console.WriteLine("[CheatCore] Injection successful! Cheat running inside TF2.");
            Console.WriteLine("[CheatCore] Press INSERT in-game to toggle menu.");
            Console.WriteLine("[CheatCore] Press END to panic (disable all features).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[CheatCore] Injection failed: {ex.Message}");
            Console.ReadKey();
            return;
        }

        tf2.WaitForExit();
        Console.WriteLine("[CheatCore] TF2 exited. Press any key to close...");
        Console.ReadKey();
    }
}
