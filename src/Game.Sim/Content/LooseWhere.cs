// Where a loose rule lets its object lie (LooseRule.cs): anywhere on open ground, only beside a wall of a kind it
// names, or only away from every wall; or by the grounds beside it. Read from the four tiles beside the tile.

namespace Game.Content;

public enum LooseWhere
{
    Anywhere,
    Beside,
    AwayFromWalls,

    /// <summary>On land with a water beside it, which Beside names (decision 0271).</summary>
    AtWater,

    /// <summary>In its own ground, a water, with another ground beside it: at its edge.</summary>
    AtShore,

    /// <summary>In its own ground with nothing but that on all four sides: out in a water, or well inside a patch.</summary>
    Within,
}
