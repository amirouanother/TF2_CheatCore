using System;

namespace TF2Revamped.CheatCore.Features;

public class Aimbot
{
    private Config _config;

    public Aimbot(Config config)
    {
        _config = config;
    }

    public void Run()
    {
        if (!_config.AimbotEnabled) return;
    }
}
