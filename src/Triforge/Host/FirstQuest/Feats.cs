using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Game = Triforge.Api.Game;
using Triforge.Api;
using Triforge.Engine.Achievements;
using static FirstQuest.Said;

namespace FirstQuest;

/// <summary>
/// Achievements of the first quest, beside the engine's own page, card and sound for them. What the game file holds is looked at a few
/// times a second, so a quest begun before they were there gets what it has earned; a few are told as they happen.
/// The other game's own set would take Link's new sword or bow for its own: it rests while this quest is played.
/// </summary>
public sealed class Feats
{
    private readonly ModContext _ctx;
    private readonly RomReader _rom;
    private readonly DungeonSprites _things;
    private readonly Func<bool> _isOurs;

    private sealed record Feat(ModAchievement Shown, Func<int> Now, Func<bool, ModImage> Icon);
    private readonly List<Feat> _all = new();
    private bool? _nes;
    private int _clock;

    private static readonly string[] s_bosses = { "", "Aquamentus", "Dodongo", "Manhandla", "Gleeok", "Digdogger", "Gohma", "Aquamentus", "Gleeok", "Ganon" };
    private static readonly string[] s_levels = { "", T("The First Piece"), T("Moonlit Halls"), T("Third Time's the Charm"), T("Snake Eyes"), T("Leaping Lizard"), T("Into the Dragon's Den"), T("Under the Pond"), T("In the Lion's Den") };

