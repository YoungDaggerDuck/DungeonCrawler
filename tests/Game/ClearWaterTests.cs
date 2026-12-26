// Clear water (decision 0108): the skywell's spring as the owner chose it. Its light moves and comes round again, always on
// the water and never at its edge ("remove the animation around the very edges"), and its shore is its tiles with their
// corners rounded, never a tile's square. How ten of them look is TenWorldsTests'.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Rendering;
using Tests;
using Game.Worlds;

namespace Game.Tests;

public static class ClearWaterTests
{
    const int TS = World.TS, Wide = 20, High = 16;

    // A spring in sand with an outer corner, an inner corner and a step each way.
    static World Spring()
    {
        var world = new World(7);
        for (int cy = -1; cy <= 1; cy++)
            for (int cx = -1; cx <= 1; cx++) world.AddChunk(new Chunk(cx, cy));
        for (int y = -8; y < High + 8; y++)
            for (int x = -8; x < Wide + 8; x++)
            {
                bool water = (x is >= 4 and <= 13 && y is >= 5 and <= 9) || (x is >= 7 and <= 11 && y is >= 3 and <= 11);
                world.SetTile(TileLayer.Ground, x, y, water ? Tiles.SpringWater : Tiles.SkySilt);
            }
        return world;
    }

    [Test]
    public static void TheLightOnClearWaterMovesAndLeavesItsEdgeStill()
    {
        World world = Spring();
        var art = new ArtLibrary();
        PixelCanvas still = Overview.Paint(world, art, 0, 0, Wide, High);
        Rgba rim = TerrainLooks.Ground(Tiles.SpringWater).Water!.Rim!.Value;
        var edge = new List<(int X, int Y)>();
        for (int y = 0; y < still.Height; y++)
            for (int x = 0; x < still.Width; x++)
                if (still.GetPixel(x, y) == rim) edge.Add((x, y));
        Check.That(edge.Count > 200, $"The spring has a pale rim all round it ({edge.Count} pixels).");

        var pictures = new HashSet<ulong>();
        for (int f = 0; f < 24; f++)
        {
            PixelCanvas moved = Overview.Paint(world, art, 0, 0, Wide, High);
            Ripples.PaintOver(world, moved, 0, 0, Wide, High, f * Ripples.Period / 24);
            pictures.Add(Pixels.Hash(moved));
            foreach ((int x, int y) in edge)
                for (int oy = -1; oy <= 1; oy++)
                    for (int ox = -1; ox <= 1; ox++)
                        Check.That(moved.GetPixel(x + ox, y + oy) == still.GetPixel(x + ox, y + oy), $"No light moves within a pixel of the spring's rim (frame {f}, at {x + ox}, {y + oy}).");
        }
        Check.That(pictures.Count >= 20, $"The spring's light moves: {pictures.Count} pictures of 24 differ.");

        PixelCanvas begin = Overview.Paint(world, art, 0, 0, Wide, High), round = Overview.Paint(world, art, 0, 0, Wide, High);
        Ripples.PaintOver(world, begin, 0, 0, Wide, High, 0);
        Ripples.PaintOver(world, round, 0, 0, Wide, High, Ripples.Period);
        Pixels.Same(begin, round, "The spring's light comes round to where it began after a Period.");
    }

    [Test]
    public static void ACornerOfClearWaterIsRounded()
    {
        PixelCanvas still = Overview.Paint(Spring(), new ArtLibrary(), 0, 0, Wide, High);
        // The spring's tile at (4, 5) has bank north, west and between: its corner is sand, its far corner water.
        Rgba[] sand = TerrainLooks.Ground(Tiles.SkySilt).Tile!.Ramp;
        for (int k = 0; k < 3; k++)
            Check.That(sand.Contains(still.GetPixel(4 * TS + k, 5 * TS + Look.TopRise + k)), $"The corner of the spring is rounded off: sand {k} pixels in from it.");
        Check.That(!sand.Contains(still.GetPixel(5 * TS - 2, 6 * TS + Look.TopRise - 2)), "The far side of the corner's tile is water.");
    }

    [GpuTest]
    public static void TheWindowDrawsTheLightAStillShows(Renderer2D renderer)
    {
        // The window's renderer moves the light where PaintOver, which the owner's stills are made with, paints it.
        World world = Spring();
        var art = new ArtLibrary();
        using var drawn = new WorldRenderer(world, renderer, art) { Lit = false };
        var view = new View(Wide * TS, High * TS, 1, 0, 0);
        foreach (double clock in new[] { 0.0, 1.0, 2.7, Ripples.Period + 1 })
        {
            using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
            renderer.Begin(canvas);
            drawn.Draw(view, clock, []);
            renderer.End();
            PixelCanvas window = canvas.Read(), still = Overview.Paint(world, art, 0, 0, Wide, High);
            Ripples.PaintOver(world, still, 0, 0, Wide, High, clock);
            int apart = 0;
            for (int y = 0; y < view.Height; y++)
                for (int x = 0; x < view.Width; x++)
                    if (window.GetPixel(x, y) != still.GetPixel(x, y + Look.TopRise)) apart++;
            Check.Equal(0, apart, $"The spring in the window is the spring of the still, {clock} seconds in.");
        }
    }
}
