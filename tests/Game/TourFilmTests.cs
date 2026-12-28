// Round the whole game with torches in the bag (decision 0190): a short walk in each of its places, one after another, in the game's own window. For whoever wants to see how the light and the walls sit everywhere, the caves, the harder rock, what lies
// under the sky and what somebody built. The pictures are in build/shots/tour/<place>/; SANDBOX_FILM=1 and tools/film.sh for one to be watched, SANDBOX_SCENES=03,07 for some of it.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TourFilmTests
{
    const int TS = World.TS;

    // Where one goes (/go), and how many torches are set down there before the walk: a place with light of its own needs none.
    static readonly (string Scene, string Go, int Torches)[] places =
    [
        ("01-start", "start", 0), ("02-mossdeep", "mossdeep", 3), ("03-cinderways", "cinderways", 3), ("04-stillfire", "stillfire", 3), ("05-rimstone-pools", "rimstone-pools", 2), ("06-slate-hollow", "slate-hollow", 3),
        ("07-deeprock-hollow", "deeprock-hollow", 3), ("08-stone-forest", "stone-forest", 2), ("09-stone-garden", "stone-garden", 2), ("10-white-marble-hall", "white-marble-hall", 1), ("11-rose-marble-hall", "rose-marble-hall", 1),
        ("12-meadow", "meadow", 0), ("13-valley", "valley", 0), ("14-grove", "grove", 0), ("15-skywell", "skywell", 0), ("16-pond", "pond", 1), ("17-silverlea", "silverlea", 0), ("18-warmwater", "warmwater", 0), ("19-strand", "strand", 0),
        ("20-grotto", "grotto", 2), ("21-barrow", "barrow", 2), ("22-warren", "warren", 2), ("23-temple", "temple", 0), ("24-blushgrove", "blushgrove", 0), ("25-amberhollow", "amberhollow", 0), ("26-starwell", "starwell", 0),
        ("27-shrine", "shrine", 0), ("28-gate", "gate", 1),
    ];

    static bool Free(World w, int x, int y) => !Body.Blocked(w, x, y) && !Tiles.NoFooting(w.GetTile(TileLayer.Ground, x, y));

    static (int X, int Y) TileOf(Hands h) => (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));

    [GpuTest]
    public static void RoundTheWholeGame(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(2);
        session.Spawning.Quiet = true;
        using var film = new Film(renderer, session, false, ["tour"]) { Step = Film.Watched ? Film.Every : 120 };
        Hands h = film.Hands;
        World w = h.World;
        film.Cut();
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, i == 0 ? new ItemStack(Items.StonePick, 1) : i == 1 ? new ItemStack(Items.Torch, 60) : ItemStack.Empty);
        h.RestPointer();
        foreach ((string scene, string go, int torches) in places)
        {
            film.Cut();
            h.LeftStick(0, 0).Say($"/go {go}").For(1.5);
            (int X, int Y) at = TileOf(h);
            // Torches by the walls about, as somebody sets them down who has been here.
            var set = new List<(int X, int Y)>();
            for (int far = 3; far < 9 && set.Count < torches; far++)
                for (int k = 0; k < 8 * far && set.Count < torches; k++)
                {
                    int side = k / (2 * far), off = k % (2 * far) - far;
                    (int x, int y) = side switch { 0 => (at.X + off, at.Y - far), 1 => (at.X + far, at.Y + off), 2 => (at.X - off, at.Y + far), _ => (at.X - far, at.Y - off) };
                    if (!w.IsWall(x, y - 1) || !session.Building.CanPlace(Tiles.Of(Tiles.Torch), x, y) || set.Any(s => Math.Abs(s.X - x) + Math.Abs(s.Y - y) < 7)) continue;
                    w.SetTile(TileLayer.Object, x, y, Tiles.Torch);
                    set.Add((x, y));
                }
            h.For(10.5);
            film.Scene(scene);
            h.For(0.5);
            // Round by a few places near, each as far off as may be, and back.
            foreach ((int dx, int dy) in new[] { (5, -2), (6, 4), (-4, 5), (-6, -1), (0, 0) })
            {
                (int X, int Y) to = Enumerable.Range(0, 81).Select(k => (X: at.X + dx + k % 9 - 4, Y: at.Y + dy + k / 9 - 4)).Where(t => Free(w, t.X, t.Y))
                    .OrderBy(t => (t.X - at.X - dx) * (t.X - at.X - dx) + (t.Y - at.Y - dy) * (t.Y - at.Y - dy)).FirstOrDefault(t => Hands.WayTo(w, TileOf(h), (x, y) => (x, y) == t, furthest: 24) != null, TileOf(h));
                if (Hands.WayTo(w, TileOf(h), (x, y) => (x, y) == to, furthest: 24) is { } way) h.Follow(way, secondsATile: 5);
            }
            h.For(0.5);
        }
        film.Cut();
        Check.That(film.Pictures > places.Length, "Every place is walked.");
    }
}
