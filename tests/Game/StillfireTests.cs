// Basalt that stands in columns (decision 0172): the place the owner chose of the mock-ups (tools/mockups/borderland.py) laid with the game's own tiles as the mock-up tells it (tools/mockups/stages/basalt.tiles), drawn by the game itself, and
// saved beside it to build/shots/stillfire/ to be looked at.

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

public static class StillfireTests
{
    const int TS = World.TS;

    /// <summary>The mock-up's place as a world, its edge run on for some tiles, and how large it is.</summary>
    static (World World, int Wide, int High) Stage()
    {
        string[] lines = File.ReadAllLines(Path.Combine(Repo.Root, "tools", "mockups", "stages", "basalt.tiles"));
        int high = Array.IndexOf(lines, ""), wide = lines[0].Length;
        string[] what = lines[..high], green = lines[(high + 1)..(2 * high + 1)], hot = lines[(2 * high + 2)..(3 * high + 2)], things = lines[(3 * high + 3)..];
        var world = new World(5);
        for (int cy = -1; cy <= high / Chunk.Size + 1; cy++)
            for (int cx = -1; cx <= wide / Chunk.Size + 1; cx++) world.AddChunk(new Chunk(cx, cy));
        for (int y = -Chunk.Size; y < (high / Chunk.Size + 2) * Chunk.Size; y++)
            for (int x = -Chunk.Size; x < (wide / Chunk.Size + 2) * Chunk.Size; x++)
            {
                (int fx, int fy) = (Math.Clamp(x, 0, wide - 1), Math.Clamp(y, 0, high - 1));
                char c = what[fy][fx];
                byte State(int under) => (byte)(green[fy][fx] - '0' | (hot[fy][fx] - '0') << 3 | under << 6);
                (ushort ground, byte groundState, ushort wall, byte wallState) = c switch
                {
                    'k' => (Tiles.Loam, (byte)0, Tiles.MossrockWall, (byte)0),
                    'b' => (Tiles.Ash, (byte)0, Tiles.BasaltWall, (byte)0),
                    'j' => (Tiles.Loam, (byte)0, Tiles.None, (byte)0),
                    'h' => (Tiles.Ash, (byte)0, Tiles.None, (byte)0),
                    'P' => (Tiles.ColumnGround, State(0), Tiles.None, (byte)0),
                    'Q' => (Tiles.ColumnGround, State(1), Tiles.None, (byte)0),
                    _ => (Tiles.ColumnGround, State(1), Tiles.ColumnWall, State(0)),
                };
                world.SetTile(TileLayer.Ground, x, y, ground, groundState);
                if (wall != Tiles.None) world.SetTile(TileLayer.Wall, x, y, wall, wallState);
            }
        foreach (string thing in things)
        {
            string[] said = thing.Split(' ');
            (bool embers, double moss, double x, double y) = (said[1] == "1", double.Parse(said[2]), double.Parse(said[3]), double.Parse(said[4]));
            ushort kind = (said[0], embers) switch { ("great", false) => Tiles.GreatColumns, ("great", true) => Tiles.GreatEmbers, ("stand", false) => Tiles.ColumnStand, ("stand", true) => Tiles.EmberStand, (_, false) => Tiles.ColumnStub, _ => Tiles.EmberStub };
            Lay(world, kind, (int)Math.Round(x - Tiles.Of(kind).Wide / 2.0), (int)Math.Round(y) - 1, moss < 0.25 ? 0 : moss < 0.7 ? 1 : 2);
        }
        return (world, wide, high);
    }

    /// <summary>Sets down a thing of columns, by the west end of its front row, so green.</summary>
    static void Lay(World world, ushort kind, int west, int front, int green)
    {
        for (int north = 0; north < Tiles.Of(kind).Deep; north++)
            for (int east = 0; east < Tiles.Of(kind).Wide; east++) world.SetTile(TileLayer.Object, west + east, front - north, kind, Tiles.PartState(kind, east, north, green));
    }

    static PixelCanvas Drawn(Renderer2D renderer, WorldRenderer drawn, int wide, int high, int s, double clock, ReadOnlySpan<Mover> movers, ReadOnlySpan<MovingLight> lights)
    {
        var view = new View(wide * TS * s, high * TS * s, s, 0, 0);
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        renderer.Begin(canvas);
        drawn.Draw(view, clock, movers, lights);
        renderer.End();
        return canvas.Read();
    }

