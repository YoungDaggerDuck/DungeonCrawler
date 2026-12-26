// A moment at a Starwell that is seen and heard (Starwell.Told; decision 0125). Nothing in the simulation reads one.

namespace Game.Sim;

public enum WellMoment : byte
{
    /// <summary>She has heard somebody, far down, and answers.</summary>
    Sings,

    /// <summary>One of the five wakes.</summary>
    StarWakes,

    /// <summary>The five draw together.</summary>
    Gathers,

    /// <summary>They are one: her calf.</summary>
    Knits,

    /// <summary>She leaps, and she falls back.</summary>
    Leaps,
    Falls,

    /// <summary>A light comes down from the roof, and lies on the water.</summary>
    GiftComes,
    GiftLands,
}
