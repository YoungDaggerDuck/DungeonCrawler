// Paints terrain: the ground of a stretch of tiles, and the walls that stand on it. It is the one place where
// what the terrain looks like is decided; ChunkBaker (in Rendering) calls it to fill a chunk's two pictures,
// and the art lab calls it to look at the terrain alone.
//
// Nothing here is painted from a set of tile pictures. Every pixel takes its colour from its place in the
// world and from the tiles round it (docs/decisions/0013-terrain-from-the-world.md). So:
//   - texture runs across tile borders with no seam and never repeats;
//   - where two materials meet, the line between them is a curve and never the straight edge of a tile
//     (Wobble.cs), and where two kinds of wall meet, the stones of the one lie among the stones of the other;
//   - the same pixel always comes out the same, whichever rectangle it is repainted as part of, which is what
//     lets a change repaint a few tiles and not a whole chunk.
//
// A wall is a block, drawn as the owner's references draw one (docs/decisions/0021-walls-are-blocks.md,
// 0022-rock-is-rounded-and-made-of-stones.md and 0023-a-top-is-seen-half-a-tile-in.md, and docs/art/walls.md
// for the measurements):
//   - every wall's top is drawn Look.TopRise up the screen from where the wall stands. It is seen half a tile
//     in from every edge it shows, in rows of stones, and beyond that it is black;
//   - a wall with open ground south of it shows a front face, a tile high, on its own tile, with a band of
//     its top above the face;
//   - a mass of rock is rounded at its outer corners, a block alone at its shoulders and its foot.
// So walls are no part of the ground's picture: each has a picture of its own, a tile wide and BlockHeight
// high, which stands. The ground's picture is the floor alone, with the walls' shadows on it, and runs on
// under the walls.
//
// This file is the hub: reading the tiles round a rectangle once, so that the painting never asks the world,
// and the distances the edges are measured with.
//   TerrainPainter.Ground.cs   the ground, pits, the shadows of walls, the rubble at a wall's foot, small details
//   TerrainPainter.Plain.cs    the caves' plain grounds: what lies in patches in them, and where two of them meet (decision 0174)
//   TerrainPainter.Water.cs    still water, by how far it lies from its bank
//   TerrainPainter.Walls.cs    a wall's picture: the walls' own hub
//   TerrainPainter.Shape.cs    the shape of rock: rounded corners, the sway of an outline, rows of stones
//   TerrainPainter.Tops.cs     a wall's top
//   TerrainPainter.Faces.cs    a wall's front face
//   TerrainPainter.Built.cs    a wall that is built, not rock (decision 0111)
//   TerrainPainter.Columns.cs  basalt in six-sided columns, as wall and as floor (decision 0172)
//   TerrainPainter.Slabs.cs    the temple's floor (decision 0120)
//   TerrainPainter.Floors.cs   floors laid over the ground (decision 0109)
//   TerrainPainter.Fences.cs   the shadows of fences (decision 0110)