    public Feats(ModContext ctx, RomReader rom, DungeonSprites things, IReadOnlyDictionary<int, Dungeon> dungeons, Secrets secrets, ModItemType recorder, ModItemType rod, Func<bool> isOurs)
    {
        (_ctx, _rom, _things, _isOurs) = (ctx, rom, things, isOurs);
        int Sword() => Game.Items[Equipment.Sword].Level;
        int Won() => dungeons.Values.Count(d => d.Level != Dungeon.Last && d.IsWon);
        bool Kept(string key) => ctx.FileData.Get(key, false);

        // the quest
        Add("sword", T("Never Go Alone"), T("Take the wooden sword."), 0x01, () => Sword() >= 1);
        Add("white_sword", T("A Sharper Edge"), T("Earn the White Sword."), 0x02, () => Sword() >= 2);
        Add("magic_sword", T("Fit for a Hero"), T("Earn the Magical Sword."), 0x03, () => Sword() >= 3);
        foreach (int level in dungeons.Keys.OrderBy(l => l))
        {
            int l = level;
            if (l == Dungeon.Last) continue;
            Put("level" + l, s_levels[l], T("Win the piece of the Triforce in Level {0}.", l), 0, () => dungeons[l].IsWon ? 1 : 0, nes => Numbered(l, nes));
        }
        Put("pieces", T("Piece by Piece"), T("Win six pieces of the Triforce."), 6, Won, _ => Thing(0x1B, false));
        Put("all_pieces", T("The Whole Picture"), T("Win all eight pieces of the Triforce."), 8, Won, _ => Thing(0x1B, false));

        Add("ganon", T("Bringing Home the Bacon"), T("Beat Ganon and take back his Triforce."), 0x0E, () => Kept("Power"));
        Put("zelda", T("Thanks, Link!"), T("Find Princess Zelda and finish the quest."), 0, () => Kept("Won") ? 1 : 0, nes => (nes ? null : ZeldaPictures.Zelda()) ?? DungeonSprites.Classic.Of(0x37, 0, 9, true));

        // what is found
        Add("boomerang", T("It Comes Back"), T("Find a boomerang."), 0x1D, () => Game.Items[ItemId.Boomerang].Level >= 1);
        Add("magic_boomerang", T("It Comes Back Faster"), T("Find the Magical Boomerang."), 0x1E, () => Game.Items[ItemId.Boomerang].Level >= 2);
        Add("bow", T("String Section"), T("Find the bow."), 0x0A, () => Game.Items[ItemId.Bow].Level >= 1);
        Add("raft", T("Set Sail"), T("Find the raft."), 0x0C, () => Kept("Raft"));
        Add("ladder", T("Mind the Gap"), T("Find the stepladder."), 0x0D, () => Kept("Ladder"));
        Add("recorder", T("Whistle While You Walk"), T("Find the recorder."), 0x05, () => Game.Items.Mods.Has(recorder));
        Add("rod", T("Making Waves"), T("Find the Magical Rod."), 0x10, () => Game.Items.Mods.Has(rod));
        Add("bracelet", T("Heavy Lifting"), T("Find the Power Bracelet under a statue."), 0x14, () => Kept("Bracelet"));
        Add("letter", T("Special Delivery"), T("Get the letter that opens the medicine shops."), 0x15, () => Kept("Letter"));
        Add("candle", T("Bright Idea"), T("Buy a candle."), 0x06, () => Game.Items[ItemId.Lamp].Level >= 1);
        Add("red_candle", T("Playing with Fire"), T("Find the Red Candle."), 0x07, () => Kept("RedCandle"));
        Add("magic_key", T("Never Locked Out"), T("Find the Magical Key."), 0x0B, () => Kept("MagicKey"));
        Add("book", T("Fire Hazard"), T("Find the Book of Magic."), 0x11, () => Kept("Book"));
        Add("silver", T("Silver Lining"), T("Find the silver arrows."), 0x09, () => Kept("Silver"));
        Add("red_ring", T("Seeing Red"), T("Get the Red Ring."), 0x13, () => Game.Items[Equipment.Armor].Level >= 2);
        Add("ring", T("Feeling Blue"), T("Buy the Blue Ring."), 0x12, () => Game.Items[Equipment.Armor].Level >= 1);
        Add("shield", T("Bigger Is Better"), T("Get the Magical Shield."), 0x1C, () => Game.Items[Equipment.Shield].Level >= 2);
        Add("bombs", T("Room for More"), T("Buy room for more bombs from an old man."), 0x00, () => ctx.FileData.Get("MoreBombs", 0) > 0);
        Add("hearts", T("Big Hearted"), T("Have eight hearts."), 0x1A, () => Game.Link.MaxHealth / 8, 8);
        Add("rupees", T("Purse Strings"), T("Carry 255 rupees, all a purse could hold in 1986."), 0x18, () => Game.Link.Rupees, 255);

        // the land and its secrets
        Add("explore", T("Wanderer"), T("Explore half of the overworld."), 0x17, () => Bits("LandSeen"), 64);
        Add("explore_all", T("Mapmaker"), T("Explore every screen of the overworld."), 0x17, () => Bits("LandSeen"), 128);
        Add("secret", T("What's This Doing Here?"), T("Uncover a hidden way."), 0x00, () => secrets.Uncovered >= 1);
        Add("secrets", T("Leave No Bush Unburned"), T("Uncover 25 hidden ways."), 0x07, () => secrets.Uncovered, 25);
        Put("gift", T("Between You and Me"), T("Find a Moblin who pays you to keep quiet."), 0, () => Kept("Gift") ? 1 : 0, _ => new ModImage(16, 16, rom.Person(17)));
        Add("gamble", T("Beginner's Luck"), T("Win at the money making game."), 0x0F, () => Kept("Lucky"));
        Add("door", T("Sorry About the Door"), T("Pay for a door you broke."), 0x19, () => Kept("PaidDoor"), true);
        Add("compass", T("Every Last Corner"), T("Visit every room of a dungeon."), 0x16, () => dungeons.Values.Any(d => d.Rooms.All(d.WasIn)));

        // how it is done
        Add("fed", T("The Way to His Heart"), T("Feed someone hungry."), 0x04, () => ctx.FileData.Has("D7Fed28"));
        Add("dark", T("Let There Be Light"), T("Light up a dark dungeon room."), 0x06, () => Kept("Lit"));
        foreach (int level in dungeons.Keys.OrderBy(l => l))
        {
            int l = level;
            Put($"boss{l}", l switch { 7 => T("Untouched, Again: Aquamentus"), 8 => T("Untouched: Four Heads"), 9 => T("Untouched: The King of Evil"), _ => T("Untouched: {0}", s_bosses[l]) }, T("Beat {0} in Level {1} without being hurt in the room.", s_bosses[l], l), 0, null, _ => BossPictures.Boss(rom, l));
        }
        Add("brink", T("By a Thread"), T("Beat a dungeon's boss with one heart or less."), 0x22, null);
        Add("unarmed", T("Who Needs a Sword?"), T("Win the piece of the Triforce in Level 1 without a sword."), 0x08, null, true);
        Add("classic_end", T("The Whole Nine Yards"), T("Free Zelda in the NES look, screen by screen."), 0x03, null, true);
        Add("classic", T("Like It's 1986"), T("Win a piece of the Triforce in the NES look, screen by screen."), 0x1B, null);
        Rest();
        ctx.Log($"{_all.Count} achievements");
    }

