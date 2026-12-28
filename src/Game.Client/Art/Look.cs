// The few numbers that set how the world is laid out on screen. They are for the client alone: the simulation
// knows nothing of how a wall is drawn.
//
// A wall is a block, drawn as the owner's references draw one (docs/decisions/0021-walls-are-blocks.md):
//   - Its top is its own tile's square, drawn TopRise art pixels up the screen from where the wall stands. So
//     the tops of all walls are one plane, half a tile up, and a wall hides TopRise pixels of whatever is
//     north of it.
//   - A wall with open ground south of it shows a front face on its own tile, a tile high, or for natural rock
//     FrontRise more. The face covers the near half of the wall's own top, so above a face the far half shows, less that.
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
    /// How far over its own tile the front of natural rock goes up (decision 0190; the owner, 28 December 2026: "I also suggest we generally make walls a tiny bit taller than they are here! And then the area you can see on top slightly smaller"). So its front is a tile and this high, and of its top this much
    /// less is seen over it; as high in all as every block is, so nothing more is hidden behind it. What is built, and basalt in columns, have fronts a tile high.
    /// </summary>
    public const int FrontRise = 2;

    /// <summary>How far before its own tile a stone at the foot of rock may lie, in art pixels down the screen.</summary>
    public const int FootOver = 3;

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

    /// <summary>
    /// Whether the day under an opening's rim dims towards a deep green, as the owner's study of light does (decision
    /// 0085), and not towards milestone 16's sky blue. One line back.
    /// </summary>
    public const bool GreenShade = true;

    /// <summary>
    /// How grass is painted as a tile (decision 0088): the owner chooses between the styles; a sheet of each is made by
    /// painting with each in turn (`tools/grass-styles.sh`). The owner's own, drawn, since 19 December 2026 (decision 0094:
    /// "Love it! Make this the standard!").
    /// </summary>
    public const Terrain.TileStyle GrassStyle = Terrain.TileStyle.Drawn;

    /// <summary>Whether a tree's shadow is its dappled shade (decision 0085), or the plain oval every other thing has. One line.</summary>
    public const bool DappledShade = true;

    /// <summary>Whether motes of light drift in the rays of the day (decision 0085). One line.</summary>
    public const bool Motes = true;

    /// <summary>
    /// Whether amber caps glow (decision 0085): with this off they are drawn as plain mushrooms with no halo. (The tile
    /// and its light in the simulation stay, so nothing generated moves.)
    /// </summary>
    public const bool AmberCaps = true;

    /// <summary>
    /// Whether a torch that is chosen in the hotbar is held up and lights the way (Scene.Player.cs, AddBearer), as the flame of the Blushgrove is. Off until the owner has said so: today only a torch that is set down gives light (28 December 2026).
    /// </summary>
    public const bool TorchInHand = false;
}
