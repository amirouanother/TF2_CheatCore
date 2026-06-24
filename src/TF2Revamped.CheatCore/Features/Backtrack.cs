namespace TF2Revamped.CheatCore.Features;

public class Backtrack
{
    private Config _config;
    private Aimbot _aimbot;

    public Backtrack(Config config, Aimbot aimbot)
    {
        _config = config;
        _aimbot = aimbot;
    }

    public void Run()
    {
        if (!_config.BacktrackEnabled) return;
    }
}
