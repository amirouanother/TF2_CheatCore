namespace TF2Revamped.CheatCore.Features;

public class EnginePrediction
{
    private Config _config;

    public EnginePrediction(Config config)
    {
        _config = config;
    }

    public void Run()
    {
        if (!_config.EnginePredictionEnabled) return;
    }
}
