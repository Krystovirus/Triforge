using System.Numerics;
using Triforge.Classic;

namespace Triforge.Zelda1;

/// <summary>
/// What can be achieved in The Legend of Zelda: the story, the eight dungeons, the items, the collections, and going everywhere. Each is read
/// from the game file played and the place Link is in.
/// </summary>
internal static class Zelda1Feats
{
    private const int Dungeons = 8, Places = World.WorldWidth * World.WorldHeight;

    public static IReadOnlyList<ClassicFeat> Of(Game game)
    {
        World World() => game.World;
        int Has(ItemSlot slot) => World().GetItem(slot);
        ClassicFeat A(string id, string name, string description, Func<bool> done, bool hidden = false) => new(id, name, description, 1, () => done() ? 1 : 0, hidden);
        ClassicFeat M(string id, string name, string description, int goal, Func<int> now) => new(id, name, description, goal, now);

        var feats = new List<ClassicFeat>
        {
            // ---- the story
            A("sword", "Never Alone", "Take the old man's sword.", () => Has(ItemSlot.Sword) >= 1),
            A("dungeon", "Down the Stairs", "Enter a dungeon.", () => World().Level > 0),
            M("triforce", "The Triforce of Wisdom", "Gather the eight pieces of the Triforce.", Dungeons, () => BitOperations.PopCount((uint)Has(ItemSlot.TriforcePieces))),
            A("death_mountain", "The Skull's Mouth", "Enter the ninth dungeon.", () => World().Level == 9),
            A("silver_arrows", "One Arrow Left", "Find the silver arrows.", () => Has(ItemSlot.Arrow) >= 2),
            A("ganon", "Peace Returns", "Defeat Ganon and free Zelda.", () => World().IsWon),
            A("second_quest", "Once More", "Begin the second quest.", () => World().Profile.Quest > 0, hidden: true),
        };
        string[] names = { "The Eagle", "The Moon", "The Manji", "The Snake", "The Lizard", "The Dragon", "The Demon", "The Lion" };
        for (int i = 0; i < Dungeons; i++)
        {
            int piece = 1 << i;
            feats.Add(A($"level{i + 1}", names[i], $"Win the piece of the Triforce of dungeon {i + 1}.", () => (Has(ItemSlot.TriforcePieces) & piece) != 0));
        }
        feats.AddRange(new[]
        {
            // ---- the items
            A("white_sword", "A Better Edge", "Get the White Sword.", () => Has(ItemSlot.Sword) >= 2),
            A("magical_sword", "The Best Edge", "Get the Magical Sword.", () => Has(ItemSlot.Sword) >= 3),
            A("magical_shield", "Behind the Big One", "Get the Magical Shield.", () => Has(ItemSlot.MagicShield) != 0),
            A("boomerang", "There and Back", "Get the boomerang.", () => Has(ItemSlot.Boomerang) >= 1),
            A("magical_boomerang", "Further and Back", "Get the magical boomerang.", () => Has(ItemSlot.Boomerang) >= 2),
            A("bow", "A Rupee an Arrow", "Have the bow and the arrows.", () => Has(ItemSlot.Bow) != 0 && Has(ItemSlot.Arrow) != 0),
            A("candle", "A Light to Burn Trees", "Get the blue candle.", () => Has(ItemSlot.Candle) >= 1),
            A("red_candle", "As Often as You Like", "Get the red candle.", () => Has(ItemSlot.Candle) >= 2),
            A("recorder", "The Whirlwind's Song", "Get the recorder.", () => Has(ItemSlot.Recorder) != 0),
            A("raft", "Set Sail", "Get the raft.", () => Has(ItemSlot.Raft) != 0),
            A("ladder", "One Step Across", "Get the stepladder.", () => Has(ItemSlot.Ladder) != 0),
            A("rod", "The Wizzrobes' Own", "Get the magical rod.", () => Has(ItemSlot.Rod) != 0),
            A("book", "Words of Fire", "Get the Book of Magic.", () => Has(ItemSlot.Book) != 0),
            A("bracelet", "Rocks Aside", "Get the power bracelet.", () => Has(ItemSlot.Bracelet) != 0),
            A("blue_ring", "Dearly Bought", "Get the blue ring.", () => Has(ItemSlot.Ring) >= 1),
            A("red_ring", "Red Tunic", "Get the red ring.", () => Has(ItemSlot.Ring) >= 2),
            A("magical_key", "Every Door", "Get the magical key.", () => Has(ItemSlot.MagicKey) != 0),
            A("letter", "Show This to the Old Woman", "Get the letter.", () => Has(ItemSlot.Letter) != 0 || Has(ItemSlot.Potion) != 0),
            A("potion", "Second Wind", "Carry a red potion.", () => Has(ItemSlot.Potion) >= 2),

            // ---- the collections, and going everywhere
            M("hearts", "Big Heart", "Reach eight heart containers.", 8, () => Has(ItemSlot.HeartContainers)),
            M("all_hearts", "The Whole Row Twice", "Reach sixteen heart containers.", 16, () => Has(ItemSlot.HeartContainers)),
            M("bombs", "Sixteen in the Bag", "Be able to carry sixteen bombs.", 16, () => Has(ItemSlot.MaxBombs)),
            M("rupees", "The Bag Is Full", "Hold 255 rupees.", 255, () => Has(ItemSlot.Rupees)),
            M("places", "All of Hyrule", "Set foot in every place of the overworld.", Places, () => World().PlacesSeen),
            M("foes", "Five Hundred Fewer", "Defeat five hundred enemies.", 500, () => World().Profile.Statistics.Kills.Values.Sum()),
        });
        return feats;
    }
}
