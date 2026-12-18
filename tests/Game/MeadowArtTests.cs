// The meadow as the owner drew it (milestone 17, docs/work/m17-meadow-art/plan.md): its grass, clover in drifts with
// blotches and bare earth showing through, ending in blades where it meets lower ground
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
        Check.That(fringe is >= 0.7 and <= 4, $"Earth is 0.7 to 4 per cent of the grass of a fringe ({fringe:F2} %).");
        Check.That(sky * 3 < fringe && sky > 0.1, $"Earth is under a third as much of grass under the sky, and not none ({sky:F2} %).");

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
    public static void APatchOfEarthReachesNoFurtherThanAPixelMayRead()
    {
        // A patch is its middle's to say, and a terrain pixel may read two tiles away and no further (TerrainPainter.
        // Reads): so no pixel of earth lies more than two tiles from the tile its patch's middle is in. Over 64 by 64
        // tiles of each grass (review 1, S5: with a patch three tiles across no other test failed).
        int most = 0;
        foreach (ushort ground in new[] { Tiles.Grass, Tiles.SkyGrass })
            for (int y = 0; y < 64 * TS; y++)
                for (int x = 0; x < 64 * TS; x++)
                {
                    if (TerrainPainter.EarthMiddleFrom(ground, x - 500, y + 900) is not { } middle) continue;
                    int tiles = Math.Max(Math.Abs(Num.FloorDiv(x - 500 + middle.Dx, TS) - Num.FloorDiv(x - 500, TS)), Math.Abs(Num.FloorDiv(y + 900 + middle.Dy, TS) - Num.FloorDiv(y + 900, TS)));
                    most = Math.Max(most, tiles);
                }
        Console.WriteLine($"    a pixel of earth lies at most {most} tiles from its patch's middle");
        Check.That(most >= 1 && most <= TerrainPainter.Reads, $"A pixel of earth lies within {TerrainPainter.Reads} tiles of the tile its patch's middle is in ({most}).");
    }

    [Test]
    public static void TheGrassHoldsNoFlowerAndNoColouredSpeck()
    {
        // The owner's rule (18 December, decision 0086): the ground is grass, with blades, clover, light and shade and
        // bare earth, and whatever flowers is an object in it. So every pixel of a broad field of grass, and of grass
        // under the sky, is a green (of the grass's ramp or its shades) or one of the earth's tones: nothing else.
        // (Fallen petals on the grove's ground are litter and a ground of their own; the owner is asked.)
        foreach (char letter in "\"^")
        {
            PixelCanvas field = PaintedAt(-40, 70, [.. Enumerable.Repeat(new string(letter, 48), 48)]);
            int other = 0;
            foreach (uint pixel in field.Pixels)
            {
                Rgba c = Rgba.Unpack(pixel);
                bool green = c.G > c.R && c.G > c.B, earth = Palette.Earth.Contains(c);
                if (!green && !earth) other++;
            }
            Check.Equal(0, other, $"Every pixel of a field of {(letter == '^' ? "grass under the sky" : "grass")} is a green or the earth's: no flower and no coloured speck.");
        }
        foreach (GroundLook look in new[] { TerrainLooks.Ground(Tiles.Grass), TerrainLooks.Ground(Tiles.SkyGrass), TerrainLooks.Ground(Tiles.SkyPetalfall) })
            Check.That(look.Bare <= TerrainLooks.MostBare, "No look has more bare earth than the painter asks after (TerrainLooks.MostBare).");
    }

    [Test]
    public static void FallenPetalsLieOnTheGrassItself()
    {
        // Grass strewn with petals is the grass under them: across the line between it and grass under the sky the
        // body, the clover and the earth run on, and there is no edge of blades, since grass does not hang over grass
        // (review 1, S6). So a field of the two side by side differs from a field of grass alone only where a detail
        // lies: a few pixels in a hundred, and none of them the grass's own edge or shade.
        string[] both = [.. Enumerable.Repeat(new string('^', 12) + new string('\'', 12), 12)], grass = [.. Enumerable.Repeat(new string('^', 24), 12)];
        PixelCanvas a = Painted(both), b = Painted(grass);
        GroundLook look = TerrainLooks.Ground(Tiles.SkyGrass);
        int differ = 0, edged = 0, all = 0;
        for (int y = 2 * TS; y < 10 * TS; y++)
            for (int x = 10 * TS; x < 14 * TS; x++)
            {
                all++;
                if (a.GetPacked(x, y) == b.GetPacked(x, y)) continue;
                differ++;
                if (a.GetPacked(x, y) == look.Edge.Packed || a.GetPacked(x, y) == look.Shadow.Packed) edged++;
            }
        Console.WriteLine($"    across the line between petalfall and grass, {differ} of {all} pixels differ from grass alone, {edged} of them an edge or a shade");
        Check.That(differ * 100 < all * 6, $"Grass with petals on it is the grass itself, but for the petals ({differ} of {all} pixels differ).");
        Check.Equal(0, edged, "No edge of blades and no shade is drawn between grass and grass.");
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
        int across = 0, cut = 0, lines = 96;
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
        Check.That(across > 150, $"Some earth lies across the line ({across} pixels of it).");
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

    // ---- The broad tree (decision 0078) ----

    // A design's crown alone, in its middle frame: its tones, −1 where there is none, in a picture of the tree's size.
    static (int[] Tone, int Width, int Height) CrownOf(int design)
    {
        var canvas = new PixelCanvas(ObjectArt.BroadWidth, ObjectArt.BroadHeight);
        return (ObjectArt.PaintCrown(canvas, ObjectArt.BroadLumps(design), 0, Palette.Canopy, 0x1EAF + design * 53), canvas.Width, canvas.Height);
    }

    [Test]
    public static void ATreeIsFourTilesAcross()
    {
        // The owner's broad trees are 70 by 68, 80 by 80 and 55 by 72 at two picture pixels to an art pixel: four tiles
        // across. Ours was 36 by 44.
        for (int design = 0; design < ObjectArt.LeafTreeDesigns; design++)
        {
            (int[] tone, int width, int height) = CrownOf(design);
            int x0 = width, x1 = -1;
            for (int at = 0; at < tone.Length; at++)
                if (tone[at] >= 0) (x0, x1) = (Math.Min(x0, at % width), Math.Max(x1, at % width));
            Picture tree = ObjectArt.Paint(Tiles.LeafTree, design * ObjectArt.SwayFrames + 1);
            int top = 0;
            while (!Enumerable.Range(0, tree.Width).Any(x => tree.Colour.GetPixel(x, top).A > 0)) top++;
            Console.WriteLine($"    broad tree {design + 1}: its crown {x1 - x0 + 1} across, the tree {tree.Height - top} high");
            Check.That(x1 - x0 + 1 is >= 58 and <= 74, $"The crown of design {design + 1} is 58 to 74 pixels across, four tiles ({x1 - x0 + 1}).");
            Check.That(tree.Height - top is >= 66 and <= 79, $"The tree of design {design + 1} stands 66 to 79 pixels high ({tree.Height - top}).");
            Check.That(tree.OriginX == tree.Width / 2 && Enumerable.Range(0, tree.Width).Any(x => tree.Colour.GetPixel(x, tree.Height - 1).A > 0), "It stands on the middle of its trunk's foot.");
        }
        Check.Equal(ObjectArt.LeafTreeDesigns, ObjectArt.Designs(Tiles.LeafTree), "The broad tree has six designs.");
        Check.Equal(1, ObjectArt.Mirrors(Tiles.LeafTree), "And is never mirrored: that would light it from the upper right.");
    }

    [Test]
    public static void ACrownIsMostlyShade()
    {
        // The owner's crowns: about 45 per cent their three darkest tones and 20 per cent their two lightest, with a
        // band of the tone under those round every cap of light. A crown lit all over, or with no dark between its
        // lumps, is cloth, not leaves; one with no cap of light on each lump is grey beside theirs (round 11).
        for (int design = 0; design < ObjectArt.LeafTreeDesigns; design++)
        {
            int[] tone = CrownOf(design).Tone;
            int all = tone.Count(t => t >= 0), dark = tone.Count(t => t is >= 0 and <= 2), light = tone.Count(t => t >= 4);
            Console.WriteLine($"    broad tree {design + 1}: {100.0 * dark / all:F0} % of its crown in tones 0 to 2, {100.0 * light / all:F0} % in tones 4 to 6 (tone by tone: {string.Join(", ", Enumerable.Range(0, 7).Select(t => $"{100.0 * tone.Count(v => v == t) / all:F0}"))})");
            Check.That(dark * 100 >= all * 35 && dark * 100 <= all * 55, $"Tones 0 to 2 are 35 to 55 per cent of the crown of design {design + 1} ({100.0 * dark / all:F0} %).");
            Check.That(light * 100 >= all * 22 && light * 100 <= all * 40, $"Tones 4 to 6 are 22 to 40 per cent of it ({100.0 * light / all:F0} %).");
        }
    }

    [Test]
    public static void ACrownIsLitAlongItsTop()
    {
        // (The half of this that looks away from the light is true by the painter's own rule, which sets those pixels:
        // it is here so that the rule is not dropped. The half that can fail is the edge towards the light.)
        // The edge of the whole crown is dark only where it faces away from the light. Where it faces up or left it keeps
        // its lit tone, a rim of light, as the owner's second picture and the study show. A dark ring all round reads as
        // an outline.
        for (int design = 0; design < ObjectArt.LeafTreeDesigns; design++)
        {
            (int[] tone, int width, int height) = CrownOf(design);
            int towards = 0, towardsLit = 0, away = 0, awayDark = 0;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    int t = tone[y * width + x];
                    if (t < 0) continue;
                    bool below = y == height - 1 || tone[(y + 1) * width + x] < 0, right = x == width - 1 || tone[y * width + x + 1] < 0;
                    bool over = y == 0 || tone[(y - 1) * width + x] < 0, left = x == 0 || tone[y * width + x - 1] < 0;
                    if (below || right) (away, awayDark) = (away + 1, awayDark + (t <= 1 ? 1 : 0));
                    else if (over || left) (towards, towardsLit) = (towards + 1, towardsLit + (t >= 3 ? 1 : 0));
                }
            Console.WriteLine($"    broad tree {design + 1}: {100.0 * towardsLit / towards:F0} % of its edge towards the light is tone 3 and up, {100.0 * awayDark / away:F0} % of its edge away from it tone 0 or 1");
            Check.That(towardsLit * 100 >= towards * 60, $"Of the edge of design {design + 1} that faces up or left, 60 per cent and more is tone 3 and up ({100.0 * towardsLit / towards:F0} %).");
            Check.That(awayDark * 100 >= away * 80, $"Of its edge that faces down or right, 80 per cent and more is tone 0 or 1 ({100.0 * awayDark / away:F0} %).");
        }
    }

    [Test]
    public static void NoTwoDesignsAreAlike()
    {
        var pictures = Enumerable.Range(0, ObjectArt.LeafTreeDesigns).Select(d => ObjectArt.Paint(Tiles.LeafTree, d * ObjectArt.SwayFrames + 1).Colour).ToArray();
        double worst = 0;
        for (int a = 0; a < pictures.Length; a++)
            for (int b = a + 1; b < pictures.Length; b++)
            {
                int held = 0, differ = 0;
                for (int i = 0; i < pictures[a].Pixels.Length; i++)
                {
                    uint p = pictures[a].Pixels[i], q = pictures[b].Pixels[i];
                    if (p == 0 && q == 0) continue;
                    held++;
                    if (p != q) differ++;
                }
                Check.That(differ * 5 > held, $"Designs {a + 1} and {b + 1} of the broad tree differ in over a fifth of their pixels ({100.0 * differ / held:F0} %).");
                // And are not one silhouette with other leaves (review 1, S2: with every design's lumps alike the test
                // above still passed): stood on the same foot, what both cover is under 88 per cent of what either
                // does (two trees of one size on one foot share most of their pixels however they differ).
                int both = 0;
                for (int i = 0; i < pictures[a].Pixels.Length; i++)
                    if (pictures[a].Pixels[i] != 0 && pictures[b].Pixels[i] != 0) both++;
                worst = Math.Max(worst, both / (double)held);
                Check.That(both * 100 < held * 88, $"Designs {a + 1} and {b + 1} of the broad tree are not one silhouette: they overlap in under 88 per cent of what either covers ({100.0 * both / held:F0} %).");
            }
        Console.WriteLine($"    the two designs most alike overlap in {100 * worst:F0} % of what either covers");
        // Their sizes differ too: a dome, a wide crown, a tiered one, as the owner's three.
        int[] widths = [.. pictures.Select(p => Enumerable.Range(0, p.Width).Count(x => Enumerable.Range(0, p.Height - 26).Any(y => p.GetPixel(x, y).A > 0)))];
        int[] heights = [.. pictures.Select(p => Enumerable.Range(0, p.Height).Count(y => Enumerable.Range(0, p.Width).Any(x => p.GetPixel(x, y).A > 0)))];
        Check.That(widths.Max() - widths.Min() >= 8 && heights.Max() - heights.Min() >= 6, $"The designs' crowns differ by 8 pixels and more across and their trees by 6 and more in height ({widths.Min()} to {widths.Max()}, {heights.Min()} to {heights.Max()}).");
        // Every pixel of a tree is wholly there or not, and of its ramps: no tone near black.
        foreach (PixelCanvas picture in pictures)
            foreach (uint pixel in picture.Pixels)
            {
                if (pixel == 0) continue;
                Rgba c = Rgba.Unpack(pixel);
                Check.That(c.A == 255 && (Palette.Canopy.Contains(c) || Palette.Bark.Contains(c) || Palette.Meadow.Contains(c)), $"A pixel of the broad tree is wholly there and of the canopy's, the bark's or the grass's tones ({c}).");
            }
    }

    // The box of what a picture holds: its width and height in pixels that are there.
    static (int Width, int Height) BoxOf(PixelCanvas picture)
    {
        int x0 = picture.Width, x1 = -1, y0 = picture.Height, y1 = -1;
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                if (picture.GetPixel(x, y).A > 0) (x0, x1, y0, y1) = (Math.Min(x0, x), Math.Max(x1, x), Math.Min(y0, y), Math.Max(y1, y));
        return (x1 - x0 + 1, y1 - y0 + 1);
    }

    static double Brightness(PixelCanvas picture, Func<Rgba, bool> of)
    {
        double sum = 0;
        int n = 0;
        foreach (uint pixel in picture.Pixels)
        {
            if (pixel == 0) continue;
            Rgba c = Rgba.Unpack(pixel);
            if (!of(c)) continue;
            sum += 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
            n++;
        }
        return n == 0 ? 0 : sum / n;
    }

    [Test]
    public static void TheMeadowsOtherTreesAreTheSizesTheOwnerDrew()
    {
        // At two picture pixels to an art pixel: a young tree about 30 by 40, a birch 40 by 80, a spruce 40 by 70 or, of
        // middle size, 30 by 45, a young spruce 22 by 36, one of them squat. Each stands on the middle of its foot, has
        // its designs, sways and is never mirrored.
        (ushort Kind, int Designs, int WideLeast, int WideMost, int HighLeast, int HighMost)[] kinds =
        [
            (Tiles.YoungTree, ObjectArt.YoungTreeDesigns, 24, 38, 36, 50), (Tiles.Birch, ObjectArt.BirchDesigns, 34, 46, 70, 86),
            (Tiles.GoldenBirch, ObjectArt.BirchDesigns, 34, 46, 70, 86), (Tiles.Spruce, ObjectArt.SpruceDesigns, 26, 46, 40, 80),
            (Tiles.YoungSpruce, ObjectArt.YoungSpruceDesigns, 18, 30, 26, 46),
        ];
        foreach ((ushort kind, int designs, int wideLeast, int wideMost, int highLeast, int highMost) in kinds)
        {
            string name = Tiles.Of(kind).Name;
            Check.Equal(designs, ObjectArt.Designs(kind), $"The {name} has its designs.");
            Check.That(ObjectArt.Sways(kind) && ObjectArt.Frames(kind) == ObjectArt.SwayFrames && ObjectArt.Mirrors(kind) == 1, $"The {name} sways and is never mirrored.");
            for (int design = 0; design < designs; design++)
            {
                Picture tree = ObjectArt.Paint(kind, design * ObjectArt.SwayFrames + 1);
                (int wide, int high) = BoxOf(tree.Colour);
                Console.WriteLine($"    {name} {design + 1}: {wide} by {high}");
                Check.That(wide >= wideLeast && wide <= wideMost && high >= highLeast && high <= highMost, $"Design {design + 1} of the {name} is {wideLeast} to {wideMost} across and {highLeast} to {highMost} high ({wide} by {high}).");
                Check.That(tree.OriginX == tree.Width / 2 && tree.Colour.GetPixel(tree.OriginX, tree.Height - 1).A > 0, $"The {name} stands on the middle of its trunk's foot.");
                for (int other = design + 1; other < designs; other++)
                    Check.That(!tree.Colour.Pixels.SequenceEqual(ObjectArt.Paint(kind, other * ObjectArt.SwayFrames + 1).Colour.Pixels), $"Designs {design + 1} and {other + 1} of the {name} differ.");
            }
        }
        (int squatWide, int squatHigh) = BoxOf(ObjectArt.Paint(Tiles.YoungSpruce, 2 * ObjectArt.SwayFrames + 1).Colour);
        (int _, int slimHigh) = BoxOf(ObjectArt.Paint(Tiles.YoungSpruce, 1).Colour);
        Check.That(squatHigh <= slimHigh - 6 && squatHigh < squatWide * 3 / 2, $"One young spruce is squat and round ({squatWide} by {squatHigh}, where the first is {slimHigh} high).");
        // Two spruces are tall and two of middle size.
        int[] heights = [.. Enumerable.Range(0, ObjectArt.SpruceDesigns).Select(d => BoxOf(ObjectArt.Paint(Tiles.Spruce, d * ObjectArt.SwayFrames + 1).Colour).Height)];
        Check.That(heights.Count(h => h >= 64) == 2 && heights.Count(h => h <= 54) == 2, $"Two spruces are tall and two of middle size ({string.Join(", ", heights)}).");
    }

    [Test]
    public static void AGoldenBirchIsItsBirchInGold()
    {
        // A stand of birches turns gold together, and generation says which: the golden birch is a kind of its own with
        // the birch's shapes in another ramp. So design for design the two cover the same pixels, their trunks are the
        // same, and where one is a green the other is a gold.
        for (int design = 0; design < ObjectArt.BirchDesigns; design++)
            for (int frame = 0; frame < ObjectArt.SwayFrames; frame++)
            {
                PixelCanvas green = ObjectArt.Paint(Tiles.Birch, design * ObjectArt.SwayFrames + frame).Colour, gold = ObjectArt.Paint(Tiles.GoldenBirch, design * ObjectArt.SwayFrames + frame).Colour;
                int leaves = 0;
                for (int i = 0; i < green.Pixels.Length; i++)
                {
                    Rgba a = Rgba.Unpack(green.Pixels[i]), b = Rgba.Unpack(gold.Pixels[i]);
                    if (a.A != b.A) Check.Fail($"A golden birch has its birch's shape (design {design + 1}).");
                    if (a.A == 0) continue;
                    bool leaf = Palette.Canopy.Contains(a);
                    if (leaf) leaves++;
                    Check.That(leaf ? Palette.Gold.Contains(b) : a == b, $"Where a birch is leaf its golden one is gold, and the rest is the same (design {design + 1}: {a} and {b}).");
                }
                Check.That(leaves > 400, $"A birch has a crown ({leaves} pixels of leaf).");
            }
        Check.That(Palette.Birchbark.Any(t => ObjectArt.Paint(Tiles.Birch, 1).Colour.Pixels.Contains(t.Packed)), "A birch stands on a trunk of birch bark.");
    }

    [Test]
    public static void ASpruceIsTheDarkestTreeAndEachTierIsLitAlongItsTop()
    {
        // The owner's spruces are the darkest thing in the meadow, set against the bright broad trees; and each tier of
        // one catches the light along its top, as every top edge does (the study of light and foliage).
        double leaf = Brightness(ObjectArt.Paint(Tiles.LeafTree, 1).Colour, c => Palette.Canopy.Contains(c));
        for (int design = 0; design < ObjectArt.SpruceDesigns; design++)
        {
            double needle = Brightness(ObjectArt.Paint(Tiles.Spruce, design * ObjectArt.SwayFrames + 1).Colour, c => Palette.Needle.Contains(c));
            Check.That(needle < leaf - 8, $"A spruce's needles are darker than a broad tree's leaves (design {design + 1}: {needle:F0} against {leaf:F0}).");
            var canvas = new PixelCanvas(ObjectArt.SpruceWidth, ObjectArt.SpruceHeight);
            int[] tier = ObjectArt.PaintSpruce(canvas, ObjectArt.SpruceWidth / 2, 6, ObjectArt.SpruceHeight - 8, 5, 20, 0, false, 0x5B0 + design * 29);
            // The first row of each tier under the top one, where it lies over the tier above... is the one above's
            // shade; its own top row, two rows up from where the upper tier's hem ends, is lit.
            int tops = 0, lit = 0, shaded = 0, under = 0;
            for (int y = 1; y < canvas.Height - 1; y++)
                for (int x = 0; x < canvas.Width; x++)
                {
                    int at = y * canvas.Width + x;
                    if (tier[at] < 0) continue;
                    Rgba c = canvas.GetPixel(x, y);
                    if (tier[at - canvas.Width] < 0 && tier[at + 1] >= 0 && tier[at + canvas.Width] >= 0)
                    {
                        tops++;
                        if (c == Palette.Needle[4] || c == Palette.Needle[5]) lit++;
                    }
                    if (tier[at - canvas.Width] >= 0 && tier[at - canvas.Width] < tier[at])
                    {
                        under++;
                        if (c == Palette.Needle[0]) shaded++;
                    }
                }
            Console.WriteLine($"    spruce {design + 1}: its needles {needle:F0} bright (a broad tree's leaves {leaf:F0}); {100.0 * lit / tops:F0} % of its top edge lit, {100.0 * shaded / under:F0} % of what lies under a hem in shade");
            Check.That(lit * 100 >= tops * 60, $"Sixty in a hundred and more of a spruce's top edge is its two lightest tones ({100.0 * lit / tops:F0} %).");
            Check.That(shaded * 100 >= under * 80, $"A tier lies in the shade of the one over it under its hem ({100.0 * shaded / under:F0} %).");
        }
    }

    static double HueOf(double r, double g, double b)
    {
        double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
        if (max - min < 1e-9) return 0;
        double h = max == r ? (g - b) / (max - min) % 6 : max == g ? (b - r) / (max - min) + 2 : (r - g) / (max - min) + 4;
        return (h * 60 + 360) % 360;
    }

    [Test]
    public static void UndergrowthIsTheSizeTheOwnerDrewAndFlatThingsKeepToTheirTile()
    {
        // At two picture pixels to an art pixel: a bush about 24 by 18, a boulder 16 to 26 across, a fern about 20 high,
        // tall grass within its tile. What lies flat is painted with the ground and must stay in its own tile.
        (ushort Kind, int Designs, int WideLeast, int WideMost, int HighLeast, int HighMost)[] standing =
        [
            (Tiles.Bush, ObjectArt.BushDesigns, 18, 26, 12, 22), (Tiles.Boulder, ObjectArt.BoulderDesigns, 12, 34, 8, 24),
            (Tiles.Fern, ObjectArt.FernDesigns, 14, 24, 14, 26), (Tiles.TallGrass, ObjectArt.Designs(Tiles.TallGrass), 6, 12, 5, 12),
            (Tiles.CutBush, ObjectArt.Designs(Tiles.CutBush), 8, 20, 4, 12),
        ];
        foreach ((ushort kind, int designs, int wideLeast, int wideMost, int highLeast, int highMost) in standing)
        {
            string name = Tiles.Of(kind).Name;
            Check.Equal(designs, ObjectArt.Designs(kind), $"The {name} has its designs.");
            for (int design = 0; design < designs; design++)
            {
                Picture picture = ObjectArt.Paint(kind, design * ObjectArt.Frames(kind));
                (int wide, int high) = BoxOf(picture.Colour);
                Console.WriteLine($"    {name} {design + 1}: {wide} by {high}");
                Check.That(wide >= wideLeast && wide <= wideMost && high >= highLeast && high <= highMost, $"Design {design + 1} of the {name} is {wideLeast} to {wideMost} across and {highLeast} to {highMost} high ({wide} by {high}).");
                for (int other = design + 1; other < designs; other++)
                    Check.That(!picture.Colour.Pixels.SequenceEqual(ObjectArt.Paint(kind, other * ObjectArt.Frames(kind)).Colour.Pixels), $"Designs {design + 1} and {other + 1} of the {name} differ.");
            }
        }
        ushort[] flat = [Tiles.Pebbles, Tiles.Mushrooms, Tiles.LeafClump, Tiles.CutGrass, Tiles.CutFern, Tiles.MushroomSpawn, Tiles.SpikeStems, Tiles.LilyPads, Tiles.CutReeds, Tiles.CutFanleaf, Tiles.AmberCaps, Tiles.AmberSpawn, .. Tiles.FlowerKinds.Where(k => k != Tiles.BlueSpikes), .. Tiles.StemKinds.Where(k => k != Tiles.SpikeStems)];
        foreach (ushort kind in flat)
        {
            string name = Tiles.Of(kind).Name;
            Check.That(Tiles.Of(kind).Flat, $"{name} lies flat.");
            for (int design = 0; design < ObjectArt.Designs(kind); design++)
            {
                Picture picture = ObjectArt.Paint(kind, design);
                Check.That(picture.Width <= Look.TS && picture.Height <= Look.TS, $"Design {design + 1} of {name} is no bigger than a tile ({picture.Width} by {picture.Height}).");
                int left = Look.TS / 2 - picture.OriginX, top = Look.TS - picture.OriginY;
                Check.That(left >= 0 && top >= 0 && left + picture.Width <= Look.TS && top + picture.Height <= Look.TS, $"Design {design + 1} of {name} lies wholly inside its tile (from {left}, {top}).");
                for (int at = 0; at < picture.Width * picture.Height; at++)
                {
                    Rgba c = picture.Colour.GetPixel(at % picture.Width, at / picture.Width);
                    Check.That(c.A == 0 || TerrainPainter.FlatRamps.Any(r => r.Contains(c)), $"Every tone of {name} is of a ramp a flat thing steps down in a wall's shadow ({c}).");
                }
            }
        }
    }

    [Test]
    public static void ABoulderIsWarmAndMossy()
    {
        // The owner's stones are a warm grey-brown, lit from the upper left, with moss lying on them: nothing like the
        // cave's cold blue stone. Over the designs a tenth to a third of a boulder is moss; one design may be bare.
        double caveR = 0, caveG = 0, caveB = 0;
        foreach (Rgba c in Palette.Stone) { caveR += c.R; caveG += c.G; caveB += c.B; }
        double cave = HueOf(caveR, caveG, caveB);
        int mossAll = 0, all = 0;
        for (int design = 0; design < ObjectArt.BoulderDesigns; design++)
        {
            PixelCanvas canvas = ObjectArt.Paint(Tiles.Boulder, design).Colour;
            double r = 0, g = 0, b = 0;
            int stone = 0, moss = 0, upper = 0, lower = 0, upperCount = 0, lowerCount = 0;
            for (int y = 0; y < canvas.Height; y++)
                for (int x = 0; x < canvas.Width; x++)
                {
                    Rgba c = canvas.GetPixel(x, y);
                    if (c.A == 0) continue;
                    if (Palette.Fieldstone.Contains(c))
                    {
                        stone++; r += c.R; g += c.G; b += c.B;
                        int light = c.R + c.G + c.B;
                        if (x + y < (canvas.Width + canvas.Height) / 2) { upper += light; upperCount++; } else { lower += light; lowerCount++; }
                    }
                    else if (Palette.Canopy.Contains(c) || Palette.Meadow.Contains(c)) moss++;
                }
            double hue = HueOf(r, g, b);
            Console.WriteLine($"    boulder {design + 1}: hue {hue:F0}° (the cave's stone {cave:F0}°), {100.0 * moss / (stone + moss):F0} % moss, its upper left {upper / Math.Max(1, upperCount) / 3} bright and its lower right {lower / Math.Max(1, lowerCount) / 3}");
            Check.That(hue >= 40 && hue <= 100, $"Boulder {design + 1} is a warm grey (hue {hue:F0}°, 40° to 100°).");
            Check.That(upper * (long)lowerCount > lower * (long)upperCount, $"Boulder {design + 1} is lighter to its upper left than to its lower right.");
            mossAll += moss; all += stone + moss;
        }
        Check.That(cave > 180, $"The cave's stone is cold ({cave:F0}°).");
        Check.That(mossAll * 10 >= all && mossAll * 3 <= all, $"A tenth to a third of the boulders is moss ({100.0 * mossAll / all:F0} %).");
    }

    [Test]
    public static void AClumpOfFlowersIsSeveralBloomsOfOneColour()
    {
        // The owner's flowers are clumps of several blooms together, each clump one colour (review 2, S5 and S6). A
        // colour is a kind (decision 0087): every design of a kind holds five to seven blooms in that kind's petals and
        // no other kind's, on green stems, lit from the upper left and never mirrored.
        foreach (ushort kind in Tiles.FlowerKinds.Where(k => k != Tiles.BlueSpikes))
        {
            string name = Tiles.Of(kind).Name;
            (Rgba[] petals, Rgba heart) = ObjectArt.PetalsOf(kind);
            Check.Equal(ObjectArt.FlowerDesigns, ObjectArt.Designs(kind), $"{name} have their designs.");
            Check.Equal(1, ObjectArt.Mirrors(kind), $"{name} are never mirrored.");
            for (int design = 0; design < ObjectArt.FlowerDesigns; design++)
            {
                PixelCanvas canvas = ObjectArt.Paint(kind, design).Colour;
                int hearts = 0, petal = 0, upper = 0, lower = 0;
                for (int y = 0; y < canvas.Height; y++)
                    for (int x = 0; x < canvas.Width; x++)
                    {
                        Rgba c = canvas.GetPixel(x, y);
                        if (c.A == 0) continue;
                        bool green = Palette.Canopy.Contains(c);
                        Check.That(green || c == heart || petals.Contains(c), $"Every pixel of {name} is a stem's green, a petal of its own colour or its heart ({c}).");
                        if (green) continue;
                        if (c == heart) { hearts++; continue; }
                        petal++;
                        if (c == petals[^1]) upper++;
                        if (c == petals[0]) lower++;
                    }
                // A big bloom has two heart pixels and a small one has one.
                Check.That(hearts >= 5 && hearts <= 14 && petal >= 30, $"Design {design + 1} of {name} is five to seven blooms ({hearts} heart pixels, {petal} of petal).");
                Check.That(upper > 0 && lower > 0, $"Its blooms are lit on one side and shaded on the other.");
                for (int other = design + 1; other < ObjectArt.FlowerDesigns; other++)
                    Check.That(!canvas.Pixels.SequenceEqual(ObjectArt.Paint(kind, other).Colour.Pixels), $"Designs {design + 1} and {other + 1} of {name} differ.");
                // The stems are the clump with its blooms cut: no petal is left on them.
                PixelCanvas stems = ObjectArt.Paint(Tiles.StemKinds[Array.IndexOf(Tiles.FlowerKinds, kind)], design).Colour;
                for (int at = 0; at < stems.Width * stems.Height; at++)
                {
                    Rgba c = stems.GetPixel(at % stems.Width, at / stems.Width);
                    Check.That(c.A == 0 || Palette.Canopy.Contains(c), $"The stems of {name} are green alone.");
                }
            }
            // No two kinds share a petal: a patch of one kind is a patch of one colour.
            foreach (ushort other in Tiles.FlowerKinds.Where(k => k != kind))
                Check.That(!ObjectArt.PetalsOf(other).Petals.Intersect(petals).Any(), $"{name} share no petal tone with {Tiles.Of(other).Name}.");
        }
        // Side by side, two clumps of a kind never show the same design.
        for (int y = 0; y < 12; y++)
            for (int x = 0; x < 12; x++)
            {
                int here = ObjectArt.PictureAt(Tiles.PinkFlowers, x, y, 0);
                Check.That(here != ObjectArt.PictureAt(Tiles.PinkFlowers, x + 1, y, 0) && here != ObjectArt.PictureAt(Tiles.PinkFlowers, x, y + 1, 0), "Two clumps side by side never match.");
            }
        for (int design = 0; design < ObjectArt.BlueSpikesDesigns; design++)
        {
            Picture spikes = ObjectArt.Paint(Tiles.BlueSpikes, design);
            (int wide, int high) = BoxOf(spikes.Colour);
            Check.That(wide >= 10 && wide <= 20 && high >= 16 && high <= 24, $"Blue spikes, design {design + 1}, are 10 to 20 across and 16 to 24 high ({wide} by {high}).");
            int blue = 0;
            for (int at = 0; at < spikes.Width * spikes.Height; at++)
                if (Palette.Spire.Contains(spikes.Colour.GetPixel(at % spikes.Width, at / spikes.Width))) blue++;
            Check.That(blue >= 60, $"And are mostly their spikes ({blue} pixels of blue).");
        }
    }

    [Test]
    public static void ALogsPiecesMeet()
    {
        // A log is painted whole and cut at the tile lines (decision 0084). Its pieces, drawn each on its own tile as the
        // game draws what stands (the picture's origin on the middle of the tile's foot), are the whole log again, pixel
        // for pixel; and all the pieces of a log take one design, by the place of its west end.
        foreach (bool isShort in new[] { false, true })
        {
            ushort[] pieces = isShort ? [Tiles.LogShortWest, Tiles.LogShortEast] : [Tiles.LogWest, Tiles.LogMiddle, Tiles.LogEast];
            int designs = isShort ? ObjectArt.ShortLogDesigns : ObjectArt.LogDesigns;
            foreach (ushort piece in pieces) Check.Equal(designs, ObjectArt.Designs(piece), $"A {Tiles.Of(piece).Name} has its log's designs.");
            for (int design = 0; design < designs; design++)
            {
                PixelCanvas whole = ObjectArt.WholeLog(design, isShort);
                var drawn = new PixelCanvas(whole.Width, whole.Height);
                for (int i = 0; i < pieces.Length; i++)
                {
                    Picture picture = ObjectArt.Paint(pieces[i], design);
                    Check.Equal(whole.Height, picture.Height, "A piece is as high as its log.");
                    // The tile's foot middle, in the log's canvas: the log begins LogLead west of its west tile.
                    drawn.DrawImage(picture.Colour, ObjectArt.LogLead + i * Look.TS + Look.TS / 2 - picture.OriginX, whole.Height - picture.OriginY);
                }
                Check.That(drawn.Pixels.SequenceEqual(whole.Pixels), $"The pieces of {(isShort ? "short " : "")}log {design + 1}, each drawn on its tile, are the whole log.");
                (int wide, int high) = BoxOf(whole);
                Console.WriteLine($"    {(isShort ? "short " : "")}log {design + 1}: {wide} by {high}");
                Check.That(wide >= (isShort ? 30 : 46) && wide <= whole.Width && high >= 12 && high <= ObjectArt.LogHeight, $"It is the size the owner drew ({wide} by {high}).");
                for (int other = design + 1; other < designs; other++)
                    Check.That(!whole.Pixels.SequenceEqual(ObjectArt.WholeLog(other, isShort).Pixels), $"Logs {design + 1} and {other + 1} differ.");
            }
            // Wherever a log lies, its pieces show one design.
            for (int y = 0; y < 20; y++)
                for (int x = 0; x < 20; x++)
                {
                    int west = ObjectArt.PictureAt(pieces[0], x, y, 0);
                    for (int i = 1; i < pieces.Length; i++)
                        Check.Equal(west, ObjectArt.PictureAt(pieces[i], x + i, y, 0), $"The pieces of the log whose west end is at ({x}, {y}) show one design.");
                }
        }
        var used = new HashSet<int>();
        for (int x = 0; x < 60; x++) used.Add(ObjectArt.PictureAt(Tiles.LogWest, x, 3, 0));
        Check.Equal(ObjectArt.LogDesigns, used.Count, "Every design of log is used.");
        Check.Equal(ObjectArt.TreeStumpDesigns, ObjectArt.Designs(Tiles.TreeStump), "A stump has its two designs.");
        Check.That(!ObjectArt.Paint(Tiles.TreeStump, 0).Colour.Pixels.SequenceEqual(ObjectArt.Paint(Tiles.TreeStump, 1).Colour.Pixels), "Which differ: one is mossy.");
    }
}
