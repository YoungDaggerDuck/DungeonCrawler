// What there is to do in the Blushgrove (decision 0137), done: the old man and his tea, the koi, the hot spring, the bells, the evening, the flame and the lanterns, the fox of light, the old cherry; each by E or by a click on the thing itself, and nothing by
// itself. And what is given for it (decision 0138): that it comes once, is put on, and does what it says. Nothing here draws anything.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GroveStoryTests
{
    const int TS = World.TS;

    // A session in the grove alone, the player on the tile where one comes in.
    static Play Come(int seed = 1)
    {
        (World world, _) = GroveTests.Alone();
        var play = new Play(world, (37, 49), seed);
        play.Step(0.5);
        Check.That(play.Session.Blushgrove.State is { X: 0, Y: 0 }, "The session knows the place once somebody has come in.");
        return play;
    }

    static GroveState State(Play play) => play.Session.Blushgrove.State!;

    // Stands the player at a pixel of the place.
    static void StandAt(Play play, double x, double y)
    {
        play.Player.StandAt(x, y);
        play.Walk(0, 0).Step(1.0 / 30);
    }

    // Beside a tile, on the first side of it one can stand on, looking at it.
    static void Beside(Play play, (int X, int Y) tile, bool look = true)
    {
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(0, 1), (1, 0), (-1, 0), (0, -1), (1, 1), (-1, 1), (0, 2), (2, 0), (-2, 0)])
        {
            (int x, int y) = (tile.X + dx, tile.Y + dy);
            if (play.World.IsWall(x, y) || Tiles.NoFooting(play.World.GetTile(TileLayer.Ground, x, y)) || Tiles.Of(play.World.GetTile(TileLayer.Object, x, y)).Blocks) continue;
            StandAt(play, (x + 0.5) * TS, (y + 0.5) * TS);
            if (look) play.Player.LookTo(-dx, -dy);
            play.Step(1.0 / 60);
            return;
        }
        Check.That(false, $"There is somewhere to stand beside {tile}.");
    }

    static void E(Play play)
    {
        play.Session.Input.InteractPressed = true;
        play.Step(1.0 / 60);
    }

    // Presses E, and says what would have been used if it is not what was meant.
    static void E(Play play, GroveSpot meant, string why)
    {
        Check.Equal(meant, play.Session.Blushgrove.Chosen.Spot, why);
        E(play);
    }

    static bool Wears(Play play, ushort item)
    {
        for (int slot = Bag.FirstGear; slot < Bag.AllSlots; slot++)
            if (!play.Player.Bag[slot].IsEmpty && play.Player.Bag[slot].Item == item) return true;
        return false;
    }

    // Out of anybody's gift: waits until what is given has been taken.
    static void Take(Play play) => Check.That(play.StepUntil(() => play.Session.Giving.Now == null, 6), "What is given has been taken after a moment.");

    // Every tile of tea that can be picked, row by row.
    static List<(int X, int Y)> Tea(Play play)
    {
        var all = new List<(int X, int Y)>();
        for (int y = 0; y < BlushgrovePlan.High; y++)
            for (int x = 0; x < BlushgrovePlan.Wide; x++)
                if (play.World.GetTile(TileLayer.Object, x, y) == Tiles.GroveTea) all.Add((x, y));
        return all;
    }

    // Four leaves in the bag.
    static void PickFour(Play play)
    {
        List<(int X, int Y)> tea = Tea(play);
        for (int k = 0; k < 4; k++)
        {
            Beside(play, tea[^(k + 1)]);
            E(play, GroveSpot.Tea, "Beside the tea it is the tea that E picks.");
        }
    }

    [Test]
    public static void NothingHappensUntilSomebodyDoesSomething()
    {
        Play play = Come();
        var told = new List<GroveMoment>();
        play.Session.Blushgrove.Told += (moment, _, _, _) => told.Add(moment);
        ulong world = play.World.Hash();
        play.Step(30);
        Check.Equal("", string.Join(", ", told), "Half a minute of standing there, and nothing has begun of itself.");
        Check.Equal(world, play.World.Hash(), "No tile has changed.");
        Check.Equal(GroveSeat.Gate, State(play).Man, "The old man waits by the way in.");
    }

    [Test]
    public static void TheOldManBrewsForWhoeverBringsHimLeaves()
    {
        Play play = Come();
        var thought = new List<GroveThought>();
        play.Session.Blushgrove.Told += (moment, number, _, _) =>
        {
            if (moment == GroveMoment.Thinks) thought.Add((GroveThought)number);
        };
        (double mx, double my) = Blushgrove.ManAt(State(play));
        StandAt(play, mx - 20, my + 4);
        E(play, GroveSpot.Man, "Beside him it is he whom E greets.");
        Check.Equal("Leaf", string.Join(" ", thought), "He thinks of tea leaves.");
        Check.That(play.StepUntil(() => Blushgrove.ManWalks(State(play)), 4), "Then he goes home.");
        double before = Blushgrove.ManAt(State(play)).Y;
        play.Step(2);
        Check.That(Blushgrove.ManAt(State(play)).Y < before - 20, "Up the path.");
        Check.That(play.StepUntil(() => !Blushgrove.ManWalks(State(play)), 60) && State(play).Man == GroveSeat.Counter, "And comes to his counter.");

        List<(int X, int Y)> tea = Tea(play);
        Check.Equal(39, tea.Count, "There are seven rows of tea.");
        PickFour(play);
        (int tx, int ty) = tea[^4];
        Check.Equal(4, play.Player.Bag.CountInSlots(Items.TeaLeaves), "Four leaves picked, one of each tile.");
        Check.Equal(Tiles.GroveTeaPicked, play.World.GetTile(TileLayer.Object, tx, ty), "And the tile stands picked.");
        Check.Equal(35, Tea(play).Count, "No other is.");
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Object, tx, ty) == Tiles.GroveTea, 5.2 * 60), "New leaves come within five minutes.");

        play.Player.Health = 40;
        AtHisCounter(play);
        E(play, GroveSpot.Man, "At his counter it is he whom one gives them to.");
        Check.Equal(0, play.Player.Bag.CountInSlots(Items.TeaLeaves), "He takes the four.");
        Check.That(play.StepUntil(() => State(play).Tea == 2, 40), "And fills a cup.");
        AtHisCounter(play);
        play.Player.LookTo(1, 0);
        play.Step(1.0 / 60);
        UseThe(play, GroveSpot.Cup);
        Check.Equal(80, play.Player.Health, "The cup gives four hearts back.");
        play.Step(Blushgrove.HatAfter + 0.2);
        Check.Equal(GroveThought.Hat, thought[^1], "He has a hat in mind.");
        UseThe(play, GroveSpot.Man);
        Check.That(play.Session.Giving.Now is { Item: Items.BlossomHat }, "And gives it.");
        (double x, double y) = (play.Player.Body.X, play.Player.Body.Y);
        play.Walk(1, 0).Step(0.5).Walk(0, 0);
        Check.That(Math.Abs(play.Player.Body.X - x) < 1 && Math.Abs(play.Player.Body.Y - y) < 1, "Whoever holds up what they were given stands still.");
        Take(play);
        Check.That(Wears(play, Items.BlossomHat), "It is on their head.");
        Check.Equal(3, play.Player.Bag.Armour, "With its armour.");
        Check.Equal(2.0, play.Player.Bag.Light, "And its light.");

        // The second time he has folded something out of lantern paper while the water was hot (decision 0247).
        play.Player.Bag.Add(Items.TeaLeaves, 4);
        UseThe(play, GroveSpot.Man);
        Check.That(play.StepUntil(() => play.Session.Giving.Now is { } folded && folded.Item == Items.PaperCranes, 40), "The next time it is a string of paper cranes.");
        Take(play);
        Check.Equal(1, play.Player.Bag.CountInSlots(Items.PaperCranes), "They are in the bag.");

        // And from then on he gives his tea to take along.
        play.Player.Bag.Add(Items.TeaLeaves, 4);
        UseThe(play, GroveSpot.Man);
        Check.That(play.StepUntil(() => play.Session.Giving.Now is { Item: Items.TeaFlask }, 40), "After that it is a flask of tea.");
        Take(play);
        Check.Equal(1, play.Player.Bag.CountInSlots(Items.TeaFlask), "It is in the bag.");
        play.Player.Health = 30;
        play.Hold(Items.TeaFlask).AimAt(2, 2).Step(0.1);
        play.Use().Step(0.1);
        Check.Equal(70, play.Player.Health, "Drunk anywhere, it gives four hearts back.");
        play.Step(2);
        Check.Equal(70, play.Player.Health, "Once a press.");
        Check.Equal(0, play.Player.Bag.CountInSlots(Items.TeaFlask), "And it is empty.");
        play.Use(false);
    }

    // On the guests' side of his counter, by where the cup stands.
    static void AtHisCounter(Play play) => StandAt(play, BlushgrovePlan.Cup.X + 4, BlushgrovePlan.Cup.Y + 22);

    // Uses one of the things in reach, whichever of them is nearest: a click on it.
    static void UseThe(Play play, GroveSpot spot)
    {
        Blushgrove grove = play.Session.Blushgrove;
        for (double dy = -46; dy <= 46; dy += 2)
            for (double dx = -46; dx <= 46; dx += 2)
                if (grove.Pointed(play.Player.Body.X + dx, play.Player.Body.Y + dy) is { } use && use.Spot == spot)
                {
                    (play.Session.Input.AimX, play.Session.Input.AimY) = (play.Player.Body.X + dx, play.Player.Body.Y + dy);
                    play.Use().Step(1.0 / 60);
                    play.Use(false).Step(0.5);
                    return;
                }
        Check.That(false, $"There is a {spot} to click on from ({play.Player.Body.X:0}, {play.Player.Body.Y:0}).");
    }

    [Test]
    public static void TheKoiComeForCrumbsAndBringAPearlOnce()
    {
        Play play = Come();
        Beside(play, BlushgrovePlan.Crock);
        E(play, GroveSpot.Crock, "Beside the crock on the bridge it is the crock.");
        Check.That(State(play).CrumbsFor >= 0, "Crumbs are on the water.");
        Check.That(play.StepUntil(() => play.Session.Giving.Now is { Item: Items.KoiPearl }, 5), "A koi leaps, and has a pearl.");
        Take(play);
        Check.That(Wears(play, Items.KoiPearl), "It is worn as a trinket.");
        Check.That(play.StepUntil(() => State(play).CrumbsFor < 0, 10), "The crumbs are eaten.");
        E(play);
        play.Step(5);
        Check.That(play.Session.Giving.Now == null, "The next time they only come and eat.");

        // It draws what lies about from four tiles off.
        Drop near = play.Session.Drops.Spawn(Items.Stone, 1, play.Player.Body.X, play.Player.Body.Y + 3.6 * TS);
        near.Age = 1;
        Check.That(play.StepUntil(() => play.Player.Bag.CountInSlots(Items.Stone) == 1, 3), "A stone three and a half tiles off comes by itself.");
    }

    [Test]
    public static void HeartsComeBackInTheSpring()
    {
        Play play = Come();
        play.Player.Health = 25;
        StandAt(play, 60.5 * TS, 14.4 * TS);
        (double x, double y) = (play.Player.Body.X, play.Player.Body.Y);
        play.Player.LookTo(0, -1);
        play.Step(1.0 / 60);
        E(play, GroveSpot.Spring, "At its edge one steps into the spring.");
        Check.That(play.Session.Blushgrove.Holds, "And sits in it.");
        play.Step(1.5);
        Check.That(Math.Abs(play.Player.Body.X - BlushgrovePlan.InSpring.X) < 0.01 && Math.Abs(play.Player.Body.Y - BlushgrovePlan.InSpring.Y) < 0.01, "In the middle of the warm water.");
        Check.That(play.StepUntil(() => play.Player.Health >= play.Player.MaxHealth, 5), "All hearts come back, two a second.");
        play.Walk(0, 1).Step(2).Walk(0, 0);
        Check.That(!play.Session.Blushgrove.Holds && play.Player.Body.Y >= y - 1 && Math.Abs(play.Player.Body.X - x) < 8, "Whoever means to go gets out where they stepped in.");
        Check.That(!Tiles.NoFooting(play.World.GetTile(TileLayer.Ground, Num.FloorToInt(play.Player.Body.X / TS), Num.FloorToInt(play.Player.Body.Y / TS))), "On dry land.");
    }

    [Test]
    public static void TheBellsOpenForTheirOwnTune()
    {
        Play play = Come();
        void RingIt(int bell)
        {
            Beside(play, BlushgrovePlan.Bells[bell]);
            E(play, GroveSpot.Bell, "Beside a bellflower it is the bell.");
        }
        var heard = new List<GroveMoment>();
        play.Session.Blushgrove.Told += (moment, _, _, _) => heard.Add(moment);
        RingIt(Blushgrove.TheTune[0]);
        RingIt(Blushgrove.TheTune[1]);
        RingIt(Blushgrove.TheTune[3]);
        Check.That(heard.Contains(GroveMoment.TuneBreaks) && State(play).Tune == 0, "A wrong bell, and they are dark again.");
        foreach (int bell in Blushgrove.TheTune) RingIt(bell);
        Check.Equal(Blushgrove.TheTune.Length, State(play).Tune, "All five, in their order.");
        StandAt(play, 55.5 * TS, 44 * TS);
        Check.That(play.StepUntil(() => play.Session.Blushgrove.ChestIsUp(State(play)), 3), "A chest comes up.");
        Beside(play, BlushgrovePlan.Chest);
        E(play, GroveSpot.Chest, "Beside it, it is the chest.");
        Check.That(play.Session.Giving.Now is { Item: Items.BlossomRobe }, "A robe lies in it.");
        Take(play);
        Check.That(Wears(play, Items.BlossomRobe), "It is put on.");
        play.Player.Glow = 0;
        play.Step(4);
        Check.That(Math.Abs(play.Player.Glow - 4 * 2 * GlowStore.RefillPerSecond) < 0.1, $"With it Glow fills twice as fast ({play.Player.Glow:0.0}).");
        Beside(play, BlushgrovePlan.Chest);
        Check.That(play.Session.Blushgrove.Chosen.Spot != GroveSpot.Chest, "And it stays open and empty.");
    }

    [Test]
    public static void TheTuneIsForgottenAfterALongWait()
    {
        Play play = Come();
        Beside(play, BlushgrovePlan.Bells[Blushgrove.TheTune[0]]);
        E(play);
        Check.Equal(1, State(play).Tune, "One rung.");
        play.Step(Blushgrove.TuneLasts + 0.1);
        Check.Equal(0, State(play).Tune, "And forgotten.");
    }

    // A flame from his fire.
    static void Fetch(Play play)
    {
        Beside(play, BlushgrovePlan.Hearth);
        E(play, GroveSpot.Hearth, "Before the fire it is the fire.");
        Check.That(State(play).Flame, "They carry a flame.");
    }

    // Lights every stone lantern one can walk to but those left out.
    static void LightAll(Play play, params int[] but)
    {
        for (int k = 0; k < BlushgrovePlan.Lanterns.Length; k++)
        {
            if (k == Blushgrove.IsleLantern || but.Contains(k)) continue;
            Beside(play, BlushgrovePlan.Lanterns[k]);
            Check.Equal((GroveSpot.Lantern, k), (play.Session.Blushgrove.Chosen.Spot, play.Session.Blushgrove.Chosen.Index), $"Beside lantern {k} it is that lantern.");
            E(play);
            Check.That(play.Session.Blushgrove.Burns(State(play), k), $"Lantern {k} burns.");
        }
    }

    [Test]
    public static void AFlameBringsTheEveningAndLightsWhatItIsTakenTo()
    {
        Play play = Come();
        Check.That(!State(play).Evening && State(play).Dusk == 0, "It is an afternoon.");
        Fetch(play);
        Check.That(State(play).Evening, "The evening comes with the flame.");
        LightAll(play);
        Check.Equal(BlushgrovePlan.Lanterns.Length - 1, play.Session.Blushgrove.Burning(State(play)), "All but the one on the island.");
        play.Step(1);
        Check.That(State(play).Dusk > 0, "It grows dark by and by.");

        foreach (int pole in (ReadOnlySpan<int>)[0, 2])
        {
            Beside(play, BlushgrovePlan.Poles[pole]);
            E(play, GroveSpot.Pole, "Beside a pole it is the cord that hangs from it.");
            Check.Equal(Tiles.GrovePoleLit, play.World.GetTile(TileLayer.Object, BlushgrovePlan.Poles[pole + 1].X, BlushgrovePlan.Poles[pole + 1].Y), "It lights to its other end.");
        }
        StandAt(play, BlushgrovePlan.Papers[0].X, BlushgrovePlan.Papers[0].Y + 6);
        E(play, GroveSpot.Papers, "Under the crown it is the paper lanterns.");
        Check.That(State(play).Papers, "They burn.");

        // The island, with lights set out on the water.
        Beside(play, BlushgrovePlan.Crock);
        E(play, GroveSpot.Crock, "At the crock with a flame one sets out lights.");
        Check.That(State(play).Boats && State(play).CrumbsFor < 0, "They are out on the water.");
        Check.That(play.StepUntil(() => play.Session.Blushgrove.Burns(State(play), Blushgrove.IsleLantern), Blushgrove.IsleAfter + 1), "One comes to the island and lights its lantern.");

        // Something else in hand, and the flame is out.
        play.Session.Input.Slot = (play.Player.Slot + 1) % Bag.Hotbar;
        play.Step(1.0 / 60);
        Check.That(!State(play).Flame, "Whoever takes something else in hand has none any more.");
        Beside(play, BlushgrovePlan.Altar);
        Check.That(play.Session.Blushgrove.Chosen.Spot != GroveSpot.Altar, "Without one the altar is only looked at.");
        Fetch(play);
        Beside(play, BlushgrovePlan.Altar);
        E(play, GroveSpot.Altar, "With one it is lit.");
        Check.Equal(Tiles.GroveAltarLit, play.World.GetTile(TileLayer.Object, BlushgrovePlan.Altar.X, BlushgrovePlan.Altar.Y), "It burns.");
    }

    [Test]
    public static void TheFoxShowsWhatIsStillDarkAndTheOldCherryWakes()
    {
        Play play = Come();
        Fetch(play);
        const int left = 0; // the one by the path, far from the shrine
        LightAll(play, left);
        Beside(play, BlushgrovePlan.Crock);
        E(play);
        play.Step(Blushgrove.IsleAfter + 0.5);
        Beside(play, BlushgrovePlan.Altar);
        E(play);
        Check.Equal(1, State(play).Fox, "A fox of light comes out of nothing.");
        Beside(play, BlushgrovePlan.Old);
        Check.That(play.Session.Blushgrove.Chosen.Spot != GroveSpot.Tree, "The old cherry does not answer yet.");

        // They go after it wherever it goes, a little behind.
        double longest = 0;
        bool sat = false;
        for (int tick = 0; tick < 60 * 60 && !sat; tick++)
        {
            GroveState st = State(play);
            if (tick % 6 == 0) play.Player.StandAt(st.FoxX, st.FoxY);
            play.Step(1.0 / 60);
            (int fx, int fy) = (Num.FloorToInt(st.FoxX / TS), Num.FloorToInt(st.FoxY / TS));
            Check.That(!play.World.IsWall(fx, fy) && !Tiles.NoFooting(play.World.GetTile(TileLayer.Ground, fx, fy)), $"It goes on foot ({fx}, {fy}).");
            longest = Math.Max(longest, st.FoxFor);
            (int lx, int ly) = BlushgrovePlan.Lanterns[left];
            sat = st.Fox == 3 && Math.Abs(fx - lx) + Math.Abs(fy - ly) <= 1;
        }
        Check.That(sat, $"It goes to the one lantern that is dark, and sits by it (it is at {State(play).FoxX / TS:0.0}, {State(play).FoxY / TS:0.0}).");

        Beside(play, BlushgrovePlan.Lanterns[left]);
        E(play, GroveSpot.Lantern, "There is the last one.");
        Check.That(play.Session.Blushgrove.AllLit(State(play)), "All of them burn.");
        Check.That(play.StepUntil(() => play.Session.Giving.Now is { Item: Items.BlossomSandals }, 5), "The fox gives sandals.");
        Take(play);
        double quick = Pace(play);
        play.Player.Bag.Put(Bag.FirstGear + 2, ItemStack.Empty);
        double plain = Pace(play);
        Check.That(Math.Abs(quick / plain - 1.1) < 0.02, $"In them one walks a tenth faster ({plain:0.0} pixels a second, and {quick:0.0}).");
        play.Player.Bag.Put(Bag.FirstGear + 2, new ItemStack(Items.BlossomSandals, 1));

        Beside(play, BlushgrovePlan.Old, look: false);
        StandAt(play, 592, 392);
        play.Player.LookTo(0, -1);
        play.Step(1.0 / 60);
        E(play, GroveSpot.Tree, "Now the old cherry answers.");
        Check.Equal(Tiles.OldCherryAwake, play.World.GetTile(TileLayer.Object, BlushgrovePlan.Old.X, BlushgrovePlan.Old.Y), "It is awake.");
        Check.That(play.StepUntil(() => play.Session.Giving.Now is { Item: Items.CherryHeart }, Blushgrove.HeartAfter + 1), "It gives a heart.");
        Take(play);
        Check.Equal((110.0, 110.0), (play.Player.MaxHealth, play.Player.Health), "One more for good, and all of them full.");
        Check.That(play.StepUntil(() => State(play).Man == GroveSeat.Table && !Blushgrove.ManWalks(State(play)), 60), "The old man comes to the table under it.");
        Check.Equal(0, State(play).Fox, "The fox is gone.");

        // And there is nothing left to do: whoever goes to him then is given what he has kept (decision 0238). (What the others give is other tests' stories.)
        State(play).Gave |= Blushgrove.AllButTheBranch;
        (double mx, double my) = Blushgrove.ManAt(State(play));
        play.Player.StandAt(mx - 14, my + 16);
        play.Step(1.0 / 60);
        E(play, GroveSpot.Man, "He is there to be spoken to.");
        Check.That(play.Session.Giving.Now is { Item: var last } && last == Items.Petalfall, "He gives them a branch of the old tree.");
        Take(play);
        play.Step(1);
        E(play, GroveSpot.Man, "And again.");
        Check.That(play.Session.Giving.Now == null && play.Player.Bag.CountInSlots(Items.Petalfall) == 1, "There is only the one.");
    }

    // How far a second of walking takes them, on the open path.
    static double Pace(Play play)
    {
        StandAt(play, 37.5 * TS, 36.5 * TS);
        play.Walk(0, 1).Step(1);
        double y = play.Player.Body.Y;
        play.Step(1);
        double gone = play.Player.Body.Y - y;
        play.Walk(0, 0).Step(0.5);
        return gone;
    }

    [Test]
    public static void OnceItIsAwakeDaysAndEveningsComeAndGo()
    {
        Play play = Come();
        Fetch(play);
        LightAll(play);
        Beside(play, BlushgrovePlan.Crock);
        E(play);
        play.Step(Blushgrove.IsleAfter + 0.5);
        Beside(play, BlushgrovePlan.Altar);
        E(play);
        StandAt(play, 592, 392);
        play.Player.LookTo(0, -1);
        play.Step(1.0 / 60);
        E(play, GroveSpot.Tree, "The old cherry answers.");
        Take(play);
        Check.That(play.StepUntil(() => !State(play).Evening, Blushgrove.DayLasts + 30), "A day comes.");
        Check.That(play.StepUntil(() => play.Session.Blushgrove.Burning(State(play)) == 0, 60), "The lanterns go out with it.");
        play.Step(3);
        Check.That(!State(play).Papers && !State(play).Boats && play.World.GetTile(TileLayer.Object, BlushgrovePlan.Poles[0].X, BlushgrovePlan.Poles[0].Y) == Tiles.GrovePole, "And all the rest.");
        Check.That(play.StepUntil(() => State(play).Man == GroveSeat.Counter && !Blushgrove.ManWalks(State(play)), 60), "The old man is at his counter again.");

        // Sat on the cushion, the evening comes at once, and the lanterns with it, of themselves.
        StandAt(play, BlushgrovePlan.Cushion.X, BlushgrovePlan.Cushion.Y - 8);
        E(play, GroveSpot.Cushion, "At the table one sits down.");
        Check.That(play.StepUntil(() => State(play).Dusk >= 1, 12), "The day goes by while one sits.");
        Check.That(play.StepUntil(() => play.Session.Blushgrove.Burning(State(play)) == BlushgrovePlan.Lanterns.Length && State(play).Papers, 20), "And the lanterns light themselves.");
        play.Walk(1, 0).Step(1).Walk(0, 0);
        Check.That(!play.Session.Blushgrove.Holds, "One gets up by walking off.");
    }

    [Test]
    public static void TheWholeSetMendsWhoeverWearsIt()
    {
        var play = new Play(new TextMap(".....", ".....", "..@..", ".....", "....."));
        foreach ((int slot, ushort item) in (ReadOnlySpan<(int, ushort)>)[(0, Items.BlossomHat), (1, Items.BlossomRobe)]) play.Player.Bag.Put(Bag.FirstGear + slot, new ItemStack(item, 1));
        play.Player.Health = 50;
        play.Step(12);
        Check.Equal(50, play.Player.Health, "Two pieces are not a set.");
        play.Player.Bag.Put(Bag.FirstGear + 2, new ItemStack(Items.BlossomSandals, 1));
        Check.Equal("blossom", play.Player.Bag.WornSet?.Name ?? "", "Three are.");
        play.Step(10.1);
        Check.Equal(60, play.Player.Health, "A heart comes back in ten seconds.");
        play.Step(9);
        Check.Equal(60, play.Player.Health, "And not sooner.");
        play.Step(1.1);
        Check.Equal(70, play.Player.Health, "And the next.");
        Check.Equal(12, play.Player.Bag.Armour, "Twelve armour in all.");
    }

    [Test]
    public static void WhatOneWearsAlreadyStaysOnAndTheGiftGoesIntoTheBag()
    {
        var play = new Play(new TextMap(".....", ".....", "..@..", ".....", "....."));
        play.Player.Bag.Put(Bag.FirstGear, new ItemStack(Items.MossHood, 1));
        play.Session.Giving.Give(Items.BlossomHat, 20, 20);
        play.Session.Giving.Give(Items.BlossomRobe, 20, 20);
        play.Step(0.2);
        Check.That(play.Session.Giving.Now is { Item: Items.BlossomHat }, "One after the other.");
        Take(play);
        Check.That(Wears(play, Items.MossHood) && play.Player.Bag.CountInSlots(Items.BlossomHat) == 1, "The hood stays on, and the hat is in the bag.");
        Check.That(Wears(play, Items.BlossomRobe), "The robe is put on, for nothing was worn there.");
    }

    [Test]
    public static void TheIdeasAreTheOldMansNext()
    {
        Play play = Come();
        Blushgrove grove = play.Session.Blushgrove;
        GroveState st = State(play);
        Check.Equal(GroveThought.Leaf, grove.ToDo(st), "First tea leaves.");
        st.Gave |= Blushgrove.Hat;
        Check.Equal(GroveThought.Koi, grove.ToDo(st), "Then the koi.");
        st.Gave |= Blushgrove.Pearl;
        Check.Equal(GroveThought.Bell, grove.ToDo(st), "Then the bells.");
        st.Gave |= Blushgrove.Robe;
        Check.Equal(GroveThought.Flame, grove.ToDo(st), "Then a flame from his fire.");
        Fetch(play);
        Check.Equal(GroveThought.Lantern, grove.ToDo(st), "And with it the lanterns.");
    }
}