using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    const int TS = Look.TS;

    /// <summary>How many tiles past the rectangle being painted the painting reads: a change nearer than this to a pixel may change it.</summary>
    public const int Reads = 2;

    // What a tile outside the world is taken for: solid rock of no kind. So the edge of the world is dark,
    // with no rim and no face, and nothing changes its look when the chunk beyond it arrives but that chunk.
    const ushort Unknown = ushort.MaxValue;

    // The tiles of a rectangle and a margin round it, read once.
    readonly ref struct Around
    {
        readonly Span<ushort> ground, wall;
        readonly int x0, y0, width;

        /// <summary>Which lines of patches each of the tiles is in (TerrainPainter.Plain.cs), if anything asks.</summary>
        public Span<byte> Patched { get; init; }

        /// <summary>How green each tile is and one more, for a ground that says (TileKind.Greens), else 0; empty where no tile is of one.</summary>
        public Span<byte> Greened { get; init; }

        public byte Green(int tx, int ty) => Greened[(ty - y0) * width + tx - x0];

        public byte Patch(int tx, int ty) => Patched.IsEmpty ? (byte)0 : Patched[(ty - y0) * width + tx - x0];

        /// <summary>True if any of the tiles read is a floor of basalt columns (TerrainPainter.Columns.cs), which is told here as the ground that lies under it.</summary>
        public readonly bool HasColumns;

        // Whether a spring is among them, which is told here as the rock it is set in (decision 0206).
        readonly bool hasSprings;
        readonly World world;

        /// <summary>True for a spring with an open front: water runs down it.</summary>
        public bool Runs(int tx, int ty) => hasSprings && world.GetTile(TileLayer.Wall, tx, ty) == Tiles.SpringWall && IsFaced(tx, ty);

        public Around(World world, int tx0, int ty0, int tx1, int ty1, Span<ushort> ground, Span<ushort> wall)
        {
            this.world = world;
            x0 = tx0 - Reads;
            y0 = ty0 - Reads;
            width = tx1 - tx0 + 1 + Reads * 2;
            int height = ty1 - ty0 + 1 + Reads * 2;
            this.ground = ground;
            this.wall = wall;
            for (int j = 0; j < height; j++)
            {
                Chunk? chunk = null;
                for (int i = 0; i < width; i++)
                {
                    int x = x0 + i, y = y0 + j;
                    if (chunk == null || (x & (Chunk.Size - 1)) == 0) chunk = world.ChunkAt(x, y);
                    int at = Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1));
                    ushort own = chunk == null ? Tiles.None : chunk.Tiles(TileLayer.Ground)[at];
                    if (own == Tiles.ColumnGround)
                    {
                        HasColumns = true;
                        own = Basalt.Under(chunk!.States(TileLayer.Ground)[at]);
                    }
                    ground[j * width + i] = WaterUnder(own); // a landing is the water it stands in
                    ushort stands = chunk == null ? Unknown : chunk.Tiles(TileLayer.Wall)[at];
                    if (stands == Tiles.SpringWall) (stands, hasSprings) = (Tiles.RockOf(stands, chunk!.States(TileLayer.Wall)[at]), true);
                    wall[j * width + i] = stands;
                }
            }
        }

        public static int Cells(int tx0, int ty0, int tx1, int ty1) => (tx1 - tx0 + 1 + Reads * 2) * (ty1 - ty0 + 1 + Reads * 2);

        public ushort Ground(int tx, int ty) => ground[(ty - y0) * width + tx - x0];

        public ushort Wall(int tx, int ty) => wall[(ty - y0) * width + tx - x0];

        public bool IsWall(int tx, int ty) => wall[(ty - y0) * width + tx - x0] != Tiles.None;

        /// <summary>True for a wall whose foot is in the warm lagoon (decision 0176) or in the brook (decision 0206): the water goes on under it, and has no shore there. The brook goes in under the rock at its end too. (Of a wall two tiles off nobody asks: no shore is
        /// told from there.)</summary>
        public bool OverWater(int tx, int ty)
        {
            int at = (ty - y0) * width + tx - x0, below = at + width, above = at - width;
            if (below < ground.Length && wall[below] == Tiles.None && ground[below] is Tiles.LagoonWater or Tiles.HotSpring or Tiles.ScaldWater or Tiles.BrookWater) return true;
            return above >= 0 && wall[above] == Tiles.None && ground[above] == Tiles.BrookWater;
        }

        /// <summary>True for a wall, of a kind that is known, whose south side is open: it shows a front face.</summary>
        public bool IsFaced(int tx, int ty) => Wall(tx, ty) is not (Tiles.None or Unknown) && !IsWall(tx, ty + 1);
    }

    /// <summary>
    /// True if the wall at a place shows a front face: it is a wall, and the tile south of it is in the world
    /// and is not a wall. Everything that asks whether a wall has a face asks here.
    /// </summary>
    public static bool IsFaced(World world, int tx, int ty) =>
        world.IsWall(tx, ty) && !world.IsWall(tx, ty + 1) && world.ChunkAt(tx, ty + 1) != null;

    // ---- Distances ----
    //
    // Edges are measured from a pixel's middle to a neighbouring tile, in eighths of a pixel. Places are kept
    // in half pixels so that everything is a whole number: the middle of pixel lx is at 2·lx + 1.

    static readonly byte[] Root = MakeRoots();

    static byte[] MakeRoots()
    {
        var roots = new byte[31 * 31 * 2 + 1];
        for (int i = 0; i < roots.Length; i++) roots[i] = (byte)Math.Round(Math.Sqrt(i) * 4);
        return roots;
    }

    /// <summary>
    /// From the middle of the pixel (lx, ly) of a tile to the neighbouring tile at (ox, oy) from it, each of
    /// those −1, 0 or 1: in eighths of a pixel. To the tile itself it is 0.
    /// </summary>
    static int Distance(int lx, int ly, int ox, int oy)
    {
        int dx = ox < 0 ? 2 * lx + 1 : ox > 0 ? 31 - 2 * lx : 0;
        int dy = oy < 0 ? 2 * ly + 1 : oy > 0 ? 31 - 2 * ly : 0;
        return Root[dx * dx + dy * dy];
    }

    static uint Pack(Rgba colour) => colour.Packed;
}
