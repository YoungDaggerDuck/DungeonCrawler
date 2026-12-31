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
            (double wx, double wy) = way switch { Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), Heading.South => (0.0, 1.0), _ => (0.0, -1.0) };
            foreach ((string from, double turn, bool stops) in new[] { ("in front", 0.0, true), ("a little to one side of its front", 0.7, true), ("one side", Math.PI / 2, false), ("the other side", -Math.PI / 2, false), ("behind", Math.PI, false) })
            {
                Play play = InRoom();
                (double cx, double cy) = (12.5, 5.5);
                (double ax, double ay) = (wx * Math.Cos(turn) - wy * Math.Sin(turn), wx * Math.Sin(turn) + wy * Math.Cos(turn));
                Mob guard = Facing(play, cx, cy, way);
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
        BlowKind blow = Blows.Named(mob.Kind.Blow)!;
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
    public static void EveryOneOfThemIsThereFromFourSidesInAllItDoes()
    {
        Check.Equal(9, Kinds.Length, "Four small bats and five of the dead.");
        var art = new ArtLibrary();
        foreach (ushort kind in Kinds)
        {
            FoePictures pictures = art.Foe(kind);
            bool bat = Creatures.IsBat(kind);
            foreach (Heading way in Enum.GetValues<Heading>())
                foreach (FoePose pose in Enum.GetValues<FoePose>())
                {
                    Picture picture = pictures.Of(way, pose);
                    string which = $"The {Creatures.Of(kind).Name} ({way}, {pose})";
                    Check.That(picture.Width >= (bat ? 6 : 11) && picture.Width <= (bat ? 24 : 42) && picture.Height >= 4 && picture.Height <= (bat ? 20 : 42), $"{which} is of a size ({picture.Width} by {picture.Height}).");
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
            foreach (FoePose pose in bat ? new[] { FoePose.Fly0, FoePose.Fly1, FoePose.Fly2 } : [FoePose.Stand, FoePose.Walk0, FoePose.Ready, FoePose.Strike1])
                Check.Equal(4, Enum.GetValues<Heading>().Select(way => pictures.Of(way, pose)).Distinct().Count(), $"The {Creatures.Of(kind).Name} has four sides ({pose}).");
            if (!bat) Check.That(pictures.Of(Heading.South, FoePose.Lies) != pictures.Of(Heading.South, FoePose.Out), "A heap with its light on is not one with its light out.");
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
        foreach (ushort kind in Kinds)
        {
            string name = Creatures.Of(kind).Name;
            SpawnRule[] lines = [.. Spawns.All.Where(l => l.Creature == name)];
            Check.That(lines.Length > 0, $"The {name} comes somewhere.");
            foreach (SpawnRule line in lines) Check.That(line.After > 0 || line.Biome != "hollows", $"The {name} leaves the first minutes alone.");
        }
        foreach (SpawnRule line in Spawns.All.Where(l => l.Creature == "hexbones"))
            Check.That(line.With == "rattler" && line.WithLeast >= 1 && line.Cap == 1, "A hexer has somebody with it, and there is one of them about at a time.");
    }
}
