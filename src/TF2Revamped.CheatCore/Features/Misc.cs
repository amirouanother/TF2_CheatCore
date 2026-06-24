namespace TF2Revamped.CheatCore.Features;

public class Misc
{
    private Config _config;
    private Aimbot _aimbot;

    public Misc(Config config, Aimbot aimbot)
    {
        _config = config;
        _aimbot = aimbot;
    }

    public void Run()
    {
        if (!_config.MiscEnabled) return;
    }
}
