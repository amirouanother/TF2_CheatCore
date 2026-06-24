namespace TF2Revamped.CheatCore.Features;

public class Resolver
{
    private Config _config;

    public Resolver(Config config)
    {
        _config = config;
    }

    public void Run()
    {
        if (!_config.ResolverEnabled) return;
    }
}
