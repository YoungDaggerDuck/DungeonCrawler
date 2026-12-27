// What the player has on, as it is seen (decisions 0138, 0144 and 0149): a number each for their head, their body, their legs and what hangs over their back (0 for nothing), in the order tools/mockups/explorer.py dresses them. Any piece goes with any other.

using Game.Content;

namespace Game.Art;

public readonly record struct FigureLook(byte Head, byte Body, byte Legs, byte Back = 0)
{
    /// <summary>The player with nothing worn: their own hair and goggles, coat, scarf and boots.</summary>
    public static FigureLook Player => default;

    /// <summary>The player in the hot spring: a towel on their head, their shoulders bare.</summary>
    public static FigureLook Bathing => new(4, 3, 0);

    /// <summary>True under a broad brim: a flame is held further off.</summary>
    internal bool Brimmed => Head is 1 or 5 or 7;

    /// <summary>The player with what they wear on their head, body and legs (Items.None for nothing), and whether the cloak of ravens is about their shoulders. What has no picture of its own as worn is not seen.</summary>
    public static FigureLook Wearing(ushort head, ushort body, ushort legs, bool ravens = false) => new(
        (byte)(head == Items.FishersHat ? 5 : head == Items.FlowerWreath ? 6 : head == Items.CaptainsHat ? 7 : head switch { Items.BlossomHat => 1, Items.MossHood => 2, Items.GlowcapCrown => 3, _ => 0 }),
        body switch { Items.BlossomRobe => 1, Items.MossTunic => 2, _ => 0 },
        (byte)(legs == Items.Waders ? 3 : legs switch { Items.BlossomSandals => 1, Items.MossLeggings => 2, _ => 0 }),
        (byte)(ravens ? 1 : 0));
}
