// Where a loose rule lets its object lie (LooseRule.cs): anywhere on open ground, only beside a wall of a kind it
// names, or only away from every wall. Read from the walls of the four tiles beside the tile.

namespace Game.Content;

public enum LooseWhere
{
    Anywhere,
    Beside,
    AwayFromWalls,
}
