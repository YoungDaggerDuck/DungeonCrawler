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
            for (int f = 0; f < ObjectArt.Frames(kind.Id); f++) pictures.Add((kind.Name, art.Object(kind.Id, f).Colour));
        foreach (Facing facing in Enum.GetValues<Facing>()) pictures.Add(($"figure {facing}", art.Figure(FigureLook.Player, facing)));

        foreach (var (name, picture) in pictures)
            foreach (uint pixel in picture.Pixels)
                Check.That(pixel >> 24 is 0 or 255, $"Every pixel of the {name} is wholly there or wholly not, because the cut-out pass keeps a pixel or drops it.");
    }

    [Test]
    public static void AGroundAndItsSkyKindAreOneMaterial()
    {
        // A field of one ground, and the same field with every other tile in a chessboard its open-air kind (decision
        // 0072): the same pixels, grain, patches and details and all. With the salt of each tile's own kind, they differ.
        foreach ((ushort ground, ushort sky) in new[] { (Tiles.Grass, Tiles.SkyGrass), (Tiles.Silt, Tiles.SkySilt) })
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
            int differ = 0;
            for (int i = 0; i < a.Pixels.Length; i++)
                if (a.Pixels[i] != b.Pixels[i]) differ++;
            Check.Equal(0, differ, $"A field of {Tiles.Of(ground).Name} half of it under the sky is painted as one of {Tiles.Of(ground).Name} alone.");
        }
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
        art.Figure(FigureLook.Player, Facing.Side, mirrored: true);
        Check.Equal(painted + 2, art.Painted, "A mirrored figure is its unmirrored one, painted once, and its mirror.");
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
            Figure(art, Facing.Front, false, 2.5 * 16, 4 * 16 - 4, 1),
            Figure(art, Facing.Side, false, 7.5 * 16, 3.5 * 16, 2),
            Figure(art, Facing.Back, false, 8 * 16, 6 * 16 + 2, 3),
            Figure(art, Facing.Side, true, 3 * 16, 8 * 16 + 4, 4),
        ];
        PixelCanvas scene = Overview.Paint(world, art, 0, 0, Room.Width, Room.Height, 0, movers);
        Repo.SaveShot("look/room.png", Pixels.Enlarged(scene, 4));
    }

    public static Mover Figure(ArtLibrary art, Facing facing, bool mirrored, double x, double y, int id) => new()
    {
        Picture = art.Figure(FigureLook.Player, facing, mirrored), OriginX = FigureArt.FeetX, OriginY = FigureArt.FeetY,
        X = x, Y = y, Order = 4, Id = id, ShadowWidth = 10,
    };
}
