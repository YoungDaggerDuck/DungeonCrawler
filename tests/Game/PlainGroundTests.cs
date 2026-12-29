// The caves' plain grounds (decision 0174, Art/Terrain/PlainLook.cs, TerrainPainter.Plain.cs): that they are as they are said to be, and pictures of each alone and of every two side by side, to be looked at beside the owner's choice
// (build/shots/grounds/; tools/mockups/grounds.py draws the mock-ups).

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Tests.Game;

public static class PlainGroundTests
{
    const int TS = World.TS;

    static readonly ushort[] grounds = [Tiles.EarthGround, Tiles.Loam, Tiles.StoneGround, Tiles.Ash, Tiles.RimstoneGround];

    // A world of open ground, what each tile is given by its place.
    static World Laid(int wide, int high, Func<int, int, ushort> what)
    {
        var world = new World(3);
        for (int cy = -1; cy <= high / Chunk.Size + 1; cy++)
            for (int cx = -1; cx <= wide / Chunk.Size + 1; cx++) world.AddChunk(new Chunk(cx, cy));
        for (int y = -4; y < high + 4; y++)
            for (int x = -4; x < wide + 4; x++) world.SetTile(TileLayer.Ground, x, y, what(x, y));
        return world;
    }

    static PixelCanvas Painted(World world, int wide, int high)
    {
        var into = new PixelCanvas(wide * TS, high * TS);
        TerrainPainter.PaintGround(world, into, 0, 0, 0, 0, wide - 1, high - 1);
        return into;
    }

    [Test]
    public static void EachOfThemAloneAndEveryTwoSideBySide()
    {
        const int wide = 28, high = 9;
        foreach (ushort ground in grounds) Repo.SaveShot($"grounds/{Tiles.Of(ground).Name}.png", Pixels.Enlarged(Painted(Laid(wide, high, (_, _) => ground), wide, high), 3));
        // Lobes and lone tiles of the one in the other.
        for (int i = 0; i < grounds.Length; i++)
        {
            ushort one = grounds[i], other = grounds[(i + 1) % grounds.Length], third = grounds[(i + 3) % grounds.Length];
            World mixed = Laid(wide, high, (x, y) => Noise.VNoise(x / 4.0, y / 4.0, 70 + i) + 0.25 * Noise.VNoise(x / 1.5, y / 1.5, 90 + i) is var n && n > 0.72 ? one : n < 0.40 ? third : other);
            Repo.SaveShot($"grounds/meet-{i + 1}.png", Pixels.Enlarged(Painted(mixed, wide, high), 3));
        }
    }

    // Which ground a pixel is of, by its colour; the greens of moss are loam's.
    static ushort Told(Dictionary<uint, ushort> by, uint pixel) => by.GetValueOrDefault(pixel, Tiles.None);

    static Dictionary<uint, ushort> ByColour()
    {
        var by = new Dictionary<uint, ushort>();
        foreach (ushort ground in grounds)
            foreach (uint colour in TerrainLooks.Ground(ground).Plain!.Colours)
                Check.That(by.TryAdd(colour, ground), $"No two of the plain grounds share a colour ({Rgba.Unpack(colour)}, of {Tiles.Of(ground).Name}).");
        foreach (Rgba green in Palette.SoftMoss) by.TryAdd(green.Packed, Tiles.Loam);
        return by;
    }

