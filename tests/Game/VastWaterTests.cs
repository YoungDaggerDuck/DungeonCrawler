// What goes on and on is kept in squares (Rendering/Water/OpenWater.cs, Square; magma): a lake broader than one of them shows nothing where two of them meet, and no square keeps more than it needs.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class VastWaterTests
{
    const int TS = World.TS;
    static readonly ArtLibrary Art = new();

    // A lake of magma over four squares and more, its shore far off on every side but one, where it comes close to where two squares meet.
    static World Lake()
    {
        var world = new World(0);
        for (int cy = -5; cy < 6; cy++)
            for (int cx = -5; cx < 6; cx++) world.AddChunk(new Chunk(cx, cy));
        for (int y = -80; y < 96; y++)
            for (int x = -80; x < 96; x++)
            {
                bool magma = x > -40 && x < 60 && y > -40 && y < 60 && !((x + 1) * (x + 1) + (y - 12) * (y - 12) < 16);
                world.SetTile(TileLayer.Ground, x, y, magma ? Tiles.Lava : Tiles.Cinder);
            }
        return world;
    }

    static OpenWater Whole(World world, int tx, int ty)
    {
        OpenWater water = OpenWater.Of(world, Art, tx, ty, out _)!;
        while (!water.Ready) water.Make();
        for (int k = 0; k < 60; k++) water.Surface!.Step(k / 30.0);
        water.Paint(2, water.Left, water.Top, water.Left + water.Wide, water.Top + water.High, []);
        return water;
    }

    [Test]
    public static void NothingIsSeenWhereTwoSquaresOfALakeMeet()
    {
        World world = Lake();
        int edge = OpenWater.Square;
        OpenWater west = Whole(world, 10, 10), east = Whole(world, edge + 4, 10), south = Whole(world, 10, edge + 4);
        Check.That(west.CoreX == 0 && east.CoreX == edge && south.CoreY == edge, "a lake of magma is kept in squares");
        Check.That(west.Wide <= (OpenWater.Square + 2 * OpenWater.Around + 2) * TS, $"a square keeps no more than itself and what is round it, {west.Wide / TS} tiles");
        // How much one pixel differs from the next: across where they meet, and anywhere else.
        double across = Differs((k, n) => (Seen(n < 0 ? west : east, edge * TS + n, k)), 6 * TS, (edge - 2) * TS), down = Differs((k, n) => Seen(n < 0 ? west : south, k, edge * TS + n), 6 * TS, (edge - 2) * TS);
        (double acrossWithin, double downWithin) = (0, 0);
        for (int k = 0; k < 16; k++)
        {
            int at = (4 + k) * TS + k;
            acrossWithin = Math.Max(acrossWithin, Differs((u, n) => Seen(west, at + n, u), 6 * TS, (edge - 2) * TS));
            downWithin = Math.Max(downWithin, Differs((u, n) => Seen(west, u, at + n), 6 * TS, (edge - 2) * TS));
        }
        Console.WriteLine($"  from one pixel to the next: {across:0.00} across and {down:0.00} down where two squares meet; within one never more than {acrossWithin:0.00} and {downWithin:0.00}");
        Check.That(across <= acrossWithin && down <= downWithin, $"where two squares of a lake meet nothing is seen: {across:0.00} across and {down:0.00} down from one pixel to the next, and within one {acrossWithin:0.00} and {downWithin:0.00} at the most");
    }

    static uint Seen(OpenWater water, int x, int y)
    {
        Rgba p = water.Under.GetPixel(x - water.Left, y - water.Top);
        Check.That(p.A == 255, $"the lake is painted at {x} {y}");
        return p.Packed;
    }

    static double Differs(Func<int, int, uint> at, int from, int to)
    {
        double sum = 0;
        for (int k = from; k < to; k++)
        {
            uint a = at(k, -1), b = at(k, 0);
            for (int s = 0; s < 24; s += 8) sum += Math.Abs((int)((a >> s) & 255) - (int)((b >> s) & 255));
        }
        return sum / (to - from);
    }
}
