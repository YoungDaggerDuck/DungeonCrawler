// The Blushgrove played from its gate to its last evening (decisions 0137 and 0138), in the real window and with keys alone: whoever comes in meets the old man, brings him leaves, feeds the koi, rings the bells, sits in the spring, lets the day go by on the cushion, carries a flame from his fire, follows the
// fox of light, and wakes the old cherry. A film in scenes (tests/Support/Film.cs): build/shots/blushgrove/film/<scene>/. So it is also the test that all of it can be done by a player, from what the window shows them and the keys they have.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Audio;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class GroveFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void TheWholeStoryIsPlayedWithKeysAlone(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), pointer: false, ["blushgrove", "film"]) { Step = Film.Watched ? 2 : 60, Bar = 8 * 30 / 66.0 };
        film.Cut();
        Hands h = film.Hands;
        h.Say("/go blushgrove").For(1.5);
        GameSession session = h.Session;
        Blushgrove grove = session.Blushgrove;
        var plan = new Plan(1);
        Laid laid = plan.Landmarks.Everywhere().Single(l => l.Kind == plan.Structures.IndexOf("blushgrove"));
        double left = laid.X * TS, top = laid.Y * TS;
        h.Player.Health = 60;
        // The words of the command are gone from the screen before anything is filmed.
        h.PointAtScreen(1180, 90).For(14);

        void Go(double x, double y, string where)
        {
            Check.That(h.WalkTo((left + x) / TS, (top + y) / TS, 20), $"One can walk to {where} (they are at {h.Player.Body.X - left:0}, {h.Player.Body.Y - top:0}).");
        }
        void Way(string where, params (double X, double Y)[] by)
        {
            foreach ((double x, double y) in by) Go(x, y, where);
        }
        // E, at what is meant.
        void E(GroveSpot meant, string why, int index = -1)
        {
            Check.Equal(meant, grove.Chosen.Spot, why + $" (from {h.Player.Body.X - left:0}, {h.Player.Body.Y - top:0})");
            if (index >= 0) Check.Equal(index, grove.Chosen.Index, why);
            h.Tap(Keys.E);
        }
        void Look(double seconds) => h.For(seconds);
        void Given(ushort item)
        {
            Check.That(h.Until(() => session.Giving.Now is { } now && now.Item == item, 8), $"The {Items.Of(item).Name} is given.");
            Check.That(h.Until(() => session.Giving.Now == null, 5), "And taken.");
        }
        // Beside a thing on its south side if one can stand there, else on any other.
        void Beside((int X, int Y) tile, string what)
        {
            foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(0, 1), (1, 0), (-1, 0), (0, -1), (1, 1), (-1, 1), (0, 2), (2, 0), (-2, 0)])
            {
                (int x, int y) = (laid.X + tile.X + dx, laid.Y + tile.Y + dy);
                if (Body.Blocked(h.World, x, y)) continue;
                Go((tile.X + dx + 0.5) * TS, (tile.Y + dy + 0.5) * TS, what);
                h.Player.LookTo(-dx, -dy);
                h.Frame();
                return;
            }
            Check.That(false, $"There is somewhere to stand beside {what}.");
        }

        // In at the gate, and the old man.
        Go(600, 780, "before the gate");
        film.Scene("01-gate");
        Look(0.6);
        Way("the old man", (600, 740), (632, 662));
        GroveState st = grove.State!;
        Look(0.4);
        E(GroveSpot.Man, "Beside the old man it is he whom E greets.");
        Look(2.6);
        Check.That(h.Until(() => Blushgrove.ManWalks(st), 2), "He goes home.");
        Look(2.4);
        film.Cut();

        // His tea.
        Check.That(h.Until(() => !Blushgrove.ManWalks(st), 60), "He is at his counter.");
        (double X, double Y) tea = TeaPlace(h.World, laid);
        Go(tea.X - 40, tea.Y, "the tea");
        film.Scene("02-tea");
        Go(tea.X, tea.Y, "the tea");
        for (int k = 0; k < Blushgrove.LeavesForACup; k++)
        {
            E(GroveSpot.Tea, "Among the tea it is tea that E picks.");
            Look(0.55);
        }
        Look(0.6);
        film.Cut();
        Go(224, 412, "his garden");
        film.Scene("03-house");
        Go(226, 264, "his counter");
        h.Player.LookTo(0, -1);
        Look(0.3);
        E(GroveSpot.Man, "At his counter it is he.");
        Check.That(h.Until(() => st.Tea == 2, 6), "He fills a cup.");
        Look(0.7);
        E(GroveSpot.Cup, "The cup stands there.");
        Look(Blushgrove.HatAfter + 1.6);
        E(GroveSpot.Man, "And he has something for them.");
        Given(Items.BlossomHat);
        Look(1.6);
        film.Cut();

        // The koi.
        Go(920, 540, "the bridge");
        film.Scene("04-koi");
        Beside(BlushgrovePlan.Crock, "the crock on the bridge");
        Look(0.3);
        E(GroveSpot.Crock, "At the crock it is crumbs.");
        Given(Items.KoiPearl);
        Look(2.2);
        film.Cut();

        // Where the brook comes from, and the hot spring.
        h.Player.Health = 40;
        Go(816, 152, "along the brook");
        film.Scene("05-source");
        Go(812, 88, "the pool under the fall");
        h.Player.LookTo(-1, 0);
        Look(3);
        film.Cut();
        Go(968, 262, "the spring");
        film.Scene("06-spring");
        Go(968, 232, "its edge");
        E(GroveSpot.Spring, "At its edge one steps in.");
        Check.That(h.Until(() => h.Player.Health >= h.Player.MaxHealth, 9), "Hearts come back.");
        Look(1.8);
        h.Down(Keys.S);
        Check.That(h.Until(() => !grove.Holds, 4), "And out again.");
        h.Up(Keys.S);
        film.Cut();

        // The bells.
        (int bx, int by) = BlushgrovePlan.Chest;
        Go((bx + 0.5) * TS, (by + 0.5) * TS, "the ring of bells");
        film.Scene("07-bells");
        Look(0.5);
        foreach (int bell in Blushgrove.TheTune)
        {
            ToBell(bell);
            E(GroveSpot.Bell, "Beside a bellflower it is the bell.", bell);
            Look(0.25);
        }
        Go((bx + 0.5) * TS, (by + 2.5) * TS, "back from the middle");
        h.Player.LookTo(0, -1);
        Check.That(h.Until(() => grove.ChestIsUp(st), 4), "A chest comes up.");
        Look(1.4);
        Go((bx + 0.5) * TS, (by + 1.6) * TS, "the chest");
        E(GroveSpot.Chest, "Before the chest it is the chest.");
        Given(Items.BlossomRobe);
        Look(1.8);
        film.Cut();

        // A day goes by.
        Go(520, 440, "the old cherry");
        film.Scene("08-cushion");
        Go(572, 392, "the cushion");
        E(GroveSpot.Cushion, "Before the table it is the cushion.");
        Check.That(h.Until(() => st.Dusk >= 1, 12), "The day goes by.");
        Look(1);
        h.Down(Keys.S);
        Check.That(h.Until(() => !grove.Holds, 4), "They get up.");
        h.Up(Keys.S);
        film.Cut();

        // The flame.
        Go(224, 366, "the door of his house");
        film.Scene("09-flame");
        Go(BlushgrovePlan.Hearth.X * TS + 8, (BlushgrovePlan.Hearth.Y + 1.4) * TS, "his fire");
        h.Player.LookTo(0, -1);
        Look(0.2);
        E(GroveSpot.Hearth, "Before the fire it is the fire.");
        Look(0.8);
        Go(224, 400, "the garden again");
        Lantern(6);
        Look(0.4);
        Pole(0);
        Look(1.4);
        film.Cut();
        Lantern(7);
        Lantern(5);
        Go(560, 452, "the old cherry");
        film.Scene("10-lanterns");
        Go(BlushgrovePlan.Papers[0].X, BlushgrovePlan.Papers[0].Y + 8, "under its crown");
        h.Player.LookTo(0, -1);
        E(GroveSpot.Papers, "Under its crown it is the paper lanterns.");
        Look(1.2);
        Lantern(3);
        Look(0.8);
        film.Cut();

        // The lights on the water.
        Beside(BlushgrovePlan.Crock, "the crock on the bridge");
        film.Scene("11-water");
        Look(0.5);
        E(GroveSpot.Crock, "At the crock with a flame it is lights.");
        Check.That(h.Until(() => grove.Burns(st, Blushgrove.IsleLantern), Blushgrove.IsleAfter + 2), "They light the lantern on the island.");
        Look(1.8);
        film.Cut();
        foreach (int k in (ReadOnlySpan<int>)[8, 9, 10, 11, 12, 13, 14, 0, 1, 2]) Lantern(k);
        Pole(2);

        // The altar, and the fox.
        Go(424, 150, "the shrine");
        film.Scene("12-shrine");
        Go(BlushgrovePlan.Altar.X * TS + 8, (BlushgrovePlan.Altar.Y + 1.8) * TS, "its altar");
        h.Player.LookTo(0, -1);
        Look(0.2);
        E(GroveSpot.Altar, "Before the altar it is the altar.");
        Look(3.2);
        Check.That(h.Until(() => st.Fox == 3 && Dark().Any(k => Near(k)), 20), "The fox goes to a lantern that is dark.");
        int first = Dark().First(Near);
        Lantern(first);
        Look(1.6);
        film.Cut();
        // All but the last two, and the last but one is where the fox sits next.
        while (Dark().Count > 1) Lantern(Dark().OrderBy(k => k == 4 ? 1 : 0).First());
        int last = Dark()[0];
        (int lx, int ly) = BlushgrovePlan.Lanterns[last];
        for (int k = 0; k < 40 && !(st.Fox == 3 && Near(last)); k++) Beside((lx, ly), "the last lantern");
        for (int k = 0; k < 60 && !(st.Fox == 3 && Near(last)); k++) FollowFox();
        Go(lx * TS + 30, ly * TS + 44, "the last lantern");
        film.Scene("13-last");
        Lantern(last);
        Given(Items.BlossomSandals);
        Look(2.6);
        film.Cut();
        Check.That(grove.AllLit(st), "All of them burn.");

        // The old cherry.
        Go(520, 440, "the old cherry");
        film.Scene("14-tree");
        Go(592, 392, "its foot");
        h.Player.LookTo(0, -1);
        Look(0.3);
        E(GroveSpot.Tree, "Now it is the old cherry that answers.");
        Given(Items.CherryHeart);
        Look(3);
        film.Cut();
        Check.That(h.Until(() => st.Man == GroveSeat.Table && !Blushgrove.ManWalks(st), 60), "The old man comes to the table.");
        Go(520, 440, "before the table");
        film.Scene("15-party");
        Go(572, 392, "the cushion");
        E(GroveSpot.Cushion, "It is the cushion again.");
        Look(5.5);
        film.Cut();
        Check.Equal(110.0, h.Player.MaxHealth, "They have eleven hearts.");
        Check.That(session.Player.Bag.WornSet != null, "And wear all of the set.");
        Console.WriteLine($"    {film.Pictures} pictures, the grove played through in {h.Frames / 60.0 / 60:0.0} minutes of play");

        void ToBell(int bell)
        {
            (int x, int y) = BlushgrovePlan.Bells[bell];
            Beside((x, y), $"bell {bell}");
        }
        void Lantern(int k)
        {
            Beside(BlushgrovePlan.Lanterns[k], $"lantern {k}");
            E(GroveSpot.Lantern, "Beside a lantern it is that lantern.", k);
            Check.That(grove.Burns(st, k), $"Lantern {k} burns.");
        }
        void Pole(int k)
        {
            Beside(BlushgrovePlan.Poles[k], $"pole {k}");
            E(GroveSpot.Pole, "Beside a pole it is its cord.", k);
        }
        List<int> Dark() => [.. Enumerable.Range(0, BlushgrovePlan.Lanterns.Length).Where(k => !grove.Burns(st, k))];
        bool Near(int k) => Math.Abs(st.FoxX / TS - 0.5 - BlushgrovePlan.Lanterns[k].X) + Math.Abs(st.FoxY / TS - 0.5 - BlushgrovePlan.Lanterns[k].Y) <= 1.5;
        void FollowFox()
        {
            for (int k = 0; k < 30; k++) h.WalkTowards((left + st.FoxX) / TS + 1.5, (top + st.FoxY) / TS);
            h.LetGo();
        }
    }

    // The petals on the wind, and the shade of the old cherry, which holds still (the owner, 24 December 2026): a walk round it by day, up through the gates and along the pond, and under it of an evening. build/shots/blushgrove/petals/<scene>/.
    [GpuTest]
    public static void PetalsOnTheWind(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), pointer: false, ["blushgrove", "petals"]) { Step = Film.Watched ? 2 : 60, Bar = 8 * 30 / 66.0 };
        film.Cut();
        Hands h = film.Hands;
        h.Say("/go blushgrove").For(1.5);
        GameSession session = h.Session;
        h.PointAtScreen(1180, 90);
        Check.That(h.WalkTo(h.Player.Body.X / TS, h.Player.Body.Y / TS - 3, 10), "One walks in.");
        GroveState st = session.Blushgrove.State!;
        double left = st.X * TS, top = st.Y * TS;
        void Go(double x, double y) => Check.That(h.WalkTo((left + x) / TS, (top + y) / TS, 20), $"One can walk to {x:0}, {y:0}.");
        h.For(12);

        Go(470, 456);
        film.Scene("1-round-the-old-cherry");
        Go(536, 400);
        Go(540, 330);
        Go(600, 318);
        Go(664, 326);
        Go(680, 392);
        h.For(4.5);
        film.Cut();
        Go(440, 430);
        film.Scene("2-the-gates");
        Go(434, 208);
        h.For(0.6);
        film.Cut();
        Go(640, 548);
        film.Scene("3-the-pond");
        Go(744, 560);
        h.For(2.6);
        film.Cut();

        World world = session.World;
        void Set((int X, int Y) at, ushort kind) => world.SetTile(TileLayer.Object, st.X + at.X, st.Y + at.Y, kind, world.GetState(TileLayer.Object, st.X + at.X, st.Y + at.Y));
        foreach ((int X, int Y) at in BlushgrovePlan.Lanterns) Set(at, Tiles.GroveLanternLit);
        foreach ((int X, int Y) at in BlushgrovePlan.Poles) Set(at, Tiles.GrovePoleLit);
        Set(BlushgrovePlan.Altar, Tiles.GroveAltarLit);
        Set(BlushgrovePlan.Old, Tiles.OldCherryAwake);
        (st.Evening, st.Dusk, st.DayFor, st.Papers, st.Boats, st.BoatsFor, st.Told, st.WakesFor, st.Gave) = (true, 1, 0, true, true, 30, true, 20, 31);
        Go(520, 440);
        h.For(12);
        film.Scene("4-of-an-evening");
        Go(592, 460);
        h.For(5.5);
        film.Cut();
    }

    // Where one stands among the tea with four tiles of it in reach.
    static (double X, double Y) TeaPlace(World world, Laid laid)
    {
        for (int y = 1; y < BlushgrovePlan.High - 1; y++)
            for (int x = 1; x < BlushgrovePlan.Wide - 1; x++)
            {
                if (Body.Blocked(world, laid.X + x, laid.Y + y)) continue;
                int near = 0;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                        if (world.GetTile(TileLayer.Object, laid.X + x + dx, laid.Y + y + dy) == Tiles.GroveTea && Math.Sqrt(Math.Pow(dx * TS, 2) + Math.Pow(dy * TS + 3, 2)) < 22.5) near++;
                if (near >= 4) return ((x + 0.5) * TS, (y + 0.5) * TS);
            }
        Check.That(false, "There is a place among the tea with four tiles of it in reach.");
        return default;
    }
}
