using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Triforge.Classic;
using Triforge.Host.Panel;
using Triforge.Presentation.Ui;

namespace Triforge.Host.Classic;

/// <summary>
/// The menu an NES game opens with Start: its items for the B button and what is always carried above, the pieces of the Triforce below;
/// in a dungeon, its map and its compass in their place.
/// </summary>
internal sealed class ClassicStartPage : StartPage
{
    private const int Across = 4;

    private readonly IClassicGame _game;

    public ClassicStartPage(IClassicGame game) => _game = game;

    protected override bool Free => _game.Playing;   // (the game makes its own sound of it: Choose)

    protected override void DrawIn(UiPainter p, Rectangle all, int gap)
    {
        if (_game.Panel is not { } panel)
            return;
        int left = (int)(all.Width * 0.63f), right = all.Width - left - gap, high = (int)(all.Height * 0.5f), x = all.X + left + gap;
        Items(p, new Rectangle(all.X, all.Y, left, high), panel);
        OnB(p, new Rectangle(x, all.Y, right, high), panel);
        var foot = new Rectangle(all.X, all.Y + high + gap, left, all.Height - high - gap);
        if (panel.MostCrystals > 0) Levels(p, foot, panel);
        else if (panel.Level > 0) Dungeon(p, foot, panel);
        else Triforce(p, foot, panel);
        Gear(p, new Rectangle(x, foot.Y, right, foot.Height), panel);
    }

    private void Items(UiPainter p, Rectangle box, ClassicPanel panel)
    {
        // (Zelda II: the spells, one of them ready; its button is Select)
        var room = panel.MostMagic > 0 ? Box(p, box, Green, EngineTexts.StartSpells) : Letter(p, "B", Box(p, box, Green, EngineTexts.StartItems), Green);
        int down = Math.Max(1, (panel.Items.Count + Across - 1) / Across);
        float wide = room.Width / (float)Across, tall = room.Height / (float)down;
        for (int i = 0; i < panel.Items.Count; i++)
        {
            var item = panel.Items[i];
            if (item.Picture == null)
                continue;
            var cell = new Rectangle((int)(room.X + i % Across * wide), (int)(room.Y + i / Across * tall), (int)wide, (int)tall);
            if (item.Chosen)
                Held(p, cell);
            ClassicSidePanel.Picture(p, item.Picture, cell, 0.8f);
            if (item.Usable)
                Touch(cell, () => _game.Choose(item.Id));
        }
    }

    private void OnB(UiPainter p, Rectangle box, ClassicPanel panel)
    {
        var room = Box(p, box, Green, null);
        int line = (int)(24 * U);
        var on = panel.Items.FirstOrDefault(i => i.Chosen);
        if (on?.Picture != null)
            ClassicSidePanel.Picture(p, on.Picture, room with { Height = room.Height - line }, 0.9f);
        string text = panel.MostMagic > 0 && on?.Picture != null ? s_spells[on.Id] : on?.Picture == null ? EngineTexts.StartNothing : on.Count is { } n ? $"{n} / {panel.MostBombs}" : "B";
        Say(p, text, new Rectangle(room.X, room.Bottom - line, room.Width, line), 18, on?.Picture == null ? UiTheme.Dim : UiTheme.Text);
    }

    private void Gear(UiPainter p, Rectangle box, ClassicPanel panel)
    {
        const int kAcross = 3, kDown = 3;
        var room = Box(p, box, Yellow, EngineTexts.StartEquipment);
        float wide = room.Width / (float)kAcross, tall = room.Height / (float)kDown;
        for (int i = 0; i < panel.Gear.Count && i < kAcross * kDown; i++)
            if (panel.Gear[i].Picture is { } picture)
                ClassicSidePanel.Picture(p, picture, new Rectangle((int)(room.X + i % kAcross * wide), (int)(room.Y + i / kAcross * tall), (int)wide, (int)tall), 0.95f);
    }

    private static readonly EngineText[] s_spells = { EngineTexts.SpellShield, EngineTexts.SpellJump, EngineTexts.SpellLife, EngineTexts.SpellFairy, EngineTexts.SpellFire, EngineTexts.SpellReflect, EngineTexts.SpellSpell, EngineTexts.SpellThunder };

