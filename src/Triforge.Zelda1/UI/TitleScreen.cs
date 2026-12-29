using Triforge.Classic;
using Triforge.Zelda1.Render;

namespace Triforge.Zelda1.UI;

/// <summary>
/// The title, its night, then the story and the treasures that go by, before the choice of the game file. Its pictures, its texts, its colours and the order
/// of it all are read from the cartridge.
/// </summary>
internal sealed class TitleScreen
{
    // Where the cartridge has them: the bank, then the address there.
    private static int At(int bank, int address) => bank << 14 | address & 0x3FFF;
    private static readonly int s_things = At(2, 0x807F), s_letters = At(2, 0x877F), s_marks = At(2, 0x8E7F), s_titleThings = At(1, 0x8DB4), s_titleGround = At(1, 0x96B4),
        s_titleMap = At(6, 0xA869), s_storyMap = At(6, 0xA3FE), s_leaves = At(2, 0x90EE), s_lines = At(2, 0x915E), s_left = At(2, 0x9240), s_right = At(2, 0x9256),
        s_lastTiles = At(2, 0x926A), s_lastHow = At(2, 0x9282), s_texts = At(2, 0x94AD), s_titleColours = At(2, 0x94F1), s_storyColours = At(2, 0x9552), s_night = At(2, 0x9969), s_nightTimes = At(2, 0x9B69);

    private const int Lines = 175, Leaves = 28, Rows = 22;

    private readonly Game _game;
    private readonly byte[] _prg, _points = new byte[0x2000], _map = new byte[0x800], _colours = new byte[32];

    private enum Part { Title, Night, Rise, Read, Treasures, End }
    private Part _part;
    private int _time, _frame;

    // the title
    private int _glow, _glowTime, _night, _nightTime;
    private readonly int[] _waves = new int[3];
    // the story
    private int _view, _line, _text, _row, _gone, _nextTile, _nextShade;
    private readonly List<(int Item, int X, int Y)> _shown = new();

    /// <summary>The player pressed Start: the choice of the game file is next.</summary>
    public bool Over { get; private set; }

    public TitleScreen(Game game, byte[] prg)
    {
        (_game, _prg) = (game, prg);
        void Put(int from, int size, int to) => Array.Copy(prg, from, _points, to, size);
        Put(s_things, 0x700, 0); Put(s_letters, 0x700, 0x1000); Put(s_marks, 0xE0, 0x1F20); Put(s_titleThings, 0x900, 0x700); Put(s_titleGround, 0x820, 0x1700);
        Begin();
    }

    /// <summary>The cartridge has all of it where it is looked for.</summary>
    public static bool IsIn(byte[] prg) => prg.Length >= 0x20000 && prg.AsSpan(s_leaves, 4).SequenceEqual(new byte[] { 0x77, 0xCA, 0xC2, 0xD0 }) && prg.AsSpan(s_nightTimes, 4).SequenceEqual(new byte[] { 8, 8, 6, 5 });

    private void Begin()
    {
        (_part, _time, _view, _night, _nightTime, _glow, _glowTime) = (Part.Title, 0, 0, 0, 0, 0, 0);
        (_waves[0], _waves[1], _waves[2]) = (0xB6, 0xC8, 0xD8);
        _shown.Clear();
        Array.Fill(_map, (byte)0x24);
        Array.Clear(_map, 0x3C0, 0x40); Array.Clear(_map, 0x7C0, 0x40);
        Lay(s_titleMap);
        Array.Copy(_prg, s_titleColours, _colours, 0, 32);
        _game.Sound.PlaySong(SongId.Intro, SongStream.MainSong, false);
    }

    // One of the cartridge's lists of squares: where, how many (or one so many times, or downwards), which.
    private void Lay(int from)
    {
        while (_prg[from] < 0x80)
        {
            int to = _prg[from] << 8 | _prg[from + 1], how = _prg[from + 2], many = how & 0x3F;
            if (many == 0) many = 64;
            from += 3;
            for (int i = 0; i < many; i++)
            {
                _map[Place(to)] = _prg[from];
                to += (how & 0x80) != 0 ? 32 : 1;
                if ((how & 0x40) == 0) from++;
            }
            if ((how & 0x40) != 0) from++;
        }
    }

    // The two screens are one over the other.
    private static int Place(int address) => (address & 0x800) >> 1 | address & 0x3FF;

