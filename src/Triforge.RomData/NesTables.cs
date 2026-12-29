using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Triforge.RomData;

/// <summary>
/// Tells the other versions of the two NES games by what is in them: a later revision, Europe's, a translation. The tables the games read are looked
/// for by their hashes (NesTables.bin, made by tools/nes/tables.py: no byte of a cartridge is in it), first where the USA's version has them, then
/// anywhere in their bank, and laid out where it has them. A cartridge that lacks one is refused: it is never played half right.
/// </summary>
internal static class NesTables
{
    private const int Bank = 0x4000, Long = 16;
    private const ulong Factor = 0x100000001B3;

    // A piece of the program. Kinds: 'd' a table, 'p' a table of addresses, 't' the texts (a translation has its own), 'c' the rest.
    private sealed class Piece
    {
        public int At, Size;
        public char Kind;
        public ulong Hash;
        public int? Moved;          // how far from its place it was found (null: not found)
        public bool Sure;           // long enough, and not all one number: it is that piece, not one that looks like it
        public bool IsRead => Kind is 'd' or 'p';
    }

    /// <summary>
    /// The program with its tables where the games look for them, and which game it is; null: neither of the two, or a version they cannot be played from.
    /// <paramref name="asIs"/>: nothing had to be moved.
    /// </summary>
    public static byte[] Fit(byte[] prg, out ZeldaGameId game, out bool asIs)
    {
        (game, asIs) = (ZeldaGameId.LinkToThePast, true);
        if (prg.Length != 8 * Bank)
            return null;
        using var file = typeof(NesTables).Assembly.GetManifestResourceStream("NesTables.bin");
        using var from = new BinaryReader(file);
        foreach (var one in new[] { ZeldaGameId.Zelda1, ZeldaGameId.Zelda2 })
        {
            var banks = Read(from);
            if (Laid(prg, banks, out asIs) is not { } laid)
                continue;
            game = one;
            return laid;
        }
        return null;
    }

    private static Piece[][] Read(BinaryReader from)
    {
        var all = new Piece[from.ReadInt32()];
        for (int i = 0; i < all.Length; i++)
            all[i] = new Piece { At = from.ReadInt32(), Size = from.ReadByte(), Kind = (char)from.ReadByte(), Hash = from.ReadUInt64() };
        return all.GroupBy(p => p.At / Bank).OrderBy(g => g.Key).Select(g => g.ToArray()).ToArray();
    }

    private static byte[] Laid(byte[] prg, Piece[][] banks, out bool asIs)
    {
        asIs = true;
        var all = banks.SelectMany(b => b).ToArray();
        foreach (var p in all)
            if (HashOf(prg.AsSpan(p.At, p.Size)) == p.Hash)
                (p.Moved, p.Sure) = (0, p.Size >= Long && prg.AsSpan(p.At, p.Size).ContainsAnyExcept(prg[p.At]));
        // most of it is there as it is, or it is another game (a few tables are the same in many)
        foreach (var bank in banks)
            if (bank.Any(p => p.Moved == null)) Look(prg, bank);
        int read = all.Where(p => p.IsRead).Sum(p => p.Size), found = all.Where(p => p.IsRead && p.Moved != null).Sum(p => p.Size);
        if (found * 10 < read * 6 || banks.Any(b => b.Where(p => p.IsRead && p.Moved != null).Sum(p => p.Size) * 4 < b.Where(p => p.IsRead).Sum(p => p.Size)))
            return null;
        bool moved = all.Any(p => p.Moved is { } far && far != 0);

        var laid = (byte[])prg.Clone();
        foreach (var bank in banks)
        {
            // nothing of it has moved: what is not the same in it is that version's own (its words, its colours), in the same place
            if (bank.All(p => !p.IsRead || p.Moved is null or 0) && (!moved || bank.All(p => p.Kind != 'p' || p.Moved != null)))
                continue;
            asIs = false;
            if (!Addresses(prg, bank, banks, laid) || bank.Any(p => p.Kind == 'd' && p.Moved == null))
                return null;
            foreach (var p in bank.Where(p => p.Kind != 'p' && p.Moved is { } far && far != 0))
                prg.AsSpan(p.At + p.Moved.Value, p.Size).CopyTo(laid.AsSpan(p.At));
        }
        return laid;
    }

