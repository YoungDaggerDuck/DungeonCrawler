// Round the whole game with torches in the bag (decision 0190): a short walk in each of its places, one after another, in the game's own window. For whoever wants to see how the light and the walls sit everywhere, the caves, the harder rock, what lies
// under the sky and what somebody built. The pictures are in build/shots/tour/<place>/; SANDBOX_FILM=1 and tools/film.sh for one to be watched, SANDBOX_SCENES=03,07 for some of it.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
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
        Check.That(film.Pictures > (Environment.GetEnvironmentVariable("SANDBOX_SCENES") == null ? places.Length : 0), "Every place is walked.");
    }

    // A walk through the caves near home, for the light of a torch on every kind of their rock: copper dug out of stone, a dark cavern lit one torch after another, a gallery of Mossdeep, the dark rock of the ash with a vein in it, basalt by the water, and the
    // rooms of a barrow. build/shots/caves/film/<scene>/.
    [GpuTest]
    public static void ThroughTheCaves(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(2);
        session.Spawning.Quiet = true;
        using var film = new Film(renderer, session, false, ["caves", "film"]) { Step = Film.Watched ? Film.Every : 60 };
        Hands h = film.Hands;
        World w = h.World;
        film.Cut();
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, i == 0 ? new ItemStack(Items.CopperPick, 1) : i == 1 ? new ItemStack(Items.Torch, 60) : ItemStack.Empty);
        h.RestPointer();

        // Set down at a tile, with torches where somebody has been before; and the scene begins.
        void At(string scene, int x, int y, params (int X, int Y)[] torches)
        {
            film.Cut();
            h.LeftStick(0, 0).Say($"/go {x} {y}").For(1);
            foreach ((int tx, int ty) in torches)
                if (session.Building.CanPlace(Tiles.Of(Tiles.Torch), tx, ty)) w.SetTile(TileLayer.Object, tx, ty, Tiles.Torch);
            h.Player.StandAt((x + 0.5) * TS, (y + 0.5) * TS);
            h.Hold(Items.CopperPick).RestPointer();
            h.For(11);
            film.Scene(scene);
            h.For(0.6);
        }
        void Go(params (int X, int Y)[] by)
        {
            foreach ((int x, int y) in by)
            {
                (int X, int Y) to = Enumerable.Range(0, 121).Select(k => (X: x + k % 11 - 5, Y: y + k / 11 - 5)).Where(t => Free(w, t.X, t.Y)).MinBy(t => (t.X - x) * (t.X - x) + (t.Y - y) * (t.Y - y));
                if (Hands.WayTo(w, TileOf(h), (wx, wy) => (wx, wy) == to) is { } way) h.Follow(way, secondsATile: 5);
            }
        }
        void Torch(int x, int y)
        {
            if (!session.Building.CanPlace(Tiles.Of(Tiles.Torch), x, y)) return;
            h.Hold(Items.Torch).PointAtTile(x, y).For(0.12).Click();
            h.Hold(Items.CopperPick).RestPointer();
            h.For(0.25);
        }
        void Dig(params (int X, int Y)[] blocks)
        {
            foreach ((int x, int y) in blocks)
            {
                h.PointAtTile(x, y).For(0.1).Button();
                Check.That(h.Until(() => !w.IsWall(x, y), 9), $"The rock at ({x}, {y}) is dug out.");
                h.Button(false);
            }
            h.RestPointer().For(0.3);
        }

        At("01-copper-near-home", -10, -1);
        Go((-20, -2));
        Torch(-22, -3);
        Go((-26, -2));
        Torch(-27, -3);
        Go((-30, -4));
        Dig((-30, -5), (-30, -6));
        Go((-30, -6));
        Dig((-31, -6));
        Go((-31, -6));
        Torch(-29, -5);
        Dig((-32, -6));
        Go((-32, -6));
        Dig((-33, -6));
        h.For(1);

        At("02-a-dark-cavern", -45, -1);
        Go((-46, 2));
        Torch(-47, 3);
        Go((-45, 6));
        Torch(-47, 6);
        Go((-42, 8));
        Torch(-40, 9);
        Go((-43, 12));
        Torch(-45, 13);
        Go((-42, 16));
        Torch(-44, 17);
        Go((-44, 14), (-42, 11));
        h.For(1);

        At("03-mossdeep", -443, 179, (-447, 177), (-439, 181), (-431, 183), (-427, 187), (-436, 186), (-428, 189));
        Go((-440, 179), (-440, 182), (-432, 184), (-426, 188), (-432, 188));
        h.For(0.8);

        At("04-the-dark-rock-of-the-ash", 1014, 166);
        Go((1011, 163));
        Torch(1012, 162);
        Go((1009, 162));
        Dig((1009, 161));
        Go((1004, 164));
        Torch(1003, 162);
        Go((1000, 163));
        Dig((998, 164));
        Torch(999, 162);
        Go((998, 163));
        Dig((997, 164));
        Go((1002, 164));
        h.For(1);

        At("05-basalt", -40, -112, (-41, -110), (-36, -112), (-46, -106));
        Go((-43, -110), (-44, -106), (-46, -104));
        h.For(0.4);
        Go((-43, -108));
        h.For(0.8);

        At("06-a-barrow", -158, -28);
        Go((-151, -28));
        Torch(-152, -29);
        Go((-147, -28));
        Torch(-148, -27);
        Go((-141, -28));
        Torch(-140, -29);
        Go((-141, -27), (-147, -29));
        h.For(1);
        film.Cut();
        Check.That(film.Pictures > 12, "The caves are walked through.");
    }

    // What grows gives way (decision 0192): through a meadow's flowers and grass, a tree felled with a pick, which leaves nothing; down a forest path; among the ferns by the warm lagoon; and over the silver meadow. build/shots/plants/film/<scene>/.
    [GpuTest]
    public static void AmongThePlants(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        session.Spawning.Quiet = true;
        using var film = new Film(renderer, session, false, ["plants", "film"]) { Step = Film.Watched ? Film.Every : 30 };
        Hands h = film.Hands;
        World w = h.World;
        film.Cut();
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, i == 0 ? new ItemStack(Items.CopperPick, 1) : ItemStack.Empty);
        void At(string scene, string go, int x, int y)
        {
            film.Cut();
            h.LeftStick(0, 0).Say($"/go {go}").For(1);
            h.Player.StandAt((x + 0.5) * TS, (y + 0.5) * TS);
            h.Hold(Items.CopperPick).RestPointer();
            h.For(11);
            film.Scene(scene);
            h.For(0.8);
        }
        void Go(params (int X, int Y)[] by)
        {
            foreach ((int x, int y) in by)
            {
                (int X, int Y) to = Enumerable.Range(0, 121).Select(k => (X: x + k % 11 - 5, Y: y + k / 11 - 5)).Where(t => Free(w, t.X, t.Y)).MinBy(t => (t.X - x) * (t.X - x) + (t.Y - y) * (t.Y - y));
                if (Hands.WayTo(w, TileOf(h), (wx, wy) => (wx, wy) == to) is { } way) h.Follow(way, secondsATile: 5);
            }
        }

        At("01-a-meadow", "meadow", 237, -97);
        Go((230, -98), (229, -98), (229, -100), (228, -100), (230, -100), (232, -102), (233, -103), (234, -103), (233, -104), (232, -104), (232, -107), (234, -107), (232, -106));
        h.For(1.2);
        Go((230, -104));
        h.PointAtTile(231, -104).For(0.2).Button();
        for (int k = 0; k < 600 && w.GetTile(TileLayer.Object, 231, -104) != Tiles.None; k++) h.Frame();
        h.For(0.2).Button(false).RestPointer().For(0.8);
        Check.That(w.GetTile(TileLayer.Object, 231, -104) == Tiles.None, "A felled tree leaves nothing where it stood.");
        Go((231, -104), (233, -104));
        h.For(1.6);

        At("02-a-forest-path", "forest", 139, -156);
        Go((149, -156), (149, -153), (150, -153), (153, -153), (157, -153), (157, -155), (153, -156));
        h.For(2);

        At("03-by-the-warm-lagoon", "warmwater", -22, -307);
        Go((-18, -307), (-14, -307), (-12, -306), (-10, -306), (-13, -305), (-14, -307), (-19, -306));
        h.For(1.6);

        At("04-the-silver-meadow", "silverlea", 167, 113);
        Go((170, 111), (172, 109), (171, 107), (166, 106), (163, 106), (160, 105), (157, 104), (155, 106));
        h.For(2);
        film.Cut();
        Check.That(film.Pictures > 12 && h.Playing.Rustling.Moving >= 0, "What grows is walked through.");
    }

    // A pick's stroke (decision 0193), all four ways: out of a small room lit by two torches, into stone, earth, mossy rock and copper. build/shots/plants/dig/.
    [GpuTest]
    public static void DiggingAllFourWays(Renderer2D renderer)
    {
        string[] map =
        [
            "############kkkkkkkkkkkk",
            "############kkkkkkkkkkkk",
            "############kkkkkkkkkkkk",
            "#########OO#kkkkkkkkkkkk",
            "##########O#kkkkkkkkkkkk",
            "#######..###kkkkkkkkkkkk",
            "######.......kkkkkkkkkkk",
            "######........eeeeeeeeee",
            "######........eeeeeeeeee",
            "#######......eeeeeeeeeee",
            "#########O#eeeeeeeeeeeee",
            "########OO#eeeeeeeeeeeee",
            "###########eeeeeeeeeeeee",
            "###########eeeeeeeeeeeee",
            "###########eeeeeeeeeeeee",
            "###########eeeeeeeeeeeee",
        ];
        World world = new TextMap([.. map.Select(row => row.Replace('.', ',').Replace('O', '#'))]).ToWorld();
        for (int y = 0; y < map.Length; y++)
            for (int x = 0; x < map[y].Length; x++)
            {
                if (map[y][x] == 'O') world.SetTile(TileLayer.Wall, x, y, Tiles.StoneCopper);
                if (map[y][x] == '.') world.SetTile(TileLayer.Ground, x, y, x > 9 ? Tiles.EarthGround : Tiles.StoneGround);
            }
        world.SetTile(TileLayer.Object, 8, 6, Tiles.Torch);
        world.SetTile(TileLayer.Object, 12, 9, Tiles.Torch);
        world.SetTile(TileLayer.Object, 6, 8, Tiles.Torch);
        var play = new Play(world, (9, 8));
        using var film = new Film(renderer, play.Session, false, ["plants", "dig"]) { Step = Film.Watched ? Film.Every : 30 };
        Hands h = film.Hands;
        h.Session.Spawning.Quiet = true;
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, i == 0 ? new ItemStack(Items.CopperPick, 1) : ItemStack.Empty);
        h.Hold(Items.CopperPick).RestPointer();
        film.Cut();
        h.For(8);
        film.Scene("01-all-four-ways");
        h.For(0.6);
        int dug = 0;
        void Dig(int x, int y)
        {
            h.PointAtTile(x, y).For(0.25).Button();
            for (int k = 0; k < 400 && h.World.IsWall(x, y); k++) h.Frame();
            if (!h.World.IsWall(x, y)) dug++;
            h.For(0.2).Button(false).For(0.35);
        }
        void Go(int x, int y) => h.Follow(Hands.WayTo(h.World, TileOf(h), (wx, wy) => (wx, wy) == (x, y))!, secondsATile: 5);
        Dig(9, 10);
        Go(9, 9);
        Dig(9, 11);
        Go(9, 7);
        Go(13, 7);
        Dig(14, 7);
        Dig(15, 7);
        Go(14, 7);
        Go(11, 6);
        Dig(11, 5);
        Go(7, 7);
        h.For(0.2);
        Dig(5, 7);
        Go(6, 7);
        Dig(4, 7);
        h.RestPointer().For(1.2);
        film.Cut();
        Check.That(dug == 7, $"The pick breaks what it is swung at, whichever way ({dug} of 7).");
    }
}
