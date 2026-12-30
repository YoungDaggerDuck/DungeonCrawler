// What a draught out of a chest does to whoever drinks it, for a minute or two (decision 0236): Draughts.cs says how much, and for how long. Unlike a good meal (MealKind.cs), of which the last counts, all of them work side by side.

namespace Game.Content;

public enum Draught
{
    None,

    /// <summary>Their skin is as stone: what hits them does half the harm.</summary>
    Stoneskin,

    /// <summary>A pick comes down half as fast again.</summary>
    Miner,

    /// <summary>Ore and gems shine through the rock.</summary>
    OreSight,

    /// <summary>Water bears them.</summary>
    WaterWalk,

    /// <summary>They hit much harder, and are hurt more.</summary>
    Berserk,
}