    public void Frame()
    {
        _frame++;
        if (_game.Input.IsButtonPressing(GameButton.Start) || _game.Input.IsButtonPressing(GameButton.A))
        {
            _game.Sound.StopAll();
            Over = true;
            return;
        }
        switch (_part)
        {
            case Part.Title:
                Fall();
                Glow();
                if (++_time == 512) (_part, _time) = (Part.Night, 0);
                break;
            case Part.Night:
                Fall();
                if (_nightTime-- > 0) break;
                Array.Copy(_prg, s_night + _night * 32, _colours, 0, 32);
                _nightTime = _prg[s_nightTimes + _night] - 1;
                if (++_night == 14) Story();
                break;
            case Part.Rise:
                if ((_frame & 1) != 0) break;
                if (++_view == 480 + 8) (_part, _time, _view) = (Part.Read, 0, 8);
                break;
            case Part.Read:
                if (++_time == 256) (_part, _time) = (Part.Treasures, 0);
                break;
            case Part.Treasures:
                if ((_frame & 1) != 0) break;
                for (int i = _shown.Count - 1; i >= 0; i--)
                {
                    _shown[i] = _shown[i] with { Y = _shown[i].Y - 1 };
                    if (_shown[i].Y <= -16) _shown.RemoveAt(i);
                }
                if (++_gone == 5 * 256 + 128) { (_part, _time) = (Part.End, 0); break; }
                _view = (_view + 1) % 480;
                if (_gone % 8 == 0) NextLine();
                break;
            default:
                if (++_time == 256 + 57) Begin();
                break;
        }
    }

    // ---- the title: the water falls, the Triforce shines

    private void Fall()
    {
        for (int i = 0; i < _waves.Length; i++)
            if ((_waves[i] += 2) >= 0xE3) _waves[i] = 0xB2;
    }

    private static readonly byte[] s_glows = [0x27, 0x37, 0x37, 0x27, 0x17, 0x07, 0x07, 0x17];

    private void Glow()
    {
        if (_glowTime-- > 0) return;
        _colours[6] = s_glows[_glow];
        _glow = (_glow + 1) % s_glows.Length;
        _glowTime = _glow == 0 ? 16 : 6;
    }

    // ---- the story: it rises, then the treasures go by under it

    private void Story()
    {
        (_part, _time, _view) = (Part.Rise, 0, 240 + 16);
        (_line, _text, _row, _gone, _nextTile, _nextShade) = (0, 0, 0, 0, 0x2900, 0x2BE0);
        Array.Fill(_map, (byte)0x24);
        Array.Clear(_map, 0x3C0, 0x40); Array.Clear(_map, 0x7C0, 0x40);
        Lay(s_storyMap);
        Array.Copy(_prg, s_storyColours, _colours, 0, 32);
    }

    private void NextLine()
    {
        int how = _line < Lines ? _prg[s_lines + _line] : 0;
        if ((how & 0x20) != 0 && _row < Rows)
        {
            int left = _prg[s_left + _row], right = _prg[s_right + _row];
            if (left >= 0x30) _shown.Add((left, 0x68, 0xEF));
            else if (left == 0x1B) _shown.Add((left, 0x78, 0xEF));
            else { _shown.Add((left, 0x44, 0xEF)); _shown.Add((right, 0xAC, 0xEF)); }
            _row++;
        }
        int to = Place(_nextTile);
        Array.Fill(_map, (byte)0x24, to, 32);
        if ((how & 0x80) != 0)
        {
            // the first number is the column it begins at
            int at = s_texts + 2 * _text++, from = At(2, _prg[at] | _prg[at + 1] << 8);
            for (int x = _prg[from++]; _prg[from] != 0xFF && x < 32; x++) _map[to + x] = _prg[from++];
        }
        _nextTile = _nextTile == 0x2BA0 ? 0x2000 : _nextTile == 0x23A0 ? 0x2800 : _nextTile + 32;
        if ((how & 0x40) != 0)
        {
            Array.Clear(_map, Place(_nextShade), 8);
            _nextShade = _nextShade == 0x2BF8 ? 0x23C0 : _nextShade == 0x23F8 ? 0x2BC0 : _nextShade + 8;
        }
        _line++;
    }

    // ---- the picture

