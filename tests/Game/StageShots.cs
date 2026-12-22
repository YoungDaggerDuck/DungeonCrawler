// Rooms for mock-ups to be staged in, painted by the game itself, unlit, one pixel to an art pixel: build/shots/stages/. Each is
// eight tiles by seven, two rows of its rock at the top, with what lies there. tools/mockups/look_slimes.py plays on them.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class StageShots
{
    static void Stage(ArtLibrary art, string name, ushort wall, ushort ground, params (int X, int Y, ushort Kind)[] things)
    {
        var world = new World(5);
        for (int cy = -1; cy <= 1; cy++)
            for (int cx = -1; cx <= 1; cx++)
            {
                var chunk = new Chunk(cx, cy);
                Array.Fill(chunk.Tiles(TileLayer.Ground), ground);
                world.AddChunk(chunk);
            }
        if (wall != Tiles.None)
            for (int y = -6; y <= 1; y++)
                for (int x = -6; x <= 14; x++) world.SetTile(TileLayer.Wall, x, y, wall);
        foreach ((int x, int y, ushort kind) in things) world.SetTile(Tiles.Of(kind).Layer, x, y, kind);
        PixelCanvas picture = Overview.Paint(world, art, 0, 0, 8, 7);
        Repo.SaveShot($"stages/{name}.png", picture);
        Check.That(picture.Width == 8 * World.TS && picture.Height == 7 * World.TS + Look.TopRise, $"The stage '{name}' is painted.");
    }

    /// <summary>The larger rooms, written as text maps beside the mock-ups that stand in them (tools/mockups/stages/): `look_ruins.py`, `look_temple.py`.</summary>
    [Test]
    public static void TheCavesPlacesAreStagedIn()
    {
        var art = new ArtLibrary();
        foreach (string file in Directory.GetFiles(Path.Combine(Repo.Root, "tools", "mockups", "stages"), "*.txt").Order(StringComparer.Ordinal))
        {
            // Its edge runs on for a few tiles, so that rock at the edge of the picture is rock beyond it too.
            string[] rows = File.ReadAllLines(file);
            const int past = 4;
            string[] wide = [.. rows.Select(row => new string(row[0], past) + row + new string(row[^1], past))];
            World world = new TextMap([.. Enumerable.Repeat(wide[0], past), .. wide, .. Enumerable.Repeat(wide[^1], past)]).ToWorld();
            PixelCanvas picture = Overview.Paint(world, art, past, past, rows[0].Length, rows.Length);
            Repo.SaveShot($"stages/{Path.GetFileNameWithoutExtension(file)}.png", picture);
            Check.That(picture.Width == rows[0].Length * World.TS, $"The cave '{file}' is painted.");
        }
    }

    /// <summary>Things of the game as they are drawn, for a mock-up to stand among its own (`sprites/name.originX.originY.png`, and what glows of them).</summary>
    [Test]
    public static void ThingsMockUpsStandAmong()
    {
        var art = new ArtLibrary();
        foreach ((string name, ushort kind, int designs) in new[] { ("glowcap", Tiles.Glowcap, 4), ("torch", Tiles.Torch, 1), ("fern", Tiles.Fern, 3), ("boulder", Tiles.Boulder, 4), ("workbench", Tiles.Workbench, 1) })
            for (int i = 0; i < designs; i++)
            {
                Picture picture = art.Object(kind, ObjectArt.PictureAt(kind, i * 3, i * 7, 0));
                Repo.SaveShot($"sprites/{name}-{i}.{picture.OriginX}.{picture.OriginY}.png", picture.Colour);
                if (picture.Glow is { } glow) Repo.SaveShot($"sprites/{name}-{i}-glow.{picture.OriginX}.{picture.OriginY}.png", glow);
            }
        Check.That(File.Exists(Repo.PathOf("build", "shots", "sprites")) || Directory.Exists(Repo.PathOf("build", "shots", "sprites")), "The things are painted.");
    }

    [Test]
    public static void TheRoomsMockUpsAreStagedIn()
    {
        var art = new ArtLibrary();
        Stage(art, "hollows", Tiles.EarthWall, Tiles.EarthGround, (1, 2, Tiles.Roots), (6, 2, Tiles.LooseStones), (7, 2, Tiles.EarthWall));
        Stage(art, "meadow", Tiles.None, Tiles.SkyGrass, (0, 1, Tiles.LeafTree), (7, 1, Tiles.WhiteFlowers), (6, 0, Tiles.Flowers), (3, 0, Tiles.Boulder), (0, 6, Tiles.WhiteFlowers));
        Stage(art, "wet", Tiles.StoneWall, Tiles.StoneGround, (0, 2, Tiles.StillWater), (1, 2, Tiles.StillWater), (0, 3, Tiles.StillWater), (1, 3, Tiles.StillWater), (6, 2, Tiles.LooseStones));
        Stage(art, "mossdeep", Tiles.MossrockWall, Tiles.Loam, (0, 2, Tiles.Glowcap), (6, 2, Tiles.Glowcap), (3, 2, Tiles.Roots));
        Stage(art, "cinderways", Tiles.BasaltWall, Tiles.Ash, (0, 2, Tiles.LooseStones), (7, 2, Tiles.BasaltWall));
        Stage(art, "barrow", Tiles.StoneWall, Tiles.StoneGround, (1, 2, Tiles.Torch), (6, 2, Tiles.Torch), (0, 2, Tiles.StoneWall), (7, 2, Tiles.StoneWall));
        Stage(art, "rimstone", Tiles.RimstoneWall, Tiles.RimstoneGround, (0, 2, Tiles.RimstoneWall), (0, 3, Tiles.RimstoneWall), (0, 4, Tiles.RimstoneWall), (0, 5, Tiles.RimstoneWall), (0, 6, Tiles.RimstoneWall), (6, 2, Tiles.LooseStones));
        Stage(art, "den", Tiles.TurfrockWall, Tiles.Grass, (0, 2, Tiles.TurfrockWall), (7, 2, Tiles.TurfrockWall), (1, 2, Tiles.Glowcap), (6, 2, Tiles.Glowcap));
    }
}
