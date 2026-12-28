using Triforge.Classic;

namespace Triforge.Zelda2;

/// <summary>
/// What Zelda II shows: the two screens of squares it writes its places into, its colours and its 64 sprites, and how it asks for them
/// (the numbers it writes at $2000 to $2007). The picture is drawn from that once a frame.
/// </summary>
public sealed partial class Screen
{
    private readonly byte[] _chr;
    private readonly byte[] _squares = new byte[0x800];
    private readonly byte[] _colours = new byte[32];
    private readonly byte[] _sprites = new byte[0x100];

    internal int Mirroring;                   // 2: the two screens side by side, 3: one over the other, 0 and 1: one alone
    internal bool Halves;                     // the two halves of the pictures are put in each on its own
    internal int LowPictures, HighPictures;

    private int _control, _show, _address, _asked;
    private bool _second;
    private byte _held;

    // The picture of a frame has two parts: over the line sprite 0 is on the numbers and the hearts, which stay; under it the place, which goes along.
    private struct Part { public int X, Y, Control; public bool Straight; }
    private Part _top, _under;
    private bool _split;

    internal bool CallsFrames => (_control & 0x80) != 0;

    internal Screen(byte[] chr) => _chr = chr;

    internal void Reset()
    {
        Array.Clear(_squares); Array.Clear(_colours); Array.Clear(_sprites);
        (_control, _show, _address, _asked, _second, _split) = (0, 0, 0, 0, false, false);
        (_top, _under) = (default, default);
    }

    internal void BeginFrame()
    {
        // what is still asked for goes on as it was
        if (_split) { _top.X = _under.X; _top.Control = _under.Control; }
        _split = false;
    }

    internal void TakeSprites(ReadOnlySpan<byte> from) => from.CopyTo(_sprites);

    internal byte Read(int which)
    {
        if (which == 2)
        {
            // the game waits for the line of sprite 0: from here on it asks for what is under it
            _second = false;
            return 0x80;
        }
        if (which != 7) return 0;
        byte v = _held;
        int at = _address & 0x3FFF;
        _held = at < 0x2000 ? _chr[Picture(at)] : _squares[Square(at)];
        if (at >= 0x3F00) v = _colours[Colour(at)];
        Along();
        return v;
    }

    /// <summary>The game waited for the line under its counters.</summary>
    internal byte AfterCounters()
    {
        _second = false;
        if (!_split) { _split = true; _under = _top; _under.Straight = false; }
        return 0xC0;
    }

    internal void Write(int which, byte v)
    {
        ref Part part = ref _split ? ref _under : ref _top;
        switch (which)
        {
            case 0: _control = part.Control = v; break;
            case 1: _show = v; break;
            case 5:
                if (!_second) part.X = v; else if (!_split) part.Y = v;
                _second = !_second;
                break;
            case 6:
                if (!_second) { _asked = v; _second = true; break; }
                _address = _asked << 8 & 0x3F00 | v;
                _second = false;
                if (_split)
                {
                    // asked for so, the place is where that square is
                    part.Control = part.Control & ~3 | _address >> 10 & 3;
                    part.X = (_address & 31) << 3 | part.X & 7;
                    part.Y = (_address >> 5 & 31) << 3 | _address >> 12 & 3;
                    part.Straight = true;
                }
                break;
            case 7:
                int at = _address & 0x3FFF;
                if (at >= 0x3F00) _colours[Colour(at)] = (byte)(v & 63);
                else if (at >= 0x2000) _squares[Square(at)] = v;
                Along();
                break;
        }
    }

    private void Along() => _address = _address + ((_control & 4) != 0 ? 32 : 1) & 0x7FFF;

    private static int Colour(int at) => (at & 3) == 0 ? at & 15 : at & 31;

    private int Square(int at) => Mirroring switch
    {
        0 => at & 0x3FF, 1 => 0x400 | at & 0x3FF, 2 => at & 0x7FF, _ => (at & 0x800) >> 1 | at & 0x3FF,
    };

    private int Picture(int at) => (Halves ? (at < 0x1000 ? LowPictures : HighPictures) << 12 | at & 0xFFF : (LowPictures & 30) << 12 | at) % _chr.Length;

    // ---- The picture

    /// <summary>The line the counters end at: under sprite 0.</summary>
    private int SplitLine => Math.Min(240, _sprites[0] + 1 + Tall);
    private int Tall => (_top.Control & 0x20) != 0 ? 16 : 8;

    public void Draw(ClassicPicture picture)
    {
        picture.Unclip();
        uint back = ClassicColours.All[_colours[0]];
        picture.Fill(back);
        Span<bool> solid = stackalloc bool[picture.Width];
        int line = _split ? SplitLine : 240;
        for (int y = 0; y < 240; y++)
        {
            ref Part part = ref y < line ? ref _top : ref _under;
            solid.Clear();
            int from = y < line || !part.Straight ? _top.Y + y : part.Y + y - line;
            if ((_show & 8) != 0) Line(picture, y, from, part, solid);
            if ((_show & 16) != 0) Sprites(picture, y, solid);
        }
    }

    private void Line(ClassicPicture picture, int y, int from, in Part part, Span<bool> solid)
    {
        int tableY = part.Control >> 1 & 1;
        while (from >= 240) { from -= 240; tableY ^= 1; }
        int pictures = (part.Control & 16) << 8, width = picture.Width, to = y * width;
        for (int i = 0; i < width; i++)
        {
            int x = i - picture.Side + part.X + (part.Control & 1) * 256 & 511;
            int table = 0x2000 | tableY << 11 | (x & 256) << 2;
            int column = x >> 3 & 31, row = from >> 3;
            int tile = pictures | _squares[Square(table | row << 5 | column)] << 4 | from & 7;
            int bit = 7 - (x & 7), p = _chr[Picture(tile)] >> bit & 1 | (_chr[Picture(tile | 8)] >> bit & 1) << 1;
            if (p == 0) continue;
            int four = _squares[Square(table | 0x3C0 | row >> 2 << 3 | column >> 2)] >> ((row & 2) << 1 | column & 2) & 3;
            picture.Pixels[to + i] = ClassicColours.Swapped[_colours[four << 2 | p]];
            solid[i] = true;
        }
    }

    private void Sprites(ClassicPicture picture, int y, Span<bool> solid)
    {
        int tall = Tall, width = picture.Width;
        for (int n = 63; n >= 0; n--)
        {
            int row = y - _sprites[n * 4] - 1;
            if ((uint)row >= (uint)tall) continue;
            int tile = _sprites[n * 4 + 1], how = _sprites[n * 4 + 2], x = _sprites[n * 4 + 3];
            if ((how & 0x80) != 0) row = tall - 1 - row;
            int at = tall == 16 ? (tile & 1) << 12 | (tile & 0xFE | row >> 3) << 4 | row & 7 : (_top.Control & 8) << 9 | tile << 4 | row;
            int low = _chr[Picture(at)], high = _chr[Picture(at | 8)];
            for (int i = 0; i < 8 && x + i < 256; i++)
            {
                int bit = (how & 0x40) != 0 ? i : 7 - i, p = low >> bit & 1 | (high >> bit & 1) << 1, on = x + i + picture.Side;
                if (p == 0 || (how & 0x20) != 0 && solid[on]) continue;
                picture.Pixels[y * width + on] = ClassicColours.Swapped[_colours[16 | (how & 3) << 2 | p]];
            }
        }
    }
}
