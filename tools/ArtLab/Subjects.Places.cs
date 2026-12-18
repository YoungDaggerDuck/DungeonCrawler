// The natural places as the game shows them (decisions 0070 to 0076), for the owner to judge: each place a screen of the
// first seed from 1 that holds all five, and the three ways a place under the sky may end (the plan's §1, the owner's
// question) beside the two references of places out of doors. The hub is Subjects.cs; the sheets are written by
// Lab.Report.cs as places.png and place-edges.png.
//
// The lab has no window, so it lights these screens itself with the game's own light field (Rendering/LightField.cs):
// the day on ground open to the sky, and the stamps of what gives light (the pond's lilies, torches, glowcaps), each
// pixel of the overview's picture multiplied by the light the screen shows there. Rays and halos are the window's, and
// are left to the film.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace ArtLab;

public static partial class Subjects
{
    /// <summary>The natural places, a kind each, in the order of the table.</summary>
    public static readonly string[] PlaceKinds = ["glade", "pond", "meadow", "grove", "skywell"];

    /// <summary>The first seed from 1 whose plan places all five natural places within five plots of the start.</summary>
    public static int SeedWithEveryPlace()
    {
        for (int seed = 1; ; seed++)
        {
            var plan = new Plan(seed);
            var kinds = plan.PlacedIn(-320, -320, 319, 319).Select(l => plan.Structures.All[l.Kind].Kind.Name).ToHashSet();
            if (PlaceKinds.All(kinds.Contains)) return seed;
        }
    }

    /// <summary>Each natural place as the game shows it, lit by the day and its own lights: the nearest of each kind to the start.</summary>
    public static List<(string Name, PixelCanvas Picture)> Places()
    {
        var art = new ArtLibrary();
        int seed = SeedWithEveryPlace();
        var plan = new Plan(seed);
        var screens = new List<(string, PixelCanvas)>();
        foreach (string kind in PlaceKinds)
        {
            int index = plan.Structures.IndexOf(kind);
            Laid laid = plan.PlacedIn(-320, -320, 319, 319).Where(l => l.Kind == index).MinBy(l => Math.Abs(l.X) + Math.Abs(l.Y))!;
            (int x, int y) = laid.Middle;
            int wide = Math.Max(ScreenWide, laid.Width + 8), high = Math.Max(ScreenHigh, laid.Height + 6);
            screens.Add(($"{plan.Structures.All[laid.Kind].Kind.Title} ({kind}), seed {seed}, at ({laid.X}, {laid.Y}), {laid.Width} by {laid.Height}",
                LitScreen(plan, art, x, y, wide, high)));
        }
        return screens;
    }

    /// <summary>The three edges a meadow may have (the plan's §1): the tables of each, the game's own first.</summary>
    public static (string Name, WorldTables Tables)[] Edges()
    {
        StructureKind meadow = Game.Content.Structures.All.First(k => k.Name == "meadow");
        RingedRule ringed = meadow.Ringed!;
        // Without its fringe of grass a meadow has none of what is strewn there.
        RingStrewn[] inTheSky = [.. ringed.Strewn.Where(l => l.On != ringed.Bands[0].Letter)];
        WorldTables With(StructureKind changed) => WorldTables.Game with { Structures = [.. Game.Content.Structures.All.Select(k => k.Name == "meadow" ? changed : k)] };
        return
        [
            ("a fringe of grass, the game's: day falls off over three tiles of grass, the rock beyond unlit", WorldTables.Game),
            ("black tops: the sky runs to the rock, the same rule without its first band, three tiles less round",
                With(meadow with { Ringed = ringed with { Smallest = ringed.Smallest - 3, Largest = ringed.Largest - 3, Bands = [.. ringed.Bands.Skip(1)], Strewn = inTheSky } })),
            ("turfed rock: a band of rock with turf on its top round the sky, two tiles less round",
                With(meadow with
                {
                    Legend = [.. meadow.Legend, new StructureLetter { Letter = '9', Wall = "turfrock-wall" }],
                    Ringed = ringed with { Smallest = ringed.Smallest - 2, Largest = ringed.Largest - 2, Bands = [new RingBand('9', 1), .. ringed.Bands.Skip(1)], Strewn = inTheSky },
                })),
        ];
    }

