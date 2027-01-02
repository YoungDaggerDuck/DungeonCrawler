// The layers of collision, as flags (engine guide §8.5). A shape says which layers stop it. Tiles and objects
// answer from their tables (Collision.cs): a wall is Terrain; a fence is Low, which stops feet and not shots;
// a pit is Edge, which stops feet that cannot cross it and nothing else.

namespace Game.Sim;

[Flags]
public enum Layers
{
    None = 0,
    Terrain = 1 << 0,
    Low = 1 << 1,
    Edge = 1 << 2,
    PlayerBody = 1 << 3,
    CreatureBody = 1 << 4,
    CritterBody = 1 << 5,
    PlayerHurt = 1 << 6,
    CreatureHurt = 1 << 7,
    ObjectHurt = 1 << 8,
    Shot = 1 << 9,
    Drop = 1 << 10,
    Sense = 1 << 11,

    /// <summary>The edge of water: as a pit's, but there is something that bears one over it (Draught.WaterWalk, decision 0236).</summary>
    Water = 1 << 12,

    /// <summary>Water with a pad on it: as any other, but to whoever pads bear (Trick.Pads, decision 0283).</summary>
    Padded = 1 << 13,

    /// <summary>All water there is, for what goes over it.</summary>
    AnyWater = Water | Padded,

    /// <summary>What stops feet: walls, low things and edges.</summary>
    Feet = Terrain | Low | Edge | AnyWater,
}
