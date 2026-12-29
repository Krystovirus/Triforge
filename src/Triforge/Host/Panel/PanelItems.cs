using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Triforge.Host.Panel;

/// <summary>
/// The panel's first page: what Link has for Y, each bottle and each mod's item apart, in cells as large as the page allows for a
/// finger; along the foot, where there is room, his equipment, the pendants and the crystals. More items than fit in cells of a
/// finger's size (the mods') are on several pages, turned by a tall button on each side.
/// </summary>
internal static class PanelItems
{
    private const float kFoot = 40, kGap = 4;   // (the panel's design units)
    private const int kLeast = 4;               // cells across at least: a few items are not giant ones
    private const float kFinger = 68;           // a cell's side at least, before there are pages
    private const float kTurn = 58;             // the pages' buttons, across

    private static int s_page;
    private static string s_onY;   // the item on Y as last drawn: another one brings its page

    private static ItemRegistry Bag => ItemRegistry.Instance;

    /// <summary>Draws the page in <paramref name="r"/>; <paramref name="icon"/> gives a picture by its name, as last seen while the
    /// HUD's graphics are away; <paramref name="touch"/> takes a cell and what puts its item on Y.</summary>
    public static void Draw(UiPainter p, Rectangle r, Func<string, Func<ModImage>, ModImage> icon, Action<Rectangle, Action> touch)
    {
        float S = p.S;
        bool footed = r.Height > 0.4f * r.Width;
        var room = footed ? r with { Height = r.Height - (int)((kFoot + 2 * kGap) * S) } : r;
        var all = Items();
        var sides = room;
        int count = all.Count, across = Across(count, room), pages = 1;
        if (Side(across, count, room) < kFinger * S)
        {
            var between = room;
            between.Inflate(-(int)((kTurn + kGap) * S), 0);
            across = Math.Max(1, (int)(between.Width / (kFinger * S)));
            count = across * Math.Max(1, (int)(between.Height / (kFinger * S)));
            pages = (all.Count + count - 1) / count;
            (sides, room) = (room, between);
        }
        int onY = all.FindIndex(a => a.On);
        string nameOfY = onY < 0 ? null : all[onY].Name;
        if (nameOfY != s_onY && onY >= 0)
            s_page = onY / count;
        s_onY = nameOfY;
        s_page = Math.Clamp(s_page, 0, pages - 1);
        if (pages > 1)
            Turns(p, sides, pages, touch);
        float side = Side(across, count, room);
        int rows = Rows(count, across);
        float wide = Math.Min(room.Width / (float)across, 1.3f * side);   // (the room there is left and right is theirs too)
        float x0 = room.Center.X - wide * Math.Min(across, Math.Max(count, 1)) / 2, y0 = room.Center.Y - side * rows / 2;
        all = all.Skip(s_page * count).Take(count).ToList();
        for (int i = 0; i < all.Count; i++)
        {
            var (name, picture, on, equip) = all[i];
            var cell = new Rectangle((int)(x0 + i % across * wide), (int)(y0 + i / across * side), (int)wide, (int)side);
            var box = cell;
            box.Inflate(-(int)(kGap / 2 * S), -(int)(kGap / 2 * S));
            p.Fill(box, on ? UiTheme.RowSel : UiTheme.Value);
            p.Frame(box, on ? UiTheme.Gold : UiTheme.PanelLine, Math.Max(1, (int)((on ? 3 : 1) * S)));
            int size = Math.Max(16, (int)(box.Height * 0.72f) / 16 * 16);
            p.Image(icon(name, picture), 0, new Rectangle(box.Center.X - size / 2, box.Center.Y - size / 2, size, size));
            touch(cell, equip);
        }
        if (footed)
            Foot(p, new Rectangle(r.X, r.Bottom - (int)(kFoot * S), r.Width, (int)(kFoot * S)), icon);
    }

