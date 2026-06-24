namespace TF2Revamped.CheatCore.Features;

public class NetworkFix
{
    private Config _config;

    public NetworkFix(Config config)
    {
        _config = config;
    }

    public void Run()
    {
        if (!_config.NetworkFixEnabled) return;
    }
}
