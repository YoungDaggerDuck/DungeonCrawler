// Daylight (decision 0072): ground open to the sky is lit by the day. In the simulation that is a yes, at once, so the
// creatures of the dark never come on it; in the client's light field it is full day in the open, less and bluer under
// the rim of an opening, and it lies a few tiles over the ground round it, halved a tile out, falling to nothing. It is
// the same tile for tile whichever view shows it, a wall built on it leaves the sky open, and it is no stamp.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class DaylightTests
{
    const int TS = World.TS;

    // A field of grass under the sky with grass round it that is not, both sides of a cave.
    static TextMap Field(int width, int height, Func<int, int, char> at, (int X, int Y) player)
    {
        var rows = new string[height];
        for (int y = 0; y < height; y++)
            rows[y] = new string([.. Enumerable.Range(0, width).Select(x => (x, y) == player ? '@' : at(x, y))]);
        return new TextMap(rows);
    }

    [Test]
    public static void SkyGroundIsLitAndDarkCreaturesNeverComeOnIt()
    {
        var play = new Play(new TextMap("^^^^\"\"\"\"", "^^@^\"\"\"\"", "^^^^\"\"\"\""));
        Check.That(play.Session.Census.Lit(1, 1), "Sky grass with no light near is lit: the day.");
        Check.That(!play.Session.Census.Lit(6, 1), "Grass that is not under the sky, with no light near, is dark.");

        // The west half of a cave is a meadow under the sky, the east half grass in the dark, the player in the middle: a
        // line of the dark brings its creature only onto the grass, in 5,000 beats.
        TextMap cave = Field(96, 96, (x, y) => x < 48 ? '^' : '"', (48, 48));
        var tables = WorldTables.Game with { Spawns = [new SpawnRule { Creature = "mossback", Biome = "", OneIn = 1, Cap = 8, Crowd = 8 }] };
        var dark = new Play(cave, tables: tables).Spawning();
        int onSky = 0, onGrass = 0;
        GameSession s = dark.Session;
        for (int beat = 0; beat < 5_000; beat++)
            for (int t = 0; t < Spawning.Every; t++)
            {
                int next = s.Mobs.NextId;
                s.Step();
                foreach (Mob mob in s.Mobs.All.Where(m => m.Id >= next).ToList())
                {
                    int x = Num.FloorToInt(mob.Body.X / TS), y = Num.FloorToInt(mob.Body.Y / TS);
                    if (Tiles.IsSky[s.World.GetTile(TileLayer.Ground, x, y)]) onSky++;
                    else onGrass++;
                    s.Mobs.LetGo(mob);
                }
            }
        Check.Equal(0, onSky, "Nothing of the dark comes onto ground under the sky.");
        Check.That(onGrass > 100, $"It comes onto the grass beside it, in the dark ({onGrass}).");
    }

    // A field of sky grass four tiles from a wall of rock on the west, as deep as is wanted, and grass round it.
    static readonly TextMap Opening = Field(24, 9, (x, y) => x is >= 8 and < 20 && y is >= 1 and < 8 ? '^' : '"', (2, 4));

    static LightField Lit(World world, int x0, int y0, int width, int height, double clock = 0)
    {
        var field = new LightField();
        field.Begin(world, x0, y0, width, height);
        field.AddDaylight(clock);
        field.Finish();
        return field;
    }

    [Test]
    public static void TheCoastsDayIsTheWholeSkys()
    {
        // The island's sand and sea lie under the whole sky (decision 0162): a day nearly white, with no standing shade in it, a cloud's shadow passing in broad pools; a meadow beside it keeps its own.
        World world = Field(40, 9, (x, y) => y is >= 1 and < 8 && x is >= 2 and < 38 ? '^' : '"', (1, 4)).ToWorld();
        for (int y = 1; y < 8; y++)
            for (int x = 20; x < 38; x++) world.SetTile(TileLayer.Ground, x, y, x < 30 ? Tiles.ShoreSand : Tiles.SeaShallows);
        LightField field = Lit(world, 0, 0, 40, 9);
        (float R, float G, float B) sand = field.FloorOf(26, 4), sea = field.FloorOf(33, 4), grass = field.FloorOf(10, 4);
        Check.Equal(Daylight.OnCoast(Daylight.Deep, 26, 4, 0), sand, "Sand of the shore, four tiles in, has the coast's day.");
        Check.Equal(Daylight.OnCoast(Daylight.Deep, 33, 4, 0), sea, "So has the sea.");
        Check.Equal(Daylight.At(Daylight.Deep, 10, 4, 0), grass, "And the grass beside them the meadow's.");
        Check.That(sand.B / sand.R > 0.94 && grass.B / grass.R < 0.90, $"The coast's day is whiter than a meadow's ({sand.B / sand.R:0.000} of its red is blue, against {grass.B / grass.R:0.000}).");

        // Over a broad stretch and a long while: never less than a cloud's middle leaves, and in the sun more often than not.
        int tiles = 0, sunny = 0;
        double least = 1;
        for (int clock = 0; clock < 600; clock += 120)
            for (int y = 0; y < 40; y++)
                for (int x = 0; x < 40; x++)
                {
                    (float r, float g, float b) = Daylight.OnCoast(Daylight.Deep, 300 + x, 700 + y, clock);
                    least = Math.Min(least, Math.Min(r, Math.Min(g, b)));
                    tiles++;
                    if (r > 0.999f) sunny++;
                }
        Console.WriteLine($"    the coast's day: {100.0 * sunny / tiles:0} % of 8,000 tiles in full sun, the least {least:0.000}");
        Check.That(least >= Daylight.CoastLeast - 1e-6, $"No open tile of the coast has less than a cloud's middle leaves it ({least:0.000}).");
        Check.That(sunny * 20 > tiles * 9 && sunny < tiles, $"Most of the coast is in the sun, and some of it under a cloud ({sunny} of {tiles}).");
        (float R, float G, float B) rim = Daylight.OnCoast(1, 300, 700, 0);
        Check.That(rim.B > rim.R && rim.R < 0.5, $"Under the rock at a beach's back the shade is the rock's, cool and deep ({rim}).");
    }

    [Test]
    public static void DaylightIsFullInTheOpenAndLessUnderTheRim()
    {
        World world = Opening.ToWorld();
        LightField field = Lit(world, 0, 0, 24, 9);
        double least = Daylight.Least;
        // Depth under the opening: 1 at its rim, up to 3 in its middle.
        Check.Equal(1, field.SkyDepth(8, 4), "The sky's west edge is under the rim.");
        Check.Equal(2, field.SkyDepth(9, 4), "A tile in, the sky is two deep.");
        Check.Equal(3, field.SkyDepth(10, 4), "Three in, it is three deep: two thirds of the way from the rim's shade to the sun's day (Deep is 4).");
        Check.Equal(0, field.SkyDepth(7, 4), "The grass round it is under no sky.");

        (float R, float G, float B) open = field.FloorOf(10, 4), rim = field.FloorOf(8, 4);
        // (Round 25 made the least of the day greater, and so showed this was read as full day: it is two thirds of the way.)
        double third = (Daylight.Shade.R + (Daylight.Sun.R - Daylight.Shade.R) * 2.0 / (Daylight.Deep - 1)) / 255.0;
        Check.That(open.R >= third * least - 1e-6 && open.R <= third + 1e-6, $"Three in, the light is two thirds of the way to the sun's, within the clouds' drift and the standing shade ({open.R:0.000}, of {third * least:0.000} to {third:0.000}).");
        Check.That(rim.R < open.R * 0.6 && rim.G / rim.R > open.G / open.R && rim.B <= rim.R, $"Under the rim it is dimmer and greener, and no bluer (decision 0085) ({rim} against {open}).");

        // Outside the sky, a step at a time from the rim: halved each step for four, then nothing.
        float edge = field.FloorOf(8, 4).B;
        // (Within a twentieth: the cloud over the nearest sky tile is not quite the cloud over the rim tile measured.)
        Check.Near(edge * 0.5, field.FloorOf(7, 4).B, edge * 0.5 * 0.05, "A tile outside, the rim's light is halved.");
        Check.Near(edge * 0.25, field.FloorOf(6, 4).B, edge * 0.25 * 0.05, "Two outside, a quarter.");
        Check.Near(edge * 0.125, field.FloorOf(5, 4).B, edge * 0.125 * 0.05, "Three outside, an eighth.");
        Check.Near(edge * 0.0625, field.FloorOf(4, 4).B, edge * 0.0625 * 0.4, "Four outside, about a sixteenth: its nearest sky tile may lie in standing shade (the day is four tiles deep since decision 0085).");
        Check.Equal(0f, field.FloorOf(3, 4).B, "Five outside, none.");
        // Round, not a diamond (review 1, S1): a tile out from the opening's corner, corner to corner, is a third of a step
        // nearer than two steps across and down, and takes the rim's day halved a step and a third.
        Check.Near(Daylight.At(1, 7, 0, 0).B * Math.Pow(0.5, 4 / 3.0), field.FloorOf(7, 0).B, 1e-5, "Out from the opening's corner the day falls off as from a round edge.");
        Check.That(field.FloorOf(7, 0).B > field.FloorOf(6, 4).B, "More than two steps out across.");

        // Between two walls that meet at a corner, no day passes.
        World corner = Field(12, 7, (x, y) => x is >= 6 && y is >= 3 ? '^' : '"', (1, 1)).ToWorld();
        corner.SetTile(TileLayer.Wall, 4, 3, Tiles.StoneWall);
        corner.SetTile(TileLayer.Wall, 5, 2, Tiles.StoneWall);
        corner.SetTile(TileLayer.Wall, 5, 1, Tiles.StoneWall);
        corner.SetTile(TileLayer.Wall, 3, 3, Tiles.StoneWall);
        LightField cornerLit = Lit(corner, 0, 0, 12, 7);
        Check.That(cornerLit.FloorOf(5, 3).B > 0, "Beside the sky the day lies.");
        Check.Equal(0f, cornerLit.FloorOf(4, 2).B, "Through the corner where two walls meet it does not pass.");

        // A wall takes none of the day.
        World walled = Opening.ToWorld();
        walled.SetTile(TileLayer.Wall, 12, 4, Tiles.StoneWall);
        Check.Equal((0f, 0f, 0f), Lit(walled, 0, 0, 24, 9).FloorOf(12, 4), "A wall on sky ground takes no day of its own.");
    }

    [Test]
    public static void EveryStandableSkyTileOfEveryPlaceHasAtLeastTheShade()
    {
        // Each kind of place as seed 1's plan lays it, its chunks made: every tile of it that feet stand on and that is
        // under the sky has at least the rim's light, and a skywell's bank of sky silt has it too.
        var plan = new Plan(1);
        double least = Daylight.Least;
        var kinds = new HashSet<string>();
        foreach (Laid laid in plan.PlacedIn(-320, -320, 319, 319))
        {
            string kind = plan.Structures.All[laid.Kind].Kind.Name;
            // (The sites, decision 0213, lie under the rock, but for the bees' clearing.)
            if (plan.Structures.All[laid.Kind].Kind.Form != StructureForm.Ringed || plan.Structures.All[laid.Kind].Kind.Small && kind != "bees" || !kinds.Add(kind)) continue;
            var world = new World(1);
            for (int cy = Num.FloorDiv(laid.Y - 4, Chunk.Size); cy <= Num.FloorDiv(laid.Y + laid.Height + 4, Chunk.Size); cy++)
                for (int cx = Num.FloorDiv(laid.X - 4, Chunk.Size); cx <= Num.FloorDiv(laid.X + laid.Width + 4, Chunk.Size); cx++)
                    world.AddChunk(ChunkGen.Make(plan, cx, cy));
            LightField field = Lit(world, laid.X - 1, laid.Y - 1, laid.Width + 2, laid.Height + 2);
            int sky = 0;
            for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                for (int x = laid.X; x < laid.X + laid.Width; x++)
                {
                    ushort ground = world.GetTile(TileLayer.Ground, x, y);
                    if (!Tiles.IsSky[ground] || !world.IsOpen(x, y) || Tiles.Of(world.GetTile(TileLayer.Object, x, y)).Blocks) continue;
                    sky++;
                    (float R, float G, float B) at = field.FloorOf(x, y);
                    Check.That(at.B >= Daylight.Shade.B / 255.0 * least - 1e-6, $"Seed 1: the {kind}'s sky tile ({x}, {y}) has at least the rim's light ({at.B:0.000}).");
                }
            Check.That(kind == "pond" ? sky == 0 : sky > 0, $"Seed 1: the {kind} has {(kind == "pond" ? "no sky" : "sky")} ({sky} tiles).");
        }
        Check.That(kinds.SetEquals(["glade", "pond", "meadow", "grove", "skywell", "silverlea", "warmwater", "bees"]), $"Seed 1's plan holds all eight places near its centre ({string.Join(", ", kinds)}).");

    }

    [Test]
    public static void AWallBuiltOnSkyGroundLeavesTheSkyOpen()
    {
        World world = Opening.ToWorld();
        LightField before = Lit(world, 0, 0, 24, 9);
        var census = new Census(world);
        bool litBefore = census.Lit(13, 4);
        world.SetTile(TileLayer.Wall, 13, 4, Tiles.StoneWall);
        LightField after = Lit(world, 0, 0, 24, 9);
        for (int y = 1; y < 8; y++)
            for (int x = 8; x < 20; x++)
                Check.Equal(before.SkyDepth(x, y), after.SkyDepth(x, y), $"The depth under the sky at ({x}, {y}) is as it was, a wall built beside it.");
        Check.That(litBefore && census.Lit(13, 4) && census.Lit(12, 4), "The simulation takes the tile and those round it for lit still: the roof is open above them.");
        Check.Equal(before.FloorOf(14, 4), after.FloorOf(14, 4), "The day on the tile beside it is as it was.");
        census.Dispose();
    }

    [GpuTest]
    public static void ATilesDaylightIsTheSameWhicheverViewShowsIt(Renderer2D renderer)
    {
        // Two views that share a column of tiles; past the west one, a field of sky whose day lies on the ground round it,
        // halved a tile out for three, back towards it. The west view can show tiles 0 to 25 (WorldRenderer: Floor(Right /
        // TS) + 1), and what it shows at the east edge of tile 25 blends tile 26. The sky begins at 29: tile 26 takes an
        // eighth of the rim's day. The day needs none of the light's margin for it (review 2, M1): the sky is read
        // Daylight.Deep tiles past the field whatever the field is (below, a field that ends at 26), and the day round an
        // opening is laid after the bounce. The margin is held by the bounce: LightTests.ATilesLightIsTheSameWhicheverViewShowsIt.
        const int LastShown = 25, SkyFrom = LastShown + 4;
        TextMap map = Field(56, 12, (x, y) => x is >= SkyFrom and < SkyFrom + 8 && y is >= 2 and < 10 ? '^' : '"', (4, 6));
        World world = map.ToWorld();
        var art = new ArtLibrary();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        var west = new View(24 * TS, 12 * TS, 1, 0, 0);       // shows tiles 0 to 25; the sky begins four past
        var east = new View(24 * TS, 12 * TS, 1, 22 * TS, 0); // tiles 21 to 47: the sky inside it
        using var canvas = new GpuCanvas(renderer, 24 * TS, 12 * TS, depth: true);
        var westLight = new Rgba[12];
        renderer.Begin(canvas);
        worldRenderer.Draw(west, 0, []);
        renderer.End();
        for (int y = 0; y < 12; y++) westLight[y] = worldRenderer.Light.ShownAt(LastShown + 1.0, y + 0.5);
        renderer.Begin(canvas);
        worldRenderer.Draw(east, 0, []);
        renderer.End();
        for (int y = 0; y < 12; y++)
            Check.Equal(worldRenderer.Light.ShownAt(LastShown + 1.0, y + 0.5), westLight[y], $"The day shown at the east edge of tile ({LastShown}, {y}) is the same in both views.");
        Check.That(westLight[5].B > 0, "Some day spills that far.");

        // A field that ends at tile 26, three short of the sky: the day round the opening is on it all the same.
        var field = new LightField();
        field.Begin(world, 0, 0, LastShown + 2, 12);
        field.AddDaylight(0);
        field.Finish();
        Check.Near(Daylight.At(1, LastShown + 1, 5, 0).B * 0.125, field.FloorOf(LastShown + 1, 5).B, 1e-6, "A field that ends short of the sky has the day round it: the sky is read past the field.");
    }

    [GpuTest]
    public static void AStillViewUnderTheSkyMakesNoStampAndNothingNew(Renderer2D renderer)
    {
        TextMap map = Field(64, 40, (x, y) => x is >= 8 and < 56 && y is >= 6 and < 34 ? '^' : '"', (2, 2));
        World world = map.ToWorld();
        var art = new ArtLibrary();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        // A 16:9 window at the scale the game would choose for 480 by 270 art pixels: 30 by 17 tiles shown.
        var view = new View(480, 270, 1, 17 * TS, 11 * TS);
        using var canvas = new GpuCanvas(renderer, 480, 270, depth: true);
        for (int i = 0; i < 3; i++)
        {
            renderer.Begin(canvas);
            worldRenderer.Draw(view, i / 60.0, []);
            renderer.End();
        }
        Check.Equal(0, worldRenderer.StampsMade, "Daylight is no stamp: a still view under the sky makes none.");
        // The tiles that can show: the 31 the view touches across and the side margin for what stands either side (three:
        // a broad tree's crown, decision 0078); the 17 down with the margins north and south, 2 and 6, 25 here. Then the
        // light's margin of six all round (decisions 0111 and 0190): 49 by 37, where it was 41 by 33 with a side margin of one and a
        // light's margin of four.
        Check.Equal((31 + 2 * WorldRenderer.SideMargin + 2 * WorldRenderer.LightMargin, 25 + 2 * WorldRenderer.LightMargin), (worldRenderer.Light.Width, worldRenderer.Light.Height),
            "The field is the tiles that can show and a margin of six all round.");
        Check.That(worldRenderer.Light.Width * worldRenderer.Light.Height <= 49 * 37, "A screen's light field is no more than 49 tiles by 37.");
        Console.WriteLine($"    a 16:9 view of 480 by 270: a light field of {worldRenderer.Light.Width} by {worldRenderer.Light.Height} tiles");
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 240; i++)
        {
            renderer.Begin(canvas);
            worldRenderer.Draw(view, 1 + i / 60.0, []);
            renderer.End();
        }
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Check.Equal(0L, made, "240 frames under the sky make nothing new.");
        Check.That(worldRenderer.Light.FloorOf(30, 20).R >= (float)(Daylight.Sun.R / 255.0 * Daylight.Least) - 1e-4f, $"And the middle of the field is in the day, within its clouds and its standing shade ({worldRenderer.Light.FloorOf(30, 20)}).");
    }
    [GpuTest]
    public static void RaysStandOnlyAtAnOpeningsNorthRim(Renderer2D renderer)
    {
        // A field of sky in grass, 36 tiles across: its north rim is its first row, under grass that is not sky. A ray falls
        // on one rim tile in two, by its place (decision 0085; it was one in three), a quad each, and nowhere else; a wall built on a rim tile leaves its ray.
        TextMap map = Field(48, 24, (x, y) => x is >= 6 and < 42 && y is >= 8 and < 20 ? '^' : '"', (1, 1));
        World world = map.ToWorld();
        var rays = new HashSet<(int, int)>();
        void Bake()
        {
            rays.Clear();
            for (int cy = 0; cy < 2; cy++)
                for (int cx = 0; cx < 3; cx++)
                {
                    var chunk = new BakedChunk(cx, cy);
                    ChunkBaker.Bake(world, chunk);
                    foreach ((int X, int Y) ray in chunk.Rays) rays.Add(ray);
                }
        }
        Bake();
        var rim = Enumerable.Range(6, 36).Select(x => (x, 8)).ToList();
        Check.That(rays.All(r => rim.Contains(r)), "Every ray stands on the north rim of the opening.");
        Check.That(rim.All(r => rays.Contains(r) == ChunkBaker.HasRay(r.Item1, r.Item2)), "And on every rim tile its place chooses.");
        Check.That(rays.Count is > 10 and < 26, $"About one rim tile in two has one ({rays.Count} of 36).");

        (int wx, int wy) = rays.First();
        world.SetTile(TileLayer.Wall, wx, wy, Tiles.StoneWall);
        Bake();
        Check.That(rays.Contains((wx, wy)), "A wall built on a rim tile leaves its ray: the sky is the ground's.");
        world.SetTile(TileLayer.Wall, wx, wy, Tiles.None);
        Bake();

        var art = new ArtLibrary();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        const int s = 2;
        var view = new View(48 * TS * s, 24 * TS * s, s, 0, 0);
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        renderer.Begin(canvas);
        worldRenderer.Draw(view, 0, []);
        renderer.End();
        Check.Equal(rays.Count, worldRenderer.RaysDrawn, "A ray is one quad each.");
        Repo.SaveShot("places/rays.png", canvas.Read());
    }
}
