// A wall that is built and not rock (decision 0111, the owner's choice of tools/mockups/look_house.py): castle stone, and field
// stone under oak beams. TerrainPainter.Walls.cs is the walls' hub.
//
// It is the same block as every wall of the game, seen from the same height (decision 0021): eight rows of its top over a face
// a tile high, or a tile of top where a wall stands south of it. What is its own is that it was made by hand. Its edges are
// straight and its corners square, its face is laid stone, and its top is never black: a coping of cut stones along every
// open edge round a fill a little sunk, or, on a timbered wall, planks inside a beam.
//
// It meets rock along the tile's edge, and rock's stones never come from it (RockAt, TerrainPainter.Walls.cs).

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // How broad the coping is.
    const int Coping = 4;

    static void BuiltWall(in Around a, int tx, int ty, BuiltLook look, bool faced, Span<uint> cell, int stride)
    {
        BuiltTop(a, tx, ty, look, faced, cell, stride);
        if (faced) BuiltFace(a, tx, ty, look, cell[(Look.TopRise * stride)..], stride);
    }

    // Its top: the whole tile's, or the far half of it over a face.
    static void BuiltTop(in Around a, int tx, int ty, BuiltLook look, bool faced, Span<uint> cell, int stride)
    {
        bool n = a.IsWall(tx, ty - 1), e = a.IsWall(tx + 1, ty), w = a.IsWall(tx - 1, ty), s = !faced;
        bool nw = a.IsWall(tx - 1, ty - 1), ne = a.IsWall(tx + 1, ty - 1), sw = a.IsWall(tx - 1, ty + 1), se = a.IsWall(tx + 1, ty + 1);
        const int far = 99, last = TS - 1, half = Look.TopRise - 1;
        int rows = faced ? Look.TopRise : TS;
        bool along = (e || w) && !s;                           // which way its planks run
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < TS; x++)
            {
                // How far in from each open side; and from a corner alone that is open. A face hides the near half of the
                // top of the wall beside it, so a corner to the south opens half a tile sooner.
                int north = n ? far : y, south = s ? far : rows - 1 - y, west = w ? far : x, east = e ? far : last - x;
                if (n && w && !nw) north = Math.Min(north, Math.Max(y, x));
                if (n && e && !ne) north = Math.Min(north, Math.Max(y, last - x));
                if (s && w && !sw) south = Math.Min(south, Math.Max(half - y, x));
                if (s && e && !se) south = Math.Min(south, Math.Max(half - y, last - x));
                int d = Math.Min(Math.Min(north, south), Math.Min(west, east));
                int wx = tx * TS + x, wy = ty * TS + y;
                Rgba colour = look.Timber is { } timber ? timber[Planks(d, north, south, west, along, wx, wy)] : look.Stone[Stones(d, north, south, west, wx, wy)];
                cell[y * stride + x] = Pack(colour);
            }
        }
    }

    // A tone of a timbered wall's top: a beam round its edge, its north and west sides and its lip over the face in the light,
    // and planks inside it along the wall's own way.
    static int Planks(int d, int north, int south, int west, bool along, int wx, int wy)
    {
        if (d == 0) return south == 0 ? 6 : north == 0 || west == 0 ? 5 : 3;
        if (d == 1) return 4;
        if (d == 2) return 2;
        int u = along ? wx : wy, v = along ? wy : wx, plank = v >> 2;
        if (Num.FloorMod(u, 24) == Num.FloorMod(plank * 9, 24)) return 1;
        int tone = (v & 3) == 0 ? 2 : 3;
        return Hash.Below(u >> 2, v, 0xB0A4, 100) < 25 ? tone + 1 : tone;
    }

    // A tone of a stone wall's top: the coping, a stone every ten pixels along the edge, lit along its outer side; inside it
    // flags, sunk a pixel, dark along their north and west where the coping stands over them.
    static int Stones(int d, int north, int south, int west, int wx, int wy)
    {
        if (d < Coping)
        {
            bool across = d == north || d == south;
            int run = (across ? wx : wy) + (d == north ? 0 : d == south ? 5 : d == west ? 3 : 8), stone = Num.FloorDiv(run, 10);
            bool joint = Num.FloorMod(run, 10) == 0;
            if (joint) return d > 0 ? 2 : 4;
            int tone = d == 0 ? (across || d == west ? 6 : 4) : d == Coping - 1 ? 4 : 5;
            return d > 0 && Hash.Below(stone, across ? wy >> 4 : wx >> 4, 0xC0B1, 100) < 30 ? tone - 1 : tone;
        }
        if (Math.Min(north, west) == Coping) return 1;
        int column = wx >> 3, down = wy + (column & 1) * 4;
        int flag = Hash.Below(column, down >> 3, 0xF1A6, 100) < 30 ? 2 : 3;
        return (wx & 7) == 0 || (down & 7) == 0 ? flag - 1 : flag;
    }

    // Its face: the laid stone from its place in the world, so it runs on along the wall; its ends squared, the west one in the
    // light and the east one turned from it. A timbered wall has an upright at each end and at every third tile.
    static void BuiltFace(in Around a, int tx, int ty, BuiltLook look, Span<uint> cell, int stride)
    {
        bool endsWest = !a.IsWall(tx - 1, ty), endsEast = !a.IsWall(tx + 1, ty);
        for (int v = 0; v < TS; v++)
            for (int x = 0; x < TS; x++) cell[v * stride + x] = Pack(look.At(tx * TS + x, v));
        if (look.Timber is { } timber)
        {
            if (endsWest) Upright(cell, stride, timber, 0);
            if (endsEast) Upright(cell, stride, timber, TS - 5);
            if (!endsWest && !endsEast && Num.FloorMod(tx, 3) == 0) Upright(cell, stride, timber, 5);
            if (endsEast)
                for (int v = 1; v < TS; v++) cell[v * stride + TS - 1] = Pack(timber[1]);
            return;
        }
        for (int v = 0; v < TS; v++)
        {
            if (endsWest) cell[v * stride] = Pack(look.Stone[v == 0 ? 2 : v % 5 != 4 ? 4 : 2]);
            if (endsEast) cell[v * stride + TS - 1] = Pack(look.Stone[1]);
        }
    }

    // An oak upright five pixels broad, under the beam, pegged twice.
    static void Upright(Span<uint> cell, int stride, Rgba[] timber, int x)
    {
        ReadOnlySpan<int> tones = [2, 5, 4, 3, 1];
        for (int v = 5; v < TS; v++)
            for (int i = 0; i < 5; i++) cell[v * stride + x + i] = Pack(timber[Math.Max(1, tones[i] - (v is 5 or TS - 1 ? 1 : 0))]);
        foreach (int v in (ReadOnlySpan<int>)[7, 13])
        {
            cell[v * stride + x + 2] = Pack(timber[1]);
            cell[(v - 1) * stride + x + 2] = Pack(timber[6]);
        }
    }
}
