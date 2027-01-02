// Fighting (engine guide §8.5, §8.6; §13 step 6; §11 "for hits"): blows that land at their time, shots that
// are swept and never stepped, the one function that lands a hit, a first creature with its states, and the
// player dying and waking.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class FightTests
{
    const int TS = World.TS;

    // A long hall, open from x = 1 to 22, three tiles deep.
    static readonly TextMap Hall = new(
        "########################",
        "#......................#",
        "#.@....................#",
        "#......................#",
        "########################");

    static Play InHall() => new Play(Hall).Give(Items.WoodSword).Give(Items.WoodBow).Give(Items.WoodPick);

    [Test]
    public static void EveryNameInTheFightingTablesIsAnswered()
    {
        foreach (ItemKind item in Items.All)
        {
            if (item.Blow.Length > 0) Check.That(Blows.Named(item.Blow) != null, $"The item '{item.Name}' strikes with '{item.Blow}', which is a blow.");
            if (item.Shoots.Length > 0) Check.That(Shots.Named(item.Shoots) != null, $"The item '{item.Name}' looses '{item.Shoots}', which is a shot.");
        }
        foreach (CreatureKind creature in Creatures.All.Skip(1))
        {
            // A critter strikes nothing (decision 0074): it names no blow.
            if (creature.Critter)
            {
                Check.Equal("", creature.Blow, $"The critter '{creature.Name}' strikes with nothing.");
                continue;
            }
            // A chest with legs strikes nobody either (decision 0212).
            if (creature.Bolts.Length > 0)
            {
                Check.That(creature.Blow == "" && creature.Shoots == "" && FoundChests.Of(creature.Bolts) >= 0, $"'{creature.Name}' runs, and is a chest of the table once it is caught.");
                continue;
            }
            // One that runs from whoever is near strikes nobody (decision 0265).
            if (creature.Flees)
            {
                Check.That(creature.Blow == "" && creature.Shoots == "", $"'{creature.Name}' runs, and strikes nobody.");
                continue;
            }
            // One with several moves (decision 0263) has each of them in a table; to be gone and there again behind somebody is no blow.
            foreach (MoveKind move in creature.Moves)
                Check.That(move.Behind > 0 || Blows.Named(move.Blow) != null || Shots.Named(move.Shoots) != null, $"A move of the creature '{creature.Name}' is '{move.Blow}{move.Shoots}', which is a blow or a shot.");
            // One that shoots has a shot for a blow (decision 0114); one with a horn has that alone (decision 0257); one whose moves are all it does has no other.
            Check.That(creature.Moves.Length > 0 && creature.Blow == "" && creature.Shoots == "" || creature.Horn && creature.Blow == "" && creature.Shoots == "" || Blows.Named(creature.Blow) != null || Shots.Named(creature.Shoots) != null, $"The creature '{creature.Name}' strikes with '{creature.Blow}', which is a blow.");
            if (creature.Drops.Length > 0) Check.That(Items.Named(creature.Drops) != null, $"The creature '{creature.Name}' leaves '{creature.Drops}', which is an item.");
        }
    }

    [Test]
    public static void AShotAtFiftyTilesASecondPassesNeitherASmallCreatureNorAWall()
    {
        var fast = new ShotKind { Name = "bolt", Speed = 50, Life = 2, Radius = 1, Harm = 5 };
        Check.That(fast.Speed * TS * GameSession.Tick > TS * 0.8, "At fifty tiles a second a tick's step is most of a tile.");

        // Loosed from every phase of a tick's step, so that no starting place lets it step over anything.
        for (int phase = 0; phase < 14; phase++)
        {
            Play play = InHall().Stand(2 + phase / 16.0, 2.5);
            Mob mob = play.Spawn(Creatures.Mossback, 12.5, 2.5); // 0.75 of a tile wide
            double before = mob.Health;
            play.Session.Step(); // so that it is where it can be found
            play.Session.Flight.Loose(fast, play.Player, play.Player.Body.X, play.Player.Body.Y, 1, 0);
            play.Step(0.5);
            Check.That(mob.Health < before, $"Loosed {phase} pixels along, the shot hits the creature in its way.");
            Check.Equal(0, play.Session.Flight.All.Count, "And ends there: it does not pierce.");

            Play wall = InHall().Stand(2 + phase / 16.0, 2.5);
            wall.World.SetTile(TileLayer.Wall, 12, 2, Tiles.StoneWall); // a wall one tile thick across its path
            Shot shot = wall.Session.Flight.Loose(fast, wall.Player, wall.Player.Body.X, wall.Player.Body.Y, 1, 0);
            double furthest = 0;
            for (int tick = 0; tick < 60; tick++)
            {
                wall.Session.Step();
                furthest = Math.Max(furthest, shot.X);
            }
            Check.That(furthest <= 12 * TS + 1e-6, $"Loosed {phase} pixels along, the shot never gets past the wall's near face (it got to {furthest:0.00}).");
            Check.That(furthest > 11.9 * TS, "It reaches the wall.");
            Check.Equal(0, wall.Session.Flight.All.Count, "And ends there.");
        }
    }

    [Test]
    public static void AShotCrossesAFenceAndStopsAtAWall()
    {
        Play play = InHall().Stand(2.5, 2.5);
        play.World.SetTile(TileLayer.Object, 6, 2, Tiles.Fence);
        play.World.SetTile(TileLayer.Wall, 10, 2, Tiles.StoneWall);
        Check.That(Body.Blocked(play.World, 6, 2), "A fence stops feet.");
        Check.Equal(Layers.Low, Collision.At(play.World, 6, 2), "It is low.");

        play.Hold(Items.WoodBow).AimAt(20, 2.5).Use().Step(GameSession.Tick);
        Check.Equal(1, play.Session.Flight.All.Count, "The bow looses an arrow.");
        Shot arrow = play.Session.Flight.All[0];
        play.Use(false);
        double furthest = 0;
        Check.That(play.StepUntil(() =>
        {
            furthest = Math.Max(furthest, arrow.X);
            return play.Session.Flight.All.Count == 0;
        }, 3), "The arrow comes to an end.");
        Check.That(furthest > 7 * TS, $"It flew over the fence (to {furthest:0.0}).");
        Check.That(furthest <= 10 * TS + 1e-6, "And stopped at the wall.");
        Check.That(play.Sounds.Contains("loose.bow") && play.Sounds.Contains("shot.lands"), "Loosing and landing can both be heard.");
    }

    [Test]
    public static void APiercingShotHurtsEachCreatureInARowOnce()
    {
        var lance = new ShotKind { Name = "lance", Speed = 20, Life = 2, Radius = 2, Harm = 10, Pierces = true };
        Play play = InHall().Stand(2.5, 2.5);
        Mob[] row = [play.Spawn(Creatures.Mossback, 8.5, 2.5), play.Spawn(Creatures.Mossback, 10.5, 2.5), play.Spawn(Creatures.Mossback, 12.5, 2.5)];
        var hits = new List<Being>();
        play.Session.Fighting.Landed += landed => hits.Add(landed.Target);
        play.Session.Step();
        play.Session.Flight.Loose(lance, play.Player, play.Player.Body.X, play.Player.Body.Y, 1, 0);
        play.Step(1.5);
        foreach (Mob mob in row)
        {
            Check.Equal(1, hits.Count(h => h == mob), "Each creature in the row is hit once.");
            Check.That(mob.Kind.Health - mob.Health is >= 9 - 1e-9 and <= 11 + 1e-9, $"And loses the shot's harm, give or take a tenth ({mob.Kind.Health - mob.Health:0.00}).");
        }
    }

    [Test]
    public static void ABouncingShotTurnsAsManyTimesAsItsTableSays()
    {
        foreach (int bounces in new[] { 0, 1, 3, 4 })
        {
            var ball = new ShotKind { Name = "ball", Speed = 30, Life = 10, Radius = 1, Harm = 1, Bounces = bounces };
            Play play = InHall().Stand(11.5, 2.5);
            Shot shot = play.Session.Flight.Loose(ball, play.Player, play.Player.Body.X, play.Player.Body.Y, 1, 0.21);
            Check.That(play.StepUntil(() => play.Session.Flight.All.Count == 0, 9), $"A shot with {bounces} bounces comes to an end.");
            Check.Equal(bounces, shot.Bounced, $"It turned {bounces} times and the next thing it met ended it.");
        }

        // A bounce mirrors the direction in the surface met.
        var one = new ShotKind { Name = "one", Speed = 30, Life = 10, Radius = 1, Bounces = 1 };
        Play square = InHall().Stand(20.5, 2.5);
        Shot east = square.Session.Flight.Loose(one, square.Player, square.Player.Body.X, square.Player.Body.Y, 1, 0);
        square.StepUntil(() => east.Bounced == 1, 2);
        Check.Near(-1, east.DirX, 1e-9, "Off a wall it met going east, a shot comes back west.");
        Check.Near(0, east.DirY, 1e-9, "And no other way.");
    }

    [Test]
    public static void ABlowLandsAtItsTimeAndNotBeforeAndHitsNothingBehindTheOneWhoStrikes()
    {
        // The creature's own blow: it winds up, throws itself at the player and lands as it meets them (decision 0171).
        Play play = InHall().Stand(6.5, 2.5);
        Mob mob = play.Spawn(Creatures.Mossback, 7.6, 2.5);
        Check.That(play.StepUntil(() => mob.State == MobState.Attack, 4), "A creature with the player within its reach attacks, once it has looked at them for a while.");
        BlowKind bite = Blows.Named("bite")!;
        Check.That(mob.WindingUp, "It begins by winding up: the warning.");
        double began = play.Session.Clock;
        Check.That(play.StepUntil(() => play.Player.Health < play.Player.MaxHealth, 1), "Its blow lands.");
        double took = play.Session.Clock - began;
        Check.That(took >= bite.Windup && took <= bite.Windup + bite.Runs + GameSession.Tick * 1.5, $"It lands after the {bite.Windup} s it warns for, while it runs, and not before (it took {took:0.000}).");
        Check.That(!mob.WindingUp, "By then the winding up is over.");

        // The player's sword: what is in front is hit, what is behind is not.
        Play duel = InHall().Stand(10.5, 2.5).Hold(Items.WoodSword);
        Mob front = duel.Spawn(Creatures.Mossback, 11.5, 2.5), behind = duel.Spawn(Creatures.Mossback, 9.7, 2.5);
        duel.Session.Step();
        duel.AimAt(13, 2.5).Use().Step(GameSession.Tick * 3);
        Check.Equal(front.Kind.Health, front.Health, "Three ticks into a sword's swing nothing has landed yet.");
        duel.Step(0.1);
        Check.That(front.Health < front.Kind.Health, "A moment later the creature in front is hit.");
        Check.Equal(behind.Kind.Health, behind.Health, "The one behind is not, though it is as near.");
        Check.That(front.Body.VX > 0 || front.Body.X > 11.5 * TS, "What is hit is pushed away from the one who struck.");
    }

    [Test]
    public static void LandingAHitRefusesFriendsTheSafeAndTheDeadAndKeepsHarmInBounds()
    {
        Play play = InHall().Stand(5.5, 2.5);
        Mob a = play.Spawn(Creatures.Mossback, 8.5, 2.5), b = play.Spawn(Creatures.Mossback, 10.5, 2.5);
        Fighting fighting = play.Session.Fighting;
        var landed = new List<HitLanded>();
        fighting.Landed += landed.Add;

        Check.That(!fighting.Land(a, new Hit(10, 0, 0, b)), "A creature does not hit its own kind: they are friends.");
        Check.That(fighting.Land(a, new Hit(10, 50, 0, play.Player)), "The player's hit lands on a creature.");
        Check.That(a.Kind.Health - a.Health is >= 9 and <= 11, "It takes the harm, times a chance from 0.9 to 1.1.");
        Check.Near(50, a.Body.VX, 1e-9, "It is pushed.");
        Check.That(a.FlashFor > 0, "It flashes.");
        Check.Equal(MobState.Stagger, a.State, "It is put in its hurt state.");
        Check.That(ReferenceEquals(a.LastHitBy, play.Player), "It remembers who did it.");
        Check.Equal(1, landed.Count, "One event is raised.");
        Check.That(!landed[0].Killed && ReferenceEquals(landed[0].Target, a), "It says who was hit and that they live.");

        Check.That(!fighting.Land(a, new Hit(10, 0, 0, play.Player)), "Inside its moment of safety it cannot be hit again.");
        play.Step(0.2);
        Check.That(fighting.Land(a, new Hit(1000, 0, 0, play.Player)), "After it, it can.");
        Check.That(!a.Alive && landed[^1].Killed, "A hit that takes all its health kills it.");
        Check.That(!fighting.Land(a, new Hit(10, 0, 0, play.Player)), "The dead cannot be hit.");

        // Armour takes three quarters of itself from the harm, and never leaves less than a quarter of it.
        var plated = new Mob { Id = 99, Kind = Creatures.Of(Creatures.Mossback), Side = Side.Wild, Health = 1000, MaxHealth = 1000, Armour = 8, HurtRadius = 6 };
        fighting.Land(plated, new Hit(20, 0, 0, play.Player));
        Check.That(1000 - plated.Health is >= 14 * 0.9 - 1e-9 and <= 14 * 1.1 + 1e-9, "20 harm against 8 armour is 14, give or take a tenth.");
        plated.SafeFor = 0;
        double before = plated.Health;
        fighting.Land(plated, new Hit(4, 0, 0, play.Player));
        Check.That(before - plated.Health is >= 1 * 0.9 - 1e-9 and <= 1 * 1.1 + 1e-9, "4 harm against 8 armour is still 1: a quarter of the harm.");
    }

    [Test]
    public static void ACreatureNoticesChasesAndIsHiddenFromByAWall()
    {
        Play play = InHall().Stand(2.5, 2.5);
        Mob mob = play.Spawn(Creatures.Mossback, 9.5, 2.5);
        Check.Equal(MobState.Idle, mob.State, "A creature starts idle.");
        play.Session.Step();
        Check.Equal(MobState.Chase, mob.State, "Seven tiles off with a clear line, it notices the player and chases.");
        double start = mob.Body.X;
        play.Step(1);
        Check.That(mob.Body.X < start - 30, $"It comes nearer ({start - mob.Body.X:0.0} pixels in a second).");
        Check.Equal(Heading.West, mob.Heading, "Facing the way it goes.");

        Play far = InHall().Stand(2.5, 2.5);
        Mob distant = far.Spawn(Creatures.Mossback, 14.5, 2.5);
        far.Step(1);
        Check.Equal(MobState.Idle, distant.State, "Twelve tiles off is further than it notices.");

        Play hidden = InHall().Stand(2.5, 2.5);
        for (int y = 1; y <= 3; y++) hidden.World.SetTile(TileLayer.Wall, 6, y, Tiles.StoneWall);
        Mob behind = hidden.Spawn(Creatures.Mossback, 9.5, 2.5);
        hidden.Step(1);
        Check.Equal(MobState.Idle, behind.State, "With a wall between, it does not see the player.");
        hidden.World.SetTile(TileLayer.Wall, 6, 2, Tiles.None);
        hidden.Step(0.1);
        Check.Equal(MobState.Chase, behind.State, "Through a gap in the wall, it does.");
    }

    /// <summary>
    /// The script of a fight: a creature comes for the player, winds up and strikes; the player strikes it
    /// back with a sword until it dies, and takes what it leaves. `eachTick` is called after every tick.
    /// </summary>
    public static Play Fight(Action<Play, Mob>? eachTick = null)
    {
        Play play = InHall().Stand(8.5, 2.5).Hold(Items.WoodSword);
        Mob mob = play.Spawn(Creatures.Mossback, 14.5, 2.5);
        void Until(Func<bool> done, string what, double atMost = 12)
        {
            for (int tick = 0; tick < atMost * 60 && !done(); tick++)
            {
                play.Session.Step();
                eachTick?.Invoke(play, mob);
            }
            Check.That(done(), what);
        }

        Until(() => mob.State == MobState.Chase, "The creature notices the player.");
        Until(() => mob.State == MobState.Attack, "It chases them and begins a blow.");
        Until(() => play.Player.Health < play.Player.MaxHealth, "It strikes them.");
        Check.That(play.Player.FlashFor > 0, "The player flashes.");
        Check.That(play.Player.Body.VX < 0, "And is pushed back, away from it.");

        // The player strikes back, aiming at the creature wherever it is, until it is dead.
        double before = mob.Health;
        bool flashed = false, pushed = false, staggered = false;
        // (It gives ground, so they go after it.)
        Until(() =>
        {
            double dx = mob.Body.X - play.Player.Body.X;
            play.Walk(Math.Abs(dx) > 18 ? Math.Sign(dx) : 0, 0);
            play.AimAt(mob.Body.X / TS, mob.Body.Y / TS).Use();
            flashed |= mob.FlashFor > 0;
            pushed |= mob.Body.VX > 20;
            staggered |= mob.State == MobState.Stagger;
            return !mob.Alive;
        }, "The player kills it with a sword.");
        Check.That(flashed, "Struck, it flashed.");
        Check.That(pushed, "It was pushed back.");
        Check.That(staggered, "And could do nothing for a moment.");
        Check.That(before > 0, "It had health to lose.");
        play.Use(false).Walk(0, 0);

        Until(() => play.Session.Mobs.All.Count == 0, "A moment later it is gone.");
        Check.That(play.Session.Drops.All.Count >= 1, "It leaves something.");
        Check.Equal(Items.Moss, play.Session.Drops.All[0].Item, "A mossback leaves moss.");
        Until(() =>
        {
            Drop? drop = play.Session.Drops.All.FirstOrDefault();
            if (drop != null) play.Walk(Math.Sign(drop.Body.X - play.Player.Body.X), Math.Sign(drop.Body.Y - play.Player.Body.Y));
            return play.Session.Drops.All.Count == 0;
        }, "The player walks over what it left and takes it.");
        play.Walk(0, 0);
        Check.That(play.Player.Bag.CountOf(Items.Moss) >= 1, "And now carries it.");
        return play;
    }

    [Test]
    public static void ACreatureStrikesIsStruckBackDiesAndLeavesSomethingToTake()
    {
        ulong first = Fight().Session.Hash(), second = Fight().Session.Hash();
        Check.Equal(first, second, "The same fight, played again, comes out the same.");
    }

    [Test]
    public static void ThePlayerDiesAndWakesWhereTheyStarted()
    {
        Play play = InHall();
        double startX = play.Player.Body.X, startY = play.Player.Body.Y;
        play.Stand(10.5, 2.5);
        Mob mob = play.Spawn(Creatures.Mossback, 11.5, 2.5);
        play.Player.Health = 5;
        Check.That(play.StepUntil(() => !play.Player.Alive, 3), "A blow that takes the last of the player's health kills them.");
        Check.Equal(1, play.Player.Deaths, "That is one death.");
        Check.That(play.Sounds.Contains("die.player"), "It can be heard.");
        play.Use().Walk(1, 0).Step(1);
        Check.That(!play.Player.Alive, "A second later they still lie there, whatever keys are held.");
        Check.Equal(MobState.Idle, mob.State, "The creature has lost interest.");

        Check.That(play.StepUntil(() => play.Player.Alive, Player.WakesAfter), "Then they wake.");
        Check.Near(startX, play.Player.Body.X, 2, "Where they started.");
        Check.Near(startY, play.Player.Body.Y, 2, "Down the screen too.");
        Check.Equal(play.Player.MaxHealth, play.Player.Health, "With all their health.");
        Check.That(play.Player.SafeFor > 1, "And a moment of safety.");
        Check.That(play.Player.Bag.CountOf(Items.WoodSword) == 1, "Still carrying what they carried.");
    }
}
