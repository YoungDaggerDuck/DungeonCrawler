// The island's coast as the window shows it (decisions 0160 to 0167), for the owner to judge and for the lead to look at after any change to it: frames of the game itself at the strand nearest home, waded out to where the shelf begins,
// a wave as it comes and goes, the shores that face each way, and the sea from its shore out to the night in one picture. They are saved to build/shots/coast/.

using System.Runtime.InteropServices;
using Engine;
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

public static class CoastShotsTests
{
    const int TS = World.TS;

    static (int X, int Y) TileOf(Hands h) => (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));

    // A game on a sandy shore of a world (which one decides what stands there; the isles lie off some shores, and then the sea has no night there): the strand nearest home, or the one found out from the middle of the island along a bearing, in eighths of a turn from east by south.
    static Hands OnAShore(ArtLibrary art, int? bearing = null, int seed = 9)
    {
        var h = new Hands(NewGame.Start(seed), art);
        h.Session.Spawning.Quiet = true;
        if (bearing is not { } eighths) return h.Say("/go strand").For(2.5);
        Plan plan = h.Session.Generation.Plan!;
        int strand = h.Session.Rules.IndexOf("strand");
        // (A little to either side of the bearing, if rock stands in the sea where it comes to the shore.)
        for (int aside = 0; aside < 17; aside++)
        {
            double turn = eighths * Math.PI / 4 + (aside + 1) / 2 * ((aside & 1) == 0 ? 0.05 : -0.05);
            (double dx, double dy) = (Math.Cos(turn), Math.Sin(turn));
            for (int far = 400; far < 1400; far++)
            {
                int x = (int)Math.Round(dx * far), y = (int)Math.Round(dy * far);
                if (plan.Map.At(x, y).Biome != strand || plan.Map.Island!.Beach(x, y) < 5) continue;
                return h.Say($"/go {x} {y}").For(2.5);
            }
        }
        throw new InvalidOperationException($"No strand lies out from the middle of the island by {eighths} eighths of a turn.");
    }

    // Wades out from where the player stands to the nearest tile of the shallows that is `far` tiles or more from any land, or has the shelf beside it.
    static void WadeOut(Hands h, int far)
    {
        World world = h.World;
        bool Deep(int x, int y)
        {
            if (world.GetTile(TileLayer.Ground, x, y) != Tiles.SeaShallows) return false;
            for (int oy = -far; oy <= far; oy++)
                for (int ox = -far; ox <= far; ox++)
                    if (world.GetTile(TileLayer.Ground, x + ox, y + oy) is not (Tiles.SeaShallows or Tiles.SeaShelf)) return false;
            return true;
        }
        List<(int X, int Y)>? way = Hands.WayTo(world, TileOf(h), Deep, furthest: 80);
        Check.That(way != null && h.Follow(way), $"From the shore there is a way on foot {far} tiles out into the shallows.");
        h.For(0.6);
    }

    [GpuTest]
    public static void TheCoastAsTheWindowShowsIt(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        Hands h = OnAShore(art);
        using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "coast"));
        World world = h.World;
        (int X, int Y) at = TileOf(h);
        Check.Equal(Tiles.ShoreSand, world.GetTile(TileLayer.Ground, at.X, at.Y), $"/go strand stands the player on the sand, at ({at.X}, {at.Y}).");
        Check.Equal(h.Session.Rules.IndexOf("strand"), h.Session.Felt.At(at.X, at.Y), "Where the strand is felt.");
        PixelCanvas strand = shots.Save("01-on-the-strand", pointer: false);

        // Down to the water's edge, and a wave as it comes up the sand and runs back: eight frames, one wave.
        List<(int X, int Y)>? down = Hands.WayTo(world, at, (x, y) => world.GetTile(TileLayer.Ground, x, y) == Tiles.ShoreSand && Tiles.IsWade[world.GetTile(TileLayer.Ground, x, y + 2)] || world.GetTile(TileLayer.Ground, x, y) == Tiles.ShoreSand && Tiles.IsWade[world.GetTile(TileLayer.Ground, x + 2, y)]
            || world.GetTile(TileLayer.Ground, x, y) == Tiles.ShoreSand && Tiles.IsWade[world.GetTile(TileLayer.Ground, x - 2, y)] || world.GetTile(TileLayer.Ground, x, y) == Tiles.ShoreSand && Tiles.IsWade[world.GetTile(TileLayer.Ground, x, y - 2)], furthest: 60);
        Check.That(down != null && h.Follow(down), "From where /go strand stands them the player walks down to the water's edge.");
        for (int k = 0; k < 8; k++)
        {
            h.For(TerrainLooks.HomeWater.Every / 8);
            shots.Save($"02-a-wave-{k + 1}", pointer: false);
        }

        // Out into the water: a few tiles in, and then to where the shelf begins.
        WadeOut(h, 3);
        shots.Save("03-wading", pointer: false);
        bool Edge(int x, int y) => world.GetTile(TileLayer.Ground, x, y) == Tiles.SeaShallows &&
            (world.GetTile(TileLayer.Ground, x + 1, y) == Tiles.SeaShelf || world.GetTile(TileLayer.Ground, x - 1, y) == Tiles.SeaShelf ||
             world.GetTile(TileLayer.Ground, x, y + 1) == Tiles.SeaShelf || world.GetTile(TileLayer.Ground, x, y - 1) == Tiles.SeaShelf);
        List<(int X, int Y)>? way = Hands.WayTo(world, TileOf(h), Edge, furthest: 80);
        Check.That(way != null && h.Follow(way), "From the strand there is a way on foot out through the shallows to where the shelf begins.");
        h.For(0.8);
        at = TileOf(h);
        Check.That(Tiles.IsWade[world.GetTile(TileLayer.Ground, at.X, at.Y)], $"They stand in the shallows at their outer edge ({at.X}, {at.Y}).");
        PixelCanvas edge = shots.Save("04-where-the-shelf-begins", pointer: false);
        Check.That(Differ(strand, edge) > 0.5, "The window shows another place there than on the strand.");
        Mover figure = h.Playing.Scene.Movers.First(m => m.Order == WorldRenderer.PlayerOrder && m.Id == 0);
        Check.That(figure.Sunk > 0 && figure.ShadowWidth == 0, $"Out there the player's figure stands in the water, with no shadow on the ground ({figure.Sunk} rows of it under, a shadow of {figure.ShadowWidth}).");
    }

    [GpuTest]
    public static void TheShoresThatFaceEachWay(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        foreach ((int bearing, string name) in ((int, string)[])[(0, "east"), (2, "south"), (4, "west"), (6, "north"), (1, "south-east"), (5, "north-west")])
        {
            Hands h = OnAShore(art, bearing);
            using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "coast"));
            WadeOut(h, 4);
            shots.Save($"05-the-{name}-shore", pointer: false);
        }
    }

    [GpuTest]
    public static void BoardsAndRockInTheShallows(Renderer2D renderer)
    {
        // What a player may do there, and what the next step lays there: boards out over the water, and rock standing in it.
        var art = new ArtLibrary();
        Hands h = OnAShore(art, 2);
        WadeOut(h, 4);
        World world = h.World;
        (int px, int py) = TileOf(h);
        for (int k = 0; k < 7; k++)
            for (int across = 0; across < 2; across++)
                if (Tiles.IsWade[world.GetTile(TileLayer.Ground, px - 4 + across, py - 3 + k)]) world.SetTile(TileLayer.Floor, px - 4 + across, py - 3 + k, Tiles.OakFloor);
        foreach ((int ox, int oy) in ((int, int)[])[(4, -1), (5, -1), (4, 0), (7, 2), (3, 3)])
            if (Tiles.IsWade[world.GetTile(TileLayer.Ground, px + ox, py + oy)]) world.SetTile(TileLayer.Wall, px + ox, py + oy, Tiles.MossrockWall);
        h.For(1.2);
        using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "coast"));
        shots.Save("08-boards-and-rock-in-the-shallows", pointer: false);
    }

    [GpuTest]
    public static void AWaveBreaksOnWhatStandsInTheSea(Renderer2D renderer)
    {
        // Decision 0167. A crag in the open shallows, with a rock and a bit of wall by it, and one wave as it strikes the crag: eight frames of the window, an eighth of a second apart, side by side.
        var art = new ArtLibrary();
        Hands h = OnAShore(art, 2, seed: 7);
        World world = h.World;
        (int X, int Y) from = TileOf(h);
        // The nearest tile well out in the shallows with nothing standing round it.
        bool Open(int x, int y)
        {
            for (int oy = -4; oy <= 4; oy++)
                for (int ox = -7; ox <= 7; ox++)
                    if (Math.Abs(oy) < 4 && world.GetTile(TileLayer.Ground, x + ox, y + oy) is not (Tiles.SeaShallows or Tiles.SeaShelf) || world.IsWall(x + ox, y + oy) || Tiles.Of(world.GetTile(TileLayer.Object, x + ox, y + oy)).Blocks) return false;
            return world.GetTile(TileLayer.Ground, x, y) == Tiles.SeaShallows;
        }
        (int cx, int cy) = (0, 0);
        for (int ring = 0; ring < 40 && cy == 0; ring++)
            for (int y = from.Y - ring; y <= from.Y + ring && cy == 0; y++)
                for (int x = from.X - ring; x <= from.X + ring && cy == 0; x++)
                    if (Math.Max(Math.Abs(x - from.X), Math.Abs(y - from.Y)) == ring && Open(x, y)) (cx, cy) = (x, y);
        Check.That(cy != 0, "There are open shallows near the shore.");
        h.Say($"/go {cx - 3} {cy}").For(1);
        world.SetTile(TileLayer.Object, cx, cy, Tiles.SeaCragWest);
        world.SetTile(TileLayer.Object, cx + 1, cy, Tiles.SeaCragEast);
        world.SetTile(TileLayer.Object, cx + 4, cy + 1, Tiles.SeaRock);
        h.For(0.5);
        OpenSea sea = h.Playing.Scene.Sea!;
        SeaChunk chunk = sea.At(Num.FloorDiv(cx, Chunk.Size), Num.FloorDiv(cy, Chunk.Size))!;
        SeaRock crag = chunk.Rocks.Single(r => (chunk.Cx * Chunk.Size + r.TileX, chunk.Cy * Chunk.Size + r.TileY) == (cx, cy));
        int waited = 0;
        while (sea.StruckWithin(chunk, crag, h.Session.Clock + 0.2, 1 / 60.0) < 0.35f && waited++ < 60 * 14) h.For(1 / 60.0);
        Check.That(waited < 60 * 14, $"A wave strikes the crag at ({cx}, {cy}) within two comings of them.");
        using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "coast"));
        var frames = new List<PixelCanvas>();
        var whites = new List<int>();
        for (int k = 0; k < 8; k++)
        {
            PixelCanvas shot = shots.Draw(pointer: false);
            int s = h.View.S, wide = 11 * TS * s, high = 8 * TS * s, left = (int)((cx - 5) * TS * s - h.View.CamX), top = (int)((cy - 4) * TS * s - h.View.CamY);
            var crop = new PixelCanvas(wide, high);
            int white = 0;
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                {
                    Rgba c = shot.GetPixel(left + x, top + y);
                    crop.SetPixel(x, y, c);
                    // (Round the crag alone: the rock beside it has waves of its own.)
                    if (x < 8 * TS * s && c.R > 215 && c.G > 220 && c.B > 210) white++;
                }
            frames.Add(crop);
            whites.Add(white / (s * s));
            h.For(0.125);
        }
        Repo.SaveShot("coast/11-a-wave-on-a-crag.png", Pixels.Column(6, Pixels.Row(6, [.. frames.Take(4)]), Pixels.Row(6, [.. frames.Skip(4)])));
        Console.WriteLine($"    white round a crag, an eighth of a second apart: {string.Join(' ', whites)}");
        int whitest = whites.IndexOf(whites.Max());
        Check.That(whitest is > 0 and < 7 && whites.Max() > 1.6 * whites.Take(whitest).Min(), $"The wave breaks white on it, and is spent again ({string.Join(' ', whites)}).");
    }

    [GpuTest]
    public static void WhereRockStandsAtTheSea(Renderer2D renderer)
    {
        // Round the island by sixtieths of a turn, to the first shore that has no sand: out into its shallows.
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(9), art);
        h.Session.Spawning.Quiet = true;
        Plan plan = h.Session.Generation.Plan!;
        int shallows = h.Session.Rules.IndexOf("shallows"), found = 0;
        for (int k = 0; k < 240 && found < 2; k++)
        {
            double turn = k * Math.PI / 120;
            for (int far = 400; far < 1400; far++)
            {
                int x = (int)Math.Round(Math.Cos(turn) * far), y = (int)Math.Round(Math.Sin(turn) * far);
                if (plan.Map.At(x, y).Biome != shallows) continue;
                if (plan.Map.Island!.Beach(x, y) > 0) break;
                int ox = (int)Math.Round(Math.Cos(turn) * (far + 4)), oy = (int)Math.Round(Math.Sin(turn) * (far + 4));
                h.Say($"/go {ox} {oy}").For(2.5);
                using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "coast"));
                shots.Save($"07-rock-at-the-sea-{++found}", pointer: false);
                k += 40;
                break;
            }
        }
        Check.That(found == 2, $"Two shores of the island with no sand were found, a third of the way round from each other ({found}).");
    }

    [GpuTest]
    public static void CragsInTheShallowsAndBouldersOnTheStrand(Renderer2D renderer)
    {
        // Decision 0164. Round the island by sixtieths of a turn, the chunks where each line meets the shallows: the first few crags, a third of the way round from each other, each seen from the shallows
        // beside it; and the first handful of boulders on the strand.
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(9), art);
        h.Session.Spawning.Quiet = true;
        Plan plan = h.Session.Generation.Plan!;
        int shallows = h.Session.Rules.IndexOf("shallows"), crags = 0, boulders = 0;
        for (int k = 0; k < 240 && (crags < 3 || boulders < 2); k++)
        {
            double turn = k * Math.PI / 120;
            for (int far = 400; far < 1400; far++)
            {
                int x = (int)Math.Round(Math.Cos(turn) * far), y = (int)Math.Round(Math.Sin(turn) * far);
                if (plan.Map.At(x, y).Biome != shallows) continue;
                (int X, int Y)? crag = null, boulder = null;
                for (int j = -1; j <= 1; j++)
                    for (int i = -1; i <= 1; i++)
                    {
                        Chunk chunk = ChunkGen.Make(plan, Num.FloorDiv(x, Chunk.Size) + i, Num.FloorDiv(y, Chunk.Size) + j);
                        ushort[] things = chunk.Tiles(TileLayer.Object);
                        for (int at = 0; at < things.Length; at++)
                        {
                            (int tx, int ty) = (chunk.TileX + at % Chunk.Size, chunk.TileY + at / Chunk.Size);
                            if (things[at] == Tiles.SeaCragWest) crag ??= (tx, ty);
                            if (things[at] == Tiles.StrandBoulder) boulder ??= (tx, ty);
                        }
                    }
                foreach (((int X, int Y)? found, bool sea) in new[] { (crag, true), (boulder, false) })
                {
                    if (found is not var (fx, fy) || (sea ? crags >= 3 : boulders >= 2)) continue;
                    // From a few tiles off it, where feet stand with nothing in the way: the thing stands near the middle of the window.
                    (int sx, int sy) = (fx, fy + 1);
                    foreach ((int ox, int oy) in ((int, int)[])[(0, 2), (-3, -2), (1, -3), (4, 0), (-3, 1), (3, 2), (-2, 3), (1, 3)])
                    {
                        (ushort ground, ushort wall, ushort thing) = ChunkGen.Tile(plan, fx + ox, fy + oy);
                        if (wall == Tiles.None && thing == Tiles.None && !Tiles.NoFooting(ground)) (sx, sy) = (fx + ox, fy + oy);
                    }
                    h.Say($"/go {sx} {sy}").For(2.5);
                    using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "coast"));
                    shots.Save(sea ? $"09-a-crag-in-the-shallows-{++crags}" : $"10-boulders-on-the-strand-{++boulders}", pointer: false);
                }
                k += 30;
                break;
            }
        }
        Check.That(crags == 3 && boulders == 2, $"Three crags and two handfuls of boulders were found round the island ({crags} and {boulders}).");
    }

    [GpuTest]
    public static void TheSeaFromItsShoreToTheNight(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        Hands h = OnAShore(art, 2);
        WadeOut(h, 4);
        h.For(2);
        // A strip of the world, from the sand north of the player out to the south as far as the world is made: drawn by the renderer itself, with no window's dark round it.
        GameSession session = h.Session;
        (int px, int py) = TileOf(h);
        const int wide = 30 * TS, high = 56 * TS;
        using var drawn = new WorldRenderer(session.World, renderer, art);
        using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
        Scene scene = h.Playing.Scene;
        var view = new View(wide, high, 1, px * TS - wide / 2, (py - 10) * TS);
        (drawn.Waters, drawn.Sea) = (scene.Waters, scene.Sea);
        for (int k = 0; k < 2; k++)
        {
            renderer.Begin(canvas);
            drawn.Draw(view, session.Clock, CollectionsMarshal.AsSpan(scene.Movers), CollectionsMarshal.AsSpan(scene.Lights));
            renderer.End();
        }
        PixelCanvas strip = canvas.Read();
        Repo.SaveShot("coast/06-from-the-shore-to-the-night.png", Pixels.Enlarged(strip, 2));
        // Down the middle of it the water goes dark: the last rows are nearly night, the first are the shallows' pale green.
        static double Light(PixelCanvas p, int y)
        {
            double sum = 0;
            for (int x = p.Width / 4; x < 3 * p.Width / 4; x++)
            {
                Rgba c = p.GetPixel(x, y);
                sum += c.R + c.G + c.B;
            }
            return sum / (p.Width / 2) / 3;
        }
        double near = Light(strip, 12 * TS), far = Light(strip, high - 8);
        Console.WriteLine($"    the sea is {near:0} light where the player wades and {far:0} at the strip's far end");
        Check.That(near > 110 && far < 40, $"The sea goes from the shallows' pale water ({near:0}) to the dark where the world ends ({far:0}).");
    }

    // The share of two frames' pixels that differ.
    static double Differ(PixelCanvas a, PixelCanvas b)
    {
        int differ = 0;
        ReadOnlySpan<uint> p = a.Pixels, q = b.Pixels;
        for (int i = 0; i < p.Length; i++) if (p[i] != q[i]) differ++;
        return differ / (double)p.Length;
    }

}
