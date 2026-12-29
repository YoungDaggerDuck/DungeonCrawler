// Rock that knows which way each pixel of it faces (decision 0190): its picture and its relief, seen without a window. The pictures are saved to build/shots/walls/.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class ReliefTests
{
    const int TS = World.TS;

    // The lab's own room (tools/mockups/relief): R rock, O rock with ore in it, F floor.
    public static readonly string[] Room =
    [
        "RRRRRRRRRRRRRRRRRRRRR",
        "RRRRRRRORRRRRRRRRRRRR",
        "RRRRRROOORRRRRRRRRRRR",
        "RRRRROOORRFFFFFRRRRRR",
        "RRRRFFFFFFFFFFFFRRRRR",
        "RRRFFFFFFFFFFFFFFOORR",
        "RRRFFFFFFFFFFFFFFFOOR",
        "RRFFFFFFROOFFFFFFFOOR",
        "ROFFFFFFRROFFFFFFFFRR",
        "ROFFFFFFFFFFFFFFFFFRR",
        "RRRFFFFFFFFFFFOFFFFRR",
        "RRRFFFFFFFFFFFFFFFRRR",
        "RRRRFFFFFFFFFFFFFFRRR",
        "RRRRRRFFFFFFFFFFRRRRR",
        "RRRRRRRROOORRRRRRRRRR",
        "RRRRRRRRRORRRRRRRRRRR",
        "RRRRRRRRRRRRRRRRRRRRR",
    ];

    public static readonly (string Name, ushort Rock, ushort Ore, ushort Floor)[] Rocks =
    [
        ("stone", Tiles.StoneWall, Tiles.StoneCopper, Tiles.StoneGround), ("dirt", Tiles.EarthWall, Tiles.StoneCopper, Tiles.EarthGround), ("mossrock", Tiles.MossrockWall, Tiles.MossrockCopper, Tiles.Loam),
        ("rimstone", Tiles.RimstoneWall, Tiles.RimstoneTin, Tiles.RimstoneGround), ("coal", Tiles.RimstoneWall, Tiles.RimstoneCoal, Tiles.RimstoneGround), ("iron", Tiles.SlateWall, Tiles.SlateIron, Tiles.SlateGround), ("lodestone", Tiles.SlateWall, Tiles.SlateLode, Tiles.SlateGround), ("ruby", Tiles.DeeprockWall, Tiles.GemWallFirst, Tiles.DeeprockGround), ("emerald", Tiles.DeeprockWall, (ushort)(Tiles.GemWallFirst + 2), Tiles.DeeprockGround), ("moonstone", Tiles.DeeprockWall, (ushort)(Tiles.GemWallFirst + 6), Tiles.DeeprockGround), ("basalt", Tiles.BasaltWall, Tiles.BasaltCopper, Tiles.Ash), ("saltstone", Tiles.SaltstoneWall, Tiles.SaltstoneWall, Tiles.DriftSand),
        ("slate", Tiles.SlateWall, Tiles.SlateWall, Tiles.SlateGround), ("deeprock", Tiles.DeeprockWall, Tiles.DeeprockWall, Tiles.DeeprockGround),
        ("columns", Tiles.ColumnWall, Tiles.ColumnWall, Tiles.Ash), ("sandstone", Tiles.SandstoneWall, Tiles.SandstoneWall, Tiles.SandstoneGround), ("white-marble", Tiles.WhiteMarbleWall, Tiles.WhiteMarbleWall, Tiles.WhiteMarble),
        ("rose-marble", Tiles.RoseMarbleWall, Tiles.RoseMarbleWall, Tiles.RoseMarble), ("turf-earth", Tiles.TurfEarthWall, Tiles.TurfEarthWall, Tiles.SkyGrass), ("turf-cobbles", Tiles.TurfCobbleWall, Tiles.TurfCobbleWall, Tiles.SkyGrass), ("turf-blocks", Tiles.TurfBlockWall, Tiles.TurfBlockWall, Tiles.SkyGrass),
        ("navy-marble", Tiles.NavyMarbleWall, Tiles.NavyMarbleWall, Tiles.NavyMarble), ("slate-shells", Tiles.SlateWall, Tiles.ShellWall, Tiles.SlateGround), ("slate-opal", Tiles.SlateWall, Tiles.OpalShellWall, Tiles.SlateGround),
        ("deeprock-crystals", Tiles.DeeprockWall, Tiles.CrystalWallFirst, Tiles.DeeprockGround), ("deeprock-crystals-2", Tiles.DeeprockWall, Tiles.CrystalWallFirst + 2, Tiles.DeeprockGround),
        ("castle", Tiles.CastleWall, Tiles.CastleWall, Tiles.StoneGround), ("timber", Tiles.TimberWall, Tiles.TimberWall, Tiles.EarthGround), ("stonewood", Tiles.StonewoodWall, Tiles.StonewoodWall, Tiles.SlateGround),
        ("temple", Tiles.TempleWall, Tiles.TempleWall, Tiles.Loam),
    ];

    public static World Cave(int rock)
    {
        World world = new TextMap([.. Room.Select(r => new string(',', r.Length))]).ToWorld();
        for (int y = 0; y < Room.Length; y++)
            for (int x = 0; x < Room[y].Length; x++)
            {
                world.SetTile(TileLayer.Ground, x, y, Rocks[rock].Floor);
                world.SetTile(TileLayer.Wall, x, y, Room[y][x] switch { 'R' => Rocks[rock].Rock, 'O' => Rocks[rock].Ore, _ => Tiles.None });
            }
        return world;
    }

    // A house, as somebody builds one: walls a tile thick.
    static readonly string[] house =
    [
        "FFFFFFFFFFFF",
        "FFFFFFFFFFFF",
        "FFRRRRRRRRFF",
        "FFRFFFFFFRFF",
        "FFRFFFFFFRFF",
        "FFRRRFFRRRFF",
        "FFFFFFFFFFFF",
        "FFFFFFFFFFFF",
    ];

    [Test]
    public static void EveryBuiltWallInPlainLight()
    {
        var art = new ArtLibrary();
        foreach ((string name, ushort wall, ushort floor) in new (string, ushort, ushort)[]
            { ("castle", Tiles.CastleWall, Tiles.StoneGround), ("timber", Tiles.TimberWall, Tiles.EarthGround), ("stonewood", Tiles.StonewoodWall, Tiles.SlateGround), ("temple", Tiles.TempleWall, Tiles.Loam) })
        {
            World world = new TextMap([.. house.Select(r => new string(',', r.Length))]).ToWorld();
            for (int y = 0; y < house.Length; y++)
                for (int x = 0; x < house[y].Length; x++)
                {
                    world.SetTile(TileLayer.Ground, x, y, floor);
                    if (house[y][x] == 'R') world.SetTile(TileLayer.Wall, x, y, wall);
                }
            PixelCanvas picture = Overview.Paint(world, art, 0, 0, house[0].Length, house.Length);
            Repo.SaveShot($"walls/built-{name}.png", picture);
            Check.That(picture.Width == house[0].Length * TS, "The house is painted.");
        }
    }

    [Test]
    public static void EveryRockInPlainLight()
    {
        var art = new ArtLibrary();
        for (int k = 0; k < Rocks.Length; k++)
        {
            PixelCanvas picture = Overview.Paint(Cave(k), art, 0, 0, Room[0].Length, Room.Length);
            Repo.SaveShot($"walls/plain-{Rocks[k].Name}.png", picture);
            Check.That(picture.Width == Room[0].Length * TS, "The cave is painted.");
        }
    }

    // The same caves by the light of three torches, as the window shows them, a whole cave in a picture.
    [GpuTest]
    public static void EveryRockByTorchlight(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        string[]? wanted = Environment.GetEnvironmentVariable("SANDBOX_ROCKS")?.Split(',');
        for (int k = 0; k < Rocks.Length; k++)
        {
            if (wanted != null && !wanted.Contains(Rocks[k].Name)) continue;
            World world = Cave(k);
            foreach ((int x, int y) in new[] { (5, 5), (12, 4), (12, 11) }) world.SetTile(TileLayer.Object, x, y, Tiles.Torch);
            const int wide = 21 * TS, high = 17 * TS;
            using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
            using var drawn = new WorldRenderer(world, renderer, art);
            renderer.Begin(canvas);
            drawn.Draw(new View(wide, high, 1, 0, 0), 3.4, []);
            renderer.End();
            Repo.SaveShot($"walls/torch-{Rocks[k].Name}.png", canvas.Read());
            Check.That(drawn.WallTilesLit > 0, "Walls are lit pixel by pixel.");
        }
    }

    // Rock that stands alone, in pairs, in thin walls and in crosses, on its own floor, with torches on every side of it: each piece has a top one can see (TerrainPainter.Thin.cs).
    static readonly string[] LoneRocks =
    [
        "RRRRRRRRRRRRRRRRRRRRRR",
        "RRRRRRRRRRRRRRRRRRRRRR",
        "R....................R",
        "R..R...RR...R....R...R",
        "R...........R...RR...R",
        "R....t.....t....t....R",
        "R..R....RRRR....R....R",
        "R...............RR...R",
        "R..RR.....R..........R",
        "R..RR....RRR...R..R..R",
        "R.....t...R..t.......R",
        "R....................R",
        "RRRRRRRRRRRRRRRRRRRRRR",
    ];

    [GpuTest]
    public static void EveryLoneRockByTorchlight(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        string[]? wanted = Environment.GetEnvironmentVariable("SANDBOX_ROCKS")?.Split(',');
        for (int k = 0; k < Rocks.Length; k++)
        {
            if (wanted != null && !wanted.Contains(Rocks[k].Name)) continue;
            World world = new TextMap([.. LoneRocks.Select(r => new string(',', r.Length))]).ToWorld();
            for (int y = 0; y < LoneRocks.Length; y++)
                for (int x = 0; x < LoneRocks[y].Length; x++)
                {
                    world.SetTile(TileLayer.Ground, x, y, Rocks[k].Floor);
                    if (LoneRocks[y][x] == 'R') world.SetTile(TileLayer.Wall, x, y, Rocks[k].Rock);
                    if (LoneRocks[y][x] == 't') world.SetTile(TileLayer.Object, x, y, Tiles.Torch);
                }
            int wide = LoneRocks[0].Length * TS, high = LoneRocks.Length * TS;
            using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
            using var drawn = new WorldRenderer(world, renderer, art);
            renderer.Begin(canvas);
            drawn.Draw(new View(wide, high, 1, 0, 0), 3.4, []);
            renderer.End();
            PixelCanvas shown = canvas.Read();
            Repo.SaveShot($"walls/lone-{Rocks[k].Name}.png", shown);
            TopsAreLightest(world, shown, Rocks[k].Name);
        }
    }

    // Of every wall in the room that has a front: how light its top is on the screen, its front, and the floor beside it. Which of its pixels are top and which front its relief says.
    static void TopsAreLightest(World world, PixelCanvas shown, string name)
    {
        static double Bright(Rgba c) => 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
        var walls = new PixelCanvas(TS, TerrainPainter.BlockHeight);
        var relief = new ReliefCanvas(TS, TerrainPainter.BlockHeight);
        double tops = 0, fronts = 0, floors = 0, worst = 99, worstFloor = 99;
        int many = 0;
        var low = new List<string>();
        for (int ty = 2; ty < LoneRocks.Length - 1; ty++)
            for (int tx = 1; tx < LoneRocks[0].Length - 1; tx++)
            {
                if (!TerrainPainter.IsFaced(world, tx, ty)) continue;
                TerrainPainter.PaintWalls(world, walls, tx, ty, tx, ty, tx, ty, null, relief);
                double top = 0, front = 0, floor = 0;
                int t = 0, f = 0, g = 0;
                for (int v = 0; v < TerrainPainter.BlockHeight; v++)
                    for (int x = 0; x < TS; x++)
                    {
                        Rgba c = walls.GetPixel(x, v);
                        if (c.A == 0 || c.R + c.G + c.B < 60) continue;
                        double light = Bright(shown.GetPixel(tx * TS + x, ty * TS - Look.TopRise + v));
                        if ((relief.Cells[v * TS + x] & Relief.FrontBit) != 0) (front, f) = (front + light, f + 1);
                        else (top, t) = (top + light, t + 1);
                    }
                // The floor to either side of it and before it, wherever that is lightest.
                foreach ((int dx, int dy) in new[] { (-1, 0), (1, 0), (0, 1), (0, -1) })
                {
                    if (world.IsWall(tx + dx, ty + dy) || world.GetTile(TileLayer.Object, tx + dx, ty + dy) != Tiles.None) continue;
                    double sum = 0;
                    for (int y = 4; y < 12; y++)
                        for (int x = 4; x < 12; x++) sum += Bright(shown.GetPixel((tx + dx) * TS + x, (ty + dy) * TS + y));
                    (floor, g) = (Math.Max(floor, sum / 64), 1);
                }
                if (t < 20 || f < 40 || g == 0 || floor < 60) continue; // (in the dark there is nothing to tell)
                (top, front) = (top / t, front / f);
                (tops, fronts, floors, many) = (tops + top, fronts + front, floors + floor, many + 1);
                (worst, worstFloor) = (Math.Min(worst, top / front), Math.Min(worstFloor, floor / top));
                if (top / front < 1.15) low.Add($"({tx},{ty}) {top / front:0.00}");
            }
        Console.WriteLine($"    {name}: of the floor's light a top has {tops / floors:0.00}, a front {fronts / floors:0.00}; the least by which a top is lighter than its front {worst:0.00}, the floor than a top {worstFloor:0.00} ({many} walls); hardly lighter: {string.Join(' ', low)}");
        if (Tiles.Of(world.GetTile(TileLayer.Wall, 3, 3)).Built) return; // (what is built has a look and a light of its own)
        Check.That(tops > fronts * 1.12, $"By torchlight the top of {name} is lighter than its front ({tops / fronts:0.00} times).");
        Check.That(fronts < floors * 0.8, $"And its front is clearly darker than the floor ({fronts / floors:0.00}).");
        Check.That(worst > 0.9, $"Wherever the torch stands a top is about as light as its front at the least ({worst:0.00}, {name}).");
    }

    // What stands in a cave about one torch, by its light: each lit on the side the torch is on, its shade thrown the other way (WorldRenderer.Sides.cs).
    [GpuTest]
    public static void WhatStandsByTorchlight(Renderer2D renderer)
    {
        string[] names = ["pot-round", "pot-tall", "pot-wide", "chest", "workbench", "furnace", "anvil", "boulder", "tree-stump", "strand-boulder", "black-boulder", "mushrooms"];
        string[] room = [.. Enumerable.Range(0, 15).Select(y => new string([.. Enumerable.Range(0, 21).Select(x => x is 0 or 20 || y is < 2 or > 13 ? 'R' : 'F')]))];
        World world = new TextMap([.. room.Select(r => new string(',', r.Length))]).ToWorld();
        for (int y = 0; y < room.Length; y++)
            for (int x = 0; x < room[y].Length; x++)
            {
                world.SetTile(TileLayer.Ground, x, y, Tiles.StoneGround);
                world.SetTile(TileLayer.Wall, x, y, room[y][x] == 'R' ? Tiles.StoneWall : Tiles.None);
            }
        world.SetTile(TileLayer.Object, 10, 8, Tiles.Torch);
        ushort[] kinds = [.. names.Select(Tiles.Named).OfType<TileKind>().Select(t => t.Id), .. Enumerable.Range(0, 15).Select(k => (ushort)(Tiles.LumpFirst + k))];
        (int X, int Y)[] places = [.. Enumerable.Range(0, 13).SelectMany(y => Enumerable.Range(1, 19).Select(x => (x, y))).Where(p => p.y >= 3 && (p.x + p.y) % 2 == 0 && Math.Max(Math.Abs(p.x - 10), Math.Abs(p.y - 8)) is >= 2 and <= 6)
            .OrderBy(p => Hash.Bits(p.x, p.y, 77))];
        for (int k = 0; k < Math.Min(places.Length, kinds.Length * 2); k++) world.SetTile(TileLayer.Object, places[k].X, places[k].Y, kinds[k % kinds.Length]);
        const int wide = 21 * TS, high = 15 * TS;
        using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
        using var drawn = new WorldRenderer(world, renderer, new ArtLibrary());
        renderer.Begin(canvas);
        drawn.Draw(new View(wide, high, 1, 0, 0), 3.4, []);
        renderer.End();
        Repo.SaveShot("walls/things-by-torch.png", canvas.Read());
        Console.WriteLine($"    {drawn.SidesLit} things lit from a side, {drawn.ShadesThrown} shades thrown");
        Check.That(drawn.SidesLit > 10 && drawn.ShadesThrown > 10, "What stands about a torch is lit from its side and throws its shade away from it.");
    }
}
