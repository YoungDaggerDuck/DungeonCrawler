// What a sword there is only one of does beside its stroke (decision 0238): a word of its line (ItemKind.Feat). How much of it, FeatKinds.cs says; what comes of it, Game.Sim's Sim/Feats.

namespace Game.Content;

public enum Feat
{
    None,

    /// <summary>The waking stone's: teeth of rock break out of the ground before it; at every third stroke three rows of them.</summary>
    Fangs,

    /// <summary>The Stranger's: feathers fly from it, and find whom they are for by themselves.</summary>
    Feathers,

    /// <summary>The slime's: lumps of jelly fly off it and hop on. Whom they meet sticks fast; now and then there was a coin in one.</summary>
    Jelly,

    /// <summary>The watchers': its light goes on where the blade stops, through everybody; and in the dark all of it hurts more.</summary>
    Light,

    /// <summary>Of the fifth fire: each hit lights one of its coals, and with all five alight the next stroke is a wave of fire.</summary>
    Fire,

    /// <summary>The geode's: splinters fly on from whom it hits; and whoever falls by it bursts into them.</summary>
    Splinters,

    /// <summary>The Starwell's: at every third stroke stars fall where one points.</summary>
    Stars,

    /// <summary>The captain's: every third cut goes on as a wave; and in the sea it hits harder.</summary>
    Tide,

    /// <summary>The Blushgrove's: a long step with each stroke, past them all; and a moment later the petals cut once more.</summary>
    Petals,

    /// <summary>The bees': whom it has stung goes on hurting; and at every fourth hit a bee comes out of it.</summary>
    Sting,

    /// <summary>The mine's: every third stroke sends a cart down a line there is not.</summary>
    Cart,

    /// <summary>The hidden beach's: at every third stroke the old whale comes up out of the ground once more.</summary>
    Whale,
}
