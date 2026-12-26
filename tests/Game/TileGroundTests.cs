// Ground drawn as a tile repeated (decision 0088, the owner's word of 18 December 2026): grass is one tile laid again
// and again in a few designs with slight variance, which meet along the same edge pixels, and no two alike side by
// side; it still reads its neighbours, so grass under the sky runs on from grass with no line, and grass meeting
// another ground blends into it by its edge of blades. TileLook.cs and TerrainPainter.Ground.cs (GroundColour) hold it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Engine.Testing;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class TileGroundTests
{
    const int TS = World.TS;

    static PixelCanvas Painted(params string[] rows)
    {
        World world = new TextMap(rows).ToWorld();
        var ground = new PixelCanvas(rows[0].Length * TS, rows.Length * TS);
        TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, rows[0].Length - 1, rows.Length - 1);
        return ground;
    }

    [Test]
    public static void GrassIsATileInAFewDesignsThatMeetAlongTheSameEdge()
    {
        TileLook tile = TerrainLooks.Ground(Tiles.Grass).Tile!;
        Check.That(tile != null && TerrainLooks.Ground(Tiles.SkyGrass).Tile == tile, "Grass and grass under the sky are the one tile.");
        byte[][] designs = tile!.Indices;
        Check.That(designs.Length >= 2 && designs.Length % 2 == 0, $"There are an even number of designs ({designs.Length}).");
        for (int d = 1; d < designs.Length; d++)
        {
            int differ = 0;
            for (int i = 0; i < TS * TS; i++)
            {
                int x = i % TS, y = i / TS;
                bool edge = x < 2 || y < 2 || x >= TS - 2 || y >= TS - 2;
                if (designs[d][i] != designs[0][i])
                {
                    differ++;
                    Check.That(!edge, $"Design {d} is the first along its edge, so it meets any other with no seam ({x}, {y}).");
                }
            }
            // Inside its margin each design is strewn afresh, so the same tile laid again does not read as copied.
            Check.That(differ > 0, $"Design {d} differs from the first inside its margin ({differ} pixels of {TS * TS}).");
        }
        // The first design wraps: what is cut by its right edge goes on at its left, so laid side by side it has no seam.
        // (Any style: every design is strewn round the tile, so whatever lies across an edge lies across it whole.)
    }

    [Test]
    public static void NoTwoTilesSideBySideHaveTheSameDesign()
    {
        TileLook tile = TerrainLooks.Ground(Tiles.Grass).Tile!;
        var used = new HashSet<int>();
        for (int ty = -20; ty < 20; ty++)
            for (int tx = -20; tx < 20; tx++)
            {
                int d = tile.DesignAt(tx, ty);
                used.Add(d);
                Check.That(d != tile.DesignAt(tx + 1, ty) && d != tile.DesignAt(tx, ty + 1), $"The tile ({tx}, {ty}) is not the design of the tile east or south of it.");
            }
        Check.Equal(tile.Designs, used.Count, "Every design is laid somewhere.");
    }

    [Test]
    public static void GrassIsTheTileRepeatedAndRunsOnUnderTheSky()
    {
        // A field of grass, every pixel the tile's; and grass beside grass under the sky, with no line between.
        // (The map's outermost ring of tiles meets the unknown past the map, so only the tiles inside it are read.)
        PixelCanvas grass = Painted([.. Enumerable.Repeat(new string('"', 8), 6)]);
        PixelCanvas mixed = Painted("\"\"\"\"^^^^", "\"\"\"\"^^^^", "\"\"\"\"^^^^", "^^^^\"\"\"\"", "^^^^\"\"\"\"", "^^^^\"\"\"\"");
        TileLook tile = TerrainLooks.Ground(Tiles.Grass).Tile!;
        int seam = 0;
        for (int y = TS; y < grass.Height - TS; y++)
            for (int x = TS; x < grass.Width - TS; x++)
            {
                // (A tile holding one of the grass's rare details, decision 0096, is the tile with the detail over it.)
                if (tile.DetailAt(x / TS, y / TS) < 0)
                    Check.Equal(tile.At(x, y), grass.Pixels[y * grass.Width + x], $"A pixel of a field of grass is its tile's ({x}, {y}).");
                if (grass.Pixels[y * grass.Width + x] != mixed.Pixels[y * mixed.Width + x]) seam++;
            }
        Check.Equal(0, seam, "Grass under the sky beside grass is the same tile, with no line between.");

    }

    [Test]
    public static void GrassStillBlendsIntoTheGroundBesideIt()
    {
        // Grass beside loam: past the tiles' line, blades of grass reach over the loam here and there, so the edge is no
        // straight line (the neighbours are read, as before).
        PixelCanvas painted = Painted("\"\"\"\"\"\"", "\"\"\"\"\"\"", "jjjjjj", "jjjjjj");
        GroundLook grass = TerrainLooks.Ground(Tiles.Grass);
        var tones = new HashSet<uint>(grass.Tile!.Ramp.Select(c => c.Packed)) { grass.Edge.Packed, grass.Tones[^1].Packed };
        int reach = 0, most = 0;
        for (int x = 0; x < painted.Width; x++)
        {
            int down = 0;
            while (down < TS && tones.Contains(painted.Pixels[(2 * TS + down) * painted.Width + x])) down++;
            if (down > 0) reach++;
            most = Math.Max(most, down);
        }
        Check.That(reach > painted.Width / 4 && most is >= 2 and <= 6, $"Blades of grass reach over the loam beside it, a few pixels at most ({reach} columns, {most} deep).");
    }

    [Test]
    public static void APoolIsAHoleInTheGround()
    {
        // The meadow's pool sunk into grass (decision 0088): along its far bank a face of stones over earth going down to
        // a pale line at the water, a thin side along its west and east banks, and the near bank's lip over its foot.
        string[] rows =
        [
            "^^^^^^^^^^^^",
            "^^^^&&&&^^^^",
            "^^&&&&&&&&^^",
            "^^&&&&&&&&&^",
            "^^^&&&&&&&&^",
            "^^^^^&&&&^^^",
            "^^^^^^^^^^^^",
        ];
        PixelCanvas painted = Painted(rows);
        Repo.SaveShot("tiles/pool.png", Pixels.Enlarged(painted, 4));
        SunkenLook sunk = TerrainLooks.Ground(Tiles.PoolWater).Water!.Sunken!;
        uint Pixel(int x, int y) => painted.Pixels[y * painted.Width + x];
        Rgba At(int x, int y) => Rgba.Unpack(Pixel(x, y));
        var cobbles = sunk.Cobble.Select(c => c.Packed).ToHashSet();
        static bool Earthy(Rgba c) => c.R > c.B + 25 && c.R >= c.G;
        // The far bank of the tiles (4..7, 1): a short face of cobbles, then a pale line where it meets the water (decision 0089).
        for (int x = 4 * TS + 4; x < 8 * TS - 4; x += 3)
        {
            // (a cobble, or one in the shade the lip casts on it, decision 0098)
            Check.That(Enumerable.Range(TS, 12).Any(y => cobbles.Contains(Pixel(x, y)) || Earthy(At(x, y))), $"Along the far bank a face of cobbles shows (column {x}).");
            Check.That(Enumerable.Range(TS + 5, 6).Any(y => Pixel(x, y) == sunk.Line[0].Packed || Pixel(x, y) == sunk.Line[1].Packed), $"Under the face a line meets the water (column {x}).");
        }
        // The shore wanders: where the face begins is not one row all along the bank.
        var tops = new HashSet<int>();
        for (int x = 4 * TS + 4; x < 8 * TS - 4; x++) tops.Add(Enumerable.Range(TS, TS).First(y => cobbles.Contains(Pixel(x, y)) || Earthy(At(x, y))));
        Check.That(tops.Count >= 3, $"The far bank's edge wanders over a few rows, never a tile's straight edge ({tops.Count} rows).");
        // The water's middle is blue, its floor seen faintly in it; by a west bank the cobbles under the water make it warmer.
        Rgba middle = At(6 * TS + 8, 3 * TS + 8);
        Check.That(middle.B > middle.R + 40 && middle.B > middle.G, $"The water's middle is blue ({middle}).");
        int Warmth(Rgba c) => c.R - c.B;
        Check.That(Enumerable.Range(2 * TS + 4, 4).Max(x => Warmth(At(x, 3 * TS + 8))) > Warmth(At(2 * TS + 14, 3 * TS + 8)), "By a west bank the cobbles under the water show.");
        // The owner's lip (decision 0098): above the far bank the grass lightens into tufts of the lip's tones; at the near
        // bank no dark line, the grass's own to the water (the tile (5, 5) has grass south of it).
        var lip = sunk.Lip.Select(c => c.Packed).ToHashSet();
        Check.That(Enumerable.Range(4 * TS, 4 * TS).Count(x => Enumerable.Range(TS - 5, 9).Any(y => lip.Contains(Pixel(x, y)))) > TS, "Over the far bank the grass ends in tufts of the lip.");
        Check.That(Enumerable.Range(6 * TS - 6, 8).All(y => { Rgba c = At(5 * TS + 8, y); return !(c.G < 70 && c.G > c.B && c.G > c.R); }), "At the near bank no deep green line.");
        Check.That(Enumerable.Range(TS, 9).Any(y => Pixel(5 * TS + 8, y) == sunk.Under[1].Packed) || Enumerable.Range(4 * TS, 4 * TS).Any(x => Enumerable.Range(TS, 9).Any(y => Pixel(x, y) == sunk.Under[1].Packed)), "Under a tuft over the far bank, its underside.");
        // The same pool elsewhere is drawn otherwise: its shore and its stones follow their place.
        PixelCanvas elsewhere = Painted([.. rows.Select(r => new string('^', 9) + r)]);
        int differ = 0;
        for (int y = 0; y < painted.Height; y++)
            for (int x = 0; x < painted.Width; x++)
                if (Pixel(x, y) != elsewhere.Pixels[y * elsewhere.Width + x + 9 * TS]) differ++;
        Check.That(differ > painted.Width * painted.Height / 10, $"The same pool nine tiles east looks otherwise ({differ} pixels differ).");
    }

    [Test]
    public static void GrassIsPaintedInTheStyleChosen()
    {
        // The owner chooses how grass is painted (decision 0088, Look.GrassStyle): a stretch of it, with a patch of clay, a
        // path of loam and a pool, saved by the style's name; tools/grass-styles.sh paints it in every style in turn.
        string[] rows =
        [
            "\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"",
            "\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"",
            "\"\"\"..\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"",
            "\"\"....\"\"\"\"&&&&\"\"\"\"\"\"",
            "\"\"\"...\"\"\"&&&&&&\"\"\"\"\"",
            "\"\"\"\"\"\"\"\"\"&&&&&&&\"\"\"\"",
            "\"\"\"\"\"\"\"\"\"\"&&&&&\"\"\"\"\"",
            "\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"",
            "jjjjjjj\"\"\"\"\"\"\"\"\"\"\"\"\"",
            "\"\"\"\"jjjjjjjjj\"\"\"\"\"\"\"",
            "\"\"\"\"\"\"\"\"\"\"\"jjjjjjjjj",
            "\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"",
        ];
        TileLook tile = TerrainLooks.Ground(Tiles.Grass).Tile!;
        Check.Equal(Look.GrassStyle, tile.Style, "Grass is painted in the style chosen.");
        PixelCanvas painted = Painted(rows);
        Repo.SaveShot($"tiles/grass-{tile.Style.ToString().ToLowerInvariant()}.png", Pixels.Enlarged(painted, 3));
    }
}
