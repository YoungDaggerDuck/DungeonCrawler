// Terrain (docs/decisions/0013 and 0021): ground and walls painted from the world, pixel by pixel. A place
// comes out the same however it is painted, edges are ragged and agree, a wall is a block with a dark top, a
// lit rim where the top meets open ground, and a face where the south is open, and small details never repeat
// side by side.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class TerrainTests
{
    const int TS = World.TS;

    // Three chunks by three with a scattering of everything, its corner at (−16, −16).
    static World Scattered(int seed)
    {
        var random = new Mulberry32(seed);
        var rows = new string[48];
        for (int y = 0; y < 48; y++)
            rows[y] = new string([.. Enumerable.Range(0, 48).Select(_ => ".....,,ee##tf "[random.Below(14)])]);
        return new TextMap(rows).ToWorld(-16, -16);
    }

    static HashSet<uint> ColoursOf(GroundLook look)
    {
        var colours = new HashSet<uint> { look.Edge.Packed };
        foreach (Rgba tone in look.Tones) colours.Add(tone.Packed);
        foreach (Decal decal in look.Decals)
            foreach (uint pixel in decal.Pixels)
                if (pixel != 0) colours.Add(pixel);
        return colours;
    }

    [Test]
    public static void APlaceIsPaintedTheSameWhateverIsPaintedWithIt()
    {
        World world = Scattered(7);
        // The middle chunk, painted whole, and painted again in pieces of several sizes.
        var whole = new PixelCanvas(16 * TS, 16 * TS);
        TerrainPainter.PaintGround(world, whole, 0, 0, 0, 0, 15, 15);
        var wholeFaces = new PixelCanvas(16 * TerrainPainter.BlockWidth, 16 * TerrainPainter.BlockHeight);
        TerrainPainter.PaintWalls(world, wholeFaces, 0, 0, 0, 0, 15, 15);

        foreach ((int w, int h) in new[] { (1, 1), (5, 3), (16, 2), (7, 16) })
        {
            var pieces = new PixelCanvas(16 * TS, 16 * TS);
            var pieceFaces = new PixelCanvas(wholeFaces.Width, wholeFaces.Height);
            for (int y = 0; y < 16; y += h)
                for (int x = 0; x < 16; x += w)
                {
                    TerrainPainter.PaintGround(world, pieces, 0, 0, x, y, Math.Min(15, x + w - 1), Math.Min(15, y + h - 1));
                    TerrainPainter.PaintWalls(world, pieceFaces, 0, 0, x, y, Math.Min(15, x + w - 1), Math.Min(15, y + h - 1));
                }
            Pixels.Same(whole, pieces, $"The ground painted in pieces of {w} by {h} tiles is the ground painted whole.");
            Pixels.Same(wholeFaces, pieceFaces, $"The walls painted in pieces of {w} by {h} tiles are the walls painted whole.");
        }
        Repo.SaveShot("look/scattered.png", Pixels.Enlarged(whole, 3));
    }

    [Test]
    public static void AChangeReachesNoFurtherThanTheBakerSays()
    {
        // The whole world is painted before and after each change, and every tile out of reach is compared.
        World world = Scattered(11);
        var before = new PixelCanvas(48 * TS, 48 * TS);
        var facesBefore = new PixelCanvas(48 * TerrainPainter.BlockWidth, 48 * TerrainPainter.BlockHeight);
        var random = new Mulberry32(5);
        ushort[] grounds = [Tiles.None, Tiles.EarthGround, Tiles.StoneGround];
        ushort[] walls = [Tiles.None, Tiles.EarthWall, Tiles.StoneWall];
        for (int round = 0; round < 16; round++)
        {
            TerrainPainter.PaintGround(world, before, -16, -16, -16, -16, 31, 31);
            TerrainPainter.PaintWalls(world, facesBefore, -16, -16, -16, -16, 31, 31);
            int x = -12 + random.Below(40), y = -12 + random.Below(40);
            bool changed = random.Below(2) == 0
                ? world.SetTile(TileLayer.Ground, x, y, grounds[random.Below(grounds.Length)])
                : world.SetTile(TileLayer.Wall, x, y, walls[random.Below(walls.Length)]);
            if (!changed) continue;
            var after = new PixelCanvas(48 * TS, 48 * TS);
            var facesAfter = new PixelCanvas(facesBefore.Width, facesBefore.Height);
            TerrainPainter.PaintGround(world, after, -16, -16, -16, -16, 31, 31);
            TerrainPainter.PaintWalls(world, facesAfter, -16, -16, -16, -16, 31, 31);

            const int reach = TerrainPainter.Reads;
            for (int ty = -16; ty < 32; ty++)
            {
                for (int tx = -16; tx < 32; tx++)
                {
                    if (Math.Abs(tx - x) <= reach && Math.Abs(ty - y) <= reach) continue;
                    for (int py = 0; py < TS; py++)
                        for (int px = 0; px < TS; px++)
                            if (before.GetPacked((tx + 16) * TS + px, (ty + 16) * TS + py) != after.GetPacked((tx + 16) * TS + px, (ty + 16) * TS + py))
                                Check.Fail($"A change at ({x}, {y}) changed the ground of the tile ({tx}, {ty}), which is more than {reach} tiles away.");
                    for (int py = 0; py < TerrainPainter.BlockHeight; py++)
                        for (int px = 0; px < TerrainPainter.BlockWidth; px++)
                            if (facesBefore.GetPacked((tx + 16) * TerrainPainter.BlockWidth + px, (ty + 16) * TerrainPainter.BlockHeight + py)
                                != facesAfter.GetPacked((tx + 16) * TerrainPainter.BlockWidth + px, (ty + 16) * TerrainPainter.BlockHeight + py))
                                Check.Fail($"A change at ({x}, {y}) changed the wall at ({tx}, {ty}), which is more than {reach} tiles away.");
                }
            }
        }
    }

    [Test]
    public static void WhereTwoGroundsMeetTheHigherReachesIntoTheLowerAndNeverTheOtherWay()
    {
        // Earth to the west, stone to the east: stone ranks higher.
        World world = new TextMap(Enumerable.Repeat("........,,,,,,,,", 16).ToArray()).ToWorld();
        var ground = new PixelCanvas(16 * TS, 16 * TS);
        TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, 15, 15);
        HashSet<uint> earth = ColoursOf(TerrainLooks.Ground(Tiles.EarthGround)), stone = ColoursOf(TerrainLooks.Ground(Tiles.StoneGround));
        Check.That(!earth.Overlaps(stone), "The two grounds share no colour, so a pixel can be told for one or the other.");

        int border = 8 * TS, reached = 0, furthest = 0;
        var edgeColumns = new HashSet<int>();
        for (int y = 0; y < ground.Height; y++)
        {
            int first = border;
            for (int x = 0; x < ground.Width; x++)
            {
                uint pixel = ground.GetPacked(x, y);
                if (x >= border) Check.That(stone.Contains(pixel), $"At ({x}, {y}), inside the stone's own tiles, the ground is stone: the lower ground never reaches in.");
                else if (stone.Contains(pixel))
                {
                    reached++;
                    furthest = Math.Max(furthest, border - x);
                    first = Math.Min(first, x);
                }
            }
            edgeColumns.Add(first);
        }
        Check.That(reached > 16 * TS / 2, $"The stone reaches into the earth beside it ({reached} pixels).");
        Check.That(furthest <= Wobble.Reach, $"It reaches no further than {Wobble.Reach} pixels, but it reached {furthest}.");
        Check.That(edgeColumns.Count >= 3, $"The join is ragged: down the border it lies in {edgeColumns.Count} different columns.");
        Repo.SaveShot("look/two-grounds.png", Pixels.Enlarged(ground, 4));
    }

    [Test]
    public static void AWallShowsAFaceOnlyWhereTheSouthIsOpen()
    {
        World world = new TextMap(
            ".....",
            ".##..",
            ".#...",
            ".....").ToWorld();
        Check.That(!TerrainPainter.IsFaced(world, 1, 1), "A wall with a wall south of it has no face.");
        Check.That(TerrainPainter.IsFaced(world, 2, 1), "A wall with open ground south of it has a face.");
        Check.That(TerrainPainter.IsFaced(world, 1, 2), "And so has the one below.");
        Check.That(!TerrainPainter.IsFaced(world, 3, 1), "Open ground has no face.");

        PixelCanvas faced = TerrainPainter.BlockAlone(world, 2, 1), unfaced = TerrainPainter.BlockAlone(world, 1, 1), open = TerrainPainter.BlockAlone(world, 3, 1);
        Check.Equal(TS, faced.Width, "A wall's picture is a tile wide.");
        Check.Equal(TS + Look.TopRise, faced.Height, "And a tile and the rise of its top high: a tile and a half.");
        int Count(PixelCanvas picture, int y0, int y1)
        {
            int there = 0;
            for (int y = y0; y < y1; y++)
                for (int x = 0; x < picture.Width; x++)
                    if (picture.GetPacked(x, y) != 0) there++;
            return there;
        }
        int face = Count(faced, Look.TopRise, faced.Height);
        Check.That(face > TS * TS * 3 / 4, $"A face fills most of the wall's own tile ({face} pixels).");
        Check.That(face < TS * TS, "But not all of it: its free ends and its foot are uneven.");
        Check.That(Count(faced, 0, Look.TopRise) > TS * Look.TopRise / 2, "Above the face is the band of its top.");
        Check.That(Count(unfaced, 0, TS) > TS * TS * 3 / 4, "A wall with a wall south of it shows its whole top.");
        Check.Equal(0, Count(unfaced, TS, unfaced.Height), "And nothing under it: the top of the wall south of it shows there.");
        Check.Equal(0, Count(open, 0, open.Height), "Open ground has an empty picture.");

        // A wall at the south edge of the world: what is south of it is not known, so it shows no face.
        World edge = new TextMap(Enumerable.Repeat("################", 16).ToArray()).ToWorld();
        Check.That(!TerrainPainter.IsFaced(edge, 5, 15), "At the edge of the world a wall shows no face.");
    }

    [Test]
    public static void AWallTopIsDarkWithALitRimOnlyBesideOpenGround()
    {
        // A block of stone five by five in open earth; its southmost row shows faces, the rest tops.
        World world = new TextMap(
            ".........",
            ".........",
            "..#####..",
            "..#####..",
            "..#####..",
            "..#####..",
            "..#####..",
            ".........",
            ".........").ToWorld();
        WallLook look = TerrainLooks.Wall(Tiles.StoneWall);
        uint dark = Palette.Void.Packed, rimLight = look.RimLight.Packed, rimDark = look.RimDark.Packed, crack = look.Crack.Packed;
        bool Rim(uint pixel) => pixel == rimLight || pixel == rimDark || pixel == crack;

        // The tile in the middle of the block is far from open ground on every side.
        PixelCanvas middle = TerrainPainter.BlockAlone(world, 4, 4);
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
                Check.Equal(dark, middle.GetPacked(x, y), "Deep in the rock a wall's top is all dark.");

        // The tile on the west side of the block, (2, 3): a rim along its west edge, dark on its east side.
        PixelCanvas west = TerrainPainter.BlockAlone(world, 2, 3);
        int rim = 0;
        var firstColumns = new HashSet<int>();
        for (int y = 0; y < TS; y++)
        {
            int first = -1;
            for (int x = 0; x < TS; x++)
            {
                uint pixel = west.GetPacked(x, y);
                if (pixel == 0)
                {
                    Check.That(first < 0 && x < 2, $"The top draws back from open ground by no more than two pixels, and has no holes (row {y}, column {x}).");
                    continue;
                }
                if (first < 0)
                {
                    first = x;
                    Check.That(pixel == rimLight || pixel == rimDark, "A top's edge beside open ground is lit rim.");
                }
                Check.That(pixel == dark || Rim(pixel), "A wall's top is made of the dark and its rim's tones.");
                if (pixel != dark)
                {
                    rim++;
                    Check.That(x < 9, $"The rim is a few pixels wide: no rim pixel is as far in as {x} pixels.");
                }
            }
            Check.Equal(dark, west.GetPacked(TS - 1, y), "The far side of the tile, beside more rock, is dark.");
            firstColumns.Add(first);
        }
        Check.That(rim > TS * 3, $"The rim is there all the way down the edge ({rim} pixels).");
        Check.That(firstColumns.Count >= 2, "The outline is ragged: the edge is not in one column all the way down.");

        // A wall of a room, seen from inside it: (4, 6) has rock north of it and open ground south. Above
        // its face the band of its top is dark beyond and lit along the face: the lip.
        PixelCanvas ofRoom = TerrainPainter.BlockAlone(world, 4, 6);
        for (int x = 0; x < TS; x++)
        {
            Check.Equal(dark, ofRoom.GetPacked(x, 0), "Beyond the lip the band is dark, where it runs on into the rock.");
            Check.That(ofRoom.GetPacked(x, Look.TopRise - 1) is var lip && (lip == rimLight || lip == rimDark), "The band's last row, along the face, is lit rim.");
        }

        // A block alone: rim all round a dark middle, over its face.
        World one = new TextMap(".....", ".....", "..#..", ".....", ".....").ToWorld();
        PixelCanvas alone = TerrainPainter.BlockAlone(one, 2, 2);
        int ring = 0, hollow = 0;
        for (int y = 0; y < Look.TopRise; y++)
            for (int x = 0; x < TS; x++)
            {
                uint pixel = alone.GetPacked(x, y);
                if (Rim(pixel)) ring++;
                else if (pixel == dark) hollow++;
            }
        Check.That(ring > TS * Look.TopRise / 2, $"Most of the top of a block alone is lit rim ({ring} pixels).");
        Check.That(hollow >= 4, $"With a dark middle ({hollow} pixels).");
        Check.That(Rim(alone.GetPacked(TS / 2, Look.TopRise - 1)) && alone.GetPacked(TS / 2, Look.TopRise + 4) != 0, "And its face under it.");

        var sheet = new PixelCanvas(16 * TS, 16 * TS);
        sheet.DrawImage(Overview.Paint(world, new ArtLibrary(), 0, 0, 9, 9), 0, 0);
        Repo.SaveShot("look/block.png", Pixels.Enlarged(sheet, 4));
    }

    [Test]
    public static void TheGroundRunsOnUnderWallsAndIsShadedAtTheirFeet()
    {
        World world = new TextMap(
            ".....",
            ".###.",
            ".###.",
            ".....",
            ".....").ToWorld();
        var ground = new PixelCanvas(5 * TS, 5 * TS);
        TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, 4, 4);
        uint under = TerrainLooks.Wall(Tiles.StoneWall).Crack.Packed, shade = TerrainLooks.Ground(Tiles.EarthGround).Edge.Packed;
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
                Check.Equal(under, ground.GetPacked(2 * TS + x, 1 * TS + y), "Under a wall the ground's picture is the wall's darkest tone: no top is painted into it.");
        int atFoot = 0, beside = 0, far = 0;
        for (int i = 0; i < TS; i++)
        {
            if (ground.GetPacked(2 * TS + i, 3 * TS) == shade) atFoot++;       // the first row south of a face
            if (ground.GetPacked(4 * TS, 1 * TS + i) == shade) beside++;       // the first column east of a wall
            if (ground.GetPacked(2 * TS + i, 4 * TS + 8) == shade) far++;      // a tile and a half from any wall
        }
        Check.That(atFoot > TS / 2, $"The ground at the foot of a face is in its shade ({atFoot} of {TS} pixels).");
        Check.That(beside > TS / 2, $"And so is the ground beside a wall ({beside} of {TS}).");
        Check.That(far < TS / 4, $"Out in the open it is not ({far} of {TS}).");
    }

    [Test]
    public static void TheEdgeOfTheWorldIsDark()
    {
        World world = new TextMap(Enumerable.Repeat("################", 16).ToArray()).ToWorld();
        var walls = new PixelCanvas(16 * TerrainPainter.BlockWidth, 16 * TerrainPainter.BlockHeight);
        TerrainPainter.PaintWalls(world, walls, 0, 0, 0, 0, 15, 15);
        for (int ty = 0; ty < 16; ty++)
            for (int y = 0; y < TerrainPainter.BlockHeight; y++)
                for (int x = 0; x < walls.Width; x++)
                    Check.Equal(y < TS ? Palette.Void.Packed : 0u, walls.GetPacked(x, ty * TerrainPainter.BlockHeight + y),
                        "Rock that runs to the edge of the world shows no rim and no face there: what is beyond is not known to be open.");
    }

    [Test]
    public static void NoTwoTilesSideBySideCarryTheSameDetail()
    {
        int carried = 0;
        var seen = new HashSet<string>();
        foreach (ushort ground in new[] { Tiles.EarthGround, Tiles.StoneGround })
        {
            for (int y = -40; y < 40; y++)
            {
                for (int x = -40; x < 40; x++)
                {
                    Decal? here = TerrainPainter.DetailOf(ground, x, y);
                    if (here == null) continue;
                    carried++;
                    seen.Add(ground + here.Name);
                    Check.That(TerrainPainter.DetailOf(ground, x + 1, y)?.Name != here.Name, $"The tiles ({x}, {y}) and ({x + 1}, {y}) do not carry the same detail.");
                    Check.That(TerrainPainter.DetailOf(ground, x, y + 1)?.Name != here.Name, $"The tiles ({x}, {y}) and ({x}, {y + 1}) do not carry the same detail.");
                }
            }
            Check.Equal(TerrainLooks.Ground(ground).Decals.Length, seen.Count(name => name.StartsWith(ground.ToString())), $"Every detail of the ground '{Tiles.Of(ground).Name}' is used somewhere.");
        }
        Check.That(carried is > 6400 * 2 / 20 and < 6400 * 2 / 3, $"Some tiles carry a detail and most do not ({carried} of 12,800).");
    }

    [Test]
    public static void PlainGroundDoesNotRepeatFromTileToTile()
    {
        World world = new TextMap(Enumerable.Repeat(new string('.', 32), 32).ToArray()).ToWorld();
        var ground = new PixelCanvas(32 * TS, 32 * TS);
        TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, 31, 31);
        var tiles = new HashSet<ulong>();
        for (int ty = 0; ty < 32; ty++)
        {
            for (int tx = 0; tx < 32; tx++)
            {
                ulong h = 14695981039346656037UL;
                for (int y = 0; y < TS; y++)
                    for (int x = 0; x < TS; x++)
                        h = (h ^ ground.GetPacked(tx * TS + x, ty * TS + y)) * 1099511628211UL;
                tiles.Add(h);
            }
        }
        Check.Equal(32 * 32, tiles.Count, "No two tiles of a thousand of plain ground have the same pixels.");
    }
}
