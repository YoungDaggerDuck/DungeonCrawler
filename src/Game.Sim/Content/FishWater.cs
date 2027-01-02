// The waters somebody can fish in (decision 0157), each by the kind of ground it is: Fishes.WaterOf says which.

namespace Game.Content;

[Flags]
public enum FishWater
{
    None = 0,

    /// <summary>A dark pond in the rock, by the light of its lilies.</summary>
    Still = 1,

    /// <summary>A pool in the grass, under the sky.</summary>
    Pool = 2,

    /// <summary>The spring at the bottom of a skywell.</summary>
    Spring = 4,

    /// <summary>The sea of the hidden beach.</summary>
    Sea = 8,

    /// <summary>A brook.</summary>
    Brook = 16,

    /// <summary>The Starwell's, a hand deep and as deep as the night.</summary>
    Star = 32,

    /// <summary>The blind lake's, in the slate, which no light has ever been on (decision 0213).</summary>
    Blind = 64,
}
