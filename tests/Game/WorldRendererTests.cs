// The world on screen (engine guide §13, step 3; §11): a figure hidden behind one wall and in front of
// another, the standing pass in any order, a renderer kept up to date against one made fresh, the GPU's
// depth buffer against sorting on the CPU, the camera and the pointer.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class WorldRendererTests
{
    const int TS = World.TS;

    static PixelCanvas Render(Renderer2D renderer, WorldRenderer worldRenderer, in View view, ReadOnlySpan<Mover> movers = default, double clock = 0)
    {
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        renderer.Begin(canvas);
        worldRenderer.Draw(view, clock, movers);
        renderer.End();
        return canvas.Read();
    }

    // One wall block alone on open ground, with room all round it.
    static readonly TextMap Block = new(
        "..........",
        "..........",
        "..........",
        "..........",
        ".....#....",
        "..........",
        "..........",
        "..........");

    [GpuTest]
    public static void AFigureIsHiddenBehindOneWallAndStandsInFrontOfAnother(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        const int s = 3;
        var view = new View(Block.Width * TS * s, Block.Height * TS * s, s, 0, 0);

        // The wall is the tile (5, 4): its face is drawn on its own tile, from y = 64 to 80, and the band of
        // its top above that, from y = 56. A stands just north of it, with its feet at y = 63: the top hides
        // it as far up as the wall's top is drawn. B stands just south of it, feet at y = 86, and covers the face; a little
        // to the east, since they are two tiles high and one would stand before all of the other.
        Mover a = ArtTests.Figure(art, Heading.South, 5.5 * TS, 63, 1);
        Mover b = ArtTests.Figure(art, Heading.North, 5.5 * TS + 9, 86, 2);

        World world = Block.ToWorld();
        using var withWall = new WorldRenderer(world, renderer, art) { Lit = false };
        PixelCanvas both = Render(renderer, withWall, view, [a, b]);
        PixelCanvas onlyWorld = Render(renderer, withWall, view);
        Repo.SaveShot("look/hidden-and-in-front.png", both);

        World open = Block.ToWorld();
        open.SetTile(TileLayer.Wall, 5, 4, Tiles.None);
        using var noWall = new WorldRenderer(open, renderer, art) { Lit = false };
        PixelCanvas onlyA = Render(renderer, noWall, view, [a]);
        PixelCanvas onlyB = Render(renderer, noWall, view, [b]);
        PixelCanvas bare = Render(renderer, noWall, view);

        // The top draws back from open ground by up to two pixels, so the rows from two below its highest
        // are solid across the middle of the wall.
        int capTop = (4 * TS - Look.TopRise) * s, solid = (4 * TS - Look.TopRise + 2) * s, wallBase = 5 * TS * s;
        int hidden = 0, shown = 0, inFront = 0;
        for (int y = 0; y < view.Height; y++)
        {
            for (int x = (5 * TS + 3) * s; x < (6 * TS - 3) * s; x++)
            {
                bool pixelOfA = onlyA.GetPacked(x, y) != bare.GetPacked(x, y), pixelOfB = onlyB.GetPacked(x, y) != bare.GetPacked(x, y);
                // (Where the southern figure's head reaches up over the top, it covers that too.)
                if (pixelOfA && !pixelOfB && y >= solid)
                {
                    Check.Equal(onlyWorld.GetPacked(x, y), both.GetPacked(x, y), $"At ({x}, {y}) the figure north of the wall is hidden by the wall's top.");
                    hidden++;
                }
                if (pixelOfA && y < capTop)
                {
                    Check.Equal(onlyA.GetPacked(x, y), both.GetPacked(x, y), $"At ({x}, {y}), above the wall's top, the figure north of the wall shows.");
                    shown++;
                }
                if (pixelOfB && y < wallBase)
                {
                    Check.Equal(onlyB.GetPacked(x, y), both.GetPacked(x, y), $"At ({x}, {y}) the figure south of the wall is drawn over the wall.");
                    if (y >= 4 * TS * s) inFront++;
                }
            }
        }
        Check.That(hidden > 12 * s * s, $"The northern figure's feet and shins are behind the wall's top ({hidden} pixels).");
        Check.That(shown > 60 * s * s, $"The rest of it shows above the wall ({shown} pixels).");
        Check.That(inFront > 30 * s * s, $"The southern figure covers a good part of the wall's face ({inFront} pixels).");
    }

    [GpuTest]
    public static void TheStandingPassInAnyOrderGivesTheSamePixels(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = ArtTests.Room.ToWorld();
        var view = new View(ArtTests.Room.Width * TS * 2, (ArtTests.Room.Height * TS + Look.TopRise) * 2, 2, 0, -Look.TopRise * 2);
        // No two of these share a base line with each other or with a tile.
        Mover[] movers =
        [
            ArtTests.Figure(art, Heading.South, 2.5 * TS, 4 * TS - 4.25, 1),
            ArtTests.Figure(art, Heading.East, 7.5 * TS, 3.5 * TS + 0.5, 2),
            ArtTests.Figure(art, Heading.North, 8 * TS, 6 * TS + 2.75, 3),
            ArtTests.Figure(art, Heading.West, 3 * TS, 8 * TS + 4.5, 4),
            ArtTests.Figure(art, Heading.South, 3.3 * TS, 8 * TS + 7.25, 5), // overlaps the one before, nearer
        ];

        using var worldRenderer = new WorldRenderer(world, renderer, art); // lit: the light must not depend on the order either
        PixelCanvas inOrder = Render(renderer, worldRenderer, view, movers);
        Repo.SaveShot("look/room-lit.png", inOrder);
        for (int seed = 1; seed <= 5; seed++)
        {
            worldRenderer.Shuffle = new Mulberry32(seed);
            Pixels.Same(inOrder, Render(renderer, worldRenderer, view, movers), $"Shuffled by seed {seed}, the standing pass gives the same pixels as in its set order.");
        }
    }

    [GpuTest]
    public static void TheDepthBufferGivesWhatSortingWouldGive(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = ArtTests.Room.ToWorld();
        Mover[] movers =
        [
            ArtTests.Figure(art, Heading.South, 2.5 * TS, 4 * TS - 4, 1),
            ArtTests.Figure(art, Heading.East, 7.5 * TS, 3.5 * TS, 2),
            ArtTests.Figure(art, Heading.North, 8 * TS, 6 * TS + 2, 3),
            ArtTests.Figure(art, Heading.West, 3 * TS, 8 * TS + 4, 4),
        ];
        PixelCanvas sorted = Overview.Paint(world, art, 0, 0, ArtTests.Room.Width, ArtTests.Room.Height, 0, movers);

        using var worldRenderer = new WorldRenderer(world, renderer, art) { Lit = false }; // the overview is painted at full brightness
        var view = new View(sorted.Width, sorted.Height, 1, 0, -Look.TopRise);
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        renderer.Begin(canvas);
        renderer.FillRect(0, 0, view.Width, view.Height, Palette.Ink); // the overview's ground colour
        worldRenderer.Draw(view, 0, movers);
        renderer.End();

        Pixels.Same(sorted, canvas.Read(), "The GPU's depth buffer and the CPU's sorting from north to south draw the same picture.");
    }

    [GpuTest]
    public static void ARendererKeptUpToDateDrawsWhatOneMadeFreshDraws(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        // Three chunks by three of earth, with a scattering of everything.
        var random = new Mulberry32(2026);
        var rows = new string[48];
        for (int y = 0; y < 48; y++)
            rows[y] = new string([.. Enumerable.Range(0, 48).Select(_ => ".....,,ee##tf "[random.Below(14)])]);
        World world = new TextMap(rows).ToWorld(-16, -16);

        View[] views =
        [
            new View(480, 270, 1, -16 * TS, -16 * TS),
            new View(480, 270, 2, -3 * TS * 2, -2 * TS * 2),
            new View(480, 270, 3, 9 * TS * 3 + 5, 11 * TS * 3 + 7),
        ];
        // Rimstone, the ring's kinds, what lies flat (roots, loose stones, flowers, a lily), which is painted with the
        // ground, and the natural places' grounds, waters, turfrock and trees, which sway by the clock, are changed too.
        ushort[] grounds = [Tiles.None, Tiles.EarthGround, Tiles.StoneGround, Tiles.RimstoneGround, Tiles.Loam, Tiles.Ash,
            Tiles.Grass, Tiles.SkyGrass, Tiles.SkyPetalfall, Tiles.Silt, Tiles.SkySilt, Tiles.StillWater, Tiles.SpringWater];
        ushort[] walls = [Tiles.None, Tiles.None, Tiles.EarthWall, Tiles.StoneWall, Tiles.RimstoneWall, Tiles.MossrockWall, Tiles.BasaltWall, Tiles.DeeprockWall, Tiles.TurfEarthWall, Tiles.CastleWall, Tiles.TimberWall];
        ushort[] floors = [Tiles.None, Tiles.OakFloor, Tiles.PalmFloor, Tiles.CherryFloor, Tiles.PineFloor];
        ushort[] objects = [Tiles.None, Tiles.None, Tiles.Torch, Tiles.Fence, Tiles.Fence, Tiles.PicketFence, Tiles.WattleFence, Tiles.OakDoor, Tiles.CastleDoorOpen, Tiles.Workbench, Tiles.Roots, Tiles.LooseStones,
            Tiles.Flowers, Tiles.FlowerStems, Tiles.BlossomTree, Tiles.BareTree, Tiles.Reeds, Tiles.PaleLily, Tiles.Greatfern];

        using var kept = new WorldRenderer(world, renderer, art);
        foreach (View view in views) Render(renderer, kept, view); // it has seen everything before any change

        for (int round = 0; round < 6; round++)
        {
            // A stretch of fences and floors that every round changes at its places: each reads the tiles round it.
            for (int i = 0; i < 24; i++)
                world.SetTile(i % 3 == 0 ? TileLayer.Floor : TileLayer.Object, 2 + random.Below(9), 2 + random.Below(6), i % 3 == 0 ? floors[random.Below(floors.Length)] : objects[random.Below(7)]);
            for (int i = 0; i < 40; i++)
            {
                int x = -16 + random.Below(48), y = -16 + random.Below(48);
                switch (random.Below(4))
                {
                    case 0: world.SetTile(TileLayer.Ground, x, y, grounds[random.Below(grounds.Length)]); break;
                    case 1: world.SetTile(TileLayer.Wall, x, y, walls[random.Below(walls.Length)]); break;
                    case 2: world.SetTile(TileLayer.Floor, x, y, floors[random.Below(floors.Length)]); break;
                    default: world.SetTile(TileLayer.Object, x, y, objects[random.Below(objects.Length)]); break;
                }
            }
            if (round == 3)
            {
                // A chunk going and coming back changes what its neighbours' edges have beside them.
                Chunk gone = world.GetChunk(0, 0)!;
                world.RemoveChunk(0, 0);
                Render(renderer, kept, views[1]);
                world.AddChunk(gone);
            }

            using var fresh = new WorldRenderer(world, renderer, art);
            for (int v = 0; v < views.Length; v++)
            {
                PixelCanvas keptPicture = Render(renderer, kept, views[v], clock: round * 0.37);
                PixelCanvas freshPicture = Render(renderer, fresh, views[v], clock: round * 0.37);
                Pixels.Same(freshPicture, keptPicture, $"After round {round} of changes, view {v} of the renderer that followed them is the same as one made fresh.");
                if (round == 5 && v == 1) Repo.SaveShot("look/after-random-edits.png", keptPicture);
            }
        }
    }

    [GpuTest]
    public static void AStillViewPaintsNothingAndTakesFewBatches(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = ArtTests.Room.ToWorld();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        var view = new View(640, 360, 2, -40, -40);

        Render(renderer, worldRenderer, view);
        Check.That(worldRenderer.ChunksPainted > 0, "The first frame paints the chunks it shows.");
        Render(renderer, worldRenderer, view);
        Check.Equal(0, worldRenderer.ChunksPainted, "The next frame of a still view paints no chunk.");
        Check.That(renderer.Uploads <= 2, "And it uploads nothing but the frame's light, on the ground and on the walls.");
        Check.Equal(0, worldRenderer.StampsMade, "And it works out no light stamp again.");
        Check.That(renderer.Batches <= 16, $"A frame of the world takes a handful of batches, but it took {renderer.Batches}.");
        Check.That(worldRenderer.WallRowsDrawn > 4 && worldRenderer.WallRowsDrawn <= ArtTests.Room.Height, $"The walls were drawn a row of tiles at a time ({worldRenderer.WallRowsDrawn} rows), not a wall at a time.");
        Check.That(worldRenderer.StandingDrawn is > 0 and < 20, "The standing pass drew what stands in the room, and no wall.");

        world.SetTile(TileLayer.Wall, 3, 3, Tiles.EarthWall);
        Render(renderer, worldRenderer, view);
        Check.Equal(1, worldRenderer.ChunksPainted, "One changed tile makes its one chunk paint again.");
    }

    [GpuTest]
    public static void ChunksOutOfSightAreLetGoAndPaintedAheadWhenThereIsTime(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = new TextMap(Enumerable.Repeat(new string('.', 16 * 14), 16 * 14).ToArray()).ToWorld();
        using var worldRenderer = new WorldRenderer(world, renderer, art);

        // Walking a small view across a wide world must not keep every chunk it ever saw.
        for (int step = 0; step < 14 * 4; step++)
            Render(renderer, worldRenderer, new View(320, 180, 1, step * 4 * TS, step * 4 * TS));
        Check.That(worldRenderer.ChunksKept <= 80, $"Only the chunks near the view are kept, but {worldRenderer.ChunksKept} were.");

        var view = new View(320, 180, 1, 100 * TS, 100 * TS);
        Render(renderer, worldRenderer, view);
        Render(renderer, worldRenderer, view);
        Check.Equal(0, worldRenderer.TilesPainted, "A second frame of the same view paints no tile.");
        int before = worldRenderer.ChunksReady;
        Check.That(worldRenderer.PaintAhead(view, 1, 0), "With time to spare, a chunk just outside the view is begun.");
        Check.Equal(WorldRenderer.AheadRows * Chunk.Size, worldRenderer.TilesPainted, "A strip of one, and never more a call.");
        for (int call = 1; call < Chunk.Size / WorldRenderer.AheadRows; call++) worldRenderer.PaintAhead(view, 1, 0);
        Check.Equal(before + 1, worldRenderer.ChunksReady, "A chunk that is begun is finished before another is started.");
        Check.Equal(Chunk.Area, worldRenderer.TilesPainted, "Four calls paint the whole of it.");
        worldRenderer.PaintAhead(view, 1, 0);
        Check.Equal(before + 1, worldRenderer.ChunksReady, "The call after that begins the next.");

        // Left alone, all that lies within Buffer tiles of the view is painted, every way, and a view moved that far shows nothing that has to be painted first (decision 0151).
        int calls = 0;
        while (worldRenderer.PaintAhead(view, 0, 0)) calls++;
        foreach ((int dx, int dy) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (1, 1) })
        {
            Render(renderer, worldRenderer, new View(320, 180, 1, (100 + dx * (WorldRenderer.Buffer - 1)) * TS, (100 + dy * (WorldRenderer.Buffer - 1)) * TS));
            Check.Equal(0, worldRenderer.TilesPainted, $"Moved {WorldRenderer.Buffer - 1} tiles by ({dx}, {dy}), the view shows what was painted already ({calls} strips).");
        }

        // A chunk painted a strip at a time is the chunk painted at once.
        var strips = new BakedChunk(3, 2);
        var whole = new BakedChunk(3, 2);
        World cave = GenTests.Whole(1);
        while (!ChunkBaker.Bake(cave, strips, 3)) { }
        ChunkBaker.Bake(cave, whole);
        Check.That(strips.Ground.SamePixels(whole.Ground) && strips.Walls.SamePixels(whole.Walls), "Painted in strips, a chunk's pictures are the same as painted at once.");
        Check.That(strips.WallRows == whole.WallRows && strips.Lights.SequenceEqual(whole.Lights), "And so are its lists.");
    }

    [Test]
    public static void TheScaleShowsAbout250ArtPixelsOfHeight()
    {
        Check.Equal(3, Camera.ScaleFor(1280, 720), "At 1280 x 720 the scale is 3.");
        Check.Equal(4, Camera.ScaleFor(1920, 1080), "At 1920 x 1080 the scale is 4.");
        Check.Equal(2, Camera.ScaleFor(640, 360), "The scale is never under 2 by itself.");
        Check.Equal(12, Camera.ScaleFor(7680, 4320), "The scale is never over 12 by itself.");
        Check.Equal(2, Camera.ScaleFor(600, 1080), "A narrow window is fitted by its width.");
        Check.Equal(1, Camera.ScaleFor(640, 360, -5), "Zoom steps take it down to 1 and no further.");
        Check.Equal(14, Camera.ScaleFor(1920, 1080, 30), "Zoom steps take it up to 14 and no further.");
    }

    [Test]
    public static void TheCameraKeepsToItsTargetAndLandsOnWholePixels()
    {
        var camera = new Camera();
        camera.SnapTo(100, 50);
        View view = camera.Frame(1280, 720);
        Check.Equal(3, view.S, "The view takes its scale from the window.");
        Check.Equal(100 * 3 - 640, view.CamX, "The camera's corner is its middle times S less half the window.");
        Check.Equal(50 * 3 - 360, view.CamY, "And the same down the screen.");

        // The owner, 31 December 2026: "Just fix that so camera is snappy!" (decision 0248). Whoever is followed is on the same pixel of the screen every frame, whatever the window's size.
        foreach ((int w, int h) in new[] { (1280, 720), (1367, 769), (1920, 1080) })
            for (int i = 0; i < 400; i++)
            {
                (double x, double y) = (100 + i * 1.237, 50 - i * 0.731);
                camera.Follow(x, y, 0, 0, 1.0 / 60);
                View at = camera.Frame(w, h);
                Check.Equal((w / 2, h / 2), (at.MoverX(x), at.MoverY(y)), $"Followed in a window of {w} by {h}, a thing stays in the middle of it, to the pixel.");
            }
        // Only where they look at something it goes there slowly, and all the way back.
        camera.Follow(200, 50, 60, 0, 1.0 / 60);
        Check.That(camera.X is > 200 and < 220, "A sixtieth of a second moves its look part of the way.");
        for (int i = 0; i < 600; i++) camera.Follow(200, 50, 60, 0, 1.0 / 60);
        Check.Near(260, camera.X, 0.01, "In time it is there.");
        for (int i = 0; i < 600; i++) camera.Follow(200, 50, 0, 0, 1.0 / 60);
        Check.Equal(200.0, camera.X, "And back again.");
        camera.SnapTo(200, 50);

        camera.ShakeX = 2;
        Check.Equal(view.CamX + 100 * 3 + 2 * 3, camera.Frame(1280, 720).CamX, "A shake moves the view by whole art pixels.");
    }

    [Test]
    public static void ThingsLandWhereTheGuideSays()
    {
        var view = new View(1280, 720, 3, 100, 40);
        Check.Equal(5 * 16 * 3 - 100, view.TileX(5), "A tile's left edge is tx · TS · S − camX.");
        Check.Equal(Num.RoundToInt(81.4 * 3) - 100, view.MoverX(81.4), "Something that moves lands on round(x · S) − camX: a whole window pixel.");
        Check.Equal(81 * 3 - 100, view.SpeckX(81.4), "A speck lands on round(x) · S − camX: a whole art pixel.");
        (double gx, double gy) = view.GroundAt(view.TileX(5), view.TileY(7));
        Check.Near(5 * 16, gx, 1e-9, "The ground under a tile's corner is that tile's corner.");
        Check.Near(7 * 16, gy, 1e-9, "And the same down the screen.");
    }

    [Test]
    public static void ThePointerFindsAWallByItsFaceOrItsTop()
    {
        World world = Block.ToWorld(); // a wall at (5, 4), with open ground south of it
        var view = new View(480, 384, 3, 0, 0);
        double x = (5 * TS + 8) * 3;

        Check.Equal((5, 4), view.TileAt(world, x, (4 * TS + 2) * 3), "Pointing at the top of a wall's face finds the wall.");
        Check.Equal((5, 4), view.TileAt(world, x, (5 * TS - 3) * 3), "Pointing at the foot of the face finds the wall.");
        Check.Equal((5, 4), view.TileAt(world, x, (4 * TS - Look.TopRise + 1) * 3), "Pointing at the wall's top finds the wall, though the top is drawn over the tile north of it.");
        Check.Equal((5, 3), view.TileAt(world, x, (4 * TS - Look.TopRise - 2) * 3), "Pointing just above the top finds the ground north of the wall.");
        Check.Equal((5, 5), view.TileAt(world, x, (5 * TS + 2) * 3), "Pointing just below the wall's foot finds the ground south of it.");
        Check.Equal((2, 2), view.TileAt(world, (2 * TS + 3) * 3, (2 * TS + 9) * 3), "Pointing at open ground finds that tile.");
        Check.Equal((2, 2), view.TileAt(world, (2 * TS + 3) * 3, (3 * TS - 1) * 3), "The foot of a tile with no wall south of it is that tile.");

        // Two walls, one north of the other: (1, 1) shows only its top, and (1, 2) its top and its face.
        World thick = new TextMap("....", ".#..", ".#..", "....").ToWorld();
        double tx = (TS + 8) * 3;
        Check.Equal((1, 1), view.TileAt(thick, tx, (TS - 2) * 3), "A wall with no face is found by its top, which is drawn over the foot of the tile north of it.");
        Check.Equal((1, 1), view.TileAt(thick, tx, (TS + 3) * 3), "And over the far half of its own tile.");
        Check.Equal((1, 2), view.TileAt(thick, tx, (2 * TS - 2) * 3), "Over the near half of its own tile it is the top of the wall south of it that shows.");
        Check.Equal((1, 2), view.TileAt(thick, tx, (3 * TS - 3) * 3), "And that wall's face is on its own tile.");
        Check.Equal((1, 0), view.TileAt(thick, tx, (TS - Look.TopRise - 2) * 3), "Above the northern wall's top is the ground north of it.");
    }

    // A field of sky grass with a tree at (5, 6), its edges a wall of rock.
    static World Grove(ushort tree = Tiles.BlossomTree)
    {
        var rows = new string[10];
        for (int y = 0; y < rows.Length; y++) rows[y] = new string('^', 12);
        World world = new TextMap(rows).ToWorld();
        world.SetTile(TileLayer.Object, 5, 6, tree);
        return world;
    }

    [GpuTest]
    public static void ATreeHidesWhatIsBehindItAndIsHiddenByWhatIsInFront(Renderer2D renderer)
    {
        // A tree's crown stands well above its tile (decision 0076): a figure north of it, behind the crown, is hidden
        // where the crown is; one south of it is drawn over the trunk.
        var art = new ArtLibrary();
        World world = Grove();
        var view = new View(12 * TS, 10 * TS, 1, 0, 0);
        using var worldRenderer = new WorldRenderer(world, renderer, art) { Lit = false, SeesThrough = false };
        PixelCanvas alone = Render(renderer, worldRenderer, view);
        world.SetTile(TileLayer.Object, 5, 6, Tiles.None);
        PixelCanvas bare = Render(renderer, worldRenderer, view);
        world.SetTile(TileLayer.Object, 5, 6, Tiles.BlossomTree);
        Mover behind = ArtTests.Figure(art, Heading.South, 5.5 * TS, 4 * TS + 10, 1);
        PixelCanvas withBehind = Render(renderer, worldRenderer, view, [behind]);
        Mover before = ArtTests.Figure(art, Heading.North, 5.5 * TS, 7 * TS + 4, 2);
        PixelCanvas withBefore = Render(renderer, worldRenderer, view, [before]);
        Repo.SaveShot("places/tree-behind.png", Pixels.Enlarged(withBehind, 4));
        Repo.SaveShot("places/tree-before.png", Pixels.Enlarged(withBefore, 4));
        int crown = 0, hidden = 0, covered = 0;
        // (What stands of it: its shade and the petals round its foot lie on the ground, under a figure.)
        Picture stands = art.Object(Tiles.BlossomTree, ObjectArt.PictureAt(Tiles.BlossomTree, 5, 6, 0));
        for (int y = 0; y < view.Height; y++)
            for (int x = 0; x < view.Width; x++)
            {
                int u = x - (5 * TS + TS / 2 - stands.OriginX), v = y - (7 * TS - stands.OriginY);
                bool tree = u >= 0 && v >= 0 && u < stands.Width && v < stands.Height && stands.Colour.GetPixel(u, v).A > 0 && alone.GetPacked(x, y) != bare.GetPacked(x, y);
                if (!tree) continue;
                crown++;
                if (withBehind.GetPacked(x, y) == alone.GetPacked(x, y)) hidden++;
                if (withBefore.GetPacked(x, y) != alone.GetPacked(x, y)) covered++;
            }
        int figureShows = 0;
        for (int y = 0; y < view.Height; y++)
            for (int x = 0; x < view.Width; x++)
                if (withBehind.GetPacked(x, y) != alone.GetPacked(x, y)) figureShows++;
        Check.That(crown > 600, $"The tree stands, its crown above its tile ({crown} pixels).");
        Check.Equal(crown, hidden, "Every pixel of the tree is drawn over the figure behind it.");
        Check.That(figureShows > 40, $"The figure behind shows where the tree is not ({figureShows} pixels).");
        Check.That(covered > 60, $"The figure in front is drawn over the tree ({covered} pixels of it).");
    }

    [GpuTest]
    public static void FramesWithACrownSeenThroughMakeNothingNew(Renderer2D renderer)
    {
        // The player behind a broad tree that is seen through: 240 frames of it allocate nothing (review 3, N8).
        var art = new ArtLibrary();
        World world = Grove(Tiles.LeafTree);
        var view = new View(12 * TS, 10 * TS, 1, 0, 0);
        using var sees = new WorldRenderer(world, renderer, art);
        Mover[] behind = [ArtTests.Figure(art, Heading.South, 5.5 * TS, 5 * TS + 6, 0)];
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        for (int i = 0; i < 240; i++)
        {
            renderer.Begin(canvas);
            sees.Draw(view, i / 20.0, behind);
            renderer.End();
        }
        Check.Equal(1, sees.SeenThrough, "The crown is seen through.");
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 240; i++)
        {
            renderer.Begin(canvas);
            sees.Draw(view, 12 + i / 20.0, behind);
            renderer.End();
        }
        Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, "240 frames with a crown seen through make nothing new.");
    }

    [GpuTest]
    public static void InTheNorthOfTheWorldTooWhoeverIsBehindACrownIsSeen(Renderer2D renderer)
    {
        // (A base line of 0 is for none said, and north of the middle of the world every place is under 0: there nobody was seen through a tree.)
        var art = new ArtLibrary();
        var world = new World(0);
        world.AddChunk(new Chunk(0, -2));
        for (int y = -32; y < -16; y++)
            for (int x = 0; x < 16; x++) world.SetTile(TileLayer.Ground, x, y, Tiles.SkyGrass);
        world.SetTile(TileLayer.Object, 5, -26, Tiles.LeafTree);
        var view = new View(12 * TS, 10 * TS, 1, 0, -32 * TS);
        using var sees = new WorldRenderer(world, renderer, art) { Lit = false, Wind = 0 };
        Render(renderer, sees, view, [ArtTests.Figure(art, Heading.South, 5.5 * TS, -27 * TS + 6, 0)]);
        Check.Equal(1, sees.SeenThrough, "The player behind it is seen through it.");
        Render(renderer, sees, view, [ArtTests.Figure(art, Heading.South, 5.5 * TS, -25 * TS + 6, 0)]);
        Check.Equal(0, sees.SeenThrough, "Before it they hide it themselves.");
    }

    [GpuTest]
    public static void AFigureBehindACrownIsSeenThroughIt(Renderer2D renderer)
    {
        // A broad tree hides three tiles north of its trunk. While the player's figure stands there the whole of it is seen through (decision 0199): what is behind it, them and the grass, shows by three fifths and it by two, and no pixel of it is dropped. A critter behind a
        // crown is hidden still; with the setting off nothing is seen through; nor is it for a figure beside the tree or in front of it.
        var art = new ArtLibrary();
        foreach (ushort tree in new[] { Tiles.LeafTree, Tiles.Spruce, Tiles.Birch })
        {
            World world = Grove(tree);
            var view = new View(12 * TS, 10 * TS, 1, 0, 0);
            using var sees = new WorldRenderer(world, renderer, art) { Lit = false, Wind = 0 };
            using var whole = new WorldRenderer(world, renderer, art) { Lit = false, Wind = 0, SeesThrough = false };
            Mover behind = ArtTests.Figure(art, Heading.South, 5.5 * TS, 5 * TS + 6, 0); // (the player themselves: what they hold is a mover of its own, 1)
            PixelCanvas alone = Render(renderer, whole, view), hidden = Render(renderer, whole, view, [behind]), through = Render(renderer, sees, view, [behind]);
            Check.Equal(1, sees.SeenThrough, $"A {Tiles.Of(tree).Name} with the player behind it is seen through.");
            // Where the figure would lie with no tree: its pixels drawn on bare grass.
            world.SetTile(TileLayer.Object, 5, 6, Tiles.None);
            PixelCanvas bare = Render(renderer, whole, view), open = Render(renderer, whole, view, [behind]);
            world.SetTile(TileLayer.Object, 5, 6, tree);
            Picture picture = art.Object(tree, ObjectArt.PictureAt(tree, 5, 6, 0));
            int left = 5 * TS + TS / 2 - picture.OriginX, top = 7 * TS - picture.OriginY, behindIt = 0, mixed = 0, shownWhole = 0, all = 0, clear = 0;
            for (int y = 0; y < view.Height; y++)
                for (int x = 0; x < view.Width; x++)
                {
                    int u = x - left, v = y - top;
                    if (u < 0 || v < 0 || u >= picture.Width || v >= picture.Height || picture.Colour.GetPixel(u, v).A == 0) continue;
                    // Each pixel of it, its trunk's too, is two fifths of its own and three of what lies behind. (Round its foot that is ground in its own shade, which is not seen with the tree taken away.)
                    Rgba own = alone.GetPixel(x, y), back = open.GetPixel(x, y), seen = through.GetPixel(x, y);
                    static bool Between(byte t, byte f, byte s) => Math.Abs(f + (t - f) * Look.SeenThrough - s) <= 2.5;
                    bool so = Between(own.R, back.R, seen.R) && Between(own.G, back.G, seen.G) && Between(own.B, back.B, seen.B);
                    all++;
                    if (so) clear++;
                    if (open.GetPacked(x, y) == bare.GetPacked(x, y)) continue;
                    behindIt++;
                    if (so) mixed++;
                    if (hidden.GetPacked(x, y) == open.GetPacked(x, y)) shownWhole++;
                }
            Console.WriteLine($"    behind a {Tiles.Of(tree).Name}: {behindIt} pixels of the figure lie behind it, {mixed} show through it, {shownWhole} with the setting off; {clear} of its own {all} are clear");
            Check.That(behindIt > 60, $"The figure stands behind the {Tiles.Of(tree).Name} ({behindIt} of its pixels).");
            Check.That(mixed * 100 >= behindIt * 97 && clear * 100 >= all * 92, $"All of the figure behind it shows through it, and the whole of the tree is as clear, its trunk too ({mixed} of {behindIt}, {clear} of {all}).");
            Check.That(shownWhole * 20 <= behindIt, $"With the setting off, it hides them ({shownWhole} of {behindIt}).");
            if (tree == Tiles.LeafTree) Repo.SaveShot("places/tree-seen-through.png", Pixels.Enlarged(through, 4));

            // A critter there is hidden: a crown is seen through for the player alone.
            Mover critter = behind with { Order = 3 };
            Render(renderer, sees, view, [critter]);
            Check.Equal(0, sees.SeenThrough, "Nothing is seen through for a critter.");
            // Nor the player beside the tree, or in front of it.
            Render(renderer, sees, view, [ArtTests.Figure(art, Heading.South, 10.5 * TS, 5 * TS + 6, 0)]);
            Check.Equal(0, sees.SeenThrough, "Nor for the player beside the tree, clear of its crown.");
            Render(renderer, sees, view, [ArtTests.Figure(art, Heading.North, 5.5 * TS, 7 * TS + 6, 0)]);
            Check.Equal(0, sees.SeenThrough, "Nor for the player in front of it.");
        }
        // It fades as they go in behind it, and is never clearer than it is to be.
        float last = 0;
        for (int into = 0; into < 30; into++)
        {
            float now = WorldRenderer.ClearFor(100, 80 + into, 60, 80, 80, 200);
            Check.That(now >= last && now <= 1 - Look.SeenThrough + 1e-6 && now - last < 0.2, $"A pixel farther in it is as clear or a little clearer ({last:0.00}, then {now:0.00}).");
            last = now;
        }
        Check.That(last > 1 - Look.SeenThrough - 0.01, $"And well in behind it as clear as it gets ({last:0.00}).");
        Check.Equal(0f, WorldRenderer.ClearFor(100, 200, 60, 80, 80, 200), "Before it, it is whole.");
    }

    [GpuTest]
    public static void ATreeAtTheScreensEdgeDoesNotPop(Renderer2D renderer)
    {
        // A broadleaf is three tiles across (decision 0090): its crown reaches a tile and a half from its trunk. One whose
        // trunk stands a tile off the left of the view, or the right, still shows its crown in the view: what stands is
        // gathered WorldRenderer.SideMargin tiles past the view either side. With no margin the crown is not there until
        // the trunk's tile is, and pops in as the player walks.
        var art = new ArtLibrary();
        var rows = new string[12];
        for (int y = 0; y < rows.Length; y++) rows[y] = new string('^', 20);
        World world = new TextMap(rows).ToWorld();
        world.SetTile(TileLayer.Object, 7, 8, Tiles.LeafTree);
        world.SetTile(TileLayer.Object, 12, 8, Tiles.LeafTree);
        using var worldRenderer = new WorldRenderer(world, renderer, art) { Lit = false, Wind = 0 };
        PixelCanvas whole = Render(renderer, worldRenderer, new View(20 * TS, 12 * TS, 1, 0, 0));
        // The view between the two trunks: its first tile the one past the first trunk's, its last the one before the other's.
        int left = 8 * TS, wide = 4 * TS;
        PixelCanvas between = Render(renderer, worldRenderer, new View(wide, 12 * TS, 1, left, 0));
        Repo.SaveShot("meadow/tree-at-the-edge.png", Pixels.Enlarged(Pixels.Row(4, whole, between), 2));
        world.SetTile(TileLayer.Object, 7, 8, Tiles.None);
        world.SetTile(TileLayer.Object, 12, 8, Tiles.None);
        PixelCanvas bare = Render(renderer, worldRenderer, new View(wide, 12 * TS, 1, left, 0));
        int crown = 0;
        for (int y = 0; y < between.Height; y++)
            for (int x = 0; x < wide; x++)
            {
                Check.That(between.GetPacked(x, y) == whole.GetPacked(left + x, y), $"The view between two trees shows at ({x}, {y}) what the whole view shows there.");
                if (between.GetPacked(x, y) != bare.GetPacked(x, y)) crown++;
            }
        Check.That(crown > 300, $"The crowns of trees whose trunks stand a tile off either side reach into the view ({crown} pixels).");
        Check.That(WorldRenderer.SideMargin * TS >= ObjectArt.BroadWidth / 2, "The side margin is as wide as half the broadest picture that stands.");
    }

    [GpuTest]
    public static void TheWindMovesACrownAndNothingIsBakedAgain(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        // The trees still painted by the older painter, each design.
        ushort[] painted = [Tiles.YoungTree, Tiles.Spruce, Tiles.YoungSpruce];
        var sheet = new PixelCanvas(4 + painted.Sum(k => Enumerable.Range(0, ObjectArt.Designs(k)).Sum(d => ObjectArt.Paint(k, d).Width + 4)), painted.Max(k => ObjectArt.Paint(k, 0).Height) + 8);
        sheet.Fill(Rgba.Hex("#5caa3f"));
        int column = 4;
        foreach (ushort kind in painted)
            for (int d = 0; d < ObjectArt.Designs(kind); d++)
            {
                Picture p = ObjectArt.Paint(kind, d);
                sheet.DrawImage(p.Colour, column, sheet.Height - 4 - p.Height);
                column += p.Width + 4;
            }
        Check.That(ObjectArt.Designs(Tiles.BlossomTree) == ObjectArt.Designs(Tiles.BareTree), "A cherry has a bare tree of its own for each of its designs.");
        Repo.SaveShot("places/trees.png", Pixels.Enlarged(sheet, 3));

        // What stands in a meadow and at a skywell's water, each design, beside a figure and the reeds, on grass.
        var standing = new List<PixelCanvas> { art.Figure(FigureLook.Player, Heading.South).Colour, ObjectArt.Paint(Tiles.Reeds, 0).Colour };
        foreach (ushort kind in new[] { Tiles.Greatfern, Tiles.LeafTree, Tiles.Bush, Tiles.Boulder, Tiles.TallGrass, Tiles.Fanleaf })
            for (int d = 0; d < ObjectArt.Designs(kind); d++)
                standing.Add(ObjectArt.Paint(kind, d * ObjectArt.Frames(kind)).Colour);
        int wide = standing.Sum(p => p.Width + 4) + 4, high = standing.Max(p => p.Height) + 8;
        var row = new PixelCanvas(wide, high);
        row.Fill(Rgba.Hex("#5caa3f"));
        int at = 4;
        foreach (PixelCanvas p in standing)
        {
            row.DrawImage(p, at, high - 4 - p.Height);
            at += p.Width + 4;
        }
        Repo.SaveShot("places/standing.png", Pixels.Enlarged(row, 4));
        Picture palm = ObjectArt.Paint(Tiles.Greatfern, 0);
        Check.That(palm.Height >= 1.5 * art.Figure(FigureLook.Player, Heading.South).Height && palm.Height > ObjectArt.Paint(Tiles.Reeds, 0).Height * 1.4,
            $"The palm stands a figure and a half high and over the reeds ({palm.Width} by {palm.Height}).");

        // In the renderer, wind in the crowns paints no chunk again; with none, the picture never changes (decision 0192).
        World world = Grove();
        var view = new View(12 * TS, 10 * TS, 1, 0, 0);
        using var windy = new WorldRenderer(world, renderer, art);
        Render(renderer, windy, view);
        var seen = new HashSet<ulong>();
        int bent = 0;
        for (double clock = 0; clock < 12; clock += 0.5)
        {
            PixelCanvas picture = Render(renderer, windy, view, clock: clock);
            Check.Equal(0, windy.ChunksPainted, "A crown in the wind paints no chunk again: it is its picture, a row at a time.");
            bent = Math.Max(bent, windy.Bent);
            seen.Add(Pixels.Hash(picture));
        }
        Check.That(seen.Count >= 3 && bent > 0, $"In the wind the view shows the crowns in three places and more over twelve seconds ({seen.Count}; {bent} bent at the most).");
        using var still = new WorldRenderer(world, renderer, art) { Wind = 0, Lit = false }; // the day's clouds drift by the clock
        PixelCanvas first = Render(renderer, still, view, clock: 0);
        Repo.SaveShot("places/tree-grove.png", Pixels.Enlarged(Render(renderer, windy, view, clock: 1), 4));
        for (double clock = 0; clock < 4; clock += 0.3)
            Pixels.Same(first, Render(renderer, still, view, clock: clock), "A renderer made with no wind never moves them.");
    }
}
