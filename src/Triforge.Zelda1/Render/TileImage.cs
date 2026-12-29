using Triforge.Classic;
using Triforge.Zelda1.IO;

namespace Triforge.Zelda1.Render;

/// <summary>A sheet of points, 0 to 3: colours of a palette chosen as it is drawn.</summary>
internal sealed class TileImage : IDisposable, INamedThing
{
    /// <summary>The part of the game it was made from.</summary>
    public string KeptName { get; }

    private readonly byte[] _points;
    private readonly int _width;

    public TileImage(Asset asset)
    {
        KeptName = asset.Filename;
        var data = asset.ReadAllBytes();
        _width = BitConverter.ToInt32(data, 0);
        _points = data[8..];
    }

    public void Draw(int fromX, int fromY, int width, int height, int x, int y, ReadOnlySpan<uint> palette, DrawingFlags flags) =>
        Graphics.Picture.Draw(_points, _width, fromX, fromY, width, height, x, y, palette,
            (flags & DrawingFlags.FlipHorizontal) != 0, (flags & DrawingFlags.FlipVertical) != 0, (flags & DrawingFlags.NoTransparency) != 0);

    /// <summary>Its points, line by line, and how many a line has.</summary>
    public (byte[] Points, int Stride) Sheet => (_points, _width);

    public void Dispose() { }
}

/// <summary>Colours by name, 0xAARRGGBB.</summary>
internal static class Colours
{
    public const uint Black = 0xff000000;
}
