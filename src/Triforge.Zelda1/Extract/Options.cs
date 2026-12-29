/*
   Copyright 2016 Aldo J. Nunez

   Licensed under the Apache License, Version 2.0.
   See the LICENSE text file for details.
*/

// Modified by Joseph Lennox 2014, and for Triforge: everything is read from and made in memory.

using System.Drawing;

namespace Triforge.Zelda1.Extract;

/// <summary>The cartridge read, and what was made from it.</summary>
internal sealed class Options
{
    private const int FileHeader = 16;   // (the extractor's places are those of a .nes file, its header counted)
    private readonly byte[] _rom;

    public readonly Dictionary<string, byte[]> Files = new();

    public Options(byte[] prg)
    {
        _rom = new byte[FileHeader + prg.Length];
        prg.CopyTo(_rom, FileHeader);
    }

    public Stream OpenRom() => new MemoryStream(_rom, writable: false);
    public void AddFile(string name, byte[] data) => Files[name] = data;
    public void AddFile(string name, Bitmap picture) => Files[name] = picture.ToBytes();
    public OptionsStream AddStream(string name) => new(name, this);
}

internal sealed class OptionsStream(string name, Options options) : MemoryStream
{
    protected override void Dispose(bool disposing)
    {
        options.AddFile(name, ToArray());
        base.Dispose(disposing);
    }
}

/// <summary>A picture being made: its colours, one after the other.</summary>
internal sealed class Bitmap(int width, int height) : IDisposable
{
    private readonly int[] _colours = new int[width * height];

    public int Width => width;
    public int Height => height;
    public void SetPixel(int x, int y, Color c) => _colours[y * width + x] = c.ToArgb();
    public Color GetPixel(int x, int y) => Color.FromArgb(_colours[y * width + x]);

    public void Blacken(int x, int y, int w, int h)
    {
        for (int j = y; j < y + h; j++)
            _colours.AsSpan(j * width + x, w).Fill(Color.Black.ToArgb());
    }

    /// <summary>Its size, then a byte for each point: 0 (nothing) or its colour 0 to 3 in a palette.</summary>
    public byte[] ToBytes()
    {
        var made = new byte[8 + _colours.Length];
        BitConverter.TryWriteBytes(made.AsSpan(0), width);
        BitConverter.TryWriteBytes(made.AsSpan(4), height);
        for (int i = 0; i < _colours.Length; i++)
            made[8 + i] = (uint)_colours[i] >> 24 == 0 ? (byte)0 : (byte)((_colours[i] >> 16 & 255) / 16 & 3);
        return made;
    }

    public void Dispose() { }
}
