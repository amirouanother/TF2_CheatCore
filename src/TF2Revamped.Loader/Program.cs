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
        Console.Title = "TF2 Revamped Loader";
        Console.WriteLine("[TF2 Revamped] Waiting for TF2 (tf_win64)...");

        Process tf2 = null;
        while (tf2 == null)
        {
            var procs = Process.GetProcessesByName("tf_win64");
            if (procs.Length > 0)
                tf2 = procs[0];
            else
                System.Threading.Thread.Sleep(1000);
        }

        Console.WriteLine($"[TF2 Revamped] Found TF2 (PID: {tf2.Id}). Injecting...");

        string cheatDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        string cheatDll = Path.Combine(cheatDir, "TF2Revamped.CheatCore.dll");

        if (!File.Exists(cheatDll))
        {
            Console.Error.WriteLine($"[TF2 Revamped] ERROR: Cheat DLL not found at: {cheatDll}");
            Console.ReadKey();
            return;
        }

        try
        {
            RemoteHooking.Inject(
                tf2.Id,
                "TF2Revamped",
                cheatDll,
                null
            );
            Console.WriteLine("[TF2 Revamped] Injection successful! Cheat running inside TF2.");
            Console.WriteLine("[TF2 Revamped] Press INSERT in-game to toggle menu.");
            Console.WriteLine("[TF2 Revamped] Press END to panic (disable all features).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[TF2 Revamped] Injection failed: {ex.Message}");
            Console.ReadKey();
            return;
        }

        tf2.WaitForExit();
        Console.WriteLine("[TF2 Revamped] TF2 exited. Press any key to close...");
        Console.ReadKey();
    }
}
