using Triforge.Classic;
using static Triforge.Classic.Paint;

namespace Triforge.Zelda2.Art;

/// <summary>
/// What is behind a place seen from its side, where the original has one flat colour: a sky with its clouds and far hills, a cave's rock, a palace's wall.
/// Each goes along slower than the place, the farther the slower.
/// </summary>
internal static class SideArt
{
    public enum Behind { Flat, Sky, Night, Wood, Rock, Wall }

    private static readonly uint[] s_sky = [Hex(0x3C78D8), Hex(0x4C8CE4), Hex(0x60A0EC), Hex(0x78B4F2), Hex(0x94C8F6), Hex(0xB0D8F8), Hex(0xCCE8F8)];
    private static readonly uint[] s_cloud = [Hex(0xA8C8F0), Hex(0xC8DCF8), Hex(0xE4F0FC), Hex(0xFFFFFF)];
    private static readonly uint[] s_far = [Hex(0x88B0DC), Hex(0x7CA4D0)], s_near = [Hex(0x70A898), Hex(0x609888)];
    private static readonly uint[] s_rock = [Hex(0x0C0A10), Hex(0x141018), Hex(0x1C1822), Hex(0x26202C)];
    private static readonly uint[] s_wall = [Hex(0x0A0A12), Hex(0x14141E), Hex(0x1C1C28), Hex(0x262634)];

