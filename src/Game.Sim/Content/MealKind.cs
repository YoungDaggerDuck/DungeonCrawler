// What a good meal does for whoever has eaten it, for some minutes (decision 0157): Meals.cs says how much. One at a time: the last meal is the one that counts.

namespace Game.Content;

public enum MealKind
{
    None,

    /// <summary>A heart comes back now and then.</summary>
    Mends,

    /// <summary>The light they carry reaches further.</summary>
    Sight,

    /// <summary>Glow fills sooner.</summary>
    Glow,

    /// <summary>What hits them hurts less.</summary>
    Stout,

    /// <summary>They dig harder; strike and shoot harder; walk faster.</summary>
    Digs, Blows, Strides,

    /// <summary>All of it at once.</summary>
    Feast,

    /// <summary>What is rare bites oftener.</summary>
    Luck,

    /// <summary>Mushrooms come up behind them as they walk (out of the hermit's kettle, decision 0215).</summary>
    Sprouts,
}
