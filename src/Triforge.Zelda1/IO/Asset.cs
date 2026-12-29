using System.Diagnostics;

namespace Triforge.Zelda1.IO;

/// <summary>A part of the game made from the player's ROM (LozExtractor), by its name.</summary>
[DebuggerDisplay("{Filename}")]
internal readonly struct Asset
{
    [Triforge.Classic.Unkept] private static Dictionary<string, byte[]> s_all = new();

    private readonly byte[] _data;

    public string Filename { get; }

    public Asset(string filename)
    {
        Filename = filename;
        _data = s_all.TryGetValue(filename, out var data) ? data : throw new InvalidDataException($"The game has no part named {filename}.");
    }

    /// <summary>Reads the cartridge's program: once, before the game is made.</summary>
    public static void Load(byte[] prg) => s_all = Extract.LozExtractor.Extract(prg);

    public byte[] ReadAllBytes() => _data;
    public MemoryStream GetStream() => new(_data);
}
