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
        ushort[] walls = [Tiles.None, Tiles.EarthWall, Tiles.StoneWall, Tiles.TurfEarthWall];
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
        // Earth to the west, grass to the east: grass ranks higher. (Where two of the caves' plain grounds meet, the line runs to either side of the tiles' edge: PlainGroundTests.)
        World world = new TextMap(Enumerable.Repeat("........\"\"\"\"\"\"\"\"", 16).ToArray()).ToWorld();
        var ground = new PixelCanvas(16 * TS, 16 * TS);
        TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, 15, 15);
        HashSet<uint> earth = ColoursOf(TerrainLooks.Ground(Tiles.EarthGround)), grass = [.. TerrainLooks.Ground(Tiles.Grass).Tile!.Ramp.Select(tone => tone.Packed)];
        Check.That(!earth.Overlaps(grass), "The two grounds share no colour, so a pixel can be told for one or the other.");

        int border = 8 * TS, reached = 0, furthest = 0, most = TerrainPainter.LapLeast + TerrainPainter.LapTooth;
        var edgeColumns = new HashSet<int>();
        for (int y = 0; y < ground.Height; y++)
        {
            int first = border;
            for (int x = 0; x < ground.Width; x++)
            {
                uint pixel = ground.GetPacked(x, y);
                if (x >= border) Check.That(!earth.Contains(pixel), $"At ({x}, {y}), inside the grass's own tiles, there is no earth: the lower ground never reaches in.");
                else if (grass.Contains(pixel))
                {
                    reached++;
                    furthest = Math.Max(furthest, border - x);
                    first = Math.Min(first, x);
                }
            }
            edgeColumns.Add(first);
        }
        Check.That(reached > 16 * TS / 2, $"The grass reaches into the earth beside it ({reached} pixels).");
        Check.That(furthest <= most, $"It reaches no further than {most} pixels, but it reached {furthest}.");
        Check.That(edgeColumns.Count >= 3, $"The join is a row of blades and not the tiles' edge: down the border it lies in {edgeColumns.Count} different columns.");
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
        Check.Equal(Look.BlockHigh + Look.FootOver, faced.Height, "And a tile and the rise of its top high, a tile and a half, and the few rows in which a stone at its foot may lie.");
        int Count(PixelCanvas picture, int y0, int y1)
        {
            int there = 0;
            for (int y = y0; y < y1; y++)
                for (int x = 0; x < picture.Width; x++)
                    if (picture.GetPacked(x, y) != 0) there++;
            return there;
        }
        int face = Count(faced, Look.TopRise, Look.BlockHigh);
        Check.That(face > TS * TS * 3 / 4, $"A front fills most of the wall's own tile ({face} pixels).");
        Check.That(face < TS * TS, "But not all of it: its free ends and its foot are uneven.");
        Check.That(Count(faced, 0, Look.TopRise) > TS * Look.TopRise / 2, "Above the face is the band of its top.");
        Check.That(Count(unfaced, 0, TS) > TS * TS * 3 / 4, "A wall with a wall south of it shows its whole top.");
        Check.Equal(0, Count(unfaced, TS, unfaced.Height), "And nothing under it: the top of the wall south of it shows there.");
        Check.Equal(0, Count(open, 0, open.Height), "Open ground has an empty picture.");

        // A wall at the south edge of the world: what is south of it is not known, so it shows no face.
        World edge = new TextMap(Enumerable.Repeat("################", 16).ToArray()).ToWorld();
        Check.That(!TerrainPainter.IsFaced(edge, 5, 15), "At the edge of the world a wall shows no face.");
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
        int foot = Look.BlockHigh - 1;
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
            // Between its shoulders and its foot a block's sides stand back by a pixel at the most.
            for (int y = TerrainPainter.CornerReach; y < Look.BlockHigh - TerrainPainter.CornerReach; y++)
                Check.That(block.GetPacked(1, y) != 0 && block.GetPacked(TS - 2, y) != 0, $"At place {place}, the block is nearly its whole width in row {y}.");
        }
    }

    [Test]
    public static void AShadowIsItsGroundsOwnTones()
    {
        static double Bright(Rgba c) => 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
        // (How rock itself stands off its ground is held in ApprovedWallTests.)
        foreach (TileKind wall in Tiles.All.Where(t => t.Layer == TileLayer.Wall && !t.Built))
        {
            ushort ground = Tiles.Named(wall.Under)!.Id;
            GroundLook floor = TerrainLooks.Ground(ground);
            // (Marble is light through and through, and hardly shaded: "too much shading that we don't need", the owner said of it.)
            Check.That(Bright(floor.DeepShadow) < Bright(floor.Shadow) && Bright(floor.Shadow) < Bright(floor.Edge) && (Bright(floor.Edge) < floor.Tones.Min(Bright) || Tiles.IsMarble(ground)),
                $"The shadow on the ground under the {wall.Name} is its ground's own tones, each darker than the last.");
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
        Check.That(run is >= 2 and <= 9, $"A level stretch of it is a few pixels long, as the references' are ({run:0.0}).");
    }

    [Test]
    public static void TheGroundRunsOnUnderRockAndIsDarkerBeforeItAlone()
    {
        // The same floor with rock on it and without: what rock does to the ground is told by that (TerrainPainter.Foot.cs).
        World with = new TextMap(".....", ".###.", ".###.", ".....", ".....").ToWorld(), without = new TextMap(".....", ".....", ".....", ".....", ".....").ToWorld();
        PixelCanvas ground = new(5 * TS, 5 * TS), plain = new(5 * TS, 5 * TS);
        TerrainPainter.PaintGround(with, ground, 0, 0, 0, 0, 4, 4);
        TerrainPainter.PaintGround(without, plain, 0, 0, 0, 0, 4, 4);
        static double Bright(Rgba c) => 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
        double Left(int x0, int y0, int wide, int high)
        {
            double a = 0, b = 0;
            for (int y = y0; y < y0 + high; y++)
                for (int x = x0; x < x0 + wide; x++) (a, b) = (a + Bright(ground.GetPixel(x, y)), b + Bright(plain.GetPixel(x, y)));
            return a / b;
        }
        Check.That(Left(TS, TS + 2, 2, TS) > 0.8 && Left(4 * TS - 2, TS + 2, 2, TS) > 0.8, "Along a wall's open sides the floor beside it runs on under its edge, for rock does not reach the edge of its tile.");
        Check.That(Left(TS + 4, 3 * TS - 3, 3 * TS - 8, 3) > 0.3, "And so it does under its foot, which goes in and out.");
        double foot = Left(TS + 4, 3 * TS, 3 * TS - 8, 1), further = Left(TS + 4, 3 * TS + 3, 3 * TS - 8, 2), past = Left(TS + 4, 3 * TS + 9, 3 * TS - 8, 4);
        Check.That(foot < 0.75, $"At the foot of a front the ground is dark ({foot:0.00} of what it is),");
        Check.That(foot < further && further < 0.95, $"some pixels on less so ({further:0.00}),");
        Check.That(past > 0.99, $"and nine pixels on not at all ({past:0.00}).");
        double east = Left(4 * TS + 1, TS, 6, TS + 8), west = Left(TS - 7, TS, 6, TS + 8), north = Left(TS + 2, TS - 7, 3 * TS - 4, 6);
        Check.That(east > 0.97 && west > 0.97 && north > 0.97, $"To the sides of rock and behind it there is no shade: rock does not radiate ({east:0.00}, {west:0.00}, {north:0.00}).");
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
