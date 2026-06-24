namespace TF2Revamped.CheatCore.Features;

public class Visuals
{
    private Config _config;
    private Aimbot _aimbot;

    public Visuals(Config config, Aimbot aimbot)
    {
        _config = config;
        _aimbot = aimbot;
    }

    public void Run()
    {
        if (!_config.VisualsEnabled) return;
    }
}
