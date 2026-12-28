using System;
using System.IO;
using Triforge.Classic;
using Triforge.RomData;
using Triforge.Zelda1;
using Triforge.Zelda2;

namespace Triforge.Host.Classic;

/// <summary>
/// The two NES games beside A Link to the Past: the launcher gives the program the player's own .nes file in place of the
/// game's data (--assets), and the engine that plays it starts (<see cref="ClassicEngine"/>).
/// </summary>
public static class ClassicStart
{
    /// <summary>The file is an NES ROM: one of these games is played.</summary>
    public static bool Is(string file)
    {
        if (!File.Exists(file))
            return false;
        var begin = new byte[32];
        using var f = File.OpenRead(file);
        return NesRom.Is(begin.AsSpan(0, f.Read(begin)));
    }

    /// <summary>The game of that file; <paramref name="soundRate"/>: samples a second.</summary>
    internal static IClassicGame Make(string file, string saves, int soundRate)
    {
        var rom = new NesRom(File.ReadAllBytes(file));
        return (rom.Version is { Playable: true } v ? v.Game : ZeldaGameId.LinkToThePast) switch
        {
            ZeldaGameId.Zelda1 => new Zelda1Game(rom.Prg, rom.Version.Language, saves, soundRate),
            ZeldaGameId.Zelda2 => new Zelda2Game(rom.Prg, rom.Chr, saves, soundRate),
            _ => throw new InvalidDataException("This NES ROM is not one Triforge plays."),
        };
    }
}
