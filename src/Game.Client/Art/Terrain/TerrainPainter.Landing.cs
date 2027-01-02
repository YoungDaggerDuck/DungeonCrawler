// A landing of planks over water (decision 0129, tools/mockups/oasis.py, `landing`): boards across it from their place in the world, so they run on from tile to tile; a beam along each side; and where it ends to the south, how thick it is, over the
// first pixels of the water there. It is a ground of its own to feet and to the game, but to everything that asks where water is, its shore, how deep it is, it is the water it stands in: Around reads it so.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>How thick a landing is seen to be, in pixels, south of its last board; and how far its shade falls on the water, to the lower right.</summary>
    public const int LandingThick = 5, LandingShadeX = 5, LandingShadeY = 6;

    static readonly Rgba[] Planks = [Rgba.Hex("#3c2622"), Rgba.Hex("#5a3a2c"), Rgba.Hex("#7c5236"), Rgba.Hex("#9a6a42"), Rgba.Hex("#b58250"), Rgba.Hex("#cd9c64"), Rgba.Hex("#e2b880")];

    /// <summary>The water a ground stands in, or the ground itself.</summary>
    public static ushort WaterUnder(ushort ground) => ground == Tiles.Landing ? Tiles.SpringWater : ground == Tiles.BogLanding ? Tiles.BogWater : ground == Tiles.SteppingStone ? Tiles.BrookWater : ground == Tiles.StarStone ? Tiles.StarRiver : ground is Tiles.GroveBridge or Tiles.GroveStep ? Tiles.GroveWater : ground;

    static bool IsLanding(World world, int tx, int ty) => Tiles.IsLanding(world.GetTile(TileLayer.Ground, tx, ty));

    static bool Stands(World world, int tx, int ty) => world.GetTile(TileLayer.Ground, tx, ty) is Tiles.Landing or Tiles.SteppingStone or Tiles.BogLanding or Tiles.StarStone;

    static bool IsStone(World world, int tx, int ty) => world.GetTile(TileLayer.Ground, tx, ty) is Tiles.SteppingStone or Tiles.StarStone;

    // A stone to step on (decision 0131): over its own tile of the brook, and a little of the next to the south.
    static uint StoneAt(World world, int tx, int ty, int x, int y)
    {
        if (y < 4 && IsStone(world, tx, ty - 1) && Stepping(tx, ty - 1).GetPixel(x, y + TS) is { A: > 0 } low) return Pack(low);
        return IsStone(world, tx, ty) && Stepping(tx, ty).GetPixel(x, y) is { A: > 0 } c ? Pack(c) : 0;
    }

    /// <summary>The picture of the stone on a tile, its foot four rows into the next: for whoever paints something over the water it stands in and not over the stone.</summary>
    public static PixelCanvas StoneOn(int tx, int ty) => Stepping(tx, ty);

    static readonly Lazy<PixelCanvas[]> steps = new(() => [.. ForestDrawings.Steps.Select(d => d.Colour())]);
    static PixelCanvas Stepping(int tx, int ty) => steps.Value[(tx + 2 * ty) & 3];

    /// <summary>What a landing shows at a pixel of the world: its boards, or its near edge; 0 where there is none of it.</summary>
    public static uint LandingAt(World world, int wx, int wy)
    {
        int tx = Num.FloorDiv(wx, TS), ty = Num.FloorDiv(wy, TS), x = wx - tx * TS, y = wy - ty * TS;
        if (!IsLanding(world, tx, ty))
        {
            if (StandsIn(world, wx, wy) is var stands and not 0) return stands;
            if (StoneAt(world, tx, ty, x, y) is var stone and not 0) return stone;
            if (y >= LandingThick || !IsLanding(world, tx, ty - 1)) return 0;
            return Pack(Planks[x % 16 < 3 ? 1 : y == 0 ? 2 : 1]);
        }
        int row = Num.FloorDiv(wy, 5), step = wy - row * 5;
        double tone = 3.6 + 1.5 * (Hash.Hash2(row, 3, 0x1A4D) - 0.5);
        if (step == 4) tone -= 1.9;
        else if (step == 0) tone += 0.7;
        if (step == 2 && Hash.Hash2(Num.FloorDiv(wx, 6) + row * 7, row, 0x1A4E) > 0.8) tone -= 0.8;
        if (step < 4 && Num.FloorMod(wx + Num.FloorMod(row, 3) * 11, 29) == 0) tone -= 1.4;
        bool west = !IsLanding(world, tx - 1, ty), east = !IsLanding(world, tx + 1, ty);
        if ((west && x == 0) || (east && x == TS - 1)) tone = 2.2;
        else if ((west && x == 1) || (east && x == TS - 2)) tone = Math.Max(tone, 4.6);
        if (Num.FloorMod(wy, 15) == 3 && ((west && x == 3) || (east && x == TS - 4))) tone = 1;
        return Pack(Planks[Math.Clamp((int)Math.Round(tone), 0, Planks.Length - 1)]);
    }

    /// <summary>True for a pixel of water in a landing's shade.</summary>
    public static bool LandingShades(World world, int wx, int wy) =>
        LandingAt(world, wx - LandingShadeX, wy - LandingShadeY) != 0 || LandingAt(world, wx - 3, wy - 3) != 0;

    static void Landings(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1)
    {
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
            {
                if (!Stands(world, tx, ty) && (!Stands(world, tx, ty - 1) || world.IsWall(tx, ty))) continue;
                Span<uint> pixels = into.Edit();
                for (int y = 0; y < TS; y++)
                    for (int x = 0; x < TS; x++)
                        if (LandingAt(world, tx * TS + x, ty * TS + y) is var p and not 0) pixels[((ty - originTy) * TS + y) * into.Width + (tx - originTx) * TS + x] = p;
            }
    }
}
