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
}
