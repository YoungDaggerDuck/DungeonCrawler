// What a sword there is only one of does beside its stroke (decision 0238): a word of its line (ItemKind.Feat). How much of it, FeatKinds.cs says; what comes of it, Game.Sim's Sim/Feats.

namespace Game.Content;

public enum Feat
{
    None,

    /// <summary>The waking stone's: as it comes down stones dig themselves up out of the ground before it, one after another, each larger than the last.</summary>
    Stones,

    /// <summary>The Stranger's: as it goes round feathers fly from it, and find whom they are for by themselves.</summary>
    Feathers,

    /// <summary>The slime's: at every second cut lumps of jelly fly off it and hop on. Whom they meet sticks fast; now and then there was a coin in one.</summary>
    Jelly,

    /// <summary>The warden's: at every second cut its light goes on where the blade stops, through everybody; and in the dark all of it hurts more.</summary>
    Light,

    /// <summary>Of the last ember: where it comes down fire bursts, and twice more on along the ground.</summary>
    Fire,

    /// <summary>The geode's: splinters fly on from whom it hits; and whoever falls by it bursts into them.</summary>
    Splinters,

    /// <summary>The Starwell's: as it goes round a star falls where one points.</summary>
    Stars,

    /// <summary>The captain's: at every second cut a ball of water flies from it, and bursts on whom it meets; and in the sea it hits harder.</summary>
    Tide,

    /// <summary>The Blushgrove's: its third stroke is a long step past them all; and a moment later the petals cut once more.</summary>
    Petals,

    /// <summary>The bees': whom it has stung goes on hurting; and at every second cut that meets somebody a bee comes out of it.</summary>
    Sting,

    /// <summary>The mine's: as it comes down a cart sets off along a line there is not.</summary>
    Cart,

    /// <summary>A stumper's, and what somebody makes of one of its branches: roots come up out of the ground before it, one after another (decision 0266).</summary>
    Roots,
    StumpRoots,

    /// <summary>A gravedigger's: hands of bone come up out of the ground where he digs, one after another, toward whoever he is after (decision 0274).</summary>
    BoneHands,

    /// <summary>A rattler's bones, made into a club: what flies off it comes down a moment later on whoever it hit, and hits again (decision 0284).</summary>
    Rattle,

    /// <summary>The raven captain's: one lunge, through whoever is there, and one stands behind them (decision 0284).</summary>
    Lunge,

    /// <summary>The hidden beach's: as it goes round the old whale is heard to call, and a ring runs out from it that drives them all away.</summary>
    Call,
}
