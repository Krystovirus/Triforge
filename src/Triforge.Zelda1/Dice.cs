using Triforge.Classic;

namespace Triforge.Zelda1;

/// <summary>What the game leaves to chance: numbers that follow from the one before, so that a moment taken up again goes on as it did.</summary>
internal sealed class Dice : Random
{
    [Unkept] public static readonly Dice Now = new();
    private static ulong s_last = (ulong)Environment.TickCount64 * 0x9E3779B97F4A7C15 | 1;

    private static uint Roll()
    {
        s_last ^= s_last << 13; s_last ^= s_last >> 7; s_last ^= s_last << 17;
        return (uint)(s_last >> 32);
    }

    protected override double Sample() => Roll() / 4294967296.0;
    public override int Next() => (int)(Roll() >> 1);
    public override int Next(int maxValue) => maxValue <= 1 ? 0 : (int)((ulong)Roll() * (ulong)maxValue >> 32);
    public override int Next(int minValue, int maxValue) => minValue + Next(maxValue - minValue);
    public override void NextBytes(byte[] buffer) => NextBytes(buffer.AsSpan());
    public override void NextBytes(Span<byte> buffer) { for (int i = 0; i < buffer.Length; i++) buffer[i] = (byte)Roll(); }
}
