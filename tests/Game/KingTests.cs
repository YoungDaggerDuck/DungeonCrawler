// The Stranger's second form (decision 0152), by the rules alone: that it is not over when it seems so, and that each of his new tricks can be got out of by whoever does the one thing it asks for, and hurts whoever does not. How hard all of it is together DareTests measures.

using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class KingTests
{
    const int TS = World.TS;

    // The hall in the fight, he about to do one of his tricks: a part of the fight, and which in its row.
    static (Play Play, DareState Fight) About(int part, int turn, int seed = 1)
    {
        (Play play, TavernState st) = DareTests.Evening(seed);
        DareTests.SitDown(play);
        Check.That(play.StepUntil(() => play.Session.Dare.State is { Act: DareAct.Hovers }, 12), "He gets up.");
        DareState now = play.Session.Dare.State!;
        (now.Part, now.Turn, now.Act, now.For, now.Rest) = (part, turn, DareAct.Hovers, 9, 0.1);
        (now.Him.Line, now.Him.Health) = (Dare.LeftAfter(part), Dare.LeftAfter(part) + Dare.HoldsIn(part));
        now.Him.StandAt((st.X + 31) * TS, (st.Y + 15) * TS);
        play.Player.StandAt((st.X + 33.5) * TS, (st.Y + 17.4) * TS);
        play.Player.Mend(999);
        return (play, now);
    }

    static readonly TavernMap map = new();

    static double Hurt(Play play, double before) => before - play.Player.Health;

    [Test]
    public static void WhenItLooksAsIfItWereOverItIsNot()
    {
        (Play play, DareState now) = About(Dare.Crowned - 1, 1);
        TavernState st = play.Session.Tavern.State!;
        var told = new List<DareMoment>();
        play.Session.Dare.Told += (moment, _, _) => told.Add(moment);
        now.Him.Health = now.Him.Line;
        play.Step(0.1);
        Check.Equal(DareAct.Falters, now.Act, "He goes down.");
        Check.That(!Dare.IsCrowned(now) && st.You.CheersFor <= 0 && st.Dared == 0, "Nobody cheers yet.");
        double health = play.Player.Health;
        play.Player.StandAt(now.Him.Body.X + 26, now.Him.Body.Y + 4);
        Check.That(play.StepUntil(() => now.Act == DareAct.Crowns, 4), "The candles go out.");
        Check.That(play.StepUntil(() => Dare.IsCrowned(now), 4), "And he gets up as what he is.");
        play.Step(0.4);
        double dx = play.Player.Body.X - now.Him.Body.X, dy = play.Player.Body.Y - now.Him.Body.Y;
        Check.That(Math.Sqrt(dx * dx + dy * dy) > 40 && play.Player.Health >= health, $"Whoever stood beside him is thrown back ({Math.Sqrt(dx * dx + dy * dy):0} pixels), and not hurt.");
        Check.That(play.StepUntil(() => now.Part == Dare.Crowned, 4), "It goes on.");
        Check.That(now.Him.Health > now.Him.Line && Math.Abs(now.Him.Health - Dare.HoldsIn(3) - Dare.HoldsIn(4)) < 0.01, $"He holds two parts more ({now.Him.Health:0}).");
        Check.That(told.Contains(DareMoment.Falters) && told.Contains(DareMoment.Darkens) && told.Contains(DareMoment.Crowned) && !told.Contains(DareMoment.Yields), "And he has not given in.");
    }

    [Test]
    public static void TheWhirlwindThrowsOutWhoeverIsInItAndDrawsInWhoeverIsNear()
    {
        foreach (int part in (ReadOnlySpan<int>)[3, 4])
        {
            (Play play, DareState now) = About(part, part == 3 ? 0 : 2);
            Check.That(play.StepUntil(() => now.Act == DareAct.Winds, 5), "He folds his wings about him.");
            // While he winds himself up it does nothing to anybody; and one can still get at him.
            (double x, double y) = Roomy(play, now, 20);
            play.Player.StandAt(x, y);
            double before = play.Player.Health, begun = play.Session.Clock;
            Check.That(play.Session.Dare.Foe(play.Player.Body.X, play.Player.Body.Y) != null, "He can be struck as he does.");
            Check.That(play.StepUntil(() => now.Act == DareAct.Whirls, 3), "And whirls.");
            Check.That(play.Session.Clock - begun > 0.6 && play.Player.Health == before, $"There is time to get away ({play.Session.Clock - begun:0.00} s).");
            Check.That(play.Session.Dare.Foe(play.Player.Body.X, play.Player.Body.Y) == null, "Nothing strikes him in there.");
            (x, y) = Roomy(play, now, 20);
            play.Player.StandAt(x, y);
            play.Step(0.1);
            Check.That(before - play.Player.Health > 0.5 * Dare.WhirlHarm, $"Whoever stays is struck ({before - play.Player.Health:0}).");
            play.Step(0.25);
            Check.That(Far(play, now) > Dare.WhirlReach, $"And thrown out ({Far(play, now):0} pixels).");
            // Standing still one is drawn in; walking away one gets away.
            now.Quills.Clear();
            now.Landed = false;
            (x, y) = Roomy(play, now, 56);
            play.Player.StandAt(x, y);
            double off = Far(play, now);
            (double hx, double hy) = (now.Him.Body.X, now.Him.Body.Y);
            for (int k = 0; k < 30; k++)
            {
                now.Him.StandAt(hx, hy);
                play.Step(GameSession.Tick);
                now.Quills.Clear();
            }
            Check.That(Far(play, now) < off - 5, $"The wind draws ({off:0} to {Far(play, now):0} pixels).");
            (double wx, double wy) = (play.Player.Body.X - now.Him.Body.X, play.Player.Body.Y - now.Him.Body.Y);
            double least = off = Far(play, now);
            play.Walk(wx / off, wy / off);
            for (int k = 0; k < 24 && now.Act == DareAct.Whirls; k++)
            {
                play.Step(GameSession.Tick);
                now.Quills.Clear();
                least = Math.Min(least, Far(play, now));
            }
            play.Walk(0, 0);
            Check.That(Far(play, now) > off + 4 && least > off - 3, $"Whoever walks away gets away ({off:0} to {Far(play, now):0} pixels).");
            Check.That(play.StepUntil(() => now.Act == DareAct.Reels, 5), "It lets go of him.");
            Check.That(now.Quills.TrueForAll(static q => q.Act != QuillAct.Comes), "No feather of it comes home.");
            begun = play.Session.Clock;
            Check.That(play.Session.Dare.Foe(play.Player.Body.X, play.Player.Body.Y) != null, "He can be struck.");
            Check.That(play.StepUntil(() => now.Act == DareAct.Hovers, 3) && play.Session.Clock - begun > 1.2, $"He is giddy for a good while ({play.Session.Clock - begun:0.0} s).");
        }

        static double Far(Play play, DareState now) => Math.Sqrt((play.Player.Body.X - now.Him.Body.X) * (play.Player.Body.X - now.Him.Body.X) + (play.Player.Body.Y - now.Him.Body.Y) * (play.Player.Body.Y - now.Him.Body.Y));

        // A place so far from him with nothing in the way, towards him and away from him.
        static (double X, double Y) Roomy(Play play, DareState now, double at)
        {
            Body body = play.Player.Body;
            for (int k = 0; k < 32; k++)
            {
                (double wx, double wy) = (Math.Cos(k * Math.PI / 16), Math.Sin(k * Math.PI / 16));
                bool clear = true;
                for (double far = Math.Min(at, 34); far <= 92 && clear; far += 4) clear = !body.Overlaps(play.World, now.Him.Body.X + wx * far, now.Him.Body.Y + wy * far) && play.Session.Tavern.InHall(now.Him.Body.X + wx * far, now.Him.Body.Y + wy * far, -4);
                if (clear) return (now.Him.Body.X + wx * at, now.Him.Body.Y + wy * at);
            }
            throw new CheckFailedException("There is no way free from him in the hall.");
        }
    }

    [Test]
    public static void BetweenTheArmsOfTheWhirlwindThereIsRoom()
    {
        // From anywhere about him one can keep out of the way of all the feathers it flings: whoever goes a step to the side in time is not struck.
        (Play play, DareState now) = About(4, 2);
        Check.That(play.StepUntil(() => now.Act == DareAct.Whirls, 6), "He whirls.");
        var quills = new List<(double At, double Turn)>();
        double begun = play.Session.Clock;
        int many = 0;
        play.Player.StandAt(now.Him.Body.X + 200, now.Him.Body.Y);
        while (now.Act == DareAct.Whirls)
        {
            play.Step(GameSession.Tick);
            foreach (Quill q in now.Quills)
                if (q.For <= 0.001 || q.For < GameSession.Tick * 1.5) quills.Add((play.Session.Clock - begun, Math.Atan2(q.WayY, q.WayX)));
            many = Math.Max(many, now.Quills.Count);
        }
        Check.That(quills.Count > 24 && many < 40, $"There are many of them ({quills.Count}), and never too many at once ({many}).");
        // Of any three that come after one another two leave a gap that is twice as broad as somebody, at the distance one fights at.
        foreach ((double at, double turn) in quills)
        {
            double nearest = double.MaxValue;
            foreach ((double other, double way) in quills)
                if (other != at && Math.Abs(other - at) < 0.30) nearest = Math.Min(nearest, Math.Abs(Math.IEEERemainder(way - turn, Math.Tau)));
            Check.That(nearest * 60 > 18, $"Two that follow each other are {nearest * 60:0} pixels apart where one stands.");
        }
    }

    [Test]
    public static void ArrowsAreBlownOutOfTheWhirlwind()
    {
        (Play play, DareState now) = About(3, 0);
        play.Give(Items.WoodBow).Hold(Items.WoodBow);
        Check.That(play.StepUntil(() => now.Act == DareAct.Whirls && now.For > 0.2, 6), "He whirls.");
        double health = now.Him.Health;
        for (int k = 0; k < 100 && now.Act == DareAct.Whirls; k++)
        {
            now.Quills.Clear();
            play.Player.StandAt(now.Him.Body.X + 70, now.Him.Body.Y);
            (play.Session.Input.AimX, play.Session.Input.AimY) = (now.Him.Body.X, now.Him.Body.Y - 20);
            play.Use(true).Step(GameSession.Tick);
        }
        play.Use(false);
        Check.Equal(health, now.Him.Health, "No arrow comes through to him.");
    }

    [Test]
    public static void WhatHeWritesIsSeenBeforeAndBurnsAfter()
    {
        (Play play, DareState now) = About(3, 1);
        Check.That(play.StepUntil(() => Dare.Plans(now), 5), "What he is about to write is seen.");
        Stroke plan = play.Session.Dare.Planned(now);
        Check.That(play.StepUntil(() => now.Act == DareAct.Writes, 2), "He writes it.");
        Stroke stroke = now.Strokes[^1];
        for (int k = 0; k <= 4; k++)
        {
            ((double ax, double ay), (double bx, double by)) = (plan.At(k / 4.0), stroke.At(k / 4.0));
            Check.That(Math.Abs(ax - bx) + Math.Abs(ay - by) < 9, $"It is written where it was seen ({ax - bx:0.0}, {ay - by:0.0} off at {k / 4.0:0.00}).");
        }
        // Wet it does nothing; burning it does.
        (now.Turn, now.Again) = (7, 1);
        Check.That(play.StepUntil(() => stroke.For > Dare.WritesFor + 0.1, 3), "It is written.");
        (double x, double y) = stroke.At(0.5);
        now.Act = DareAct.Waits;
        now.For = 0;
        now.Him.StandAt(x + 60, y - 60);
        play.Player.StandAt(x, y);
        double before = play.Player.Health;
        play.Player.SafeFor = 0;
        play.StepUntil(() => stroke.For > Dare.WritesFor + Dare.InkDries - 0.05, 2);
        Check.Equal(before, play.Player.Health, "Ink is wet, and that is all.");
        now.Act = DareAct.Waits;
        play.Player.StandAt(x, y);
        play.StepUntil(() => stroke.For > Dare.WritesFor + Dare.InkDries + Dare.InkRuns, 2);
        Check.That(play.Player.Health < before, "Then it burns.");
        Check.That(play.StepUntil(() => now.Strokes.Count == 0, 4), "And is out.");
    }

    [Test]
    public static void ThePoolIsOutrunAndNotWaitedFor()
    {
        (Play play, DareState now) = About(3, 2);
        Check.That(play.StepUntil(() => now.Act == DareAct.Creeps, 5), "He is in the floor.");
        Check.That(play.Session.Dare.Foe(play.Player.Body.X, play.Player.Body.Y) == null, "There is nobody to strike.");
        double before = play.Player.Health;
        Check.That(play.StepUntil(() => now.Act == DareAct.Erupts, 6), "He bursts out of it.");
        Check.That(play.Player.Health < before, "Whoever stood and waited is thrown.");

        (play, now) = About(3, 2);
        Check.That(play.StepUntil(() => now.Act == DareAct.Boils, 9), "It boils.");
        before = play.Player.Health;
        play.Player.StandAt(now.Him.Body.X + Dare.BurstReach + 12, now.Him.Body.Y);
        Check.That(play.StepUntil(() => now.Act == DareAct.Spent, 3), "And he is out, with nothing left in his wings.");
        Check.Equal(before, play.Player.Health, "Whoever went on is not.");
    }

    [Test]
    public static void ARowOfRavensHasAGapThatCanBeReached()
    {
        (Play play, DareState now) = About(1, 2);
        TavernState st = play.Session.Tavern.State!;
        int seen = 0;
        double before = play.Player.Health;
        foreach ((double x, double y) in ((double, double)[])[(33.5, 17.4), (30, 11.5), (24.6, 13.4), (38.6, 12.6), (30.6, 18.3)])
        {
            now.Ravens.Clear();
            (now.Part, now.Turn, now.Act, now.For, now.Again) = (1, 2, DareAct.Hovers, 9, 0);
            if (!TavernMap.WalksAt(x * TS, y * TS)) continue;
            play.Player.StandAt((st.X + x) * TS, (st.Y + y) * TS);
            Check.That(play.StepUntil(() => now.Ravens.Exists(static r => r.Act == RavenAct.Abreast), 6), "They gather.");
            // (A row goes from one wall to the other, and the gap may be at either end of it.)
            double[] rows = [129.5, .. now.Ravens.Select(r => r.Body.Y - st.Y * TS).Order(), 317];
            double gap = 0, open = 0;
            for (int k = 1; k < rows.Length; k++)
                if (rows[k] - rows[k - 1] > gap) (gap, open) = (rows[k] - rows[k - 1], (rows[k] + rows[k - 1]) / 2);
            Check.That(gap > 1.6 * Dare.LineOpen, $"There is a gap ({gap:0} pixels).");
            // Whoever stands in it is not touched, wherever in the hall they are.
            int row = (int)(open / TS), column = Enumerable.Range(21, 20).OrderBy(c => Math.Abs(c - x)).First(c => TavernMap.Walks(c, row));
            ushort[] far = map.From((int)x, (int)y);
            Check.That(far[row * TavernMap.Wide + column] < 10 * 9, $"And one can get there from ({x}, {y}): {far[row * TavernMap.Wide + column] / 10.0:0.0} tiles.");
            play.Player.StandAt((st.X + column + 0.5) * TS, st.Y * TS + open);
            now.Act = DareAct.Waits;
            now.Him.StandAt((st.X + 24) * TS, (st.Y + 11) * TS);
            for (int k = 0; k < 60 * 7 && now.Ravens.Count > 0; k++)
            {
                (now.Act, now.For) = (DareAct.Looses, 0);
                play.Step(GameSession.Tick);
            }
            Check.Equal(0, now.Ravens.Count, "They are gone at the other side.");
            Check.Equal(before, play.Player.Health, $"In the gap nobody is touched (from {x}, {y}).");
            seen++;
        }
        Check.That(seen >= 3, "From several places.");
    }

    [Test]
    public static void NoFeatherFallsInALane()
    {
        (Play play, DareState now) = About(4, 3);
        TavernState st = play.Session.Tavern.State!;
        int showers = 0, reached = 0, places = 0;
        // From everywhere in the hall where one can stand there is a lane near enough.
        for (int ty = 10; ty <= 18; ty++)
            for (int tx = 23; tx <= 39; tx++)
            {
                if (!TavernMap.Walks(tx, ty)) continue;
                places++;
                (now.Act, now.Again, now.Rest, now.Shower, now.ShowerFor, now.Storm) = (DareAct.Rains, 2, 0, -1, 0, false);
                play.Player.StandAt((st.X + tx + 0.5) * TS, (st.Y + ty + 0.5) * TS);
                play.Step(GameSession.Tick);
                Check.That(now.Shower >= 0, "Feathers are on their way.");
                ushort[] far = map.From(tx, ty);
                int nearest = int.MaxValue, laneX = tx, laneY = ty;
                for (int y = ty - 3; y <= ty + 3; y++)
                    for (int x = tx - 3; x <= tx + 3; x++)
                        if (!Dare.Falls(now.Shower, x, y) && TavernMap.Walks(x, y) && far[y * TavernMap.Wide + x] < nearest) (nearest, laneX, laneY) = (far[y * TavernMap.Wide + x], x, y);
                double can = Player.Speed * (Dare.ShowerFalls - 0.3) / TS * 10;
                if (nearest <= can) reached++;
                // In it nobody is hurt; and where they stood they would have been.
                if (places % 9 != 0 || nearest == int.MaxValue) continue;
                bool under = Dare.Falls(now.Shower, tx, ty);
                double before = play.Player.Health;
                play.Player.SafeFor = 0;
                play.Player.StandAt((st.X + laneX + 0.5) * TS, (st.Y + laneY + 0.5) * TS);
                play.StepUntil(() => now.Shower < 0, 3);
                Check.Equal(before, play.Player.Health, $"In a lane nobody is hurt ({laneX}, {laneY}).");
                (now.Act, now.Again, now.Rest) = (DareAct.Rains, 2, 0);
                play.Player.StandAt((st.X + tx + 0.5) * TS, (st.Y + ty + 0.5) * TS);
                play.Player.SafeFor = 0;
                if (under)
                {
                    play.Step(GameSession.Tick);
                    if (Dare.Falls(now.Shower, tx, ty))
                    {
                        play.StepUntil(() => now.Shower < 0, 3);
                        Check.That(play.Player.Health < before, "Under the feathers somebody is.");
                    }
                    play.Player.Mend(999);
                }
                showers++;
            }
        Check.That(places > 60 && showers > 5 && reached >= places * 97 / 100, $"From nearly everywhere in the hall a lane can be reached ({reached} of {places}).");
    }

    [Test]
    public static void OneOfTheThreeIsHim()
    {
        (Play play, DareState now) = About(4, 0);
        Check.That(play.StepUntil(() => now.Act == DareAct.Splits, 5), "He is three.");
        Check.Equal(3, now.Shades.Count, "Three.");
        Check.That(play.Session.Dare.Foe(play.Player.Body.X, play.Player.Body.Y) == null, "None of them can be struck.");
        double before = play.Player.Health;
        // Each goes where they stood when it stopped looking: whoever has gone aside by then is not met.
        int was = -1;
        while (now.Act == DareAct.Splits)
        {
            Shade? next = now.Shades.Find(static e => !e.Gone);
            double goes = Dare.ThriceWaits + Dare.ThriceEvery * (next?.Number ?? 2);
            if (next != null && next.Number != was && now.For > goes - Dare.ThriceStops + 0.04)
            {
                was = next.Number;
                TavernState st = play.Session.Tavern.State!;
                (double sx, double sy) = (-next.WayY, next.WayX);
                double x = play.Player.Body.X + sx * 40, y = play.Player.Body.Y + sy * 40;
                play.Player.StandAt(x, y);
            }
            play.Step(GameSession.Tick);
        }
        Check.Equal(before, play.Player.Health, "Aside each time, nobody is hurt.");
        Check.Equal(DareAct.Spent, now.Act, "And the last of them is he, with nothing left in his wings.");
        Check.That(play.Session.Dare.Foe(play.Player.Body.X, play.Player.Body.Y) == now.Him, "He can be struck.");
    }
}
