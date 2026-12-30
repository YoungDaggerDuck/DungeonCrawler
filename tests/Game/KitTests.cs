// The useful things out of the lands' chests (decision 0236; Content's Items.Useful.cs, Game.Sim's Sim/Kit and Player.Draughts.cs): each thrown, set up, called, rolled out, read or drunk, and what comes of it. All of it is saved, and plays on as if there had been no save.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class KitTests
{
    const int TS = World.TS;

    static Play Field(params string[] rows)
    {
        Play p = new(new TextMap(rows.Length > 0 ? rows : [.. Enumerable.Repeat(new string('.', 44), 24)]));
        p.Player.StandAt(12.5 * TS, 10.5 * TS);
        return p;
    }

    // One use of what is given, pointed at a tile's middle.
    static void Uses(Play p, ushort item, double tileX, double tileY, int count = 1, double after = 0.1)
    {
        p.Give(item, count).Hold(item).AimAt(tileX, tileY).Use().Step(after).Use(false).Ticks(1);
    }

    // Steps on with some creatures kept where they are, whatever they mean to do.
    static bool Kept(Play p, double seconds, Func<bool>? until, params Mob[] mobs)
    {
        (double X, double Y)[] at = [.. mobs.Select(m => (m.Body.X, m.Body.Y))];
        for (int k = 0; k < seconds * 60; k++)
        {
            p.Session.Step();
            for (int i = 0; i < mobs.Length; i++) (mobs[i].Body.X, mobs[i].Body.Y) = at[i];
            if (until != null && until()) return true;
        }
        return until == null;
    }

    static int Lying(Play p, ushort item) => p.Session.Drops.All.Where(d => d.Item == item).Sum(d => d.Count);

    [Test]
    public static void ABombTakesTheRockRoundItAlong()
    {
        Play p = Field();
        for (int y = 5; y <= 15; y++)
            for (int x = 17; x <= 27; x++) p.World.SetTile(TileLayer.Wall, x, y, Tiles.StoneWall);
        for (int x = 14; x <= 20; x++) p.World.SetTile(TileLayer.Wall, x, 10, Tiles.None);
        p.Player.StandAt(13.6 * TS, 10.5 * TS);
        Mob beast = p.Spawn(Creatures.Mossback, 19.5, 10.5);
        Uses(p, Items.Bomb, 19.5, 10.5, count: 3);
        Check.Equal(2, p.Player.Bag.CountOf(Items.Bomb), "One leaves the hand.");
        Check.That(Kept(p, 2, () => p.Session.Kit.Bombs.Count == 1, beast), "It comes down where it was thrown, and lies there.");
        double had = beast.Health;
        Check.That(Kept(p, 3, () => p.Session.Kit.Bombs.Count == 0, beast), "Its fuse burns down.");
        int open = 0, whole = 0;
        for (int y = 5; y <= 15; y++)
            for (int x = 17; x <= 27; x++)
            {
                double off = Math.Sqrt((x + 0.5 - 19.5) * (x + 0.5 - 19.5) + (y + 0.5 - 10.5) * (y + 0.5 - 10.5));
                if (off < 2.2) open += p.World.IsWall(x, y) ? 0 : 1;
                if (off < 2.2 && p.World.IsWall(x, y)) whole++;
                if (off > 3.2 && y != 10) Check.That(p.World.IsWall(x, y), $"Rock {off:0.0} tiles off stands ({x}, {y}).");
            }
        Check.That(whole == 0 && open >= 12, $"All the rock two tiles round it is gone ({open} open, {whole} left).");
        Check.That(Lying(p, Items.Stone) + p.Player.Bag.CountOf(Items.Stone) >= 6, "And what it was lies about.");
        Check.That(beast.Health < had - 20 || !beast.Alive, $"Who stood in it is the worse for it ({had} to {beast.Health:0}).");
        Check.Equal(p.Player.MaxHealth, p.Player.Health, "Six tiles off one is not.");
    }

    [Test]
    public static void OneBombSetsOffTheNextAndWhoeverThrewThemIsHurtToo()
    {
        Play p = Field();
        Uses(p, Items.Bomb, 15.5, 10.5, count: 2);
        p.Step(0.6);
        p.AimAt(17, 10.5).Use().Step(0.1).Use(false);
        int bursts = 0;
        double first = -1, second = -1;
        p.Session.Kit.Told += (m, _, _, _) =>
        {
            if (m != KitMoment.BombBursts) return;
            bursts++;
            if (first < 0) first = p.Session.Clock;
            else second = p.Session.Clock;
        };
        p.Player.StandAt(14.3 * TS, 10.5 * TS);
        p.Step(3);
        Check.Equal(2, bursts, "Both go off.");
        Check.That(second - first is > 0.05 and < 0.35, $"The second goes with the first ({second - first:0.00} s after it).");
        Check.That(p.Player.Health < p.Player.MaxHealth - 10 && p.Player.Alive, $"Whoever stands beside it is hurt, and lives ({p.Player.Health:0}).");
    }

    [Test]
    public static void ABombLeavesAChestWithSomethingInIt()
    {
        Play p = Field();
        ushort oak = Tiles.Named("oak-chest")!.Id;
        p.World.SetTile(TileLayer.Object, 18, 10, oak, Tiles.PartState(oak, 0, 0));
        p.World.SetTile(TileLayer.Object, 19, 10, oak, Tiles.PartState(oak, 1, 0));
        p.World.SetTile(TileLayer.Object, 18, 12, Tiles.Torch);
        Uses(p, Items.Bomb, 18, 11.5);
        p.Step(3);
        Check.Equal(oak, p.World.GetTile(TileLayer.Object, 18, 10), "A chest stands where it stood.");
        Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Object, 18, 12), "A torch does not.");
    }

    [Test]
    public static void AJarOfFireBurnsWhoeverStandsInIt()
    {
        Play p = Field();
        Mob beast = p.Spawn(Creatures.Mossback, 18.5, 10.5);
        Uses(p, Items.FireJar, 18.5, 10.5);
        Check.That(Kept(p, 2, () => p.Session.Fires.All.Count > 0, beast), "The floor burns where it broke.");
        Check.That(p.Session.Fires.All.Count >= 10 && p.Session.Fires.All.All(f => f.Thrown), $"In {p.Session.Fires.All.Count} places.");
        double after = beast.Health;
        Kept(p, 2, null, beast);
        Check.That(beast.Health < after - 15 || !beast.Alive, $"A beast that stands in it burns ({after:0} to {beast.Health:0}).");
        p.Step(6);
        Check.Equal(0, p.Session.Fires.All.Count, "After a while it is out.");
        // One of fire takes nothing.
        Play q = Field();
        Mob ember = q.Spawn(Creatures.Named("ember-slime")!.Id, 18.5, 10.5);
        q.Session.Fires.Light(18.5 * TS, 10.7 * TS, 4, thrown: true);
        double had = ember.Health;
        Kept(q, 1.5, null, ember);
        Check.Equal(had, ember.Health, "What is of fire itself does not burn.");
    }

    [Test]
    public static void TheyGoForTheStrawManAndNotForYou()
    {
        Play p = Field();
        Uses(p, Items.StrawMan, 14.5, 10.5);
        Check.Equal(1, p.Session.Kit.Straw.Count, "He stands where one pointed.");
        StrawMan man = p.Session.Kit.Straw[0];
        Mob a = p.Spawn(Creatures.Mossback, 19.5, 9.5), b = p.Spawn(Creatures.Mossback, 19.5, 12.5);
        p.Player.StandAt(10.5 * TS, 10.5 * TS);
        double had = man.Health;
        Check.That(p.StepUntil(() => man.Health < had - 10 || !man.Alive, 20), $"They go for him ({man.Health:0} of {had:0} left of him).");
        Check.Equal(p.Player.MaxHealth, p.Player.Health, "And not for whoever set him up.");
        p.Step(StrawMan.StandsFor + 1);
        Check.Equal(0, p.Session.Kit.Straw.Count, "In the end he falls apart.");
        Check.That(a.Alive && b.Alive, "He strikes nobody.");
        // With a fourth the first falls.
        p.Player.StandAt(12.5 * TS, 4.5 * TS);
        foreach (Mob mob in p.Session.Mobs.All.ToArray()) p.Session.Mobs.LetGo(mob);
        for (int k = 0; k < 4; k++) Uses(p, Items.StrawMan, 11.5 + 0.7 * k, 5.5 - k % 2 * 2, after: 0.7);
        Check.Equal(Kit.MostStraw, p.Session.Kit.Straw.Count, "Three stand at the most.");
    }

    [Test]
    public static void ABridgeRollsOutOverAHoleAndBearsWhoeverWalksOnIt()
    {
        Play p = Field([.. Enumerable.Range(0, 24).Select(y => new string('.', 16) + new string(' ', 6) + new string('.', 22))]);
        p.Player.StandAt(15.5 * TS, 10.5 * TS);
        p.Walk(1, 0).Step(1);
        Check.That(p.Player.Body.X / TS < 16, "A hole stops one.");
        p.Walk(0, 0);
        Uses(p, Items.RollBridge, 19, 10.5, count: 2);
        Check.That(p.StepUntil(() => p.Session.Kit.Bridge == null, 3), "It has rolled out.");
        Check.Equal(6, Enumerable.Range(16, 6).Count(x => p.World.GetTile(TileLayer.Floor, x, 10) == Tiles.RollBridge), "Over all of the hole, and no further.");
        Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Floor, 22, 10), "None of it lies on the ground.");
        Check.That((p.World.GetState(TileLayer.Floor, 16, 10) & Tiles.BridgeNear) != 0 && (p.World.GetState(TileLayer.Floor, 21, 10) & Tiles.BridgeFar) != 0, "Its ends are its ends.");
        p.Walk(1, 0).Step(3);
        Check.That(p.Player.Body.X / TS > 22, $"And one walks over ({p.Player.Body.X / TS:0.0}).");
        Check.Equal(1, p.Player.Bag.CountOf(Items.RollBridge), "One is used up.");
        // Over the ground there is nothing to roll it out over, and it stays in the hand.
        p.Walk(0, 0);
        p.Hold(Items.RollBridge).AimAt(27, 10.5).Use().Step(0.2).Use(false).Ticks(1);
        Check.Equal(1, p.Player.Bag.CountOf(Items.RollBridge), "On dry ground it is not used up.");
        // It can be taken to pieces.
        p.Give(Items.WoodPick).Hold(Items.WoodPick);
        p.Player.StandAt(22.5 * TS, 10.5 * TS);
        p.PointAt(21, 10).Use().Step(2).Use(false);
        Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Floor, 21, 10), "A pick takes a tile of it.");
        Check.That(p.Player.Bag.CountOf(Items.Wood) + Lying(p, Items.Wood) >= 1, "For its wood.");
    }

    [Test]
    public static void ABridgeEndsWhereItEndsAndTheNextGoesOnFromThere()
    {
        Play p = Field([.. Enumerable.Range(0, 24).Select(y => y is >= 6 and < 20 ? new string('~', 44) : new string('.', 44))]);
        p.Player.StandAt(12.5 * TS, 5.5 * TS);
        Uses(p, Items.RollBridge, 12.5, 9, count: 2);
        p.StepUntil(() => p.Session.Kit.Bridge == null, 3);
        Check.Equal(Kit.BridgeLong, Enumerable.Range(6, 14).Count(y => p.World.GetTile(TileLayer.Floor, 12, y) == Tiles.RollBridge), "It is eight tiles long.");
        Check.That((p.World.GetState(TileLayer.Floor, 12, 6) & Tiles.BridgeDown) != 0, "It runs down the screen.");
        p.Walk(0, 1).Step(4);
        double end = p.Player.Body.Y / TS;
        Check.That(end is > 13 and < 14, $"One comes to its end and no further ({end:0.0}).");
        p.Walk(0, 0);
        p.AimAt(12.5, 18).Use().Step(0.1).Use(false).Ticks(1);
        p.StepUntil(() => p.Session.Kit.Bridge == null, 3);
        p.Walk(0, 1).Step(4);
        Check.That(p.Player.Body.Y / TS > 20, $"From there the next goes on, to the other side ({p.Player.Body.Y / TS:0.0}).");
    }

    [Test]
    public static void WaterBearsWhoeverHasDrunkOfThatAndOnlyAsLongAsItLasts()
    {
        string[] lake = [.. Enumerable.Range(0, 24).Select(y => new string('.', 14) + new string('~', 20) + new string('.', 10))];
        Play p = Field(lake);
        p.Player.StandAt(13.5 * TS, 10.5 * TS);
        p.Walk(1, 0).Step(1);
        Check.That(p.Player.Body.X / TS < 14, "Water stops one.");
        p.Walk(0, 0);
        Uses(p, Items.WaterDraught, 14, 10.5);
        Check.That(p.Player.Drank(Draught.WaterWalk) && p.Player.Bag.CountOf(Items.WaterDraught) == 0, "It is drunk.");
        p.Walk(1, 0).Step(1.2);
        Check.That(p.Player.Body.X / TS > 16 && p.Player.OnWater, $"And one is out on it ({p.Player.Body.X / TS:0.0}).");
        p.Step(5);
        Check.That(p.Player.Body.X / TS > 34 && !p.Player.OnWater, $"And over it ({p.Player.Body.X / TS:0.0}).");
        Check.Equal(p.Player.MaxHealth, p.Player.Health, "And none the worse.");

        // Whoever is out on it as it ends is carried back to the shore.
        Play q = Field(lake);
        q.Player.StandAt(13.5 * TS, 10.5 * TS);
        Uses(q, Items.WaterDraught, 14, 10.5);
        q.Walk(1, 0).Step(1.2).Walk(0, 0);
        Check.That(q.Player.OnWater, "They stand on the water.");
        Check.That(q.StepUntil(() => !q.Player.Drank(Draught.WaterWalk), Draughts.Lasts(Draught.WaterWalk) + 1), "It is over.");
        q.Step(1.5);
        Check.That(q.Player.Body.X / TS < 14 && !Body.Blocked(q.World, (int)(q.Player.Body.X / TS), 10), $"They are back where they came from ({q.Player.Body.X / TS:0.0}).");
        Check.That(q.Player.Health < q.Player.MaxHealth && q.Player.Alive, "Wet, and the worse for it.");
        // A hole bears nobody.
        Play r = Field([.. Enumerable.Range(0, 24).Select(y => new string('.', 16) + new string(' ', 6) + new string('.', 22))]);
        r.Player.StandAt(15.5 * TS, 10.5 * TS);
        Uses(r, Items.WaterDraught, 17, 10.5);
        r.Walk(1, 0).Step(1);
        Check.That(r.Player.Body.X / TS < 16, "A hole does not bear them.");
    }

    [Test]
    public static void DraughtsDoWhatIsSaidOfThem()
    {
        // Stone takes half; whoever is berserk takes more, and gives more.
        double Takes(ushort item)
        {
            Play p = Field();
            if (item != Items.None) Uses(p, item, 13, 10.5, after: 0.8);
            p.Session.Fighting.Land(p.Player, new Hit(40, 0, 0, null));
            return p.Player.MaxHealth - p.Player.Health;
        }
        double plain = Takes(Items.None), stone = Takes(Items.StoneskinDraught), rage = Takes(Items.BerserkHorn);
        Check.That(stone < plain * 0.6 && rage > plain * 1.15, $"A hit of {plain:0} is one of {stone:0} to skin of stone, and of {rage:0} to whoever rages.");
        Play b = Field();
        double before = b.Player.Times(Skill.Melee);
        Uses(b, Items.BerserkHorn, 13, 10.5, after: 0.8);
        Check.That(Math.Abs(b.Player.Times(Skill.Melee) / before - Draughts.BerserkHits) < 1e-9, "And they hit half as hard again.");

        // A pick comes down half as often again.
        int Strokes(bool drunk)
        {
            Play p = Field();
            if (drunk) Uses(p, Items.MinersBrew, 13, 10.5, after: 0.8);
            int strokes = 0;
            p.Session.Sounds.Heard += e => strokes += e.Name == "swing.light" ? 1 : 0;
            p.Give(Items.WoodPick).Hold(Items.WoodPick).PointAt(14, 10);
            p.World.SetTile(TileLayer.Wall, 14, 10, Tiles.EarthWall);
            p.Use();
            for (int k = 0; k < 240; k++)
            {
                // (There is always earth there to dig.)
                if (!p.World.IsWall(14, 10)) p.World.SetTile(TileLayer.Wall, 14, 10, Tiles.EarthWall);
                p.Session.Step();
            }
            p.Use(false);
            return strokes;
        }
        int slow = Strokes(false), fast = Strokes(true);
        Check.That(fast > slow * 1.35 && fast < slow * 1.65, $"In four seconds {fast} strokes and not {slow}.");

        // Another of the same just drunk is refused, and one of another kind is not.
        Play t = Field();
        Uses(t, Items.StoneskinDraught, 13, 10.5, count: 2, after: 0.8);
        t.Use().Step(0.1).Use(false).Step(0.6);
        Check.Equal(1, t.Player.Bag.CountOf(Items.StoneskinDraught), "Nobody drinks a second while the first has hardly begun.");
        Uses(t, Items.MinersBrew, 13, 10.5);
        Check.That(t.Player.Drank(Draught.Stoneskin) && t.Player.Drank(Draught.Miner), "Two of different kinds work side by side.");
    }

    [Test]
    public static void ASparkGoesOnFromOneToTheNext()
    {
        Play p = Field();
        Mob[] three = [p.Spawn(Creatures.Mossback, 16.5, 10.5), p.Spawn(Creatures.Mossback, 19.5, 8.5), p.Spawn(Creatures.Mossback, 22.5, 11.0)];
        double glow = p.Player.Glow;
        Uses(p, Items.SparkStick, 16.5, 10.5);
        Check.That(p.Player.Glow < glow - 3, "It takes a little Glow.");
        Kept(p, 1.5, null, three);
        for (int k = 0; k < 3; k++) Check.That(three[k].Health < three[k].MaxHealth, $"One cast finds the {(k == 0 ? "first" : k == 1 ? "second" : "third")} of them ({three[k].Health:0} of {three[k].MaxHealth:0}).");
        Check.That(p.Session.Flight.All.Count == 0, "Then the sparks are out.");
    }

    [Test]
    public static void ADartMakesWhateverItHitsSlow()
    {
        // How fast one goes at its fastest, in tiles a second, round somebody who stands there.
        double Goes(bool hit)
        {
            Play p = Field();
            Mob beast = p.Spawn(Creatures.Mossback, 19.5, 10.5);
            double most = 0;
            for (int k = 0; k < 360; k++)
            {
                if (hit && beast.Slow < 0.5) p.Session.Flight.Loose(Shots.Named("dart")!, p.Player, beast.Body.X - 12, beast.Body.Y, 12, 0);
                (double x, double y) = (beast.Body.X, beast.Body.Y);
                p.Session.Step();
                (p.Player.Health, beast.Health) = (p.Player.MaxHealth, beast.MaxHealth);
                if (!hit || beast.Slow > 0) most = Math.Max(most, Math.Sqrt((beast.Body.X - x) * (beast.Body.X - x) + (beast.Body.Y - y) * (beast.Body.Y - y)) / TS * 60);
            }
            return most;
        }
        Play q = Field();
        q.Give(Items.Dart, 5);
        Mob mark = q.Spawn(Creatures.Mossback, 17.5, 10.5);
        Uses(q, Items.Blowpipe, 17.5, 10.5);
        Kept(q, 0.6, null, mark);
        Check.Equal(4, q.Player.Bag.CountOf(Items.Dart), "A dart is gone.");
        Check.That(mark.Slow > 2, $"What it hit is slow for a while ({mark.Slow:0.0} s).");
        double free = Goes(false), slowed = Goes(true);
        Check.That(slowed < free * 0.6, $"Slow it goes at half its pace, in a charge too ({slowed:0.0} tiles a second and not {free:0.0}).");
    }

    [Test]
    public static void KnivesLieWhereTheyEndAndAStickComesBack()
    {
        Play p = Field();
        for (int y = 6; y <= 15; y++) p.World.SetTile(TileLayer.Wall, 20, y, Tiles.StoneWall);
        Uses(p, Items.ThrowingKnife, 19, 10.5, count: 7);
        Check.Equal(4, p.Player.Bag.CountOf(Items.ThrowingKnife), "Three leave the hand at once.");
        p.Step(1);
        Check.Equal(3, Lying(p, Items.ThrowingKnife), "Three lie where they ended.");
        for (int k = -1; k <= 1; k++)
        {
            p.Player.StandAt(18.6 * TS, (10.5 + 1.1 * k) * TS);
            p.Step(1);
        }
        Check.Equal(7, p.Player.Bag.CountOf(Items.ThrowingKnife), "And are picked up again.");
        // With two left, two fly.
        Play two = Field();
        Uses(two, Items.ThrowingKnife, 19, 10.5, count: 2);
        Check.That(two.Session.Flight.All.Count == 2 && two.Player.Bag.CountOf(Items.ThrowingKnife) == 0, "Two are thrown where there are two.");

        Play q = Field();
        Mob beast = q.Spawn(Creatures.Mossback, 16.5, 10.5);
        int hits = 0;
        q.Session.Fighting.Landed += h => hits += h.Target == beast ? 1 : 0;
        Uses(q, Items.ThrowingStick, 16.5, 10.5);
        Check.Equal(1, q.Session.Flight.All.Count, "It is out.");
        q.Use();
        Kept(q, 0.3, null, beast);
        q.Use(false);
        Check.Equal(1, q.Session.Flight.All.Count, "While it is out there is no other.");
        Check.That(Kept(q, 3, () => q.Session.Flight.All.Count == 0, beast), "It is back in the hand.");
        Check.Equal(2, hits, "It hits on its way out, and on its way home.");
        Check.Equal(1, q.Player.Bag.CountOf(Items.ThrowingStick), "And it is still one's own.");
    }

    [Test]
    public static void ASlingshotShootsTheStoneInTheBagAndEachBouncesOnce()
    {
        Play p = Field();
        p.Give(Items.Stone, 3);
        for (int y = 6; y <= 15; y++) p.World.SetTile(TileLayer.Wall, 17, y, Tiles.StoneWall);
        Uses(p, Items.Slingshot, 17, 10.5);
        Check.Equal(2, p.Player.Bag.CountOf(Items.Stone), "It takes a stone.");
        bool back = false;
        for (int k = 0; k < 60; k++)
        {
            p.Session.Step();
            foreach (Shot shot in p.Session.Flight.All) back |= shot.DirX < 0;
        }
        Check.That(back, "It comes off the rock.");
    }

    [Test]
    public static void AWrenFightsBesideWhoeverCalledIt()
    {
        Play p = Field();
        double glow = p.Player.Glow;
        Uses(p, Items.WrenStaff, 14, 10.5);
        Check.That(p.Session.Kit.Wren != null && p.Player.Glow < glow - 4, "It comes, for some Glow.");
        p.Step(2);
        Check.That(p.Session.Kit.Wren is { } w && Math.Abs(w.X - p.Player.Body.X) < 40 && Math.Abs(w.Y - p.Player.Body.Y) < 50, "It goes round over their head.");
        Mob beast = p.Spawn(Creatures.Mossback, 17.5, 10.5);
        int pecks = 0;
        p.Session.Kit.Told += (m, _, _, _) => pecks += m == KitMoment.WrenPecks ? 1 : 0;
        for (int k = 0; k < 60 * 8; k++)
        {
            p.Session.Step();
            p.Player.Health = p.Player.MaxHealth;
        }
        Check.That(pecks >= 5, $"It pecks at whatever is awake and near ({pecks} times in eight seconds).");
        Check.That(beast.Health < beast.MaxHealth - 30 || !beast.Alive, $"And that is felt ({beast.Health:0} of {beast.MaxHealth:0}).");
        if (beast.Alive) p.Session.Mobs.LetGo(beast);
        Check.That(p.StepUntil(() => p.Session.Kit.Wren == null, Kit.WrenStays + 1), "After two minutes it goes.");
    }

    [Test]
    public static void ABerrySticksWhereItIsThrownAndLightsThePlace()
    {
        Play p = Field([.. Enumerable.Range(0, 24).Select(y => new string('.', 18) + new string('~', 8) + new string('.', 18))]);
        Uses(p, Items.GlowBerry, 16.5, 10.5, count: 3);
        p.Step(1);
        Check.Equal(Tiles.GlowBerry, p.World.GetTile(TileLayer.Object, 16, 10), "It sticks where it came down.");
        Check.That(p.Session.Census.Lit(17, 10), "And it is light there.");
        p.AimAt(21.5, 10.5).Use().Step(0.1).Use(false).Step(1);
        Check.Equal(Tiles.GlowBerry, p.World.GetTile(TileLayer.Object, 20, 10) == Tiles.GlowBerry ? Tiles.GlowBerry : p.World.GetTile(TileLayer.Object, 21, 10), "It floats on water.");
        p.HoldNothing().PointAt(15, 10);
        p.Player.StandAt(15.5 * TS, 10.5 * TS);
        p.PointAt(16, 10).Use().Step(0.5).Use(false).Step(1.5);
        Check.Equal(2, p.Player.Bag.CountOf(Items.GlowBerry), "And it can be picked up again.");
    }

    [Test]
    public static void ATornMapTellsOfAChestThatIsThere()
    {
        int[] seeds = [3, 11, 42];
        foreach (int seed in seeds)
        {
            GameSession s = NewGame.Start(seed);
            s.Spawning.Quiet = true;
            s.Player.StandAt(90.5 * TS, 160.5 * TS);
            s.Generation.EnsureAround(s.Player.Body.X, s.Player.Body.Y);
            Check.That(s.Kit.Use(Trick.Tells, 0, 0), $"Seed {seed}: it can be read.");
            Check.Equal(1, s.Kit.Buried.Count, "It tells of one place.");
            BuriedAt at = s.Kit.Buried[0];
            double far = Math.Sqrt((at.X - 90) * (at.X - 90) + (at.Y - 160) * (at.Y - 160));
            Check.That(far is > 30 and < 105, $"A walk away ({far:0} tiles).");
            s.Generation.EnsureAround((at.X + 0.5) * TS, (at.Y + 0.5) * TS);
            s.Player.StandAt((at.X + 0.5) * TS, (at.Y + 0.5) * TS);
            for (int k = 0; k < 120 && !s.Kit.Buried[0].Marked; k++) s.Step();
            Check.That(s.Kit.Buried[0].Marked, $"Seed {seed}: there is a cross on the ground there.");
            (int cx, int cy) = (s.Kit.Buried[0].X, s.Kit.Buried[0].Y);
            Check.That(Math.Abs(cx - at.X) <= 6 && Math.Abs(cy - at.Y) <= 6, "Where the map said, or close by.");
            Check.Equal(Tiles.BuriedCross, s.World.GetTile(TileLayer.Object, cx, cy), "One sees it.");
            for (int k = 0; k < Tiles.CrossDigs; k++) s.Digging.Strike(cx, cy, 50);
            Check.Equal(0, s.Kit.Buried.Count, "Dug up, no map tells of it any more.");
            ushort chest = s.World.GetTile(TileLayer.Object, cx, cy);
            Check.That(Tiles.IsHomeChest(chest) && s.World.GetTile(TileLayer.Object, cx + 1, cy) == chest, "And there is a chest, two tiles broad.");
            Check.Equal(FoundChests.Of("buried"), Tiles.SealOf(s.World.GetState(TileLayer.Object, cx + 1, cy)), "One nobody has opened.");
        }
        // A world with no plan has nothing to tell of, and the map is not used up.
        Play p = Field();
        Uses(p, Items.TornMap, 13, 10.5);
        Check.Equal(1, p.Player.Bag.CountOf(Items.TornMap), "Where it shows nothing it stays in the bag.");
    }

    [Test]
    public static void AllOfItIsSavedAndPlaysOn()
    {
        SavedOn.Ends("Useful things", 5, s =>
        {
            Player p = s.Player;
            int x = (int)(p.Body.X / TS), y = (int)(p.Body.Y / TS);
            for (int j = -4; j <= 4; j++)
                for (int i = 3; i <= 12; i++)
                {
                    s.World.SetTile(TileLayer.Wall, x + i, y + j, Tiles.None);
                    s.World.SetTile(TileLayer.Object, x + i, y + j, Tiles.None);
                    s.World.SetTile(TileLayer.Ground, x + i, y + j, Tiles.StillWater);
                }
            for (int i = 0; i < 3; i++)
            {
                s.World.SetTile(TileLayer.Wall, x + i, y, Tiles.None);
                s.World.SetTile(TileLayer.Object, x + i, y, Tiles.None);
            }
            p.StandAt((x + 2.5) * TS, (y + 0.5) * TS);
            s.Kit.Use(Trick.Tells, 0, 0);
            p.Drinks(Draught.WaterWalk);
            p.Drinks(Draught.Berserk);
            s.Kit.Use(Trick.Wren, 0, 0);
            s.Kit.Use(Trick.Bridges, (x + 8) * TS, (y + 0.5) * TS);
            for (int k = 0; k < 14; k++) s.Step();
            Check.That(s.Kit.Bridge != null && s.Kit.Wren != null && s.Kit.Buried.Count == 1, "A bridge is on its way, a wren is about, a place is told of.");
        }, (s, tick) =>
        {
            s.Input = s.Input with { MoveX = tick < 60 ? 1 : 0, MoveY = tick is >= 60 and < 90 ? 1 : 0 };
        }, 240);
    }
}
