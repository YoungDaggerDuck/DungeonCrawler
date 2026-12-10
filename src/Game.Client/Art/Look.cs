// The few numbers that set how the world is laid out on screen. They are for the client alone: the simulation
// knows nothing of how a wall is drawn.
//
// A wall is drawn as the owner's references draw it (docs/decisions/0012-walls-on-their-own-tiles.md): its
// front face stands on the wall's own tile, and only a lumpy cap reaches a few pixels up over whatever is north
// of it. Nothing is shifted up the screen, so a wall hides almost nothing behind it.

using Game.Worlds;

namespace Game.Art;

public static class Look
{
    /// <summary>Art pixels to a tile. The same number as the world's own.</summary>
    public const int TS = World.TS;

    /// <summary>How many art pixels a wall's cap reaches above its own tile, at its highest.</summary>
    public const int CapH = 6;

    /// <summary>The height of a wall's front face and cap together: what a wall stands up from its foot.</summary>
    public const int WallRise = TS + CapH;
}
