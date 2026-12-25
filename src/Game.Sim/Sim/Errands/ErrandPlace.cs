// A place that an errand leads to, once the player has said yes and it has been looked for (ErrandState.Places; decisions 0156 and 0158).

namespace Game.Sim;

/// <param name="At">Where it lies, in tiles: nowhere while its breadth is 0, for one that could not be found.</param>
/// <param name="Met">True once what was to be found there has been: no needle leads there any more.</param>
public readonly record struct ErrandPlace((int X, int Y, int Wide, int High) At, bool Met = false);
