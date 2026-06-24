using System;
using System.IO;
using System.Text.Json;

namespace TF2Revamped.CheatCore;

public class Config
{
    public bool AimbotEnabled { get; set; } = false;
    public bool AimbotHitscan { get; set; } = true;
    public bool AimbotProjectile { get; set; } = true;
    public bool AimbotMelee { get; set; } = true;
    public float AimbotFOV { get; set; } = 90f;
    public float AimbotSmoothing { get; set; } = 5f;
    public bool AimbotAutoShoot { get; set; } = false;
    public bool AimbotAutoBackstab { get; set; } = true;
    public bool AimbotAutoDetonate { get; set; } = true;
    public bool AimbotAutoAirblast { get; set; } = false;
    public bool AimbotAutoHeal { get; set; } = false;
    public bool AimbotPrediction { get; set; } = true;
    public int AimbotHitbox { get; set; } = 0;
    public bool AimbotIgnoreCloaked { get; set; } = true;
    public bool AimbotIgnoreInvuln { get; set; } = true;
    public bool AimbotSilent { get; set; } = false;
    public bool AimbotLegit { get; set; } = false;

    public bool VisualsEnabled { get; set; } = false;
    public bool ESPBox { get; set; } = true;
    public bool ESPHealth { get; set; } = true;
    public bool ESPName { get; set; } = true;
    public bool ESPDistance { get; set; } = false;
    public bool ESPClass { get; set; } = true;
    public bool ESPWeapon { get; set; } = false;
    public bool ESPGlow { get; set; } = true;
    public bool ESPChams { get; set; } = false;
    public bool ESPSnaplines { get; set; } = true;
    public bool ESPVisibilityCheck { get; set; } = true;
    public bool ESPTeamOnly { get; set; } = false;
    public bool ESPDormant { get; set; } = false;
    public int ESPMaxDistance { get; set; } = 2000;
    public bool ESPBoxCorner { get; set; } = false;
    public bool ESPBones { get; set; } = false;
    public bool ESPAmmo { get; set; } = false;
    public bool ESPUbercharge { get; set; } = false;
    public bool ESPCritical { get; set; } = false;

    public bool MiscEnabled { get; set; } = false;
    public bool MiscBunnyhop { get; set; } = false;
    public bool MiscAutoStrafe { get; set; } = false;
    public bool MiscAutoJump { get; set; } = true;
    public bool MiscAutoRocketJump { get; set; } = false;
    public bool MiscAntiAFK { get; set; } = false;
    public bool MiscThirdPerson { get; set; } = false;
    public float MiscThirdPersonDist { get; set; } = 150f;
    public bool MiscNoFlash { get; set; } = false;
    public bool MiscRadar { get; set; } = false;
    public bool MiscCrits { get; set; } = false;
    public bool MiscNoPush { get; set; } = false;
    public bool InstantRespawn { get; set; } = false;
    public bool AutoVote { get; set; } = false;
    public bool AutoQueue { get; set; } = false;
    public bool Speedhack { get; set; } = false;
    public float SpeedhackAmount { get; set; } = 1.5f;

    public bool BacktrackEnabled { get; set; } = false;
    public int BacktrackTicks { get; set; } = 14;
    public bool BacktrackLerp { get; set; } = true;

    public bool CritHackEnabled { get; set; } = false;
    public bool CritHackForce { get; set; } = true;
    public bool CritHackNoCrit { get; set; } = false;
    public bool CritHackAlwaysCrit { get; set; } = false;

    public bool AntiCheatCompat { get; set; } = true;
    public bool ConVarSpoof { get; set; } = true;
    public bool AntiScreenshot { get; set; } = false;

    public bool AntiAimEnabled { get; set; } = false;
    public int AntiAimPitch { get; set; } = 0;
    public int AntiAimYaw { get; set; } = 0;
    public bool FakeLag { get; set; } = false;
    public int FakeLagAmount { get; set; } = 7;

    public bool EnginePredictionEnabled { get; set; } = true;
    public bool ResolverEnabled { get; set; } = false;
    public bool NetworkFixEnabled { get; set; } = true;

    public int MenuKey { get; set; } = 45;
    public int PanicKey { get; set; } = 35;

    public bool MenuVisible { get; set; } = true;
    public int ActiveTab { get; set; } = 0;

    private static string GetPath()
    {
        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "TF2_Revamped");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, "config.json");
    }

    public void Save()
    {
        try
        {
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(GetPath(), json);
        }
        catch { }
    }

    public static Config Load()
    {
        try
        {
            string path = GetPath();
            if (!File.Exists(path)) return new Config();
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Config>(json) ?? new Config();
        }
        catch { return new Config(); }
    }
}