    // The buttons to the page before and the page after, round from the last to the first, as high as the cells; which page it is, on both.
    private static void Turns(UiPainter p, Rectangle r, int pages, Action<Rectangle, Action> touch)
    {
        float S = p.S;
        int wide = (int)(kTurn * S);
        foreach (int way in new[] { -1, 1 })
        {
            var box = new Rectangle(way < 0 ? r.X : r.Right - wide, r.Y, wide, r.Height);
            p.Fill(box, UiTheme.Row);
            p.Frame(box, UiTheme.NoteBar, Math.Max(1, (int)S));
            p.Arrow(box.Center.ToVector2(), way, 16 * S, UiTheme.Text);
            p.TextCentered($"{s_page + 1} / {pages}", box.Center.X, box.Bottom - p.LineHeight(UiTextSize.Small) - 10 * S, UiTheme.Text, UiTextSize.Small);
            touch(box, () => s_page = (s_page + way + pages) % pages);
        }
    }

    private static List<(string Name, Func<ModImage> Picture, bool On, Action Equip)> Items()
    {
        var list = new List<(string, Func<ModImage>, bool, Action)>();
        var mine = ModItemRegistry.Instance.Equipped;
        foreach (var item in Bag.YItems)
        {
            if (item.YItem == ItemId.Bottle)
                foreach (var bottle in Bag.Bottles.Where(b => b.Content != BottleContent.None))
                    list.Add(($"bottle {bottle.Number}", () => bottle.Icon, mine == null && Bag.EquippedBottle == bottle, () => bottle.Equip()));
            else if (item.Has)
                list.Add(($"item {item.YItem}", () => item.Icon, mine == null && Bag.Equipped == item, () => item.Equip()));
        }
        foreach (var item in ModItemRegistry.Instance.Owned)
            list.Add(($"mod {item.FullId}", () => item.Icon, mine == item, () => ModItemRegistry.Instance.Equip(item)));
        return list;
    }

    private static int Rows(int count, int across) => Math.Max(1, (count + across - 1) / across);
    private static float Side(int across, int count, Rectangle room) => Math.Min(room.Width / (float)across, room.Height / (float)Rows(count, across));

    // As many cells across as makes them the largest.
    private static int Across(int count, Rectangle room) => Enumerable.Range(kLeast, Math.Max(1, count - kLeast + 1)).MaxBy(n => Side(n, count, room));

    private static readonly Equipment[] s_gear = { Equipment.Sword, Equipment.Shield, Equipment.Armor, Equipment.Gloves, Equipment.Boots, Equipment.Flippers, Equipment.MoonPearl };

    private static IEnumerable<(string Name, Func<ModImage> Picture, int Group)> Prizes() =>
        Bag.Pendants.OrderBy(d => d.Bit).Select(d => (Name: $"pendant {d.Bit} {d.Has}", Picture: (Func<ModImage>)(() => d.Icon), Group: 1))
            .Concat(Bag.Crystals.OrderBy(d => d.Bit).Select(d => (Name: $"crystal {d.Bit} {d.Has}", Picture: (Func<ModImage>)(() => d.Icon), Group: 2)));

    // What is worn, the pendants, the crystals: to look at only.
    private static void Foot(UiPainter p, Rectangle r, Func<string, Func<ModImage>, ModImage> icon)
    {
        int scale = Math.Max(1, (int)(r.Height * 0.85f) / 16), size = 16 * scale;
        float gap = 5 * p.S, part = 20 * p.S;
        var row = s_gear.Select(g => Bag[g]).Where(g => g.Level > 0 || g == Bag[Equipment.Armor])
            .Select(g => (Name: $"gear {g.Name}", Picture: (Func<ModImage>)(() => g.Icon), Group: 0))
            .Concat(FirstQuest.WorldSession.ActiveSession is { } quest ? quest.Pieces.Select((has, i) => (Name: $"piece {has}", Picture: (Func<ModImage>)(() => FirstQuest.WorldSession.Piece(has)), Group: 1)) : Prizes()).ToList();
        float wide = row.Count * (size + gap) - gap + 2 * part;
        if (wide > r.Width)
            (gap, part) = (gap - (wide - r.Width) / (row.Count + 7), part - 4 * (wide - r.Width) / (row.Count + 7));
        float x = r.Center.X - (row.Count * (size + gap) - gap + 2 * part) / 2;
        for (int i = 0; i < row.Count; i++)
        {
            if (i > 0 && row[i].Group != row[i - 1].Group)
                x += part;
            var picture = icon(row[i].Name, row[i].Picture);
            int high = picture == null ? size : picture.FrameHeight * scale;
            p.Image(picture, 0, new Rectangle((int)x, r.Center.Y - high / 2, size, high));
            x += size + gap;
        }
    }
}
