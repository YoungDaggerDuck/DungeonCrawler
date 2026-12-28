// Terrain (docs/decisions/0013, 0021 and 0022): ground and walls painted from the world, pixel by pixel. A
// place comes out the same however it is painted; edges are curves, and agree; a wall is a block with a dark
// top, a lit rim of stones where the top meets open ground, and a face where the south is open; rock is
// rounded, stands off the ground of its own kind, and meets another kind with no seam; walls throw shadows;
// and small details never repeat side by side.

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

    // Three chunks by three with a scattering of everything, its corner at (−16, −16): the cave's grounds and walls, and
    // natural places' (grass and its kinds under the sky, silt, both waters) beside every other and under walls, with
    // flowers and their stems, which lie flat, strewn over them.
    static World Scattered(int seed)
    {
        var random = new Mulberry32(seed);
        var rows = new string[48];
        for (int y = 0; y < 48; y++)
            rows[y] = new string([.. Enumerable.Range(0, 48).Select(_ => ".....,,ee##tf \"\"^^'_-~=k"[random.Below(24)])]);
        World world = new TextMap(rows).ToWorld(-16, -16);
        for (int y = -16; y < 32; y++)
            for (int x = -16; x < 32; x++)
                if (world.IsOpen(x, y) && world.GetTile(TileLayer.Object, x, y) == Tiles.None && random.Below(6) == 0)
                    world.SetTile(TileLayer.Object, x, y, random.Below(3) == 0 ? Tiles.FlowerStems : Tiles.Flowers);
        return world;
    }

    // The dark of a wall's top, and the steps of dark grey it fades in through.
    static readonly HashSet<uint> Gloom = [.. Palette.Gloom.Select(tone => tone.Packed)];

    static bool InTheDark(uint pixel) => pixel == Palette.Void.Packed || Gloom.Contains(pixel);

    static HashSet<uint> ColoursOf(GroundLook look)
    {
        var colours = new HashSet<uint> { look.Edge.Packed };
        foreach (Rgba tone in look.Tones) colours.Add(tone.Packed);
        foreach (uint colour in look.Plain?.Colours ?? []) colours.Add(colour);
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
        ushort[] grounds = [Tiles.None, Tiles.EarthGround, Tiles.StoneGround, Tiles.Grass, Tiles.SkyGrass, Tiles.SkyPetalfall, Tiles.Silt, Tiles.StillWater, Tiles.SpringWater];
        ushort[] walls = [Tiles.None, Tiles.EarthWall, Tiles.StoneWall, Tiles.TurfrockWall];
        ushort[] things = [Tiles.None, Tiles.Flowers, Tiles.FlowerStems, Tiles.Roots];
        for (int round = 0; round < 24; round++)
        {
            TerrainPainter.PaintGround(world, before, -16, -16, -16, -16, 31, 31);
            TerrainPainter.PaintWalls(world, facesBefore, -16, -16, -16, -16, 31, 31);
            int x = -12 + random.Below(40), y = -12 + random.Below(40);
            int what = random.Below(3);
            bool changed = what == 0 ? world.SetTile(TileLayer.Ground, x, y, grounds[random.Below(grounds.Length)])
                : what == 1 ? world.SetTile(TileLayer.Wall, x, y, walls[random.Below(walls.Length)])
                : world.SetTile(TileLayer.Object, x, y, things[random.Below(things.Length)]);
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
        // Earth to the west, silt to the east: silt ranks higher. (Where two of the caves' plain grounds meet, the line runs to either side of the tiles' edge: PlainGroundTests.)
        World world = new TextMap(Enumerable.Repeat("........________", 16).ToArray()).ToWorld();
        var ground = new PixelCanvas(16 * TS, 16 * TS);
        TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, 15, 15);
        HashSet<uint> earth = ColoursOf(TerrainLooks.Ground(Tiles.EarthGround)), silt = ColoursOf(TerrainLooks.Ground(Tiles.Silt));
        Check.That(!earth.Overlaps(silt), "The two grounds share no colour, so a pixel can be told for one or the other.");

        int border = 8 * TS, reached = 0, furthest = 0;
        var edgeColumns = new HashSet<int>();
        for (int y = 0; y < ground.Height; y++)
        {
            int first = border;
            for (int x = 0; x < ground.Width; x++)
            {
                uint pixel = ground.GetPacked(x, y);
                if (x >= border) Check.That(silt.Contains(pixel), $"At ({x}, {y}), inside the silt's own tiles, the ground is silt: the lower ground never reaches in.");
                else if (silt.Contains(pixel))
                {
                    reached++;
                    furthest = Math.Max(furthest, border - x);
                    first = Math.Min(first, x);
                }
            }
            edgeColumns.Add(first);
        }
        Check.That(reached > 16 * TS / 2, $"The silt reaches into the earth beside it ({reached} pixels).");
        Check.That(furthest <= Wobble.Reach, $"It reaches no further than {Wobble.Reach} pixels, but it reached {furthest}.");
        Check.That(edgeColumns.Count >= 3, $"The join is a curve and not the tiles' edge: down the border it lies in {edgeColumns.Count} different columns.");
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
        uint dark = Palette.Void.Packed, shade = look.Shade.Packed, glint = look.Lip!.Value.Packed, rimLight = look.RimLight.Packed, rimDark = look.RimDark.Packed, crack = look.Crack.Packed;
        bool Lit(uint pixel) => pixel == glint || pixel == rimLight || pixel == rimDark;
        bool Rim(uint pixel) => Lit(pixel) || pixel == crack || pixel == shade;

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
                    Check.Equal(shade, pixel, "A top ends, beside open ground, in a line of its own shade.");
                    Check.That(Lit(west.GetPacked(x + 1, y)), "And inside that line it is lit rim.");
                }
                Check.That(InTheDark(pixel) || Rim(pixel), "A wall's top is made of the dark, the greys it fades in through, and its rim's tones.");
                if (Gloom.Contains(pixel)) Check.That(x < 12, $"The dark fades in over a few pixels and is black beyond: no grey is as far in as {x} pixels.");
                if (!InTheDark(pixel))
                {
                    rim++;
                    Check.That(x < 9, $"The rim is a few pixels wide: no rim pixel is as far in as {x} pixels.");
                }
            }
            Check.Equal(dark, west.GetPacked(TS - 1, y), "The far side of the tile, beside more rock, is dark.");
            firstColumns.Add(first);
        }
        Check.That(rim > TS * 3, $"The rim is there all the way down the edge ({rim} pixels).");
        Check.That(firstColumns.Count >= 2, "The outline is not a straight line: it draws in where one stone ends and the next begins.");

        // A wall of a room, seen from inside it: (4, 6) has rock north of it and open ground south. Above
        // its face the band of its top is dark beyond and lit along the face: the lip.
        PixelCanvas ofRoom = TerrainPainter.BlockAlone(world, 4, 6), above = TerrainPainter.BlockAlone(world, 4, 5);
        for (int x = 0; x < TS; x++)
        {
            for (int y = 2; y < Look.TopRise; y++)
                Check.That(Rim(ofRoom.GetPacked(x, y)) && ofRoom.GetPacked(x, y) != crack, $"Above the face the band of top is seen whole, half a tile deep: stones ({x}, {y}).");
            Check.That(Lit(ofRoom.GetPacked(x, Look.TopRise - 1)), "The band's last row, along the face, is lit.");
            Check.That(InTheDark(above.GetPacked(x, TS - 1)) || above.GetPacked(x, TS - 1) == crack, "Past the band, where the top runs on into the rock, the black begins.");
        }

        // A block alone: its top seen whole over its face, stones with nothing dark in it (decision 0023).
        PixelCanvas alone = TerrainPainter.BlockAlone(Alone.ToWorld(), 2, 2);
        int surface = 0;
        for (int y = 0; y < Look.TopRise; y++)
            for (int x = 0; x < TS; x++)
            {
                uint pixel = alone.GetPacked(x, y);
                if (pixel == 0) continue;
                Check.That(pixel == shade || pixel == glint || pixel == rimLight || pixel == rimDark, $"The top of a block alone is seen whole: stones, with a line of its shade round them and its brightest tone along its front, and nothing dark ({x}, {y}).");
                surface++;
            }
        Check.That(surface > TS * Look.TopRise * 3 / 4, $"Most of the band of its top is there: only its shoulders are rounded off ({surface} pixels).");
        Check.Equal(glint, alone.GetPacked(TS / 2, Look.TopRise - 1), "Its front edge, along the top of its face, is its brightest tone.");
        Check.That(alone.GetPacked(TS / 2, Look.TopRise + 4) != 0, "And its face is under it.");

        var sheet = new PixelCanvas(16 * TS, 16 * TS);
        sheet.DrawImage(Overview.Paint(world, new ArtLibrary(), 0, 0, 9, 9), 0, 0);
        Repo.SaveShot("look/block.png", Pixels.Enlarged(sheet, 4));
    }

    // One block of stone alone on open earth.
    static readonly TextMap Alone = new(".....", ".....", "..#..", ".....", ".....");

    [Test]
    public static void ABlockAloneIsRoundedAndItsOutlineHasNoPixelStandingAlone()
    {
        PixelCanvas alone = TerrainPainter.BlockAlone(Alone.ToWorld(), 2, 2);
        int Across(int row) => Enumerable.Range(0, TS).Count(x => alone.GetPacked(x, row) != 0);

        Check.That(alone.GetPacked(0, 0) == 0 && alone.GetPacked(TS - 1, 0) == 0, "The two far corners of its top are cut away: its shoulders are round.");
        Check.That(Across(0) <= TS - 4, $"Its top's first row is short ({Across(0)} pixels),");
        Check.That(Across(Look.TopRise - 1) >= TS - 2, $"and its front edge is the width of the block ({Across(Look.TopRise - 1)}).");
        int foot = TerrainPainter.BlockHeight - 1;
        Check.That(alone.GetPacked(0, foot) == 0 && alone.GetPacked(TS - 1, foot) == 0, "The two lower corners of its face are cut away too.");
        Check.That(Across(Look.TopRise + TS / 2) >= TS - 2, $"Half way down, its face is the width of the block ({Across(Look.TopRise + TS / 2)}).");

        // Blocks alone at many places, so that every turn of the outline is tried.
        for (int place = 0; place < 40; place++)
        {
            var map = new TextMap(".....", ".....", "..#..", ".....", ".....");
            World world = map.ToWorld(place * 7, place * 13);
            PixelCanvas block = TerrainPainter.BlockAlone(world, place * 7 + 2, place * 13 + 2);
            for (int y = 0; y < block.Height; y++)
            {
                for (int x = 0; x < block.Width; x++)
                {
                    bool Set(int px, int py) => px >= 0 && py >= 0 && px < block.Width && py < block.Height && block.GetPacked(px, py) != 0;
                    int beside = (Set(x - 1, y) ? 1 : 0) + (Set(x + 1, y) ? 1 : 0) + (Set(x, y - 1) ? 1 : 0) + (Set(x, y + 1) ? 1 : 0);
                    if (Set(x, y)) Check.That(beside >= 2, $"At place {place}, the pixel ({x}, {y}) of a block does not stand alone.");
                    else Check.That(beside < 4, $"At place {place}, no single pixel is missing from inside a block ({x}, {y}).");
                }
            }
            // Between its shoulders and its foot a block's sides are straight: nothing of the floor shows
            // through the side of it.
            for (int y = TerrainPainter.CornerReach; y < block.Height - TerrainPainter.CornerReach; y++)
                Check.That(block.GetPacked(0, y) != 0 && block.GetPacked(TS - 1, y) != 0, $"At place {place}, the block is its whole width in row {y}.");
        }
    }

    [Test]
    public static void ATopIsSeenHalfATileInFromEveryEdgeSoAThinWallIsSeenWhole()
    {
        // A mass of rock with thin walls against it and on their own: a wall running east from its side, a
        // wall hanging south from it, a wall standing free, a corner of two thin walls, and a block alone.
        string[] rows =
        [
            "...............",
            ".######........",
            ".##########.#..",
            ".######.....#..",
            "...#........#..",
            "...#...........",
            "...............",
            "..###.....#....",
            "..#............",
            "..#............",
            "...............",
        ];
        World world = new TextMap(rows).ToWorld();
        bool Wall(int x, int y) => y >= 0 && y < rows.Length && x >= 0 && x < rows[y].Length && rows[y][x] == '#';
        // Thin: part of no square of four walls.
        bool Thin(int x, int y) => Wall(x, y)
            && !(Wall(x - 1, y) && Wall(x, y - 1) && Wall(x - 1, y - 1)) && !(Wall(x + 1, y) && Wall(x, y - 1) && Wall(x + 1, y - 1))
            && !(Wall(x - 1, y) && Wall(x, y + 1) && Wall(x - 1, y + 1)) && !(Wall(x + 1, y) && Wall(x, y + 1) && Wall(x + 1, y + 1));
        WallLook look = TerrainLooks.Wall(Tiles.StoneWall);
        var stones = new HashSet<uint> { look.Shade.Packed, look.Lip!.Value.Packed, look.RimLight.Packed, look.RimDark.Packed };
        int thin = 0, seam = 0;
        for (int ty = 0; ty < rows.Length; ty++)
        {
            for (int tx = 0; tx < rows[ty].Length; tx++)
            {
                if (!Thin(tx, ty)) continue;
                thin++;
                PixelCanvas block = TerrainPainter.BlockAlone(world, tx, ty);
                int top = Wall(tx, ty + 1) ? TS : Look.TopRise;
                for (int y = 0; y < top; y++)
                {
                    for (int x = 0; x < TS; x++)
                    {
                        uint pixel = block.GetPacked(x, y);
                        if (pixel == 0 || stones.Contains(pixel)) continue;
                        // A wall a tile wide is seen half a tile in from each side, so all of it is seen: where the
                        // stones of its two sides meet there may be a seam of the darkest tones, and no black.
                        Check.That(pixel == look.Crack.Packed || Gloom.Contains(pixel), $"The top of the thin wall ({tx}, {ty}) is seen whole: stones, and at most a seam where the two sides meet, never black ({x}, {y}).");
                        Check.That(x is >= 5 and <= 10, $"A seam is down the middle of a thin wall ({tx}, {ty}): ({x}, {y}).");
                        seam++;
                    }
                }
            }
        }
        Check.Equal(15, thin, "The map has the thin walls it is meant to have.");
        Check.That(seam > 0, "The stones of the two sides of a thin wall meet in a seam here and there.");

        // The mass is seen half a tile in from each of its edges, the thin walls' faces included, and beyond
        // that it is black.
        PixelCanvas beside = TerrainPainter.BlockAlone(world, 6, 2), above = TerrainPainter.BlockAlone(world, 3, 3);
        for (int i = TS / 2; i < TS; i++)
        {
            Check.That(!InTheDark(beside.GetPacked(TS - 1, i)), $"The top of the mass is seen beside the face of the wall running east from it (row {i}).");
            Check.That(!InTheDark(above.GetPacked(i - TS / 2, TS - 1)) || i - TS / 2 is > 4 and < 11, $"The top of the mass over the wall hanging from it is seen beside the faces at the foot of the mass (column {i - TS / 2}).");
        }
        Check.That(Enumerable.Range(0, TS).Any(i => beside.GetPacked(TS / 4, i) == Palette.Void.Packed), "Away from its edges the mass is black.");
        Check.Equal(Palette.Void.Packed, TerrainPainter.BlockAlone(world, 3, 2).GetPacked(TS / 2, TS / 2), "Deep in it, it is black.");

        PixelCanvas sheet = Overview.Paint(world, new ArtLibrary(), 0, 0, rows[0].Length, rows.Length);
        Repo.SaveShot("walls/thin-walls.png", Pixels.Enlarged(sheet, 4));
    }

    [Test]
    public static void TheBlackOfATopFadesInThroughAFewDarkGreys()
    {
        // A room in rock: its north wall has a face, a lip above the face, and the rock's dark beyond.
        World world = new TextMap(
            "##########", "##########", "##########",
            "###....###", "###....###", "###....###",
            "##########", "##########", "##########").ToWorld();
        WallLook look = TerrainLooks.Wall(Tiles.StoneWall);
        // Where a tone comes in the order a top darkens in: the rim, the line of the wall's darkest tone,
        // each step of grey, black.
        int Rank(uint pixel) => pixel == Palette.Void.Packed ? 2 + Palette.Gloom.Length
            : Array.FindIndex(Palette.Gloom, tone => tone.Packed == pixel) is int step and >= 0 ? 2 + step
            : pixel == look.Crack.Packed ? 1 : 0;
        var walls = new PixelCanvas(10 * TerrainPainter.BlockWidth, 10 * TerrainPainter.BlockHeight);
        TerrainPainter.PaintWalls(world, walls, 0, 0, 0, 0, 9, 9);
        for (int x = 3 * TS; x < 7 * TS; x++)
        {
            // Up the screen from the face's top line: the band of the wall with the face, then the top of
            // the wall north of it, which the dark beyond the lip runs on into.
            var ranks = new List<int>();
            for (int v = Look.TopRise - 1; v >= 0; v--) ranks.Add(Rank(walls.GetPacked(x, 2 * TerrainPainter.BlockHeight + v)));
            for (int v = TS - 1; v >= 0; v--) ranks.Add(Rank(walls.GetPacked(x, 1 * TerrainPainter.BlockHeight + v)));
            string seen = string.Join("", ranks);
            for (int i = 1; i < ranks.Count; i++)
                Check.That(ranks[i] >= ranks[i - 1], $"Column {x}: going up from the face the top only darkens, from the band into the wall beyond it too ({seen}).");
            for (int step = 0; step < Palette.Gloom.Length; step++)
                Check.Equal(1, ranks.Count(r => r == 2 + step), $"Column {x}: it passes through each step of grey, a pixel of each ({seen}).");
            Check.Equal(2 + Palette.Gloom.Length, ranks[^1], $"Column {x}: and is black beyond ({seen}).");
        }
    }

    [Test]
    public static void TheRimOfASideWallTurnsIntoTheLipAtTheCornerOfARoom()
    {
        // The north-west corner of a room. (1, 1) is the rock across the corner from the floor: the wall
        // east of it, (2, 1), is the room's north wall and has a face; the wall south of it is the room's
        // west wall.
        World room = new TextMap(
            "######",
            "######",
            "##....",
            "##....",
            "######",
            "######").ToWorld();
        WallLook look = TerrainLooks.Wall(Tiles.StoneWall);
        bool Lit(uint pixel) => pixel == look.Lip!.Value.Packed || pixel == look.RimLight.Packed || pixel == look.RimDark.Packed;
        PixelCanvas corner = TerrainPainter.BlockAlone(room, 1, 1);

        // Its top's near half is beside the face of the north wall. (Its last rows are at the corner of the
        // floor itself, where the outline may draw in between two stones.)
        int wide = 0;
        for (int y = TS / 2; y < TS - 3; y++)
        {
            Check.Equal(look.Shade.Packed, corner.GetPacked(TS - 1, y), "Beside the face of the wall east of it, the corner's top ends in its line of shade: the rim of the room's side wall runs on up beside the face.");
            Check.That(Lit(corner.GetPacked(TS - 2, y)), "And inside that line it is lit rim.");
            if (Lit(corner.GetPacked(TS - 3, y))) wide++;
        }
        Check.That(wide >= 2, $"The rim is more than a pixel wide beside the face, though a stone of it may be narrow ({wide} rows of {TS / 2 - 3}).");
        // Above that, the rim turns round the corner where the north wall's lip begins, and ends.
        uint turning = corner.GetPacked(TS - 1, TS / 2 - 1);
        Check.That(turning == look.Shade.Packed || Lit(turning), "Just above where the face begins, the rim is still there: it is turning the corner into the lip.");
        PixelCanvas north = TerrainPainter.BlockAlone(room, 1, 0);
        Check.That(InTheDark(north.GetPacked(TS - 1, TS - 1)) || north.GetPacked(TS - 1, TS - 1) == look.Crack.Packed, "It runs up beside the band above the face as far as the band goes, and no further: past it the wall east of it is rock too.");
        Check.That(InTheDark(corner.GetPacked(TS - 7, TS / 2 - 7)) || corner.GetPacked(TS - 7, TS / 2 - 7) == look.Crack.Packed, "The corner is round: half a tile and more out along the diagonal, it is dark.");
        Check.Equal(Palette.Void.Packed, corner.GetPacked(2, TS - 2), "And away from the room it is black.");

        // With no face east of it, the same top is dark there: a room whose north wall is a tile further north.
        World deeper = new TextMap(
            "######",
            "######",
            "######",
            "##....",
            "######").ToWorld();
        PixelCanvas rock = TerrainPainter.BlockAlone(deeper, 1, 1);
        for (int y = 0; y < TS / 2; y++)
            Check.Equal(Palette.Void.Packed, rock.GetPacked(TS - 1, y), "Rock with rock on every side, and no face beside it, is black to its edge, more than half a tile from any.");
    }

    [Test]
    public static void AWallStandsOffTheGroundOfItsOwnRock()
    {
        static double Bright(Rgba c) => 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
        // Every wall over its own ground, the ground under it (TileKind.Under): every wall and seam of every biome.
        (ushort Wall, ushort Ground)[] pairs = [.. Tiles.All.Where(t => t.Layer == TileLayer.Wall && !t.Built).Select(t => (t.Id, Tiles.Named(t.Under)!.Id))];
        Check.That(pairs.Length >= 6, $"Every kind of wall is held to it ({pairs.Length}).");
        foreach ((ushort wall, ushort ground) in pairs)
        {
            WallLook rock = TerrainLooks.Wall(wall);
            GroundLook floor = TerrainLooks.Ground(ground);
            string name = Tiles.Of(wall).Name;
            double darkest = floor.Tones.Min(Bright);
            foreach (Rgba tone in new[] { rock.Crack, rock.Shade, rock.Mid, rock.Light, rock.Glint, rock.RimDark, rock.RimLight, rock.Lip ?? rock.Glint })
                Check.That(!floor.Tones.Contains(tone) && tone != floor.Edge, $"No tone of the {name} is a tone of the ground it stands on ({tone}).");
            // (Rock that is painted as one from its top over its edge, slate, deeprock, marble, is about as light on top as its floor is, and stands off it by its cracks and the light along its edge: so the owner chose it, decision 0180.)
            bool ofOnePiece = rock.Slate != null || rock.Rock != null;
            Check.That(Bright(rock.Shade) < darkest * (ofOnePiece ? 0.9 : 0.75), $"The {name} ends in a shade clearly darker than its ground ({Bright(rock.Shade):0} against {darkest:0}).");
            Check.That(Bright(rock.RimLight) < (ofOnePiece ? 1.3 : 1.2) * darkest, $"The lit top of the {name} is hardly lighter than the darkest of its ground: rock is a dark mass on a lighter floor ({Bright(rock.RimLight):0} against {darkest:0}).");
            // (The owner, 28 December 2026: "still a little difficult to tell top of wall apart from side". Decision 0188.)
            if (rock.OfStones && rock.Lip is { } lip)
            {
                Check.That(Bright(rock.RimLight) > 1.6 * Bright(rock.Mid), $"The top of the {name} is well lighter than its front, so that one sees which is which ({Bright(rock.RimLight):0} against {Bright(rock.Mid):0}).");
                Check.That(Bright(lip) > 1.15 * Bright(rock.RimLight) && Bright(rock.RimDark) > Bright(rock.Light), $"Its edge is lighter still ({Bright(lip):0}), and even its darker stones are lighter than the front's light ones.");
            }
            Check.That(Bright(rock.Mid) < darkest * (ofOnePiece ? 1 : 0.8), $"And so is its face ({Bright(rock.Mid):0} against {darkest:0}).");
            // (Marble is light through and through, and hardly shaded: "too much shading that we don't need", the owner said of it.)
            Check.That(Bright(floor.DeepShadow) < Bright(floor.Shadow) && Bright(floor.Shadow) < Bright(floor.Edge) && (Bright(floor.Edge) < darkest || Tiles.IsMarble(ground)),
                $"The shadow on the ground under the {name} is its ground's own tones, each darker than the last.");
            Check.That(Bright(floor.DeepShadow) > 30, "And none of them is near black.");
        }
    }

    [Test]
    public static void UnderATorchTheCinderwaysAreGreyAndNotClay()
    {
        // The game's light is a torch's warm light, which turns a plain grey tan: so ash and basalt are cool in
        // plain light, and stay greys under a torch, where clay is brown (round G; the review of milestone 12, S5). The ash the owner chose (decision 0174) is a plainer grey than the first: it need lean to blue a little less.
        Rgba torch = Tiles.Of(Tiles.Torch).Light!.Colour;
        double BlueToRed(Rgba c) => c.B * (double)torch.B / Math.Max(1, c.R * (double)torch.R);
        GroundLook ash = TerrainLooks.Ground(Tiles.Ash), clay = TerrainLooks.Ground(Tiles.EarthGround);
        WallLook basalt = TerrainLooks.Wall(Tiles.BasaltWall), earth = TerrainLooks.Wall(Tiles.EarthWall);
        foreach (Rgba tone in ash.Tones)
            Check.That(BlueToRed(tone) >= 0.66, $"Under a torch, each tone of ash is a grey: its blue at least 0.66 of its red ({BlueToRed(tone):0.00}; {tone}).");
        foreach (Rgba tone in new[] { basalt.Shade, basalt.Mid, basalt.Light, basalt.Glint, basalt.RimDark, basalt.RimLight })
            Check.That(BlueToRed(tone) >= 0.7, $"And of basalt ({BlueToRed(tone):0.00}; {tone}).");
        Check.That(clay.Tones.All(t => BlueToRed(t) < 0.45) && BlueToRed(earth.Mid) < 0.45, "Where clay and its earth walls are browns.");
    }

    [Test]
    public static void TheEdgeOfATopRunsInStonesAndNotInGrit()
    {
        // A long wall of a room, seen from the east: its top's west edge runs north to south for 30 tiles.
        var rows = new string[32];
        for (int y = 0; y < rows.Length; y++) rows[y] = y is 0 or 31 ? "####" : ".###";
        World world = new TextMap(rows).ToWorld();
        var walls = new PixelCanvas(TerrainPainter.BlockWidth, 30 * TerrainPainter.BlockHeight);
        TerrainPainter.PaintWalls(world, walls, 1, 1, 1, 1, 1, 30);

        // Where the top begins in each row of pixels down the edge. (A tile's top is its first 16 rows.)
        var first = new List<int>();
        for (int ty = 0; ty < 30; ty++)
            for (int v = 0; v < TS; v++)
                first.Add(Enumerable.Range(0, TS).First(x => walls.GetPacked(x, ty * TerrainPainter.BlockHeight + v) != 0));

        int alone = 0, steps = 0;
        for (int i = 1; i < first.Count - 1; i++)
        {
            if (first[i] != first[i - 1]) steps++;
            if (first[i] != first[i - 1] && first[i] != first[i + 1]) alone++;
        }
        Check.That(first.Max() <= 2, $"The outline stands back from the tile's edge by no more than two pixels ({first.Max()}).");
        Check.That(first.Distinct().Count() >= 2, "It is not a straight line.");
        Check.That(alone * 20 <= first.Count, $"Hardly a row of it stands alone, a pixel out of line with the rows above and below it ({alone} of {first.Count}).");
        double run = first.Count / (double)Math.Max(1, steps);
        Check.That(run is >= 2 and <= 6, $"A level stretch of it is a few pixels long, as the references' are ({run:0.0}).");
    }

    [Test]
    public static void TwoKindsOfWallMeetAmongEachOthersStones()
    {
        // Stone walls west of earth walls, in rows at many places: the two meet on the edge of the tiles (8, y).
        WallLook stone = TerrainLooks.Wall(Tiles.StoneWall), earth = TerrainLooks.Wall(Tiles.EarthWall);
        var ofStone = new HashSet<uint> { stone.Crack.Packed, stone.Shade.Packed, stone.Mid.Packed, stone.Light.Packed, stone.Glint.Packed, stone.Lip!.Value.Packed, stone.RimDark.Packed, stone.RimLight.Packed };
        var ofEarth = new HashSet<uint> { earth.Crack.Packed, earth.Shade.Packed, earth.Mid.Packed, earth.Light.Packed, earth.Glint.Packed, earth.Lip!.Value.Packed, earth.RimDark.Packed, earth.RimLight.Packed };
        var rows = new List<string>();
        for (int i = 0; i < 12; i++)
        {
            rows.Add("################");
            rows.Add("########eeeeeeee");
            rows.Add("................");
        }
        World world = new TextMap([.. rows]).ToWorld();
        int crossed = 0, straight = 0, lines = 0;
        for (int i = 0; i < 12; i++)
        {
            int ty = i * 3 + 1;
            var walls = new PixelCanvas(16 * TerrainPainter.BlockWidth, TerrainPainter.BlockHeight);
            TerrainPainter.PaintWalls(world, walls, 0, ty, 0, ty, 15, ty);
            for (int y = 0; y < walls.Height; y++)
            {
                int earthWest = 0, stoneEast = 0;
                for (int x = 0; x < walls.Width; x++)
                {
                    uint pixel = walls.GetPacked(x, y);
                    if (pixel == 0 || InTheDark(pixel)) continue;
                    Check.That(ofStone.Contains(pixel) || ofEarth.Contains(pixel), "A wall is painted in the tones of the kinds of wall that meet in it, and no others.");
                    if (x < 8 * TS && ofEarth.Contains(pixel)) earthWest++;
                    if (x >= 8 * TS && ofStone.Contains(pixel)) stoneEast++;
                    if (x < 4 * TS) Check.That(ofStone.Contains(pixel), "Half a wall away from where the two kinds meet, the stone wall is all stone.");
                    if (x >= 12 * TS) Check.That(ofEarth.Contains(pixel), "And the earth wall is all earth.");
                }
                lines++;
                if (earthWest > 0 || stoneEast > 0) crossed++;
                else straight++;
            }
        }
        Check.That(crossed * 2 > lines, $"In most rows of pixels one kind reaches past the tiles' edge into the other ({crossed} of {lines}): there is no seam down that edge.");
        Check.That(straight > 0, "Though not in every row: a stone ends where it ends.");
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
        GroundLook earth = TerrainLooks.Ground(Tiles.EarthGround);
        uint under = TerrainLooks.Wall(Tiles.StoneWall).Crack.Packed;
        var shadow = new HashSet<uint> { earth.Edge.Packed, earth.Shadow.Packed, earth.DeepShadow.Packed };
        var floor = new HashSet<uint>(earth.Tones.Select(t => t.Packed));
        floor.UnionWith(shadow);
        // The middle wall of the north row, (2, 1): open ground north of it, rock on its other three sides.
        for (int x = 0; x < TS; x++)
        {
            Check.That(floor.Contains(ground.GetPacked(2 * TS + x, 1 * TS)), "Along a wall's open side the floor beside it runs on under the wall's edge, for rock does not reach the edge of its tile.");
            for (int y = 6; y < TS; y++)
                Check.Equal(under, ground.GetPacked(2 * TS + x, 1 * TS + y), "Further in under a wall the ground's picture is the wall's darkest tone: no top is painted into it.");
        }
        int atFoot = 0, eastOfWall = 0, westOfWall = 0, far = 0;
        for (int i = 0; i < TS; i++)
        {
            if (ground.GetPacked(2 * TS + i, 3 * TS) == earth.Shadow.Packed) atFoot++;        // the first row south of a face
            if (ground.GetPacked(4 * TS, 1 * TS + i) == earth.Shadow.Packed) eastOfWall++;    // the first column east of a wall
            if (shadow.Contains(ground.GetPacked(1 * TS - 1, 1 * TS + i))) westOfWall++;      // the last column west of a wall
            if (shadow.Contains(ground.GetPacked(2 * TS + i, 4 * TS + 8))) far++;             // a tile and a half from any wall
        }
        Check.Equal(TS, atFoot, "The ground at the foot of a face is in the wall's shadow, all along it.");
        Check.Equal(TS, eastOfWall, "So is the ground east of a wall, on its far side from the light.");
        Check.That(westOfWall > TS / 2 && westOfWall < TS, $"West of a wall there is only a thin broken line where the two meet ({westOfWall} of {TS}).");
        Check.That(ground.GetPacked(1 * TS - 1, 1 * TS + 4) != earth.Shadow.Packed, "And never the shadow's own tone: that side faces the light.");
        Check.That(far < TS / 4, $"Out in the open there is none ({far} of {TS}).");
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
        // (Where earth is trodden smooth a whole tile may be of its body alone, and a few of a thousand are.)
        Check.That(tiles.Count > 1000, $"No two tiles of a thousand of plain ground have the same pixels, but for a few that are smooth ({tiles.Count} of 1,024 differ).");
    }
}