    private void Add(string id, string name, string what, int icon, Func<bool> done, bool hidden = false) => Put(id, name, what, 0, done == null ? null : () => done() ? 1 : 0, nes => Thing(icon, nes), hidden);
    private void Add(string id, string name, string what, int icon, Func<int> count, int goal) => Put(id, name, what, goal, count, nes => Thing(icon, nes));
    private void Put(string id, string name, string what, int goal, Func<int> now, Func<bool, ModImage> icon, bool hidden = false) =>
        _all.Add(new Feat(_ctx.Achievements.Add(id, name, what, goal, hidden), now, icon));

    private int Bits(string key) => _ctx.FileData.Get(key, "").Sum(c => System.Numerics.BitOperations.PopCount((uint)Convert.ToInt32(c.ToString(), 16)));

    /// <summary>Each frame.</summary>
    public void Update(bool nes)
    {
        if (_nes != nes && (int)Game.World.Module > 5)       // (some pictures come with the game's own, once it runs)
        {
            _nes = nes;
            foreach (var f in _all) try { f.Shown.Icon = f.Icon(nes); } catch (Exception e) { _ctx.LogWarning($"No icon for {f.Shown.Id}: {e.Message}"); }
        }
        if (++_clock % 10 != 0 || !Game.World.IsPlaying || !_isOurs() || !Game.Achievements.Enabled) return;
        foreach (var f in _all)
        {
            if (f.Now == null || f.Shown.IsUnlocked) continue;
            int now = f.Now();
            if (f.Shown.Goal > 0) f.Shown.Progress = Math.Max(f.Shown.Progress, now);
            else if (now > 0) f.Shown.Unlock();
        }
    }

    private void Tell(string id) { if (_isOurs() && _ctx.Achievements[id] is { } a) a.Unlock(); }

    /// <summary>A dungeon's boss is beaten.</summary>
    public void Beaten(int level, bool hurt)
    {
        if (!hurt) Tell("boss" + level);
        if (Game.Link.Health <= 8) Tell("brink");
    }

    /// <summary>A piece of the Triforce is won.</summary>
    public void Won(int level, bool classic)
    {
        if (level == 1 && Game.Items[Equipment.Sword].Level == 0) Tell("unarmed");
        if (classic) Tell("classic");
    }

    /// <summary>Zelda is free.</summary>
    public void Saved(bool classic) { if (classic) Tell("classic_end"); }

    // ---- Their pictures: from the player's own files

    private ModImage Thing(int id, bool nes) => _things.Item(id, nes) ?? new ModImage(16, 16, _rom.Item(id));

    // A piece of the Triforce with the level's number on it.
    private ModImage Numbered(int level, bool nes)
    {
        var px = new uint[24 * 24];
        var piece = Thing(0x1B, false);
        for (int y = 0; y < 24; y++) for (int x = 0; x < 24; x++) px[y * 24 + x] = piece.GetPixel(x * 16 / 24, y * 16 / 24);
        var digit = _rom.Letter(level);
        for (int ring = 1; ring >= 0; ring--)
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                {
                    if ((digit[y * 8 + x] & 0xFFFFFF) == 0) continue;
                    if (ring == 0) { px[(y + 12) * 24 + x + 8] = 0xFFFFFFFF; continue; }
                    for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) px[(y + 12 + dy) * 24 + x + 8 + dx] = 0xFF101010;
                }
        return new ModImage(24, 24, px);
    }

    // ---- The other game's own set

    // Its set is not for this quest: each of its questions is asked through ours first. A file of the other game's own adventure earns them as ever.
    private void Rest()
    {
        foreach (var a in AchievementBook.All.Where(a => a.Source == Achievement.GameSource))
        {
            if (a.Condition is { } asks) a.Condition = () => !_isOurs() && asks();
            if (a.Measure is { } measure) a.Measure = () => _isOurs() ? 0 : measure();
            if (a.Tally is { } tally) a.Tally = () => _isOurs() ? 0 : tally();
        }
    }
}
