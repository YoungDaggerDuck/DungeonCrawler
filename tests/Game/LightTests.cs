// Light (engine guide §5.9, §5.10; §13 step 4; §11): the curve, stamps along lines of sight, the bounce, the
// multiply over the ground, vertex colours for what stands, glow and halos, and the grain at every scale.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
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
        Check.That(field.FloorAt(2.2, 0.2).R > 100, "And on its far side too, with nothing open there: the whole of its top is seen, and lit by the room it borders.");
        Check.Equal(Rgba.Black, field.FloorAt(40, 2), "Outside the field it is dark.");
    }

    [Test]
    public static void AThingIsLitAsTheGroundUnderItIs()
    {
        // The light picture says half of the light, so that there can be more than 1 (LightField.Said), and holds what is very light down by the ground's own tone (Kneed). A thing is tinted with the same light, up to 1: where that is not much, they are the same.
        World world = Halves.ToWorld();
        var field = new LightField();
        field.Begin(world, 0, 0, Halves.Width, Halves.Height);
        var stamp = new LightStamp();
        stamp.Make(world, 3.5, 3.5, 7.5);
        field.Add(stamp, new Rgba(255, 200, 150), 1);
        field.Finish();
        var picture = new PixelCanvas(field.FineWidth, field.FineHeight);
        field.PaintPicture(picture);
        const double fine = LightField.Fine;
        int floors = 0, dim = 0;
        for (int j = 0; j < field.FineHeight; j++)
            for (int i = 0; i < field.FineWidth; i++)
            {
                // Floor shows where the tile is open and no wall's top is drawn over it from half a tile south.
                int tx = (int)(i / fine), ty = (int)(j / fine);
                if (world.IsWall(tx, ty) || world.IsWall(tx, (int)((j + fine / 2) / fine))) continue;
                floors++;
                Rgba said = picture.GetPixel(i, j), tint = field.FloorAt((i + 0.5) / fine, (j + 0.5) / fine), shown = field.ShownAt((i + 0.5) / fine, (j + 0.5) / fine);
                Check.Equal(tint, shown, $"At the point ({i}, {j}), where floor shows, what shows and the tint agree.");
                if (said.R > 60) continue;
                dim++;
                Check.That(Math.Abs(2 * said.R - tint.R) <= 3 && Math.Abs(2 * said.G - tint.G) <= 3 && Math.Abs(2 * said.B - tint.B) <= 3, $"At the point ({i}, {j}) the picture says half of the light a thing there is tinted with ({said} and {tint}).");
            }
        Check.That(floors > 400 && dim > 60, $"Most of the room is floor that shows, and some of it is dim ({floors} points, {dim} of them dim).");
        Rgba between = field.FloorAt(4.5, 3.25), west = field.FloorAt(4.5 - 0.5 / fine, 3.25), east = field.FloorAt(4.5 + 0.5 / fine, 3.25);
        Check.That(Math.Abs(between.R - (west.R + east.R) / 2) <= 1, "Between two points the tint is their blend.");
    }

    [Test]
    public static void ATopTakesTheLightOfItsBrightestSideAndAFrontThatAtItsFoot()
    {
        // The west room of Halves, lit. The wall north of it, (3, 0), has a front; the wall between the halves, (7, 2), shows only its top, and the floor east of it is dark.
        World world = Halves.ToWorld();
        var field = new LightField();
        field.Begin(world, 0, 0, Halves.Width, Halves.Height);
        var stamp = new LightStamp();
        stamp.Make(world, 3.5, 3.5, 7.5);
        field.Add(stamp, Rgba.White, 1);
        field.Finish();

        Rgba foot = field.FloorAt(3.5, 1.25), over = field.ShownAt(3.25, 0.4), under = field.ShownAt(3.25, 0.75);
        Check.That(foot.R > 150, "The floor at the foot of the north wall is lit.");
        Check.Equal(over, under, "A front shows one light from its top to its foot,");
        Check.That(Math.Abs(over.R - foot.R) < 40, $"and that is the light on the floor at its foot ({over} and {foot}).");
        // The owner, 28 December 2026: "for most blocks/walls, they are lighter on top ... We want a coherent game!" So the top of a wall between a lit room and a dark one is lit all over by the lit one.
        Rgba lit = field.ShownAt(7.25, 1.75), dark = field.ShownAt(7.75, 1.75), beyond = field.FloorAt(8.5, 2.5);
        Check.That(lit.R > 100, $"The side of a top toward a lit room shows its light ({lit}).");
        Check.That(dark.R > lit.R * 0.85, $"So does its other side, though the floor there is dark ({dark}).");
        Check.That(beyond.R < 12, $"And that floor stays dark: the light of tops is for tops alone ({beyond}).");
        // The south wall of the room, (3, 6): its top is drawn over the near half of the floor north of it.
        Check.That(field.ShownAt(3.25, 5.75).R > 60, "The far edge of a top south of a lit room, drawn over the floor's near half, shows that floor's light.");
        // Over a front a top is no darker than the front is, on every row that is seen of it.
        World deep = new TextMap("#####", "#####", "#...#", "#...#", "#####").ToWorld();
        field.Begin(deep, 0, 0, 5, 5);
        stamp.Make(deep, 2.5, 2.5, 6);
        field.Add(stamp, Rgba.White, 1);
        field.Finish();
        Rgba front = field.ShownAt(2.25, 1.6), band = field.ShownAt(2.25, 0.75);
        Check.That(band.R >= front.R - 2, $"The band of top over a front is lit as the front is, or more ({band} and {front}).");
    }

    // The owner, 28 December 2026: "sometimes you can see tops of walls behind the current wall? Even when you shouldn't be able to see that room?" Rock two tiles broad has a room on either side, and a torch in one of them. Its top is lit from this
    // side as far as its middle and no farther: a line of light along its far edge gave away where the other room is.
    [GpuTest]
    public static void TheFarEdgeOfRockTwoTilesBroadStaysDark(Renderer2D renderer)
    {
        const int s = 1, across = 9, down = 9;
        var view = new View(across * TS * s, (down * TS + Look.TopRise) * s, s, 0, -Look.TopRise * s);
        ushort[] rocks = [Tiles.StoneWall, Tiles.EarthWall, Tiles.MossrockWall, Tiles.RimstoneWall, Tiles.BasaltWall, Tiles.SlateWall, Tiles.DeeprockWall, Tiles.SandstoneWall, Tiles.WhiteMarbleWall, Tiles.RoseMarbleWall, Tiles.SaltstoneWall];
        foreach (ushort rock in rocks)
        {
            // A room at the bottom with a torch in its middle, a wall over it on the rows 3 and 4, and a room nobody can see above that.
            World world = new TextMap([.. Enumerable.Range(0, down).Select(y => y is 0 or 3 or 4 or down - 1 ? new string('#', across) : "#" + new string(',', across - 2) + "#")]).ToWorld();
            for (int y = 0; y < down; y++)
                for (int x = 0; x < across; x++)
                    if (world.IsWall(x, y)) world.SetTile(TileLayer.Wall, x, y, rock);
            world.SetTile(TileLayer.Object, 4, 6, Tiles.Torch);
            using var lit = new WorldRenderer(world, renderer, new ArtLibrary());
            using var bright = new WorldRenderer(world, renderer, new ArtLibrary()) { Lit = false };
            PixelCanvas shown = Render(renderer, lit, view), full = Render(renderer, bright, view);
            double Share(int from, int to) // the light on a stretch of rows over the wall's foot, as a share of what they are in full light
            {
                double has = 0, of = 0;
                for (int up = from; up < to; up++)
                    for (int x = 2 * TS; x < 7 * TS; x++)
                    {
                        Rgba a = shown.GetPixel(x, view.TileY(5) - 1 - up), f = full.GetPixel(x, view.TileY(5) - 1 - up);
                        has += a.R + a.G + a.B;
                        of += f.R + f.G + f.B;
                    }
                return has / Math.Max(1, of);
            }
            string name = Tiles.Of(rock).Name;
            double front = Share(4, 14), over = Share(19, 23), far = Share(2 * TS + 2, 2 * TS + Look.TopRise);
            Check.That(front > 0.35 && over > 0.35, $"The front of {name} and the top over it are lit ({front:0.00} and {over:0.00} of full light).");
            Check.That(far < 0.03, $"The far edge of its top, toward the room nobody can see, is dark ({far:0.000} of full light).");
        }
    }

    [GpuTest]
    public static void TheEdgeOverAFrontNobodySeesIsDarkToo(Renderer2D renderer)
    {
        // The same the other way about: the torch is in the room behind the wall, and nobody is in the one before it. The edge of the top over its front would give that room away.
        const int s = 1, across = 9, down = 9;
        var view = new View(across * TS * s, (down * TS + Look.TopRise) * s, s, 0, -Look.TopRise * s);
        foreach (ushort rock in (ReadOnlySpan<ushort>)[Tiles.StoneWall, Tiles.EarthWall, Tiles.MossrockWall, Tiles.BasaltWall, Tiles.SlateWall, Tiles.DeeprockWall])
        {
            World world = new TextMap([.. Enumerable.Range(0, down).Select(y => y is 0 or 4 or 5 or down - 1 ? new string('#', across) : "#" + new string(',', across - 2) + "#")]).ToWorld();
            for (int y = 0; y < down; y++)
                for (int x = 0; x < across; x++)
                    if (world.IsWall(x, y)) world.SetTile(TileLayer.Wall, x, y, rock);
            world.SetTile(TileLayer.Object, 4, 2, Tiles.Torch);
            using var lit = new WorldRenderer(world, renderer, new ArtLibrary());
            PixelCanvas shown = Render(renderer, lit, view);
            double Mean(int from, int to) // how bright it is on a stretch of rows, counted down from the edge of the top toward the torch
            {
                double all = 0;
                for (int below = from; below < to; below++)
                    for (int x = 2 * TS; x < 7 * TS; x++)
                    {
                        Rgba a = shown.GetPixel(x, view.TileY(4) - Look.TopRise + below);
                        all += (a.R + a.G + a.B) / 3.0;
                    }
                return all / ((to - from) * 5 * TS);
            }
            double near = Mean(1, 5), far = Mean(12, 22);
            Check.That(near > 25 && far < 1.5, $"Of the top of {Tiles.Of(rock).Name} the edge toward the torch is lit and the one over its front is not ({near:0.0} and {far:0.0}).");
        }
    }

    [GpuTest]
    public static void ATorchLightsARoomAndTheFloorBehindAWallStaysDark(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = Halves.ToWorld();
        using var lit = new WorldRenderer(world, renderer, art);
        using var bright = new WorldRenderer(world, renderer, art) { Lit = false };
        const int s = 3;
        var view = new View(Halves.Width * TS * s, (Halves.Height * TS + Look.TopRise) * s, s, 0, -Look.TopRise * s);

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

        // A wall's top is dark away from open ground whatever the light: the corner of the room's own wall,
        // whose top is drawn half a tile up from its tile.
        Check.Equal(Rgba.Black, shown.GetPixel(view.TileX(0) + 4 * s, view.TileY(0) - 4 * s), "Away from open ground a wall's top is dark.");
        // And lit along the edge that meets the lit room: the top of the wall between the halves, on its west side.
        Rgba rim = shown.GetPixel(view.TileX(7) + 2 * s, view.TileY(2) + 2 * s);
        Check.That(rim.R + rim.G + rim.B > 60, $"A top's rim beside a lit room is lit ({rim}).");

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
        Mover figure = ArtTests.Figure(art, Heading.East, 10 * TS + 3, 4 * TS + 5, 1);
        MovingLight carried = new() { X = figure.X, Y = figure.Y, Reach = LightKind.Carried.Reach, Colour = LightKind.Carried.Colour, Strength = 1 };

        int wide = Halves.Width * TS, high = Halves.Height * TS + Look.TopRise;
        PixelCanvas one = Render(renderer, worldRenderer, new View(wide, high, 1, 0, -Look.TopRise), [figure], [carried]);
        for (int s = 2; s <= 6; s++)
        {
            PixelCanvas scaled = Render(renderer, worldRenderer, new View(wide * s, high * s, s, 0, -Look.TopRise * s), [figure], [carried]);
            Pixels.Same(Pixels.Enlarged(one, s), scaled, $"At scale {s} every art pixel is one flat square of {s} x {s}: light and shade step in whole art pixels.");
        }

        // And with the camera part of the way between two art pixels, the grid of art pixels still holds.
        const int k = 4;
        PixelCanvas shifted = Render(renderer, worldRenderer, new View(wide * k, high * k, k, 3, -Look.TopRise * k + 1), [figure], [carried]);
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
        // Just north of the wall at (2, 1), low enough that the wall's top covers it.
        Mover spark = new() { Picture = glow, Glow = glow, OriginX = 2, OriginY = 4, X = 2 * TS + 8, Y = TS - 1, Order = 3 };
        var view = new View(6 * TS, 3 * TS + Look.TopRise, 1, 0, -Look.TopRise);
        PixelCanvas shown = Render(renderer, worldRenderer, view, [spark]);
        Check.Equal(Rgba.Black, shown.GetPixel(2 * TS + 8, TS - 2 + Look.TopRise), "Glow behind an unlit wall is hidden by the wall's top, which is black.");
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
        int middle = 5 + WorldRenderer.HaloRadius;
        Check.That(shown.GetPixel(middle, middle).R > 70, $"In the middle the halo's warm light is added to what was there ({shown.GetPixel(middle, middle).R} over 50).");
    }

    [GpuTest]
    public static void ATilesLightIsTheSameWhicheverViewShowsIt(Renderer2D renderer)
    {
        // What holds the light's margin (WorldRenderer.LightMargin, 5: four for this, one for a thick built wall, decision 0111; review 2, M1). Two views share a column of tiles. The
        // west one can show tiles 0 to 25 (WorldRenderer: Floor(Right / TS) + 1), and what it shows at the east edge of
        // tile 25 blends tile 26. A corridor runs east along row 6 to tile 30, and a torch stands in a nook south of its end:
        // the torch sees tile 29 of the corridor round the nook's corner, and not 28, 27 nor 26. So tile 26 is lit only by
        // the bounce from 29, three steps at a half, and the west view's field must hold tile 29: one tile past what shows
        // for the blend, three for the bounce. With any margin under 4 the west view shows the shared edge dark and the east
        // view, which holds it all, lit. (Placed by number, not from the constant, so that a smaller margin fails here.)
        const int LastShown = 25, Lit = LastShown + 4, Row = 6;
        var rows = new string[14];
        for (int y = 0; y < rows.Length; y++)
            rows[y] = new string([.. Enumerable.Range(0, 56).Select(x =>
                (x, y) == (Lit + 1, Row + 1) ? 't' : y == Row && x is >= 1 and <= Lit + 1 ? '.' : '#')]);
        World world = new TextMap(rows).ToWorld();

        // The torch's own stamp: it reaches tile 29 of the corridor, and none of the three before it.
        var stamp = new LightStamp();
        stamp.Make(world, Lit + 1.5, Row + 1.5, Tiles.Of(Tiles.Torch).Light!.Reach);
        float Share(int x, int y) => stamp.Covers(x, y) ? stamp.Share[(y - stamp.Y0) * stamp.Size + (x - stamp.X0)] : 0f;
        Check.That(Share(Lit, Row) > 0.3f, $"The torch sees tile {Lit} of the corridor round the nook's corner ({Share(Lit, Row):0.00}).");
        for (int x = LastShown; x < Lit; x++)
            Check.Equal(0f, Share(x, Row), $"It does not see tile {x}: that is lit by the bounce alone.");

        var art = new ArtLibrary();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        var west = new View(24 * TS, 14 * TS, 1, 0, 0);       // shows tiles 0 to 25; the torch's light lies four past
        var east = new View(24 * TS, 14 * TS, 1, 22 * TS, 0); // tiles 21 to 47: all of it inside
        using var canvas = new GpuCanvas(renderer, 24 * TS, 14 * TS, depth: true);
        var westLight = new Rgba[14 * 2];
        renderer.Begin(canvas);
        worldRenderer.Draw(west, 0, []);
        renderer.End();
        for (int y = 0; y < 14; y++)
            (westLight[y * 2], westLight[y * 2 + 1]) = (worldRenderer.Light.ShownAt(LastShown + 1.0, y + 0.5), worldRenderer.Light.FloorAt(LastShown + 1.0, y + 0.5));
        renderer.Begin(canvas);
        worldRenderer.Draw(east, 0, []);
        renderer.End();
        for (int y = 0; y < 14; y++)
        {
            Check.Equal(worldRenderer.Light.ShownAt(LastShown + 1.0, y + 0.5), westLight[y * 2], $"The light shown at the east edge of tile ({LastShown}, {y}) is the same in both views.");
            Check.Equal(worldRenderer.Light.FloorAt(LastShown + 1.0, y + 0.5), westLight[y * 2 + 1], $"So is what something standing there is lit by.");
        }
        Check.That(westLight[Row * 2].R > 4, $"Some of the torch's light comes that far by the bounce ({westLight[Row * 2]}).");
    }
}
