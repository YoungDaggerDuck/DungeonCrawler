// Where on its band a thing strewn over a ringed place may lie, by the water (decision 0080; RingStrewn.cs): anywhere,
// only on a tile with water at one of its four sides, only on a tile of water with water on all eight, or out over the water from its
// north bank, as a landing is (decision 0129): its first row at the bank, water on every other side of the rows after it. Water is
// ground that is an edge (decision 0071): a band of it, or a pool. An outcrop of rock may stand at the water's north bank, water running from it (decision 0176): every tile of the line's own letter has water south of it; or it stands on dry ground, anywhere on its band; and an island
// may lie out in the water, with water round all of it, on ground nobody stands on.

namespace Game.Content;

public enum RingWhere
{
    Anywhere,
    AtWater,
    OffShore,
    FromBank,
    Outcrop,
    DryOutcrop,
    Island,

    /// <summary>In the heart of what it lies on, as far from anything else as may be (decision 0213): the one thing one has come for.</summary>
    Heart,
}
