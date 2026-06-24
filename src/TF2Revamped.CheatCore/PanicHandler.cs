using System;

namespace TF2Revamped.CheatCore;

public class PanicHandler : IDisposable
{
    private Config _config;
    public bool IsPanicked { get; private set; }

    public PanicHandler(Config config)
    {
        _config = config;
    }

    public void Check()
    {
        if (_config.PanicKey == 0) return;
        var input = new Input();
        if (input.WasPanicPressed(_config.PanicKey))
        {
            IsPanicked = !IsPanicked;
            InGameConsole.Write(IsPanicked
                ? "PANIC MODE ACTIVE - All features disabled"
                : "Panic mode deactivated");
        }
    }

    public void Dispose()
    {
        _config = null;
    }
}
