using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Triforge.RomData;

/// <summary>The games a profile may play. A game data without one named (every one made before) is A Link to the Past.</summary>
public enum ZeldaGameId
{
    LinkToThePast,
    /// <summary>The Legend of Zelda (NES, 1986).</summary>
    Zelda1,
    /// <summary>Zelda II: The Adventure of Link (NES, 1987).</summary>
    Zelda2,
}

/// <summary>A version of one of the two NES games, known by its cartridge's CRC-32 (the file without its 16-byte header).</summary>
public sealed record NesVersion(uint Crc32, ZeldaGameId Game, string Language, string Label, bool Playable = false);

/// <summary>
/// An NES ROM file (.nes): its iNES header taken away, so that a file with another header is still the same cartridge.
/// </summary>
public sealed class NesRom
{
    private const int HeaderSize = 16, TrainerSize = 512, PrgBank = 0x4000, ChrBank = 0x2000;

    /// <summary>The cartridges known by name.</summary>
    public static readonly IReadOnlyList<NesVersion> Known = new NesVersion[]
    {
        new(0x3FE272FB, ZeldaGameId.Zelda1, "us", "USA", Playable: true),
        new(0xEAF7ED72, ZeldaGameId.Zelda1, "us", "USA, Rev 1"),
        new(0xC452304E, ZeldaGameId.Zelda1, "ru", "Russian translation", Playable: true),
        new(0xBA322865, ZeldaGameId.Zelda2, "us", "USA", Playable: true),
        new(0x65D372E6, ZeldaGameId.Zelda2, "ru", "Russian translation", Playable: true),
    };

    /// <summary>The cartridge's program, in 16 KB banks.</summary>
    public byte[] Prg { get; }
    /// <summary>Its pictures, in 8 KB banks; empty when the program holds them itself (The Legend of Zelda).</summary>
    public byte[] Chr { get; }
    /// <summary>CRC-32 of the program and the pictures: what tells one cartridge from another.</summary>
    public uint Crc32 { get; }
    /// <summary>Which version it is; null: none that is known.</summary>
    public NesVersion Version { get; }

    /// <summary>The name of a game, for the player.</summary>
    public static string NameOf(ZeldaGameId game) => game switch
    {
        ZeldaGameId.Zelda1 => "The Legend of Zelda",
        ZeldaGameId.Zelda2 => "Zelda II: The Adventure of Link",
        _ => "A Link to the Past",
    };

    /// <summary>Whether a file is an NES ROM (it begins with "NES" and 0x1A), whatever its name says.</summary>
    public static bool Is(ReadOnlySpan<byte> file) =>
        file.Length > HeaderSize && file[0] == 'N' && file[1] == 'E' && file[2] == 'S' && file[3] == 0x1a;

    public NesRom(byte[] file)
    {
        if (!Is(file))
            throw new InvalidDataException("This file is not an NES ROM.");
        int at = HeaderSize + ((file[6] & 4) != 0 ? TrainerSize : 0);
        int prg = file[4] * PrgBank, chr = file[5] * ChrBank;
        if (file.Length < at + prg + chr)
            throw new InvalidDataException("This NES ROM is cut short: a part of it is missing.");
        Prg = file.AsSpan(at, prg).ToArray();
        Chr = file.AsSpan(at + prg, chr).ToArray();
        Crc32 = ~Add(Add(uint.MaxValue, Prg), Chr);
        Version = Known.FirstOrDefault(v => v.Crc32 == Crc32);
    }

    private static uint Add(uint crc, ReadOnlySpan<byte> bytes)
    {
        foreach (byte b in bytes)
        {
            crc ^= b;
            for (int i = 0; i < 8; i++)
                crc = (crc & 1) != 0 ? crc >> 1 ^ 0xEDB88320 : crc >> 1;
        }
        return crc;
    }
}
