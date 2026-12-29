// Art: every kind of tile has its look, what stands has hard edges, and the pictures of things are painted
// once and kept. Terrain has tests of its own (TerrainTests.cs), and the art lab (tools/ArtLab) measures how
// the art looks; ArtLabTests.cs holds it to its scores.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class ArtTests
{
    [Test]
    public static void EveryKindOfTileHasItsLook()
    {
        var art = new ArtLibrary();
        for (int i = 1; i < Tiles.Count; i++)
        {
            TileKind kind = Tiles.Of((ushort)i);
            switch (kind.Layer)
            {
                case TileLayer.Ground:
                    Check.That(TerrainLooks.HasGround(kind.Id), $"The ground '{kind.Name}' has a look in TerrainLooks.");
                    break;
                case TileLayer.Wall:
                    Check.That(TerrainLooks.HasWall(kind.Id), $"The wall '{kind.Name}' has a look in TerrainLooks.");
                    break;
                case TileLayer.Object:
                    Check.That(art.Object(kind.Id).Width > 0, $"The object '{kind.Name}' has a picture.");
                    break;
            }
        }
    }

    [Test]
    public static void WhatStandsHasHardEdges()
    {
        var art = new ArtLibrary();
        var pictures = new List<(string Name, PixelCanvas Picture)>();
        var baked = new BakedChunk(0, 0);
        ChunkBaker.Bake(Room.ToWorld(), baked);
        pictures.Add(("room's walls", baked.Walls));
        // Every object, in every frame: what stands is cut out, and what lies flat is painted with the ground in whole pixels too.
        foreach (TileKind kind in Tiles.All.Where(k => k.Layer == TileLayer.Object && k.Id != Tiles.None))
            for (int f = 0; f < ObjectArt.Pictures(kind.Id); f++) pictures.Add((kind.Name, art.Object(kind.Id, f).Colour));
        foreach (Heading heading in Enum.GetValues<Heading>()) pictures.Add(($"figure {heading}", art.Figure(FigureLook.Player, heading).Colour));

        foreach (var (name, picture) in pictures)
            foreach (uint pixel in picture.Pixels)
                Check.That(pixel >> 24 is 0 or 255, $"Every pixel of the {name} is wholly there or wholly not, because the cut-out pass keeps a pixel or drops it.");
    }

    [Test]
    public static void AGroundAndItsSkyKindAreOneMaterial()
    {
        // A field of one ground, and the same field with every other tile in a chessboard its open-air kind (decision
        // 0072): the same pixels, grain, patches and details and all. With the salt of each tile's own kind, they differ.
        // Grass and grass under the sky are unlike in one thing, how much bare earth shows through (decision 0079): a
        // patch of earth is there or not by the tile its middle lies in. So for grass every pixel that differs is one of
        // a patch of earth, or of the grass at its very edge, in one field or the other; clover, blotches, grain
        // and details are the same pixels.
        // (Silt under the sky is the skywell's sand now, a material of its own: decision 0104.)
        foreach ((ushort ground, ushort sky) in new[] { (Tiles.Grass, Tiles.SkyGrass) })
        {
            Check.Equal(ground, TerrainLooks.Material(sky), $"{Tiles.Of(sky).Name} is of the material of {Tiles.Of(ground).Name}.");
            Check.Equal(Tiles.Of(ground).Rank, Tiles.Of(sky).Rank, "They rank alike, so no rim is drawn between them.");
            World one = new World(0), both = new World(0);
            foreach (World world in new[] { one, both })
                for (int cy = 0; cy < 2; cy++)
                    for (int cx = 0; cx < 2; cx++) world.AddChunk(new Chunk(cx, cy));
            for (int y = 0; y < 32; y++)
                for (int x = 0; x < 32; x++)
                {
                    one.SetTile(TileLayer.Ground, x, y, ground);
                    both.SetTile(TileLayer.Ground, x, y, ((x + y) & 1) == 0 ? ground : sky);
                }
            var a = new PixelCanvas(24 * Look.TS, 24 * Look.TS);
            var b = new PixelCanvas(24 * Look.TS, 24 * Look.TS);
            TerrainPainter.PaintGround(one, a, 4, 4, 4, 4, 27, 27);
            TerrainPainter.PaintGround(both, b, 4, 4, 4, 4, 27, 27);
            GroundLook look = TerrainLooks.Ground(ground);
            // Where a patch of either grass would lie, asked of the painter itself: a pixel is not excused for being of
            // a tone that earth's edge shares with plain grass (review 1, N8).
            int differ = 0, earth = 0;
            for (int i = 0; i < a.Pixels.Length; i++)
            {
                if (a.Pixels[i] == b.Pixels[i]) continue;
                differ++;
                int wx = 4 * Look.TS + i % a.Width, wy = 4 * Look.TS + i / a.Width;
                if (TerrainPainter.EarthOrItsEdgeAt(ground, wx, wy) || TerrainPainter.EarthOrItsEdgeAt(sky, wx, wy)) earth++;
            }
            Check.Equal(earth, differ, $"A field of {Tiles.Of(ground).Name} half of it under the sky is painted as one of {Tiles.Of(ground).Name} alone, but for where bare earth shows through one and not the other.");
            if (look.Bare == 0) Check.Equal(0, differ, $"No earth shows through {Tiles.Of(ground).Name}, so the two fields are the same.");
            else Check.That(differ > 0 && differ * 12 < a.Pixels.Length, $"Earth shows through one field of {Tiles.Of(ground).Name} where it does not through the other, in a few patches ({differ} pixels of {a.Pixels.Length}).");
        }
    }

    [Test]
    public static void NoTwoFlowerTilesSideBySideAreTheSamePicture()
    {
        // A field of 40 by 40 tiles of flowers: a tile's picture is its design by its place, and two side by side never
        // show the same one (decision 0076). Every design is used; none is mirrored (decision 0087).
        var used = new HashSet<int>();
        for (int y = -20; y < 20; y++)
            for (int x = -20; x < 20; x++)
            {
                int here = ObjectArt.PictureAt(Tiles.Flowers, x, y, 0);
                used.Add(here);
                Check.That(ObjectArt.PictureAt(Tiles.Flowers, x + 1, y, 0) != here && ObjectArt.PictureAt(Tiles.Flowers, x, y + 1, 0) != here,
                    $"The flowers at ({x}, {y}) are not the picture of those beside them.");
                Check.That(ObjectArt.PictureAt(Tiles.FlowerStems, x + 1, y, 0) != ObjectArt.PictureAt(Tiles.FlowerStems, x, y, 0), "Nor their stems.");
            }
        Check.Equal(ObjectArt.Pictures(Tiles.Flowers), used.Count, "Every design of flowers is used.");

        // Trees are never side by side: each design comes as often as the next over a field (review 1, S5), and a bare
        // tree shows the design the tree in bloom at its place showed.
        var trees = new int[ObjectArt.TreeDesigns];
        for (int y = -100; y < 100; y++)
            for (int x = -100; x < 100; x++)
            {
                int design = ObjectArt.PictureAt(Tiles.BlossomTree, x, y, 0) / ObjectArt.Frames(Tiles.BlossomTree);
                trees[design]++;
                if (x % 17 == 0) Check.Equal(design, ObjectArt.PictureAt(Tiles.BareTree, x, y, 0), $"The bare tree at ({x}, {y}) shows the design of the tree in bloom there.");
            }
        Check.That(trees.All(n => Math.Abs(n - 40_000.0 / trees.Length) < 0.03 * 40_000), $"Each design of tree is a third of a field ({string.Join(", ", trees)}).");

        // Loose stones at the foot of natural rock lie in its shade as the floor does: there is as much less light on each pixel of them as on the floor it lies on (decision 0190). Before a wall that is built each
        // stays of its own ramp, a step or two down.
        Picture stones = new ArtLibrary().Object(Tiles.LooseStones, ObjectArt.PictureAt(Tiles.LooseStones, 1, 1, 0));
        (int sx, int sy) = ObjectArt.FlatSpot(stones);
        PixelCanvas Ground(ushort wall, bool lies)
        {
            World world = new TextMap("^^^", "^^^", "^^^").ToWorld();
            for (int x = 0; x < 3 && wall != Tiles.None; x++) world.SetTile(TileLayer.Wall, x, 0, wall);
            if (lies) world.SetTile(TileLayer.Object, 1, 1, Tiles.LooseStones);
            var ground = new PixelCanvas(3 * Look.TS, 3 * Look.TS);
            TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, 2, 2);
            return ground;
        }
        PixelCanvas open = Ground(Tiles.None, false), floor = Ground(Tiles.EarthWall, false), natural = Ground(Tiles.EarthWall, true), built = Ground(Tiles.CastleWall, true);
        int shaded = 0, stepped = 0;
        for (int v = 0; v < stones.Height; v++)
            for (int u = 0; u < stones.Width; u++)
            {
                Rgba c = stones.Colour.GetPixel(u, v);
                if (c.A == 0) continue;
                (int x, int y) = (Look.TS + sx + u, Look.TS + sy + v);
                Rgba before = open.GetPixel(x, y), under = floor.GetPixel(x, y), painted = natural.GetPixel(x, y);
                foreach ((byte own, byte lit, byte less, byte now) in new[] { (c.R, before.R, under.R, painted.R), (c.G, before.G, under.G, painted.G), (c.B, before.B, under.B, painted.B) })
                    Check.That(Math.Abs(now - own * (double)less / lit) <= 3, $"A pixel of the stones at the rock's foot has as much light left on it as the floor has there ({c} painted {painted}, the floor {before} painted {under}).");
                if (painted != c) shaded++;

                painted = built.GetPixel(x, y);
                Rgba[] ramp = TerrainPainter.FlatRamps.First(r => r.Contains(c));
                int i = Array.IndexOf(ramp, c), at = Array.IndexOf(ramp, painted);
                Check.That(at >= 0 && at <= i && i - at <= 2, $"A pixel of the stones in a built wall's shadow is of its own ramp, a step or two down ({c} painted {painted}).");
                if (at < i) stepped++;
            }
        Check.That(shaded > 0 && stepped > 0, $"Some of the stones at a wall's foot are in its shade ({shaded} pixels before rock, {stepped} before what is built).");
    }

    [Test]
    public static void APictureIsPaintedOnceAndKept()
    {
        var art = new ArtLibrary();
        Picture first = art.Object(Tiles.Torch, 1);
        int painted = art.Painted;
        Check.That(ReferenceEquals(first, art.Object(Tiles.Torch, 1)), "Asking again gives the same picture.");
        Check.That(ReferenceEquals(first, art.Object(Tiles.Torch, 1 + ObjectArt.TorchFrames)), "A frame past the last is the same frame again.");
        Check.Equal(painted, art.Painted, "Nothing was painted a second time.");
        Picture east = art.Figure(FigureLook.Player, Heading.East);
        Check.That(ReferenceEquals(east, art.Figure(FigureLook.Player, Heading.East)), "Asking again gives the same figure.");
        Check.Equal(painted + 1, art.Painted, "It was painted once.");
    }

    [Test]
    public static void SmallPicturesAreRowsOfLettersAndAPalette()
    {
        var pal = new Pal { { 'a', "#ff0000" }, { 'b', new Rgba(0, 0, 255) } };
        PixelCanvas p = Sprites.Sprite(["a.", ".b", "ab"], pal);
        Check.Equal(2, p.Width, "The picture is as wide as its longest row.");
        Check.Equal(3, p.Height, "The picture has a row for each row of letters.");
        Check.Equal(new Rgba(255, 0, 0), p.GetPixel(0, 0), "A letter is its palette's colour.");
        Check.Equal(Rgba.Clear, p.GetPixel(1, 0), "A '.' is empty.");
        Check.Throws<ArgumentException>(() => Sprites.Sprite(["z"], pal), "A letter the palette does not have is refused.");

        PixelCanvas mirrored = Sprites.Mirrored(p);
        Check.Equal(new Rgba(255, 0, 0), mirrored.GetPixel(1, 0), "A mirrored picture has its left on the right.");
    }

    public static readonly TextMap Room = new(
        "################",
        "#..............#",
        "#...ee......,,,#",
        "#...ee....t.,,,#",
        "#...........,,,#",
        "#######..#######",
        "#..............#",
        "#.e..ff..t.....#",
        "#..........  ..#",
        "#..........  ..#",
        "################");

    /// <summary>The room with four figures in it, as the overview paints it: for looking at.</summary>
    [Test]
    public static void TheRoomAsAPicture()
    {
        var art = new ArtLibrary();
        World world = Room.ToWorld();
        Mover[] movers =
        [
            Figure(art, Heading.South, 2.5 * 16, 4 * 16 - 4, 1),
            Figure(art, Heading.East, 7.5 * 16, 3.5 * 16, 2),
            Figure(art, Heading.North, 8 * 16, 6 * 16 + 2, 3),
            Figure(art, Heading.West, 3 * 16, 8 * 16 + 4, 4),
        ];
        PixelCanvas scene = Overview.Paint(world, art, 0, 0, Room.Width, Room.Height, 0, movers);
        Repo.SaveShot("look/room.png", Pixels.Enlarged(scene, 4));
    }

    public static Mover Figure(ArtLibrary art, Heading heading, double x, double y, int id)
    {
        Picture of = art.Figure(FigureLook.Player, heading);
        return new() { Picture = of.Colour, OriginX = of.OriginX, OriginY = of.OriginY, X = x, Y = y, Order = 4, Id = id, ShadowWidth = of.ShadowWidth };
    }
}
