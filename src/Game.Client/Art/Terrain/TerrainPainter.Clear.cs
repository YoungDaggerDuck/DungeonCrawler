// Clear water (decision 0108, ClearLook): its floor seen through it, the things lying on the floor, and which part of a
// water tile is far enough from its shore for a thing or, in the renderer, a ripple (Rendering/Ripples.cs asks Edges and
// Keeps). The hub is TerrainPainter.cs; the rest of water is TerrainPainter.Water.cs.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>A thing on a water tile's floor: which (null for none), and where its top left lies in the tile.</summary>
    internal readonly record struct FloorThing(TileDetail? Which, int Ox, int Oy);

    // The tiles round a water tile that are not water, as bits.
    internal const int EdgeN = 1, EdgeS = 2, EdgeW = 4, EdgeE = 8, EdgeNW = 16, EdgeNE = 32, EdgeSW = 64, EdgeSE = 128;

    /// <summary>How many pixels in from a side or corner that is not water a thing or a ripple keeps.</summary>
    public const int ShoreKeep = 6;

    /// <summary>Which of the eight tiles round (tx, ty) are not water, as the Edge bits.</summary>
    static int Edges(in Around a, int tx, int ty) =>
        (IsWater(a, tx, ty - 1) ? 0 : EdgeN) | (IsWater(a, tx, ty + 1) ? 0 : EdgeS) | (IsWater(a, tx - 1, ty) ? 0 : EdgeW) | (IsWater(a, tx + 1, ty) ? 0 : EdgeE)
        | (IsWater(a, tx - 1, ty - 1) ? 0 : EdgeNW) | (IsWater(a, tx + 1, ty - 1) ? 0 : EdgeNE) | (IsWater(a, tx - 1, ty + 1) ? 0 : EdgeSW) | (IsWater(a, tx + 1, ty + 1) ? 0 : EdgeSE);

    /// <summary>The same of a tile of the world: which of the eight tiles round it are not water.</summary>
    public static int Edges(World world, int tx, int ty)
    {
        int edges = 0;
        for (int k = 0; k < 8; k++)
        {
            (int ox, int oy, int bit) = Round8[k];
            ushort ground = WaterUnder(world.GetTile(TileLayer.Ground, tx + ox, ty + oy));
            bool water = world.GetTile(TileLayer.Wall, tx + ox, ty + oy) == Tiles.None && ground != Tiles.None && TerrainLooks.Ground(ground).Water != null;
            if (!water) edges |= bit;
        }
        return edges;
    }

    /// <summary>
    /// Which pixels of a tile are water whose shore is drawn round, row by row: of a water's tile, or of one beside it, where a corner of the water reaches over (decision 0128: a water that moves is drawn over the ground's own).
    /// </summary>
    public static void RoundWater(World world, int tx, int ty, double reach, Span<bool> under)
    {
        const int cells = (1 + Reads * 2) * (1 + Reads * 2);
        Span<ushort> ground = stackalloc ushort[cells], wall = stackalloc ushort[cells];
        var around = new Around(world, tx, ty, tx, ty, ground, wall);
        for (int ly = 0; ly < TS; ly++)
            for (int lx = 0; lx < TS; lx++)
                under[ly * TS + lx] = !around.IsWall(tx, ty) && RoundShore(around, tx, ty, lx, ly, reach) - Wobble.Bulge(tx * TS + lx, ty * TS + ly) > 0;
    }

    /// <summary>
    /// The same for a tile of a sea or beside one (decision 0162, Rendering/Sea/SeaChunk.Shore.cs), but with whatever stands in the sea taken for the water it stands in: a sea's shore is the land's, and a rock in it has the sea all
    /// round its foot.
    /// </summary>
    public static void RoundSea(World world, int tx, int ty, double reach, Span<bool> under)
    {
        const int cells = (1 + Reads * 2) * (1 + Reads * 2);
        Span<ushort> ground = stackalloc ushort[cells], wall = stackalloc ushort[cells];
        var around = new Around(world, tx, ty, tx, ty, ground, wall);
        for (int k = 0; k < cells; k++)
            if (wall[k] is not (Tiles.None or Unknown) && ground[k] != Tiles.None && TerrainLooks.Ground(ground[k]).Water != null) wall[k] = Tiles.None;
        for (int ly = 0; ly < TS; ly++)
            for (int lx = 0; lx < TS; lx++)
                under[ly * TS + lx] = RoundShore(around, tx, ty, lx, ly, reach) - Wobble.Bulge(tx * TS + lx, ty * TS + ly) > 0;
    }

    static readonly (int, int, int)[] Round8 =
        [(0, -1, EdgeN), (0, 1, EdgeS), (-1, 0, EdgeW), (1, 0, EdgeE), (-1, -1, EdgeNW), (1, -1, EdgeNE), (-1, 1, EdgeSW), (1, 1, EdgeSE)];

    /// <summary>
    /// True if the pixels x0..x1, y0..y1 of a water tile (counted in the tile, any of them may lie past it) keep ShoreKeep
    /// pixels from every side and corner of it that is not water: so far from the shore, however it is rounded, a thing
    /// lies wholly on the floor and a ripple wholly on the water.
    /// </summary>
    public static bool Keeps(int edges, int x0, int y0, int x1, int y1)
    {
        int k = ShoreKeep, far = TS - ShoreKeep;
        if ((edges & EdgeN) != 0 && y0 < k) return false;
        if ((edges & EdgeS) != 0 && y1 >= far) return false;
        if ((edges & EdgeW) != 0 && x0 < k) return false;
        if ((edges & EdgeE) != 0 && x1 >= far) return false;
        if ((edges & EdgeNW) != 0 && x0 < k && y0 < k) return false;
        if ((edges & EdgeNE) != 0 && x1 >= far && y0 < k) return false;
        if ((edges & EdgeSW) != 0 && x0 < k && y1 >= far) return false;
        if ((edges & EdgeSE) != 0 && x1 >= far && y1 >= far) return false;
        return x0 >= 0 && y0 >= 0 && x1 < TS && y1 < TS;
    }

    /// <summary>The thing on the floor of the water tile (tx, ty), by its place: more often at the shore; none where it would not keep from it.</summary>
    static FloorThing ThingIn(in Around a, int tx, int ty, ClearLook clear)
    {
        int edges = Edges(a, tx, ty);
        if (Hash.Below(tx, ty, 0xC1EA, edges != 0 ? clear.ThingsAtShoreOneIn : clear.ThingsOutOneIn) != 0) return default;
        TileDetail thing = clear.Things[Hash.Below(tx, ty, 0xC1EB, clear.Things.Length)];
        // with its shade, a pixel below and a pixel to the right
        int w = thing.Width + 1, h = thing.Height + 1;
        int ox = 1 + Hash.Below(tx, ty, 0xC1EC, TS - 1 - w), oy = 1 + Hash.Below(tx, ty, 0xC1ED, TS - 1 - h);
        return Keeps(edges, ox, oy, ox + w - 1, oy + h - 1) ? new FloorThing(thing, ox, oy) : default;
    }

    /// <summary>
    /// A pixel of clear water `out` eighths of a pixel out from its shore (int.MaxValue for none within two tiles): its rim,
    /// else the floor seen through it (a thing's colour where one lies, a pixel of shade under it) mixed with the water's
    /// own colour by how deep it is, and brought to the nearest colour of the look's few.
    /// </summary>
    static uint ClearColour(ClearLook clear, Rgba rim, int @out, int wx, int wy, in FloorThing thing)
    {
        if (@out < 8) return Pack(rim);
        int d = @out == int.MaxValue ? 99 : Math.Min(99, @out / 8 + 1);   // in pixels, the rim being 1
        int least = clear.Clear > 8 ? 320 : 140;
        int show = Math.Clamp(850 - (d - 2) * 1000 * 10 / (clear.Clear * 16), least, 850);
        int depth = Math.Clamp((d - 2) * 1000 / 18, 0, 1000);
        int level = 5000 - depth * 46 / 10, lo = Math.Clamp(level / 1000, 0, 5), hi = Math.Min(5, lo + 1);
        Rgba water = ClearLook.Mix(clear.Ramp[lo], clear.Ramp[hi], level - lo * 1000);

        GroundLook floor = TerrainLooks.Ground(clear.Floor);
        Rgba seen;
        int lx = wx & (TS - 1), ly = wy & (TS - 1);
        char letter = '.';
        if (thing.Which is { } it)
        {
            int i = lx - thing.Ox, j = ly - thing.Oy;
            if (i >= 0 && j >= 0 && i < it.Width && j < it.Height) letter = it.Rows[j][i];
            if (letter != '.')
            {
                seen = ClearLook.Tint(it.Colours[letter], ClearLook.ThingCool);
                show = Math.Max(850, show);
            }
            else
            {
                Rgba sand = ClearLook.Dim(Rgba.Unpack(floor.Tile!.At(wx, wy)), ClearLook.Wet);
                // A pixel of shade under the thing, down and to the right.
                if (j == it.Height && i >= 1 && i <= it.Width) sand = ClearLook.Dim(sand, 850);
                seen = ClearLook.Tint(sand, ClearLook.Cool);
            }
        }
        else seen = ClearLook.Tint(ClearLook.Dim(Rgba.Unpack(floor.Tile!.At(wx, wy)), ClearLook.Wet), ClearLook.Cool);

        Rgba mixed = ClearLook.Mix(seen, water, 1000 - show);
        Rgba[] palette = clear.Palette(rim, floor.Tile!.Ramp);
        Rgba best = palette[0];
        int bestFar = int.MaxValue;
        foreach (Rgba c in palette)
        {
            int dr = c.R - mixed.R, dg = c.G - mixed.G, db = c.B - mixed.B, far = dr * dr + dg * dg + db * db;
            if (far < bestFar) (best, bestFar) = (c, far);
        }
        return Pack(best);
    }
}
