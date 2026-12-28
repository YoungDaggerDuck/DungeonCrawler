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
        // taken from the painter as milestone 16 left it, and taken again when the skywell's ground became sand and its spring lay on it (decisions 0104 to 0106), and again when
        // the spring became clear and the sand took its patches of grass (0108), and again when the wind had been over the sand (0128), and again when the caves' plain grounds were drawn anew (0174), and again when the rock's fronts, which the sides of a pit are of, were made darker (0188), and again when an oasis' sand thinned out at its edge (0185).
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
        Check.Equal(0x944cdf64fb540231UL, h, "Clay, slate, rimstone, loam, ash, silt and both waters are painted as they were before grass changed.");
    }

    // Tones of the grounds grass is told from in these tests.
    static HashSet<uint> TonesOf(ushort ground)
    {
        GroundLook look = TerrainLooks.Ground(ground);
        var tones = new HashSet<uint> { look.Edge.Packed, look.Shadow.Packed, look.DeepShadow.Packed };
        foreach (Rgba tone in look.Tones) tones.Add(tone.Packed);
        foreach (uint colour in look.Plain?.Colours ?? []) tones.Add(colour);
        foreach (Decal decal in look.Decals)
            foreach (uint pixel in decal.Pixels)
                if (pixel != 0) tones.Add(pixel);
        return tones;
    }



    [Test]
    public static void GrassEndsInBlades()
    {
        // A straight edge of grass over earth, 200 pixels of it: the line where the grass ends steps up and down in teeth,
        // never running level for long (TerrainPainter.Autotile.cs: a few pixels and a tooth).
        string[] rows = [.. Enumerable.Repeat(new string('"', 16), 4), .. Enumerable.Repeat(new string('.', 16), 4)];
        PixelCanvas ground = Painted(rows);
        HashSet<uint> earth = TonesOf(Tiles.EarthGround);
        var edge = new List<int>();
        for (int x = 2 * TS; x < 2 * TS + 200; x++)
        {
            int y = 3 * TS;
            while (y < 6 * TS && !earth.Contains(ground.GetPacked(x, y))) y++;
            edge.Add(y);
        }
        int steps = 0, run = 1, longest = 1;
        for (int i = 1; i < edge.Count; i++)
        {
            if (edge[i] != edge[i - 1]) (steps, run) = (steps + 1, 1);
            else longest = Math.Max(longest, ++run);
        }
        Console.WriteLine($"    the grass's edge over earth steps {steps} times in 200 pixels, its longest level run {longest}; it lies {edge.Min() - 4 * TS} to {edge.Max() - 4 * TS} pixels past the tiles' line");
        Check.That(steps >= 40, $"The edge of grass over a lower ground steps at least 40 times in 200 pixels ({steps}).");
        Check.That(longest <= 8, $"And never runs level for more than 8 pixels ({longest}).");
        Check.That(edge.Min() >= 4 * TS + TerrainPainter.LapLeast && edge.Max() <= 4 * TS + TerrainPainter.LapLeast + TerrainPainter.LapTooth, "The grass laps into the lower ground's tile by its least and a tooth at most.");

        // Grass drawn as a tile laps over the earth (decision 0088, TerrainPainter.Autotile.cs): its last pixel is its
        // darkest tone, a rim, and the earth just past it to the south lies in its shade; over ground north of it, the
        // same rim and no shade on the earth, the light being from above.
        GroundLook grass = TerrainLooks.Ground(Tiles.Grass), below = TerrainLooks.Ground(Tiles.EarthGround);
        uint rim = grass.Tile!.Ramp[0].Packed;
        int shaded = 0, rims = 0;
        for (int i = 0; i < edge.Count; i++)
        {
            int x = 2 * TS + i;
            if (ground.GetPacked(x, edge[i] - 1) == rim) rims++;
            if (ground.GetPacked(x, edge[i]) == below.Shadow.Packed) shaded++;
        }
        Check.That(rims > 150 && shaded > 150, $"Grass over ground south of it ends in its rim ({rims} of 200), and shades the ground a pixel ({shaded}).");
        PixelCanvas other = Painted([.. Enumerable.Repeat(new string('.', 16), 4), .. Enumerable.Repeat(new string('"', 16), 4)]);
        int tips = 0, unshaded = 0;
        for (int x = 2 * TS; x < 2 * TS + 200; x++)
        {
            int y = 5 * TS;
            while (y > 2 * TS && !earth.Contains(other.GetPacked(x, y))) y--;
            if (other.GetPacked(x, y + 1) == rim) tips++;
            if (other.GetPacked(x, y) != below.Shadow.Packed) unshaded++;
        }
        Check.That(tips > 150 && unshaded > 100, $"Grass over ground north of it ends in its rim too ({tips} of 200) and throws shade on it only east of a tooth ({unshaded} unshaded).");

        // No other ground's edge is toothed: clay over a pit and slate over clay are as they were (OtherGroundsAreAsTheyWere).
        Check.That(!TerrainLooks.Ground(Tiles.EarthGround).Fringe && !TerrainLooks.Ground(Tiles.Loam).Fringe && TerrainLooks.Ground(Tiles.SkyGrass).Fringe, "Only grass ends in blades.");
    }


    [Test]
    public static void TheGrassHoldsNoColourButItsRareDetails()
    {
        // The owner's rule (18 December, decision 0086): the ground is grass, and whatever flowers is an object in it; set
        // aside for the grass's rare details alone (decision 0096, the owner, 19 December): a trio of small flowers, a
        // sprout, flat pebbles, painted into about one plain tile in a hundred. So every pixel of a broad field of grass,
        // and of grass under the sky, is a green, one of the earth's tones, or a pixel of a detail; the details are there,
        // and rare.
        foreach (char letter in "\"^")
        {
            PixelCanvas field = PaintedAt(-40, 70, [.. Enumerable.Repeat(new string(letter, 48), 48)]);
            TileLook tile = TerrainLooks.Ground(letter == '^' ? Tiles.SkyGrass : Tiles.Grass).Tile!;
            var detailColours = new HashSet<uint>(tile.Details.SelectMany(d => d.Colours.Values).Select(c => c.Packed));
            int other = 0, details = 0, plain = 0;
            foreach (uint pixel in field.Pixels)
            {
                Rgba c = Rgba.Unpack(pixel);
                bool green = c.G > c.R && c.G > c.B, earth = Palette.Earth.Contains(c);
                if (!green && !earth && !detailColours.Contains(pixel)) other++;
            }
            // The field's middle tiles (the outermost row meets the world beyond the map), at the place PaintedAt paints.
            for (int ty = 1; ty < 47; ty++)
                for (int tx = 1; tx < 47; tx++)
                {
                    plain++;
                    if (tile.DetailAt(tx - 40, ty + 70) >= 0) details++;
                }
            string what = letter == '^' ? "grass under the sky" : "grass";
            Check.Equal(0, other, $"Every pixel of a field of {what} is a green, the earth's, or a pixel of one of its details.");
            Check.That(details > 0 && details * 10 < plain, $"A field of {what} holds a few details, about one tile in {tile.DetailsOneIn} ({details} in {plain}).");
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
    public static void TheBroadleafAndTheBirchAreThePicturesTheOwnerChose()
    {
        // Decision 0103 (amending 0090): the owner's own regular tree, birch (and a golden birch) and four palms, from their
        // pictures: about three tiles across and four high, each standing on its trunk's foot, its patch of grass its
        // ground, never mirrored, still (they do not sway), each design its own, and the crown the rows that hold leaves,
        // which thin when the player is behind.
        foreach ((ushort kind, int designs, int wideLeast, int wideMost, int highLeast, int highMost) in new[]
            { (Tiles.LeafTree, 1, 40, 52, 50, 62), (Tiles.Birch, 1, 40, 52, 52, 64), (Tiles.GoldenBirch, 1, 40, 52, 52, 64), (Tiles.Greatfern, 4, 44, 56, 60, 72) })
        {
            string name = Tiles.Of(kind).Name;
            Check.Equal(designs, ObjectArt.Designs(kind), $"The {name} has {designs} designs.");
            Check.That(ObjectArt.Frames(kind) == 1 && ObjectArt.Mirrors(kind) == 1 && !ObjectArt.Sways(kind), $"The {name} stands still and is never mirrored.");
            for (int design = 0; design < designs; design++)
            {
                Picture tree = ObjectArt.Paint(kind, design);
                (int wide, int high) = BoxOf(tree.Colour);
                Console.WriteLine($"    {name} {design + 1}: {wide} by {high}, its crown {tree.Thins} rows");
                Check.That(wide >= wideLeast && wide <= wideMost && high >= highLeast && high <= highMost, $"Design {design + 1} of the {name} is {wideLeast} to {wideMost} across and {highLeast} to {highMost} high ({wide} by {high}).");
                Check.That(Enumerable.Range(-2, 5).Any(d => tree.Colour.GetPixel(tree.OriginX + d, tree.OriginY - 3).A > 0), $"The {name} stands on its trunk's foot.");
                if (kind != Tiles.Greatfern)
                    Check.That(tree.Ground is { } under && under.Pixels.ToArray().Count(p => p != 0) > 200, $"The {name} has its patch of grass under it.");
                Check.That(tree.Thins > high / 2 && tree.Thins < tree.Height - 8, $"Its crown is its upper rows, over a trunk ({tree.Thins} of {tree.Height}).");
                Check.That(tree.Colour.Pixels.ToArray().All(p => p == 0 || p >> 24 == 255), "Every pixel of it is wholly there or not.");
                for (int other = design + 1; other < designs; other++)
                    Check.That(!Pixels.Equal(tree.Colour, ObjectArt.Paint(kind, other).Colour), $"Designs {design + 1} and {other + 1} of the {name} differ.");
            }
        }
    }

    [Test]
    public static void EveryPalmIsFoundAtASkywell()
    {
        // Decision 0103: a palm's design is by a hash of its tile, so over a wide stretch all four are found, none much
        // more than another.
        var count = new int[ObjectArt.Designs(Tiles.Greatfern)];
        for (int y = 0; y < 60; y++)
            for (int x = 0; x < 60; x++)
                count[ObjectArt.PictureAt(Tiles.Greatfern, x, y, 0)]++;
        Console.WriteLine($"    palms over 60 by 60 tiles: {string.Join(", ", count)}");
        Check.That(count.All(n => n > 3600 / count.Length / 2), "Every palm is found, none under half its share.");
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
        // At two picture pixels to an art pixel: a young tree about 30 by 40, a spruce 40 by 70 or, of
        // middle size, 30 by 45, a young spruce 22 by 36, one of them squat. Each stands on the middle of its foot, has
        // its designs, sways and is never mirrored.
        (ushort Kind, int Designs, int WideLeast, int WideMost, int HighLeast, int HighMost)[] kinds =
        [
            (Tiles.YoungTree, ObjectArt.YoungTreeDesigns, 24, 38, 36, 50), (Tiles.Spruce, ObjectArt.SpruceDesigns, 26, 46, 40, 80),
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
        // A golden birch is a birch of the owner's turned gold (decision 0090): design for design the first three birches,
        // the same pixels covered, the bark the same, and where the birch is a green the golden one is a gold.
        for (int design = 0; design < ObjectArt.Designs(Tiles.GoldenBirch); design++)
        {
            PixelCanvas green = ObjectArt.Paint(Tiles.Birch, design).Colour, gold = ObjectArt.Paint(Tiles.GoldenBirch, design).Colour;
            Check.That(green.Width == gold.Width && green.Height == gold.Height, $"A golden birch has its birch's size (design {design + 1}).");
            int leaves = 0;
            for (int i = 0; i < green.Pixels.Length; i++)
            {
                Rgba a = Rgba.Unpack(green.Pixels[i]), b = Rgba.Unpack(gold.Pixels[i]);
                if (a.A != b.A) Check.Fail($"A golden birch has its birch's shape (design {design + 1}).");
                if (a.A == 0) continue;
                bool leaf = a.G > a.R + 8 && a.G > a.B - 4;
                if (leaf) leaves++;
                Check.That(leaf ? b.R >= b.G && b.G > b.B : a == b, $"Where a birch is leaf its golden one is gold, and the rest is the same (design {design + 1}: {a} and {b}).");
            }
            Check.That(leaves > 1000, $"A birch has a crown ({leaves} pixels of leaf).");
        }
    }

    [Test]
    public static void ASpruceIsTheDarkestTreeAndEachTierIsLitAlongItsTop()
    {
        // The owner's spruces are the darkest thing in the meadow, set against the bright broad trees; and each tier of
        // one catches the light along its top, as every top edge does (the study of light and foliage).
        // (Its needles were held darker than the broad tree's leaves; the meadow's broadleaf is now the owner's picture,
        // darker than any spruce, and no spruce grows in a meadow: decision 0090.)
        for (int design = 0; design < ObjectArt.SpruceDesigns; design++)
        {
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
            Console.WriteLine($"    spruce {design + 1}: {100.0 * lit / tops:F0} % of its top edge lit, {100.0 * shaded / under:F0} % of what lies under a hem in shade");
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
        // At two picture pixels to an art pixel: a cut bush within its tile. What lies flat is painted with the ground and must stay in its own tile.
        (ushort Kind, int Designs, int WideLeast, int WideMost, int HighLeast, int HighMost)[] standing =
        [
            // The low plants (decisions 0132 and 0133), with the shade under them. What stands of each is held to its tile below.
            (Tiles.Bush, ObjectArt.Designs(Tiles.Bush), 18, 26, 18, 26),
            (Tiles.Fern, ObjectArt.Designs(Tiles.Fern), 18, 27, 18, 30),
            (Tiles.TallGrass, ObjectArt.Designs(Tiles.TallGrass), 16, 26, 15, 28),
            (Tiles.DryGrass, ObjectArt.Designs(Tiles.DryGrass), 16, 26, 15, 28),
            (Tiles.Fanleaf, ObjectArt.Designs(Tiles.Fanleaf), 18, 26, 17, 26),
            (Tiles.Reeds, ObjectArt.Designs(Tiles.Reeds), 18, 26, 28, 40),
            (Tiles.Agave, ObjectArt.Designs(Tiles.Agave), 17, 26, 19, 40),
            (Tiles.DwarfPalm, ObjectArt.Designs(Tiles.DwarfPalm), 19, 28, 19, 30),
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
        ushort[] flat = [Tiles.Mushrooms, Tiles.LeafClump, Tiles.CutGrass, Tiles.CutFern, Tiles.MushroomSpawn, Tiles.SpikeStems, Tiles.LilyPads, Tiles.CutReeds, Tiles.CutFanleaf, Tiles.AmberCaps, Tiles.AmberSpawn, .. Tiles.StemKinds.Where(k => k != Tiles.SpikeStems)];
        foreach (ushort kind in flat)
        {
            string name = Tiles.Of(kind).Name;
            Check.That(Tiles.Of(kind).Flat, $"{name} lies flat.");
            for (int design = 0; design < ObjectArt.Designs(kind); design++)
            {
                // (what is painted with the ground: nothing of the lotus, which stands, decision 0100)
                Picture picture = ObjectArt.FlatPicture(kind, design);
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
    public static void ALowPlantKeepsToItsOwnTile()
    {
        // The owner, 23 December 2026: "a tad too wide/overlap blocks next to them" (decision 0133). A leaf's tip may pass the tile's edge by two pixels a side; what is large is tall.
        ushort[] plants = [Tiles.Bush, Tiles.Fern, Tiles.TallGrass, Tiles.DryGrass, Tiles.Fanleaf, Tiles.Reeds, Tiles.Agave, Tiles.DwarfPalm,
            Tiles.Mushrooms, Tiles.AmberCaps, Tiles.Glowcap, Tiles.LeafClump, Tiles.Pampas, Tiles.Foxtails, Tiles.SeedGrass, Tiles.Sedge, Tiles.PaleLily, Tiles.MossClump, Tiles.MossSprout, Tiles.Roots, Tiles.RootStump, .. Tiles.StemKinds,
            Tiles.CutGrass, Tiles.CutFern, Tiles.CutReeds, Tiles.CutFanleaf, Tiles.CutBush, Tiles.MushroomSpawn];
        foreach (ushort kind in plants)
        {
            for (int design = 0; design < ObjectArt.Designs(kind); design++)
            {
                Picture picture = ObjectArt.Paint(kind, design * ObjectArt.Frames(kind));
                int first = picture.Width, last = -1;
                for (int at = 0; at < picture.Width * picture.Height; at++)
                {
                    if (picture.Colour.GetPixel(at % picture.Width, at / picture.Width).A < 255)
                        continue;
                    first = Math.Min(first, at % picture.Width);
                    last = Math.Max(last, at % picture.Width);
                }
                int left = picture.OriginX - first - (Look.TS / 2), right = last + 1 - picture.OriginX - (Look.TS / 2);
                Check.That(left <= 2 && right <= 2, $"Design {design + 1} of the {Tiles.Of(kind).Name} keeps to its tile, but for the tips of its leaves (past it by {left} on the left and {right} on the right).");
            }
        }
    }

    [Test]
    public static void ARootLiesWhollyInsideItsTile()
    {
        // The owner, 27 December 2026, of the roots drawn anew (decision 0179): "they can't overlap the rocks/walls. Maybe a tad smaller within their tiles?" So a clear pixel at least is left on every side of one, and of what is left of it.
        bool wrong = false;
        foreach (ushort kind in new[] { Tiles.Roots, Tiles.RootStump })
            for (int design = 0; design < ObjectArt.Designs(kind); design++)
            {
                Picture picture = ObjectArt.Paint(kind, design * ObjectArt.Frames(kind));
                int left = 99, right = -99, top = 99, bottom = -99;
                for (int at = 0; at < picture.Width * picture.Height; at++)
                {
                    int x = at % picture.Width, y = at / picture.Width;
                    if (picture.Colour.GetPixel(x, y).A < 255) continue;
                    (left, right) = (Math.Min(left, x - picture.OriginX + Look.TS / 2), Math.Max(right, x - picture.OriginX + Look.TS / 2));
                    (top, bottom) = (Math.Min(top, y - picture.OriginY), Math.Max(bottom, y - picture.OriginY));
                }
                Console.WriteLine($"    {Tiles.Of(kind).Name} {design + 1}: from {left} to {right} across, {top} to {bottom} from its foot");
                wrong |= left < 1 || right > Look.TS - 2 || top < 1 - Look.TS || bottom > -2;
            }
        Check.That(!wrong, "Every root has a clear pixel on every side of its tile.");
    }

    [Test]
    public static void TheLotusIsTheOwnersAndStands()
    {
        // The owner's licensed water lotus (decision 0100): one design of the lily pads, its bloom on a little pad 20 by 15, which stands among the
        // pads that lie flat; nothing of it is painted with the ground, and it casts no shadow.
        Picture lotus = ObjectArt.Paint(Tiles.LilyPads, ObjectArt.LotusDesign);
        Check.Equal(20, lotus.Width, "The lotus is its bloom alone, 20 pixels across: the owner's, a little smaller.");
        Check.Equal(15, lotus.Height, "The lotus is 15 pixels high, the bloom on a little pad.");
        Check.That(lotus.Cast == null && lotus.ShadowWidth == 0, "The lotus casts no shadow.");
        Check.That(ObjectArt.Stands(Tiles.LilyPads, ObjectArt.LotusDesign) && Enumerable.Range(0, ObjectArt.LotusDesign).All(d => !ObjectArt.Stands(Tiles.LilyPads, d)), "The lotus alone of the pads stands.");
        Check.That(ObjectArt.FlatPicture(Tiles.LilyPads, ObjectArt.LotusDesign).Colour.Pixels.ToArray().All(p => (p >> 24) == 0), "Nothing of the lotus is painted with the ground.");
    }

    [Test]
    public static void TheSmallThingsAreTheOnesTheOwnerChose()
    {
        // The owner's rocks, flowers and stumps (decision 0091): each stands, set into the turf, no wider than its tile and
        // a pixel or two of grass either side; the earth round its foot is its ground, and its shadow is the one the light
        // casts from its picture, lying to its lower right, never drawn into it. Designs of a kind differ and none is mirrored.
        // The owner's rocks and the stumps (decision 0097) stand in a skirt of grass a little wider, and cast none.
        ushort[] kinds = [Tiles.Boulder, Tiles.Pebbles, Tiles.TreeStump, .. Tiles.FlowerKinds];
        foreach (ushort kind in kinds)
        {
            string name = Tiles.Of(kind).Name;
            Check.That(!Tiles.Of(kind).Flat, $"{name} stand.");
            Check.Equal(1, ObjectArt.Mirrors(kind), $"{name} are never mirrored.");
            int designs = ObjectArt.Designs(kind);
            Check.That(designs >= 3, $"{name} have three designs or more ({designs}).");
            for (int design = 0; design < designs; design++)
            {
                Picture picture = ObjectArt.Paint(kind, design);
                (int wide, int high) = BoxOf(picture.Colour);
                Console.WriteLine($"    {name} {design + 1}: {wide} by {high}");
                // The owner's rocks, and stumps with their foot (decision 0097), stand in a skirt of grass reaching past the
                // tile, in its own shade: they cast none.
                bool owners = kind is Tiles.Boulder or Tiles.Pebbles or Tiles.TreeStump;
                Check.That(wide <= Look.TS + (owners ? 9 : 4) && high >= 4 && high <= 2 * Look.TS, $"Design {design + 1} of {name} is a tile across, with its grass ({wide} by {high}).");
                Check.That(picture.Ground != null && picture.Ground.Width == picture.Width && picture.Ground.Height == picture.Height, $"Design {design + 1} of {name} has the ground under it, the size of its picture.");
                if (owners)
                {
                    Check.That(picture.Cast == null && picture.ShadowWidth == 0, $"Design {design + 1} of {name} casts no shadow: its foot is the grass in its shade.");
                    for (int other = design + 1; other < designs; other++)
                        Check.That(!picture.Colour.Pixels.SequenceEqual(ObjectArt.Paint(kind, other).Colour.Pixels), $"Designs {design + 1} and {other + 1} of {name} differ.");
                    continue;
                }
                Check.That(picture.Cast != null && picture.ShadowWidth == 0, $"Design {design + 1} of {name} is shadowed by the light's cast alone.");
                // The shadow lies to the lower right: its middle is right of and below the picture's.
                (double cx, double cy) = MiddleOf(picture.Cast!);
                (double px, double py) = MiddleOf(picture.Colour);
                Check.That(cx > px - 0.5 && cy > py, $"The shadow of design {design + 1} of {name} falls to its lower right ({cx:F1}, {cy:F1} from {px:F1}, {py:F1}).");
                for (int other = design + 1; other < designs; other++)
                    Check.That(!picture.Colour.Pixels.SequenceEqual(ObjectArt.Paint(kind, other).Colour.Pixels), $"Designs {design + 1} and {other + 1} of {name} differ.");
            }
        }
        // Side by side, two clumps of a kind never show the same design; boulders near each other are mostly of one rock.
        for (int y = 0; y < 12; y++)
            for (int x = 0; x < 12; x++)
            {
                int here = ObjectArt.PictureAt(Tiles.PinkFlowers, x, y, 0);
                Check.That(here != ObjectArt.PictureAt(Tiles.PinkFlowers, x + 1, y, 0) && here != ObjectArt.PictureAt(Tiles.PinkFlowers, x, y + 1, 0), "Two clumps side by side never match.");
            }
        var seen = new HashSet<int>();
        for (int y = 0; y < 80; y++)
            for (int x = 0; x < 80; x++) seen.Add(ObjectArt.BoulderDesignAt(x, y));
        Check.Equal(ObjectArt.BoulderDesigns, seen.Count, "Every design of boulder lies somewhere.");
    }

    static (double X, double Y) MiddleOf(PixelCanvas canvas)
    {
        double x = 0, y = 0, n = 0;
        for (int v = 0; v < canvas.Height; v++)
            for (int u = 0; u < canvas.Width; u++)
            {
                if (canvas.GetPixel(u, v).A == 0) continue;
                (x, y, n) = (x + u, y + v, n + 1);
            }
        return (x / Math.Max(1, n), y / Math.Max(1, n));
    }

    [Test]
    public static void ALogsPiecesMeet()
    {
        // A log is painted whole and cut at the tile lines (decision 0084). Its pieces, drawn each on its own tile as the
        // game draws what stands (the picture's origin on the middle of the tile's foot), are the whole log again, pixel
        // for pixel, its ground and its shadow too; and all the pieces of a log take one design, by the place of its west end.
        ushort[] pieces = [Tiles.LogWest, Tiles.LogMiddle, Tiles.LogEast];
        foreach (ushort piece in pieces) Check.Equal(ObjectArt.LogDesigns, ObjectArt.Designs(piece), $"A {Tiles.Of(piece).Name} has its log's designs.");
        for (int design = 0; design < ObjectArt.LogDesigns; design++)
        {
            PixelCanvas whole = ObjectArt.WholeLog(design);
            var drawn = new PixelCanvas(whole.Width, whole.Height);
            for (int i = 0; i < pieces.Length; i++)
            {
                Picture picture = ObjectArt.Paint(pieces[i], design);
                Check.Equal(whole.Height, picture.Height, "A piece is as high as its log.");
                drawn.DrawImage(picture.Colour, ObjectArt.LogLead + i * Look.TS + Look.TS / 2 - picture.OriginX, whole.Height - picture.OriginY);
            }
            Check.That(drawn.Pixels.SequenceEqual(whole.Pixels), $"The pieces of log {design + 1}, each drawn on its tile, are the whole log.");
            for (int other = design + 1; other < ObjectArt.LogDesigns; other++)
                Check.That(!whole.Pixels.SequenceEqual(ObjectArt.WholeLog(other).Pixels), $"Logs {design + 1} and {other + 1} differ.");
        }
        // The owner's short logs (decision 0091) lie over two tiles: west piece and east piece, picture and ground.
        ushort[] shorts = [Tiles.LogShortWest, Tiles.LogShortEast];
        foreach (ushort piece in shorts) Check.Equal(ObjectArt.ShortLogDesigns, ObjectArt.Designs(piece), $"A {Tiles.Of(piece).Name} has its log's designs.");
        for (int design = 0; design < ObjectArt.ShortLogDesigns; design++)
        {
            (PixelCanvas whole, int originX, int originY) = ObjectArt.WholeShortLog(design);
            (int wide, int high) = BoxOf(whole);
            Console.WriteLine($"    short log {design + 1}: {wide} by {high}");
            Check.That(wide >= 2 * Look.TS - 4 && wide <= 2 * Look.TS + 6 && high >= 8 && high <= Look.TS + 2, $"Short log {design + 1} lies over two tiles ({wide} by {high}).");
            PixelCanvas Joined(Func<Picture, PixelCanvas> part, int width, int height)
            {
                var into = new PixelCanvas(width, height);
                for (int i = 0; i < shorts.Length; i++)
                {
                    Picture picture = ObjectArt.Paint(shorts[i], design);
                    // The east tile's middle is at originX in the whole log; the west tile's a tile west of it.
                    into.DrawImage(part(picture), originX - (1 - i) * Look.TS - picture.OriginX, originY - picture.OriginY);
                }
                return into;
            }
            Check.That(Joined(p => p.Colour, whole.Width, whole.Height).Pixels.SequenceEqual(whole.Pixels), $"The pieces of short log {design + 1}, each drawn on its tile, are the whole log.");
            // (The owner's logs, decision 0097, cast none: their foot is the grass in its shade.)
            for (int i = 0; i < shorts.Length; i++)
                Check.That(ObjectArt.Paint(shorts[i], design).Cast == null, $"A piece of short log {design + 1} casts no shadow.");
        }
        foreach (ushort[] log in new[] { pieces, shorts })
            for (int y = 0; y < 20; y++)
                for (int x = 0; x < 20; x++)
                {
                    int west = ObjectArt.PictureAt(log[0], x, y, 0);
                    for (int i = 1; i < log.Length; i++)
                        Check.Equal(west, ObjectArt.PictureAt(log[i], x + i, y, 0), $"The pieces of the log whose west end is at ({x}, {y}) show one design.");
                }
        var used = new HashSet<int>();
        for (int x = 0; x < 60; x++) used.Add(ObjectArt.PictureAt(Tiles.LogShortWest, x, 3, 0));
        Check.Equal(ObjectArt.ShortLogDesigns, used.Count, "Every design of short log is used.");
    }
}
