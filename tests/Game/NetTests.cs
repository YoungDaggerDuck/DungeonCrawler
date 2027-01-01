// Insects and small animals, the net, glass and Linnea's book (decision 0270): what each does when somebody comes near, that a net catches it and hurts nobody, that it can be let go again and lives under a dome, that it has a purse of its own among what comes of itself, and that what has been caught is kept.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class NetTests
{
    const int TS = World.TS;

    // A broad room with grass under the sky, a strip of water in it, and somebody at its west side.
    static Play Grass(int luck = 1)
    {
        string wall = new('#', 44), row = "#" + new string('^', 42) + "#";
        var rows = new List<string> { wall };
        for (int k = 0; k < 28; k++) rows.Add(k == 14 ? "#^^^@" + row[5..] : row);
        rows.Add(wall);
        return new Play(new TextMap([.. rows]), luck);
    }

    static Play Cave(int luck = 1)
    {
        string wall = new('#', 44), row = "#" + new string('.', 42) + "#";
        var rows = new List<string> { wall };
        for (int k = 0; k < 28; k++) rows.Add(k == 14 ? "#...@" + row[5..] : row);
        rows.Add(wall);
        return new Play(new TextMap([.. rows]), luck);
    }

    static ushort Item(string name) => Items.Named(name)!.Id;
    static double Far(Mob mob, Player player) => Math.Sqrt((mob.Body.X - player.Body.X) * (mob.Body.X - player.Body.X) + (mob.Body.Y - player.Body.Y) * (mob.Body.Y - player.Body.Y)) / TS;

    [Test]
    public static void EveryPageIsACreatureAndAThingInTheBag()
    {
        Check.Equal(54, Netted.Count, "The book has fifty-four pages.");
        foreach (NettedKind kind in Netted.All)
        {
            CreatureKind creature = Creatures.Named(kind.Creature) ?? throw new InvalidOperationException(kind.Creature);
            Check.That(creature.Critter, $"The {kind.Creature} fights with nobody.");
            ItemKind item = Items.Named("caught-" + kind.Creature)!;
            Check.Equal(kind.Creature, item.Frees, $"The {kind.Creature} in the bag is one that can be let go.");
            Check.Equal(Netted.PageOf(kind.Creature), Netted.PageOf(item.Id), $"The {kind.Creature} is on one page.");
        }
        foreach (CreatureKind creature in Creatures.All)
            if (creature.Small) Check.That(Creatures.PageOf(creature.Id) >= 0, $"The {creature.Name} has a page.");
    }

    [Test]
    public static void ANetCatchesThemAndHurtsNobody()
    {
        foreach (string net in new[] { "net", "silk-net" })
        {
            Play play = Grass().Give(Item(net)).Hold(Item(net)).Stand(10.5, 14.5);
            Mob flies = play.Spawn(Creatures.ButterflyBlue, 11.9, 14.3), sits = play.Spawn(Creatures.Ladybird, 10.7, 13.2), goblin = play.Spawn(Creatures.Goblin, 12.0, 14.9);
            double had = goblin.Health;
            play.AimAt(12, 14.2).Use();
            play.Ticks(40);
            play.Use(false);
            Check.Equal((1, 1), (play.Player.Bag.CountInSlots(Item("caught-butterfly-blue")), play.Player.Bag.CountInSlots(Item("caught-ladybird"))), $"Both are in the bag with a {net}.");
            Check.That(!play.Session.Mobs.All.Contains(flies) && !play.Session.Mobs.All.Contains(sits), "And nowhere else.");
            Check.Equal(had, goblin.Health, "A net hurts nobody.");
            Check.Equal((2, 1), (play.Session.Nets.Kinds, play.Session.Nets.Caught(Netted.PageOf("ladybird"))), "What was caught is known.");
            Check.That(play.Session.Nets.New() >= 0 && !play.Session.Nets.Drawn(Netted.PageOf("ladybird")), "Linnea has not seen it yet.");
        }
    }

    [Test]
    public static void ABladeIsTheEndOfOneAndLeavesNothing()
    {
        Play play = Grass().Give(Items.StoneSword).Hold(Items.StoneSword).Stand(10.5, 14.5);
        Mob one = play.Spawn(Creatures.Butterfly, 11.9, 14.3), fawn = play.Spawn(Creatures.Fawn, 11.8, 15.0);
        play.AimAt(12, 14.4).Use();
        play.Ticks(40);
        play.Use(false);
        Check.That(!one.Alive, "A butterfly is gone at a stroke.");
        Check.That(fawn.Alive, "A fawn is not one of those.");
        Check.Equal(0, play.Player.Bag.CountInSlots(Item("caught-butterfly")) + play.Session.Drops.All.Count, "It leaves nothing.");
    }

    [Test]
    public static void ACoalWithWingsSetsFireToWhereItWasStruck()
    {
        Play play = Cave().Give(Items.StoneSword).Hold(Items.StoneSword).Stand(10.5, 14.5);
        play.Spawn(Creatures.Emberfly, 11.9, 14.3);
        play.AimAt(12, 14.4).Use();
        play.Ticks(30);
        Check.That(play.Session.Fires.All.Count > 0, "It burns where it was.");
    }

    [Test]
    public static void OneIsLetGoAgain()
    {
        Play play = Grass().Give(Item("caught-grasshopper"), 2).Hold(Item("caught-grasshopper")).Stand(10.5, 14.5);
        play.AimAt(12, 14.5).Use();
        play.Ticks(30);
        play.Use(false);
        Check.Equal(1, play.Player.Bag.CountInSlots(Item("caught-grasshopper")), "One press lets one go.");
        Check.Equal(1, play.Session.Mobs.All.Count(m => m.Kind.Id == Creatures.Grasshopper), "And there it is.");
        Check.That(play.Session.Mobs.All.All(m => m.Roaming), "It goes its way like any that came of itself.");
        // Not into rock.
        play.World.SetTile(TileLayer.Wall, 12, 14, Tiles.StoneWall);
        play.Ticks(30);
        play.AimAt(12.5, 14.5).Use();
        play.Ticks(10);
        Check.Equal(1, play.Player.Bag.CountInSlots(Item("caught-grasshopper")), "Nobody is put into a wall.");
    }

    [Test]
    public static void OneLivesUnderGlass()
    {
        Play play = Cave().Give(Item("glass-dome"), 2).Give(Item("caught-firefly"), 1).Give(Item("caught-newt"), 1).Stand(10.5, 14.5);
        play.Hold(Item("glass-dome")).AimAt(12.5, 14.5).Use();
        play.Ticks(30);
        play.Use(false).Ticks(2);
        Check.Equal(Tiles.GlassDome, play.World.GetTile(TileLayer.Object, 12, 14), "The dome stands.");
        play.Hold(Item("caught-firefly")).AimAt(12.5, 14.5).Use();
        play.Ticks(4);
        play.Use(false).Ticks(20);
        Check.Equal((Tiles.GlassDomeLit, Netted.PageOf("firefly")), (play.World.GetTile(TileLayer.Object, 12, 14), Nets.In(play.World.GetState(TileLayer.Object, 12, 14))), "A firefly under it gives light.");
        Check.Equal(0, play.Player.Bag.CountInSlots(Item("caught-firefly")), "It is out of the bag.");
        play.Hold(Item("caught-newt")).AimAt(12.5, 14.5).Use();
        play.Ticks(4);
        play.Use(false).Ticks(20);
        Check.Equal((Tiles.GlassDome, Netted.PageOf("newt")), (play.World.GetTile(TileLayer.Object, 12, 14), Nets.In(play.World.GetState(TileLayer.Object, 12, 14))), "A newt takes its place, and it is dark again.");
        Check.Equal((1, 0), (play.Player.Bag.CountInSlots(Item("caught-firefly")), play.Player.Bag.CountInSlots(Item("caught-newt"))), "The firefly is back.");
        // Taken up with a pick, both are had.
        play.Give(Items.StonePick).Hold(Items.StonePick).AimAt(12.5, 14.5).Use();
        play.StepUntil(() => play.World.GetTile(TileLayer.Object, 12, 14) == Tiles.None, 4);
        play.Use(false).Stand(12.5, 14.5).Ticks(90);
        Check.Equal((2, 1), (play.Player.Bag.CountInSlots(Item("glass-dome")), play.Player.Bag.CountInSlots(Item("caught-newt"))), "The dome and who lived in it are both had.");
    }

    [Test]
    public static void EachMindsSomebodyInItsOwnWay()
    {
        // "Sits in the grass until you are near, then leaps three tiles", and gets its breath back.
        Play play = Grass().Stand(10.5, 14.5);
        Mob hopper = play.Spawn(Creatures.Grasshopper, 12.2, 14.5);
        double was = hopper.Body.X;
        play.StepUntil(() => hopper.Fleeing, 1);
        Check.That(play.StepUntil(() => !hopper.Fleeing, 1.2), "A leap is over soon.");
        Check.That(hopper.Body.X - was is > 1.8 * TS and < 4 * TS, $"It is two or three tiles off ({(hopper.Body.X - was) / TS:0.0}).");
        play.Stand(hopper.Body.X / TS - 1, hopper.Body.Y / TS).Ticks(10);
        Check.That(!hopper.Fleeing, "It does not leap again at once: that is when to net it.");

        // "Come near and it is a ball."
        play = Grass().Stand(10.5, 14.5);
        Mob hog = play.Spawn(Creatures.Hedgehog, 11.6, 14.5);
        play.Ticks(3);
        was = hog.Body.X;
        play.Ticks(90);
        Check.That(hog.Held > 0 && hog.Body.X == was, "A hedgehog beside somebody is a ball, and goes nowhere.");
        play.Stand(20, 14.5).Ticks(70);
        Check.That(hog.Held <= 0, "Left alone it is none any more.");

        // "Touch it and it is a ball, and rolls away."
        play = Cave().Stand(10.5, 14.5);
        Mob roller = play.Spawn(Creatures.Roller, 11.5, 14.5);
        play.Ticks(80);
        Check.That(Far(roller, play.Player) > 3, $"A roller is off ({Far(roller, play.Player):0.0} tiles).");
    }

    [Test]
    public static void WithALookingGlassTheyLetOneComeNearer()
    {
        int Leaps(bool worn)
        {
            int leapt = 0;
            for (int luck = 1; luck <= 12; luck++)
            {
                Play play = Grass(luck).Stand(10.5, 14.5);
                if (worn) play.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.LookingGlass, 1));
                Mob hopper = play.Spawn(Creatures.Grasshopper, 12.2, 14.5);
                play.Ticks(12);
                if (hopper.Fleeing) leapt++;
            }
            return leapt;
        }
        Check.Equal((12, 0), (Leaps(false), Leaps(true)), "1.7 tiles off a grasshopper leaps, and does not with a looking glass worn.");
    }

    [Test]
    public static void AMothComesToATorch()
    {
        Play play = Cave().Stand(5.5, 25.5);
        play.World.SetTile(TileLayer.Object, 30, 8, Tiles.Torch);
        Mob moth = play.Spawn(Creatures.LampMoth, 8.5, 22.5);
        Check.That(play.StepUntil(() => Math.Abs(moth.Body.X / TS - 30.5) + Math.Abs(moth.Body.Y / TS - 8.5) < 2.5, 30), "It finds a torch twenty-six tiles off.");
        double most = 0;
        for (int k = 0; k < 600; k++)
        {
            play.Ticks(1);
            most = Math.Max(most, Math.Sqrt((moth.Body.X / TS - 30.5) * (moth.Body.X / TS - 30.5) + (moth.Body.Y / TS - 8.5) * (moth.Body.Y / TS - 8.5)));
        }
        Check.That(most < 4.5, $"And stays about it ({most:0.0} tiles at the most).");

        // One behind rock is nothing to it: it is somewhere in its own half all the while, and not at the rock.
        play = Cave(4).Stand(5.5, 25.5);
        for (int y = 1; y <= 28; y++) play.World.SetTile(TileLayer.Wall, 22, y, Tiles.StoneWall);
        play.World.SetTile(TileLayer.Object, 30, 14, Tiles.Torch);
        moth = play.Spawn(Creatures.LampMoth, 12.5, 14.5);
        int near = 0;
        (double least, double farthest) = (99, 0);
        for (int k = 0; k < 3600; k++)
        {
            play.Ticks(1);
            if (moth.Body.X / TS > 20.5) near++;
            (least, farthest) = (Math.Min(least, moth.Body.Y / TS), Math.Max(farthest, moth.Body.Y / TS));
        }
        Check.That(near < 1500 && farthest - least > 5, $"With rock before the light it looks about for another ({near / 60} s of 60 at the rock, {farthest - least:0} tiles up and down).");
    }

    [Test]
    public static void AButterflyGoesFromFlowerToFlower()
    {
        Play play = Grass().Stand(2.5, 2.5);
        (int X, int Y)[] flowers = [(15, 10), (19, 12), (16, 16), (21, 17), (24, 12), (12, 14)];
        foreach ((int x, int y) in flowers) play.World.SetTile(TileLayer.Object, x, y, Tiles.Flowers);
        Mob one = play.Spawn(Creatures.Butterfly, 17.5, 13.5);
        var on = new HashSet<(int, int)>();
        int sat = 0;
        for (int k = 0; k < 90 * 60; k++)
        {
            play.Ticks(1);
            if (one.Rest <= 0) continue;
            sat++;
            (int, int) at = ((int)(one.Body.X / TS), (int)(one.Body.Y / TS));
            if (flowers.Contains(at)) on.Add(at);
        }
        Check.That(on.Count >= 3, $"In a minute and a half it has sat on three flowers and more ({on.Count}).");
        Check.That(sat is > 20 * 60 and < 80 * 60, $"It sits, and it flies ({sat / 60} s of 90).");
    }

    [Test]
    public static void DucklingsGoBehindTheirMotherAndAllComeForFood()
    {
        Play play = Grass().Stand(4.5, 14.5);
        for (int y = 6; y <= 24; y++)
            for (int x = 12; x <= 34; x++) play.World.SetTile(TileLayer.Ground, x, y, Tiles.PoolWater);
        Mob mother = play.Spawn(Creatures.Duck, 24.5, 14.5);
        Mob[] row = [play.Spawn(Creatures.Duckling, 27.5, 15.5), play.Spawn(Creatures.Duckling, 28.5, 16.5), play.Spawn(Creatures.Duckling, 29.5, 15.5)];
        double apart = 0;
        for (int k = 0; k < 60 * 60; k++)
        {
            play.Ticks(1);
            foreach (Mob one in row.Append(mother)) Check.Equal(Tiles.PoolWater, play.World.GetTile(TileLayer.Ground, (int)(one.Body.X / TS), (int)(one.Body.Y / TS)), "They stay on the water.");
            if (k > 20 * 60) apart += Math.Sqrt((row[^1].Body.X - mother.Body.X) * (row[^1].Body.X - mother.Body.X) + (row[^1].Body.Y - mother.Body.Y) * (row[^1].Body.Y - mother.Body.Y)) / TS / (40 * 60);
        }
        Check.That(apart < 5, $"The last of them is never far behind ({apart:0.0} tiles on the mean).");
        // Whoever holds something to eat has them at the bank.
        (mother.Body.X, mother.Body.Y) = (15.5 * TS, 14.5 * TS);
        play.Give(Items.Named("cheese")!.Id).Hold(Items.Named("cheese")!.Id).Stand(10.5, 14.5);
        Check.That(play.StepUntil(() => Far(mother, play.Player) < 2.6, 12), "The mother comes to the bank for cheese.");
    }

    [Test]
    public static void TheyHaveAPurseOfTheirOwn()
    {
        // In the hollows of a world, with nothing tried but what comes of itself: small ones come, never more than their purse, and mice only where a chest stands.
        Play play = Cave(3).Spawning().Stand(4.5, 14.5);
        foreach (SpawnLine line in play.Session.SpawnRules.All)
            Check.Equal(Creatures.Of(line.Creature).Small, line.Small, $"The line of the {Creatures.Of(line.Creature).Name} is in the right round.");
        var hands = new Hands(NewGame.Start(1));
        hands.Say("/time pass 2m");
        hands.Say("/go mossdeep");
        int most = 0, came = 0;
        var kinds = new HashSet<string>();
        for (int k = 0; k < 90 * 60; k++)
        {
            hands.Frame();
            hands.Player.Health = hands.Player.MaxHealth;
            int now = 0;
            foreach (Mob mob in hands.Session.Mobs.All)
                if (mob.Kind.Small) { now++; if (kinds.Add(mob.Kind.Name)) came++; }
            most = Math.Max(most, now);
        }
        Console.WriteLine($"  small ones in the moss in a minute and a half: {most} at once at the most; {string.Join(", ", kinds)}");
        Check.That(most is > 3 and <= Spawning.MostSmall, $"Some come, and no more than their purse holds ({most}).");
        Check.That(came >= 3, $"Of several kinds ({came}).");
    }

    static void Go(GameSession s, string where)
    {
        s.Orders.Add(Order.Command(where));
        s.Step();
        while (s.Generation.Waiting > 0) s.Step();
    }

    [Test]
    public static void EachOfTheirLinesBringsThem()
    {
        // The game's own lines of the small round, with no wait and each as likely as the next of its land or place, in a world of the game: every kind comes somewhere, over the ground its line names or near enough to it.
        SpawnRule[] lines = [.. Spawns.All.Where(r => Creatures.Named(r.Creature)!.Small)];
        int After(int k) => lines.Skip(k).Count(l => l.Biome == lines[k].Biome && l.Structure == lines[k].Structure);
        GameSession s = NewGame.Start(1, tables: WorldTables.Game with { Spawns = [.. lines.Select((r, k) => r with { OneIn = After(k), After = 0 })] });
        Plan plan = s.Generation.Plan!;
        var came = new Dictionary<string, string>();
        void Look(string where)
        {
            foreach (Mob mob in s.Mobs.All.ToList()) s.Mobs.LetGo(mob); // (or the purse is full of those of before)
            for (int t = 0; t < 20 * 60; t++)
            {
                s.Player.Health = s.Player.MaxHealth;
                int next = s.Mobs.NextId;
                s.Step();
                foreach (Mob mob in s.Mobs.All)
                    if (mob.Id >= next && mob.Kind.Small) came.TryAdd(mob.Kind.Name, where);
            }
        }
        foreach (string land in new[] { "mossdeep", "cinderways", "strand", "start" })
        {
            Go(s, $"/go {land}");
            for (int k = 0; k < (land == "strand" ? 5 : 2); k++) Look(land);
        }
        foreach (string place in new[] { "meadow", "forest", "grove", "blushgrove", "silverlea", "pond", "skywell", "barrow", "slate-hollow", "deeprock-hollow" })
        {
            Go(s, $"/go {place}");
            (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
            // (From its middle, where it is a structure: a path through a wood is long.)
            if (plan.Structures.IndexOf(place) is >= 0 and var kind && plan.PlacedIn(px - 80, py - 80, px + 80, py + 80).Where(l => l.Kind == kind).MinBy(l => Math.Abs(l.X + l.Width / 2 - px) + Math.Abs(l.Y + l.Height / 2 - py)) is { } laid)
                (px, py) = (laid.X + laid.Width / 2, laid.Y + laid.Height / 2);
            // They come thirty tiles and more from the player: so from every side of it.
            foreach ((int dx, int dy) in new[] { (34, 0), (-34, 0), (0, 34), (0, -34), (25, 25), (-25, 25), (25, -25), (-25, -25) })
            {
                Go(s, $"/go {px + dx} {py + dy}");
                Look(place);
            }
        }
        // The far lands, and the isles.
        foreach (string land in new[] { "whitefell", "reedmere", "underglow", "isle-of-fire", "isle-of-ruins", "palm-isle", "quiet-isle" })
        {
            Go(s, $"/go {land}");
            (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
            foreach ((int dx, int dy) in new[] { (0, 0), (30, 10), (-30, 20), (10, -40) })
            {
                Go(s, $"/go {px + dx} {py + dy}");
                Look(land);
            }
        }
        string[] kinds = [.. lines.SelectMany(l => new[] { l.Creature, l.With, l.Last }).Where(n => n.Length > 0).Distinct()];
        string[] never = [.. kinds.Where(k => !came.ContainsKey(k) && k != "mouse")];
        Console.WriteLine("  " + string.Join(", ", came.Select(c => $"{c.Key} ({c.Value})")));
        Check.That(never.Length == 0, $"Every one of them comes somewhere; not seen: {string.Join(", ", never)}.");
    }

    [Test]
    public static void AMouseLivesByAChest()
    {
        var mice = new SpawnRule[] { Spawns.All.First(r => r.Creature == "mouse") with { After = 0 } };
        foreach (bool chest in new[] { false, true })
        {
            string wall = new('#', 90), row = "#" + new string('.', 88) + "#";
            var rows = new List<string> { wall };
            for (int k = 0; k < 40; k++) rows.Add(k == 20 ? "#...@" + row[5..] : row);
            rows.Add(wall);
            Play play = new Play(new TextMap([.. rows]), 2, WorldTables.Game with { Spawns = mice }).Spawning().Stand(20.5, 20.5);
            if (chest) play.World.SetTile(TileLayer.Object, 56, 20, Tiles.OakChest);
            bool came = play.StepUntil(() => play.Session.Mobs.All.Any(m => m.Kind.Id == Creatures.Mouse), 120);
            Check.Equal(chest, came, chest ? "Where a chest stands there is a mouse before long." : "Where there is none, there is no mouse.");
            if (!came) continue;
            Mob mouse = play.Session.Mobs.All.First(m => m.Kind.Id == Creatures.Mouse);
            Check.That(Math.Abs(mouse.Body.X / TS - 56.5) < Spawning.LivesBy + 2 && Math.Abs(mouse.Body.Y / TS - 20.5) < Spawning.LivesBy + 2, "And it is near it.");
        }
    }

    [Test]
    public static void LinneaDrawsEachOnceAndHerBookGivesSomethingNowAndThen()
    {
        // With her at a table: one after another is shown, each page is paid for once, and the sixth and the fourteenth bring something.
        var h = new Hands(NewGame.Start(1));
        TavernState st = TavernViewTests.Come(h);
        GameSession s = h.Session;
        s.Spawning.Quiet = true;
        Tavern tavern = s.Tavern;
        TavernViewTests.Turn(s, 16.2);
        st.People.Clear();
        h.For(20);
        Check.That(h.Until(() => tavern.Find(Folk.Linnea) is { There: true }, 120), "Linnea is at the tavern in the afternoon.");
        for (int k = 0; k < Bag.Slots; k++) h.Player.Bag.Put(k, ItemStack.Empty);
        foreach (string who in new[] { "butterfly", "ladybird", "grasshopper", "mouse", "newt", "firefly" }) s.Nets.Catches(h.Player, s.Mobs.Spawn(Creatures.Named(who)!.Id, h.Player.Body.X, h.Player.Body.Y));
        Check.Equal(0, h.Player.Bag.CountInSlots(Items.GlassDome), "No dome yet.");
        Guest her = tavern.Find(Folk.Linnea)!;
        h.Player.StandAt(st.X * TS + her.X + 20, st.Y * TS + her.Y - 8);
        h.Frame();
        Check.That(tavern.Pointed(st.X * TS + her.X, st.Y * TS + her.Y - 14) is { Thing: TavernThing.Person } use && tavern.Use(use), "She can be talked to.");
        h.For(0.5);
        int Shows() => tavern.Choices.ToList().FindIndex(static c => c.Answer == TavernAnswer.Shows);
        long had = h.Player.Bag.Coins;
        Check.That(Shows() >= 0, "One can show her what was caught.");
        h.ClickAt(h.Layout.TalkChoices[Shows()]).For(0.3);
        Check.Equal((6, -1), (s.Nets.Pages, Shows()), "She draws all that is new, and then there is nothing to show.");
        Check.Equal(6 * Tavern.PagePays * (long)Money.Silver, h.Player.Bag.Coins - had, "Each page is paid for.");
        Check.Equal(1, h.Player.Bag.CountInSlots(Item("caught-newt")), "She gives each of them back.");
        tavern.Part();
        h.For(6);
        Check.Equal(2, h.Player.Bag.CountInSlots(Items.GlassDome), "With six pages she gives two domes.");

        // The book's page: there once one was caught, its tab beside the others'.
        h.Tap(Microsoft.Xna.Framework.Input.Keys.M).For(0.3);
        h.ClickAt(h.Layout.BookTabs[3]).For(0.2);
        Check.Equal(BookPage.Netted, h.Interface.Page, "The fourth tab is the insects', with no flowers' book lent.");
    }

    [Test]
    public static void WhatWasCaughtIsKept()
    {
        using var folder = new TempFolder("nets");
        var storage = new Storage(folder.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        GameSession s = first.Session;
        Mob mob = s.Mobs.Spawn(Creatures.Dragonfly, s.Player.Body.X + 12, s.Player.Body.Y);
        s.Nets.Catches(s.Player, mob);
        s.Nets.Draws(Netted.PageOf("dragonfly"));
        foreach (ushort kind in new[] { Creatures.ButterflyRose, Creatures.LampMoth, Creatures.Grasshopper, Creatures.Duck, Creatures.Duckling, Creatures.Hedgehog }) s.Mobs.Spawn(kind, s.Player.Body.X + 20, s.Player.Body.Y + 6, roaming: true);
        for (int k = 0; k < 90; k++) s.Step();
        first.Saving.SaveNow();
        ulong there = s.Hash();
        for (int k = 0; k < 120; k++) s.Step();
        ulong on = s.Hash();
        first.Dispose();
        OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
        Check.Equal(there, again.Session.Hash(), "Opened again it is as it was saved, whoever flits and sits.");
        Check.Equal((1, 1, true), (again.Session.Nets.Kinds, again.Session.Nets.Caught(Netted.PageOf("dragonfly")), again.Session.Nets.Drawn(Netted.PageOf("dragonfly"))), "What was caught and drawn is known still.");
        for (int k = 0; k < 120; k++) again.Session.Step();
        Check.Equal(on, again.Session.Hash(), "And plays on as it would have.");
        again.Dispose();
    }
}
