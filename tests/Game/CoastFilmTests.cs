// The island's coast, filmed in the real window (decision 0162): somebody comes down the strand to the water's edge, watches a wave come and go, wades out, goes along in the shallows and out to where the shelf begins, and back to where they came down. In the suite
// it is thin and silent; made to be watched (SANDBOX_FILM=1, then tools/film.sh build/shots/coast/film coast.mp4) it has the game's own sound: the wash of the surf and the steps in the water.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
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
        GameSession session = NewGame.Start(1);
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
}
