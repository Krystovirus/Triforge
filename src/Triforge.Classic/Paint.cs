namespace Triforge.Classic;

/// <summary>
/// What the new pictures of the two NES games are painted with: chance that is always the same at a place, soft noise, and the tones of a colour from
/// its shade to its light. Colours are 0xAABBGGRR, as a texture takes them.
/// </summary>
public static class Paint
{
    public static uint Rgb(int r, int g, int b) => 0xFF000000 | (uint)b << 16 | (uint)g << 8 | (uint)r;
    public static uint Hex(uint rgb) => 0xFF000000 | (rgb & 0xFF) << 16 | rgb & 0xFF00 | rgb >> 16 & 0xFF;

    /// <summary>A number that looks drawn by chance, the same each time for a place.</summary>
    public static uint Chance(int x, int y, int what = 0)
    {
        uint h = (uint)x * 0x9E3779B1 ^ (uint)y * 0x85EBCA77 ^ (uint)what * 0xC2B2AE3D;
        h ^= h >> 15; h *= 0x2C1B3C6D; h ^= h >> 12; h *= 0x297A2D39;
        return h ^ h >> 15;
    }

    /// <summary>From 0 to 1, going softly from a point to the next, one apart.</summary>
    public static float Noise(float x, float y, int what = 0)
    {
        int x0 = (int)MathF.Floor(x), y0 = (int)MathF.Floor(y);
        float fx = x - x0, fy = y - y0;
        fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        float At(int i, int j) => (Chance(x0 + i, y0 + j, what) & 0xFFFF) / 65535f;
        float up = At(0, 0) + (At(1, 0) - At(0, 0)) * fx, down = At(0, 1) + (At(1, 1) - At(0, 1)) * fx;
        return up + (down - up) * fy;
    }

    public static uint Mix(uint a, uint b, float t)
    {
        int k = (int)(Math.Clamp(t, 0f, 1f) * 256);
        uint ra = a & 0xFF00FF, ga = a & 0xFF00, rb = b & 0xFF00FF, gb = b & 0xFF00;
        return 0xFF000000 | (uint)(ra + ((long)rb - ra) * k / 256) & 0xFF00FF | (uint)(ga + ((long)gb - ga) * k / 256) & 0xFF00;
    }

    public static uint Dim(uint c, float light) => 0xFF000000 | (uint)Math.Min(255, (c & 255) * light) | (uint)Math.Min(255, (c >> 8 & 255) * light) << 8 | (uint)Math.Min(255, (c >> 16 & 255) * light) << 16;

    /// <summary>
    /// The tones of a flat colour, from its darkest shade (0) to its brightest light (<see cref="Tones"/> - 1); the colour itself is in the middle.
    /// A shade turns to blue and a light to yellow, as a painter's do.
    /// </summary>
    public const int Tones = 7;

    public static uint[] Ramp(uint colour)
    {
        float r = colour & 255, g = colour >> 8 & 255, b = colour >> 16 & 255;
        var ramp = new uint[Tones];
        for (int i = 0; i < Tones; i++)
        {
            float t = (i - 3) / 3f;                 // -1 the darkest, 1 the brightest
            float k = t < 0 ? 1 + t * 0.66f : 1, up = t > 0 ? t * 0.55f : 0;
            float rr = r * k * (t < 0 ? 1 + t * 0.10f : 1), gg = g * k, bb = b * k + (t < 0 ? -t * 18 : 0);
            rr += (255 - rr) * up; gg += (250 - gg) * up * 0.96f; bb += (215 - bb) * up * 0.72f * (bb < 215 ? 1 : 0);
            ramp[i] = Rgb((int)Math.Clamp(rr, 0, 255), (int)Math.Clamp(gg, 0, 255), (int)Math.Clamp(bb, 0, 255));
        }
        return ramp;
    }

    /// <summary>
    /// A flat shape given a relief: how much light each of its points has, -1 to 1, from the upper left, as if it was as thick as it is wide.
    /// <paramref name="inside"/>: its points, width x height; <paramref name="deep"/>: how far from its edge it goes on rising.
    /// </summary>
    public static float[] Relief(bool[] inside, int width, int height, int deep)
    {
        // how far each point is from the outside, in thirds of a point
        var far = new int[inside.Length];
        int most = deep * 3;
        for (int i = 0; i < far.Length; i++) far[i] = inside[i] ? most : 0;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++) Near(x, y, -1);
        for (int y = height - 1; y >= 0; y--)
            for (int x = width - 1; x >= 0; x--) Near(x, y, 1);
        void Near(int x, int y, int way)
        {
            int at = y * width + x, v = far[at];
            if (v == 0) return;
            if ((uint)(x + way) < (uint)width) v = Math.Min(v, far[at + way] + 3);
            if ((uint)(y + way) < (uint)height)
            {
                v = Math.Min(v, far[at + way * width] + 3);
                if (x > 0) v = Math.Min(v, far[at + way * width - 1] + 4);
                if (x < width - 1) v = Math.Min(v, far[at + way * width + 1] + 4);
            }
            far[at] = v;
        }
        // a dome: steep at its edge, flat at its top
        var high = new float[far.Length];
        for (int i = 0; i < high.Length; i++) { float t = far[i] / (float)most; high[i] = deep * 0.9f * MathF.Sqrt(Math.Max(0, 1 - (1 - t) * (1 - t))); }
        var light = new float[far.Length];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int at = y * width + x;
                if (!inside[at]) continue;
                float left = x > 0 ? high[at - 1] : 0, right = x < width - 1 ? high[at + 1] : 0, up = y > 0 ? high[at - width] : 0, down = y < height - 1 ? high[at + width] : 0;
                float dx = (left - right) / 2, dy = (up - down) / 2, n = MathF.Sqrt(dx * dx + dy * dy + 1);
                // (dx, dy, 1): the way the point faces; the light is up on the left
                light[at] = Math.Clamp((dx * -0.52f + dy * -0.62f + 0.59f) / n * 1.55f - 0.72f, -1, 1);
            }
        return light;
    }
}
