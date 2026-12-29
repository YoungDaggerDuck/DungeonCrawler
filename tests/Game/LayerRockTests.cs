// The rock that lies in layers (decision 0180): pictures of one and the same cave in every kind of it, painted by the game itself and to be looked at beside the mock-ups the owner chose (build/shots/layers/), and what is to be true of how it is painted.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Tests.Game;

public static class LayerRockTests
{
    const int TS = World.TS;

    static readonly (ushort Wall, ushort Ground)[] rocks =
    [
        (Tiles.SlateWall, Tiles.SlateGround), (Tiles.DeeprockWall, Tiles.DeeprockGround), (Tiles.SandstoneWall, Tiles.SandstoneGround),
        (Tiles.WhiteMarbleWall, Tiles.WhiteMarble), (Tiles.RoseMarbleWall, Tiles.RoseMarble), (Tiles.NavyMarbleWall, Tiles.NavyMarble),
    ];

    // The cave the mock-ups were drawn in (tools/mockups/stages/stonewood.layers): # rock, . open.
    static readonly string[] cave =
    [
        "############################", "############################", "############################", "###########....#############", "####...###.......###########", "###...............##########", "###................#########", "###.................########",
        "##.............##....#######", "##....................###...", "###.........................", "...........................#", "...........................#", "###........................#", "###........................#", "##.........................#",
        "#.........................##", "#.........................##", "##.......................###", "###...........###.....######", "####........######..########", "#####..#####################", "############################", "############################",
    ];

    static World Laid(string[] map, Func<int, int, (ushort Wall, ushort Ground)> rock)
    {
        var world = new World(3);
        for (int cy = -1; cy <= map.Length / Chunk.Size + 1; cy++)
            for (int cx = -1; cx <= map[0].Length / Chunk.Size + 1; cx++) world.AddChunk(new Chunk(cx, cy));
        for (int y = -4; y < map.Length + 4; y++)
            for (int x = -4; x < map[0].Length + 4; x++)
            {
                (ushort wall, ushort ground) = rock(x, y);
                world.SetTile(TileLayer.Ground, x, y, ground);
                if (y < 0 || y >= map.Length || x < 0 || x >= map[0].Length || map[y][x] == '#') world.SetTile(TileLayer.Wall, x, y, wall);
            }
        return world;
    }

    // The ground, and the walls standing on it, as they are painted, in no light but the day's.
    static PixelCanvas Painted(World world, int wide, int high)
    {
        var into = new PixelCanvas(wide * TS, high * TS);
        TerrainPainter.PaintGround(world, into, 0, 0, 0, 0, wide - 1, high - 1);
        var walls = new PixelCanvas(wide * TerrainPainter.BlockWidth, high * TerrainPainter.BlockHeight);
        TerrainPainter.PaintWalls(world, walls, 0, 0, 0, 0, wide - 1, high - 1);
        Span<uint> pixels = into.Edit();
        for (int y = 0; y < high; y++)
            for (int v = 0; v < TerrainPainter.BlockHeight; v++)
                for (int x = 0; x < wide * TS; x++)
                {
                    int at = y * TS - Look.TopRise + v;
                    if (at >= 0 && at < into.Height && walls.GetPacked(x, y * TerrainPainter.BlockHeight + v) is not 0 and var p) pixels[at * into.Width + x] = p;
                }
        return into;
    }

    [Test]
    public static void OneCaveInEveryRock()
    {
        foreach ((ushort wall, ushort ground) in rocks)
            Repo.SaveShot($"layers/{Tiles.Of(wall).Name}.png", Painted(Laid(cave, (_, _) => (wall, ground)), cave[0].Length, cave.Length));
        // And where one gives way to the next: rimstone, slate, deeprock, as in a mass of rock.
        (ushort, ushort)[] layers = [(Tiles.RimstoneWall, Tiles.RimstoneGround), (Tiles.SlateWall, Tiles.SlateGround), (Tiles.DeeprockWall, Tiles.DeeprockGround)];
        Repo.SaveShot("layers/meet.png", Painted(Laid(cave, (x, y) => layers[Math.Clamp((int)((x + 0.5 * y + 5 * (Noise.VNoise(x / 4.0, y / 4.0, 5) - 0.5)) / 13), 0, 2)]), cave[0].Length, cave.Length));
    }

