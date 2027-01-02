// What the small bats and the dead do (decision 0256): one of bones falls apart where it stands, and is dust in the end; one with a candle gets up again unless the heap is struck; a hexer calls the fallen up, and they fall with it; a shield stops what comes from the front; a bat never flies straight, a slate bat lets itself
// fall, one that burns sets whoever it touches alight. And their pictures: every one of them, in all it does, from four sides; and who comes along with whom.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class FoeTests
{
    const int TS = World.TS;

    static readonly TextMap Room = new(
        "########################",
        "#......................#",
        "#......................#",
        "#......................#",
        "#......................#",
        "#@.....................#",
        "#......................#",
        "#......................#",
        "#......................#",
        "#......................#",
        "########################");

    static Play InRoom(int seed = 1) => new Play(Room, seed).Give(Items.StoneSword);

    static readonly ushort[] Kinds = [.. Creatures.All.Where(c => CreatureArt.IsFoe(c.Id)).Select(c => c.Id)];

    static int Of(Play play, ushort item) => play.Session.Drops.All.Where(d => d.Item == item).Sum(d => d.Count);

    // Struck as hard as it takes, from a side.
    static void Fell(Play play, Mob mob, double harm = 500)
    {
        mob.SafeFor = 0;
        play.Session.Fighting.Land(mob, new Hit(harm, 0, 0, play.Player, Breaks: true));
    }

    static double Far(Play play, Mob mob) => Math.Sqrt((mob.Body.X - play.Player.Body.X) * (mob.Body.X - play.Player.Body.X) + (mob.Body.Y - play.Player.Body.Y) * (mob.Body.Y - play.Player.Body.Y)) / TS;

    // ---- the dead ----

    [Test]
    public static void OneOfBonesFallsApartAndIsDustInTheEnd()
    {
        foreach (ushort kind in new[] { Creatures.Rattler, Creatures.OldGuard, Creatures.BoneArcher })
        {
            Play play = InRoom().Stand(2.5, 5.5);
            Mob mob = play.Spawn(kind, 12.5, 5.5);
            string it = $"The {mob.Kind.Name}";
            play.Ticks(5);
            Fell(play, mob);
            Check.Equal(MobState.Fallen, mob.State, $"{it} falls apart.");
            Check.That(!mob.Alive && !mob.Lit, $"{it} is dead, and its light is out.");
            play.Ticks(30);
            Check.That(play.Sounds.Contains(Cues.BonesFall), $"{it} is heard falling.");
            int dropped = Of(play, Items.Named(mob.Kind.Drops)!.Id), least = mob.Kind.DropsUpTo > 0 ? 1 : 0;
            Check.That(dropped >= least && dropped <= Math.Max(1, mob.Kind.DropsUpTo), $"{it} leaves what it had about it ({dropped} of {mob.Kind.Drops}).");
            (double x, double y) = (mob.Body.X, mob.Body.Y);
            // Nothing more is got out of it, whatever is done to it.
            play.Ticks(60);
            Fell(play, mob);
            play.Ticks(60);
            Check.Equal(dropped, Of(play, Items.Named(mob.Kind.Drops)!.Id), $"{it} leaves nothing more.");
            Check.That(play.Session.Mobs.All.Contains(mob) && Math.Abs(mob.Body.X - x) + Math.Abs(mob.Body.Y - y) < 0.5, $"{it} lies where it fell ({mob.Body.X - x:0.00}, {mob.Body.Y - y:0.00}).");
            Check.That(!play.StepUntil(() => mob.State != MobState.Fallen, Heap.LiesFor - 5), $"{it} lies still.");
            Check.That(play.StepUntil(() => !play.Session.Mobs.All.Contains(mob), 6), $"{it} is dust in the end.");
        }
    }

    [Test]
    public static void NobodyIsStoppedByAHeap()
    {
        Play play = InRoom().Stand(4.5, 5.5);
        Mob mob = play.Spawn(Creatures.Rattler, 8.5, 5.5);
        play.Ticks(2);
        Fell(play, mob);
        double had = play.Player.Health;
        play.Walk(1, 0);
        Check.That(play.StepUntil(() => play.Player.Body.X > 12 * TS, 3), "One walks over it.");
        Check.Equal(had, play.Player.Health, "And it does nothing to anybody.");
    }

    [Test]
    public static void OneWithACandleGetsUpUnlessTheHeapIsStruck()
    {
        Play play = InRoom().Stand(2.5, 5.5);
        Mob mob = play.Spawn(Creatures.Candlebones, 9.5, 5.5);
        play.Ticks(5);
        for (int times = 0; times < 3; times++)
        {
            Fell(play, mob);
            Check.That(mob.State == MobState.Fallen && mob.Lit && mob.Alive, "It falls, and its candle burns on.");
            Check.Equal(0, Of(play, Items.Bone), "It leaves nothing: it is not done yet.");
            play.Ticks((int)(mob.Kind.GetsUpAfter * 60) - 6);
            Check.That(mob.State == MobState.Fallen && mob.Up < 0, "It lies there for a while.");
            Check.That(play.StepUntil(() => mob.Up >= 0, 0.3), "And stirs.");
            Check.That(play.Sounds.Contains(Cues.BonesRise), "One hears it.");
            Check.That(play.StepUntil(() => mob.State != MobState.Fallen, Heap.StirsFor + Heap.RisesFor + 0.1), "And stands.");
            Check.That(Math.Abs(mob.Health - mob.MaxHealth * Heap.Again) < 1e-9, $"With about half of what it had ({mob.Health:0.0}).");
            play.Sounds.Clear();
            play.Ticks(15);
        }
        Fell(play, mob);
        play.Ticks(4);
        Check.That(!play.Session.Fighting.Land(mob, new Hit(4, 0, 0, play.Player)), "While it falls nothing more can be done to it.");
        play.Ticks((int)(Heap.FallsFor * 60) + 2);
        Check.That(play.Session.Fighting.Land(mob, new Hit(4, 0, 0, play.Player)), "Then the heap can be struck, with anything.");
        Check.That(!mob.Alive && !mob.Lit, "And its candle is out.");
        play.Ticks(2);
        Check.That(Of(play, Items.Bone) >= 1, "Now it leaves its bones.");
        Check.That(!play.StepUntil(() => mob.State != MobState.Fallen, 12), "And does not get up again.");
        // Struck while it is on its way up it falls again, and is out.
        play = InRoom().Stand(2.5, 5.5);
        mob = play.Spawn(Creatures.Candlebones, 9.5, 5.5);
        play.Ticks(5);
        Fell(play, mob);
        Check.That(play.StepUntil(() => mob.Up > Heap.StirsFor + 0.2, 8), "Half up.");
        Check.That(play.Session.Fighting.Land(mob, new Hit(4, 0, 0, play.Player)) && !mob.Alive && mob.Up < 0, "It is struck out.");
    }

    [Test]
    public static void AHexerCallsTheFallenUpAndTheyFallWithIt()
    {
        Play play = InRoom().Stand(3.5, 5.5);
        Mob hexer = play.Spawn(Creatures.Hexbones, 12.5, 5.5), one = play.Spawn(Creatures.Rattler, 9.5, 3.5), two = play.Spawn(Creatures.OldGuard, 10.5, 7.5);
        play.Ticks(5);
        Fell(play, one);
        Fell(play, two);
        // (Somebody nobody can harm watches.)
        Check.That(play.StepUntil(() => { play.Player.Health = 100; return hexer.State == MobState.Calls; }, 8), "It calls.");
        Check.That(play.StepUntil(() => play.Sounds.Contains(Cues.HexCalls), 0.2), "One hears it.");
        Mob called = hexer.Calling == one.Id ? one : two, other = called == one ? two : one;
        Check.That(called.State == MobState.Fallen && called.Up < 0, "It takes a while.");
        Check.That(play.StepUntil(() => called.Up >= 0, Calling.HeardAt + 0.1), "The heap hears it.");
        Check.Equal(hexer.Id, called.CalledBy, "It is the hexer's now.");
        int lay = play.Session.Drops.All.Sum(d => d.Count);
        Check.That(play.StepUntil(() => called.State != MobState.Fallen, 2) && called.Alive, "It stands.");
        Check.That(play.StepUntil(() => { play.Player.Health = 100; return other.State != MobState.Fallen && other.Alive; }, 14), "And the other after it.");
        // Fallen again it leaves nothing.
        Fell(play, called);
        play.Ticks(10);
        Check.Equal(lay, play.Session.Drops.All.Sum(d => d.Count), "Whoever was called up has nothing more to leave.");
        Check.That(play.StepUntil(() => { play.Player.Health = 100; return called.State != MobState.Fallen; }, 14), "It is called up once more.");
        // And with the hexer all of them fall.
        Fell(play, hexer);
        play.Ticks(2);
        Check.That(hexer.State == MobState.Fallen && called.State == MobState.Fallen && other.State == MobState.Fallen, "As it falls, so do they.");
        Check.That(!called.Lit && !other.Lit && !hexer.Lit, "For good.");
        Check.That(!play.StepUntil(() => play.Session.Mobs.All.Any(m => m.State != MobState.Fallen), 10), "Nobody gets up.");
    }

    [Test]
    public static void AHitPutsAHexerOffItsCall()
    {
        Play play = InRoom().Stand(3.5, 5.5);
        Mob hexer = play.Spawn(Creatures.Hexbones, 12.5, 5.5), one = play.Spawn(Creatures.Rattler, 9.5, 3.5);
        play.Ticks(5);
        Fell(play, one);
        Check.That(play.StepUntil(() => { play.Player.Health = 100; return hexer.State == MobState.Calls && hexer.StateTime > 0.4; }, 8), "It calls.");
        Check.That(play.Session.Fighting.Land(hexer, new Hit(6, 0, 0, play.Player)), "It is struck.");
        Check.That(hexer.State != MobState.Calls && hexer.Alive, "And stops.");
        play.Ticks((int)(Calling.HeardAt * 60));
        Check.That(one.State == MobState.Fallen && one.Up < 0, "Nobody has heard it.");
    }

    [Test]
    public static void AHexerNeverHasMoreThanThreeOfThemUp()
    {
        Play play = InRoom().Stand(3.5, 5.5);
        Mob hexer = play.Spawn(Creatures.Hexbones, 12.5, 5.5);
        var fell = new List<Mob>();
        for (int k = 0; k < 6; k++) fell.Add(play.Spawn(Creatures.Rattler, 8.5 + k, k % 2 == 0 ? 3.5 : 7.5));
        play.Ticks(2);
        foreach (Mob mob in fell) Fell(play, mob);
        int most = 0;
        for (int tick = 0; tick < 60 * 24; tick++)
        {
            play.Player.Health = 100;
            play.Ticks(1);
            most = Math.Max(most, fell.Count(m => m.Alive));
        }
        Check.Equal(Calling.Most, most, "Three at once, and no more.");
    }

    // An old guard that stands there and looks a way, for whoever stands a step off on that side.
    static Mob Facing(Play play, double x, double y, Heading way)
    {
        (double wx, double wy) = way switch { Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), Heading.South => (0.0, 1.0), _ => (0.0, -1.0) };
        play.Stand(x + 3 * wx, y + 3 * wy);
        Mob guard = play.Spawn(Creatures.OldGuard, x, y);
        Check.That(play.StepUntil(() => guard.State == MobState.Chase && guard.Heading == way, 3), $"It looks {way}.");
        guard.Body.X = x * TS;
        guard.Body.Y = y * TS;
        return guard;
    }

    [Test]
    public static void AShieldStopsWhatComesFromTheFront()
    {
        foreach (Heading way in Enum.GetValues<Heading>())
        {
            foreach ((string from, double turn, bool stops) in new[] { ("in front", 0.0, true), ("a little to one side of its front", 0.7, true), ("one side", Math.PI / 2, false), ("the other side", -Math.PI / 2, false), ("behind", Math.PI, false) })
            {
                Play play = InRoom();
                (double cx, double cy) = (12.5, 5.5);
                Mob guard = Facing(play, cx, cy, way);
                // (From a side it is seen to look a little down the screen, or up it, and its shield is where one sees it: Mob.LooksAlong.)
                (double wx, double wy) = guard.LooksAlong;
                (double ax, double ay) = (wx * Math.Cos(turn) - wy * Math.Sin(turn), wx * Math.Sin(turn) + wy * Math.Cos(turn));
                play.Player.StandAt((cx + ax * 1.6) * TS, (cy + ay * 1.6) * TS);
                double had = guard.Health;
                bool landed = play.Session.Fighting.Land(guard, new Hit(20, -ax * 100, -ay * 100, play.Player));
                Check.Equal(!stops, landed, $"Looking {way}, struck from {from}.");
                Check.Equal(stops, guard.Health == had, $"Looking {way}, struck from {from}: {(stops ? "no" : "some")} harm.");
                if (stops) { play.Ticks(1); Check.That(play.Sounds.Contains(Cues.ShieldRings), "It rings."); }
            }
        }
        // What is heavy goes through it; and so does anything while its axe is up.
        Play other = InRoom();
        Mob one = Facing(other, 12.5, 5.5, Heading.West);
        Check.That(other.Session.Fighting.Land(one, new Hit(20, 100, 0, other.Player, Breaks: true)), "Something heavy goes through its shield.");
        Check.That(other.StepUntil(() => { other.Player.Health = 100; return one.State == MobState.Attack && one.StateTime > 0.3; }, 8), "Its axe is up.");
        Check.That(!one.ShieldUp && other.Session.Fighting.Land(one, new Hit(20, (one.Body.X - other.Player.Body.X), (one.Body.Y - other.Player.Body.Y), other.Player)), "And its shield is not before it.");
    }

    [Test]
    public static void AnArrowRingsOffAShieldToo()
    {
        Play play = InRoom().Stand(4.5, 5.5).Give(Items.WoodBow).Hold(Items.WoodBow);
        Play.HasArrows(play.Player.Bag, Items.WoodBow);
        Mob guard = play.Spawn(Creatures.OldGuard, 10.5, 5.5);
        Check.That(play.StepUntil(() => guard.Heading == Heading.West, 3), "It looks at them.");
        double had = guard.Health;
        play.AimAt(10.5, 5.5).Use();
        Check.That(play.StepUntil(() => play.Sounds.Contains(Cues.ShieldRings), 3), "It rings.");
        Check.Equal(had, guard.Health, "And does nothing.");
    }

    [Test]
    public static void OneHasToGoRoundAnOldGuardForItTurnsSlowly()
    {
        Play play = InRoom().Stand(10.5, 5.5);
        Mob guard = play.Spawn(Creatures.OldGuard, 12.5, 5.5), plain = play.Spawn(Creatures.Rattler, 12.5, 2.5);
        Check.That(guard.Kind.TurnsEvery > 2 * plain.Kind.TurnsEvery, "It turns less often than others do.");
        // Somebody runs round it, half a turn in a second.
        play.Ticks(30);
        int open = 0;
        for (int k = 0; k < 240; k++)
        {
            double turn = Math.PI + k * Math.PI / 60;
            play.Player.StandAt(guard.Body.X + 1.5 * TS * Math.Cos(turn), guard.Body.Y + 1.5 * TS * Math.Sin(turn));
            play.Player.Health = 100;
            play.Ticks(1);
            if (!guard.Wards(new Hit(1, guard.Body.X - play.Player.Body.X, guard.Body.Y - play.Player.Body.Y, play.Player))) open++;
        }
        Check.That(open > 80, $"Whoever runs round it has it open for a good part of the time ({open} of 240 ticks).");
    }

    // ---- the bats ----

    [Test]
    public static void ABatNeverFliesStraight()
    {
        foreach (ushort kind in new[] { Creatures.CaveBat, Creatures.CinderBat, Creatures.SlateBat })
        {
            Play play = InRoom().Stand(2.5, 5.5);
            Mob mob = play.Spawn(kind, 9.5, 5.5);
            double turned = 0, was = 0, went = 0;
            int ticks = 0;
            play.Ticks(30);
            for (; ticks < 300; ticks++)
            {
                play.Player.Health = 100;
                play.Ticks(1);
                if (mob.State != MobState.Chase) continue;
                double dx = mob.Body.X - mob.PreviousX, dy = mob.Body.Y - mob.PreviousY;
                went += Math.Sqrt(dx * dx + dy * dy);
                double way = Math.Atan2(dy, dx), by = Math.Abs(Math.IEEERemainder(way - was, 2 * Math.PI));
                if (dx * dx + dy * dy > 0.01) (turned, was) = (turned + by, way);
            }
            Check.That(turned / Math.Max(1, went) * TS > 0.35, $"The {mob.Kind.Name} turns a good deal as it goes ({turned / went * TS:0.00} a tile).");
        }
    }

    [Test]
    public static void ABatCrossesWaterAndFences()
    {
        var map = new TextMap(
            "####################",
            "#.........~........#",
            "#@........~........#",
            "#.........~........#",
            "####################");
        Play play = new Play(map).Give(Items.StoneSword);
        Mob mob = play.Spawn(Creatures.CaveBat, 15.5, 2.5);
        play.Stand(8.5, 2.5);
        Check.That(play.StepUntil(() => { play.Player.Health = 100; return mob.Body.X < 9.8 * TS; }, 10), "It is over the water.");
    }

    [Test]
    public static void ALeafBatLiesThereAsALeaf()
    {
        Play play = InRoom().Stand(2.5, 5.5);
        Mob mob = play.Spawn(Creatures.LeafBat, 8.5, 5.5);
        play.Ticks(200);
        Check.That(mob.State == MobState.Idle && mob.Body.X == 8.5 * TS, "It lies where it is while somebody is six tiles off.");
        play.Stand(6.9, 5.5).Ticks(1);
        Check.Equal(MobState.Chase, mob.State, "It is up with somebody beside it.");
        Check.That(play.Sounds.Contains("bat.wakes"), "One hears it.");
    }

    [Test]
    public static void ASlateBatLetsItselfFallOnWhoeverStandsStill()
    {
        Play play = InRoom().Stand(6.5, 5.5);
        Mob mob = play.Spawn(Creatures.SlateBat, 9.5, 5.5);
        BlowKind blow = mob.Blow!;
        Check.That(play.StepUntil(() => mob.State == MobState.Attack, 12), "It goes up.");
        play.Player.Health = 100;
        play.Ticks((int)(0.4 / GameSession.Tick));
        Check.That(!play.Session.Fighting.Land(mob, new Hit(10, 0, 0, play.Player)), "Up there nobody gets at it.");
        Check.That(play.StepUntil(() => play.Player.Health < 100, 1.2), "Whoever stands still has it on their head.");
        Check.That(play.Sounds.Contains("bat.drops"), "One hears it come down.");
        Check.That(Far(play, mob) < 0.9, "It is where they are.");
        play.Ticks(4);
        Check.That(play.Session.Fighting.Land(mob, new Hit(1, 0, 0, play.Player)), "And can be struck where it lies.");
        // Whoever steps aside as it lets go has it before them on the floor.
        play = InRoom(3).Stand(6.5, 5.5);
        mob = play.Spawn(Creatures.SlateBat, 9.5, 5.5);
        Check.That(play.StepUntil(() => mob.State == MobState.Attack && mob.StateTime > blow.Windup - blow.SetFor + 0.02, 12), "It is about to let go.");
        play.Player.Health = 100;
        play.Walk(0, 1);
        play.Ticks((int)((blow.SetFor + blow.Leaps + 0.1) / GameSession.Tick));
        Check.Equal(100.0, play.Player.Health, "It falls beside them.");
        int lay = 0;
        while (mob.State == MobState.Attack && lay++ < 200) play.Ticks(1);
        Check.That(lay * GameSession.Tick is > 0.6 and < 1.2, $"And lies there for a good moment ({lay} ticks).");
    }

    [Test]
    public static void NoBatIsLeftHangingUpThere()
    {
        // However it is put off its fall, it can be got at again.
        Play play = InRoom().Stand(6.5, 5.5);
        Mob mob = play.Spawn(Creatures.SlateBat, 9.5, 5.5);
        for (int k = 0; k < 60 * 40; k++)
        {
            play.Player.Health = 100;
            play.Ticks(1);
            Check.That(!mob.Airborne || mob.State == MobState.Attack, "It is up there only while it is about to fall.");
        }
    }

    // ---- the goblins ----

    [Test]
    public static void AGoblinThatHasGotAwayWithItLaughs()
    {
        int laughs = 0;
        for (int seed = 1; seed <= 4; seed++)
        {
            Play play = InRoom(seed).Stand(8.5, 5.5);
            Mob mob = play.Spawn(Creatures.Goblin, 13.5, 5.5);
            double hadLast = 100;
            bool hit = false;
            for (int tick = 0; tick < 60 * 20; tick++)
            {
                play.Player.Health = 100;
                play.Ticks(1);
                if (play.Player.Health < hadLast) hit = true;
                if (mob.Does != Ploy.Jeers) continue;
                Check.That(hit, "It laughs only at somebody it has hit.");
                laughs++;
                Check.That(Far(play, mob) > 1.4, "It does so from a little way off.");
                double x = mob.Body.X, y = mob.Body.Y;
                // It stands there for a while, and can be gone after.
                Check.That(!play.StepUntil(() => mob.Does != Ploy.Jeers, Ploys.JeersFor - 0.1), "It takes its time over it.");
                Check.That(Math.Abs(mob.Body.X - x) + Math.Abs(mob.Body.Y - y) < 14, "And hardly moves.");
                Check.That(play.StepUntil(() => mob.Does != Ploy.Jeers, 0.3), "Then it goes on.");
                hit = false;
            }
            Check.That(play.Sounds.Contains(Cues.GoblinLaughs), $"One hears it (seed {seed}).");
        }
        Check.That(laughs >= 8, $"It does so again and again ({laughs}).");
    }

    [Test]
    public static void AWitchMendsWhoeverIsHurtAndMakesTheOthersFurious()
    {
        Play play = InRoom().Stand(3.5, 5.5);
        Mob witch = play.Spawn(Creatures.GoblinWitch, 12.5, 5.5), brute = play.Spawn(Creatures.GoblinBrute, 8.5, 5.5);
        play.Ticks(10);
        double? helpedTo = null;
        bool? mended = null;
        play.Session.Fighting.Helped += (_, other, mends) => (helpedTo, mended) = (other.Health, mends);
        brute.Health = brute.MaxHealth * 0.4;
        double had = brute.Health;
        Check.That(play.StepUntil(() => { play.Player.Health = 100; return witch.State == MobState.Calls; }, 8), "She says something over it.");
        Check.That(play.StepUntil(() => mended != null, 1.2), "And it is done.");
        Check.That(mended == true && Math.Abs(brute.Health - had - Helping.Gives * brute.MaxHealth) < 1e-6, $"It has got a good part of its health back ({brute.Health:0}).");
        brute.Health = brute.MaxHealth;
        mended = null;
        Check.That(play.StepUntil(() => { play.Player.Health = 100; return mended != null; }, 9), "And again.");
        Check.That(mended == false && brute.Fury > 6 && brute.Wild, "With nobody hurt she makes one furious.");
        // Furious it hits harder.
        play = InRoom(2).Stand(8.5, 5.5);
        brute = play.Spawn(Creatures.GoblinBrute, 9.7, 5.5);
        double Harm(double fury)
        {
            double worst = 0;
            for (int tick = 0; tick < 60 * 14; tick++)
            {
                (play.Player.Health, brute.Fury) = (100, fury);
                play.Player.StandAt(8.5 * TS, 5.5 * TS);
                play.Ticks(1);
                worst = Math.Max(worst, 100 - play.Player.Health);
            }
            return worst;
        }
        double calm = Harm(0), furious = Harm(5);
        Check.That(furious > calm * 1.2, $"A good deal harder ({calm:0} and {furious:0}).");
    }

    [Test]
    public static void AHitPutsAWitchOffIt()
    {
        Play play = InRoom().Stand(3.5, 5.5);
        Mob witch = play.Spawn(Creatures.GoblinWitch, 12.5, 5.5), brute = play.Spawn(Creatures.GoblinBrute, 8.5, 5.5);
        bool helped = false;
        play.Session.Fighting.Helped += (_, _, _) => helped = true;
        Check.That(play.StepUntil(() => { play.Player.Health = 100; return witch.State == MobState.Calls && witch.StateTime > 0.3; }, 9), "She has begun.");
        play.Session.Fighting.Land(witch, new Hit(5, 0, 0, play.Player));
        play.Ticks(60);
        Check.That(!helped && brute.Fury <= 0, "And is put off it.");
    }

    [Test]
    public static void AWitchIsSomewhereElseWhenSomebodyComesTooNear()
    {
        var offs = new List<double>();
        for (int seed = 1; seed <= 6; seed++)
        {
            Play play = MannerTests.Broad(seed);
            Mob witch = play.Spawn(Creatures.GoblinWitch, 24, 15.5);
            (double X, double Y)? went = null;
            play.Session.Fighting.Blinked += (mob, x, y) => went = (x, y);
            double Off() => Math.Sqrt(Math.Pow(witch.Body.X - play.Player.Body.X, 2) + Math.Pow(witch.Body.Y - play.Player.Body.Y, 2)) / TS;
            play.Ticks(30);
            Check.That(went == null, "Four tiles off nobody makes her go.");
            play.Player.StandAt(witch.Body.X - 1.6 * TS, witch.Body.Y);
            Check.That(play.StepUntil(() => { play.Player.Health = 100; return witch.State == MobState.Blinks; }, 0.3), "Come near, and she lifts her staff.");
            double had = witch.Health;
            play.Session.Fighting.Land(witch, new Hit(6, 0, 0, play.Player));
            Check.That(witch.Health < had && witch.State == MobState.Blinks, "She can be struck while she does, but that does not keep her.");
            Check.That(play.StepUntil(() => went != null, 0.5), "And she is gone.");
            had = witch.Health;
            Check.That(!play.Session.Fighting.Land(witch, new Hit(6, 0, 0, play.Player)) && witch.Health == had, "While she is nowhere nobody strikes her.");
            play.StepUntil(() => witch.State != MobState.Blinks, 1);
            offs.Add(Off());
            Check.That(Off() is > 3.6 and < 8.2 && Collision.Clear(play.World, play.Player.Body.X, play.Player.Body.Y, witch.Body.X, witch.Body.Y) && !witch.Body.Overlaps(play.World, witch.Body.X, witch.Body.Y), $"Then she is there, {Off():0.0} tiles off, in the open and in their sight.");
            // Not again at once: whoever is quick gets to her.
            went = null;
            play.Player.StandAt(witch.Body.X - 1.2 * TS, witch.Body.Y);
            for (int k = 0; k < 60 * 4; k++)
            {
                play.Player.Health = 100;
                play.Player.StandAt(Math.Clamp(witch.Body.X - 1.2 * TS, 2 * TS, 37 * TS), witch.Body.Y);
                play.Ticks(1);
            }
            Check.That(went == null, "For some seconds she can only walk.");
            Check.That(play.StepUntil(() => { play.Player.Health = 100; play.Player.StandAt(Math.Clamp(witch.Body.X - 1.2 * TS, 2 * TS, 37 * TS), witch.Body.Y); return went != null; }, 4), "And then she is gone again.");
        }
        Check.That(offs.Max() - offs.Min() > 0.3 || offs.Count < 3, "Not always as far.");
    }

    [Test]
    public static void WithNowhereToGoAWitchStays()
    {
        // A cell three tiles by three.
        Play play = new Play(new TextMap(["#######", "##...##", "##.@.##", "##...##", "#######"]), 1);
        Mob witch = play.Spawn(Creatures.GoblinWitch, 4.5, 3.5);
        bool went = false;
        play.Session.Fighting.Blinked += (_, _, _) => went = true;
        for (int k = 0; k < 60 * 6; k++)
        {
            play.Player.Health = 100;
            play.Ticks(1);
        }
        Check.That(!went && witch.Alive && !witch.Airborne && !witch.Body.Overlaps(play.World, witch.Body.X, witch.Body.Y), "There is nowhere she could go, and she does not go into the rock.");
    }

    [Test]
    public static void HerFireGoesAfterThemButTurnsSlowly()
    {
        // (She herself sits walled in, in a corner, so that only what is loosed here flies.)
        Mob Walled(Play play)
        {
            for (int y = 1; y <= 3; y++)
                for (int x = 1; x <= 3; x++)
                    if (x != 2 || y != 2) play.World.SetTile(TileLayer.Wall, x, y, Tiles.StoneWall);
            return play.Spawn(Creatures.GoblinWitch, 2.5, 2.5);
        }
        Play play = MannerTests.Broad();
        Mob witch = Walled(play);
        ShotKind fire = Shots.Named(witch.Kind.Shoots)!;
        // Loosed well past them, it comes round to where they stand.
        play.Session.Flight.Loose(fire, witch, 28 * TS, 15.5 * TS, -1, 0.35);
        double had = play.Player.Health;
        for (int k = 0; k < 60 * fire.Life && play.Player.Health == had; k++)
        {
            play.Player.StandAt(20.5 * TS, 15.5 * TS);
            play.Ticks(1);
        }
        Check.That(play.Player.Health < had, "It has found them.");
        // Aimed right at them, and they step aside as it is nearly there.
        play = MannerTests.Broad();
        witch = Walled(play);
        Shot shot = play.Session.Flight.Loose(fire, witch, 26 * TS, 15.5 * TS, -1, 0);
        had = play.Player.Health;
        double y = 15.5 * TS;
        for (int k = 0; k < 60 * fire.Life && play.Session.Flight.All.Contains(shot); k++)
        {
            if (shot.X - play.Player.Body.X < 1.8 * TS) y += Player.Speed * GameSession.Tick;
            play.Player.StandAt(20.5 * TS, y);
            play.Ticks(1);
        }
        Check.That(play.Player.Health == had, "Whoever steps aside in time is missed.");
    }

    [Test]
    public static void AHornBringsAllThatHearIt()
    {
        var map = new TextMap(
            "####################################",
            "#...............#..................#",
            "#...............#..................#",
            "#@..............#..................#",
            "#...............#..................#",
            "#...............#..................#",
            "####################################");
        Play play = new Play(map).Give(Items.StoneSword);
        Mob runt = play.Spawn(Creatures.GoblinRunt, 9.5, 3.5), near = play.Spawn(Creatures.Goblin, 19.5, 3.5), far = play.Spawn(Creatures.Goblin, 33.5, 3.5), slime = play.Spawn(Creatures.MossSlime, 20.5, 5.0);
        play.Stand(3.5, 3.5);
        Check.That(play.StepUntil(() => runt.State == MobState.Calls, 4), "The runt has seen them, and has its horn out.");
        Check.That(near.State == MobState.Idle, "Behind the rock nobody has seen anything.");
        Check.That(play.StepUntil(() => near.State == MobState.Chase, Helping.HeardAt + 0.1), "It is heard through the rock.");
        Check.That(play.Sounds.Contains(Cues.GoblinHorn), "By the player too.");
        Check.That(far.State == MobState.Idle, "Not as far off as that.");
        Check.That(slime.State == MobState.Idle, "And it is nothing to a slime.");
        // It blows once; and keeps away.
        play.Sounds.Clear();
        double nearest = 99;
        for (int tick = 0; tick < 60 * 12; tick++)
        {
            play.Player.Health = 100;
            play.Ticks(1);
            nearest = Math.Min(nearest, Far(play, runt));
        }
        Check.That(!play.Sounds.Contains(Cues.GoblinHorn), "Once is enough.");
        Check.That(nearest > 3.5, $"It comes no nearer than it has to ({nearest:0.0} tiles).");
        // Struck before it has blown, it has not blown.
        play = new Play(map).Give(Items.StoneSword);
        runt = play.Spawn(Creatures.GoblinRunt, 7.5, 3.5);
        near = play.Spawn(Creatures.Goblin, 19.5, 3.5);
        play.Stand(3.5, 3.5);
        Check.That(play.StepUntil(() => runt.State == MobState.Calls && runt.StateTime > 0.2, 4), "It lifts its horn.");
        play.Session.Fighting.Land(runt, new Hit(500, 0, 0, play.Player));
        play.Ticks(60);
        Check.That(near.State == MobState.Idle, "Nobody comes.");
    }

    [Test]
    public static void ACoalBurnsWhereItComesDown()
    {
        Play play = InRoom().Stand(4.5, 5.5);
        Mob mob = play.Spawn(Creatures.SootGoblin, 10.5, 5.5);
        Check.That(play.StepUntil(() => { play.Player.Health = 100; return play.Session.Fires.All.Count > 0; }, 8), "It burns there.");
        Check.Equal(1, play.Session.Fires.All.Count, "One small fire.");
        Check.That(!play.Session.Fires.All[0].Thrown, "It harms none of them.");
        Check.That(play.StepUntil(() => play.Player.Ails(Ailment.Burns), 8), "Whoever it comes down on burns.");
        Check.That(play.Sounds.Contains("coal.bursts"), "It is heard.");
    }

    [Test]
    public static void ABlowGoesWhereTheyAreAndNotWhereTheyWere()
    {
        // The owner, 31 December 2026, of the skeletons: "Seems like the hit and face the wrong ways too often?" Somebody goes round one all the while: it looks at them, and what it strikes, it strikes on their side.
        foreach (ushort kind in new[] { Creatures.Rattler, Creatures.Candlebones, Creatures.MineGoblin })
        {
            int struck = 0, met = 0, away = 0, ticks = 0;
            for (int seed = 1; seed <= 4; seed++)
            {
                Play play = InRoom(seed).Stand(12.5, 3.9);
                Mob mob = play.Spawn(kind, 12.5, 5.5);
                bool was = false;
                for (int tick = 0; tick < 60 * 14; tick++)
                {
                    // They walk round it, at half their pace, some tile and a third off.
                    double ax = play.Player.Body.X - mob.Body.X, ay = play.Player.Body.Y - mob.Body.Y, off = Math.Sqrt(ax * ax + ay * ay), back = Math.Clamp((1.35 * TS - off) / 8, -1, 1);
                    play.Walk(0.5 * (-ay / off) + 0.5 * back * ax / off, 0.5 * (ax / off) + 0.5 * back * ay / off);
                    play.Player.Health = 100;
                    play.Ticks(1);
                    double dx = play.Player.Body.X - mob.Body.X, dy = play.Player.Body.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
                    (double hx, double hy) = mob.Heading switch { Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), Heading.South => (0.0, 1.0), _ => (0.0, -1.0) };
                    if (mob.State is MobState.Chase or MobState.Attack && mob.Does != Ploy.Flees && tick > 60) { ticks++; if ((dx * hx + dy * hy) / far < 0.3) away++; }
                    bool lands = mob.State == MobState.Attack && !mob.AtIt;
                    if (lands && !was) { struck++; if (play.Player.Health < 100) met++; }
                    was = lands;
                }
            }
            Console.WriteLine($"  somebody walks round a {Creatures.Of(kind).Name}: {met} of {struck} blows meet them; it looks elsewhere {100.0 * away / ticks:0} % of the time");
            Check.That(struck >= 12, $"The {Creatures.Of(kind).Name} strikes again and again ({struck}).");
            Check.That(met >= 0.7 * struck, $"The {Creatures.Of(kind).Name} meets whoever walks round it ({met} of {struck} blows).");
            Check.That(away < 0.1 * ticks, $"The {Creatures.Of(kind).Name} looks at them, but as it turns tail ({away} of {ticks} ticks it looked elsewhere).");
        }
    }

    // ---- what ails somebody ----

    [Test]
    public static void ACinderBatSetsWhoeverItTouchesAlight()
    {
        Play play = InRoom().Stand(6.5, 5.5);
        Mob mob = play.Spawn(Creatures.CinderBat, 9.5, 5.5);
        Check.That(play.StepUntil(() => play.Player.Ails(Ailment.Burns), 15), "It has touched them.");
        play.Session.Mobs.LetGo(mob);
        double had = play.Player.Health, lasts = play.Player.AilsFor(Ailment.Burns);
        Check.That(lasts is > 1.8 and <= 2.0, $"They burn for a while ({lasts:0.0} s).");
        play.Ticks(130);
        double harm = had - play.Player.Health;
        Check.That(!play.Player.Ails(Ailment.Burns), "Then it is out.");
        Check.That(harm is > 7 and < 13, $"It has done them some harm ({harm:0.0}).");
        had = play.Player.Health;
        play.Ticks(60);
        Check.That(play.Player.Health >= had, "And does no more.");
    }

    [Test]
    public static void WaterPutsOutWhoeverBurns()
    {
        var map = new TextMap(
            "############",
            "#@.........#",
            "############");
        Play play = new(map);
        for (int x = 6; x <= 9; x++) play.World.SetTile(TileLayer.Ground, x, 1, Tiles.SeaShallows);
        play.Player.Suffer(Ailment.Burns, 8);
        play.Ticks(30);
        Check.That(play.Player.Ails(Ailment.Burns), "They burn on dry land.");
        play.Walk(1, 0);
        Check.That(play.StepUntil(() => play.Player.Body.X > 6.6 * TS, 4), "They walk into the shallows.");
        play.Ticks(2);
        Check.That(!play.Player.Ails(Ailment.Burns), "And are out.");
        play.Player.Suffer(Ailment.Burns, 8);
        Check.That(!play.Player.Ails(Ailment.Burns), "Nobody is set alight in the water.");
    }

    [Test]
    public static void PoisonNeverTakesTheLastOfAnybody()
    {
        Play play = InRoom().Stand(2.5, 5.5);
        play.Player.Health = 4;
        play.Player.Suffer(Ailment.Poisoned, 10);
        play.Ticks(60 * 11);
        Check.That(play.Player.Alive && play.Player.Health >= Ailments.PoisonLeaves, $"They live ({play.Player.Health:0.0}).");
        Check.That(!play.Player.Ails(Ailment.Poisoned), "And it is out of them.");
        // It is laid on afresh, never on top of itself.
        play.Player.Suffer(Ailment.Poisoned, 5);
        play.Player.Suffer(Ailment.Poisoned, 3);
        Check.Equal(5.0, play.Player.AilsFor(Ailment.Poisoned), "The longer of the two.");
        play.Player.Suffer(Ailment.Poisoned, 60);
        Check.Equal(Ailments.Longest, play.Player.AilsFor(Ailment.Poisoned), "And never longer than so much.");
    }

    [Test]
    public static void WhoeverIsSlowedGoesSlower()
    {
        double Goes(bool slowed)
        {
            Play play = InRoom().Stand(2.5, 5.5);
            if (slowed) play.Player.Suffer(Ailment.Slowed, 5);
            play.Walk(1, 0).Ticks(60);
            return play.Player.Body.X - 2.5 * TS;
        }
        double share = Goes(true) / Goes(false);
        Check.That(Math.Abs(share - Ailments.SlowPace) < 0.03, $"By as much as is said ({share:0.00}).");
    }

    // ---- saved in the middle ----

    [Test]
    public static void AHeapACallAndAFireAreSaved()
    {
        Mob? hexer = null, candle = null;
        SavedOn.Ends("A hexer that calls, a heap that gets up, and somebody who burns", 1, s =>
        {
            (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
            for (int x = -9; x <= 9; x++)
                for (int y = -4; y <= 4; y++)
                {
                    s.World.SetTile(TileLayer.Ground, px + x, py + y, Tiles.EarthGround);
                    s.World.SetTile(TileLayer.Object, px + x, py + y, Tiles.None);
                    s.World.SetTile(TileLayer.Wall, px + x, py + y, Tiles.None);
                }
            hexer = s.Mobs.Spawn(Creatures.Hexbones, s.Player.Body.X + 7 * TS, s.Player.Body.Y);
            Mob one = s.Mobs.Spawn(Creatures.Rattler, s.Player.Body.X + 4 * TS, s.Player.Body.Y - 3 * TS);
            candle = s.Mobs.Spawn(Creatures.Candlebones, s.Player.Body.X - 6 * TS, s.Player.Body.Y);
            for (int k = 0; k < 3; k++) s.Step();
            foreach (Mob mob in new[] { one, candle }) s.Fighting.Land(mob, new Hit(900, 0, 0, s.Player, Breaks: true));
            for (int k = 0; k < 1200 && !(hexer.State == MobState.Calls && hexer.StateTime > 0.5); k++)
            {
                s.Player.Health = 100;
                s.Step();
            }
            s.Player.Suffer(Ailment.Burns, 3);
            s.Player.Suffer(Ailment.Poisoned, 6);
            Check.That(hexer.State == MobState.Calls, "It is in the middle of a call.");
        }, static (_, _) => { }, 900);
    }

    // ---- how they look ----

    [Test]
    public static void EveryOneOfThemIsThereFromEverySideInAllItDoes()
    {
        Check.Equal(74, Kinds.Length, "Four small bats, five of the dead and nine goblins; four more of the dead, three eyes, and eight who have to do with pots; fourteen plants; seven spiders, a hare and a cloud; five wraiths, five ghosts and two dragons of stone; four bats and two goblins of the far lands.");
        var art = new ArtLibrary();
        foreach (ushort kind in Kinds)
        {
            FoePictures pictures = art.Foe(kind);
            bool wide = Creatures.IsHaunt(kind), bat = Creatures.IsBat(kind), small = Creatures.Of(kind).Radius < 0.37, flies = bat || Creatures.IsPeeper(kind);
            // (Whoever fights on two feet is drawn from six: to either side half toward us, and half from behind.)
            (Heading Way, bool Up)[] sides = !Creatures.Of(kind).Manner.Eyes ? [.. Enum.GetValues<Heading>().Select(static way => (way, false))] : [.. Enum.GetValues<Heading>().Select(static way => (way, false)), (Heading.East, true), (Heading.West, true)];
            foreach ((Heading way, bool up) in sides)
                foreach (FoePose pose in Enum.GetValues<FoePose>())
                {
                    Picture picture = pictures.Of(way, pose, up);
                    string which = $"The {Creatures.Of(kind).Name} ({way}{(up ? ", up" : "")}, {pose})";
                    Check.That(picture.Width >= (bat || small ? 6 : 10) && picture.Width <= (bat ? 24 : wide ? 58 : 42) && picture.Height >= 4 && picture.Height <= (bat ? 20 : wide ? 54 : 46), $"{which} is of a size ({picture.Width} by {picture.Height}).");
                    int dark = 0, edge = 0;
                    for (int y = 0; y < picture.Height; y++)
                        for (int x = 0; x < picture.Width; x++)
                        {
                            Rgba c = picture.Colour.GetPixel(x, y);
                            if (c.A == 0) continue;
                            Check.Equal((byte)255, c.A, $"{which} has hard edges.");
                            if (picture.Colour.GetPixel(x - 1, y).A > 0 && picture.Colour.GetPixel(x + 1, y).A > 0 && picture.Colour.GetPixel(x, y - 1).A > 0 && picture.Colour.GetPixel(x, y + 1).A > 0) continue;
                            edge++;
                            if (0.299 * c.R + 0.587 * c.G + 0.114 * c.B < 38) dark++;
                        }
                    Check.That(dark <= 0.15 * edge, $"{which} has no outline ({dark} of {edge} of its edge near black).");
                }
            foreach (FoePose pose in flies ? new[] { FoePose.Fly0, FoePose.Fly1, FoePose.Fly2 } : kind == Creatures.Snapper ? [FoePose.Stand, FoePose.Ready] : [FoePose.Stand, FoePose.Walk0, FoePose.Ready, FoePose.Strike1])
                Check.Equal(sides.Length, sides.Select(side => pictures.Of(side.Way, pose, side.Up)).Distinct().Count(), $"The {Creatures.Of(kind).Name} has {sides.Length} sides ({pose}).");
            if (Creatures.IsBones(kind)) Check.That(pictures.Of(Heading.South, FoePose.Lies) != pictures.Of(Heading.South, FoePose.Out), "A heap with its light on is not one with its light out.");
        }
        Check.That(art.Foe(Creatures.LeafBat).Of(Heading.South, FoePose.Hides) is { Glow: null, Height: < 10 }, "A leaf has no lights in it, and lies flat.");
    }

    // ---- where they come ----

    /// <summary>
    /// The owner, 31 December 2026: "in my play test 90% of what I met was slimes and beetles". Somebody stands about in the first caves and in either land for a good while, at several places; whoever has come is let go every half minute, so that the next may come.
    /// </summary>
    [Test]
    public static void WhoComesIsOfManySorts()
    {
        // (SANDBOX_MEASURE=1 counts for longer.)
        bool long_ = Environment.GetEnvironmentVariable("SANDBOX_MEASURE") == "1";
        (int seeds, int places, int halves) = long_ ? (3, 4, 24) : (1, 3, 10);
        foreach (string land in new[] { "hollows", "mossdeep", "cinderways" })
        {
            var came = new SortedDictionary<string, int>();
            for (int seed = 1; seed <= seeds; seed++)
            {
                GameSession s = NewGame.Start(seed);
                Plan plan = s.Generation.Plan!;
                // Some of them come only once a while has gone by.
                s.Spawning.Quiet = true;
                for (int tick = 0; tick < 600 * 60; tick++) s.Step();
                s.Spawning.Quiet = false;
                var random = new Mulberry32(seed * 77);
                for (int place = 0; place < places; place++)
                {
                    // Somewhere on that land's own ground, well off from home for the first caves.
                    (double X, double Y)? at = null;
                    for (int tries = 0; tries < 4000 && at == null; tries++)
                    {
                        double turn = random.Next() * 2 * Math.PI, far = land == "hollows" ? 56 + random.Next() * 26 : 150 + random.Next() * 150;
                        if (ChunkGen.OpenNear(plan, plan.Rules.IndexOf(land), (int)(far * Math.Cos(turn)), (int)(far * Math.Sin(turn)), 5, 60) is { } open) at = ((open.X + 0.5) * TS, (open.Y + 0.5) * TS);
                    }
                    if (at is not { } there) continue;
                    s.Player.StandAt(there.X, there.Y);
                    for (int half = 0; half < halves; half++)
                    {
                        for (int tick = 0; tick < 1800; tick++)
                        {
                            (s.Player.Health, s.Player.SafeFor) = (100, 1);
                            s.Player.StandAt(there.X, there.Y);
                            s.Step();
                        }
                        foreach (Mob mob in s.Mobs.All.Where(m => m.Roaming).ToList())
                        {
                            if (!mob.Kind.Critter) came[mob.Kind.Name] = came.GetValueOrDefault(mob.Kind.Name) + 1;
                            s.Mobs.LetGo(mob);
                        }
                    }
                }
            }
            int all = came.Values.Sum(), old = came.Where(c => c.Key.Contains("slime") || c.Key.EndsWith("back")).Sum(c => c.Value);
            Console.WriteLine($"  {land}: {all} came, {100.0 * old / Math.Max(1, all):0} % of them slimes and beetles; {string.Join(", ", came.OrderByDescending(c => c.Value).Select(c => $"{c.Key} {c.Value}"))}");
            Check.That(all > 40, $"Somebody comes in {land} ({all}).");
            Check.That(old < 0.6 * all, $"In {land} there are others than slimes and beetles ({old} of {all}).");
        }
    }

    [Test]
    public static void EachComesSomewhereAndAHexerNeverAlone()
    {
        // (A chief sits in its camp and comes nowhere of itself; and who lives in the pots comes out of them.)
        foreach (ushort kind in Kinds.Where(k => k is not Creatures.GoblinChief && !Creatures.IsPotling(k)))
        {
            string name = Creatures.Of(kind).Name;
            SpawnRule[] lines = [.. Spawns.All.Where(l => l.Creature == name || l.With == name || l.Last == name)];
            Check.That(lines.Length > 0, $"The {name} comes somewhere.");
            foreach (SpawnRule line in lines) Check.That(line.After > 0 || line.Biome != "hollows", $"The {name} leaves the first minutes alone.");
        }
        foreach (SpawnRule line in Spawns.All.Where(l => l.Creature == "hexbones"))
            Check.That(line.With == "rattler" && line.WithLeast >= 1 && line.Cap == 1, "A hexer has somebody with it, and there is one of them about at a time.");
    }
}
