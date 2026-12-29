using Triforge.Classic;

namespace Triforge.Zelda1;

// In the order of the original's requests: s_requests below.
internal enum SoundEffect
{
    Sea, SwordWave, BossHit, Door, PlayerHit, BossRoar1, BossRoar2, BossRoar3,
    Cursor, RoomItem, Secret, Item, MonsterDie,
    Sword, Boomerang, Fire, Stairs, Bomb,
    Parry, MonsterHit, MagicWave, KeyHeart, Character, PutBomb, LowHp,
    MAX
}

internal enum SongId
{
    Intro, Ending, Overworld, Underworld, ItemLift, Triforce, Ganon, Level9, GameOver, Death, Recorder, Zelda,
    MAX
}

internal enum SongStream { MainSong, EventSong, MAX }

internal enum StopEffect { AmbientInstance = 4 }

/// <summary>
/// The music and the sounds: asked of the cartridge's own music program as the original asks it, a number written where it
/// looks for it (<see cref="NesSound"/>).
/// </summary>
internal sealed class Sound
{
    public const int AmbientInstance = 4;

    // Where each is asked for (0x600 + the first number) and the number written there.
    private const int Songs = 0, Samples = 1, Tunes = 2, Noises = 3, ShortTunes = 4;
    private static readonly (int Where, int What)[] s_songs =
    {
        (Songs, 0x80), (Songs, 0x10), (Songs, 0x01), (Songs, 0x40), (Songs, 0x08), (Songs, 0x04), (Songs, 0x02), (Songs, 0x20),
        (Tunes, 0x40), (Tunes, 0x80), (Tunes, 0x10), (Songs, 0x06),
    };
    private static readonly (int Where, int What)[] s_effects =
    {
        (Noises, 0x20), (Samples, 0x01), (Samples, 0x02), (Samples, 0x04), (Samples, 0x08), (Samples, 0x10), (Samples, 0x20), (Samples, 0x40),
        (Tunes, 0x01), (Tunes, 0x02), (Tunes, 0x04), (Tunes, 0x08), (Tunes, 0x20),
        (Noises, 0x01), (Noises, 0x02), (Noises, 0x04), (Noises, 0x08), (Noises, 0x10),
        (ShortTunes, 0x01), (ShortTunes, 0x02), (ShortTunes, 0x04), (ShortTunes, 0x08), (ShortTunes, 0x10), (ShortTunes, 0x20), (ShortTunes, 0x40),
    };

    [Unkept] private Program? _program;
    private SongId? _main;        // the song of the place, played again after a fanfare
    private bool _mainLoops;
    [Unkept] private SongId? _event;       // the fanfare, or the tune, being played now
    private SoundEffect? _ambient;
    private bool _paused;

    /// <summary>The cartridge's program, its sound made at that rate (null: a game nobody hears).</summary>
    public void Start(byte[] prg, int rate) => _program = new Program(this, prg, rate);

    public void Take(short[] to, int frames, int channels)
    {
        if (_program == null) Array.Clear(to);
        else _program.Take(to, frames, channels);
    }

    public void PlayEffect(SoundEffect id, bool loop = false, int instance = -1)
    {
        if (loop && instance == AmbientInstance)
            _ambient = id;
        Ask(s_effects[(int)id]);
    }

    public void PlaySong(SongId song, SongStream stream, bool loop)
    {
        if (stream == SongStream.MainSong)
        {
            (_main, _mainLoops) = (song, loop);
            _event = null;
        }
        else
            _event = song;
        Ask(s_songs[(int)song]);
    }

    /// <summary>A fanfare: the place's song begins again after it.</summary>
    public void PushSong(SongId song)
    {
        _event = song;
        _program?.StopSong();
        Ask(s_songs[(int)song]);
    }

    public void StopEffect(StopEffect effect)
    {
        _ambient = null;
        _program?.StopAmbient();
    }

    public void StopEffects()
    {
        _ambient = null;
        _program?.StopEffects();
    }

    public void StopAll()
    {
        _main = _event = null;
        _ambient = null;
        _program?.StopAll();
    }

    public void Pause() => _paused = true;
    public void Unpause() => _paused = false;

    // One frame of sound, as it is taken: what must go on is asked for again.
    private void MakeFrame(Program program)
    {
        if (_paused || Quiet)
        {
            program.PlaySilence();
            return;
        }
        if (_ambient is { } always && !program.Plays(s_effects[(int)always].Where))
            Ask(s_effects[(int)always]);
        if (_event is { } over && !program.Plays(s_songs[(int)over].Where))
        {
            _event = null;
            if (_main is { } song)
                Ask(s_songs[(int)song]);
        }
        else if (_event == null && _mainLoops && _main is { } again && !program.Plays(s_songs[(int)again].Where))
            Ask(s_songs[(int)again]);
        program.PlayFrame();
    }

    private void Ask((int Where, int What) sound) { if (!Quiet) _program?.Ask(sound.Where, sound.What); }

    /// <summary>Nothing is heard: what is played was played before.</summary>
    [Unkept] public bool Quiet;

    /// <summary>The game is at another moment: its song from the beginning.</summary>
    public void TakenUp()
    {
        _program?.StopAll();
        _event = null;
        if (_main is { } song) Ask(s_songs[(int)song]);
    }

    private sealed class Program : NesSound
    {
        private readonly Sound _sound;
        private const int Begin = 0x9825, Asked = 0x600;
        // where the program says what it plays, of each kind asked for
        private static readonly int[] s_plays = { 0x609, 0x608, 0x607, 0x606, 0x605 };

        public Program(Sound sound, byte[] prg, int rate) : base(Begin, rate)
        {
            _sound = sound;
            Array.Copy(prg, 0, _m, 0x8000, 0x4000);              // the bank with the music, and the one always there
            Array.Copy(prg, 0x1C000, _m, 0xC000, 0x4000);
        }

        protected override void NextFrame() => _sound.MakeFrame(this);
        public new void PlayFrame() => base.PlayFrame();
        public void Ask(int where, int what) => _m[Asked + where] = (byte)what;
        public bool Plays(int where) => _m[s_plays[where]] != 0 || _m[Asked + where] != 0;

        public void StopSong() => _m[s_plays[Songs]] = 0;
        public void StopAmbient()
        {
            _m[s_plays[Samples]] = 0;
            if ((_m[s_plays[Noises]] & 0x20) != 0)
                _m[s_plays[Noises]] = 0;
            Write(0x4015, 0x0F);                                 // (the sample stops at once)
        }
        public void StopEffects()
        {
            for (int kind = Samples; kind <= ShortTunes; kind++)
                _m[Asked + kind] = _m[s_plays[kind]] = 0;
            Silence();
        }
        public void StopAll()
        {
            StopEffects();
            _m[Asked] = _m[s_plays[Songs]] = 0;
        }
        public void PlaySilence() => SilentFrame();
    }
}