    [Test]
    public static void TheirPicturesInTheBag()
    {
        ushort[] items = [Items.StonePick, Items.CopperPick, Items.BronzePick, Items.IronPick, Items.CopperOre, Items.TinOre, Items.IronOre, Items.Stone, Items.Rimstone, Items.Slate, Items.Deeprock, Items.Sandstone, Items.WhiteMarble, Items.RoseMarble, Items.NavyMarble];
        var sheet = new PixelCanvas(items.Length * 22 + 6, 26);
        sheet.FillRect(0, 0, sheet.Width, sheet.Height, Rgba.Hex("#2b2a3c"));
        for (int i = 0; i < items.Length; i++) sheet.DrawImage(ItemArt.Paint(items[i]), 6 + 22 * i, 5);
        Repo.SaveShot("layers/items.png", Pixels.Enlarged(sheet, 5));
    }

    [Test]
    public static void OneBlockOfEachWhereverItStands()
    {
        // A block alone, at seventy-two places: no two are alike, and each is whole.
        foreach ((ushort wall, _) in rocks)
        {
            var sheet = new PixelCanvas(12 * 20, 6 * 28);
            sheet.FillRect(0, 0, sheet.Width, sheet.Height, Rgba.Hex("#2b2a3c"));
            for (int k = 0; k < 72; k++)
            {
                var world = new World(0);
                world.AddChunk(new Chunk(0, 0));
                (int x, int y) = (2 + k % 12, 2 + k / 12);
                world.SetTile(TileLayer.Wall, x, y, wall);
                PixelCanvas block = TerrainPainter.BlockAlone(world, x, y);
                sheet.DrawImage(block, 2 + 20 * (k % 12), 2 + 28 * (k / 12));
                Check.That(block.Pixels.ToArray().Count(p => p != 0) > 200, $"A block of {Tiles.Of(wall).Name} alone at ({x}, {y}) is a whole block.");
            }
            Repo.SaveShot($"layers/block-{Tiles.Of(wall).Name}.png", Pixels.Enlarged(sheet, 3));
        }
    }

    [Test]
    public static void PaintingThemTakesLittle()
    {
        // A chunk of each, half of it rock with all of its edges to be seen: a figure to look at, and a bound far above it.
        foreach ((ushort wall, ushort ground) in rocks)
        {
            World world = Laid(cave, (_, _) => (wall, ground));
            var walls = new PixelCanvas(Chunk.Size * TerrainPainter.BlockWidth, Chunk.Size * TerrainPainter.BlockHeight);
            var floor = new PixelCanvas(Chunk.Size * TS, Chunk.Size * TS);
            TerrainPainter.PaintWalls(world, walls, 0, 0, 0, 0, Chunk.Size - 1, Chunk.Size - 1);
            TerrainPainter.PaintGround(world, floor, 0, 0, 0, 0, Chunk.Size - 1, Chunk.Size - 1);
            long began = System.Diagnostics.Stopwatch.GetTimestamp();
            for (int i = 0; i < 10; i++) TerrainPainter.PaintWalls(world, walls, 0, 0, 0, 0, Chunk.Size - 1, Chunk.Size - 1);
            double wallsTook = System.Diagnostics.Stopwatch.GetElapsedTime(began).TotalMilliseconds / 10;
            began = System.Diagnostics.Stopwatch.GetTimestamp();
            for (int i = 0; i < 10; i++) TerrainPainter.PaintGround(world, floor, 0, 0, 0, 0, Chunk.Size - 1, Chunk.Size - 1);
            double floorTook = System.Diagnostics.Stopwatch.GetElapsedTime(began).TotalMilliseconds / 10;
            Console.WriteLine($"  {Tiles.Of(wall).Name}: a chunk's walls {wallsTook:0.0} ms, its floor {floorTook:0.0} ms");
            Check.That(wallsTook < 60, $"A chunk with walls of {Tiles.Of(wall).Name} is painted within a few frames ({wallsTook:0.0} ms).");
        }
    }
}
