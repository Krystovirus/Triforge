using System.Collections.Generic;
using Triforge.Classic;

namespace Triforge.Host.Classic;

/// <summary>
/// The last half minute of one of the NES games, to go back over while a button is held. The whole game is kept once a second, and the buttons of each frame: a
/// frame between two seconds is the one before it played again up to there, unseen and unheard.
/// </summary>
internal sealed class ClassicRewind
{
    private readonly IClassicGame _game;
    private const int Every = 60, Most = 31;            // frames from one moment kept to the next; moments
    private const int Step = 6, Shown = 2;              // back by so many frames, each shown so long: three times as fast as it was played

    private readonly List<(long Frame, byte[] State)> _moments = new();
    private readonly List<ClassicButtons> _buttons = new();     // of each frame since the first moment
    private long _frame;                                         // the frames played since the game was opened
    private int _shown;

    public ClassicRewind(IClassicGame game) => _game = game;

    /// <summary>The player has a button for it: nothing is kept otherwise.</summary>
    public bool Wanted { get; set; }
    public bool Going { get; private set; }

    public void Forget()
    {
        _moments.Clear();
        _buttons.Clear();
    }

    /// <summary>Before each frame the player plays.</summary>
    public void BeforeFrame(ClassicButtons buttons)
    {
        if (!Wanted || !_game.Playing)
        {
            if (_moments.Count != 0) Forget();
            return;
        }
        if (_moments.Count == 0 || _frame - _moments[^1].Frame >= Every)
        {
            var state = _game.TakeState();
            if (state == null) { Forget(); return; }
            if (_moments.Count >= Most)
            {
                _buttons.RemoveRange(0, (int)(_moments[1].Frame - _moments[0].Frame));
                _moments.RemoveAt(0);
            }
            _moments.Add((_frame, state));
        }
        _buttons.Add(buttons);
        _frame++;
    }

    /// <summary>The button is held: a frame of the way back. False: there is nothing before.</summary>
    public bool Back()
    {
        if (_moments.Count == 0) return false;
        if (Going && ++_shown < Shown) return true;
        _shown = 0;
        long to = _frame - Step;
        if (to < _moments[0].Frame) to = _moments[0].Frame;
        if (to == _frame) return Going;
        Going = _game.Again = true;
        while (_moments[^1].Frame > to) _moments.RemoveAt(_moments.Count - 1);
        var (from, state) = _moments[^1];
        if (!_game.GiveState(state, back: true)) { Forget(); return false; }
        for (long f = from; f < to; f++) _game.Frame(_buttons[(int)(f - _moments[0].Frame)]);
        _buttons.RemoveRange((int)(to - _moments[0].Frame), _buttons.Count - (int)(to - _moments[0].Frame));
        _frame = to;
        return true;
    }

    /// <summary>The button is let go: the player has the game from here.</summary>
    public void End()
    {
        if (!Going) return;
        Going = _game.Again = false;
        _shown = 0;
    }
}
