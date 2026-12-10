// The few numbers that set how the world is laid out on screen. They are for the client alone: the simulation
// knows nothing of how tall a wall is drawn.

namespace Game.Art;

public static class Look
{
    /// <summary>Art pixels to a tile. The same number as the world's own.</summary>
    public const int TS = Worlds.World.TS;

    /// <summary>
    /// How far up the screen a wall's top is drawn above its foot, in art pixels: the height of its front face.
    /// A wall hides this much of the floor north of it. Settled with a mock-up (docs/decisions/0008-wall-height.md).
    /// </summary>
    public const int WallH = 10;
}
