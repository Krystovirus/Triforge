using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Triforge.Presentation.Ui;

namespace Triforge.Host.Panel;

/// <summary>
/// The menu a game opens with Start, always there on the panel's third page, drawn from what the player has now and used with a finger
/// while the game goes on: the boxes and the pieces it is made of, for each game (<see cref="StartMenuPage"/>, Classic.ClassicStartPage).
/// </summary>
internal abstract class StartPage : UiScreen
{
    protected static readonly Color Green = new(0x18, 0xC0, 0x48), Red = new(0xE0, 0x28, 0x30), Yellow = new(0xF0, 0xA8, 0x38), Inside = new(0x10, 0x0C, 0x08);

    /// <summary>One unit of the design (620 x 400, as big as the place it has), in pixels.</summary>
    protected float U { get; private set; } = 1;

    private readonly List<(Rectangle Place, Action Do)> _touch = new();

    public override bool ShowsGame => false;
    internal override bool TouchSized => true;

    /// <summary>The player may change what is held: in the game, and not using it.</summary>
    protected abstract bool Free { get; }

    /// <summary>Something was chosen: the game's sound of it.</summary>
    protected virtual void Chosen() { }

    protected abstract void DrawIn(UiPainter p, Rectangle all, int gap);

    protected void Touch(Rectangle place, Action act) => _touch.Add((place, act));

    public override void Update(UiInput input)
    {
        if (!input.Click)
            return;
        foreach (var (place, act) in _touch)
            if (place.Contains(input.Mouse))
            {
                if (Free)
                {
                    act();
                    Chosen();
                }
                return;
            }
    }

    public override void Draw(UiPainter p)
    {
        _touch.Clear();
        p.Background();
        U = Math.Min(p.Width / 620f, p.Height / 400f);
        int gap = (int)(7 * U);
        DrawIn(p, new Rectangle(gap, gap, p.Width - 2 * gap, p.Height - 2 * gap), gap);
    }

    // The box as A Link to the Past's menu has it: its colour, a white line inside, its title over the border; gives the room in it.
    protected Rectangle Box(UiPainter p, Rectangle r, Color color, string title)
    {
        int over = title == null ? 0 : (int)(9 * U);
        var frame = new Rectangle(r.X, r.Y + over, r.Width, r.Height - over);
        p.Fill(frame, color);
        p.Fill(Within(frame, 3.5f * U), Color.White);
        p.Fill(Within(frame, 5.5f * U), Inside);
        if (title != null)
        {
            float wide = p.Measure(title, UiTextSize.Normal).X * 16 * 1.2f * U / p.LineHeight(UiTextSize.Normal);
            var plate = new Rectangle((int)(frame.X + 15 * U), r.Y, (int)(wide + 12 * U), (int)(18 * U));
            p.Fill(plate, Inside);
            Say(p, title, new Rectangle((int)(plate.X + 6 * U), plate.Y, plate.Width, plate.Height), 16, UiTheme.Text, centred: false);
        }
        int under = (int)(over + 9 * U);
        return new Rectangle((int)(frame.X + 12 * U), frame.Y + under, (int)(frame.Width - 24 * U), (int)(frame.Height - under - 10 * U));
    }

    // The button's letter in the corner of a box; gives what is left of its room.
    protected Rectangle Letter(UiPainter p, string letter, Rectangle room, Color color)
    {
        p.Text(letter, room.X, room.Y, color, UiTextSize.Title, 30 * U / p.LineHeight(UiTextSize.Title));
        int wide = (int)(30 * U);
        return new Rectangle(room.X + wide, room.Y, room.Width - wide, room.Height);
    }

    // The ground of an item: a green disc under the one held.
    protected void Held(UiPainter p, Rectangle cell)
    {
        float round = Math.Min(cell.Width, cell.Height) * 0.5f;
        p.Circle(cell.Center.ToVector2(), round, Green);
        p.Circle(cell.Center.ToVector2(), round - 3 * U, new Color(0x10, 0x38, 0x1C));
    }

    // As many whole pixels a game's pixel as fit.
    protected static int Whole(float room, int pixels) => Math.Max(1, (int)(room / pixels)) * pixels;

    protected static Rectangle Square(Point centre, int side) => new(centre.X - side / 2, centre.Y - side / 2, side, side);

    // A line of text so many units high, smaller when it would not fit.
    protected void Say(UiPainter p, string text, Rectangle r, float size, Color color, bool centred = true)
    {
        float high = p.LineHeight(UiTextSize.Normal), zoom = size * 1.2f * U / high, wide = p.Measure(text, UiTextSize.Normal).X;
        zoom = Math.Min(zoom, r.Width / Math.Max(1, wide));
        p.Text(text, centred ? r.Center.X - wide * zoom / 2 : r.X, r.Y + (r.Height - high * zoom) / 2, color, UiTextSize.Normal, zoom);
    }

    protected static Rectangle Within(Rectangle r, float by)
    {
        r.Inflate(-(int)by, -(int)by);
        return r;
    }
}
