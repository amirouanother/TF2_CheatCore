using System;
using System.Threading;
using TF2Revamped.CheatCore.Features;

namespace TF2Revamped.CheatCore;

public class CheatEngine : IDisposable
{
    private Config _config;
    private D3D9Hook _d3dHook;
    private Renderer _renderer;
    private Input _input;
    private PanicHandler _panic;

    private Aimbot _aimbot;
    private Visuals _visuals;
    private Misc _misc;
    private Backtrack _backtrack;
    private CritHack _critHack;
    private EnginePrediction _enginePred;
    private Resolver _resolver;
    private NetworkFix _networkFix;
    private SpectatorList _spectatorList;

    private Thread _logicThread;
    private volatile bool _running;

    public void Initialize()
    {
        _config = Config.Load();
        Offsets.Initialize();
        Memory.Attach();
        InGameConsole.Initialize();

        _input = new Input();
        _panic = new PanicHandler(_config);
        _renderer = new Renderer();

        _aimbot = new Aimbot(_config);
        _visuals = new Visuals(_config, _aimbot);
        _misc = new Misc(_config, _aimbot);
        _backtrack = new Backtrack(_config, _aimbot);
        _critHack = new CritHack(_config, _aimbot);
        _enginePred = new EnginePrediction(_config);
        _resolver = new Resolver(_config);
        _networkFix = new NetworkFix(_config);
        _spectatorList = new SpectatorList();

        _d3dHook = new D3D9Hook(_renderer, _config, _input, _panic);
        _d3dHook.Install();

        VACBypass.Initialize();

        _running = true;
        _logicThread = new Thread(LogicLoop) { IsBackground = true };
        _logicThread.Start();

        InGameConsole.Write("TF2 Revamped v2.0 loaded.");
    }

    private void LogicLoop()
    {
        int tick = 0;
        while (_running)
        {
            try
            {
                if (!Memory.IsAttached || _panic.IsPanicked)
                {
                    Thread.Sleep(100);
                    continue;
                }

                tick++;
                bool slowTick = tick % 3 == 0;

                if (_config.AimbotEnabled) _aimbot.Run();
                if (_config.VisualsEnabled && slowTick) _visuals.Run();
                if (_config.MiscEnabled) _misc.Run();
                if (_config.BacktrackEnabled && slowTick) _backtrack.Run();
                if (_config.CritHackEnabled) _critHack.Run();
                if (_config.EnginePredictionEnabled && slowTick) _enginePred.Run();
                if (_config.ResolverEnabled) _resolver.Run();
                if (_config.NetworkFixEnabled) _networkFix.Run();
                if (slowTick) _spectatorList.Update();

                if (tick % 10 == 0) InGameConsole.FlushQueue();
            }
            catch { }

            Thread.Sleep(15);
        }
    }

    public void Dispose()
    {
        _running = false;
        _d3dHook?.Uninstall();
        _renderer?.Dispose();
        _panic?.Dispose();
    }
}