    // Zelda II: Link's three levels, then the crystals he set.
    private void Levels(UiPainter p, Rectangle box, ClassicPanel panel)
    {
        var room = Box(p, box, Red, EngineTexts.StartLevels);
        int row = room.Height / 4, bar = Math.Max(4, (int)(12 * U)), name = (int)(room.Width * 0.42f);
        var rows = new (EngineText Name, int Level, Color Colour)[] { (EngineTexts.LevelAttack, panel.Attack, new(0xE0, 0x90, 0x30)), (EngineTexts.LevelMagic, panel.MagicLevel, new(0x38, 0xB0, 0x50)), (EngineTexts.LevelLife, panel.LifeLevel, new(0xE4, 0x3C, 0x30)) };
        for (int i = 0; i < rows.Length; i++)
        {
            int y = room.Y + i * row;
            Say(p, $"{rows[i].Name} {rows[i].Level}", new Rectangle(room.X, y, name, row), 18, UiTheme.Text);
            int one = (room.Width - name) / 8;
            for (int k = 0; k < 8; k++)
                p.Fill(new Rectangle(room.X + name + k * one, y + (row - bar) / 2, one - Math.Max(1, (int)(3 * U)), bar), k < rows[i].Level ? rows[i].Colour : UiTheme.PanelLine);
        }
        ClassicSidePanel.Crystals(p, new Rectangle(room.X + room.Width / 6, room.Y + 3 * row, room.Width * 2 / 3, row), panel);
    }

    private static readonly Color Gold = new(0xF8, 0xB8, 0x30), Pale = new(0x4A, 0x3C, 0x28);

    // The large triangle in eight pieces, as the game's: two at the top, then the row of six.
    private void Triforce(UiPainter p, Rectangle box, ClassicPanel panel)
    {
        var room = Box(p, box, Red, EngineTexts.StartTriforce);
        const float kHigh = 0.5f;   // (the game's triangle is half as high as it is wide)
        float wide = Math.Min(room.Width * 0.9f, room.Height * 0.96f / kHigh), half = wide * kHigh / 2, line = Math.Max(1, 1.5f * U);
        float x = room.Center.X, top = room.Center.Y - half;
        int Bit(int piece) => panel.TriforcePieces >> piece & 1;
        for (int j = 0; j < (int)(2 * half); j++)
        {
            float at = (j + 0.5f) / (2 * half) * wide / 2;   // half the triangle's width on this line
            int y = (int)top + j;
            if (j < half)
            {
                Row(x - at, x - line / 2, y, 0);
                Row(x + line / 2, x + at, y, 1);
                continue;
            }
            // under: a triangle on each side, and between them the square cut from corner to corner
            float down = (j - half) / half * wide / 4, quarter = wide / 4;
            if (j - half < line)
                continue;
            Row(x - at, x - quarter - line / 2, y, 2);
            Row(x - quarter + line / 2, x - quarter + down - line / 2, y, 5);
            Row(x - quarter + down + line / 2, x - line / 2, y, 4);
            Row(x + line / 2, x + quarter - down - line / 2, y, 6);
            Row(x + quarter - down + line / 2, x + quarter - line / 2, y, 7);
            Row(x + quarter + line / 2, x + at, y, 3);
        }
        void Row(float from, float to, int y, int piece)
        {
            if (to > from)
                p.Fill(new Rectangle((int)from, y, Math.Max(1, (int)to - (int)from), 1), Bit(piece) != 0 ? Gold : Pale);
        }
    }

    private void Dungeon(UiPainter p, Rectangle box, ClassicPanel panel)
    {
        var room = Box(p, box, Red, $"{EngineTexts.StartDungeon} {panel.Level}");
        if (panel.Map is not { } map)
            return;
        float scale = Math.Min(room.Width / (float)map.Width, room.Height / (float)map.Height);
        var at = new Rectangle(0, 0, (int)(map.Width * scale), (int)(map.Height * scale));
        at.Offset(room.Center.X - at.Width / 2, room.Center.Y - at.Height / 2);
        p.Pixels(map.Width, map.Height, map.Pixels, at);
        if (panel.MapX < 0)
            return;
        var here = new Vector2(at.X + panel.MapX * at.Width, at.Y + panel.MapY * at.Height);
        p.Disc(here, 7 * U, UiTheme.Value);
        p.Disc(here, 4.5f * U, UiTheme.RingColor);
    }
}
