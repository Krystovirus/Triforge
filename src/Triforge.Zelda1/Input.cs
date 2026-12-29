namespace Triforge.Zelda1;

[Flags]
internal enum GameButton
{
    None = 0,
    // the NES's own order, as its games read the controller
    Right = 1, Left = 2, Down = 4, Up = 8, Start = 16, Select = 32, B = 64, A = 128,
    ItemBefore = 256, ItemAfter = 512,
}

internal static class InputButtonsExtensions
{
    public static Direction GetDirection(this HashSet<GameButton> buttons)
    {
        var direction = Direction.None;
        if (buttons.Contains(GameButton.Up)) direction |= Direction.Up;
        if (buttons.Contains(GameButton.Down)) direction |= Direction.Down;
        if (buttons.Contains(GameButton.Left)) direction |= Direction.Left;
        if (buttons.Contains(GameButton.Right)) direction |= Direction.Right;
        return direction;
    }

    public static void Mask(this HashSet<GameButton> buttons, GameButton value)
    {
        var had = buttons.Contains(value);
        buttons.Clear();
        if (had) buttons.Add(value);
    }
}

/// <summary>The player's buttons: those down at this frame, and those that were at the one before.</summary>
internal sealed class Input
{
    private static readonly GameButton[] s_all = Enum.GetValues<GameButton>().Where(b => b != GameButton.None).ToArray();

    private GameButton _now, _before;

    public void Set(int buttons) => _now = (GameButton)buttons;
    public void Update() => _before = _now;

    public HashSet<GameButton> GetButtons()
    {
        var down = new HashSet<GameButton>();
        foreach (var b in s_all)
            if (IsButtonDown(b)) down.Add(b);
        return down;
    }

    public bool IsButtonDown(GameButton button) => (_now & button) != 0;
    public bool AreBothButtonsDown(GameButton a, GameButton b) => IsButtonDown(a) && IsButtonDown(b);
    public bool IsButtonPressing(GameButton button) => (_now & ~_before & button) != 0;
    public bool IsAnyButtonPressing(GameButton a, GameButton b) => IsButtonPressing(a | b);

    public Direction GetDirectionPressing()
    {
        if (IsButtonPressing(GameButton.Up)) return Direction.Up;
        if (IsButtonPressing(GameButton.Down)) return Direction.Down;
        if (IsButtonPressing(GameButton.Left)) return Direction.Left;
        if (IsButtonPressing(GameButton.Right)) return Direction.Right;
        return Direction.None;
    }
}
