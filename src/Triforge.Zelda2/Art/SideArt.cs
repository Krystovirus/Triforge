using Triforge.Classic;
using static Triforge.Classic.Paint;

namespace Triforge.Zelda2.Art;

/// <summary>
/// What is behind a place seen from its side, where the original has one flat colour: a sky with its clouds and far hills, a cave's rock, a palace's wall.
/// Each goes along slower than the place, the farther the slower: layers painted once, laid on each other in every picture.
/// </summary>
internal static class SideArt
{
    public enum Behind { Flat, Sky, Night, Title, Wood, Rock, Wall }

    private static readonly uint[] s_sky = [Hex(0x3C78D8), Hex(0x4C8CE4), Hex(0x60A0EC), Hex(0x78B4F2), Hex(0x94C8F6), Hex(0xB0D8F8), Hex(0xCCE8F8)];
    private static readonly uint[] s_cloud = [Hex(0xA8C8F0), Hex(0xC8DCF8), Hex(0xE4F0FC), Hex(0xFFFFFF)];
    private static readonly uint[] s_far = [Hex(0x88B0DC), Hex(0x7CA4D0)], s_near = [Hex(0x70A898), Hex(0x609888)];
    private static readonly uint[] s_rock = [Hex(0x0C0A10), Hex(0x141018), Hex(0x1C1822), Hex(0x26202C)];
    private static readonly uint[] s_wall = [Hex(0x0A0A12), Hex(0x14141E), Hex(0x1C1C28), Hex(0x262634)];

    // A layer: painted once, laid with its first column anywhere; 0: nothing there.
    private sealed class Layer(int width, int top, int bottom, Func<int, int, uint> point)
    {
        private readonly Lazy<uint[]> _points = new(() =>
        {
            var made = new uint[width * (bottom - top)];
            Parallel.For(top, bottom, y => { for (int x = 0; x < width; x++) made[(y - top) * width + x] = point(x, y); });
            return made;
        });

        public void Ready() => _ = _points.Value;

        public void Lay(Span<uint> to, int y, int from)
        {
            if (y < top || y >= bottom) return;
            var row = _points.Value.AsSpan((y - top) * width, width);
            int x = (from % width + width) % width;
            for (int i = 0; i < to.Length; i++)
            {
                uint c = row[x];
                if (c != 0) to[i] = c;
                if (++x == width) x = 0;
            }
        }
    }

    // (a place is 1024 points and a wide picture goes past its ends: a layer that goes along by a part of it is no wider than this)
    private const int Wide = 1280, Before = 160;

    private static readonly Layer s_cloudsFar = new(1024, 0, 101, (x, y) => Cloud(x, y, 26, 100, 221, 1)), s_cloudsNear = new(1024, 0, 129, (x, y) => Cloud(x, y, 40, 128, 222, 0)),
        s_hillsFar = new(Wide, 96, 240, (x, y) => FarHill(x, y) is > 0 and var d ? s_far[d > 7 + Noise(x / 7f, y / 7f, 227) * 12 ? 1 : 0] : 0),
        s_hillsNear = new(Wide, 140, 240, (x, y) => NearHill(x, y) is > 0 and var d ? s_near[d > 5 + Noise(x / 5f, y / 5f, 228) * 9 ? 1 : 0] : 0),
        s_darkFar = new(Wide, 96, 240, (x, y) => FarHill(x, y) > 0 ? Hex(0x182040) : 0), s_darkNear = new(Wide, 140, 240, (x, y) => NearHill(x, y) > 0 ? Hex(0x101830) : 0),
        s_moon = new(64, 30, 94, (x, y) => Moon(x - 32, y - 62)), s_stone = new(Wide, 0, 240, Stone),
        s_trunksFar = new(Wide, 0, 240, (x, y) => Trunk(x, y, 0)), s_trunks = new(Wide, 0, 240, (x, y) => Trunk(x, y, 1)), s_trunksNear = new(Wide, 0, 240, (x, y) => Trunk(x, y, 2));