    /// <summary>
    /// The owner's question, how a place under the sky ends (step 16): first the owner's two pictures where they end, a
    /// screen of the game's size from each (the first runs its grass into the dark, the second has rock close round), and
    /// the study whole; then a meadow's north edge and its middle, each of the three ways, lit as the game lights them;
    /// then the owner's edges and the study's as the lab measures them, and the two references of places out of doors (02
    /// and 05), as the art lab's parts hold them.
    /// </summary>
    public static List<(string Name, PixelCanvas Picture)> PlaceEdges()
    {
        var art = new ArtLibrary();
        var screens = new List<(string, PixelCanvas)>();
        PixelCanvas Part(string name) => Png.Read(PathOf("docs", "art", "references", "parts", name + ".png"));
        // Shown, not matched (decision 0077): windows of the owner's whole pictures, already halved to art pixels.
        screens.Add(("the owner's first picture, its north edge: the grass dims and runs into the dark, the cave beyond", Window(Part("owner-whole-overall"), 100, 0, ScreenWide * TS, ScreenHigh * TS)));
        screens.Add(("the owner's second picture, its west and south edges: rock close round", Window(Part("owner-whole-colour"), 16, 4, ScreenWide * TS, ScreenHigh * TS)));
        screens.Add(("the study whole (other people's work, for study only): rock close round, the light in shafts and pools", Part("scene-dark-forest")));
        foreach ((string name, WorldTables tables) in Edges())
        {
            Laid? meadow = null;
            Plan? plan = null;
            for (int seed = 1; meadow == null; seed++)
            {
                plan = new Plan(seed, tables);
                int index = plan.Structures.IndexOf("meadow");
                meadow = plan.PlacedIn(-320, -320, 319, 319).Where(l => l.Kind == index).MinBy(l => Math.Abs(l.X) + Math.Abs(l.Y));
            }
            (int x, int y) = meadow.Middle;
            screens.Add(($"{name}: its north edge (seed {plan!.Seed})", LitScreen(plan, art, x, meadow.Y + 5, ScreenWide, ScreenHigh)));
            screens.Add(($"the same, its middle", LitScreen(plan, art, x, y, ScreenWide, ScreenHigh)));
        }
        // The owner's own edges and the study's as the lab measures their light (pool-contrast, shade-hue).
        foreach ((string part, string what) in new[] { ("owner-edge-a", "the owner's edge as the lab measures it, their first picture"), ("owner-edge-b", "and their second") })
            screens.Add((what, Part(part)));
        screens.Add(("the study's edge (other people's work, for study only)", Part("study-edge")));
        foreach (string reference in new[] { "scene-forest-ruins", "scene-lit-meadow" })
            screens.Add(($"the reference {reference} (other people's work, for study only)", Part(reference)));
        return screens;
    }

    // A window of a picture, its corner at (x, y), clamped inside it.
    static PixelCanvas Window(PixelCanvas picture, int x, int y, int width, int height)
    {
        (width, height) = (Math.Min(width, picture.Width), Math.Min(height, picture.Height));
        (x, y) = (Math.Clamp(x, 0, picture.Width - width), Math.Clamp(y, 0, picture.Height - height));
        var window = new PixelCanvas(width, height);
        for (int j = 0; j < height; j++)
            for (int i = 0; i < width; i++)
                window.SetPixel(i, j, picture.GetPixel(x + i, y + j));
        return window;
    }

    /// <summary>
    /// The meadow's light (decision 0085) beside the owner's study of it: the north rim of the first meadow found, where
    /// the rays stand and land in their pools; a screen a little in from it, where trees cast their dappled shade; its
    /// middle under the passing day; and the study (another game's picture, kept for its light: for study only).
    /// </summary>
    public static List<(string Name, PixelCanvas Picture)> LightScreens()
    {
        var art = new ArtLibrary();
        Laid? meadow = null;
        Plan? plan = null;
        for (int seed = 1; meadow == null; seed++)
        {
            plan = new Plan(seed);
            int index = plan.Structures.IndexOf("meadow");
            meadow = plan.PlacedIn(-320, -320, 319, 319).Where(l => l.Kind == index).MinBy(l => Math.Abs(l.X) + Math.Abs(l.Y));
        }
        (int x, int y) = meadow.Middle;
        return
        [
            ($"ours: a meadow's north rim (seed {plan!.Seed}): shafts, the pools they land in, the green shade under the rim", LitScreen(plan, art, x, meadow.Y + 6, ScreenWide, ScreenHigh)),
            ("ours: in from the rim, the trees' dappled shade", LitScreen(plan, art, x - 6, meadow.Y + 12, ScreenWide, ScreenHigh)),
            ("ours: its middle, under the passing day", LitScreen(plan, art, x, y, ScreenWide, ScreenHigh)),
            ("the study (other people's work, for study only)", Png.Read(PathOf("docs", "art", "references", "parts", "scene-dark-forest.png"))),
            ("the study's lit ground", Png.Read(PathOf("docs", "art", "references", "parts", "study-ground-lit.png"))),
            ("its edge", Png.Read(PathOf("docs", "art", "references", "parts", "study-edge.png"))),
            ("a warm halo", Png.Read(PathOf("docs", "art", "references", "parts", "study-halo.png"))),
            ("its shafts", Png.Read(PathOf("docs", "art", "references", "parts", "study-shafts.png"))),
        ];
    }

