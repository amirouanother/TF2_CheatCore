namespace TF2Revamped.CheatCore.Features;

public class CritHack
{
    private Config _config;
    private Aimbot _aimbot;

    public CritHack(Config config, Aimbot aimbot)
    {
        _config = config;
        _aimbot = aimbot;
    }

    public void Run()
    {
        if (!_config.CritHackEnabled) return;
    }
}
