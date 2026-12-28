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
        ("rimstone", Tiles.RimstoneWall, Tiles.RimstoneTin, Tiles.RimstoneGround), ("basalt", Tiles.BasaltWall, Tiles.BasaltCopper, Tiles.Ash), ("saltstone", Tiles.SaltstoneWall, Tiles.SaltstoneWall, Tiles.DriftSand),
        ("slate", Tiles.SlateWall, Tiles.SlateWall, Tiles.SlateGround), ("deeprock", Tiles.DeeprockWall, Tiles.DeeprockWall, Tiles.DeeprockGround),
        ("columns", Tiles.ColumnWall, Tiles.ColumnWall, Tiles.Ash), ("sandstone", Tiles.SandstoneWall, Tiles.SandstoneWall, Tiles.SandstoneGround), ("white-marble", Tiles.WhiteMarbleWall, Tiles.WhiteMarbleWall, Tiles.WhiteMarble),
        ("rose-marble", Tiles.RoseMarbleWall, Tiles.RoseMarbleWall, Tiles.RoseMarble), ("turfrock", Tiles.TurfrockWall, Tiles.TurfrockWall, Tiles.SkyGrass),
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