    /// <summary>
    /// A screen of real world round a tile, painted by the overview's painter and lit by the game's own light field: the
    /// day on ground open to the sky and the stamps of the lights near, each pixel multiplied by the light shown there.
    /// </summary>
    public static PixelCanvas LitScreen(Plan plan, ArtLibrary art, int x, int y, int wide, int high, World? made = null)
    {
        int tx = x - wide / 2, ty = y - high / 2, margin = WorldRenderer.LightMargin + 8;
        World world = made ?? new World(plan.Seed);
        for (int cy = Num.FloorDiv(ty - margin, Chunk.Size); cy <= Num.FloorDiv(ty + high + margin, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(tx - margin, Chunk.Size); cx <= Num.FloorDiv(tx + wide + margin, Chunk.Size); cx++)
                if (world.GetChunk(cx, cy) == null) world.AddChunk(ChunkGen.Make(plan, cx, cy));
        PixelCanvas picture = Overview.Paint(world, art, tx, ty, wide, high);
        return Lit(world, picture, tx, ty, wide, high);
    }

    /// <summary>An overview's picture of tiles from (tx, ty), lit as the game lights it.</summary>
    public static PixelCanvas Lit(World world, PixelCanvas picture, int tx, int ty, int wide, int high)
    {
        int m = WorldRenderer.LightMargin;
        var light = new LightField();
        light.Begin(world, tx - m, ty - m - 1, wide + 2 * m, high + 2 * m + 2);
        light.AddDaylight(0);
        for (int sy = ty - m - 8; sy < ty + high + m + 8; sy++)
            for (int sx = tx - m - 8; sx < tx + wide + m + 8; sx++)
            {
                ushort obj = world.GetTile(TileLayer.Object, sx, sy);
                if (obj == Tiles.None || Tiles.Of(obj).Light is not { } kind) continue;
                var stamp = new LightStamp();
                stamp.Make(world, sx + 0.5, sy + 0.5, Math.Min(kind.Reach, WorldRenderer.FurthestReach));
                light.Add(stamp, kind.Colour, 1);
            }
        light.Finish();
        var lit = new PixelCanvas(picture.Width, picture.Height);
        for (int py = 0; py < picture.Height; py++)
            for (int px = 0; px < picture.Width; px++)
            {
                Rgba c = picture.GetPixel(px, py);
                Rgba l = light.ShownAt(tx + (px + 0.5) / TS, ty + (py - Look.TopRise + 0.5) / TS);
                lit.SetPixel(px, py, new Rgba((byte)Rgba.Mul255(c.R, l.R), (byte)Rgba.Mul255(c.G, l.G), (byte)Rgba.Mul255(c.B, l.B), c.A));
            }
        // The rays of the day and the pools they land in, added as the renderer adds them (decision 0085), at the
        // strength of their breath's middle. (Motes are single pixels that come and go; a still has none.)
        var art = new ArtLibrary();
        lit.Blend = BlendMode.Lighter;
        for (int ry = ty - 2; ry < ty + high + 6; ry++)
            for (int rx = tx - 3; rx < tx + wide + 3; rx++)
            {
                if (!Tiles.IsSky[world.GetTile(TileLayer.Ground, rx, ry)] || Tiles.IsSky[world.GetTile(TileLayer.Ground, rx, ry - 1)] || !ChunkBaker.HasRay(rx, ry)) continue;
                int length = WorldRenderer.RayShortest + 2 * Hash.Below(rx, ry, 0x5A7B, (WorldRenderer.RayLongest - WorldRenderer.RayShortest) / 2 + 1), width = WorldRenderer.RayNarrowest + 2 * Hash.Below(rx, ry, 0x5A7C, 4);
                PixelCanvas ray = art.Ray(length, width, WorldRenderer.RayColour);
                int footX = (rx - tx) * TS + TS / 2, footY = (ry - ty) * TS + TS / 2;
                lit.Alpha = 0.75;
                lit.DrawImage(ray, footX - (ray.Width / 2 - width / 2) - ray.Width / 2, footY - ray.Height / 2 - ray.Height / 2);
                int poolWide = (WorldRenderer.PoolNarrowest + 4 * Hash.Below(rx, ry, 0x5A7F, 5)) & ~1;
                PixelCanvas pool = art.Pool(poolWide, poolWide * 5 / 8 & ~1, WorldRenderer.PoolColour);
                lit.DrawImage(pool, footX + 6 - pool.Width / 2, footY + TS + 2 - pool.Height / 2);
            }
        lit.Alpha = 1;
        lit.Blend = BlendMode.SourceOver;
        return lit;
    }
}
