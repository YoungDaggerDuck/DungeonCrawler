// The few numbers that set how the world is laid out on screen. They are for the client alone: the simulation
// knows nothing of how a wall is drawn.
//
// A wall is a block, drawn as the owner's references draw one (docs/decisions/0021-walls-are-blocks.md):
//   - Its top is its own tile's square, drawn TopRise art pixels up the screen from where the wall stands. So
//     the tops of all walls are one plane, half a tile up, and a wall hides TopRise pixels of whatever is
//     north of it.
//   - A wall with open ground south of it shows a front face, a tile high, on its own tile. The face covers
//     the near half of the wall's own top, so above a face a band of top TopRise high shows.
// A block alone is therefore a tile and a half tall on the screen (docs/art/walls.md has the measurements).

using Game.Worlds;

namespace Game.Art;

public static class Look
{
    /// <summary>Art pixels to a tile. The same number as the world's own.</summary>
    public const int TS = World.TS;

    /// <summary>How far up the screen a wall's top is drawn from where the wall stands, and so how much a wall hides of what is north of it.</summary>
    public const int TopRise = 8;

    /// <summary>The height of a block's picture: the band of top that shows above a face, over the face.</summary>
    public const int BlockHigh = TS + TopRise;

    /// <summary>
    /// Whether the crowns of trees sway by the clock (decision 0076). The owner may rather they stood still: this one
    /// line. A renderer is made with it (WorldRenderer.CrownsSway).
    /// </summary>
    public const bool CrownsSway = true;

    /// <summary>
    /// Whether a tree's crown thins while the player stands behind it (decision 0082), so that they are seen through
    /// it. The owner may rather it did not: this one line. A renderer is made with it (WorldRenderer.CrownsThin).
    /// </summary>
    public const bool CrownsThin = true;
}
