using System;
using Triforge.Classic;
using Triforge.Presentation.Hd;
using Triforge.Snes;
using Triforge.ZeldaGame;

namespace Triforge.Host.Classic;

/// <summary>
/// The light, the water, the clouds and the shadows of A Link to the Past's HD effects, for a picture of one of the two NES games: the same shaders and the
/// same options, given what that game says of its picture (<see cref="ClassicScene"/>) where theirs is read from the Super Nintendo's memory.
/// </summary>
internal static class ClassicHd
{
    private const int kNothing = 15, kGround = 1, kCounters = 2, kBeing = 4, kFire = 8, kSky = 9;

    /// <summary>After the game drew its picture, before the maps are made of it (HdLayers.Prepare).</summary>
    public static void Give(ClassicScene scene, ClassicPicture picture, uint frame)
    {
        var ppu = ZeldaRtl.Env.ppu;
        int side = picture.Side, w = picture.Width, h = picture.Height;
        ppu.enhCapture &= side <= ppu.roomSide && h <= ppu.roomLines;
        (ppu.extraLeftRight, ppu.extraLeftCur, ppu.extraRightCur, ppu.enhFade, ppu.enhWhite) = (side, side, side, 1f, 0f);
        HdScene.OwnLights.Clear();
        HdScene.Shadows.Clear();
        HdScene.Mirrors.Clear();
        HdScene.WaterColors.Clear();
        HdScene.Windows.Clear();
        HdScene.Glass.Clear();
        (HdScene.Width, HdScene.Height, HdScene.Frame, HdScene.Place) = (w, h, (int)frame, scene.Place);
        (HdScene.DarkWorld, HdScene.LostWoods, HdScene.Raining, HdScene.Chests, HdScene.StormNight, HdScene.WaterOnBg1) = (false, false, false, false, false, false);
        HdScene.Outdoors = scene.Shown && scene.Outdoors && scene.FromAbove;
        HdScene.Indoors = scene.Shown && !scene.Outdoors;
        HdScene.DarkRoom = HdScene.Indoors && scene.Ambient < 1 && Config.Instance.EnhAmbience;
        HdScene.Ambience = false;
        HdScene.OwnFires = true;
        (HdScene.WorldLeft, HdScene.WorldTop) = (picture.WorldX - side, picture.WorldY);
        (HdScene.DrawnFrom, HdScene.DrawnTo) = (0, w);
        HdScene.HasWater = false;
        FiresBeyond.None();
        if (!ppu.enhCapture)
            return;
        bool fire = Layers(ppu, picture);
        ppu.oamHasFire = fire && scene.Shown;
        Rows(picture, h);
        Water(scene, picture);
        (HdScene.Ambient, HdScene.LightR1, HdScene.LightR2, HdScene.LightStrength, HdScene.Flicker) = (scene.Ambient, 0, 0, 0, 1f + 0.04f * MathF.Sin(frame * 0.21f) + 0.03f * MathF.Sin(frame * 0.123f + 1.7f));
        foreach (var (x, y, reach, strength) in scene.Lights)
            HdScene.OwnLights.Add((x + side, y, reach, strength));
        foreach (var (x, y) in scene.Feet)
        {
            if (Config.Instance.EnhShadows && scene.FromAbove && HdScene.Shadows.Count < HdScene.kMaxShadows)
                HdScene.Shadows.Add((x + side, y - 1, 14));
            if (Config.Instance.EnhReflections && HdScene.HasWater && HdScene.Mirrors.Count < HdScene.kMaxMirrors && y is > 16 and < 240)
                HdScene.Mirrors.Add((Math.Max(0, x + side - 9), Math.Min(w, x + side + 9), y, 17, 0));
        }
    }

    // What drew each point, in the PPU's own way of saying it; whether something burns there.
    private static bool Layers(Ppu ppu, ClassicPicture picture)
    {
        int n = ppu.roomWidth * ppu.roomLines, w = picture.Width;
        if (ppu.enhInfo == null || ppu.enhInfo.Length < n) ppu.enhInfo = new uint[n];
        if (ppu.enhObj == null || ppu.enhObj.Length < n) ppu.enhObj = new uint[n];
        bool fire = false;
        for (int y = 0; y < picture.Height; y++)
        {
            int to = y * ppu.roomWidth + ppu.roomSide - picture.Side, from = y * w;
            for (int x = 0; x < w; x++)
            {
                var what = picture.Layers[from + x];
                ppu.enhInfo[to + x] = what switch { ClassicLayer.Ground => kGround, ClassicLayer.Being => kBeing, ClassicLayer.Fire => kFire, ClassicLayer.Sign => kCounters, ClassicLayer.Sky => kSky, _ => kNothing };
                ppu.enhObj[to + x] = picture.Beings[from + x];
                fire |= what == ClassicLayer.Fire;
            }
        }
        return fire;
    }

    private static void Rows(ClassicPicture picture, int h)
    {
        if (HdScene.Rows.Length != h * 2)
            HdScene.Rows = new float[h * 2];
        for (int y = 0; y < h; y++)
            (HdScene.Rows[y * 2], HdScene.Rows[y * 2 + 1]) = (picture.WorldX - picture.Side, picture.WorldY + y);
    }

    private static void Water(ClassicScene scene, ClassicPicture picture)
    {
        HdScene.TileLeft = (int)MathF.Floor(HdScene.WorldLeft / 8);
        HdScene.TileTop = (int)MathF.Floor(HdScene.WorldTop / 8);
        HdScene.TileColumns = Math.Min(picture.Width / 8 + 2, 128);
        HdScene.TileRows = Math.Min(picture.Height / 8 + 2, 64);
        if (HdScene.Tiles.Length < HdScene.TileColumns * HdScene.TileRows)
            HdScene.Tiles = new uint[128 * 64];
        int wet = 0;
        for (int y = 0; y < HdScene.TileRows; y++)
            for (int x = 0; x < HdScene.TileColumns; x++)
            {
                int water = scene.Shown && scene.Water != null ? scene.Water((HdScene.TileLeft + x) * 8 + 4, (HdScene.TileTop + y) * 8 + 4) : 0;
                HdScene.Tiles[y * HdScene.TileColumns + x] = (uint)water;
                if (water != 0) wet++;
            }
        HdScene.HasWater = wet > 0 && Config.Instance.EnhWater;
        HdScene.WaterPixels = wet * 64;
        foreach (uint c in scene.WaterColours)
            if (HdScene.WaterColors.Count < HdScene.kMaxWaterColors)
                HdScene.WaterColors.Add(((byte)c, (byte)(c >> 8), (byte)(c >> 16)));
        if (HdScene.HasWater)
            HdScene.ShoresBeyondOf(scene.Water);
    }
}
