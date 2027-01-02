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

    /// <summary>Whoever stands still has more armour (decision 0266).</summary>
    Braces,

    /// <summary>Whoever stands quite still is seen by nobody who is not right beside them.</summary>
    Leafs,

    // ---- Out of the far lands' chests (decision 0283) ----

    /// <summary>On ice its wearer goes nearly twice as fast.</summary>
    Skates,

    /// <summary>One shot in four goes back to whoever shot it.</summary>
    Mirrors,

    /// <summary>Lily pads bear its wearer.</summary>
    Pads,

    /// <summary>Spores hang behind its wearer as they walk.</summary>
    Trails,

    /// <summary>What burns on the ground does not burn its wearer.</summary>
    Soles,

    /// <summary>What is made of bars takes one bar in four less.</summary>
    Smiths,

    /// <summary>Whoever has walked for three seconds without a stop goes faster until they stop.</summary>
    Runs,

    /// <summary>Under the open sky its wearer hits and digs better, and hearts come back.</summary>
    Suns,

    /// <summary>Nothing slows its wearer.</summary>
    Treads,

    /// <summary>Draughts and meals last longer.</summary>
    Hours,

    /// <summary>Thrown at a wall it pulls whoever threw it there, over holes and water.</summary>
    Hauls,

    /// <summary>Rung, it takes whoever stands still beside it home to their bed.</summary>
    Homeward,

    /// <summary>Opened, it lets out a firefly that leads to a chest nobody has opened.</summary>
    Leads,

    // ---- Things out of the same chests that are no accessories (decision 0236; Sim/Kit) ----

    /// <summary>Set up, it draws whoever is after its owner on itself.</summary>
    Draws,

    /// <summary>It rolls out over water, or over nothing, the way it is pointed.</summary>
    Bridges,

    /// <summary>Read, it puts a cross on the map where a chest is buried.</summary>
    Tells,

    /// <summary>It calls a wren, that fights beside whoever called it.</summary>
    Wren,

    /// <summary>Thrown up, three cranes of paper circle whoever threw them, and dive at whoever comes near (decision 0247).</summary>
    Cranes,
}