    // Looks for a bank's pieces in all of the bank; one too short to be sure of, where its neighbours went.
    private static void Look(byte[] prg, Piece[] bank)
    {
        int start = bank[0].At / Bank * Bank;
        var whole = prg.AsSpan(start, Bank);
        foreach (var size in bank.Where(p => p.Moved == null && p.Size >= Long).GroupBy(p => p.Size))
        {
            var wanted = size.ToLookup(p => p.Hash);
            ulong first = 1, h = 0;
            for (int i = 1; i < size.Key; i++) first *= Factor;
            for (int i = 0; i < Bank; i++)
            {
                if (i >= size.Key) h -= (whole[i - size.Key] + 1UL) * first;
                h = h * Factor + whole[i] + 1;
                int at = i - size.Key + 1;
                if (at < 0) continue;
                foreach (var p in wanted[h])
                    if (whole.Slice(at, size.Key).ContainsAnyExcept(whole[at]) && (p.Moved == null || Math.Abs(start + at - p.At) < Math.Abs(p.Moved.Value))) (p.Moved, p.Sure) = (start + at - p.At, true);
            }
        }
        // one that went somewhere by itself is another that looks like it; and the short ones are where their neighbours went
        for (int i = 0; i < bank.Length; i++)
            if (bank[i] is { Sure: true, Moved: not 0 } p && !Around(bank, i).Contains(p.Moved.Value)) (p.Moved, p.Sure) = (null, false);
        for (int i = 0; i < bank.Length; i++)
        {
            var p = bank[i];
            if (p.Sure) continue;
            p.Moved = null;
            foreach (int far in Around(bank, i))
                if (Inside(p, far) && HashOf(prg.AsSpan(p.At + far, p.Size)) == p.Hash) { p.Moved = far; break; }
        }
    }

    private static bool Inside(Piece p, int far) => p.At + far >= p.At / Bank * Bank && p.At + far + p.Size <= (p.At / Bank + 1) * Bank;

    // How far the nearest pieces before and after that one that are surely found have moved.
    private static IEnumerable<int> Around(Piece[] bank, int i)
    {
        int a = i - 1, b = i + 1;
        while (a >= 0 && !bank[a].Sure) a--;
        while (b < bank.Length && !bank[b].Sure) b++;
        if (a >= 0) yield return bank[a].Moved.Value;
        if (b < bank.Length) yield return bank[b].Moved.Value;
        yield return 0;
    }

    // A bank's tables of addresses, where the games look for them. One that is not the same must be, once what it points at is moved back; whether all are.
    private static bool Addresses(byte[] prg, Piece[] bank, Piece[][] banks, byte[] laid)
    {
        for (int i = 0; i < bank.Length; i++)
        {
            var p = bank[i];
            if (p.Kind != 'p') continue;
            var made = p.Moved is { } moved ? prg.AsSpan(p.At + moved, p.Size).ToArray()
                : Around(bank, i).Distinct().Where(far => Inside(p, far)).Select(far => MovedBack(prg.AsSpan(p.At + far, p.Size), p.Hash, bank, banks)).FirstOrDefault(m => m != null);
            if (made == null) return false;
            made.CopyTo(laid.AsSpan(p.At));
        }
        return true;
    }

    // That table with each of its addresses where the USA's version has what it points at; null: it is another table. Which of two places an address
    // near one that has moved belongs to, and which bank, only the table's hash tells: each is tried.
    private static byte[] MovedBack(ReadOnlySpan<byte> table, ulong hash, Piece[] bank, Piece[][] banks)
    {
        var choices = new int[table.Length / 2][];
        int all = 1;
        for (int k = 0; k < choices.Length; k++)
        {
            int to = BinaryPrimitives.ReadUInt16LittleEndian(table[(2 * k)..]);
            var lower = to >= 0xC000 ? [banks[7]] : to < 0x8000 ? [] : bank == banks[7] ? banks : new[] { bank };
            choices[k] = lower.SelectMany(b => new[] { MovedAt(b, to, false), MovedAt(b, to, true) }).DefaultIfEmpty().Distinct().Select(far => to - far).ToArray();
            if ((all *= choices[k].Length) > 4096) return null;
        }
        var made = new byte[table.Length];
        for (int one = 0; one < all; one++)
        {
            for (int k = 0, left = one; k < choices.Length; left /= choices[k++].Length)
                BinaryPrimitives.WriteUInt16LittleEndian(made.AsSpan(2 * k), (ushort)choices[k][left % choices[k].Length]);
            if (HashOf(made) == hash) return made;
        }
        return null;
    }

    // How far what is at an address now has moved: as the piece that is there, or as the last one before it (ahead: the first one after it).
    private static int MovedAt(Piece[] bank, int address, bool ahead)
    {
        int at = bank[0].At / Bank * Bank + (address & Bank - 1), end = int.MinValue, next = int.MaxValue, before = 0, after = 0;
        foreach (var p in bank)
        {
            if (!p.Sure) continue;
            int from = p.At + p.Moved.Value;
            if (from <= at && from + p.Size > end) (end, before) = (from + p.Size, p.Moved.Value);
            if (from > at && from < next) (next, after) = (from, p.Moved.Value);
        }
        return ahead && at >= end && next != int.MaxValue ? after : before;
    }

    private static ulong HashOf(ReadOnlySpan<byte> piece)
    {
        ulong h = 0;
        foreach (byte b in piece) h = h * Factor + b + 1;
        return h;
    }
}
