// What the waves of an open sea do where rock stands in it (decision 0167; Rendering/Sea/SeaChunk.Rocks.cs, SeaChunk.Waves.cs, OpenSea.Strikes.cs, WaterSheet.cs): that a rock meets the water where its own picture says, to the pixel;
// that a wave breaks there, from whichever side the sea lies, and does not go through; that it is calm behind, and the sea whole again farther in; that nothing else of the sea is another for it; and that what is thrown up is thrown up
// from that edge, at the moment the wave is there. In a sea made by hand, with a straight shore, so that no change to how the world is made moves any of it. It is painted on the CPU, so none of this needs a window.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class WaveTests
{
    const int TS = World.TS;

    // Which way the sea lies from its shore, in tiles.
    static readonly (string Name, int X, int Y)[] Ways = [("south", 0, 1), ("west", -1, 0), ("north", 0, -1), ("east", 1, 0)];

    // How far the shore lies from the middle of the world, in tiles: about as far as the island's.
    const int Shored = 1024;

    // A sea by hand: sand up to a straight shore, then twenty tiles of shallows, six of the shelf, and the deep, for four chunks each way from the middle of that shore; and the open sea over it, made all round.
    static (World World, OpenSea Sea) Shore((string Name, int X, int Y) way)
    {
        var world = new World(3);
        (int midX, int midY) = (way.X * Shored / Chunk.Size, way.Y * Shored / Chunk.Size);
        for (int cy = midY - 4; cy < midY + 4; cy++)
            for (int cx = midX - 4; cx < midX + 4; cx++)
            {
                var chunk = new Chunk(cx, cy);
                ushort[] ground = chunk.Tiles(TileLayer.Ground);
                for (int k = 0; k < ground.Length; k++)
                {
                    // (A shore to the south or east begins at the first tile past the line, one to the north or west at the last before it.)
                    int x = chunk.TileX + k % Chunk.Size, y = chunk.TileY + k / Chunk.Size, far = x * way.X + y * way.Y + (way.X + way.Y < 0 ? -1 : 0) - Shored;
                    ground[k] = far < 0 ? Tiles.ShoreSand : far < 20 ? Tiles.SeaShallows : far < 26 ? Tiles.SeaShelf : Tiles.SeaDeep;
                }
                world.AddChunk(chunk);
            }
        var sea = new OpenSea(world, TerrainLooks.HomeWater);
        Made(sea, way);
        return (world, sea);
    }

    // Lets a sea make what is not made of it, or is out of date.
    static void Made(OpenSea sea, (string Name, int X, int Y) way)
    {
        for (int k = 0; k < 3000; k++) sea.Prepare(way.X * Shored, way.Y * Shored);
    }

    // The tile so far out in a sea and so far along its shore.
    static (int X, int Y) Out((string Name, int X, int Y) way, int far, int along) =>
        (way.X * (Shored + far) + (way.X == 0 ? along : way.X < 0 ? -1 : 0), way.Y * (Shored + far) + (way.Y == 0 ? along : way.Y < 0 ? -1 : 0));

    static bool IsWhite(uint p) => (p & 255) > 226 && (p >> 8 & 255) > 238 && (p >> 16 & 255) > 228 && p >> 24 == 255;

    // A painting of the sea round a place, so many pixels each way.
    static PixelCanvas Painted(OpenSea sea, double clock, double x, double y, int reach, out int left, out int top)
    {
        sea.Paint(clock, x - reach, y - reach, x + reach, y + reach, default);
        (left, top) = (sea.Left, sea.Top);
        return sea.Under;
    }

    // The rock that stands on a tile, and the chunk that has it.
    static (SeaChunk Chunk, SeaRock Rock) RockAt(OpenSea sea, int tx, int ty)
    {
        SeaChunk chunk = sea.At(Num.FloorDiv(tx, Chunk.Size), Num.FloorDiv(ty, Chunk.Size))!;
        return (chunk, chunk.Rocks.Single(r => (chunk.Cx * Chunk.Size + r.TileX, chunk.Cy * Chunk.Size + r.TileY) == (tx, ty)));
    }

    // Every rock and crag there is, set in the shallows of a sea to the south with room between them: the tile of each. (Which design stands on a tile is the tile's own affair, so for each the first tile is taken that has it.)
    static List<(ushort Kind, int X, int Y)> EveryRock(World world)
    {
        var set = new List<(ushort Kind, int X, int Y)>();
        foreach ((ushort kind, int designs) in ((ushort, int)[])[(Tiles.SeaRock, ObjectArt.SeaRockDesigns), (Tiles.SeaCragWest, ObjectArt.CragDesigns)])
            for (int design = 0; design < designs; design++)
            {
                int k = 0;
                (int X, int Y) Tile(int k) => (-44 + k % 22 * 4, Shored + 3 + k / 22 * 4);
                while (ObjectArt.PictureAt(kind, Tile(k).X, Tile(k).Y, 0) % designs != design || set.Any(r => (r.X, r.Y) == Tile(k))) k++;
                (int x, int y) = Tile(k);
                Check.That(y < Shored + 19, $"There is room in the shallows for {Tiles.Of(kind).Name} {design}.");
                world.SetTile(TileLayer.Object, x, y, kind);
                if (kind == Tiles.SeaCragWest) world.SetTile(TileLayer.Object, x + 1, y, Tiles.SeaCragEast);
                set.Add((kind, x, y));
            }
        return set;
    }

    [Test]
    public static void AWaterlineIsWhereAPictureStandsInTheWater()
    {
        var pictures = new List<(string Name, PixelCanvas Colour, int FootX, int FootY)>();
        for (int k = 0; k < ObjectArt.SeaRockDesigns; k++)
        {
            Picture rock = ObjectArt.SeaRock(k);
            pictures.Add(($"rock {k}", rock.Colour, rock.OriginX, rock.OriginY));
        }
        for (int k = 0; k < ObjectArt.CragDesigns; k++)
        {
            (PixelCanvas colour, int footX, int footY) = ObjectArt.WholeCrag(k);
            pictures.Add(($"crag {k}", colour, footX, footY));
        }
        foreach ((string name, PixelCanvas colour, int footX, int footY) in pictures)
        {
            Waterline line = Waterline.Of(colour, footX, footY);
            int columns = 0, deepest = 0, within = 0;
            for (int x = 0; x < colour.Width; x++)
            {
                int high = -1, low = -1;
                for (int y = 0; y < colour.Height; y++)
                    if (colour.GetPacked(x, y) >> 24 >= 200) (high, low) = (high < 0 ? y : high, y);
                int back = int.MaxValue, front = int.MinValue, covered = 0;
                for (int y = -footY - 2; y < colour.Height - footY + 2; y++)
                    if (line.Covers(x - footX, y)) (back, front, covered) = (Math.Min(back, y + footY), y + footY, covered + 1);
                Check.Equal(low, covered == 0 ? -1 : front, $"{name}: in column {x} the water meets it in front at the lowest pixel of its picture.");
                if (covered == 0) continue;
                Check.That(back >= high, $"{name}: in column {x} the water behind it is hidden by it: it is met no higher than the picture goes ({back}, {high}).");
                (columns, deepest, within) = (columns + 1, Math.Max(deepest, covered), within + covered);
            }
            Check.Equal(columns, line.Wide, $"{name}: it is as broad in the water as its picture is.");
            Check.That(deepest >= 0.45 * columns && deepest <= 0.85 * columns, $"{name}: it is about three quarters as deep as it is broad, or as deep as it hides ({deepest} of {columns}).");
        }
        Console.WriteLine($"    {pictures.Count} rocks and crags, each met by the water at its picture's own foot");
    }

    [Test]
    public static void TheWavesStrikeWhereTheRockIsSeen()
    {
        (World world, OpenSea sea) = Shore(Ways[0]);
        List<(ushort Kind, int X, int Y)> set = EveryRock(world);
        Made(sea, Ways[0]);
        int edges = 0;
        foreach ((ushort kind, int tx, int ty) in set)
        {
            (SeaChunk chunk, SeaRock rock) = RockAt(sea, tx, ty);
            // The whole of its picture as it stands in the world.
            (PixelCanvas colour, int footX, int footY) = kind == Tiles.SeaRock ? (ObjectArt.SeaRock(ObjectArt.PictureAt(kind, tx, ty, 0)) is var p ? (p.Colour, p.OriginX, p.OriginY) : default) : ObjectArt.WholeCrag(ObjectArt.PictureAt(kind, tx, ty, 0));
            int left = tx * TS + (kind == Tiles.SeaRock ? TS / 2 : TS) - footX, top = (ty + 1) * TS - footY;
            bool Seen(int x, int y) => colour.GetPacked(x - left, y - top) >> 24 >= 200;
            int fronts = 0;
            for (int k = rock.From; k < rock.From + rock.Count; k++)
            {
                SeaEdge edge = chunk.Edges[k];
                int x = (int)Math.Floor(edge.X), y = (int)Math.Floor(edge.Y);
                if (edge.OutY > 0.5f)
                {
                    fronts++;
                    Check.That(Seen(x, y - 1) || Seen(x - 1, y) || Seen(x + 1, y), $"{Tiles.Of(kind).Name} at ({tx}, {ty}): its edge in front lies right against its picture, at ({x - left}, {y - top}).");
                    Check.That(!Seen(x, y), $"And is water, not rock, at ({x - left}, {y - top}).");
                }
                Check.That(edge.Takes is >= 0 and <= 1 && edge.Comes is >= 0 and <= 1, "What comes to an edge and what strikes it are shares.");
            }
            Check.That(fronts >= 8, $"{Tiles.Of(kind).Name} at ({tx}, {ty}) has an edge in front ({fronts} pixels).");
            Check.Equal(chunk.Edges.GetRange(rock.From, rock.Count).Max(e => e.Takes), chunk.Edges[rock.Fore].Takes, "It is struck hardest where it says it is.");
            Check.That(chunk.Edges[rock.Fore].Square > 0.6f, "And that is on the side the waves come in on.");
            edges += rock.Count;
        }
        Console.WriteLine($"    {set.Count} rocks and crags in the sea, {edges} pixels of edge");
    }

    [Test]
    public static void AWaveBreaksOnARockFromEverySideAndDoesNotGoThroughIt()
    {
        foreach ((string Name, int X, int Y) way in Ways)
        {
            (World world, OpenSea sea) = Shore(way);
            // Three crags, well apart along the shore.
            (int X, int Y)[] crags = [Out(way, 8, -14), Out(way, 8, 1), Out(way, 8, 13)];
            // How much white there is over two comings of the waves, ten paintings a second: before them, and behind them, as broad as they are.
            (int Before, int Behind) Whites()
            {
                int before = 0, behind = 0;
                foreach ((int tx, int ty) in crags)
                {
                    double cx = (tx + 1) * TS, cy = (ty + 0.5) * TS;
                    for (int k = 0; k < 132; k++)
                    {
                        PixelCanvas painted = Painted(sea, 40 + k * 0.1, cx, cy, 40, out int left, out int top);
                        for (int y = -30; y <= 30; y++)
                            for (int x = -30; x <= 30; x++)
                            {
                                int off = x * way.X + y * way.Y, across = Math.Abs(x * way.Y + y * way.X);
                                // (A crag is two tiles broad; seen from the side one tile.)
                                if (across > (way.X == 0 ? 12 : 5) || !IsWhite(painted.GetPacked((int)cx + x - left, (int)cy + y - top))) continue;
                                if (off is > 9 and < 22) before++;
                                else if (off < (way.X == 0 ? -9 : -17) && off > -29) behind++;
                            }
                    }
                }
                return (before, behind);
            }
            (int openBefore, int openBehind) = Whites();
            foreach ((int tx, int ty) in crags)
            {
                world.SetTile(TileLayer.Object, tx, ty, Tiles.SeaCragWest);
                world.SetTile(TileLayer.Object, tx + 1, ty, Tiles.SeaCragEast);
            }
            Made(sea, way);
            (int rockBefore, int rockBehind) = Whites();
            Console.WriteLine($"    a sea to the {way.Name}: {rockBefore} white pixels before three crags ({openBefore} with none there), {rockBehind} behind them ({openBehind})");
            Check.That(openBehind > 200, $"With nothing there the lines of foam go by, in a sea to the {way.Name} ({openBehind}).");
            Check.That(rockBehind < 0.4 * openBehind, $"Behind a crag in a sea to the {way.Name} it is calm: a line of foam does not go through it ({rockBehind} white pixels, {openBehind} with none there).");
            Check.That(rockBefore > 1.3 * openBefore, $"And it breaks white before it ({rockBefore}, {openBefore} with none there).");
        }
    }

    [Test]
    public static void BehindARockTheSeaIsWholeAgainFartherIn()
    {
        (World world, OpenSea sea) = Shore(Ways[0]);
        SeaChunk? at(int x, int y) => sea.At(Num.FloorDiv(x, SeaChunk.Px), Num.FloorDiv(y, SeaChunk.Px));
        Check.That(at(0, Shored * TS + 20) is { Meets: false }, "Where nothing stands in the sea there is no wave map.");
        const int tx = 2, ty = Shored + 14;
        world.SetTile(TileLayer.Object, tx, ty, Tiles.SeaCragWest);
        world.SetTile(TileLayer.Object, tx + 1, ty, Tiles.SeaCragEast);
        Made(sea, Ways[0]);
        int middle = (tx + 1) * TS, back = (ty + 1) * TS - 24;
        (int Comes, double Late) Map(int x, int y) => at(x, y) is { Meets: true } chunk ? (chunk.Comers[(y & (SeaChunk.Px - 1)) * SeaChunk.Px + (x & (SeaChunk.Px - 1))], chunk.Late[(y & (SeaChunk.Px - 1)) * SeaChunk.Px + (x & (SeaChunk.Px - 1))] / 4.0) : (255, 0);
        var told = new List<string>();
        int least = 256;
        double latest = 0;
        for (int off = 4; off < 200; off += 12)
        {
            (int comes, double late) = Map(middle, back - off);
            told.Add($"{comes * 100 / 255}%/{late:0}");
            (least, latest) = (Math.Min(least, comes), Math.Max(latest, late));
        }
        Console.WriteLine($"    in from a crag, 12 pixels a step, how much of a wave comes and how many pixels later: {string.Join(' ', told)}");
        Check.That(Map(middle, back - 4).Comes < 90, $"Right behind it hardly anything of a wave comes ({Map(middle, back - 4).Comes} of 255).");
        Check.That(latest is > 1.5 and < 30, $"What comes round it comes later ({latest:0.0} pixels of its way at the most).");
        Check.Equal((255, 0.0), Map(middle, back - 170), "Ten tiles farther in the wave is whole, and in time.");
        Check.Equal((255, 0.0), Map(middle + 150, back - 40), "Beside it, well clear of it, too.");
        Check.Equal((255, 0.0), Map(middle, (ty + 1) * TS + 60), "And out before it.");
        Check.That(Map(middle + 26, back - 30).Comes > Map(middle, back - 30).Comes, "The nearer the edge of its lee, the more comes.");
    }

    [Test]
    public static void ARockChangesTheSeaRoundItselfAndBehindItAndNowhereElse()
    {
        (World world, OpenSea sea) = Shore(Ways[0]);
        const int tx = 1, ty = Shored + 12, reach = 260;
        double cx = (tx + 0.5) * TS, cy = (ty + 0.5) * TS;
        double[] clocks = [3, 4.7, 21.35, 60.1, 333.3];
        uint[][] was = [.. clocks.Select(clock => Painted(sea, clock, cx, cy, reach, out _, out _).Pixels.ToArray())];
        world.SetTile(TileLayer.Object, tx, ty, Tiles.SeaRock);
        Made(sea, Ways[0]);
        int differ = 0, same = 0;
        for (int c = 0; c < clocks.Length; c++)
        {
            PixelCanvas now = Painted(sea, clocks[c], cx, cy, reach, out int left, out int top);
            ReadOnlySpan<uint> pixels = now.Pixels;
            for (int y = 0; y < now.Height; y++)
                for (int x = 0; x < now.Width; x++)
                {
                    if (pixels[y * now.Width + x] == was[c][y * now.Width + x])
                    {
                        same++;
                        continue;
                    }
                    differ++;
                    double dx = left + x + 0.5 - cx, dy = top + y + 0.5 - cy, far = Math.Sqrt(dx * dx + dy * dy);
                    // Within what a wave throws back of it; before it, where the wave is seen to rise (and its lace behind it); or in its lee, which is no broader than the fan of ways the waves come by, and no longer than it reaches (and
                    // to the top of the wave that runs up the sand there).
                    bool round = far < 50, before = dy > 0 && dy < SeaChunk.Rises + 44 && Math.Abs(dx) < 14 + dy * 0.4 + TS / 2, lee = dy < 0 && -dy < SeaChunk.Reach + 24 && Math.Abs(dx) < 14 - dy * 0.8 + TS;
                    Check.That(round || before || lee, $"A rock changes nothing of the sea ({dx:0}, {dy:0}) pixels from it, at {clocks[c]} s.");
                }
        }
        Console.WriteLine($"    one rock: {differ} pixels of {differ + same} are not as they were, all of them round it, before it or behind it");
        Check.That(differ > 2000, $"It does change it there ({differ} pixels).");
        world.SetTile(TileLayer.Object, tx, ty, Tiles.None);
        Made(sea, Ways[0]);
        for (int c = 0; c < clocks.Length; c++)
            Check.That(Painted(sea, clocks[c], cx, cy, reach, out _, out _).Pixels.SequenceEqual(was[c]), $"With the rock taken away the sea lies as it did, at {clocks[c]} s.");
    }

    [Test]
    public static void TheWaterIsThrownUpFromTheEdgeAsTheWaveIsThere()
    {
        foreach ((string Name, int X, int Y) way in Ways)
        {
            (World world, OpenSea sea) = Shore(way);
            (int tx, int ty) = Out(way, 9, 1);
            world.SetTile(TileLayer.Object, tx, ty, Tiles.SeaRock);
            Made(sea, way);
            (SeaChunk chunk, SeaRock rock) = RockAt(sea, tx, ty);
            WaterSheet before = new(), behind = new();
            PixelCanvas canvas = new(WaterSheet.Wide, WaterSheet.High), other = new(WaterSheet.Wide, WaterSheet.High);
            int left = (int)((rock.Left + rock.Right) / 2) - WaterSheet.Wide / 2, top = (int)rock.Bottom + WaterSheet.Down - WaterSheet.High, strikes = 0, most = 0;
            double highest = 0, last = -9;
            // Three comings of the waves, a frame at a time.
            for (int f = 0; f < 60 * 20; f++)
            {
                double clock = 100 + f / 60.0;
                float hard = sea.StruckWithin(chunk, rock, clock, 1 / 60.0);
                if (hard > 0.12f)
                {
                    strikes++;
                    Check.That(clock - last > 1.5, $"Each wave strikes it once ({clock - last:0.00} s after the one before).");
                    last = clock;
                }
                bool thrown = sea.Throw(chunk, rock, clock, before, behind, left, top);
                // (A wave is before some places of the edge a little sooner than before that where it strikes hardest, and round the back later.)
                if (hard <= 0 && !thrown) continue;
                int seen = 0;
                foreach ((WaterSheet sheet, PixelCanvas into) in new[] { (before, canvas), (behind, other) })
                {
                    if (!thrown || !sheet.Draw(into)) continue;
                    for (int y = 0; y < into.Height; y++)
                        for (int x = 0; x < into.Width; x++)
                        {
                            if (into.GetPacked(x, y) >> 24 == 0) continue;
                            seen++;
                            double wx = left + x + 0.5, wy = top + y + 0.5;
                            Check.That(into.GetPacked(x, y) >> 24 == 255, "What is thrown up is wholly there or wholly not.");
                            Check.That(wx > rock.Left - 24 && wx < rock.Right + 24 && wy < rock.Bottom + WaterSheet.Down && wy > rock.Top - WaterSheet.Up, $"It is thrown up from the edge and falls back beside it (at {wx - rock.Left:0} from its left, {wy - rock.Bottom:0} from its foot).");
                            highest = Math.Max(highest, rock.Top - wy);
                        }
                }
                most = Math.Max(most, seen);
            }
            Console.WriteLine($"    a sea to the {way.Name}: {strikes} strikes in 20 s, {most} pixels of water in the air at the most, as far as {highest:0} pixels up from the back of the rock");
            Check.That(strikes is >= 3 and <= 7, $"Two waves come each {TerrainLooks.HomeWater.Every} s, and most strike hard ({strikes} in 20 s).");
            Check.That(most > 60, $"A strike throws up water that is seen ({most} pixels).");
            // Long after a strike and before the next there is nothing in the air.
            double quiet = -1;
            for (double t = 130; t < 137 && quiet < 0; t += 1 / 60.0)
                if (sea.StruckWithin(chunk, rock, t, 1 / 60.0) > 0.12f) quiet = t + 2.2;
            Check.That(quiet > 0 && !sea.Throw(chunk, rock, quiet, before, behind, left, top), "Two seconds after a strike all of it has fallen back.");
        }
    }

    [Test]
    public static void AWaveIsSeenToComeBeforeItStrikes()
    {
        // The owner, 27 December 2026: "sometimes it seems waves break on rocks despite there being no visible wave/foam in the water". From close to the shore to farther out than any line of foam begins, and from each side the sea may lie.
        foreach ((string Name, int X, int Y) way in Ways)
            foreach (int far in (int[])[5, 8, 10])
            {
                (World world, OpenSea sea) = Shore(way);
                (int tx, int ty) = Out(way, far, 1);
                world.SetTile(TileLayer.Object, tx, ty, Tiles.SeaCragWest);
                world.SetTile(TileLayer.Object, tx + 1, ty, Tiles.SeaCragEast);
                Made(sea, way);
                (SeaChunk chunk, SeaRock rock) = RockAt(sea, tx, ty);
                SeaEdge fore = chunk.Edges[rock.Fore];
                // How far before the edge that is struck hardest the whitest line across the way of the wave lies, and how many of its fifteen pixels are white or nearly; within 44 pixels of it.
                (int Off, int White) Crest(double clock)
                {
                    PixelCanvas painted = Painted(sea, clock, fore.X, fore.Y, 64, out int left, out int top);
                    (int Off, int White) best = (0, 0);
                    for (int off = 3; off <= 44; off++)
                    {
                        int white = 0;
                        for (int across = -7; across <= 7; across++)
                        {
                            uint p = painted.GetPacked((int)Math.Floor(fore.X) + way.X * off + way.Y * across - left, (int)Math.Floor(fore.Y) + way.Y * off + way.X * across - top);
                            if ((p & 255) > 190 && (p >> 8 & 255) > 222 && (p >> 16 & 255) > 205) white++;
                        }
                        if (white > best.White) best = (off, white);
                    }
                    return best;
                }
                int strikes = 0, seen = 0, nearer = 0;
                for (int f = 0; f < 60 * 27; f++)
                {
                    double clock = 200 + f / 60.0;
                    if (sea.StruckWithin(chunk, rock, clock, 1 / 60.0) < 0.3f) continue;
                    strikes++;
                    (int Off, int White) early = Crest(clock - 1.3), late = Crest(clock - 0.6);
                    if (late.White >= 5) seen++;
                    if (late.Off < early.Off || early.White < 4) nearer++;
                }
                Console.WriteLine($"    a sea to the {way.Name}, {far} tiles out: {strikes} waves strike a crag in 27 s, {seen} of them seen before it, {nearer} nearer it the later one looks");
                Check.That(strikes >= 3, $"Waves strike a crag {far} tiles out in a sea to the {way.Name} ({strikes} in 27 s).");
                Check.That(seen >= strikes * 0.8, $"A wave that strikes it is seen before it, more than half a second earlier ({seen} of {strikes}, {far} tiles out in a sea to the {way.Name}).");
                Check.That(nearer >= strikes * 0.7, $"And is seen to come nearer ({nearer} of {strikes}).");
            }
    }

    [Test]
    public static void WhoeverWadesIsStruckInTheOpenAndNotBehindARock()
    {
        // Five tiles out, where the lines of foam are there to be seen.
        (World world, OpenSea sea) = Shore(Ways[0]);
        const int tx = 1, ty = Shored + 5;
        world.SetTile(TileLayer.Object, tx, ty, Tiles.SeaCragWest);
        world.SetTile(TileLayer.Object, tx + 1, ty, Tiles.SeaCragEast);
        Made(sea, Ways[0]);
        SeaEdge[] shins = OpenSea.ShapeOf(Waterline.Round(5, 3));
        Check.That(shins.Length is > 14 and < 40 && shins.All(e => Math.Abs(e.OutX * e.OutX + e.OutY * e.OutY - 1) < 0.01), $"Somebody's shins have an edge all round ({shins.Length} pixels), each looking straight out.");
        WaterSheet before = new(), behind = new();
        var canvas = new PixelCanvas(WaterSheet.Wide, WaterSheet.High);
        int Struck(double x, double y)
        {
            int frames = 0;
            for (int f = 0; f < 60 * 14; f++)
                if (sea.Throw(shins, x, y, 0.42, 50 + f / 60.0, before, behind, (int)x - WaterSheet.Wide / 2, (int)y + 14 - WaterSheet.High) && before.Draw(canvas)) frames++;
            return frames;
        }
        // Eight tiles to the side, with nothing before them; and right behind the crag.
        int open = Struck((tx + 9) * TS, ty * TS - 10), lee = Struck((tx + 1) * TS, (ty + 1) * TS - 34);
        Console.WriteLine($"    in 14 s water flies about the shins of one who stands in the open for {open} frames, and of one behind a crag for {lee}");
        Check.That(open > 30, $"The waves strike whoever stands in the open ({open} frames).");
        Check.That(lee < open / 4, $"Behind a crag they are spared ({lee} frames, {open} in the open).");
        // Farther out than any line of foam there is nothing to be seen that would strike them, and nothing does.
        Check.Equal(0, Struck((tx + 9) * TS, (Shored + 10) * TS), "Where no line of foam is seen nobody is struck by one.");
    }

    [Test]
    public static void RocksAreTheSameThroughAnyWindow()
    {
        (World world, OpenSea sea) = Shore(Ways[3]);
        foreach ((int far, int along) in ((int, int)[])[(4, -3), (7, 1), (8, 2), (12, -6), (15, 5), (3, 8)])
        {
            (int x, int y) = Out(Ways[3], far, along);
            world.SetTile(TileLayer.Object, x, y, Tiles.SeaRock);
        }
        (int wx, int wy) = Out(Ways[3], 10, 9);
        world.SetTile(TileLayer.Wall, wx, wy, Tiles.SaltstoneWall);
        Made(sea, Ways[3]);
        int compared = 0;
        foreach (double clock in (double[])[12.25, 77.7])
        {
            var broad = new PixelCanvas(1, 1);
            const int shore = Shored * TS;
            PixelCanvas painted = Painted(sea, clock, shore + 130, 20, 200, out int left, out int top);
            broad = painted.Clone();
            foreach ((int cx, int cy) in ((int, int)[])[(shore + 90, -40), (shore + 140, 60), (shore + 201, 7)])
            {
                PixelCanvas now = Painted(sea, clock, cx, cy, 70, out int l, out int t);
                for (int y = cy - 60; y < cy + 60; y++)
                    for (int x = cx - 60; x < cx + 60; x++)
                    {
                        uint a = now.GetPacked(x - l, y - t), b = broad.GetPacked(x - left, y - top);
                        if (a != b) Check.That(false, $"The pixel ({x}, {y}) of a sea with rocks in it is the same through a small window as through a broad one, at {clock} s ({a:x8}, {b:x8}).");
                        compared++;
                    }
            }
        }
        Console.WriteLine($"    {compared} pixels compared");
    }

    [Test]
    public static void AStrikeMakesNothingNew()
    {
        (World world, OpenSea sea) = Shore(Ways[0]);
        for (int k = 0; k < 8; k++) world.SetTile(TileLayer.Object, -12 + 3 * k, Shored + 5 + k % 3 * 4, Tiles.SeaRock);
        Made(sea, Ways[0]);
        WaterSheet before = new(), behind = new();
        var canvas = new PixelCanvas(WaterSheet.Wide, WaterSheet.High);
        SeaEdge[] shins = OpenSea.ShapeOf(Waterline.Round(5, 3));
        int thrown = 0;
        void Frames(double from, int frames)
        {
            for (int f = 0; f < frames; f++)
            {
                double clock = from + f / 60.0;
                sea.Paint(clock, -200, Shored * TS - 40, 200, Shored * TS + 240, default);
                for (int cy = Shored / Chunk.Size; cy <= Shored / Chunk.Size + 1; cy++)
                    for (int cx = -2; cx <= 1; cx++)
                    {
                        if (sea.At(cx, cy) is not { Meets: true } chunk) continue;
                        for (int k = 0; k < chunk.Rocks.Count; k++)
                        {
                            SeaRock rock = chunk.Rocks[k];
                            if (sea.Throw(chunk, rock, clock, before, behind, (int)rock.Left - 30, (int)rock.Bottom + WaterSheet.Down - WaterSheet.High) && before.Draw(canvas)) thrown++;
                        }
                    }
                if (sea.Throw(shins, 60, Shored * TS + 150, 0.4, clock, before, behind, 12, Shored * TS + 84) && before.Draw(canvas)) thrown++;
            }
        }
        Frames(10, 60);
        long was = GC.GetAllocatedBytesForCurrentThread();
        thrown = 0;
        Frames(20, 420);
        long made = GC.GetAllocatedBytesForCurrentThread() - was;
        Console.WriteLine($"    {thrown} sheets of water in 420 frames, {made} bytes made");
        Check.That(thrown > 100, "Waves strike all the while.");
        Check.Equal(0L, made, "A sea that breaks on rocks makes nothing new, frame after frame.");
    }

    [Test]
    public static void ARockSetDownOrTakenAwayIsKnownAtOnce()
    {
        (World world, OpenSea sea) = Shore(Ways[0]);
        const int tx = 3, ty = Shored + 9;
        int Rocks() => sea.At(0, Shored / Chunk.Size)!.Rocks.Count;
        void Look() => sea.Paint(9, tx * TS - 80, ty * TS - 80, tx * TS + 80, ty * TS + 80, default);
        Look();
        Check.Equal(0, Rocks(), "Nothing stands in the sea.");
        // In sight, and so in the very next painting.
        world.SetTile(TileLayer.Object, tx, ty, Tiles.SeaRock);
        Look();
        Check.Equal(1, Rocks(), "A rock set down in sight is one the waves know of in the next frame.");
        world.SetTile(TileLayer.Wall, tx + 1, ty, Tiles.SaltstoneWall);
        Look();
        Check.Equal(2, Rocks(), "And so is a tile of wall beside it.");
        world.SetTile(TileLayer.Object, tx, ty, Tiles.None);
        world.SetTile(TileLayer.Wall, tx + 1, ty, Tiles.None);
        Look();
        Check.Equal(0, Rocks(), "Taken away, they are gone.");
        Check.That(sea.At(0, Shored / Chunk.Size) is { Meets: false }, "And with them the wave map.");
    }
}