    /// <summary>All of them painted, before the first place that needs them.</summary>
    public static void Ready()
    {
        foreach (var layer in new[] { s_cloudsFar, s_cloudsNear, s_hillsFar, s_hillsNear, s_stone, s_darkFar, s_darkNear, s_moon, s_trunksFar, s_trunks, s_trunksNear }) layer.Ready();
    }

    /// <summary>A line of it: <paramref name="to"/> from the picture's first column.</summary>
    public static void Line(Behind what, Span<uint> to, int side, int y, int scroll, uint frame)
    {
        switch (what)
        {
            case Behind.Sky:
                Fade(to, y, (y - 8) / 190f, s_sky);
                s_cloudsFar.Lay(to, y, (int)(scroll * 0.10f + frame * 0.012f) - side);
                s_cloudsNear.Lay(to, y, (int)(scroll * 0.22f + frame * 0.03f) - side);
                s_hillsFar.Lay(to, y, (int)(scroll * 0.30f) - side + Before);
                s_hillsNear.Lay(to, y, (int)(scroll * 0.48f) - side + Before);
                break;
            case Behind.Title:
                // (over the sea of the title; under it the ruins are on black)
                if (y >= 144) { to.Fill(0xFF000000); break; }
                Fade(to, y, (y - 4) / 170f, s_dusk);
                for (int i = 0; i < to.Length; i++)
                    if (Chance(i - side, y, 231) is var far && far % 397 == 0) to[i] = (far >> 12 & 63) > (frame >> 2 & 63) ? Hex(0xD0D8FF) : Hex(0x687098);
                break;
            case Behind.Night:
                Fade(to, y, (y - 8) / 180f, s_dusk);
                if (y < 150)
                    for (int i = 0; i < to.Length; i++)
                        if (Chance(i - side + scroll / 20, y, 231) is var star && star % 311 == 0) to[i] = (star >> 12 & 63) > (frame >> 2 & 63) ? Hex(0xF0F0FF) : Hex(0x8890B8);
                int moon = MoonAt(scroll) - 32 + side, first = Math.Clamp(moon, 0, to.Length), last = Math.Clamp(moon + 64, 0, to.Length);
                // (its light on the sky around it, less and less)
                for (int i = Math.Max(0, moon - 24); i < Math.Min(to.Length, moon + 88); i++)
                {
                    float far = MathF.Sqrt((i - moon - 32) * (i - moon - 32) + (y - MoonHigh) * (y - MoonHigh));
                    if (far < 54) to[i] = Mix(to[i], Hex(0x8C98B8), 0.42f * (1 - far / 54) * (1 - far / 54) + 0.06f * Math.Clamp((30 - far) / 8, 0, 1));
                }
                if (last > first) s_moon.Lay(to[first..last], y, first - moon);
                s_darkFar.Lay(to, y, (int)(scroll * 0.30f) - side + Before);
                s_darkNear.Lay(to, y, (int)(scroll * 0.48f) - side + Before);
                break;
            case Behind.Wood:
                to.Fill(Mix(Hex(0x0C1C1C), Hex(0x2C5848), Math.Clamp((y - 40) / 170f, 0, 1)));
                s_trunksFar.Lay(to, y, (int)(scroll * 0.25f) - side + Before);
                s_trunks.Lay(to, y, (int)(scroll * 0.42f) - side + Before);
                s_trunksNear.Lay(to, y, (int)(scroll * 0.59f) - side + Before);
                break;
            case Behind.Rock: s_stone.Lay(to, y, (int)(scroll * 0.6f) - side + Before); break;
            case Behind.Wall:
            {
                int row = y >> 3, inRow = y & 7;
                for (int i = 0; i < to.Length; i++)
                {
                    int x = i - side + scroll * 6 / 10 + (row & 1) * 8, brick = x >> 4, at = x & 15;
                    int tone = inRow == 7 || at == 15 ? 0 : inRow == 0 || at == 0 ? 2 : 1;
                    if (tone != 0 && Chance(brick, row, 211) % 5 == 0) tone++;
                    to[i] = s_wall[tone];
                }
                break;
            }
        }
    }

