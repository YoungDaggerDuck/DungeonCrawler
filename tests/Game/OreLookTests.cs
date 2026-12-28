// What ore looks like in the game (milestone 26, decision 0187), beside the mock-ups the owner approved on 28 December 2026: a cave in each rock there is ore in, with ore in its walls, on their fronts and on their tops, and lumps of it on its floor; and in the first of them a furnace and an anvil,
// at rest and at work. The pictures are saved to build/shots/ores/. And what holds of all ore is measured on the painter's own pictures.

using System.Runtime.InteropServices;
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

public static class OreLookTests
{
    const int TS = World.TS;

    // The mock-ups' own cave (tools/mockups/ores.py): R rock, O rock with ore in it, F floor.
    static readonly string[] room =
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

    static readonly (string Name, ushort Rock, ushort Ore, ushort Floor)[] rocks =
    [
        ("stone", Tiles.StoneWall, Tiles.StoneCopper, Tiles.StoneGround), ("moss", Tiles.MossrockWall, Tiles.MossrockCopper, Tiles.Loam),
        ("basalt", Tiles.BasaltWall, Tiles.BasaltCopper, Tiles.Ash), ("rimstone", Tiles.RimstoneWall, Tiles.RimstoneTin, Tiles.RimstoneGround), ("earth", Tiles.EarthWall, Tiles.StoneCopper, Tiles.EarthGround),
    ];

    static ushort Lump(int size, int rock) => (ushort)(Tiles.LumpFirst + size * Tiles.LumpRocks + rock);

    static World Cave(int rock)
    {
        World world = new TextMap([.. room.Select(r => new string(',', r.Length))]).ToWorld();
        for (int y = 0; y < room.Length; y++)
            for (int x = 0; x < room[y].Length; x++)
            {
                world.SetTile(TileLayer.Ground, x, y, rocks[rock].Floor);
                world.SetTile(TileLayer.Wall, x, y, room[y][x] switch { 'R' => rocks[rock].Rock, 'O' => rocks[rock].Ore, _ => Tiles.None });
            }
        // Lumps of each size, the great one over two tiles.
        void Put(int x, int y, ushort what, byte state = 0) { world.SetTile(TileLayer.Object, x, y, what, state); }
        Put(5, 11, Lump(2, rock), Tiles.PartState(Lump(2, rock), 0, 0));
        Put(6, 11, Lump(2, rock), Tiles.PartState(Lump(2, rock), 1, 0));
        Put(5, 8, Lump(1, rock));
        Put(16, 11, Lump(1, rock));
        Put(4, 10, Lump(0, rock));
        Put(16, 8, Lump(0, rock));
        Put(4, 5, Tiles.Torch);
        Put(13, 5, Tiles.Torch);
        Put(12, 11, Tiles.Torch);
        return world;
    }

    [GpuTest]
    public static void OreInEveryRock(Renderer2D renderer)
    {
        const int wide = 21 * TS, high = 17 * TS;
        var art = new ArtLibrary();
        using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
        for (int rock = 0; rock < rocks.Length; rock++)
        {
            World world = Cave(rock);
            if (rock == 0)
            {
                world.SetTile(TileLayer.Object, 9, 10, Tiles.FurnaceLit);
                world.SetTile(TileLayer.Object, 11, 10, Tiles.AnvilLit);
                world.SetTile(TileLayer.Object, 8, 12, Tiles.Furnace);
                world.SetTile(TileLayer.Object, 10, 12, Tiles.Anvil);
            }
            using var drawn = new WorldRenderer(world, renderer, art);
            int stars = 0;
            PixelCanvas? shown = null;
            for (int k = 0; k < 12; k++)
            {
                renderer.Begin(canvas);
                drawn.Draw(new View(wide, high, 1, 0, 0), 3 + k * 0.45, []);
                renderer.End();
                stars += drawn.OreStarsDrawn;
                if (k == 1) shown = canvas.Read();
            }
            Repo.SaveShot($"ores/{rocks[rock].Name}.png", Pixels.Enlarged(shown!, 4));
            Console.WriteLine($"    {rocks[rock].Name}: {stars / 12.0:0.0} stars at a time");
            Check.That(stars > 8, $"Ore in {rocks[rock].Name} has a star here and there ({stars} in twelve looks).");
        }
    }
}
