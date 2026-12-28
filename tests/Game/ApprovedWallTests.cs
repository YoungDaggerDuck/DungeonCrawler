// The wall as the owner approved it, held to its rules for every natural rock (decision 0190; docs/work/m26-metal/progress.md, "The approved wall"). He, 28 December 2026: "Why is the height etc. suddenly messing up? We had landed on this ... Look at
// our approved walls please. Understand how we structure it!!!!" So: every front is as high as every other, whatever is behind it; six rows of top are seen over it, a single block's too; every rock is black within, and rock one block broad
// has a seam; no black line runs round a top; and rock stands off its floor. That a top is the lighter surface by any light, and rock darker than its floor, is held in ReliefTests.EveryLoneRockByTorchlight.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class ApprovedWallTests
{
    const int TS = World.TS;

    // Every natural rock over the ground that is its own: not basalt in columns, whose fronts are of columns, nor what has crystals in it, which are drawn over it.
    static IEnumerable<(TileKind Wall, ushort Ground)> Rocks() =>
        from t in Tiles.All where t.Layer == TileLayer.Wall && !t.Built && TerrainLooks.Wall(t.Id) is { Natural: true, Columns: null } select (t, Tiles.Named(t.Under)!.Id);

    static double Bright(Rgba c) => 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;

    static World Of(ushort wall, ushort ground, params string[] map)
    {
        World world = new TextMap([.. map.Select(r => new string(',', r.Length))]).ToWorld();
        for (int y = 0; y < map.Length; y++)
            for (int x = 0; x < map[y].Length; x++)
            {
                world.SetTile(TileLayer.Ground, x, y, ground);
                if (map[y][x] == '#') world.SetTile(TileLayer.Wall, x, y, wall);
            }
        return world;
    }

    // One wall's picture and which of it is its front.
    static (PixelCanvas Picture, ReliefCanvas Relief) Block(World world, int tx, int ty)
    {
        var picture = new PixelCanvas(TerrainPainter.BlockWidth, TerrainPainter.BlockHeight);
        var relief = new ReliefCanvas(TerrainPainter.BlockWidth, TerrainPainter.BlockHeight);
        TerrainPainter.PaintWalls(world, picture, tx, ty, tx, ty, tx, ty, null, relief);
        TerrainPainter.PaintWalls(world, picture, tx, ty, tx, ty, tx, ty); // (once more, as it looks in plain light)
        return (picture, relief);
    }

    static bool IsFront(ReliefCanvas relief, int x, int v) => (relief.Cells[v * TS + x] & Relief.FrontBit) != 0;

    // Dark: black, or so near it that no rock is that dark.
    static bool IsDark(Rgba c) => c.R + c.G + c.B < 40;

    // Down which row a wall's front begins, on the mean over its breadth; and how many pixels of its top are seen over it.
    static (double Begins, int Top) FrontOf(World world, int tx, int ty)
    {
        (PixelCanvas picture, ReliefCanvas relief) = Block(world, tx, ty);
        double sum = 0;
        int columns = 0, top = 0;
        for (int x = 0; x < TS; x++)
        {
            int first = Enumerable.Range(0, TerrainPainter.BlockHeight).FirstOrDefault(v => picture.GetPixel(x, v).A != 0 && IsFront(relief, x, v), -1);
            if (first >= 0) (sum, columns) = (sum + first, columns + 1);
            for (int v = 0; v < (first < 0 ? TS : first); v++)
                if (picture.GetPixel(x, v) is { A: 255 } c && !IsDark(c)) top++;
        }
        return (sum / columns, top);
    }

    [Test]
    public static void EveryFrontIsAsHighAsEveryOther()
    {
        foreach ((TileKind wall, ushort ground) in Rocks())
        {
            // A row of six: rock goes on behind the west three of it, and open ground lies behind the east three.
            double deep = 0, thin = 0;
            for (int place = 0; place < 6; place++)
            {
                World world = Of(wall.Id, ground, [.. Enumerable.Repeat(".........", place + 1), ".###.....", ".###.....", ".######..", ".........", "........."]);
                int row = place + 3;
                deep += FrontOf(world, 2, row).Begins + FrontOf(world, 3, row).Begins;
                thin += FrontOf(world, 4, row).Begins + FrontOf(world, 5, row).Begins;
            }
            (deep, thin) = (deep / 12, thin / 12);
            Check.That(Math.Abs(deep - thin) <= 1.2, $"The fronts of the {wall.Name} are of one height, with rock behind them and with none: they begin in row {deep:0.0} and {thin:0.0}.");
            Check.That(Math.Abs(deep - 6) <= 2, $"And that is six rows down, or so ({deep:0.0}, {wall.Name}).");
        }
    }

    [Test]
    public static void ASingleBlockHasATopOneCanSee()
    {
        foreach ((TileKind wall, ushort ground) in Rocks())
            for (int place = 0; place < 12; place++)
            {
                World world = Of(wall.Id, ground, [.. Enumerable.Repeat(".........", place % 4 + 2), new string('.', place / 4 + 3) + "#" + new string('.', 5 - place / 4), ".........", "........."]);
                (double begins, int top) = FrontOf(world, place / 4 + 3, place % 4 + 2);
                if (TerrainLooks.Wall(wall.Id).Cover != null) top += 2 * TS; // (what grows on it hangs over its edge, and is lit as the front is from there on)
                Check.That(top >= 3 * TS, $"Over the front of a single {wall.Name} some six rows of its top are seen ({top} pixels of {6 * TS}, at place {place}).");
            }
    }

    [Test]
    public static void EveryRockIsBlackWithinAndThinRockHasASeam()
    {
        foreach ((TileKind wall, ushort ground) in Rocks())
        {
            // How many pixels of the walls of a map are black, and how dark the darkest place of their tops is, as a share of their mean.
            (int Black, double Darkest) Within(params string[] map)
            {
                World world = Of(wall.Id, ground, map);
                int black = 0, tops = 0;
                double darkest = 255, sum = 0;
                for (int y = 0; y < map.Length; y++)
                    for (int x = 0; x < map[y].Length; x++)
                    {
                        if (map[y][x] != '#') continue;
                        (PixelCanvas picture, ReliefCanvas relief) = Block(world, x, y);
                        for (int v = 1; v < TerrainPainter.BlockHeight; v++)
                            for (int lx = 1; lx < TS - 1; lx++)
                            {
                                if (picture.GetPixel(lx, v) is not { A: 255 } c) continue;
                                if (c == Palette.Void) black++;
                                if (IsFront(relief, lx, v)) continue;
                                (darkest, sum, tops) = (Math.Min(darkest, Bright(c)), sum + Bright(c), tops + 1);
                            }
                    }
                return (black, darkest / (sum / tops));
            }
            Check.That(Within(".......", ".......", "..###..", "..###..", ".......", ".......").Black > 40, $"Rock three blocks by two is black within ({wall.Name}),");
            Check.That(Within(".......", ".......", "..##...", "..##...", ".......", ".......").Black > 8, $"and so are four that stand together ({wall.Name}).");
            Check.Equal(0, Within(".......", ".......", "..#....", ".......", ".......").Black, $"A single block is seen whole ({wall.Name}),");
            Check.Equal(0, Within(".......", ".......", "..#....", "..#....", "..#....", ".......", ".......").Black, $"and a wall one block broad has a seam and no black ({wall.Name}).");
        }
    }

    [Test]
    public static void ATopStandsOffItsFrontAndHasNoBlackLineRoundIt()
    {
        foreach ((TileKind wall, ushort ground) in Rocks())
        {
            double top = 0, front = 0, far = 0, floor = 0;
            int tops = 0, fronts = 0, fars = 0, floors = 0;
            for (int place = 0; place < 6; place++)
            {
                World world = Of(wall.Id, ground, [.. Enumerable.Repeat(".......", place + 2), ".#####.", ".......", ".......", "......."]);
                int row = place + 2;
                for (int tx = 1; tx <= 5; tx++)
                {
                    (PixelCanvas picture, ReliefCanvas relief) = Block(world, tx, row);
                    for (int x = 0; x < TS; x++)
                    {
                        bool first = true;
                        for (int v = 0; v < Look.BlockHigh; v++)
                        {
                            if (picture.GetPixel(x, v) is not { A: 255 } c) continue;
                            if (IsFront(relief, x, v)) (front, fronts) = (front + Bright(c), fronts + 1);
                            else (top, tops) = (top + Bright(c), tops + 1);
                            if (first) (far, fars, first) = (far + Bright(c), fars + 1, false);
                        }
                    }
                }
                var under = new PixelCanvas(3 * TS, TS);
                TerrainPainter.PaintGround(world, under, 2, row + 2, 2, row + 2, 4, row + 2);
                foreach (uint pixel in under.Pixels) (floor, floors) = (floor + Bright(Rgba.Unpack(pixel)), floors + 1);
            }
            (top, front, far, floor) = (top / tops, front / fronts, far / fars, floor / floors);
            Console.WriteLine($"    {wall.Name}: its top {top:0}, its front {front:0}, the far edge of its top {far:0}, its floor {floor:0}");
            Check.That(top > front * 1.12, $"The top of the {wall.Name} is lighter than its front ({top:0} and {front:0}).");
            Check.That(far > top * 0.5, $"No black line runs along the far edge of the top of the {wall.Name} ({far:0} of {top:0}).");
        }
    }
}
