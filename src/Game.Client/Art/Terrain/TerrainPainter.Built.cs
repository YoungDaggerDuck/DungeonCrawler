// A wall that is built and not rock (decision 0111, the owner's choice of tools/mockups/look_house.py): castle stone, and field
// stone under oak beams. TerrainPainter.Walls.cs is the walls' hub.
//
// It is the same block as every wall of the game, seen from the same height (decision 0021): eight rows of its top over a face
// a tile high, or a tile of top where a wall stands south of it. What is its own is that it was made by hand. Its edges are
// straight and its corners square, its face is laid stone, and its top is never black: a coping of cut stones along every
// open edge round a fill a little sunk, or, on a timbered wall, whole beams of oak laid as a carpenter lays them (decision 0119,
// tools/mockups/look_walls4.py).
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
        if (look.Mossy) MossArt.OnWall(cell, stride, tx, ty, faced ? Look.TopRise : TS, faced);
    }

    // Its top: the whole tile's, or the far half of it over a face.
    static void BuiltTop(in Around a, int tx, int ty, BuiltLook look, bool faced, Span<uint> cell, int stride)
    {
        bool n = a.IsWall(tx, ty - 1), e = a.IsWall(tx + 1, ty), w = a.IsWall(tx - 1, ty), s = !faced;
        bool nw = a.IsWall(tx - 1, ty - 1), ne = a.IsWall(tx + 1, ty - 1), sw = a.IsWall(tx - 1, ty + 1), se = a.IsWall(tx + 1, ty + 1);
        const int far = 99, last = TS - 1, half = Look.TopRise - 1;
        int rows = faced ? Look.TopRise : TS;
        if (look.Timber is { } timber)
        {
            // Beams run on through what fills a corner between them, so a broad wall is laid from side to side.
            bool filled = (w && sw) || (e && se), over = (e || w || !n) && !(n && s && !(e && w) && !filled);
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < TS; x++)
                    cell[y * stride + x] = Pack(timber[(y < Look.TopRise ? over : filled)
                        ? BeamAcross(x, y, faced, w, e, tx * TS + x)
                        : BeamDown(x, y, faced, over, ty * TS + y)]);
            return;
        }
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
                cell[y * stride + x] = Pack(look.Stone[Stones(d, north, south, west, wx, wy)]);
            }
        }
    }

    // A beam is half a tile broad, so a wall that runs across the screen shows one and a wall that runs down it two, side by side. It is lit
    // along the side the light comes from, dark along the other, and three tiles long: where two meet end to end is a joint,
    // with a peg either side. Nothing else is on it: broken grain on so narrow a thing reads as noise.
    const int Beam = TS / 2, BeamLong = 3 * TS;

    // A tone of a beam that lies across the screen, over the ends of those that run down it.
    static int BeamAcross(int x, int y, bool faced, bool w, bool e, int wx)
    {
        int b = y % Beam, joint = Num.FloorMod(wx + y / Beam * (BeamLong / 2), BeamLong);
        if (faced && y == Look.TopRise - 1) return 6;          // the lip over its face
        if (x == 0 && !w) return 5;
        if (x == TS - 1 && !e) return 2;
        if (joint == 0) return 1;
        if (Peg(b, joint) is var peg and > 0) return peg;
        return b switch { 0 => 5, 1 => 4, Beam - 2 => 2, Beam - 1 => 1, _ => 3 };
    }

    // A tone of one of the two beams that run down it, in the shade of the beam laid over their far ends if there is one.
    static int BeamDown(int x, int y, bool faced, bool under, int wy)
    {
        int b = x % Beam, joint = Num.FloorMod(wy + x / Beam * (BeamLong / 2), BeamLong);
        if (faced && y == Look.TopRise - 1) return 6;
        if (under && y == Beam) return 2;
        if (b == Beam - 1) return x < Beam ? 1 : 2;            // the seam between them, and the wall's east side
        if (joint == 0) return 1;
        if (Peg(b, joint) is var peg and > 0) return peg;
        return b switch { 0 => 5, 1 => 4, _ => 3 };
    }

    // A peg on the middle of a beam near a joint: a lit pixel and its dark one, down and to the right. 0 where there is none.
    static int Peg(int b, int joint) => (b, joint) switch
    {
        (3, 4) or (3, BeamLong - 5) => 6,
        (4, 5) or (4, BeamLong - 4) => 1,
        _ => 0,
    };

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
