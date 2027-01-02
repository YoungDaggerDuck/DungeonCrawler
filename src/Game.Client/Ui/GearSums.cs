// What all that is worn adds up to (decision 0251), told under the glass (BagView.cs): how much health and armour there is, always, and of all else that something worn gives, a line each, that which counts most in a fight first. It asks the bag as the rules do (Game.Sim's Bag), so what it says is what is so. Kept by the
// interface and read again each frame: nothing new is made.

using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed class GearSums
{
    readonly (string Word, string Says)[] lines = new (string, string)[16];

    public int Count { get; private set; }

    /// <summary>A line of it: what, and how much.</summary>
    public (string Word, string Says) this[int i] => lines[i];

    public void Read(Player player, Bag bag)
    {
        Count = 0;
        Line("Health", Figures.Of((int)Math.Round(player.MaxHealth)));
        Line("Armour", Figures.Of(bag.Armour));
        (double glow, double walks, double draws) = bag.Gives;
        Share("Speed", walks);
        Share("Melee", bag.FromRings(RingGift.Melee) + bag.Of(static k => k.Melee));
        Share("Ranged", bag.FromRings(RingGift.Ranged) + bag.Of(static k => k.Ranged));
        Share("Magic", bag.FromRings(RingGift.Magic) + bag.Of(static k => k.Magic));
        Share("Bow speed", bag.Of(static k => k.BowsSooner));
        Share("Spells cost", bag.Of(static k => k.CastsCheaper), less: true);
        Share("Double hits", bag.FromRings(RingGift.Twice), plain: true);
        Share("Digging", bag.Shore.Swings + bag.Of(static k => k.DigsFaster));
        Share("Glow", glow + bag.FromRings(RingGift.Glow));
        if (bag.FromRings(RingGift.Mends) + bag.Of(static k => k.HeartEvery > 0 ? 1 / k.HeartEvery : 0) is > 0 and var mends) Line("A heart in", Figures.Seconds((int)Math.Round(1 / mends)));
        if (bag.Of(static k => k.Reaches) is > 0 and var reach) Line("Reach", Figures.More((int)Math.Round(reach)));
        if (bag.Misses is > 0 and var misses) Share("Missed", 1.0 / misses, plain: true);
        Share("Rare finds", bag.Of(static k => k.Lucks));
    }

    void Line(string word, string says)
    {
        if (Count < lines.Length) lines[Count++] = (word, says);
    }

    // A share more, in the hundred, or less; nothing for none.
    void Share(string word, double share, bool plain = false, bool less = false)
    {
        int much = (int)Math.Round(share * 100);
        if (much > 0) Line(word, plain ? Figures.InTheHundred(much) : less ? Figures.Less(much) : Figures.Share(much));
    }
}