    [GpuTest]
    public static void ThePlaceTheOwnerChoseAsTheGameDrawsIt(Renderer2D renderer)
    {
        (World world, int wide, int high) = Stage();
        foreach ((int x, int y, ushort kind) in new[] { (16, 18, Tiles.GoldFern), (15, 19, Tiles.Fern), (5, 20, Tiles.GoldFern), (17, 26, Tiles.GoldFern), (18, 27, Tiles.GoldFern), (4, 28, Tiles.GoldFern), (13, 31, Tiles.GoldFern), (17, 22, Tiles.AmberCaps),
            (5, 25, Tiles.AmberCaps), (9, 27, Tiles.AmberCaps), (16, 27, Tiles.AmberCaps), (9, 34, Tiles.AmberCaps), (14, 7, Tiles.Glowcap), (9, 9, Tiles.Glowcap), (18, 10, Tiles.Glowcap), (22, 13, Tiles.Glowcap) })
            if (!world.IsWall(x, y) && world.GetTile(TileLayer.Object, x, y) == Tiles.None) world.SetTile(TileLayer.Object, x, y, kind);
        var art = new ArtLibrary();
        Picture you = art.Figure(FigureLook.Player, Heading.West);
        Mover[] movers = [new Mover { Picture = you.Colour, OriginX = you.OriginX, OriginY = you.OriginY, X = 246, Y = 476, Order = WorldRenderer.PlayerOrder, ShadowWidth = 10 }];
        MovingLight[] lights = [new MovingLight { X = 246, Y = 470, Reach = 7.5, Colour = new Rgba(255, 214, 160), Strength = 1 }];
        using var plain = new WorldRenderer(world, renderer, art) { Lit = false };
        Repo.SaveShot("stillfire/01-unlit.png", Pixels.Enlarged(Drawn(renderer, plain, wide, high, 1, 2, movers, []), 3));
        using var lit = new WorldRenderer(world, renderer, art);
        Repo.SaveShot("stillfire/02-lit.png", Pixels.Enlarged(Drawn(renderer, lit, wide, high, 1, 2, movers, lights), 3));
        Check.That(lit.StampsMade > 0, "What glows between the columns lights the ground round it.");
    }

    /// <summary>Where near home a world has the most of a border's own rock and floor with both lands' floors beside it, looked for some tiles apart.</summary>
    public static (int X, int Y) MostOfIt(Plan plan, int within, int reach = 22)
    {
        (int X, int Y) best = default;
        double most = -1;
        for (int y = -within; y <= within; y += 8)
            for (int x = -within; x <= within; x += 8)
            {
                if (plan.Map.At(x, y).Border == 0) continue;
                int own = 0, first = 0, second = 0;
                for (int dy = -reach; dy <= reach; dy += 4)
                    for (int dx = -reach; dx <= reach; dx += 4)
                    {
                        BiomeAt at = plan.Map.At(x + dx, y + dy);
                        if (at.Zone < 2) { own -= 2; continue; }
                        if (at.Border != 0) own++;
                        else if (at.On == plan.Rules.IndexOf("mossdeep")) first++;
                        else second++;
                    }
                double good = own + 1.5 * Math.Min(first, second) - Math.Sqrt((double)x * x + (double)y * y) / 60;
                if (good > most) (most, best) = (good, (x, y));
            }
        return best;
    }

    /// <summary>A world with what generation makes of a stretch of ground, some torches set in it as a player would.</summary>
    public static World Stretch(Plan plan, int x0, int y0, int wide, int high, int apart = 11)
    {
        var world = new World(plan.Seed);
        for (int cy = Num.FloorDiv(y0 - 20, Chunk.Size); cy <= Num.FloorDiv(y0 + high + 20, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(x0 - 20, Chunk.Size); cx <= Num.FloorDiv(x0 + wide + 20, Chunk.Size); cx++) world.AddChunk(ChunkGen.Make(plan, cx, cy));
        if (apart == 0) return world;
        for (int y = y0 + 4; y < y0 + high; y += apart)
            for (int x = x0 + 4 + (y / apart % 2) * apart / 2; x < x0 + wide; x += apart)
                for (int r = 0; r < 4; r++)
                    if (!world.IsWall(x + r, y) && world.GetTile(TileLayer.Object, x + r, y) == Tiles.None && !Tiles.NoFooting(world.GetTile(TileLayer.Ground, x + r, y)))
                    {
                        world.SetTile(TileLayer.Object, x + r, y, Tiles.Torch);
                        break;
                    }
        return world;
    }

    [GpuTest]
    public static void AStretchOfTheBorderInThreeWorlds(Renderer2D renderer)
    {
        const int wide = 72, high = 46;
        var art = new ArtLibrary();
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var plan = new Plan(seed);
            (int x, int y) = MostOfIt(plan, 360);
            (int x0, int y0) = (x - wide / 2, y - high / 2);
            World world = Stretch(plan, x0, y0, wide, high);
            Console.WriteLine($"    seed {seed}: at ({x}, {y})");
            Repo.SaveShot($"stillfire/border-{seed}-unlit.png", Overview.Paint(world, art, x0, y0, wide, high));
            using var lit = new WorldRenderer(world, renderer, art);
            var view = new View(wide * TS, high * TS, 1, x0 * TS, y0 * TS);
            using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
            renderer.Begin(canvas);
            lit.Draw(view, 2, [], []);
            renderer.End();
            Repo.SaveShot($"stillfire/border-{seed}.png", canvas.Read());
        }
    }
}
