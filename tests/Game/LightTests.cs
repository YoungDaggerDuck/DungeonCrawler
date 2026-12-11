// Light (engine guide §5.9, §5.10; §13 step 4; §11): the curve, stamps along lines of sight, the bounce, the
// multiply over the ground, vertex colours for what stands, glow and halos, and the grain at every scale.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class LightTests
{
    const int TS = World.TS;

    // A room cut in two by a wall that stops one tile short of the south side, and a torch in the west half.
    public static readonly TextMap Halves = new(
        "###############",
        "#......#......#",
        "#......#......#",
        "#..t...#......#",
        "#......#......#",
        "#.............#",
        "###############");

    [Test]
    public static void TheCurveHoldsDropsQuicklyThenTailsOff()
    {
        Check.Near(1.00, LightKind.Curve(0), 1e-9, "At the source the light is whole.");
        Check.Near(0.89, LightKind.Curve(0.19), 1e-9, "At 19 per cent of its reach it is 0.89.");
        Check.Near(0.52, LightKind.Curve(0.41), 1e-9, "At 41 per cent of its reach it is 0.52.");
        Check.Near(0.00, LightKind.Curve(1), 1e-9, "At its reach it is nothing.");
        Check.Equal(0.0, LightKind.Curve(1.5), "Past its reach it is nothing.");
        double previous = 1;
        for (double share = 0; share <= 1; share += 0.01)
        {
            double f = LightKind.Curve(share);
            Check.That(f <= previous + 1e-12, "The light never grows with distance.");
            previous = f;
        }
    }

    [Test]
    public static void AStampShadowsTheFloorBehindAWallAndWallsTakeNone()
    {
        World world = Halves.ToWorld();
        var stamp = new LightStamp();
        stamp.Make(world, 3.5, 3.5, 7.5);
        float At(int x, int y) => stamp.Covers(x, y) ? stamp.Share[(y - stamp.Y0) * stamp.Size + (x - stamp.X0)] : 0f;

        Check.That(At(3, 3) > 0.95f, "The source's own tile is fully lit.");
        Check.That(At(5, 2) > 0.7f, "Open floor near the source with a clear line to it is lit.");
        Check.Equal(0f, At(10, 2), "Floor on the far side of the wall, with no clear line to the source, takes nothing.");
        Check.Equal(0f, At(9, 3), "Nor does the floor straight behind the wall.");
        Check.Equal(0f, At(7, 3), "The wall itself takes nothing: a wall is lit from the floor beside it.");
        Check.Equal(0f, At(0, 3), "Nor does the room's outer wall.");
        Check.That(At(7, 5) > 0.2f, "The floor in the gap at the wall's end is lit.");
        Check.That(At(8, 5) > 0f, "Floor seen through the gap is partly lit.");
        Check.Equal(0f, At(3, 12), "Past its reach a stamp holds nothing.");

        // Along the shadow's edge a tile takes the share of its four corners that have a clear line.
        var shares = new HashSet<float>();
        for (int y = 1; y <= 5; y++)
            for (int x = 7; x <= 13; x++)
            {
                if (world.IsWall(x, y)) continue;
                double dx = x + 0.5 - 3.5, dy = y + 0.5 - 3.5;
                double whole = LightKind.Curve(Math.Sqrt(dx * dx + dy * dy) / 7.5);
                if (whole > 0) shares.Add((float)Math.Round(At(x, y) / whole, 2));
            }
        Check.That(shares.Contains(0f), "Past the wall some floor is fully shadowed.");
        Check.That(shares.Any(v => v is > 0f and < 1f), "And at the shadow's edge some is partly lit.");
        Check.That(shares.All(v => v is 0f or 0.25f or 0.5f or 0.75f or 1f), "A tile's share is a count of its four corners.");
    }

    [Test]
    public static void LightBouncesThreeStepsIntoShadowAndHalvesEachStep()
    {
        // A corridor: the light reaches only its first tile.
        World world = new TextMap("#######", "#.....#", "#######").ToWorld();
        var field = new LightField();
        field.Begin(world, 0, 0, 7, 3);
        var stamp = new LightStamp();
        stamp.Make(world, 1.5, 1.5, 0.6); // so short a reach that only its own tile is lit
        field.Add(stamp, new Rgba(255, 255, 255), 1);
        field.Finish();

        float first = field.FloorOf(1, 1).R;
        Check.That(first > 0.5f, "The source's tile is lit.");
        Check.Near(first * 0.5, field.FloorOf(2, 1).R, 1e-6, "One step into the shadow the light is halved.");
        Check.Near(first * 0.25, field.FloorOf(3, 1).R, 1e-6, "Two steps in it is a quarter.");
        Check.Near(first * 0.125, field.FloorOf(4, 1).R, 1e-6, "Three steps in it is an eighth.");
        Check.Equal(0f, field.FloorOf(5, 1).R, "It bounces three steps and no further.");
        Check.Equal(Rgba.Black, field.FloorColour(2, 0), "A wall holds no light of its own.");
    }

    [Test]
    public static void LightAddsUpAndStopsAtFull()
    {
        World world = new TextMap(".....", ".....", ".....").ToWorld();
        var field = new LightField();
        field.Begin(world, 0, 0, 5, 3);
        var stamp = new LightStamp();
        stamp.Make(world, 2.5, 1.5, 4);
        field.Add(stamp, new Rgba(255, 0, 0), 1);
        field.Add(stamp, new Rgba(255, 128, 0), 1);
        field.Finish();
        (float r, float g, float b) = field.FloorOf(2, 1);
        Check.Equal(1f, r, "Two full reds are capped at 1.");
        Check.That(g is > 0.4f and < 0.6f, "The green of the second light is added.");
        Check.Equal(0f, b, "No blue came from anywhere.");
        Check.Equal(Rgba.Black, field.FloorColour(50, 50), "Outside the field it is dark.");
    }

    static PixelCanvas Render(Renderer2D renderer, WorldRenderer worldRenderer, in View view, ReadOnlySpan<Mover> movers = default, ReadOnlySpan<MovingLight> lights = default)
    {
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        renderer.Begin(canvas);
        worldRenderer.Draw(view, 0, movers, lights);
        renderer.End();
        return canvas.Read();
    }

    static int Brightness(PixelCanvas picture, int tileX, int tileY, in View view, int rowInTile = 8)
    {
        // The middle pixel of a tile's ground, as the sum of its three channels.
        Rgba c = picture.GetPixel(view.TileX(tileX) + 8 * view.S, view.TileY(tileY) + rowInTile * view.S);
        return c.R + c.G + c.B;
    }

    [Test]
    public static void LightDoesNotPassThroughAWallIntoTheNextRoom()
    {
        // Two rooms side by side with a wall one tile thick between them, and a strong light in the west one.
        World world = new TextMap(
            "###########",
            "#....#....#",
            "#....#....#",
            "#....#....#",
            "###########").ToWorld();
        var field = new LightField();
        field.Begin(world, 0, 0, 11, 5);
        var stamp = new LightStamp();
        stamp.Make(world, 3.5, 2.5, 8);
        field.Add(stamp, Rgba.White, 1);
        field.Finish();

        Check.That(field.FloorAt(4.9, 2.5).R > 150, "The floor right up against the wall, on the light's side, is lit.");
        Check.That(field.FloorAt(5.2, 2.5).R > 150, "The west side of the wall takes the light of the room it borders: its rim is lit.");
        Check.Equal(Rgba.Black, field.FloorAt(5.8, 2.5), "The east side of the wall takes the light of the east room, which has none.");
        Check.Equal(Rgba.Black, field.FloorAt(6.1, 2.5), "The floor right behind the wall is dark: no light comes through.");
        Check.Equal(Rgba.Black, field.FloorAt(6.5, 1.5), "And it stays dark further in.");
        Check.That(field.FloorAt(2.2, 0.8).R > 100, "The wall north of the lit room takes its light along its south side, where its face is.");
        Check.Equal(Rgba.Black, field.FloorAt(2.2, 0.2), "And none on the side away from the room.");
        Check.Equal(Rgba.Black, field.FloorAt(40, 2), "Outside the field it is dark.");
    }

    [Test]
    public static void AThingIsLitAsTheGroundUnderItIs()
    {
        // The ground's light picture and the colour a thing is tinted with come from the same fine grid.
        World world = Halves.ToWorld();
        var field = new LightField();
        field.Begin(world, 0, 0, Halves.Width, Halves.Height);
        var stamp = new LightStamp();
        stamp.Make(world, 3.5, 3.5, 7.5);
        field.Add(stamp, new Rgba(255, 200, 150), 1);
        field.Finish();
        var picture = new PixelCanvas(field.FineWidth, field.FineHeight);
        field.PaintPicture(picture);
        for (int j = 0; j < field.FineHeight; j++)
            for (int i = 0; i < field.FineWidth; i++)
                Check.Equal(picture.GetPixel(i, j), field.FloorAt((i + 0.5) / 2, (j + 0.5) / 2), $"At the fine value ({i}, {j}) the picture and the tint agree.");
        Rgba between = field.FloorAt(4.5, 3.25), west = field.FloorAt(4.25, 3.25), east = field.FloorAt(4.75, 3.25);
        Check.That(Math.Abs(between.R - (west.R + east.R) / 2) <= 1, "Between two fine values the tint is their blend.");
    }

    [GpuTest]
    public static void ATorchLightsARoomAndTheFloorBehindAWallStaysDark(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = Halves.ToWorld();
        using var lit = new WorldRenderer(world, renderer, art);
        using var bright = new WorldRenderer(world, renderer, art) { Lit = false };
        const int s = 3;
        var view = new View(Halves.Width * TS * s, (Halves.Height * TS + Look.CapH) * s, s, 0, -Look.CapH * s);

        PixelCanvas shown = Render(renderer, lit, view);
        PixelCanvas full = Render(renderer, bright, view);
        Repo.SaveShot("look/torch-room.png", shown);

        int nearTorch = Brightness(shown, 4, 3, view), nearTorchFull = Brightness(full, 4, 3, view);
        Check.That(nearTorch > nearTorchFull * 0.6, $"The floor beside the torch is well lit ({nearTorch} of {nearTorchFull}).");

        int behind = Brightness(shown, 10, 2, view), behindFull = Brightness(full, 10, 2, view);
        Check.That(behind < behindFull * 0.25, $"The floor behind the wall stays dim ({behind} of {behindFull}).");
        Check.That(behind < nearTorch / 3, "It is much dimmer than the floor the torch can see.");

        // Right up against the back of the wall, where light would show first if it came through.
        int against = 0, againstFull = 0;
        for (int row = 2; row < 14; row++)
        {
            Rgba a = shown.GetPixel(view.TileX(8) + 1 * s + 1, view.TileY(2) + row * s + 1), f = full.GetPixel(view.TileX(8) + 1 * s + 1, view.TileY(2) + row * s + 1);
            against += a.R + a.G + a.B;
            againstFull += f.R + f.G + f.B;
        }
        Check.That(against < againstFull * 0.2, $"No light comes through the wall onto the floor right behind it ({against} of {againstFull}).");

        // The face of the north wall above the torch is lit by the floor at its foot.
        int face = Brightness(shown, 3, 0, view), faceFull = Brightness(full, 3, 0, view);
        Check.That(faceFull > 0, "The north wall shows a face.");
        Check.That(face > faceFull * 0.4, $"The face of the wall north of the torch is lit ({face} of {faceFull}).");

        // The top of the wall between the halves is dark in the middle whatever the light.
        Check.Equal(Rgba.Black, shown.GetPixel(view.TileX(7) + 8 * s, view.TileY(2) + 8 * s), "The middle of a wall's top is dark.");

        Check.That(lit.Light.FloorOf(10, 2).R < 0.1f, "The light field agrees: the floor behind the wall takes almost nothing.");
        Check.That(lit.Light.FloorOf(4, 3).R > 0.8f, "The light field agrees: the floor beside the torch is bright.");
    }

    [GpuTest]
    public static void TheGrainHoldsAtEveryScale(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = Halves.ToWorld();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        // A figure on a whole art pixel, and a light of its own that moves with it.
        Mover figure = ArtTests.Figure(art, Facing.Side, false, 10 * TS + 3, 4 * TS + 5, 1);
        MovingLight carried = new() { X = figure.X, Y = figure.Y, Reach = LightKind.Carried.Reach, Colour = LightKind.Carried.Colour, Strength = 1 };

        int wide = Halves.Width * TS, high = Halves.Height * TS + Look.CapH;
        PixelCanvas one = Render(renderer, worldRenderer, new View(wide, high, 1, 0, -Look.CapH), [figure], [carried]);
        for (int s = 2; s <= 6; s++)
        {
            PixelCanvas scaled = Render(renderer, worldRenderer, new View(wide * s, high * s, s, 0, -Look.CapH * s), [figure], [carried]);
            Pixels.Same(Pixels.Enlarged(one, s), scaled, $"At scale {s} every art pixel is one flat square of {s} x {s}: light and shade step in whole art pixels.");
        }

        // And with the camera part of the way between two art pixels, the grid of art pixels still holds.
        const int k = 4;
        PixelCanvas shifted = Render(renderer, worldRenderer, new View(wide * k, high * k, k, 3, -Look.CapH * k + 1), [figure], [carried]);
        for (int y = 0; y + k <= shifted.Height - k; y += k)
        {
            for (int x = 0; x + k <= shifted.Width - k; x += k)
            {
                // The art-pixel grid starts where the camera's corner leaves it: at k − 3 across and k − 1 down.
                int px = x + (k - 3), py = y + (k - 1);
                uint first = shifted.GetPacked(px, py);
                for (int j = 0; j < k; j++)
                    for (int i = 0; i < k; i++)
                        if (shifted.GetPacked(px + i, py + j) != first)
                            Check.Fail($"With the camera between art pixels, the art pixel at ({px}, {py}) is not one flat square.");
            }
        }
        Repo.SaveShot("look/grain.png", shifted);
    }

    [GpuTest]
    public static void GlowIsNeverDimmedByTheDark(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = new TextMap("......", "......", "......").ToWorld(); // open ground and no light at all
        using var worldRenderer = new WorldRenderer(world, renderer, art);

        var body = new PixelCanvas(4, 4);
        body.Fill(new Rgba(200, 200, 200));
        var eyes = new PixelCanvas(4, 4);
        eyes.SetPixel(1, 1, new Rgba(250, 250, 50));
        Mover creature = new() { Picture = body, Glow = eyes, OriginX = 2, OriginY = 4, X = 40, Y = 30, Order = 3 };

        var view = new View(6 * TS, 3 * TS, 1, 0, 0);
        PixelCanvas shown = Render(renderer, worldRenderer, view, [creature]);
        Check.Equal(Rgba.Black, shown.GetPixel(60, 20), "With no light, the ground is black.");
        Check.Equal(Rgba.Black, shown.GetPixel(40, 29), "With no light, a body is black.");
        Check.Equal(new Rgba(250, 250, 50), shown.GetPixel(39, 27), "Its glowing eye shows at full strength: glow is added after the light.");
    }

    [GpuTest]
    public static void GlowIsHiddenWhereSomethingNearerCoversItsOwner(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = new TextMap("......", "..#...", "......").ToWorld();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        var glow = new PixelCanvas(4, 4);
        glow.Fill(new Rgba(250, 250, 50));
        // Just north of the wall at (2, 1), low enough that the wall's cap covers it.
        Mover spark = new() { Picture = glow, Glow = glow, OriginX = 2, OriginY = 4, X = 2 * TS + 8, Y = TS - 1, Order = 3 };
        var view = new View(6 * TS, 3 * TS + Look.CapH, 1, 0, -Look.CapH);
        PixelCanvas shown = Render(renderer, worldRenderer, view, [spark]);
        Check.Equal(Rgba.Black, shown.GetPixel(2 * TS + 8, TS - 2 + Look.CapH), "Glow behind an unlit wall is hidden by the wall's cap, which is black.");
    }

    [GpuTest]
    public static void AMovingLightGlidesAndIsWorkedOutEachFrame(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = new TextMap(Enumerable.Repeat(new string('.', 20), 8).ToArray()).ToWorld();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        var view = new View(20 * TS, 8 * TS, 1, 0, 0);

        int previous = -1, largestStep = 0;
        for (int step = 0; step <= 16; step++)
        {
            MovingLight carried = new() { X = 6 * TS + step, Y = 4 * TS, Reach = 5, Colour = Rgba.White, Strength = 1 };
            PixelCanvas shown = Render(renderer, worldRenderer, view, default, [carried]);
            Check.Equal(1, worldRenderer.StampsMade, "A moving light's stamp is made afresh each frame.");
            // The brightness of one spot of ground some way east, as the light walks a whole tile towards it.
            int now = 0;
            for (int y = 4 * TS - 6; y < 4 * TS + 6; y++)
                for (int x = 10 * TS - 6; x < 10 * TS + 6; x++)
                    now += shown.GetPixel(x, y).R;
            if (previous >= 0)
            {
                Check.That(now >= previous, "As the light comes nearer, the spot never grows darker.");
                largestStep = Math.Max(largestStep, now - previous);
            }
            previous = now;
        }
        Check.That(largestStep > 0, "The spot grew brighter.");
        Check.That(largestStep < previous / 8, "It grew brighter a little with each pixel walked, not all at once at a tile's edge.");
    }

    [GpuTest]
    public static void AStillSourcesStampIsKeptUntilATileChangesInsideItsSquare(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = Halves.ToWorld();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        var view = new View(Halves.Width * TS, Halves.Height * TS, 1, 0, 0);

        Render(renderer, worldRenderer, view);
        Check.Equal(1, worldRenderer.StampsMade, "The torch's stamp is made in the first frame.");
        Render(renderer, worldRenderer, view);
        Check.Equal(0, worldRenderer.StampsMade, "It is kept for the next.");

        float before = worldRenderer.Light.FloorOf(8, 3).R;
        world.SetTile(TileLayer.Wall, 7, 3, Tiles.None); // a hole in the wall, straight in line with the torch
        Render(renderer, worldRenderer, view);
        Check.Equal(1, worldRenderer.StampsMade, "A change inside its square makes it be worked out again.");
        Check.That(worldRenderer.Light.FloorOf(8, 3).R > before + 0.2f, "And the light now passes through the hole.");
    }

    [GpuTest]
    public static void AHaloAddsToWhatIsRoundAFlame(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        PixelCanvas halo = art.Halo(WorldRenderer.HaloRadius, WorldRenderer.HaloColour);
        Check.Equal(WorldRenderer.HaloRadius * 2, halo.Width, "A halo is a disc as wide as twice its radius.");
        Check.Equal(0u, halo.GetPacked(0, 0), "Its corners are clear.");
        Check.That(halo.GetPacked(halo.Width / 2, halo.Height / 2) >> 24 > halo.GetPacked(3, halo.Height / 2) >> 24, "It is strongest in the middle.");
        var alphas = new HashSet<uint>();
        foreach (uint pixel in halo.Pixels) alphas.Add(pixel >> 24);
        Check.That(alphas.Count <= 7, $"It is painted in a few flat steps, not a smooth fade ({alphas.Count} strengths).");

        using var canvas = new GpuCanvas(renderer, 40, 40);
        renderer.Begin(canvas);
        renderer.FillRect(0, 0, 40, 40, new Rgba(50, 50, 50));
        renderer.Blend = BlendMode.Lighter;
        renderer.DrawImage(halo, 5, 5);
        renderer.End();
        PixelCanvas shown = canvas.Read();
        Check.Equal(new Rgba(50, 50, 50), shown.GetPixel(1, 1), "Outside the disc nothing is added.");
        Check.That(shown.GetPixel(20, 20).R > 100, "In the middle the halo's warm light is added to what was there.");
    }
}
