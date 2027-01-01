// The swords, as they are in the hand and, those there is only one of, as the bag shows them (decisions 0238 and 0244): which item is which, and which of its pictures one is seen in just now, for two of them are never still. SwordDrawings.g.cs holds them (tools/mockups/export_swordart.py), SwordPicture.cs turns them;
// the bag's pictures of those anybody can make are ToolArt's.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class SwordArt
{
    /// <summary>How many there are that anybody can make: of wood, stone, copper, bronze, iron and steel. Those there is only one of come after them.</summary>
    public const int Common = 6;

    // Which of the twelve the captain's is, which is an item of the shore's; the one that is broken in four, the one that burns and the one that flows; and how many pictures a second those two are alive in.
    const int Captains = 7, Tooth = 0, Ember = 4, Tide = 7;
    const double Burns = 14, Flows = 15;

    // And after those the two nets, which go as a sword does (decision 0270).
    const int Nets = Common + 12;

    // Made as they are first asked for.
    static readonly Lazy<SwordPicture>[][] all = [.. SwordDrawings.Reliefs.Select(static of => of.Select(static r => new Lazy<SwordPicture>(() => new SwordPicture(r))).ToArray())];

    /// <summary>Which sword an item is, or -1 for what is none.</summary>
    public static int Of(ushort item) => item == Items.Net ? Nets : item == Items.SilkNet ? Nets + 1 : Only(item) is >= 0 and var only ? Common + only : item == Items.WoodSword ? 0 : item == Items.StoneSword ? 1 : Items.ArmOf(item) is (ArmKind.Sword, var metal) ? 2 + (int)metal : -1;

    /// <summary>Which of those there is only one of, or -1 for what is none of them.</summary>
    public static int Only(ushort item) => item == Items.Cutlass ? Captains : item < Items.FirstRelic || item >= Items.FirstRelic + Items.RelicKinds ? -1 : item - Items.FirstRelic is var k && k < Captains ? k : k + 1;

    /// <summary>One of those as it lies in the bag, or null for what is none.</summary>
    public static PixelCanvas? Held(ushort item) => Only(item) is >= 0 and var k ? SwordDrawings.Held[k].Colour() : null;

    /// <summary>One in the hand, as it is at a time, in seconds; `apart`: how far the pieces of the one that is broken fly from each other, 0 at rest and 1 at the most.</summary>
    public static SwordPicture At(ushort item, double clock, double apart = 0)
    {
        Lazy<SwordPicture>[] of = all[Of(item)];
        int k = of.Length == 1 ? 0 : Only(item) == Tooth ? (int)Math.Round(Math.Clamp(apart, 0, 1) * (of.Length - 1)) : (int)Math.Floor(clock * (Only(item) == Ember ? Burns : Flows)) % of.Length;
        return of[k].Value;
    }

    /// <summary>Whether it is the one that burns: flames stand up from it, whichever way it points (SwingPainter.Flames).</summary>
    public static bool IsAlight(ushort item) => Only(item) == Ember;

    /// <summary>Whether it is of fire or water, and gives a little as it is swung.</summary>
    public static bool Gives(ushort item) => Only(item) is Ember or Tide;

    /// <summary>One in the hand where it is not swung as a sword is (in a slime, in a cart), pointing so many degrees round. Its own pixel is the one that is held.</summary>
    public static Picture Turned(ushort item, double degrees, bool mirrored = false)
    {
        SwordPicture sword = At(item, 0);
        int far = (int)Math.Ceiling(sword.Long) + 14;
        var (whole, shines) = (new PixelCanvas(2 * far + 1, 2 * far + 1), new PixelCanvas(2 * far + 1, 2 * far + 1));
        sword.Paint(whole, shines, far, far, degrees, mirrored: mirrored);
        return new Picture(whole, far, far, shines);
    }
}
