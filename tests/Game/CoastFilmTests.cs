// The island's coast, filmed in the real window (decision 0162): somebody comes down the strand to the water's edge, watches a wave come and go, wades out, goes along in the shallows and out to where the shelf begins, and back to where they came down. In the suite
// it is thin and silent; made to be watched (SANDBOX_FILM=1, then tools/film.sh build/shots/coast/film coast.mp4) it has the game's own sound: the wash of the surf and the steps in the water.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class CoastFilmTests
{
    const int TS = World.TS;

    static (int X, int Y) TileOf(Hands h) => (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));

    [GpuTest]
    public static void DownTheStrandAndOutIntoTheSea(Renderer2D renderer)
    {
        // (In world 1 goblins have come ashore there.)
        GameSession session = NewGame.Start(3);
        session.Spawning.Quiet = true;
        using var film = new Film(renderer, session, false, ["coast", "film"]);
        Hands h = film.Hands;
        World world = h.World;
        film.Cut();
        // (Until the console's own lines have faded: Chat.ShownShut.)
        h.Say("/go strand").For(11.5);
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.RestPointer();

        bool Sea(int x, int y) => Tiles.IsWade[world.GetTile(TileLayer.Ground, x, y)];
        bool Sand(int x, int y) => world.GetTile(TileLayer.Ground, x, y) == Tiles.ShoreSand;
        // How many tiles of open water lie round a tile, as far as `far`: all of them, for a tile so far out.
        bool Out(int x, int y, int far)
        {
            for (int oy = -far; oy <= far; oy++)
                for (int ox = -far; ox <= far; ox++)
                    if (world.GetTile(TileLayer.Ground, x + ox, y + oy) is not (Tiles.SeaShallows or Tiles.SeaShelf)) return false;
            return Sea(x, y);
        }
        void Go(Func<int, int, bool> to, string what)
        {
            List<(int X, int Y)>? way = Hands.WayTo(world, TileOf(h), to, furthest: 140);
            Check.That(way != null && h.Follow(way), $"The player walks {what}.");
        }

        // How many tiles off the nearest water a tile lies, as far as eight: the film begins a little way up the sand.
        int Off(int x, int y)
        {
            for (int far = 1; far <= 8; far++)
                for (int o = -far; o <= far; o++)
                    if (Sea(x + o, y - far) || Sea(x + o, y + far) || Sea(x - far, y + o) || Sea(x + far, y + o)) return far;
            return 99;
        }
        Go((x, y) => Sand(x, y) && Off(x, y) is 3 or 4, "down the strand to within sight of the water");
        h.For(1);

        film.Scene("01-the-shore");
        h.For(1.2);
        Go((x, y) => Sand(x, y) && (Sea(x, y + 1) || Sea(x, y - 1) || Sea(x + 1, y) || Sea(x - 1, y)), "down the sand to the water's edge");
        (int X, int Y) edge = TileOf(h);
        h.For(7);
        Go((x, y) => Out(x, y, 2), "into the water");
        h.For(3);
        (int ax, int ay) = TileOf(h);
        Go((x, y) => Out(x, y, 2) && !Out(x, y, 4) && Math.Abs(x - ax) + Math.Abs(y - ay) >= 14, "along in the shallows");
        h.For(2);
        Go((x, y) => Sea(x, y) && (world.GetTile(TileLayer.Ground, x, y + 1) == Tiles.SeaShelf || world.GetTile(TileLayer.Ground, x, y - 1) == Tiles.SeaShelf || world.GetTile(TileLayer.Ground, x + 1, y) == Tiles.SeaShelf || world.GetTile(TileLayer.Ground, x - 1, y) == Tiles.SeaShelf), "out to where the shelf begins");
        h.For(5);
        Mover figure = h.Playing.Scene.Movers.First(m => m.Order == WorldRenderer.PlayerOrder && m.Id == 0);
        Check.That(figure.Sunk == Scene.WadesTo, "Out there they stand in the water to the shins.");
        Go((x, y) => (x, y) == edge, "back to where they came down to the water");
        h.For(1.5);
        film.Cut();
        Console.WriteLine($"    {film.Pictures} pictures of the coast");
        Check.That(film.Pictures > 20, "The film has its pictures.");
    }

    // Crags in the shallows round the island of a plan, one to each of so many bearings of the shore (in sixtieths of a turn from the east, by the south): the first that each line out from the middle comes near, with open water about it.
    static List<(int X, int Y)> CragsRound(Plan plan, params int[] bearings)
    {
        var crags = new List<(int X, int Y)>();
        int shallows = plan.Rules.IndexOf("shallows");
        foreach (int bearing in bearings)
            for (int aside = 0; aside < 12; aside++)
            {
                double turn = (bearing + aside / 2.0) * Math.PI / 30;
                int far = 400;
                while (far < 1400 && plan.Map.At((int)Math.Round(Math.Cos(turn) * far), (int)Math.Round(Math.Sin(turn) * far)).Biome != shallows) far++;
                (int x, int y) = ((int)Math.Round(Math.Cos(turn) * far), (int)Math.Round(Math.Sin(turn) * far));
                (int X, int Y)? crag = null;
                for (int j = -1; j <= 1; j++)
                    for (int i = -1; i <= 1; i++)
                    {
                        Chunk chunk = ChunkGen.Make(plan, Num.FloorDiv(x, Chunk.Size) + i, Num.FloorDiv(y, Chunk.Size) + j);
                        ushort[] things = chunk.Tiles(TileLayer.Object), walls = chunk.Tiles(TileLayer.Wall);
                        for (int at = 0; at < things.Length; at++)
                            if (things[at] == Tiles.SeaCragWest && walls.Count(w => w != Tiles.None) < 40) crag ??= (chunk.TileX + at % Chunk.Size, chunk.TileY + at / Chunk.Size);
                    }
                if (crag is not { } found) continue;
                crags.Add(found);
                break;
            }
        return crags;
    }

    [GpuTest]
    public static void AmongTheRocksInTheSurf(Renderer2D renderer)
    {
        // Decision 0167. Somebody wades about a crag on three shores of the island while the waves break on it: out beside it in the open, where they are splashed too, and in behind it, where it is calm.
        GameSession session = NewGame.Start(1);
        session.Spawning.Quiet = true;
        using var film = new Film(renderer, session, false, ["coast", "rocks"]);
        Hands h = film.Hands;
        World world = h.World;
        film.Cut();
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        Plan plan = session.Generation.Plan!;
        List<(int X, int Y)> crags = CragsRound(plan, 16, 35, 46);
        Check.Equal(3, crags.Count, "There is a crag in the shallows of each of three shores.");
        bool Wade(int x, int y) => Tiles.IsWade[world.GetTile(TileLayer.Ground, x, y)] && world.IsOpen(x, y) && !Tiles.Of(world.GetTile(TileLayer.Object, x, y)).Blocks;
        int strikes = 0;
        void Count(Hands hands) => strikes += hands.Playing.Scene.Sprayed.Rocks > 0 ? 1 : 0;
        for (int k = 0; k < crags.Count; k++)
        {
            (int cx, int cy) = crags[k];
            // A few tiles off it, where one can wade: asked of the plan, since the world there is not made yet.
            bool Free(int x, int y) => ChunkGen.Tile(plan, x, y) is var tile && Tiles.IsWade[tile.Ground] && tile.Wall == Tiles.None && !Tiles.Of(tile.Object).Blocks;
            (int ox, int oy) = ((int X, int Y)[])[(-4, 1), (5, 1), (-4, 0), (5, 0), (-3, 2), (4, 2), (0, 3), (0, -3)] is var beside ? beside.FirstOrDefault(o => Free(cx + o.X, cy + o.Y) && Free(cx + o.X, cy + o.Y + 1) && Free(cx + o.X, cy + o.Y - 1)) : default;
            film.Cut();
            // (Until the console's own lines have faded, and the place's name.)
            h.Say($"/go {cx + ox} {cy + oy}").For(11.5);
            h.RestPointer();
            film.Scene($"{k + 1:00}-a-shore");
            int seen = strikes;
            h.AfterFrame += Count;
            h.For(4.2);
            // Round to the other side of it, by water.
            List<(int X, int Y)>? way = Hands.WayTo(world, TileOf(h), (x, y) => Wade(x, y) && Wade(x, y - 1) && Math.Abs(y - cy) <= 2 && (ox < 0 ? x == cx + 4 : x == cx - 3), furthest: 24);
            if (way != null) h.Follow(way);
            h.For(4.6);
            h.AfterFrame -= Count;
            Check.That(strikes > seen, "Waves strike the rocks there while they are looked at.");
        }
        film.Cut();
        Console.WriteLine($"    {film.Pictures} pictures of waves on rocks");
        Check.That(film.Pictures > 20, "The film has its pictures.");
    }
}
