namespace Triforge.Classic;

/// <summary>
/// The NES's sound: the music program of the player's own cartridge, run once a game frame by a small copy of the
/// console's processor, and what it asks of the sound chip (two square waves, a triangle, a noise, samples) worked out
/// wave by wave. Only that program runs so: the games themselves are C#.
/// From Link to the First (NesPlayer), made to play as the game goes instead of into files.
/// </summary>
public abstract class NesSound : Processor
{
    private const double ClockRate = 1789772.727, FramesPerSecond = 60;

    /// <summary>Samples a second.</summary>
    public int Rate { get; }

    private readonly int _program;
    private readonly Queue<short> _made = new();
    private float _slow, _last;

    /// <param name="program">where the music program begins, called once a frame</param>
    /// <param name="rate">samples a second</param>
    protected NesSound(int program, int rate)
    {
        _program = program;
        Rate = rate;
        for (int i = 0; i < 31; i++) _pulseTable[i] = i == 0 ? 0 : (float)(95.52 / (8128.0 / i + 100));
        for (int i = 0; i < 203; i++) _restTable[i] = i == 0 ? 0 : (float)(163.67 / (24329.0 / i + 100));
        Chip(21, 15);   // (the game switches the chip on as it starts)
    }

    /// <summary>One frame of the game: its music program, and the sound of that time.</summary>
    protected void PlayFrame()
    {
        Run(_program);
        Frame();
    }

    /// <summary>One frame of the chip alone, for a game that writes to it itself.</summary>
    protected void PlayChip() => Frame();

    /// <summary>
    /// Takes that much sound, the same for each channel. It is made as it is taken, a frame of it whenever there is not enough:
    /// the music keeps its pace however the game's frames come.
    /// </summary>
    public void Take(short[] to, int frames, int channels)
    {
        while (_made.Count < frames)
            NextFrame();
        for (int i = 0; i < frames; i++)
        {
            short v = _made.Dequeue();
            for (int c = 0; c < channels; c++)
                to[i * channels + c] = v;
        }
    }

    /// <summary>What the game asked is given to the music program, then its frame of sound (<see cref="PlayFrame"/>, or silence).</summary>
    protected abstract void NextFrame();

    /// <summary>A frame of silence.</summary>
    protected void SilentFrame()
    {
        Silence();
        Frame();
    }

    // The console's own filters, then the sample.
    private void Heard(float v)
    {
        _slow += (v - _slow) * 0.0053f * 44100 / Rate;      // under 37 Hz nothing
        _last += (v - _slow - _last) * 0.86f;               // over 14 kHz little
        _made.Enqueue((short)Math.Clamp(_last * 42000, short.MinValue, short.MaxValue));
    }

    // ---- The processor's memory, for the music alone

    protected override int Read(int at) { at &= 0xFFFF; return at < 0x2000 ? _m[at & 0x7FF] : _m[at]; }
    protected override void Write(int at, int v)
    {
        at &= 0xFFFF;
        if (at < 0x2000) _m[at & 0x7FF] = (byte)v;
        else if (at is >= 0x4000 and <= 0x4017) Chip(at & 31, v & 255);
    }

    private void Run(int at)
    {
        _s = 0xFD;
        _m[0x1FE] = 0xFE; _m[0x1FF] = 0xFF;                 // it comes back to 0xFFFF: the end
        _pc = at;
        for (int n = 0; n < 60000 && _pc != 0xFFFF; n++) Step();
    }

    /// <summary>Everything silent, as when the console is switched on (the memory of the music program is the caller's).</summary>
    protected void Silence()
    {
        Chip(21, 0);
        Chip(21, 15);
        _dmcBits = 0;
    }

    // ---- The sound chip

    private sealed class Voice
    {
        public int Control, Sweep, Period, Timer, Step, Length, Level, Divider, SweepDivider;
        public bool Start, SweepReload, On, First;
        public int Volume => (Control & 16) != 0 ? Control & 15 : Level;

        public void Envelope()
        {
            if (Start) { Start = false; Level = 15; Divider = Control & 15; }
            else if (Divider > 0) Divider--;
            else { Divider = Control & 15; if (Level > 0) Level--; else if ((Control & 32) != 0) Level = 15; }
        }
        public int Target => (Sweep & 8) == 0 ? Period + (Period >> (Sweep & 7)) : Period - (Period >> (Sweep & 7)) - (First ? 1 : 0);
        public bool Muted => Period < 8 || (Sweep & 8) == 0 && Target > 0x7FF;
        public void Half()
        {
            if ((Control & 32) == 0 && Length > 0) Length--;
            if (SweepDivider == 0 && (Sweep & 128) != 0 && (Sweep & 7) != 0 && !Muted) Period = Math.Max(0, Target);
            if (SweepDivider == 0 || SweepReload) { SweepDivider = Sweep >> 4 & 7; SweepReload = false; } else SweepDivider--;
        }
    }

    private readonly Voice[] _square = { new() { First = true }, new() };
    private readonly Voice _noise = new();
    private int _triControl, _triPeriod, _triTimer, _triStep, _triLength, _triLinear, _noiseBits = 1;
    private bool _triReload, _triOn, _noiseShort;
    private int _dmcRate = 428, _dmcTimer, _dmcLevel, _dmcStart, _dmcSize, _dmcAt, _dmcLeft, _dmcBits, _dmcBuffer;
    private bool _dmcLoop;
    private readonly float[] _pulseTable = new float[31], _restTable = new float[203];

