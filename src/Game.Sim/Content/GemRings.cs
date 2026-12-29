// Rings (milestone 27, decision 0205; the owner, 29 December 2026: "I want them to be a tad more useful.. buff magical damage, melee, ranged, mana regen, hp regen, hp etc. let's figure something nice useful out!"): seven, one to a gem, each with one number, and that the greater the better
// the metal of its band. Two may be worn, in slots of their own, and what they give adds up, two of one gem too: whoever fights only with a sword may wear two rubies.
//
// The numbers are worked out from the game's own: a tenth more harm is hardly felt, a quarter is one blow in five fewer; a heart is a tenth of a new player's health; and Glow fills in some half minute by itself. They are proposed, the owner's to judge.

namespace Game.Content;

public static class GemRings
{
    /// <summary>In the order of Gems: ruby, topaz, emerald, aquamarine, sapphire, amethyst, moonstone.</summary>
    public static readonly RingKind[] All =
    [
        new(RingGift.Melee, [0.10, 0.15, 0.20, 0.25], "Your blows harm {0} % more"),
        new(RingGift.Twice, [0.08, 0.12, 0.16, 0.20], "{0} of a hundred hits count double"),
        new(RingGift.Ranged, [0.10, 0.15, 0.20, 0.25], "What you shoot and throw harms {0} % more"),
        new(RingGift.Mends, [20, 16, 12, 10], "A heart back every {0} seconds, in a fight too"),
        new(RingGift.Glow, [0.25, 0.40, 0.55, 0.70], "Your Glow fills {0} % faster"),
        new(RingGift.Magic, [0.10, 0.15, 0.20, 0.25], "Your wands harm {0} % more"),
        new(RingGift.Hearts, [1, 2, 3, 4], "{0} more hearts while you wear it"),
    ];

    /// <summary>The ring with a gem in a band of a metal; and what a ring is, null for anything else.</summary>
    public static ushort Of(int gem, Metal metal) => (ushort)(Items.FirstRing + gem * Items.Metals + (int)metal);
    public static (int Gem, Metal Metal)? At(ushort item) => item >= Items.FirstRing && item < Items.FirstRing + Gems.Count * Items.Metals ? ((item - Items.FirstRing) / Items.Metals, (Metal)((item - Items.FirstRing) % Items.Metals)) : null;
}
