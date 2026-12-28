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
}