    private static readonly int[] s_lengths = { 10, 254, 20, 2, 40, 4, 80, 6, 160, 8, 60, 10, 14, 12, 26, 14, 12, 16, 24, 18, 48, 20, 96, 22, 192, 24, 72, 26, 16, 28, 32, 30 };
    private static readonly int[] s_noise = { 4, 8, 16, 32, 64, 96, 128, 160, 202, 254, 380, 508, 762, 1016, 2034, 4068 };
    private static readonly int[] s_dmc = { 428, 380, 340, 320, 286, 254, 226, 214, 190, 160, 142, 128, 106, 84, 72, 54 };
    private static readonly int[] s_shapes = { 0b01000000, 0b01100000, 0b01111000, 0b10011111 };       // (first step on the left)

    private void Chip(int r, int v)
    {
        if (r < 8)
        {
            var s = _square[r >> 2];
            switch (r & 3)
            {
                case 0: s.Control = v; break;
                case 1: s.Sweep = v; s.SweepReload = true; break;
                case 2: s.Period = s.Period & 0x700 | v; break;
                default: s.Period = s.Period & 255 | (v & 7) << 8; if (s.On) s.Length = s_lengths[v >> 3]; s.Step = 0; s.Start = true; break;
            }
            return;
        }
        switch (r)
        {
            case 8: _triControl = v; break;
            case 10: _triPeriod = _triPeriod & 0x700 | v; break;
            case 11: _triPeriod = _triPeriod & 255 | (v & 7) << 8; if (_triOn) _triLength = s_lengths[v >> 3]; _triReload = true; break;
            case 12: _noise.Control = v; break;
            case 14: _noiseShort = (v & 128) != 0; _noise.Period = s_noise[v & 15]; break;
            case 15: if (_noise.On) _noise.Length = s_lengths[v >> 3]; _noise.Start = true; break;
            case 16: _dmcLoop = (v & 64) != 0; _dmcRate = s_dmc[v & 15]; break;
            case 17: _dmcLevel = v & 127; break;
            case 18: _dmcStart = 0xC000 + v * 64; break;
            case 19: _dmcSize = v * 16 + 1; break;
            case 21:
                _square[0].On = (v & 1) != 0; _square[1].On = (v & 2) != 0; _triOn = (v & 4) != 0; _noise.On = (v & 8) != 0;
                foreach (var s in _square) if (!s.On) s.Length = 0;
                if (!_triOn) _triLength = 0;
                if (!_noise.On) _noise.Length = 0;
                if ((v & 16) == 0) _dmcLeft = 0; else if (_dmcLeft == 0) (_dmcAt, _dmcLeft) = (_dmcStart, _dmcSize);
                break;
            case 23: if ((v & 128) != 0) { Quarter(); Half(); } break;
        }
    }

    private void Quarter()
    {
        _square[0].Envelope(); _square[1].Envelope(); _noise.Envelope();
        if (_triReload) _triLinear = _triControl & 127; else if (_triLinear > 0) _triLinear--;
        if ((_triControl & 128) == 0) _triReload = false;
    }

    private void Half()
    {
        _square[0].Half(); _square[1].Half();
        if ((_triControl & 128) == 0 && _triLength > 0) _triLength--;
        if ((_noise.Control & 32) == 0 && _noise.Length > 0) _noise.Length--;
    }

    private double _due;                                        // clocks of this frame not yet run
    private double _sum, _part;

    // One frame of sound. The music program sets the chip's own clock anew each frame: its ticks fall at the same places in each.
    private void Frame()
    {
        _due += ClockRate / FramesPerSecond;
        double each = ClockRate / Rate;
        for (int at = 0; _due >= 2; at += 2, _due -= 2)
        {
            if (at is 7456 or 14912 or 22370) { Quarter(); if (at == 14912) Half(); }
            int pulses = 0;
            foreach (var s in _square)
            {
                if (--s.Timer < 0) { s.Timer = s.Period; s.Step = s.Step + 1 & 7; }
                if (s.Length > 0 && !s.Muted && (s_shapes[s.Control >> 6] >> 7 - s.Step & 1) != 0) pulses += s.Volume;
            }
            _triTimer -= 2;
            if (_triTimer < 0) { _triTimer += _triPeriod + 1; if (_triLength > 0 && _triLinear > 0 && _triPeriod > 1) _triStep = _triStep + 1 & 31; }
            int tri = _triStep < 16 ? 15 - _triStep : _triStep - 16;
            _noise.Timer -= 2;
            if (_noise.Timer < 0)
            {
                _noise.Timer += Math.Max(4, _noise.Period);
                _noiseBits = _noiseBits >> 1 | ((_noiseBits ^ _noiseBits >> (_noiseShort ? 6 : 1)) & 1) << 14;
            }
            int noise = _noise.Length > 0 && (_noiseBits & 1) == 0 ? _noise.Volume : 0;
            _dmcTimer -= 2;
            if (_dmcTimer < 0) { _dmcTimer += _dmcRate; Sample(); }
            float v = _pulseTable[pulses] + _restTable[3 * tri + 2 * noise + _dmcLevel];
            _sum += v * 2;
            _part += 2;
            if (_part < each) continue;
            double over = _part - each;
            Heard((float)((_sum - v * over) / each));
            (_sum, _part) = (v * over, over);
        }
    }

    private void Sample()
    {
        if (_dmcBits == 0)
        {
            if (_dmcLeft == 0) return;
            _dmcBuffer = Read(_dmcAt);
            _dmcAt = _dmcAt == 0xFFFF ? 0x8000 : _dmcAt + 1;
            _dmcBits = 8;
            if (--_dmcLeft == 0 && _dmcLoop) (_dmcAt, _dmcLeft) = (_dmcStart, _dmcSize);
        }
        int next = _dmcLevel + ((_dmcBuffer & 1) != 0 ? 2 : -2);
        if (next is >= 0 and <= 127) _dmcLevel = next;
        _dmcBuffer >>= 1;
        _dmcBits--;
    }
}
