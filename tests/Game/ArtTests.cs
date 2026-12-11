// Art: every kind of tile has its picture, pictures keep the rules of §6, and the review sheet that goes to
// the owner is made here.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class ArtTests
{
    [Test]
    public static void EveryKindOfTileHasItsPicture()
    {
        var art = new ArtLibrary();
        for (int i = 1; i < Tiles.Count; i++)
        {
            TileKind kind = Tiles.Of((ushort)i);
            switch (kind.Layer)
            {
                case TileLayer.Ground:
                    for (int d = 0; d < GroundArt.Designs; d++)
                        Check.That(Opaque(art.Ground(kind.Id, d)), $"Design {d} of the ground '{kind.Name}' covers its whole tile.");
                    break;
                case TileLayer.Wall:
                    PixelCanvas wall = art.Wall(kind.Id, 0, WallArt.Open.South);
                    Check.Equal(Look.TS, wall.Width, $"The wall '{kind.Name}' is a tile wide.");
                    Check.Equal(Look.TS + Look.WallH, wall.Height, $"The wall '{kind.Name}' is a tile and WallH tall.");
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
        foreach (ushort wall in new[] { Tiles.EarthWall, Tiles.StoneWall })
            for (int open = 0; open < 256; open += 7)
                pictures.Add(($"wall {Tiles.Of(wall).Name}", art.Wall(wall, open % WallArt.Designs, (WallArt.Open)open)));
        for (int f = 0; f < ObjectArt.TorchFrames; f++) pictures.Add(("torch", art.Object(Tiles.Torch, f).Colour));
        pictures.Add(("fence", art.Object(Tiles.Fence).Colour));
        foreach (Facing facing in Enum.GetValues<Facing>()) pictures.Add(($"figure {facing}", art.Figure(FigureLook.Player, facing)));

        foreach (var (name, picture) in pictures)
            foreach (uint pixel in picture.Pixels)
                Check.That(pixel >> 24 is 0 or 255, $"Every pixel of the {name} is wholly there or wholly not, because the cut-out pass keeps a pixel or drops it.");
    }

    [Test]
    public static void AWallHasAFrontFaceOnlyWhenTheSouthIsOpen()
    {
        var art = new ArtLibrary();
        PixelCanvas open = art.Wall(Tiles.StoneWall, 3, WallArt.Open.South), closed = art.Wall(Tiles.StoneWall, 3, WallArt.Open.None);
        Check.That(open.GetPacked(8, Look.TS + 2) != 0, "With the south open, the face is painted.");
        Check.That(closed.GetPacked(8, Look.TS + 2) == 0, "With a wall to the south, there is no face.");
        Check.That(Opaque(art.Wall(Tiles.EarthWall, 5, WallArt.Open.None), Look.TS), "A wall with walls all round has a whole top.");
    }

    [Test]
    public static void APictureIsPaintedOnceAndKept()
    {
        var art = new ArtLibrary();
        PixelCanvas first = art.Ground(Tiles.EarthGround, 4);
        int painted = art.Painted;
        Check.That(ReferenceEquals(first, art.Ground(Tiles.EarthGround, 4)), "Asking again gives the same picture.");
        Check.That(ReferenceEquals(art.Wall(Tiles.EarthWall, 1, WallArt.Open.North | WallArt.Open.NorthEast), art.Wall(Tiles.EarthWall, 1, WallArt.Open.North)),
            "A corner that cannot show does not make a second picture.");
        Check.Equal(painted + 1, art.Painted, "Only the new wall was painted.");
    }

    [Test]
    public static void TheSameDesignComesOutTheSameEveryTime()
    {
        PixelCanvas a = GroundArt.Paint(Tiles.EarthGround, 7), b = GroundArt.Paint(Tiles.EarthGround, 7);
        Check.That(a.SamePixels(b), "Painting a design twice gives the same pixels.");
        Check.That(!a.SamePixels(GroundArt.Paint(Tiles.EarthGround, 8)), "Another design gives other pixels.");
        Check.That(WallArt.Paint(Tiles.StoneWall, 2, WallArt.Open.South).SamePixels(WallArt.Paint(Tiles.StoneWall, 2, WallArt.Open.South)), "A wall too.");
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

        var dot = new PixelCanvas(3, 3);
        dot.SetPixel(1, 1, new Rgba(200, 100, 50));
        Sprites.AddOutline(dot, Palette.Ink);
        Check.Equal(Palette.Ink, dot.GetPixel(1, 0), "An outline fills the empty pixels beside the drawing.");
        Check.Equal(Rgba.Clear, dot.GetPixel(0, 0), "An outline does not fill the corners.");

        PixelCanvas mirrored = Sprites.Mirrored(p);
        Check.Equal(new Rgba(255, 0, 0), mirrored.GetPixel(1, 0), "A mirrored picture has its left on the right.");
    }

    /// <summary>The review sheet for this milestone's art: at the game's size first, enlarged second.</summary>
    [Test]
    public static void TheArtReviewSheet()
    {
        var art = new ArtLibrary();
        var ink = Rgba.Hex("#2a2438");

        // Tiles: each ground in its 16 designs; walls in a few of the ways their neighbours call for.
        var tiles = new PixelCanvas(16 * 17 + 1, 17 * 2 + 4 * 28 + 1);
        tiles.Fill(ink);
        for (int d = 0; d < 16; d++)
        {
            tiles.DrawImage(art.Ground(Tiles.EarthGround, d), 1 + d * 17, 1);
            tiles.DrawImage(art.Ground(Tiles.StoneGround, d), 1 + d * 17, 18);
        }
        WallArt.Open[] ways =
        [
            WallArt.Open.South, WallArt.Open.South | WallArt.Open.West, WallArt.Open.South | WallArt.Open.East,
            WallArt.Open.North | WallArt.Open.South, WallArt.Open.North | WallArt.Open.West | WallArt.Open.South,
            WallArt.Open.North | WallArt.Open.East | WallArt.Open.South | WallArt.Open.West, WallArt.Open.North, WallArt.Open.None,
        ];
        for (int i = 0; i < 16; i++)
        {
            tiles.DrawImage(art.Wall(Tiles.EarthWall, i, ways[i % ways.Length]), 1 + i * 17, 36);
            tiles.DrawImage(art.Wall(Tiles.StoneWall, i, ways[i % ways.Length]), 1 + i * 17, 36 + 28);
            tiles.DrawImage(art.Wall(Tiles.EarthWall, i, WallArt.Open.None), 1 + i * 17, 36 + 56);
            tiles.DrawImage(art.Wall(Tiles.StoneWall, i, WallArt.Open.None), 1 + i * 17, 36 + 56 + 17);
        }

        // Things: the figure's three facings (and the mirrored side), the torch's frames, the fence.
        var things = new PixelCanvas(200, 30);
        things.Fill(Rgba.Hex("#55392f"));
        things.FillRect(100, 0, 100, 30, Rgba.Hex("#3a3550"));
        int x = 4;
        foreach (var (facing, mirrored) in new[] { (Facing.Front, false), (Facing.Side, false), (Facing.Side, true), (Facing.Back, false) })
        {
            things.DrawImage(art.Figure(FigureLook.Player, facing, mirrored), x, 3);
            x += 20;
        }
        for (int f = 0; f < ObjectArt.TorchFrames; f++)
        {
            things.DrawImage(art.Object(Tiles.Torch, f).Colour, x, 8);
            x += 12;
        }
        things.DrawImage(art.Object(Tiles.Fence).Colour, x + 4, 14);
        things.DrawImage(art.Object(Tiles.Fence).Colour, x + 20, 14);
        things.DrawImage(art.Figure(FigureLook.Player, Facing.Front), x + 44, 3);

        // A scene: how it all sits together.
        PixelCanvas scene = Scene(art);

        PixelCanvas small = Pixels.Column(4, tiles, things, scene);
        PixelCanvas large = Pixels.Column(8, Pixels.Enlarged(tiles, 3), Pixels.Enlarged(things, 4), Pixels.Enlarged(scene, 3));
        Repo.SaveShot("m3/art-review.png", Pixels.Column(8, small, large));
        Repo.SaveShot("m3/art-scene.png", Pixels.Enlarged(scene, 4));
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

    static PixelCanvas Scene(ArtLibrary art)
    {
        World world = Room.ToWorld();
        Mover[] movers =
        [
            Figure(art, Facing.Front, false, 2.5 * 16, 4 * 16 - 4, 1),
            Figure(art, Facing.Side, false, 7.5 * 16, 3.5 * 16, 2),
            Figure(art, Facing.Back, false, 8 * 16, 6 * 16 + 2, 3),
            Figure(art, Facing.Side, true, 3 * 16, 8 * 16 + 4, 4),
        ];
        return Overview.Paint(world, art, 0, 0, Room.Width, Room.Height, 0, movers);
    }

    public static Mover Figure(ArtLibrary art, Facing facing, bool mirrored, double x, double y, int id) => new()
    {
        Picture = art.Figure(FigureLook.Player, facing, mirrored), OriginX = FigureArt.FeetX, OriginY = FigureArt.FeetY,
        X = x, Y = y, Order = 4, Id = id, ShadowWidth = 10,
    };

    static bool Opaque(PixelCanvas picture, int rows = int.MaxValue)
    {
        for (int y = 0; y < Math.Min(rows, picture.Height); y++)
            for (int x = 0; x < picture.Width; x++)
                if (picture.GetPacked(x, y) >> 24 != 255) return false;
        return true;
    }
}
