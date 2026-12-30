// What a sword there is only one of does beside its stroke (decision 0238): a word of its line (ItemKind.Feat). How much of it, FeatKinds.cs says; what comes of it, Game.Sim's Sim/Feats.

namespace Game.Content;

public enum Feat
{
    None,

    /// <summary>The waking stone's: teeth of rock break out of the ground before it, a row of them, as it comes down.</summary>
    Fangs,

    /// <summary>The Stranger's: as it goes round feathers fly from it, and find whom they are for by themselves.</summary>
    Feathers,

    /// <summary>The slime's: at every second cut lumps of jelly fly off it and hop on. Whom they meet sticks fast; now and then there was a coin in one.</summary>
    Jelly,

    /// <summary>The watchers': at every second cut its light goes on where the blade stops, through everybody; and in the dark all of it hurts more.</summary>
    Light,

    /// <summary>Of the fifth fire: where it comes down a wave of fire goes out.</summary>
    Fire,

    /// <summary>The geode's: splinters fly on from whom it hits; and whoever falls by it bursts into them.</summary>
    Splinters,

    /// <summary>The Starwell's: as it goes round a star falls where one points.</summary>
    Stars,

    /// <summary>The captain's: every second cut goes on as a wave; and in the sea it hits harder.</summary>
    Tide,

    /// <summary>The Blushgrove's: its third stroke is a long step past them all; and a moment later the petals cut once more.</summary>
    Petals,

    /// <summary>The bees': whom it has stung goes on hurting; and at every second cut that meets somebody a bee comes out of it.</summary>
    Sting,

    /// <summary>The mine's: as it comes down a cart sets off along a line there is not.</summary>
    Cart,

    /// <summary>The hidden beach's: as it goes round the old whale comes up out of the ground once more.</summary>
    Whale,
}