    /// <summary>A line of it: <paramref name="to"/> from the picture's first column.</summary>
    public static void Line(Behind what, Span<uint> to, int side, int y, int scroll, uint frame)
    {
        switch (what)
        {
            case Behind.Sky: Sky(to, side, y, scroll, frame); break;
            case Behind.Night: Night(to, side, y, scroll, frame); break;
            case Behind.Wood: Wood(to, side, y, scroll); break;
            case Behind.Rock:
                for (int i = 0; i < to.Length; i++)
                {
                    float x = i - side + scroll * 0.6f;
                    float v = Noise(x / 19f, y / 13f, 201) * 0.6f + Noise(x / 6f, y / 4.5f, 202) * 0.4f, up = Noise(x / 19f - 0.12f, y / 13f - 0.16f, 201) * 0.6f + Noise(x / 6f - 0.2f, y / 4.5f - 0.3f, 202) * 0.4f;
                    to[i] = s_rock[Math.Clamp((int)(1.4f + (v - up) * 9 + (v - 0.5f) * 2), 0, 3)];
                }
                break;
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

    private static void Sky(Span<uint> to, int side, int y, int scroll, uint frame)
    {
        float down = Math.Clamp((y - 8) / 190f, 0, 1) * (s_sky.Length - 1);
        int band = (int)down;
        float into = down - band;
        for (int i = 0; i < to.Length; i++)
        {
            int x = i - side;
            // the bands of the sky, one going into the next by a weave of points
            bool next = into > 0.5f && ((x + y & 1) == 0 || into > 0.78f);
            uint c = s_sky[Math.Min(band + (next ? 1 : 0), s_sky.Length - 1)];
            // far clouds, then nearer ones
            c = Cloud(x + scroll * 0.10f + frame * 0.012f, y, 26, 100, 221, c, 1);
            c = Cloud(x + scroll * 0.22f + frame * 0.03f, y, 40, 128, 222, c, 0);
            // hills at the horizon
            float fx = x + scroll * 0.30f, nx = x + scroll * 0.48f;
            float far = 158 - Noise(fx / 60f, 0.5f, 223) * 46 - Noise(fx / 17f, 1.5f, 224) * 9, near = 186 - Noise(nx / 44f, 2.5f, 225) * 34 - Noise(nx / 9f, 3.5f, 226) * 5;
            if (y > far) c = s_far[y > far + 7 + Noise(fx / 7f, y / 7f, 227) * 12 ? 1 : 0];
            if (y > near) c = s_near[y > near + 5 + Noise(nx / 5f, y / 5f, 228) * 9 ? 1 : 0];
            to[i] = c;
        }
    }

    private static readonly uint[] s_dusk = [Hex(0x080818), Hex(0x0C1028), Hex(0x101838), Hex(0x182448), Hex(0x243458), Hex(0x304468)];

    // The depth of a wood: trunks behind trunks, the farther the paler.
    private static readonly uint[] s_wood = [Hex(0x1C3C34), Hex(0x142C28), Hex(0x0E2020)];

    private static void Wood(Span<uint> to, int side, int y, int scroll)
    {
        for (int i = 0; i < to.Length; i++)
        {
            uint c = Mix(Hex(0x0C1C1C), Hex(0x2C5848), Math.Clamp((y - 40) / 170f, 0, 1));
            for (int row = 0; row < 3; row++)
            {
                float x = i - side + scroll * (0.25f + row * 0.17f) + 400, each = 23 + row * 15;
                int n = (int)(x / each);
                uint how = Chance(n, row, 241);
                float middle = (n + 0.25f + (how & 63) / 128f) * each, thick = 2 + row * 1.6f + (how >> 6 & 3) * 0.6f + MathF.Max(0, y - 188) * 0.14f, off = x - middle + MathF.Sin(y / 31f + n) * 1.5f;
                if (MathF.Abs(off) < thick) c = off < -thick * 0.4f ? Mix(s_wood[row], Hex(0x4C8068), 0.16f) : s_wood[row];
            }
            to[i] = c;
        }
    }

    private static void Night(Span<uint> to, int side, int y, int scroll, uint frame)
    {
        float down = Math.Clamp((y - 8) / 180f, 0, 1) * (s_dusk.Length - 1);
        int band = (int)down;
        float into = down - band;
        int moonX = 196 - scroll / 40, moonY = 62;
        for (int i = 0; i < to.Length; i++)
        {
            int x = i - side;
            uint c = s_dusk[Math.Min(band + (into > 0.5f && ((x + y & 1) == 0 || into > 0.78f) ? 1 : 0), s_dusk.Length - 1)];
            uint star = Chance(x + scroll / 20, y, 231);
            if (star % 311 == 0 && y < 150) c = (star >> 12 & 63) > (frame >> 2 & 63) ? Hex(0xF0F0FF) : Hex(0x8890B8);
            int dx = x - moonX, dy = y - moonY, d = dx * dx + dy * dy;
            if (d < 17 * 17) c = Noise(dx / 6f, dy / 6f, 232) > 0.62f ? Hex(0xD0D0B8) : Hex(0xF4F0D8);
            else if (d < 26 * 26 && (x + y & 1) == 0) c = Mix(c, Hex(0xC8C8D8), 0.25f);
            float fx = x + scroll * 0.30f, nx = x + scroll * 0.48f;
            float far = 158 - Noise(fx / 60f, 0.5f, 223) * 46 - Noise(fx / 17f, 1.5f, 224) * 9, near = 186 - Noise(nx / 44f, 2.5f, 225) * 34 - Noise(nx / 9f, 3.5f, 226) * 5;
            if (y > far) c = Hex(0x182040);
            if (y > near) c = Hex(0x101830);
            to[i] = c;
        }
    }

    private static uint Cloud(float x, int y, int size, int lowest, int seed, uint under, int dim)
    {
        if (y > lowest) return under;
        float v = Noise(x / size, y / (size * 0.42f), seed) * 0.62f + Noise(x / (size * 0.3f), y / (size * 0.16f), seed + 9) * 0.38f;
        float edge = 0.66f + Math.Max(0, (y - lowest + 26) / 26f) * 0.3f;
        if (v < edge) return under;
        float light = Noise(x / size, (y + 5) / (size * 0.42f), seed) * 0.62f;
        int tone = v > edge + 0.09f ? 3 : v > edge + 0.045f ? 2 : 1;
        if (light < 0.36f) tone--;
        return s_cloud[Math.Clamp(tone - dim, 0, 3)];
    }
}