    [Test]
    public static void TheirEdgesAreCurvedAndKeepCloseToTheTiles()
    {
        Dictionary<uint, ushort> by = ByColour();
        const int wide = 40, high = 40;
        World world = Laid(wide, high, (x, y) => Noise.VNoise(x / 3.0, y / 3.0, 7) is var n && n > 0.66 ? grounds[Hash.Below(x >> 3, y >> 3, 3, 5)] : n < 0.4 ? Tiles.Loam : Tiles.Ash);
        PixelCanvas picture = Painted(world, wide, high);
        ushort At(int x, int y) => world.GetTile(TileLayer.Ground, Num.FloorDiv(x, TS), Num.FloorDiv(y, TS));
        int over = 0, told = 0, edges = 0, off = 0;
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                ushort ground = Told(by, picture.GetPacked(x, y));
                if (ground == Tiles.None) continue; // a small thing that lies on it, or the shade of moss
                told++;
                if (ground == At(x, y)) continue;
                over++;
                // Whatever is not of its own tile's ground is of a tile's no more than eight pixels off.
                bool near = false;
                for (int oy = -8; oy <= 8 && !near; oy += 4)
                    for (int ox = -8; ox <= 8 && !near; ox += 4) near = At(x + ox, y + oy) == ground;
                Check.That(near, $"The {Tiles.Of(ground).Name} at ({x}, {y}) is of a tile no more than half a tile off.");
            }
        // The middle of every tile is its own; and along the edges between tiles of two grounds the line lies now on the one side and now on the other.
        for (int ty = 0; ty < high; ty++)
            for (int tx = 0; tx < wide; tx++)
            {
                ushort own = world.GetTile(TileLayer.Ground, tx, ty), middle = Told(by, picture.GetPacked(tx * TS + 8, ty * TS + 8));
                Check.That(middle == own || middle == Tiles.None, $"The middle of the tile at ({tx}, {ty}) is of its own ground.");
                if (tx == wide - 1 || world.GetTile(TileLayer.Ground, tx + 1, ty) is var beside && beside == own) continue;
                edges += TS;
                for (int ly = 0; ly < TS; ly++)
                {
                    ushort last = Told(by, picture.GetPacked(tx * TS + 15, ty * TS + ly)), first = Told(by, picture.GetPacked(tx * TS + 16, ty * TS + ly));
                    if (last == beside || first == own) off++;
                }
            }
        Console.WriteLine($"    {100.0 * over / told:0.0} % of the pixels are of the ground of a tile beside their own; along {100.0 * off / edges:0} % of the edges the line is off them");
        Check.That(off > edges / 2, "Along most of an edge the line is not on the tiles' own.");
    }

    [Test]
    public static void PatchesLieInThemAndNoneIsATileBroad()
    {
        // Told by the colours alone: the darker and the paler of stone, and of earth its clay, each somewhere in a broad field, none everywhere.
        const int size = 48;
        foreach (ushort ground in grounds)
        {
            PlainLook look = TerrainLooks.Ground(ground).Plain!;
            PixelCanvas picture = Painted(Laid(size, size, (_, _) => ground), size, size);
            int[] of = new int[3];
            var ramps = new[] { look.Ramp[2].Packed, look.Darker[2].Packed, look.Paler[2].Packed };
            foreach (uint pixel in picture.Pixels)
                for (int i = 0; i < 3; i++)
                    if (pixel == ramps[i]) of[i]++;
            double all = of.Sum();
            Console.WriteLine($"    {Tiles.Of(ground).Name}: a shade darker {100 * of[1] / all:0} %, a shade paler {100 * of[2] / all:0} %");
            Check.That(of[1] / all is > 0.03 and < 0.35 && of[2] / all is > 0.02 and < 0.25, $"Some of the {Tiles.Of(ground).Name} is a shade darker and some a shade paler, most is neither.");
        }
    }

    /// <summary>What a chunk of each costs to paint, printed to be read (a machine's time is never a test).</summary>
    [Test]
    public static void MossGoesOnWhereTwoGroundsWithMossInThemMeet()
    {
        // Loam to the west, the lagoon's black sand to the east. A patch is told by its place alone, so where one lies over both it is as green as it is in loam alone; the tiles where they meet were once left bare, cut along the tiles' edge.
        const int wide = 8, high = 160, seam = 4;
        PixelCanvas both = Painted(Laid(wide, high, (x, _) => x < seam ? Tiles.Loam : Tiles.BlackSand), wide, high), loam = Painted(Laid(wide, high, (_, _) => Tiles.Loam), wide, high);
        HashSet<uint> moss = [.. Palette.SoftMoss.Select(tone => tone.Packed)];
        double Green(PixelCanvas painted, int tx, int ty)
        {
            int green = 0;
            for (int y = 0; y < TS; y++)
                for (int x = 0; x < TS; x++)
                    if (moss.Contains(painted.GetPacked(tx * TS + x, ty * TS + y))) green++;
            return green / (double)(TS * TS);
        }
        int over = 0;
        for (int ty = 0; ty < high; ty++)
            for (int tx = seam - 1; tx <= seam; tx++)
            {
                double alone = Green(loam, tx, ty), here = Green(both, tx, ty);
                if (alone > 0.7) over++;
                Check.That(here > alone - 0.08, $"At ({tx}, {ty}), where loam and black sand meet, there is as much moss as there would be in loam alone: {here:P0} of the tile, and not {alone:P0}.");
            }
        Check.That(over >= 6, $"Patches lie over the line ({over} tiles beside it are green).");
        Repo.SaveShot("grounds/moss-over-the-line.png", Pixels.Enlarged(both, 3));
    }

    [Test]
    public static void WhatTheyCost()
    {
        const int size = Chunk.Size;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        TerrainLooks.MakeReady();
        Console.WriteLine($"    the sheets: {clock.Elapsed.TotalMilliseconds:0} ms");
        foreach (ushort ground in grounds.Append(Tiles.None))
        {
            World world = Laid(size, size, (x, y) => ground != Tiles.None ? ground : grounds[Hash.Below(x >> 1, y >> 1, 5, grounds.Length)]);
            Painted(world, size, size);
            clock.Restart();
            for (int i = 0; i < 3; i++) Painted(world, size, size);
            Console.WriteLine($"    a chunk of {(ground == Tiles.None ? "all of them in twos" : Tiles.Of(ground).Name)}: {clock.Elapsed.TotalMilliseconds / 3:0.0} ms");
        }
    }
}
