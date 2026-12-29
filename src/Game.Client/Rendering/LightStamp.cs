// One source's light (engine guide §5.9): one number for each open tile within its reach R,
// f = curve(distance / R), with the model's stepped curve.
//
//   An open tile takes f only so far as straight lines from the source to it cross no wall. The lines go to
//   the tile's four corners (a little inside them), and the tile takes the share that are clear, which
//   softens the edge of a shadow.
//   A shut door takes light on the side it comes from, and none goes past it (decision 0117).
//   A wall takes nothing. Its top is dark, and the rim of its top and its front face are lit from the floor
//   beside them (LightField.cs), so a wall never shows light from a room it does not border.
//
// The same is worked out finely, four points to a tile each way, with the way the light comes from: LightStamp.Fine.cs. That is what is seen (Lamplight.cs, decision 0190); what is here is how light a tile is in all, from which light comes back into shadows.
//
// A still source's stamp is kept and dropped when a tile changes inside its square. A moving source's stamp
// is made afresh each frame from its exact place, so its light glides and does not jump from tile to tile.
// LightField.cs adds stamps up into the frame's light.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class LightStamp
{
    /// <summary>The stamp's square, in tiles: its corner and its side.</summary>
    public int X0 { get; private set; }
    public int Y0 { get; private set; }
    public int Size { get; private set; }

    /// <summary>How far it was made to reach, in tiles.</summary>
    public double Reach { get; private set; }

    /// <summary>The share of the light each tile takes on its floor, row by row. A wall takes none.</summary>
    public float[] Share { get; private set; } = [];

    // The walls in the square, and what stops light: they, and shut doors.
    bool[] walls = [], stops = [];

    /// <summary>Works the stamp out for a source at a place, in tiles (a tile's middle is at .5), with a reach in tiles.</summary>
    /// <param name="soft">True for what is no flame but glows all over, a patch of water or of ember: its light is worked out from its middle alone.</param>
    public void Make(World world, double sourceX, double sourceY, double reach, bool soft = false)
    {
        Reach = reach;
        int r = (int)Math.Ceiling(reach);
        int sx = Num.FloorToInt(sourceX), sy = Num.FloorToInt(sourceY);
        X0 = sx - r;
        Y0 = sy - r;
        Size = r * 2 + 1;
        if (Share.Length < Size * Size)
        {
            Share = new float[Size * Size];
            walls = new bool[Size * Size];
            stops = new bool[Size * Size];
        }

        // The walls in the square, read once, so that the lines below never ask the world.
        for (int j = 0; j < Size; j++)
        {
            Chunk? chunk = null;
            for (int i = 0; i < Size; i++)
            {
                int x = X0 + i, y = Y0 + j;
                if (chunk == null || (x & (Chunk.Size - 1)) == 0) chunk = world.ChunkAt(x, y);
                int at = Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1));
                walls[j * Size + i] = chunk != null && chunk.Tiles(TileLayer.Wall)[at] != Tiles.None;
                stops[j * Size + i] = walls[j * Size + i] || (chunk != null && Tiles.IsShut[chunk.Tiles(TileLayer.Object)[at]]);
            }
        }

        double lx = sourceX - X0, ly = sourceY - Y0; // the source within the square
        for (int j = 0; j < Size; j++)
        {
            for (int i = 0; i < Size; i++)
            {
                double dx = i + 0.5 - lx, dy = j + 0.5 - ly;
                double f = LightKind.Curve(Math.Sqrt(dx * dx + dy * dy) / reach);
                if (f <= 0 || walls[j * Size + i])
                {
                    Share[j * Size + i] = 0;
                    continue;
                }
                const double inset = 0.12;
                int clear = 0;
                if (Clear(lx, ly, i + inset, j + inset, i, j)) clear++;
                if (Clear(lx, ly, i + 1 - inset, j + inset, i, j)) clear++;
                if (Clear(lx, ly, i + inset, j + 1 - inset, i, j)) clear++;
                if (Clear(lx, ly, i + 1 - inset, j + 1 - inset, i, j)) clear++;
                Share[j * Size + i] = (float)(f * clear / 4.0);
            }
        }
        MakeFine(lx * World.TS, ly * World.TS, reach * World.TS, soft);
    }

    // Walks the grid along a line from the source to a point inside the tile (tx, ty). True if no wall is
    // crossed on the way. The source's own tile does not count, so a light set in a wall still shines.
    bool Clear(double x0, double y0, double x1, double y1, int tx, int ty)
    {
        int x = (int)Math.Floor(x0), y = (int)Math.Floor(y0);
        double dx = x1 - x0, dy = y1 - y0;
        int stepX = dx > 0 ? 1 : -1, stepY = dy > 0 ? 1 : -1;
        double tDeltaX = dx == 0 ? double.PositiveInfinity : Math.Abs(1 / dx), tDeltaY = dy == 0 ? double.PositiveInfinity : Math.Abs(1 / dy);
        double tMaxX = dx == 0 ? double.PositiveInfinity : ((dx > 0 ? x + 1 - x0 : x0 - x) * tDeltaX);
        double tMaxY = dy == 0 ? double.PositiveInfinity : ((dy > 0 ? y + 1 - y0 : y0 - y) * tDeltaY);

        for (int guard = 0; guard < Size * 3; guard++)
        {
            if (x == tx && y == ty) return true;
            if (tMaxX < tMaxY)
            {
                x += stepX;
                tMaxX += tDeltaX;
            }
            else
            {
                y += stepY;
                tMaxY += tDeltaY;
            }
            if ((uint)x >= (uint)Size || (uint)y >= (uint)Size) return true;
            if (x == tx && y == ty) return true;
            if (stops[y * Size + x]) return false;
        }
        return true;
    }

    /// <summary>True if a tile is inside the stamp's square: a change there makes the stamp out of date.</summary>
    public bool Covers(int x, int y) => x >= X0 && x < X0 + Size && y >= Y0 && y < Y0 + Size;

    /// <summary>True if any tile of a square of tiles is inside the stamp's square: a chunk that comes or goes, say.</summary>
    public bool Touches(int x, int y, int side) => x < X0 + Size && x + side > X0 && y < Y0 + Size && y + side > Y0;
}
