using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using SharpDX.Direct3D9;

namespace TF2Revamped.CheatCore;

public class Renderer : IDisposable
{
    private Device _device;
    private Texture _fontTexture;
    private int _texWidth = 512;
    private int _texHeight = 128;
    private Dictionary<char, GlyphInfo> _glyphs = new();
    private float _menuX = 50, _menuY = 50;
    private const float MENU_W = 720, MENU_H = 520;
    private const float HEADER_H = 48, TAB_H = 34;
    private bool _ready;

    public struct GlyphInfo
    {
        public float U1, V1, U2, V2;
        public float Width;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct VertexT
    {
        public float X, Y, Z, Rhw;
        public int Color;
        public float Tu, Tv;
    }

    public void SetDevice(Device dev)
    {
        _device = dev;
        _ready = true;
        BuildFontAtlas();
    }

    public void OnLostDevice()
    {
        _fontTexture?.Dispose();
        _fontTexture = null;
        _ready = false;
    }

    public void OnResetDevice(Device dev)
    {
        _device = dev;
        _ready = true;
        BuildFontAtlas();
    }

    private void BuildFontAtlas()
    {
        using var bmp = new Bitmap(_texWidth, _texHeight, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bmp);
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        using var font = new System.Drawing.Font("Segoe UI", 10f, FontStyle.Regular);

        float x = 2, y = 2, maxH = 0f;
        _glyphs.Clear();

        for (char c = ' '; c <= '~'; c++)
        {
            var sz = g.MeasureString(c.ToString(), font);
            if (x + sz.Width + 2 >= _texWidth) { x = 2; y += maxH + 2; maxH = 0; }
            if (y + sz.Height + 2 >= _texHeight) break;

            g.DrawString(c.ToString(), font, Brushes.White, x, y);
            _glyphs[c] = new GlyphInfo
            {
                U1 = x / _texWidth, V1 = y / _texHeight,
                U2 = (x + sz.Width) / _texWidth, V2 = (y + sz.Height) / _texHeight,
                Width = sz.Width
            };
            x += sz.Width + 2;
            maxH = Math.Max(maxH, sz.Height);
        }

        var data = bmp.LockBits(new Rectangle(0, 0, _texWidth, _texHeight),
            ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        int stride = data.Stride;
        int size = stride * _texHeight;
        var pixels = new byte[size];
        Marshal.Copy(data.Scan0, pixels, 0, size);
        bmp.UnlockBits(data);

        _fontTexture = new Texture(_device, _texWidth, _texHeight, 1, Usage.None, Format.A8R8G8B8, Pool.Managed);
        var rect = _fontTexture.LockRectangle(0, LockFlags.None);
        Marshal.Copy(pixels, 0, rect.DataPointer, pixels.Length);
        _fontTexture.UnlockRectangle(0);
    }

    public void DrawText(string text, float x, float y, int color)
    {
        if (!_ready || string.IsNullOrEmpty(text) || _fontTexture == null) return;

        _device.SetRenderState(RenderState.ZEnable, false);
        _device.SetRenderState(RenderState.AlphaBlendEnable, true);
        _device.SetRenderState(RenderState.SourceBlend, Blend.SourceAlpha);
        _device.SetRenderState(RenderState.DestinationBlend, Blend.InverseSourceAlpha);
        _device.SetRenderState(RenderState.Lighting, false);
        _device.SetRenderState(RenderState.CullMode, Cull.None);
        _device.SetTexture(0, _fontTexture);
        _device.SetSamplerState(0, SamplerState.MinFilter, TextureFilter.Linear);
        _device.SetSamplerState(0, SamplerState.MagFilter, TextureFilter.Linear);

        float cx = x, cy = y;
        int charH = 16;

        foreach (char c in text)
        {
            if (!_glyphs.TryGetValue(c, out var g)) continue;

            float w = g.Width, h = charH;
            float u1 = g.U1, v1 = g.V1, u2 = g.U2, v2 = g.V2;

            var verts = new VertexT[]
            {
                new VertexT { X = cx, Y = cy, Z = 0, Rhw = 1, Color = color, Tu = u1, Tv = v1 },
                new VertexT { X = cx + w, Y = cy, Z = 0, Rhw = 1, Color = color, Tu = u2, Tv = v1 },
                new VertexT { X = cx + w, Y = cy + h, Z = 0, Rhw = 1, Color = color, Tu = u2, Tv = v2 },
                new VertexT { X = cx, Y = cy, Z = 0, Rhw = 1, Color = color, Tu = u1, Tv = v1 },
                new VertexT { X = cx + w, Y = cy + h, Z = 0, Rhw = 1, Color = color, Tu = u2, Tv = v2 },
                new VertexT { X = cx, Y = cy + h, Z = 0, Rhw = 1, Color = color, Tu = u1, Tv = v2 },
            };

            _device.DrawUserPrimitives(PrimitiveType.TriangleList, 2, verts);
            cx += w + 1;
        }

        _device.SetTexture(0, null);
    }

    public void DrawFillRect(float x, float y, float w, float h, int color)
    {
        if (!_ready) return;
        _device.SetRenderState(RenderState.ZEnable, false);
        _device.SetRenderState(RenderState.AlphaBlendEnable, true);
        _device.SetRenderState(RenderState.SourceBlend, Blend.SourceAlpha);
        _device.SetRenderState(RenderState.DestinationBlend, Blend.InverseSourceAlpha);
        _device.SetRenderState(RenderState.Lighting, false);
        _device.SetRenderState(RenderState.CullMode, Cull.None);
        _device.SetTexture(0, null);

        var verts = new VertexT[]
        {
            new VertexT { X = x, Y = y, Z = 0, Rhw = 1, Color = color },
            new VertexT { X = x + w, Y = y, Z = 0, Rhw = 1, Color = color },
            new VertexT { X = x + w, Y = y + h, Z = 0, Rhw = 1, Color = color },
            new VertexT { X = x, Y = y, Z = 0, Rhw = 1, Color = color },
            new VertexT { X = x + w, Y = y + h, Z = 0, Rhw = 1, Color = color },
            new VertexT { X = x, Y = y + h, Z = 0, Rhw = 1, Color = color },
        };

        _device.DrawUserPrimitives(PrimitiveType.TriangleList, 2, verts);
    }

    public void DrawRect(float x, float y, float w, float h, float thickness, int color)
    {
        DrawFillRect(x, y, w, thickness, color);
        DrawFillRect(x, y + h - thickness, w, thickness, color);
        DrawFillRect(x, y + thickness, thickness, h - thickness * 2, color);
        DrawFillRect(x + w - thickness, y + thickness, thickness, h - thickness * 2, color);
    }

    public void DrawLine(float x1, float y1, float x2, float y2, float thickness, int color)
    {
        if (!_ready) return;
        _device.SetRenderState(RenderState.ZEnable, false);
        _device.SetRenderState(RenderState.AlphaBlendEnable, true);
        _device.SetRenderState(RenderState.SourceBlend, Blend.SourceAlpha);
        _device.SetRenderState(RenderState.DestinationBlend, Blend.InverseSourceAlpha);
        _device.SetRenderState(RenderState.Lighting, false);
        _device.SetRenderState(RenderState.CullMode, Cull.None);
        _device.SetTexture(0, null);

        float dx = x2 - x1, dy = y2 - y1;
        float len = (float)Math.Sqrt(dx * dx + dy * dy);
        if (len < 0.01f) return;

        float nx = -dy / len * thickness / 2;
        float ny = dx / len * thickness / 2;

        var verts = new VertexT[]
        {
            new VertexT { X = x1 + nx, Y = y1 + ny, Z = 0, Rhw = 1, Color = color },
            new VertexT { X = x2 + nx, Y = y2 + ny, Z = 0, Rhw = 1, Color = color },
            new VertexT { X = x2 - nx, Y = y2 - ny, Z = 0, Rhw = 1, Color = color },
            new VertexT { X = x1 + nx, Y = y1 + ny, Z = 0, Rhw = 1, Color = color },
            new VertexT { X = x2 - nx, Y = y2 - ny, Z = 0, Rhw = 1, Color = color },
            new VertexT { X = x1 - nx, Y = y1 - ny, Z = 0, Rhw = 1, Color = color },
        };

        _device.DrawUserPrimitives(PrimitiveType.TriangleList, 2, verts);
    }

    public void DrawGradientRect(float x, float y, float w, float h, int color1, int color2, bool horizontal = true)
    {
        if (!_ready) return;
        _device.SetRenderState(RenderState.ZEnable, false);
        _device.SetRenderState(RenderState.AlphaBlendEnable, true);
        _device.SetRenderState(RenderState.SourceBlend, Blend.SourceAlpha);
        _device.SetRenderState(RenderState.DestinationBlend, Blend.InverseSourceAlpha);
        _device.SetRenderState(RenderState.Lighting, false);
        _device.SetRenderState(RenderState.CullMode, Cull.None);
        _device.SetTexture(0, null);

        var verts = new VertexT[]
        {
            new VertexT { X = x, Y = y, Z = 0, Rhw = 1, Color = color1 },
            new VertexT { X = x + w, Y = y, Z = 0, Rhw = 1, Color = horizontal ? color2 : color1 },
            new VertexT { X = x + w, Y = y + h, Z = 0, Rhw = 1, Color = color2 },
            new VertexT { X = x, Y = y, Z = 0, Rhw = 1, Color = color1 },
            new VertexT { X = x + w, Y = y + h, Z = 0, Rhw = 1, Color = color2 },
            new VertexT { X = x, Y = y + h, Z = 0, Rhw = 1, Color = horizontal ? color1 : color2 },
        };

        _device.DrawUserPrimitives(PrimitiveType.TriangleList, 2, verts);
    }

    public static int ColorToInt(byte r, byte g, byte b, byte a = 255)
    {
        return a << 24 | r << 16 | g << 8 | b;
    }

    public void DrawMenu(Config cfg)
    {
        if (!_ready) return;
        float ox = _menuX, oy = _menuY;

        DrawFillRect(ox, oy, MENU_W, MENU_H, ColorToInt(22, 22, 34));
        DrawRect(ox, oy, MENU_W, MENU_H, 1, ColorToInt(60, 60, 85));
        DrawGradientRect(ox + 1, oy + 1, MENU_W - 2, HEADER_H, ColorToInt(40, 30, 60), ColorToInt(25, 25, 40));
        DrawText("TF2 Revamped", ox + 16, oy + 8, ColorToInt(200, 180, 255));
        DrawText("v2.0 - Internal", ox + 16, oy + 28, ColorToInt(120, 120, 150));

        float tabY = oy + HEADER_H + 2;
        DrawFillRect(ox + 2, tabY, MENU_W - 4, TAB_H, ColorToInt(18, 18, 28));
        DrawLine(ox + 2, tabY + TAB_H, ox + MENU_W - 2, tabY + TAB_H, 1, ColorToInt(40, 40, 55));

        string[] tabs = { "AIMBOT", "VISUALS", "MISC", "BACKTRACK", "CONFIG", "SETTINGS" };
        for (int i = 0; i < tabs.Length; i++)
        {
            float tabX = ox + 8 + i * 124;
            if (cfg.ActiveTab == i)
            {
                DrawGradientRect(tabX, tabY + 2, 120, TAB_H - 2, ColorToInt(100, 60, 180), ColorToInt(70, 40, 140));
                DrawText(tabs[i], tabX + 60 - tabs[i].Length * 4, tabY + 8, ColorToInt(255, 255, 255));
            }
            else
                DrawText(tabs[i], tabX + 60 - tabs[i].Length * 4, tabY + 8, ColorToInt(140, 140, 170));
        }

        float cx = ox + 12, cy = oy + HEADER_H + TAB_H + 10;
        float cw = MENU_W - 24;

        switch (cfg.ActiveTab)
        {
            case 0: DrawAimbotTab(cfg, cx, cy, cw); break;
            case 1: DrawVisualsTab(cfg, cx, cy, cw); break;
            case 2: DrawMiscTab(cfg, cx, cy, cw); break;
            case 3: DrawBacktrackTab(cfg, cx, cy, cw); break;
            case 4: DrawConfigTab(cfg, cx, cy, cw); break;
            case 5: DrawSettingsTab(cfg, cx, cy, cw); break;
        }

        float sy = oy + MENU_H - 22;
        DrawFillRect(ox + 1, sy, MENU_W - 2, 21, ColorToInt(16, 16, 24));
        DrawText("TF2 Revamped v2.0 - Running", ox + 10, sy + 3, ColorToInt(150, 150, 150));
        DrawText("INSERT: Menu | END: Panic", ox + MENU_W - 200, sy + 3, ColorToInt(200, 150, 150));
    }

    private void DrawSectionHeader(float x, ref float y, float w, string text)
    {
        DrawText(text, x + 4, y + 2, ColorToInt(140, 140, 180));
        DrawLine(x + 4, y + 20, x + w - 4, y + 20, 1, ColorToInt(40, 40, 60));
        y += 28;
    }

    private void DrawCheckbox(float x, ref float y, bool value, string text)
    {
        var fill = value ? ColorToInt(100, 60, 180) : ColorToInt(30, 30, 42);
        var border = value ? ColorToInt(140, 100, 220) : ColorToInt(50, 50, 65);
        DrawFillRect(x + 4, y + 3, 14, 14, fill);
        DrawRect(x + 4, y + 3, 14, 14, 1, border);
        if (value)
        {
            DrawLine(x + 7, y + 10, x + 10, y + 14, 2, ColorToInt(255, 255, 255));
            DrawLine(x + 10, y + 14, x + 16, y + 6, 2, ColorToInt(255, 255, 255));
        }
        DrawText(text, x + 22, y + 2, ColorToInt(190, 190, 210));
        y += 22;
    }

    private void DrawSlider(float x, ref float y, float width, int min, int max, int val, string label)
    {
        DrawText($"{label}: {val}", x + 4, y + 2, ColorToInt(160, 160, 190));
        float sy = y + 16, sx = x + 4, sw = width - 20, sh = 6;
        DrawFillRect(sx, sy, sw, sh, ColorToInt(30, 30, 42));
        float fillW = sw * (val - min) / Math.Max(1, max - min);
        DrawFillRect(sx, sy, fillW, sh, ColorToInt(100, 60, 180));
        DrawFillRect(sx + fillW - 4, sy - 2, 8, sh + 4, ColorToInt(180, 160, 220));
        y += 36;
    }

    private void DrawAimbotTab(Config cfg, float x, float y, float w)
    {
        DrawSectionHeader(x, ref y, w, "AIMBOT SETTINGS");
        float c1 = x, c2 = x + 240, c3 = x + 480;
        float y1 = y;
        DrawCheckbox(c1, ref y1, cfg.AimbotEnabled, "Enable Aimbot");
        DrawCheckbox(c1, ref y1, cfg.AimbotHitscan, "Hitscan Weapons");
        DrawCheckbox(c1, ref y1, cfg.AimbotProjectile, "Projectile Weapons");
        DrawCheckbox(c1, ref y1, cfg.AimbotMelee, "Melee Weapons");
        DrawCheckbox(c1, ref y1, cfg.AimbotAutoShoot, "Auto Shoot");
        DrawCheckbox(c1, ref y1, cfg.AimbotAutoBackstab, "Auto Backstab");
        DrawCheckbox(c1, ref y1, cfg.AimbotAutoDetonate, "Auto Detonate");
        DrawCheckbox(c1, ref y1, cfg.AimbotAutoAirblast, "Auto Airblast");
        DrawCheckbox(c1, ref y1, cfg.AimbotAutoHeal, "Auto Heal");
        DrawCheckbox(c1, ref y1, cfg.AimbotPrediction, "Prediction");
        DrawCheckbox(c1, ref y1, cfg.AimbotIgnoreCloaked, "Ignore Cloaked");
        DrawCheckbox(c1, ref y1, cfg.AimbotIgnoreInvuln, "Ignore Invulnerable");
        float y2 = y;
        DrawSlider(c2, ref y2, 220, 1, 180, (int)cfg.AimbotFOV, "FOV");
        DrawSlider(c2, ref y2, 220, 1, 30, (int)cfg.AimbotSmoothing, "Smoothing");
        DrawCheckbox(c2, ref y2, cfg.AimbotSilent, "Silent Aim");
        DrawCheckbox(x + 480, ref y, cfg.AimbotLegit, "Legit Mode");
    }

    private void DrawVisualsTab(Config cfg, float x, float y, float w)
    {
        DrawSectionHeader(x, ref y, w, "VISUALS / ESP");
        float c1 = x, c2 = x + 200, c3 = x + 400, c4 = x + 560;
        float y1 = y;
        DrawCheckbox(c1, ref y1, cfg.VisualsEnabled, "Enable Visuals");
        DrawCheckbox(c1, ref y1, cfg.ESPBox, "ESP Box");
        DrawCheckbox(c1, ref y1, cfg.ESPHealth, "ESP Health");
        DrawCheckbox(c1, ref y1, cfg.ESPName, "ESP Name");
        DrawCheckbox(c1, ref y1, cfg.ESPDistance, "ESP Distance");
        DrawCheckbox(c1, ref y1, cfg.ESPClass, "ESP Class");
        float y2 = y;
        DrawCheckbox(c2, ref y2, cfg.ESPGlow, "ESP Glow");
        DrawCheckbox(c2, ref y2, cfg.ESPChams, "ESP Chams");
        DrawCheckbox(c2, ref y2, cfg.ESPSnaplines, "Snaplines");
        DrawCheckbox(c2, ref y2, cfg.ESPVisibilityCheck, "Visibility Check");
        DrawCheckbox(c2, ref y2, cfg.ESPTeamOnly, "Team Only");
        float y3 = y;
        DrawCheckbox(c3, ref y3, cfg.ESPBones, "Skeleton ESP");
        DrawCheckbox(c3, ref y3, cfg.ESPAmmo, "Ammo ESP");
        DrawCheckbox(c3, ref y3, cfg.ESPUbercharge, "Ubercharge Status");
        DrawCheckbox(c3, ref y3, cfg.ESPCritical, "Crit Hack Indicator");
        DrawSlider(c4, ref y, 150, 100, 4000, cfg.ESPMaxDistance, "Max Dist");
    }

    private void DrawMiscTab(Config cfg, float x, float y, float w)
    {
        DrawSectionHeader(x, ref y, w, "MISC SETTINGS");
        float c1 = x, c2 = x + 200, c3 = x + 400;
        float y1 = y;
        DrawCheckbox(c1, ref y1, cfg.MiscBunnyhop, "Bunnyhop");
        DrawCheckbox(c1, ref y1, cfg.MiscAutoStrafe, "Auto Strafe");
        DrawCheckbox(c1, ref y1, cfg.MiscAntiAFK, "Anti-AFK");
        DrawCheckbox(c1, ref y1, cfg.MiscThirdPerson, "Third Person");
        DrawCheckbox(c1, ref y1, cfg.MiscNoFlash, "No Flash");
        DrawCheckbox(c1, ref y1, cfg.MiscNoPush, "No Push");
        float y2 = y;
        DrawCheckbox(c2, ref y2, cfg.MiscRadar, "Radar Hack");
        DrawCheckbox(c2, ref y2, cfg.InstantRespawn, "Instant Respawn");
        DrawCheckbox(c2, ref y2, cfg.AutoVote, "Auto Voteblock");
        DrawCheckbox(c2, ref y2, cfg.Speedhack, "Speedhack");
        DrawCheckbox(c2, ref y2, cfg.MiscAutoRocketJump, "Auto Rocket Jump");
        DrawCheckbox(c3, ref y, cfg.MiscAutoJump, "Auto Jump");
    }

    private void DrawBacktrackTab(Config cfg, float x, float y, float w)
    {
        DrawSectionHeader(x, ref y, w, "BACKTRACK");
        DrawCheckbox(x, ref y, cfg.BacktrackEnabled, "Enable Backtrack");
        DrawSlider(x, ref y, 200, 1, 32, cfg.BacktrackTicks, "Backtrack Ticks");
        y += 10;
        DrawSectionHeader(x, ref y, w, "CRIT HACK");
        DrawCheckbox(x, ref y, cfg.CritHackEnabled, "Enable Crit Hack");
        DrawCheckbox(x, ref y, cfg.CritHackAlwaysCrit, "Always Crit");
        DrawCheckbox(x, ref y, cfg.CritHackForce, "Force Crit Chance");
        DrawCheckbox(x, ref y, cfg.CritHackNoCrit, "No Crit");
        y += 10;
        DrawSectionHeader(x, ref y, w, "ENGINE PREDICTION");
        DrawCheckbox(x, ref y, cfg.EnginePredictionEnabled, "Enable Engine Prediction");
        y += 10;
        DrawSectionHeader(x, ref y, w, "RESOLVER");
        DrawCheckbox(x, ref y, cfg.ResolverEnabled, "Enable Resolver");
        y += 10;
        DrawSectionHeader(x, ref y, w, "NETWORK FIX");
        DrawCheckbox(x, ref y, cfg.NetworkFixEnabled, "Enable Network Fix");
    }

    private void DrawConfigTab(Config cfg, float x, float y, float w)
    {
        DrawSectionHeader(x, ref y, w, "CONFIG SYSTEM");
        DrawText("Config auto-saved on changes", x + 10, y, ColorToInt(130, 130, 160));
    }

    private void DrawSettingsTab(Config cfg, float x, float y, float w)
    {
        DrawSectionHeader(x, ref y, w, "SETTINGS");
        DrawCheckbox(x, ref y, cfg.AntiScreenshot, "Anti Screenshot / OBS");
        DrawCheckbox(x, ref y, cfg.ConVarSpoof, "ConVar Spoofing");
        DrawCheckbox(x, ref y, cfg.AntiCheatCompat, "VAC Bypass Mode");
        y += 10;
        DrawCheckbox(x, ref y, cfg.AntiAimEnabled, "Anti-Aim");
        DrawCheckbox(x + 260, ref y, cfg.FakeLag, "Fake Lag");
        y += 30;
        DrawSectionHeader(x, ref y, w, "INFORMATION");
        DrawText("Attached to TF2: Yes (in-process)", x + 10, y, ColorToInt(130, 130, 160)); y += 20;
        DrawText("Menu: INSERT | Panic: END", x + 10, y, ColorToInt(130, 130, 160)); y += 20;
        DrawText("Rendering: D3D9 Present Hook", x + 10, y, ColorToInt(130, 130, 160)); y += 20;
        DrawText("VAC Bypass: Active", x + 10, y, ColorToInt(130, 130, 160));
    }

    public void Dispose()
    {
        _fontTexture?.Dispose();
    }
}
