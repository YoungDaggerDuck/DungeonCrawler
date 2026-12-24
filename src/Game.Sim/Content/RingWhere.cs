// Where on its band a thing strewn over a ringed place may lie, by the water (decision 0080; RingStrewn.cs): anywhere,
// only on a tile with water at one of its four sides, only on a tile of water with water on all eight, or out over the water from its
// north bank, as a landing is (decision 0129): its first row at the bank, water on every other side of the rows after it. Water is
// ground that is an edge (decision 0071): a band of it, or a pool.

namespace Game.Content;

public enum RingWhere
{
    Anywhere,
    AtWater,
    OffShore,
    FromBank,
}
