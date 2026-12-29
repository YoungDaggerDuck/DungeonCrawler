// What a thing out of the lands' chests does beside its numbers (decision 0211; the owner, 29 December 2026: "Fine we can easily be creative etc. and have some nice mechanics, but in that case explain better!"): one to an item (ItemKind.Trick), and what it says of
// itself says it outright (ItemKind.Says). The first of these are worn, and do what they do by themselves; the others are used from the hand. What does it is Game.Sim's (Sim/Trinkets, and the hook's pull the player's own: Player.Hook.cs).

namespace Game.Content;

public enum Trick
{
    None,

    /// <summary>Torches are set down for their wearer as they walk in the dark.</summary>
    Lights,

    /// <summary>It sings of ore and gems hidden in the rock close by.</summary>
    Sings,

    /// <summary>Every so many hits one counts double.</summary>
    Echoes,

    /// <summary>Whoever strikes its wearer up close is hurt by it.</summary>
    Thorns,

    /// <summary>What its wearer shoots comes off walls once.</summary>
    Bounces,

    /// <summary>Once a day what would have felled its wearer leaves them two hearts.</summary>
    Feather,

    /// <summary>The raven thieves take its wearer for one of theirs.</summary>
    Masks,

    /// <summary>Thrown at a wall it pulls whoever threw it there, over holes and water.</summary>
    Hauls,

    /// <summary>Rung, it takes whoever stands still beside it home to their bed.</summary>
    Homeward,

    /// <summary>Opened, it lets out a firefly that leads to a chest nobody has opened.</summary>
    Leads,
}
