namespace Triforge.Classic;

/// <summary>
/// The picture a game draws into: the NES's 256 x 240, with as many columns more on each side as the player's screen has the
/// room for. Column 0 is the NES's own first one: the sides are at negative columns and from 256.
/// </summary>
public sealed class ClassicPicture
{
    public const int NesWidth = 256, NesHeight = 240;

    /// <summary>Columns more on each side.</summary>
    public int Side { get; private set; }
    public int Width => NesWidth + 2 * Side;
    public int Height => NesHeight;
    /// <summary>The colours, line by line: 0xAABBGGRR, as a texture takes them.</summary>
    public uint[] Pixels { get; private set; } = new uint[NesWidth * NesHeight];

    private int _left, _top, _right = NesWidth, _bottom = NesHeight;   // (in the picture's own columns)

    public void Shape(int side)
    {
        if (side == Side)
            return;
        Side = side;
        Pixels = new uint[Width * Height];
        Unclip();
    }

    /// <summary>Nothing is drawn outside that rectangle (the NES's columns) until <see cref="Unclip"/>.</summary>
    public void Clip(int x, int y, int width, int height)
    {
        _left = Math.Clamp(x + Side, 0, Width);
        _right = Math.Clamp(x + Side + width, 0, Width);
        _top = Math.Clamp(y, 0, Height);
        _bottom = Math.Clamp(y + height, 0, Height);
    }

    public void Unclip() => (_left, _top, _right, _bottom) = (0, 0, Width, Height);

    /// <summary>One colour everywhere in the clip.</summary>
    public void Fill(uint argb)
    {
        for (int y = _top; y < _bottom && _right > _left; y++)
            Pixels.AsSpan(y * Width + _left, _right - _left).Fill(Swapped(argb));
    }

    /// <summary>
    /// A part of a sheet of points (0 to 3, colours of a palette of four, as 0xAARRGGBB). Colour 0 shows what is under it,
    /// unless <paramref name="solid"/>.
    /// </summary>
    public void Draw(byte[] points, int stride, int fromX, int fromY, int width, int height, int x, int y,
        ReadOnlySpan<uint> palette, bool flipX, bool flipY, bool solid)
    {
        x += Side;
        int first = Math.Max(0, _left - x), last = Math.Min(width, _right - x);
        Span<uint> colours = stackalloc uint[4];
        for (int i = 0; i < 4; i++)
            colours[i] = Swapped(palette[i]);
        for (int j = Math.Max(0, _top - y); j < height && y + j < _bottom; j++)
        {
            int row = (fromY + (flipY ? height - 1 - j : j)) * stride, to = (y + j) * Width + x;
            if (row < 0 || row + stride > points.Length)
                continue;
            for (int i = first; i < last; i++)
            {
                int at = fromX + (flipX ? width - 1 - i : i);
                if ((uint)at >= (uint)stride)
                    continue;
                int p = points[row + at];
                if (p != 0 || solid)
                    Pixels[to + i] = colours[p];
            }
        }
    }

    /// <summary>What is drawn in these columns (the NES's), dimmed: <paramref name="keep"/> of 256 parts of its light stay.</summary>
    public void Dim(int x, int y, int width, int height, int keep)
    {
        for (int j = Math.Max(0, y); j < Math.Min(Height, y + height); j++)
            for (int i = Math.Max(0, x + Side); i < Math.Min(Width, x + Side + width); i++)
            {
                uint c = Pixels[j * Width + i];
                Pixels[j * Width + i] = 0xff000000 | ((c & 0xff00ff) * (uint)keep >> 8 & 0xff00ff) | ((c >> 8 & 0xff) * (uint)keep & 0xff00);
            }
    }

    private static uint Swapped(uint argb) => 0xff000000 | (argb & 0xff) << 16 | argb & 0xff00 | argb >> 16 & 0xff;
}
