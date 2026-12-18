// Ground drawn as a tile repeated (decision 0088, the owner's word of 18 December 2026): grass is one tile laid again
// and again in a few designs with slight variance, which meet along the same edge pixels, and no two alike side by
// side; it still reads its neighbours, so grass under the sky runs on from grass with no line, and grass meeting
// another ground blends into it by its edge of blades. TileLook.cs and TerrainPainter.Ground.cs (GroundColour) hold it.

using Engine;
using Engine.Graphics;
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
            // Slight variance: some pixels moved, never most.
            Check.That(differ is > 0 and < TS * TS / 4, $"Design {d} differs a little from the first ({differ} pixels of {TS * TS}).");
        }
        // The first design wraps: a tuft cut by its right edge goes on at its left, so laid side by side it has no seam.
        int wraps = 0;
        for (int y = 0; y < TS; y++)
            if (designs[0][y * TS] != 1 && designs[0][y * TS + TS - 1] != 1) wraps++;
        Check.That(wraps > 0, "Something crosses the tile's edge, so the tile runs on into the next.");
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
                Check.Equal(tile.At(x, y), grass.Pixels[y * grass.Width + x], $"A pixel of a field of grass is its tile's ({x}, {y}).");
                if (grass.Pixels[y * grass.Width + x] != mixed.Pixels[y * mixed.Width + x]) seam++;
            }
        Check.Equal(0, seam, "Grass under the sky beside grass is the same tile, with no line between.");
        // Along the tiles' edges the pixels are the same from tile to tile: a ground of tiles, as the owner wants.
        int same = 0, all = 0;
        for (int y = TS; y < grass.Height - TS; y++)
            for (int x = TS; x + 2 * TS < grass.Width; x++)
                if ((x & (TS - 1)) < 2 || (y & (TS - 1)) < 2)
                {
                    all++;
                    if (grass.Pixels[y * grass.Width + x] == grass.Pixels[y * grass.Width + x + TS]) same++;
                }
        Check.Equal(all, same, "Along its edges every tile of grass is the same.");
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
        // The far bank of the tile (5, 1): its stones in the rows under the lip, a dark gap between each.
        int stones = 0, gaps = 0;
        for (int lx = 0; lx < TS; lx++)
        {
            uint top = Pixel(5 * TS + lx, TS + 3);
            if (top == sunk.Stone[3].Packed) stones++;
            if (top == sunk.Stone[0].Packed) gaps++;
        }
        Check.That(stones > TS / 2 && gaps >= 2, $"Along the far bank a row of stones shows, with gaps between ({stones} lit, {gaps} gaps).");
        Check.Equal(sunk.Foam.Packed == Pixel(5 * TS + 3, TS + 8) || sunk.Reflection.Packed == Pixel(5 * TS + 3, TS + 8), true, "Under the face a pale line, broken here and there, meets the water.");
        // The water's middle is its body: no face, no bank, no side.
        GroundLook pool = TerrainLooks.Ground(Tiles.PoolWater);
        Check.Equal(pool.Tones[1].Packed, Pixel(6 * TS + 8, 3 * TS + 8), "The water's middle is its body's tone.");
        // A west bank's side: the tile (2, 3) has grass west of it.
        Check.Equal(sunk.Stone[2].Packed, Pixel(2 * TS, 3 * TS + 8), "Along a west bank a side of stone shows.");
        // The near bank's lip lies over the water's foot: the tile (5, 5) has grass south of it.
        TileLook grass = TerrainLooks.Ground(Tiles.SkyGrass).Tile!;
        Check.Equal(grass.At(5 * TS + 8, 6 * TS - 1), Pixel(5 * TS + 8, 6 * TS - 1), "At the near bank the grass's lip lies over the water.");
    }
}
