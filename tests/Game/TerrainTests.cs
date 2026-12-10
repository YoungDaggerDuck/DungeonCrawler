// Terrain (docs/decisions/0012 and 0013): ground and walls painted from the world, pixel by pixel. A place
// comes out the same however it is painted, edges are ragged and agree, walls show a face only where the
// south is open and a dark top with a lit rim elsewhere, and small details never repeat side by side.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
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
        var colours = new HashSet<uint> { look.Base.Packed, look.Speck.Packed, look.Patch.Packed, look.PatchSpeck.Packed, look.Edge.Packed };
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
        var wholeFaces = new PixelCanvas(16 * TerrainPainter.FaceWidth, 16 * TerrainPainter.FaceHeight);
        TerrainPainter.PaintFaces(world, wholeFaces, 0, 0, 0, 0, 15, 15);

        foreach ((int w, int h) in new[] { (1, 1), (5, 3), (16, 2), (7, 16) })
        {
            var pieces = new PixelCanvas(16 * TS, 16 * TS);
            var pieceFaces = new PixelCanvas(wholeFaces.Width, wholeFaces.Height);
            for (int y = 0; y < 16; y += h)
                for (int x = 0; x < 16; x += w)
                {
                    TerrainPainter.PaintGround(world, pieces, 0, 0, x, y, Math.Min(15, x + w - 1), Math.Min(15, y + h - 1));
                    TerrainPainter.PaintFaces(world, pieceFaces, 0, 0, x, y, Math.Min(15, x + w - 1), Math.Min(15, y + h - 1));
                }
            Pixels.Same(whole, pieces, $"The ground painted in pieces of {w} by {h} tiles is the ground painted whole.");
            Pixels.Same(wholeFaces, pieceFaces, $"The faces painted in pieces of {w} by {h} tiles are the faces painted whole.");
        }
        Repo.SaveShot("look/scattered.png", Pixels.Enlarged(whole, 3));
    }

    [Test]
    public static void AChangeReachesNoFurtherThanTheBakerSays()
    {
        // The whole world is painted before and after each change, and every tile out of reach is compared.
        World world = Scattered(11);
        var before = new PixelCanvas(48 * TS, 48 * TS);
        var facesBefore = new PixelCanvas(48 * TerrainPainter.FaceWidth, 48 * TerrainPainter.FaceHeight);
        var random = new Mulberry32(5);
        ushort[] grounds = [Tiles.None, Tiles.EarthGround, Tiles.StoneGround];
        ushort[] walls = [Tiles.None, Tiles.EarthWall, Tiles.StoneWall];
        for (int round = 0; round < 16; round++)
        {
            TerrainPainter.PaintGround(world, before, -16, -16, -16, -16, 31, 31);
            TerrainPainter.PaintFaces(world, facesBefore, -16, -16, -16, -16, 31, 31);
            int x = -12 + random.Below(40), y = -12 + random.Below(40);
            bool changed = random.Below(2) == 0
                ? world.SetTile(TileLayer.Ground, x, y, grounds[random.Below(grounds.Length)])
                : world.SetTile(TileLayer.Wall, x, y, walls[random.Below(walls.Length)]);
            if (!changed) continue;
            var after = new PixelCanvas(48 * TS, 48 * TS);
            var facesAfter = new PixelCanvas(facesBefore.Width, facesBefore.Height);
            TerrainPainter.PaintGround(world, after, -16, -16, -16, -16, 31, 31);
            TerrainPainter.PaintFaces(world, facesAfter, -16, -16, -16, -16, 31, 31);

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
                    for (int py = 0; py < TerrainPainter.FaceHeight; py++)
                        for (int px = 0; px < TerrainPainter.FaceWidth; px++)
                            if (facesBefore.GetPacked((tx + 16) * TerrainPainter.FaceWidth + px, (ty + 16) * TerrainPainter.FaceHeight + py)
                                != facesAfter.GetPacked((tx + 16) * TerrainPainter.FaceWidth + px, (ty + 16) * TerrainPainter.FaceHeight + py))
                                Check.Fail($"A change at ({x}, {y}) changed the face of the wall at ({tx}, {ty}), which is more than {reach} tiles away.");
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

        PixelCanvas face = TerrainPainter.FaceAlone(world, 2, 1), none = TerrainPainter.FaceAlone(world, 1, 1);
        Check.Equal(TS, face.Width, "A face is a tile wide.");
        Check.Equal(TS + Look.CapH, face.Height, "A face is a tile and the cap high.");
        int there = 0;
        foreach (uint pixel in face.Pixels) if (pixel != 0) there++;
        Check.That(there > face.Width * face.Height * 3 / 4, $"A face fills most of its picture ({there} pixels).");
        Check.That(there < face.Width * face.Height, "But not all of it: its outline is ragged.");
        foreach (uint pixel in none.Pixels) Check.Equal(0u, pixel, "A wall with no face has an empty picture.");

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
        var ground = new PixelCanvas(16 * TS, 16 * TS);
        TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, 15, 15);
        WallLook look = TerrainLooks.Wall(Tiles.StoneWall);
        uint ink = Palette.Void.Packed, rimLight = look.RimLight.Packed, rimDark = look.RimDark.Packed;

        // The tile in the middle of the block is far from open ground on every side.
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
                Check.Equal(ink, ground.GetPacked(4 * TS + x, 4 * TS + y), "Deep in the rock a wall's top is all dark.");

        // The top tile on the west side of the block, (2, 3): a rim along its west edge, dark on its east side.
        int rim = 0;
        for (int y = 0; y < TS; y++)
        {
            Check.That(ground.GetPacked(2 * TS, 3 * TS + y) is var edge && (edge == rimLight || edge == rimDark), "A top's edge beside open ground is rim.");
            for (int x = 0; x < TS; x++)
            {
                uint pixel = ground.GetPacked(2 * TS + x, 3 * TS + y);
                Check.That(pixel == ink || pixel == rimLight || pixel == rimDark, "A wall's top is made of the dark and its rim's two tones.");
                if (pixel != ink)
                {
                    rim++;
                    Check.That(x < 6, $"The rim is thin: no rim pixel is as far in as {x} pixels.");
                }
            }
        }
        Check.That(rim > TS * 2, $"The rim is there all the way down the edge ({rim} pixels).");

        // The rim bulges out over the open ground beside it, raggedly, and no further than the wobble's reach.
        int bulged = 0;
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
            {
                uint pixel = ground.GetPacked(1 * TS + x, 3 * TS + y);
                if (pixel != rimLight && pixel != rimDark) continue;
                bulged++;
                Check.That(x >= TS - Wobble.Reach, "The rim bulges out no further than the wobble reaches.");
            }
        Check.That(bulged > 4, $"The rim bulges out over the ground beside it ({bulged} pixels).");
        Repo.SaveShot("look/block.png", Pixels.Enlarged(ground, 4));
    }

    [Test]
    public static void TheEdgeOfTheWorldIsDark()
    {
        World world = new TextMap(Enumerable.Repeat("################", 16).ToArray()).ToWorld();
        var ground = new PixelCanvas(16 * TS, 16 * TS);
        TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, 15, 15);
        foreach (uint pixel in ground.Pixels)
            Check.Equal(Palette.Void.Packed, pixel, "Rock that runs to the edge of the world shows no rim there: what is beyond is not known to be open.");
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
