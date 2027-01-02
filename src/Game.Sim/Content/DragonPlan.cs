// Where the bones of the dragon lie (milestone 31), written by tools/mockups/export_open.py from open/dragon.py and never edited by hand: a piece to a tile, from the middle of it all, and whether one can walk there. A piece's state is its place in this list.

namespace Game.Content;

public static class DragonPlan
{
    public static readonly (int X, int Y, bool Blocks)[] Bones =
    [
        (-1, -6, false), (-2, -5, false), (-1, -5, false), (-2, -4, true), (1, -4, true), (2, -4, true), (3, -4, true), (4, -4, false), (-6, -3, false), (-5, -3, true),
        (-4, -3, true), (-3, -3, true), (-2, -3, true), (-1, -3, true), (0, -3, true), (1, -3, true), (2, -3, true), (3, -3, true), (4, -3, false), (-6, -2, false),
        (-2, -2, true), (-1, -2, true), (0, -2, true), (1, -2, false), (4, -2, true), (5, -2, true), (6, -2, false), (-3, -1, false), (-1, -1, false), (0, -1, true),
        (1, -1, false), (3, -1, false), (4, -1, true), (-3, 0, true), (-2, 0, false), (-1, 0, false), (0, 0, true), (1, 0, false), (2, 0, false), (3, 0, false),
        (4, 0, false), (7, 0, false), (-6, 1, false), (-5, 1, false), (-3, 1, false), (-2, 1, false), (-1, 1, false), (0, 1, false), (1, 1, false), (2, 1, false),
        (3, 1, false), (4, 1, true), (5, 1, true), (6, 1, true), (7, 1, true), (8, 1, true), (9, 1, false), (-7, 2, false), (-6, 2, false), (-5, 2, true),
        (-4, 2, true), (-3, 2, false), (-2, 2, false), (-1, 2, false), (0, 2, false), (1, 2, false), (2, 2, false), (3, 2, false), (4, 2, true), (9, 2, true),
        (-8, 3, false), (-7, 3, true), (-6, 3, true), (-5, 3, true), (-4, 3, false), (-2, 3, false), (-1, 3, true), (0, 3, true), (1, 3, false), (2, 3, true),
        (3, 3, true), (-8, 4, true), (-7, 4, true), (-6, 4, true), (-5, 4, false), (-3, 4, true), (-2, 4, true), (-1, 4, true), (0, 4, true), (1, 4, true),
        (2, 4, true), (3, 4, true), (4, 4, true), (-8, 5, true), (-7, 5, true), (-3, 5, false), (0, 5, true), (1, 5, true), (2, 5, true), (3, 5, true),
        (4, 5, true), (5, 5, true), (6, 5, true), (7, 5, false), (3, 6, true), (4, 6, true), (5, 6, true), (6, 6, true),
    ];
}