    public void Draw(ClassicPicture picture)
    {
        bool title = _part is Part.Title or Part.Night;
        int side = picture.Side, width = picture.Width;
        for (int y = 0; y < 240; y++)
        {
            int from = title ? y : (_view + y) % 480, table = from / 240 * 0x400, row = from % 240;
            for (int i = 0; i < width; i++)
            {
                int x = i - side;
                // the title's rocks go on past the original's sides, turned over; the story is on black
                bool past = x is < 0 or > 255;
                if (past) { if (!title) continue; x = x < 0 ? -1 - x : 511 - x; }
                int square = _map[table + (row >> 3) * 32 + (x >> 3)], tile = square << 4 | 0x1000 | row & 7, p = _points[tile] >> 7 - (x & 7) & 1 | (_points[tile | 8] >> 7 - (x & 7) & 1) << 1;
                int four = _map[table + 0x3C0 + (row >> 5) * 8 + (x >> 5)] >> ((row >> 4 & 1) << 2 | (x >> 4 & 1) << 1) & 3;
                if (past && (four != 0 || square < 0x70)) p = 0;       // (not its letters, nor its frame)
                picture.Into = title ? ClassicLayer.Ground : ClassicLayer.Sign;
                if (p != 0) picture.Put(y * width + i, ClassicColours.Swapped[_colours[four << 2 | p]], title);
                else if (title) picture.Put(y * width + i, Sky(picture, i - side, y), false);
            }
        }
        if (title)
        {
            for (int i = 0; i < 4; i++)
            {
                Thing(picture, 0xA2 + i * 2 + (_frame & 8), 0, 0x50 + i * 8, 0xA8);
                foreach (int wave in _waves) Thing(picture, 0xB2 + i * 2 + (wave >= 0xC2 ? 16 : wave >= 0xB9 ? 8 : 0), 0, 0x50 + i * 8, wave);
            }
            if (_part == Part.Title)
                for (int i = Leaves - 1; i >= 0; i--) Thing(picture, _prg[s_leaves + i * 4 + 1], _prg[s_leaves + i * 4 + 2], _prg[s_leaves + i * 4 + 3], _prg[s_leaves + i * 4]);
            return;
        }
        if (_part is not (Part.Treasures or Part.End)) return;
        for (int i = 0; i < 4; i++) Graphics.SetPaletteIndexed((Palette)(4 + i), _colours.AsSpan(16 + i * 4, 4));
        foreach (var (item, x, y) in _shown)
        {
            if (item < 0x30) { GlobalFunctions.DrawItemWide(_game, (ItemId)item, x, y); continue; }
            for (int i = 0; i < 6; i++)
            {
                int at = (item & 15) * 6 + i;
                if (_prg[s_lastTiles + at] is not 0 and var tile) Thing(picture, tile, _prg[s_lastHow + at], x + i * 8, y);
            }
        }
    }

    // One of the console's sprites, 8 x 16.
    private void Thing(ClassicPicture picture, int tile, int how, int x, int y)
    {
        picture.Into = ClassicLayer.Being;
        for (int j = 0; j < 16; j++)
        {
            int row = (how & 0x80) != 0 ? 15 - j : j, line = y + 1 + j;
            if ((uint)line >= 240) continue;
            int at = (tile & 1) << 12 | (tile & 0xFE | row >> 3) << 4 | row & 7;
            for (int i = 0; i < 8; i++)
            {
                int bit = (how & 0x40) != 0 ? i : 7 - i, p = _points[at] >> bit & 1 | (_points[at | 8] >> bit & 1) << 1;
                if (p != 0 && x + i < 256) picture.Put(line * picture.Width + picture.Side + x + i, ClassicColours.Swapped[_colours[16 | (how & 3) << 2 | p]], true);
            }
        }
    }

    // Behind it the original has one colour, that of the hour: here a sky of it, and the stars when it is dark.
    private uint Sky(ClassicPicture picture, int x, int y)
    {
        uint c = ClassicColours.Swapped[_colours[0]];
        if (!picture.Modern) return c;
        int light = (int)(c & 255) + (int)(c >> 8 & 255) + (int)(c >> 16 & 255);
        float down = MathF.Floor((y + ((x + y & 1) == 0 ? 0 : 6)) / 12f) / 20f;
        if (light < 160)
        {
            uint star = Paint.Chance(x, y, 71);
            if (star % 197 == 0 && y < 150) return (star >> 12 & 63) > (uint)(_frame >> 2 & 63) ? Paint.Hex(0xE8E8FF) : Paint.Hex(0x7880B0);
        }
        return down < 0.5f ? Paint.Mix(c, Paint.Mix(c, Paint.Hex(0x3050A0), 0.45f), (0.5f - down) * 1.5f) : Paint.Mix(c, Paint.Hex(0xFFF4D8), light < 160 ? 0.04f : (down - 0.5f) * 0.7f);
    }
}
