using Triforge.Classic;

namespace Triforge.Zelda2;

/// <summary>
/// The sound chip Zelda II plays on: what the game writes to it in each of its frames is kept, and played a frame at a time as the sound is taken.
/// </summary>
public sealed class Zelda2Sound : NesSound
{
    private readonly Queue<(byte Where, byte What)[]> _frames = new();
    private readonly List<(byte, byte)> _now = new();
    private readonly bool _heard;

    public Zelda2Sound(byte[] prg, int rate) : base(0, Math.Max(rate, 1))
    {
        _heard = rate > 0;
        Array.Copy(prg, 0x1C000, _m, 0xC000, 0x4000);   // (the samples are in the bank that is always in)
    }

    internal void Write(int where, byte what)
    {
        if (_heard) _now.Add(((byte)where, what));
    }

    internal void EndFrame()
    {
        if (!_heard) return;
        lock (_frames) _frames.Enqueue(_now.ToArray());
        _now.Clear();
    }

    protected override void NextFrame()
    {
        lock (_frames)
        {
            // (a frame late at most: when the game goes faster than its sound, what it asked meanwhile is asked at once)
            int most = _frames.Count > 4 ? _frames.Count - 2 : 1;
            for (int i = 0; i < most && _frames.TryDequeue(out var asked); i++)
                foreach (var (where, what) in asked)
                    Write(0x4000 + where, what);
        }
        PlayChip();
    }
}
