using System.Collections.Generic;

namespace TF2Revamped.CheatCore;

public static class Offsets
{
    public static Dictionary<string, int> Table = new();
    public static Dictionary<string, string> Patterns = new();
    public static Dictionary<string, string> Modules = new();

    public static void Initialize()
    {
        Modules["engine"] = "engine.dll";
        Modules["client"] = "client.dll";
        Modules["vstdlib"] = "vstdlib.dll";

        Patterns["dwEntityList"] = "BF 56 00 00 00 00 48 8B 0D ? ? ? ? 48 85 C9 74 32";
        Patterns["dwLocalPlayer"] = "48 8B 05 ? ? ? ? 48 85 C0 74 2A";
        Patterns["dwViewMatrix"] = "48 8B 0D ? ? ? ? 48 85 C9 74 5A";
        Patterns["dwForceJump"] = "48 8B 05 ? ? ? ? 48 85 C0 74 3B 8B 88";
        Patterns["dwForceAttack"] = "48 8B 05 ? ? ? ? 48 85 C0 74 2D 8B 88";
        Patterns["dwForceAttack2"] = "48 8B 05 ? ? ? ? 48 85 C0 74 2D 8B 90";
        Patterns["dwClientState"] = "48 8B 0D ? ? ? ? 48 85 C9 74 12 8B 81";
        Patterns["dwGlobalVars"] = "48 8B 0D ? ? ? ? 48 85 C9 74 0A 48 8B 01";
        Patterns["dwViewAngles"] = "48 8B 0D ? ? ? ? 48 85 C9 74 16 44 8B 81";
        Patterns["dwSensitivity"] = "48 8B 0D ? ? ? ? 48 85 C9 74 0A F3 41 0F 59";
        Patterns["dwModelBoneCounter"] = "8B 0D ? ? ? ? 83 F9 FF 75 0B";
        Patterns["dwMouseEnable"] = "48 8B 0D ? ? ? ? 48 85 C9 75 15";
        Patterns["dwGlowObjectManager"] = "48 8B 0D ? ? ? ? 48 85 C9 74 1E 4C 8B 41";
        Patterns["dwInput"] = "48 8B 0D ? ? ? ? 48 85 C9 74 1B";
        Patterns["bSendPackets"] = "B3 01 8B 05 ? ? ? ? 89 05";
        Patterns["dwConVarList"] = "48 8B 05 ? ? ? ? 48 85 C0 74 13 48 8B 40 78";

        Table["m_iHealth"] = 0x100;
        Table["m_iTeamNum"] = 0xF4;
        Table["m_iGlowIndex"] = 0x1048;
        Table["m_vecOrigin"] = 0x138;
        Table["m_vecViewOffset"] = 0x108;
        Table["m_dwBoneMatrix"] = 0x26A8;
        Table["m_bDormant"] = 0xED;
        Table["m_fFlags"] = 0x104;
        Table["m_lifeState"] = 0x25F;
        Table["m_flFlashDuration"] = 0x1044;
        Table["m_iCrosshairId"] = 0x1180;
        Table["m_hActiveWeapon"] = 0x2EF8;
        Table["m_hMyWeapons"] = 0x2DF8;
        Table["m_iAmmo"] = 0x15F8;
        Table["m_flNextPrimaryAttack"] = 0x1620;
        Table["m_bIsScoped"] = 0x3988;
        Table["m_iItemDefinitionIndex"] = 0x2FBA;
        Table["m_iClip1"] = 0x16A4;
        Table["m_vecVelocity"] = 0x114;
        Table["m_aimPunchAngle"] = 0x302C;
        Table["m_viewPunchAngle"] = 0x3020;
        Table["m_flSpawnTime"] = 0x2A0;
        Table["m_bGunGameImmunity"] = 0x3994;
        Table["m_nForceBone"] = 0x26A4;
        Table["m_iObserverMode"] = 0x3374;
        Table["m_hObserverTarget"] = 0x3378;
        Table["m_iFOV"] = 0x31E8;
        Table["m_iDefaultFOV"] = 0x31EC;
        Table["m_angEyeAngles"] = 0x31F8;
        Table["m_iClass"] = 0x29A;
        Table["m_bStopPrediction"] = 0x6F59;
        Table["m_flSimulationTime"] = 0x268;
        Table["m_flOldSimulationTime"] = 0x26C;
        Table["m_nTickBase"] = 0x3444;
        Table["m_hPlayer"] = 0x7D8;
        Table["m_vecAbsOrigin"] = 0x150;
        Table["m_nSequence"] = 0x414;
        Table["m_flCycle"] = 0x418;
        Table["entIndex"] = 0x68;
        Table["m_iDesiredPlayerClass"] = 0x3204;
        Table["m_clrRender"] = 0x70C;
        Table["m_flFlashMaxAlpha"] = 0x1044;
        Table["m_bCritBoosted"] = 0x3984;
        Table["m_bCritBoostedDamage"] = 0x3988;
        Table["m_flCritMult"] = 0x3990;
        Table["m_nCritSeed"] = 0x3994;

        Table["entitySize"] = 0x10;
        Table["playerSize"] = 0x71CC;
        Table["maxPlayers"] = 64;
    }
}