    // A sky's colours from its top to the horizon, a little further on each line (as the Super Nintendo's own skies).
    private static void Fade(Span<uint> to, int y, float down, uint[] colours)
    {
        down = Math.Clamp(down, 0, 1) * (colours.Length - 1);
        int band = Math.Min((int)down, colours.Length - 2);
        to.Fill(Mix(colours[band], colours[band + 1], down - band));
    }

    // How far a point is under the line of the hills.
    private static float FarHill(int x, int y) => y - (158 - Noise(x / 60f, 0.5f, 223) * 46 - Noise(x / 17f, 1.5f, 224) * 9);
    private static float NearHill(int x, int y) => y - (186 - Noise(x / 44f, 2.5f, 225) * 34 - Noise(x / 9f, 3.5f, 226) * 5);

    private static uint Stone(int x, int y)
    {
        float v = Noise(x / 19f, y / 13f, 201) * 0.6f + Noise(x / 6f, y / 4.5f, 202) * 0.4f, up = Noise(x / 19f - 0.12f, y / 13f - 0.16f, 201) * 0.6f + Noise(x / 6f - 0.2f, y / 4.5f - 0.3f, 202) * 0.4f;
        return s_rock[Math.Clamp((int)(1.4f + (v - up) * 9 + (v - 0.5f) * 2), 0, 3)];
    }

    private static readonly uint[] s_dusk = [Hex(0x080818), Hex(0x0C1028), Hex(0x101838), Hex(0x182448), Hex(0x243458), Hex(0x304468)];

    /// <summary>Where the moon is on the screen: it hardly moves as the place goes by.</summary>
    public const int MoonHigh = 62;
    public static int MoonAt(int scroll) => 196 - scroll / 40;

    private static uint Moon(int dx, int dy)
    {
        int d = dx * dx + dy * dy;
        if (d < 17 * 17) return Noise(dx / 6f, dy / 6f, 232) > 0.62f ? Hex(0xD0D0B8) : Hex(0xF4F0D8);
        return 0;
    }

    // The depth of a wood: trunks behind trunks, the farther the paler.
    private static readonly uint[] s_wood = [Hex(0x1C3C34), Hex(0x142C28), Hex(0x0E2020)];

    private static uint Trunk(int x, int y, int row)
    {
        float each = 23 + row * 15;
        int n = (int)(x / each);
        uint how = Chance(n, row, 241);
        float middle = (n + 0.25f + (how & 63) / 128f) * each, thick = 2 + row * 1.6f + (how >> 6 & 3) * 0.6f + MathF.Max(0, y - 188) * 0.14f, off = x - middle + MathF.Sin(y / 31f + n) * 1.5f;
        return MathF.Abs(off) >= thick ? 0 : off < -thick * 0.4f ? Mix(s_wood[row], Hex(0x4C8068), 0.16f) : s_wood[row];
    }

    // (its two ends meet: the last of it turns into the first)
    private static uint Cloud(int x, int y, int size, int lowest, int seed, int dim)
    {
        const int Turn = 160;
        float At(float at, float down) => Noise(at / size, down / (size * 0.42f), seed) * 0.62f;
        float Whole(float at) => At(at, y) + Noise(at / (size * 0.3f), y / (size * 0.16f), seed + 9) * 0.38f;
        float other = Math.Clamp((x - (1024 - Turn)) / (float)Turn, 0, 1);
        float v = Whole(x) * (1 - other) + (other > 0 ? Whole(x - 1024) * other : 0);
        float edge = 0.66f + Math.Max(0, (y - lowest + 26) / 26f) * 0.3f;
        if (v < edge) return 0;
        float light = At(x, y + 5) * (1 - other) + (other > 0 ? At(x - 1024, y + 5) * other : 0);
        int tone = v > edge + 0.09f ? 3 : v > edge + 0.045f ? 2 : 1;
        if (light < 0.36f) tone--;
        return s_cloud[Math.Clamp(tone - dim, 0, 3)];
    }
}
