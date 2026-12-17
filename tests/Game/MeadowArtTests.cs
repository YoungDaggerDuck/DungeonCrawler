// The meadow as the owner drew it (milestone 17, docs/work/m17-meadow-art/plan.md): its grass, clover in drifts with
// blotches, flecks of tiny bloom and bare earth showing through, ending in blades where it meets lower ground
// (decision 0079); and what stands in it, as each thing is painted. The lab's sheets (build/artlab/owner.png and
// meadow.png) are where the look is judged; these hold the rules the look is built on.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class MeadowArtTests
{
    const int TS = World.TS;

    static PixelCanvas Painted(params string[] rows) => PaintedAt(0, 0, rows);

    // A map painted with its corner at a tile of the world: the grass's fields are of the place, so another place is another stretch.
    static PixelCanvas PaintedAt(int tx, int ty, params string[] rows)
    {
        World world = new TextMap(rows).ToWorld(tx, ty);
        var ground = new PixelCanvas(rows[0].Length * TS, rows.Length * TS);
        TerrainPainter.PaintGround(world, ground, tx, ty, tx, ty, tx + rows[0].Length - 1, ty + rows.Length - 1);
        return ground;
    }

    static ulong HashOf(PixelCanvas picture, ulong h = 14695981039346656037UL)
    {
        foreach (uint pixel in picture.Pixels) h = (h ^ pixel) * 1099511628211UL;
        return h;
    }

    [Test]
    public static void OtherGroundsAreAsTheyWere()
    {
        // Grass gained clover, blotches, flecks, bare earth and an edge of blades, each a field of the ground's look that
        // is off unless a look says otherwise. So every ground that is not grass is painted, pixel for pixel, as it was
        // before the step: a stretch of each alone, and a map where they meet each other, pits and walls. The hash was
        // taken from the painter as milestone 16 left it.
        ulong h = 14695981039346656037UL;
        foreach (char letter in ".,;jh_-~=")
            h = HashOf(Painted([.. Enumerable.Repeat(new string(letter, 16), 16)]), h);
        h = HashOf(Painted(
            "eeeeeeeeeeeeeeeeeeeeeeee",
            "e......,,,,,,jjjjjjhhhhe",
            "e..e...,,,,,,jjjjjjhhhhe",
            "e......,,  ,,jj~~jjhhhhe",
            "e.##...,,  ,,j~~~~jhh;;e",
            "e.##...____---~~~jjh;;;e",
            "e......__====--jjjjh;;;e",
            "e.,,,..__====__jjjhhh;;e",
            "e.,,,....#__....k..b...e",
            "e.....t..#.,,,.t.......e",
            "eeeeeeeeeeeeeeeeeeeeeeee"), h);
        Console.WriteLine($"    the grounds that are not grass hash to {h:x16}");
        Check.Equal(0x18ed10198a0b0fb4UL, h, "Clay, slate, rimstone, loam, ash, silt and both waters are painted as they were before grass changed.");
    }

    // Tones of the grounds grass is told from in these tests.
    static HashSet<uint> TonesOf(ushort ground)
    {
        GroundLook look = TerrainLooks.Ground(ground);
        var tones = new HashSet<uint> { look.Edge.Packed, look.Shadow.Packed, look.DeepShadow.Packed };
        foreach (Rgba tone in look.Tones) tones.Add(tone.Packed);
        foreach (Decal decal in look.Decals)
            foreach (uint pixel in decal.Pixels)
                if (pixel != 0) tones.Add(pixel);
        return tones;
    }

    [Test]
    public static void CloverGrowsInDrifts()
    {
        // Over 64 by 64 tiles of grass under the sky, block by block of four tiles: clover is thick in some and all but
        // absent in others, as the owner's first picture has it in drifts with plain grass between. An even carpet, as
        // with no threshold on the drift, has no block under 2 per cent.
        const int tiles = 64, block = 4 * TS;
        double least = 100, most = 0, all = 0;
        for (int by = 0; by < tiles * TS / block; by++)
            for (int bx = 0; bx < tiles * TS / block; bx++)
            {
                int clover = 0;
                for (int y = 0; y < block; y++)
                    for (int x = 0; x < block; x++)
                        if (TerrainPainter.GrassAt(Tiles.SkyGrass, bx * block + x, by * block + y).Part == TerrainPainter.GrassPart.Clover) clover++;
                double share = 100.0 * clover / (block * block);
                (least, most, all) = (Math.Min(least, share), Math.Max(most, share), all + share);
            }
        all /= (tiles * TS / block) * (tiles * TS / block);
        Console.WriteLine($"    clover is {least:F1} % to {most:F1} % of a block of four tiles, {all:F1} % of all");
        Check.That(least < 2, $"Somewhere there is plain grass with all but no clover ({least:F1} % of a block of four tiles).");
        Check.That(most > 12, $"Somewhere clover grows thick ({most:F1} % of a block).");
        Check.That(all is > 3 and < 25, $"Clover is a part of the grass, neither a rarity nor a carpet ({all:F1} % of it).");
        Check.Equal(TerrainPainter.GrassPart.Plain, TerrainPainter.GrassAt(Tiles.EarthGround, 40, 40).Part, "No other ground has any.");
    }

    [Test]
    public static void EarthShowsThroughAtTheEdge()
    {
        // Bare earth shows through grass in whole patches: a few per cent of the grass where the day does not reach (a
        // place's fringe), and next to none under the sky. Never where clover has grown thick. With the two grasses
        // alike in this, one of the two shares is out of its span.
        CloverLook clover = TerrainLooks.Ground(Tiles.Grass).Clover!;
        double Share(ushort ground)
        {
            int earth = 0;
            const int side = 96 * TS;
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                {
                    if (TerrainPainter.GrassAt(ground, x - 300, y + 700).Part != TerrainPainter.GrassPart.Earth) continue;
                    earth++;
                    int thick = TerrainPainter.CloverOverEarthAt(ground, x - 300, y + 700);
                    if (thick >= clover.Thick + clover.Covers) Check.Fail($"Earth shows at ({x}, {y}), a patch whose middle lies where clover has grown thick ({thick}).");
                }
            return 100.0 * earth / (side * side);
        }
        double fringe = Share(Tiles.Grass), sky = Share(Tiles.SkyGrass);
        Console.WriteLine($"    bare earth is {fringe:F2} % of grass and {sky:F2} % of grass under the sky");
        Check.That(fringe is >= 2 and <= 8, $"Earth is 2 to 8 per cent of the grass of a fringe ({fringe:F2} %).");
        Check.That(sky < 2 && sky > 0.1, $"Earth is under 2 per cent of grass under the sky, and not none ({sky:F2} %).");

        // A patch is whole: no speck of earth stands alone, each pixel of it has earth beside it.
        PixelCanvas field = Painted([.. Enumerable.Repeat(new string('"', 40), 40)]);
        GroundLook look = TerrainLooks.Ground(Tiles.Grass);
        var earthTones = new HashSet<uint>(look.BareTones.Select(t => t.Packed)) { look.BareEdge.Packed };
        int pixels = 0, alone = 0;
        for (int y = 2 * TS; y < 38 * TS; y++)
            for (int x = 2 * TS; x < 38 * TS; x++)
            {
                if (!earthTones.Contains(field.GetPacked(x, y))) continue;
                pixels++;
                int beside = 0;
                foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    if (earthTones.Contains(field.GetPacked(x + dx, y + dy))) beside++;
                if (beside == 0) alone++;
            }
        Check.That(pixels > 2000 && alone * 200 < pixels, $"Earth lies in patches, not in specks: of {pixels} pixels of it, {alone} stand alone.");
    }

    [Test]
    public static void GrassEndsInBlades()
    {
        // A straight edge of grass over loam, 200 pixels of it: the line where the grass ends steps up and down in blades,
        // clumps two pixels wide, never running level for long. With no fringe it is a smooth bulge that runs level.
        string[] rows = [.. Enumerable.Repeat(new string('"', 16), 4), .. Enumerable.Repeat(new string('j', 16), 4)];
        PixelCanvas ground = Painted(rows);
        HashSet<uint> loam = TonesOf(Tiles.Loam);
        var edge = new List<int>();
        for (int x = 2 * TS; x < 2 * TS + 200; x++)
        {
            int y = 3 * TS;
            while (y < 6 * TS && !loam.Contains(ground.GetPacked(x, y))) y++;
            edge.Add(y);
        }
        int steps = 0, run = 1, longest = 1;
        for (int i = 1; i < edge.Count; i++)
        {
            if (edge[i] != edge[i - 1]) (steps, run) = (steps + 1, 1);
            else longest = Math.Max(longest, ++run);
        }
        Console.WriteLine($"    the grass's edge over loam steps {steps} times in 200 pixels, its longest level run {longest}; it lies {edge.Min() - 4 * TS} to {edge.Max() - 4 * TS} pixels past the tiles' line");
        Check.That(steps >= 40, $"The edge of grass over a lower ground steps at least 40 times in 200 pixels ({steps}).");
        Check.That(longest <= 8, $"And never runs level for more than 8 pixels ({longest}).");
        Check.That(edge.Min() >= 4 * TS && edge.Max() <= 4 * TS + 7, "The blades reach into the lower ground's tile, by no more than the bulge and three pixels of blade.");

        // The grass's last pixel over ground south of it is its shaded underside, and the loam just past it lies in the
        // blades' shade; over ground north of it, a lit tip, and no shade on the loam.
        GroundLook grass = TerrainLooks.Ground(Tiles.Grass), below = TerrainLooks.Ground(Tiles.Loam);
        int shaded = 0, undersides = 0;
        for (int i = 0; i < edge.Count; i++)
        {
            int x = 2 * TS + i;
            if (ground.GetPacked(x, edge[i] - 1) == grass.Edge.Packed) undersides++;
            if (ground.GetPacked(x, edge[i]) == below.Shadow.Packed) shaded++;
        }
        Check.That(undersides > 150 && shaded > 150, $"Blades that hang over ground south of them end in their shaded underside ({undersides} of 200), and shade the ground a pixel ({shaded}).");
        PixelCanvas other = Painted([.. Enumerable.Repeat(new string('j', 16), 4), .. Enumerable.Repeat(new string('"', 16), 4)]);
        int tips = 0, unshaded = 0;
        for (int x = 2 * TS; x < 2 * TS + 200; x++)
        {
            int y = 5 * TS;
            while (y > 2 * TS && !loam.Contains(other.GetPacked(x, y))) y--;
            if (other.GetPacked(x, y + 1) == grass.Tones[^1].Packed) tips++;
            if (other.GetPacked(x, y) != below.Shadow.Packed) unshaded++;
        }
        Check.That(tips > 150 && unshaded > 190, $"Blades over ground north of them end in a lit tip ({tips} of 200) and throw no shade on it ({unshaded}).");

        // No other ground's edge is toothed: clay over a pit and slate over clay are as they were (OtherGroundsAreAsTheyWere).
        Check.That(!TerrainLooks.Ground(Tiles.EarthGround).Fringe && !TerrainLooks.Ground(Tiles.Loam).Fringe && TerrainLooks.Ground(Tiles.SkyGrass).Fringe, "Only grass ends in blades.");
    }

    [Test]
    public static void GrassAndGrassUnderTheSkyRunIntoEachOther()
    {
        // The two differ only in how much bare earth shows, and a patch of earth is its middle's to say: so one lying
        // across the line between the two is whole, not cut along it. Every column of pixels across the line,
        // over 60 tiles of it: the pixel just north of the line and the one just south are both earth or both not, but for
        // the few where a patch's own edge happens to cross there.
        string[] rows = [.. Enumerable.Repeat(new string('"', 64), 6), .. Enumerable.Repeat(new string('^', 64), 6)];
        GroundLook look = TerrainLooks.Ground(Tiles.Grass);
        var earth = new HashSet<uint>(look.BareTones.Select(t => t.Packed)) { look.BareEdge.Packed };
        int across = 0, cut = 0, lines = 12;
        for (int line = 0; line < lines; line++)
        {
            PixelCanvas ground = PaintedAt(line * 80, line * 37, rows);
            for (int x = 2 * TS; x < 62 * TS; x++)
            {
                bool north = earth.Contains(ground.GetPacked(x, 6 * TS - 1)), south = earth.Contains(ground.GetPacked(x, 6 * TS));
                if (north || south) across++;
                if (north != south) cut++;
            }
        }
        Console.WriteLine($"    earth lies on {across} of {lines * 960} pixels of the line between grass and grass under the sky; on {cut} it is on one side only");
        Check.That(across > 20, $"Some earth lies across the line ({across} pixels of it).");
        Check.That(cut * 4 < across, $"Earth is not cut along the line where the two grasses meet ({cut} of {across} pixels have it on one side only).");
    }

    [Test]
    public static void TheGrassSheet()
    {
        // To look at: grass under the sky, the grass of a fringe with its earth, and grass meeting loam, silt, water,
        // clay and a pit, as painted and under the mean day, at the game's size and enlarged.
        string[] rows =
        [
            "^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^",
            "^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^",
            "^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^",
            "^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^",
            "^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^",
            "^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^",
            "^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^",
            "\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"",
            "\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"",
            "\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"",
            "\"\"\"\"jjjj\"\"\"___\"\"\"\"~~~~\"\"\"...\"\"\"",
            "\"\"\"jjjjjj\"\"____\"\"\"~~~~~~\"\"....\"\"\"",
            "\"\"\"jjjjjj\"\"____\"\"\"~~~~~~\"\".. .\"\"\"",
            "\"\"\"\"jjjj\"\"\"\"__\"\"\"\"\"~~~~\"\"\"\"..\"\"\"\"",
            "\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"",
            "jjjjjjjjjjjjjjjjjjjjjjjjjjjjjj",
            "jjjjjjjjjjjjjjjjjjjjjjjjjjjjjj",
        ];
        PixelCanvas ground = Painted(rows);
        var lit = new PixelCanvas(ground.Width, ground.Height);
        Rgba day = global::Game.Rendering.Daylight.Sun.Scaled(238, 238, 238);
        for (int y = 0; y < ground.Height; y++)
            for (int x = 0; x < ground.Width; x++)
            {
                Rgba c = ground.GetPixel(x, y);
                lit.SetPixel(x, y, new Rgba((byte)Rgba.Mul255(c.R, day.R), (byte)Rgba.Mul255(c.G, day.G), (byte)Rgba.Mul255(c.B, day.B)));
            }
        Repo.SaveShot("meadow/grass.png", Pixels.Column(8, Pixels.Row(8, ground, lit), Pixels.Enlarged(lit, 3)));
    }
}
