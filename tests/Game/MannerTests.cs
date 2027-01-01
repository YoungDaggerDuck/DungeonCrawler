// How creatures bear themselves in a fight (decision 0171): they keep apart, take turns, go round, come in from every side and get away again, never twice the same; and each kind is somebody: the stoneback shuts itself up, platebacks run as one of them falls, a hornback wheels round, a puddle slime lies down again, an ember slime rings one in with fire, a bone slime keeps off.
// Their ways are drawn, too, for the eye: build/shots/manners/<kind>.png, the way each of three goes about somebody who stands still, for twelve seconds, with a mark at every blow.

using Engine;
using Engine.Graphics;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class MannerTests
{
    const int TS = World.TS;

    static readonly ushort[] Kinds = [.. Creatures.All.Where(c => c.Manner.Thinks).Select(c => c.Id)];

    // A cave broad enough to go about in: 40 tiles by 30, the player in the middle, who is mended each tick and stands.
    internal static Play Broad(int seed = 1)
    {
        string[] rows = [.. Enumerable.Range(0, 30).Select(y => new string([.. Enumerable.Range(0, 40).Select(x => x is 0 or 39 || y is 0 or 29 ? '#' : x == 20 && y == 15 ? '@' : '.')]))];
        return new Play(new TextMap(rows), seed);
    }

    static double Far(Being a, Being b) => Math.Sqrt((a.Body.X - b.Body.X) * (a.Body.X - b.Body.X) + (a.Body.Y - b.Body.Y) * (a.Body.Y - b.Body.Y)) / TS;

    static void Mend(Play play) { play.Player.Health = play.Player.MaxHealth; play.Stand(20.5, 15.5); }

    [Test]
    public static void TheirWaysAreDrawn()
    {
        foreach (ushort kind in Kinds)
        {
            Play play = Broad();
            bool waits = Creatures.Of(kind).Hides;
            Mob[] three = waits ? [play.Spawn(kind, 22.2, 15), play.Spawn(kind, 20, 17.4), play.Spawn(kind, 18.6, 14.6)] : [play.Spawn(kind, 26.5, 15), play.Spawn(kind, 26, 17), play.Spawn(kind, 14, 13)];
            const int scale = 4;
            var sheet = new PixelCanvas(40 * TS * scale / 2, 30 * TS * scale / 2);
            sheet.Fill(Rgba.Hex("#2a2834"));
            Rgba[] tones = [Rgba.Hex("#7fd6a0"), Rgba.Hex("#f0b060"), Rgba.Hex("#8aa8ff")];
            void Dot(double x, double y, Rgba c, int big) { for (int j = -big; j <= big; j++) for (int i = -big; i <= big; i++) sheet.SetPixel((int)(x * scale / 2) + i, (int)(y * scale / 2) + j, c); }
            Dot(20.5 * TS, 15.5 * TS, Rgba.Hex("#ffffff"), 3);
            var was = new MobState[3];
            for (int tick = 0; tick < 12 * 60; tick++)
            {
                Mend(play);
                play.Ticks(1);
                for (int k = 0; k < 3; k++)
                {
                    if (!three[k].Alive) continue;
                    double u = tick / 720.0;
                    Dot(three[k].Body.X, three[k].Body.Y, Rgba.Lerp(Rgba.Hex("#3c3a48"), tones[k], 60 + (int)(196 * u)), 0);
                    if (three[k].State == MobState.Attack && was[k] != MobState.Attack) Dot(three[k].Body.X, three[k].Body.Y, tones[k], 2);
                    was[k] = three[k].State;
                }
            }
            Repo.SaveShot($"manners/{Creatures.Of(kind).Name}.png", sheet);
        }
    }

    // The way from one to another as a share of the whole way round, from 0 to 1.
    static double Round(Being of, Being about) => (Math.Atan2(of.Body.Y - about.Body.Y, of.Body.X - about.Body.X) / Math.PI + 1) / 2;

    [Test]
    public static void TheyKeepApart()
    {
        // Six of a kind, all of them come from one side, on top of each other.
        foreach (ushort kind in new[] { Creatures.Mossback, Creatures.Cinderback, Creatures.Plateback, Creatures.Hornback, Creatures.MossSlime, Creatures.PetalSlime })
        {
            Play play = Broad(3);
            Mob[] six = [.. Enumerable.Range(0, 6).Select(k => play.Spawn(kind, 27 + 0.1 * k, 15))];
            int over = 0, pairs = 0;
            for (int tick = 0; tick < 12 * 60; tick++)
            {
                Mend(play);
                play.Ticks(1);
                if (tick < 90) continue;
                for (int a = 0; a < 6; a++)
                    for (int b = a + 1; b < 6; b++)
                    {
                        // (One at its blow goes where that takes it.)
                        if (six[a].State == MobState.Attack || six[b].State == MobState.Attack) continue;
                        pairs++;
                        if (Far(six[a], six[b]) * TS < 0.75 * (six[a].HurtRadius + six[b].HurtRadius)) over++;
                    }
            }
            Check.That(over < 0.03 * pairs, $"Six of the {Creatures.Of(kind).Name} do not lie on top of each other ({100.0 * over / pairs:0.0} % of the time, two of them).");
        }
    }

    [Test]
    public static void TheyTakeTurnsAndEachHasItsOwn()
    {
        foreach (ushort kind in new[] { Creatures.Mossback, Creatures.Plateback, Creatures.Emberback, Creatures.MossSlime })
        {
            Play play = Broad(2);
            Mob[] seven = [.. Enumerable.Range(0, 7).Select(k => play.Spawn(kind, 15.5 + 1.6 * k, k % 2 == 0 ? 11.5 : 19))];
            var had = new HashSet<int>();
            int most = 0;
            for (int tick = 0; tick < 25 * 60; tick++)
            {
                Mend(play);
                play.Ticks(1);
                int now = seven.Count(m => m.State == MobState.Attack && !m.Strikes.Equals(default) && (m.WindingUp || Charge.Running(m)));
                most = Math.Max(most, now);
                foreach (Mob mob in seven) if (mob.State == MobState.Attack) had.Add(mob.Id);
            }
            int may = Math.Min(Crowd.Together, Creatures.Of(kind).Manner.AtOnce);
            Check.That(most <= may && most > 0, $"Of seven {Creatures.Of(kind).Name}s no more than {may} are at a blow at once ({most}).");
            Check.Equal(7, had.Count, $"And each {Creatures.Of(kind).Name} has had its turn.");
        }
    }

    [Test]
    public static void TheyGoRoundAndComeInFromEverySide()
    {
        foreach (ushort kind in new[] { Creatures.Mossback, Creatures.Cinderback, Creatures.Plateback, Creatures.Emberback, Creatures.Hornback, Creatures.Scorchback, Creatures.MossSlime, Creatures.SmallPetalSlime })
        {
            string it = $"The {Creatures.Of(kind).Name}";
            var eighths = new int[8];
            double swept = 0;
            var offs = new List<double>();
            var waits = new List<double>();
            for (int seed = 1; seed <= 6; seed++)
            {
                Play play = Broad(seed);
                Mob mob = play.Spawn(kind, 20.5 + 5 * Math.Cos(seed), 15.5 + 5 * Math.Sin(seed));
                double was = Round(mob, play.Player), off = 0, last = 0;
                MobState before = mob.State;
                for (int tick = 0; tick < 40 * 60; tick++)
                {
                    Mend(play);
                    play.Ticks(1);
                    double now = Round(mob, play.Player), step = Math.Abs(now - was);
                    swept += Math.Min(step, 1 - step);
                    was = now;
                    if (mob.State != MobState.Attack) off = Math.Max(off, Far(mob, play.Player));
                    if (mob.State == MobState.Attack && before != MobState.Attack)
                    {
                        eighths[(int)(Round(mob, play.Player) * 8) & 7]++;
                        if (last > 0) { offs.Add(off); waits.Add(play.Session.Clock - last); }
                        (off, last) = (0, play.Session.Clock);
                    }
                    before = mob.State;
                }
            }
            double Spread(List<double> of) { double mean = of.Average(); return Math.Sqrt(of.Average(v => (v - mean) * (v - mean))); }
            Check.That(swept > 6, $"{it} goes round whoever it is after ({swept:0.0} times in four minutes).");
            Check.That(eighths.All(n => n > 0), $"{it} strikes from every side ({string.Join(" ", eighths)}).");
            Check.That(offs.Count > 30 && Spread(offs) > 0.25, $"{it} is never as far off twice between its blows ({offs.Average():0.0} tiles, give or take {Spread(offs):0.00}).");
            Check.That(Spread(waits) > 0.3, $"Nor does {it} wait as long twice ({waits.Average():0.0} s, give or take {Spread(waits):0.00}).");
        }
    }

    /// <summary>
    /// How often one of a kind looks somewhere else than at whoever it fights, in seconds of a fight, and for how long at a stretch at the most: more than 53 degrees aside of them, by the way it is seen to look (Mob.LooksAlong). Somebody goes for it with a sword, and every other few seconds only walks about it.
    /// </summary>
    internal static (double Share, double Longest) LooksElsewhere(ushort kind)
    {
        int all = 0, off = 0;
        double longest = 0;
        for (int seed = 1; seed <= 4; seed++)
        {
            Play play = Broad(seed);
            GameSession s = play.Session;
            s.Player.Bag.Put(0, new ItemStack(Items.StoneSword, 1));
            for (int k = 0; k < 1 + seed % 2; k++) s.Mobs.Spawn(kind, s.Player.Body.X + (k == 0 ? 90 : -90), s.Player.Body.Y + 20 - 50 * k);
            var fighter = new BeastFighter(0.35);
            var since = new Dictionary<int, double>();
            for (int t = 0; t < 60 * 40; t++)
            {
                (double x, double y, double ax, double ay, bool strikes) = fighter.Tick(s, GameSession.Tick);
                if (t / 240 % 2 == 1) (x, y, strikes) = (Math.Cos(t * 0.02 + seed), Math.Sin(t * 0.027 + seed), false);
                s.Input = new PlayerInput { MoveX = x, MoveY = y, AimX = ax, AimY = ay, UseHeld = strikes };
                s.Step();
                s.Player.Health = s.Player.MaxHealth;
                foreach (Mob mob in s.Mobs.All)
                {
                    // (Nor does one look anywhere that goes round and round, stands there dizzy from it, is in the air, or is a cloak on the floor.)
                    bool leaps = mob is { State: MobState.Attack, Blow: { Leaps: > 0 } blow } && mob.StateTime >= blow.Windup - blow.SetFor && mob.StateTime < blow.Windup + blow.Leaps + Gaze.LooksUpAfter;
                    if (!mob.Alive || mob.State is MobState.Fallen or MobState.Idle || mob.Whirls || leaps || mob.Does == Ploy.Dazed || Sink.Flat(mob)) continue;
                    mob.Health = Math.Max(mob.Health, mob.MaxHealth * 0.5);
                    double dx = s.Player.Body.X - mob.Body.X, dy = s.Player.Body.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
                    if (far < 6 || far > 10 * TS) continue;
                    (double hx, double hy) = mob.LooksAlong;
                    bool aside = (dx * hx + dy * hy) / far < 0.6;
                    all++;
                    if (aside) off++;
                    longest = Math.Max(longest, since[mob.Id] = aside ? since.GetValueOrDefault(mob.Id) + GameSession.Tick : 0);
                }
            }
        }
        return (all == 0 ? 0 : (double)off / all, longest);
    }

    [Test]
    public static void TheyLookAtWhomTheyFight()
    {
        // The owner, 31 December 2026: "Sometimes enemies don't look at the player? They look down? Can you carefully review and understand why and fix? For all goblins! But also evaluate if it happens for skeletons!" Struck again and again they never came to turn, and some had their eyes on where they walked (decision 0259).
        foreach (ushort kind in Kinds.Where(k => Creatures.Of(k).Manner.Eyes))
        {
            (double share, double longest) = LooksElsewhere(kind);
            CreatureKind c = Creatures.Of(kind);
            // (One that runs for it, with its horn blown or its hand in a pocket, shows its back; and whoever has somebody to mend looks at them.)
            // (And one that goes right through somebody has them behind it until it stops.)
            bool runs = c.Horn || c.Manner.TurnsTail || c.Mends || Blows.Named(c.Blow) is { Through: true } || c.Moves.Any(static m => Blows.Named(m.Blow) is { Through: true });
            Console.WriteLine($"  {c.Name} looks elsewhere {100 * share:0.0} % of a fight, {longest:0.00} s at a stretch");
            Check.That(share < (runs ? 0.15 : 0.08) && longest < (runs ? 1.8 : 0.75), $"A {c.Name} has its eyes on whoever it fights: elsewhere {100 * share:0.0} % of the time, {longest:0.00} s at a stretch.");
        }
    }

    // The owner, 31 December 2026: "If the player is standing side-up but slightly more side than up, it can be a tad confusing looking!" So whoever keeps its eyes on somebody is drawn from six sides: toward us, away, and to either side half toward us or half from behind.
    [Test]
    public static void ToASideTheyLookUpTheScreenOrDownIt()
    {
        foreach (ushort kind in Kinds.Where(k => Creatures.Of(k).Manner.Eyes))
        {
            int right = 0, all = 0, ups = 0, downs = 0;
            for (int seed = 1; seed <= 2; seed++)
            {
                Play play = Broad(seed);
                GameSession s = play.Session;
                Woken(s.Mobs.Spawn(kind, s.Player.Body.X + 70, s.Player.Body.Y + 10));
                for (int t = 0; t < 60 * 40; t++)
                {
                    s.Input = new PlayerInput { MoveX = Math.Cos(t * 0.021 + seed), MoveY = Math.Sin(t * 0.028 + seed) };
                    s.Step();
                    s.Player.Health = s.Player.MaxHealth;
                    foreach (Mob mob in s.Mobs.All)
                    {
                        if (!mob.Alive || mob.State != MobState.Chase || mob.Does is Ploy.Flees or Ploy.Dazed) continue;
                        double dx = s.Player.Body.X - mob.Body.X, dy = s.Player.Body.Y - mob.Body.Y;
                        if (dx * dx + dy * dy < 200) continue;
                        // How far round they are from straight below it; near a line between two pictures it may still be the last one.
                        double round = Math.Atan2(Math.Abs(dx), dy) * 180 / Math.PI;
                        Heading side = dx > 0 ? Heading.East : Heading.West;
                        (Heading Way, bool Up)? seen = round switch { < 22 => (Heading.South, false), > 35 and < 84 => (side, false), > 97 and < 147 => (side, true), > 159 => (Heading.North, true), _ => null };
                        if (seen is not { } view) continue;
                        all++;
                        if ((mob.Heading, mob.Upward) == view) right++;
                        if (view.Way == side && view.Up) ups++;
                        if (view.Way == side && !view.Up) downs++;
                    }
                }
            }
            string name = Creatures.Of(kind).Name;
            Console.WriteLine($"  a {name} is seen from the side it should be {100.0 * right / Math.Max(1, all):0.0} % of the time ({downs} ticks to a side and down, {ups} to a side and up)");
            Check.That(ups > 100 && downs > 100 && right > 0.9 * all, $"A {name} is seen from the right one of its six sides ({right} of {all} ticks).");
        }
    }

    // One who is after nobody until he is struck has been (decision 0274).
    static void Woken(Mob mob)
    {
        if (mob.Kind.LetsBe) mob.Health -= 1;
    }

    [Test]
    public static void NobodyTrembles()
    {
        // Turned from one side to another and back within a quarter of a second: a flicker between two pictures.
        foreach (ushort kind in Kinds.Where(k => Creatures.Of(k).Hops == null))
        {
            int back = 0, turns = 0;
            for (int seed = 1; seed <= 4; seed++)
            {
                Play play = Broad(seed);
                Mob[] three = [play.Spawn(kind, 22.4, 15), play.Spawn(kind, 20, 18), play.Spawn(kind, 18, 14.6)];
                var last = three.Select(m => (Was: (m.Heading, m.Kind.Manner.Eyes && m.Upward), Before: (m.Heading, m.Kind.Manner.Eyes && m.Upward), At: -100)).ToArray();
                for (int tick = 0; tick < 20 * 60; tick++)
                {
                    // Somebody who walks about, slowly round.
                    play.Player.Health = play.Player.MaxHealth;
                    play.Walk(Math.Cos(tick / 90.0) * 0.5, Math.Sin(tick / 90.0) * 0.5).Ticks(1);
                    for (int k = 0; k < 3; k++)
                    {
                        // (Of one that is drawn from six sides, up the screen and down it are two pictures.)
                        (Heading, bool) now = (three[k].Heading, three[k].Kind.Manner.Eyes && three[k].Upward);
                        if (now == last[k].Was) continue;
                        turns++;
                        if (now == last[k].Before && tick - last[k].At < 15) back++;
                        last[k] = (now, last[k].Was, tick);
                    }
                }
            }
            Check.That(back <= 8, $"The {Creatures.Of(kind).Name} does not flicker from one side to another ({back} times back at once, of {turns} turns in eighty seconds of three).");
        }
    }

    [Test]
    public static void AStonebackShutsItselfUpAndBurstsOpen()
    {
        foreach (ushort kind in new[] { Creatures.Stoneback, Creatures.Slagback })
        {
            Play play = Broad().Stand(20.5, 15.5);
            Mob mob = play.Spawn(kind, 22, 15.5);
            MannerKind m = mob.Kind.Manner;
            string it = $"The {mob.Kind.Name}";
            play.StepUntil(() => mob.State == MobState.Chase && mob.Held <= 0, 3);
            int struck = 0;
            for (; struck < 12 && !mob.ShutUp; struck++)
            {
                play.StepUntil(() => mob.SafeFor <= 0, 1);
                play.Player.Health = play.Player.MaxHealth;
                play.Session.Fighting.Land(mob, new Hit(6, 0, 0, play.Player));
                play.Ticks(1);
            }
            // (Struck in the middle of its bite it finishes that first.)
            play.StepUntil(() => mob.ShutUp, 2);
            Check.That(mob.ShutUp && struck >= m.ShutsAfter, $"{it} shuts itself up after {m.ShutsAfter} blows ({struck}).");
            Check.That(play.Sounds.Contains(m.Shuts), $"{it} is heard shutting.");
            play.StepUntil(() => mob.SafeFor <= 0, 1);
            double had = mob.Health, x = mob.Body.X;
            play.Session.Fighting.Land(mob, new Hit(40, 300, 0, play.Player));
            Check.That(had - mob.Health is > 0 and < 40 * 0.2 * 1.11, $"Hardly anything gets through to it ({had - mob.Health:0.0} of 40).");
            Check.That(mob.ShutUp, "And it stays shut.");
            // Beside it as it opens.
            play.Stand(mob.Body.X / TS - 1, mob.Body.Y / TS);
            double health = play.Player.Health;
            int shut = 0;
            while (mob.ShutUp && shut++ < 300) { play.Ticks(1); play.Player.StandAt(mob.Body.X - TS, mob.Body.Y); }
            Check.Near(x, mob.Body.X, 0.01, "It has not moved.");
            Check.That(play.Player.Health < health && play.Sounds.Contains(Blows.Named(m.Opens)!.Sound), $"{it} bursts open, and whoever stands beside it is hurt.");
            Check.That(shut < 60 * 2.2, $"It was shut for no longer than {shut / 60.0:0.0} s.");
            Check.Equal(kind == Creatures.Slagback, play.Session.Fires.All.Count >= 5, $"{it} {(kind == Creatures.Slagback ? "sets the ground alight round it" : "has no fire in it")}.");
        }
    }

    [Test]
    public static void APackRunsAsOneOfThemFalls()
    {
        Play play = Broad(4);
        Mob[] four = [play.Spawn(Creatures.Plateback, 24, 15), play.Spawn(Creatures.Plateback, 17, 15), play.Spawn(Creatures.Plateback, 20, 19), play.Spawn(Creatures.Plateback, 21, 12)];
        play.Ticks(90);
        Check.That(four.All(m => m.State is MobState.Chase or MobState.Attack), "All four are after somebody.");
        play.Session.Fighting.Land(four[0], new Hit(1000, 0, 0, play.Player));
        play.Ticks(2);
        Check.That(four.Skip(1).Count(m => m.Does == Ploy.Flees) >= 2, $"As one falls the others run ({string.Join(", ", four.Skip(1).Select(m => m.Does))}).");
        // Of a pack, all come as one of them sees somebody.
        Play other = Broad(4);
        for (int y = 9; y <= 20; y++) other.World.SetTile(TileLayer.Wall, 27, y, Tiles.StoneWall);
        Mob sees = other.Spawn(Creatures.Plateback, 25.5, 15.5), hidden = other.Spawn(Creatures.Plateback, 29.5, 15.5);
        Mob alone = other.Spawn(Creatures.Mossback, 29.5, 18.5);
        other.Ticks(3);
        Check.That(sees.State == MobState.Chase && hidden.State == MobState.Chase, "One of a pack that sees nobody comes along with one that does.");
        Check.Equal(MobState.Idle, alone.State, "A mossback behind the same wall does not.");
    }

    [Test]
    public static void AHornbackThatHasMissedMayWheelRound()
    {
        foreach ((ushort kind, int again) in new[] { (Creatures.Hornback, 1), (Creatures.Scorchback, 2) })
        {
            int wheeled = 0, once = 0, most = 0;
            for (int seed = 1; seed <= 14; seed++)
            {
                Play play = Broad(seed).Stand(20.5, 15.5);
                Mob mob = play.Spawn(kind, 24.5, 15.5);
                play.StepUntil(() => mob.WindingUp, 6);
                int runs = 0;
                bool running = false;
                while (mob.State == MobState.Attack && runs < 9)
                {
                    // Aside from each as it goes.
                    play.Player.Health = play.Player.MaxHealth;
                    if (mob.WindingUp && mob.StateTime > mob.Blow!.Windup - 0.25) play.Player.StandAt(play.Player.Body.X - mob.Strikes.Y * 2.2, play.Player.Body.Y + mob.Strikes.X * 2.2);
                    play.Ticks(1);
                    if (Charge.Running(mob) && !running) runs++;
                    running = Charge.Running(mob);
                }
                most = Math.Max(most, runs);
                if (runs > 1) wheeled++; else once++;
            }
            Check.That(wheeled > 1 && once > 0, $"The {Creatures.Of(kind).Name} wheels round and charges again at times ({wheeled} of {wheeled + once}).");
            Check.Equal(1 + again, most, $"And no more than {again} times.");
        }
        // Whoever it has met it leaves lying.
        Play met = Broad(5).Stand(20.5, 15.5);
        Mob horn = met.Spawn(Creatures.Hornback, 24.5, 15.5);
        for (int k = 0; k < 4; k++)
        {
            met.StepUntil(() => horn.WindingUp, 9);
            met.Player.StandAt(20.5 * TS, 15.5 * TS);
            Check.That(met.StepUntil(() => { met.Player.Health = met.Player.MaxHealth; met.Player.StandAt(20.5 * TS, 15.5 * TS); return horn.State != MobState.Attack; }, 4) && horn.Does == Ploy.Flees, "Having met them it trots off to where it can run again.");
        }
    }

    [Test]
    public static void OnceItHasBegunItComes()
    {
        // The owner: "once triggered they try - although may miss!"; and "some weapons can cancel attack buffers ... give to some melee weapons - although eg not ranged pistol".
        foreach (ushort kind in Kinds.Where(k => Creatures.Of(k) is { Shoots.Length: 0, Blow.Length: > 0 } && k != Creatures.PuddleSlime))
        {
            string it = $"The {Creatures.Of(kind).Name}";
            foreach (string with in new[] { "sword", "pistol", "pan" })
            {
                Play play = Broad(5);
                // (One that sleeps until somebody stands beside it has somebody beside it.)
                Mob mob = play.Spawn(kind, Creatures.Of(kind).Notices < 3 ? 21.9 : 23, 15.5);
                // (One that is after nobody until it is struck has been struck.)
                if (mob.Kind.LetsBe) mob.Health = mob.MaxHealth - 1;
                Check.That(play.StepUntil(() => { Mend(play); return mob.WindingUp && mob.Blow != null; }, 14), $"{it} makes ready to strike.");
                BlowKind blow = mob.Blow!;
                // (One with a shield has it down by then.)
                play.Ticks(mob.Kind.Shielded ? 14 : 2);
                double dx = mob.Body.X - play.Player.Body.X, dy = mob.Body.Y - play.Player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
                mob.Health = mob.MaxHealth = 1000;
                if (with == "pistol") play.Session.Flight.Loose(Shots.Named("small-ball")!, play.Player, mob.Body.X - dx / far * 10, mob.Body.Y - dy / far * 10, dx, dy);
                else play.Session.Fighting.Land(mob, new Hit(10, 0, 0, play.Player, Breaks: Blows.Named(with)!.Breaks));
                double had = mob.Health;
                play.Ticks(4);
                Check.That(with != "pistol" || mob.Health < had, $"{it} is hit by the shot.");
                bool put = with == "pan" && !mob.Kind.Steady;
                Check.Equal(put, mob.Dazed, put ? $"{it}, struck with a pan, forgets what it was about to do." : $"{it} is not put off by a {with}.");
                if (put)
                {
                    double from = play.Session.Clock;
                    Check.That(play.StepUntil(() => { Mend(play); return mob.State == MobState.Attack; }, 14) && play.Session.Clock - from > Ploys.DazedFor, $"{it} stands dazed for a while before it tries again.");
                }
                else Check.That(play.StepUntil(() => mob.State == MobState.Dying || mob.State == MobState.Attack && !mob.WindingUp, blow.Windup + 0.1), $"{it} goes through with it.");
            }
        }
    }

    [Test]
    public static void NobodyIsHeldWhereTheyStandByAFastSword()
    {
        // Decision 0267: somebody stands before each of them and does nothing but strike, as fast as a stone sword goes. Before, each stroke began their reeling anew, and a goblin brute was cut down without once lifting its maul.
        // (One whose blow is the end of it strikes once.)
        foreach (ushort kind in Kinds.Where(k => Creatures.Of(k) is { Blow.Length: > 0, Boss: false } of && k != Creatures.PuddleSlime && !Blows.Named(of.Blow)!.Ends))
        {
            Play play = Broad(11).Give(Items.StoneSword).Hold(Items.StoneSword).Stand(20.5, 15.5);
            Mob mob = play.Spawn(kind, 22.2, 15.5);
            int struck = 0, strikes = 0;
            bool was = false;
            for (int tick = 0; tick < 12 * 60; tick++)
            {
                double had = play.Player.Health = play.Player.MaxHealth;
                if (mob.Alive) mob.Health = mob.MaxHealth = 4000;
                (play.Session.Input.AimX, play.Session.Input.AimY, play.Session.Input.UseHeld) = (mob.Body.X, mob.Body.Y, true);
                play.Ticks(1);
                if (play.Player.Health < had) struck++;
                if (mob.WindingUp && !was) strikes++;
                was = mob.WindingUp;
            }
            Check.That(strikes >= 3, $"The {Creatures.Of(kind).Name} gets to strike in spite of a fast sword ({strikes} times in twelve seconds, {struck} of them land).");
        }
    }

    [Test]
    public static void OneThatIsStruckSpringsBackOrStrikesBack()
    {
        int roused = 0, sprang = 0;
        for (int seed = 1; seed <= 24; seed++)
        {
            Play play = Broad(seed).Stand(20.5, 15.5);
            Mob mob = play.Spawn(Creatures.Mossback, 22.5, 15.5);
            play.Ticks(12);
            if (mob.State == MobState.Attack) continue;
            play.Session.Fighting.Land(mob, new Hit(8, 0, 0, play.Player));
            Check.Equal(MobState.Stagger, mob.State, "Struck, it staggers.");
            if (mob.Meant == Ploy.Springs)
            {
                sprang++;
                play.StepUntil(() => mob.State == MobState.Chase, 1);
                double near = Far(mob, play.Player);
                play.StepUntil(() => mob.Does != Ploy.Springs, 1);
                Check.That(Far(mob, play.Player) > near + 1, $"One that springs back is two tiles farther off at once ({near:0.0} to {Far(mob, play.Player):0.0}).");
            }
            if (!mob.Roused) continue;
            roused++;
            Check.That(play.StepUntil(() => mob.WindingUp, 1), "One that is roused strikes back at once.");
            play.StepUntil(() => mob.State != MobState.Attack, 3);
            Check.That(!mob.Roused, "That is over with the blow.");
        }
        Check.That(roused >= 3 && sprang >= 6, $"Of 24 that were struck some struck back ({roused}) and more sprang back ({sprang}).");
    }

    [Test]
    public static void WhoeverWalksOnMayBeMetAndWhoeverStepsAsideIsNot()
    {
        foreach (ushort kind in new[] { Creatures.Mossback, Creatures.Plateback, Creatures.Hornback })
        {
            string it = $"The {Creatures.Of(kind).Name}";
            int walked = 0, aside = 0;
            const int tries = 40;
            foreach (bool late in new[] { false, true })
                for (int seed = 1; seed <= tries; seed++)
                {
                    // It comes from the west, and they go south: all the while, or only once it has made up its mind.
                    Play play = Broad(seed).Stand(20.5, 10.5);
                    Mob mob = play.Spawn(kind, kind == Creatures.Hornback ? 15.5 : 17.4, 10.5);
                    BlowKind blow = mob.Blow!;
                    Check.That(play.StepUntil(() => { if (!mob.WindingUp) { play.Player.Health = play.Player.MaxHealth; play.Stand(mob.Body.X / TS + (kind == Creatures.Hornback ? 5 : 3.1), mob.Body.Y / TS); } return mob.WindingUp; }, 14), $"{it} makes ready to strike.");
                    double had = play.Player.Health;
                    play.StepUntil(() =>
                    {
                        play.Session.Input.MoveY = !late || mob.StateTime >= blow.Windup - blow.SetFor + 0.02 ? 1 : 0;
                        return mob.State != MobState.Attack || mob.StateTime > blow.Windup + blow.Runs;
                    }, 3);
                    if (play.Player.Health < had) { if (late) aside++; else walked++; }
                }
            Console.WriteLine($"    {it.ToLowerInvariant()} meets {walked} of {tries} who only walk on, and {aside} who step aside");
            Check.That(walked is > tries / 20 and < tries * 7 / 10, $"{it} meets some of those who only walk on, and misses others ({walked} of {tries}).");
            Check.That(aside <= tries / 20, $"{it} misses whoever steps aside once it has made up its mind ({aside} of {tries} met).");
        }
    }

    [Test]
    public static void EachSlimeIsSomebody()
    {
        // The puddle slime that has missed lies down again somewhere else.
        Play play = Broad(3).Stand(20.5, 15.5);
        Mob puddle = play.Spawn(Creatures.PuddleSlime, 22, 15.5);
        Check.That(play.StepUntil(() => puddle.State == MobState.Attack && !puddle.WindingUp, 4), "The puddle slime leaps at whoever is near.");
        play.Stand(20.5, 9.5);
        Check.That(play.StepUntil(() => puddle.Does == Ploy.Flees, 3), "It has missed, and slinks off.");
        Check.That(play.StepUntil(() => puddle.State == MobState.Idle, 6), "And lies down again.");

        // The ember slime goes round first, and sets the ground alight.
        int lit = 0;
        double swept = 0;
        for (int seed = 1; seed <= 6; seed++)
        {
            Play fire = Broad(seed);
            Mob ember = fire.Spawn(Creatures.EmberSlime, 26, 15.5);
            double was = Round(ember, fire.Player);
            var fires = new HashSet<int>();
            while (ember.State != MobState.Attack && fire.Session.Clock < 20)
            {
                Mend(fire);
                fire.Ticks(1);
                foreach (Fire f in fire.Session.Fires.All) if (Math.Sqrt((f.X - fire.Player.Body.X) * (f.X - fire.Player.Body.X) + (f.Y - fire.Player.Body.Y) * (f.Y - fire.Player.Body.Y)) < 4 * TS) fires.Add(f.Id);
                double step = Math.Abs(Round(ember, fire.Player) - was);
                swept += Math.Min(step, 1 - step);
                was = Round(ember, fire.Player);
            }
            lit += fires.Count;
        }
        Check.That(lit / 6.0 >= 4 && swept / 6 > 0.2, $"The ember slime lights {lit / 6.0:0.0} fires about somebody and goes {swept / 6:0.00} of the way round before it goes off.");

        // The bone slime keeps well off, and farther while its skull is out.
        Play cold = Broad(2);
        Mob bone = cold.Spawn(Creatures.BoneSlime, 25, 15.5);
        double all = 0;
        int ticks = 0, shots = 0, made = 0;
        double from = 0;
        bool blind = false;
        for (int tick = 0; tick < 40 * 60; tick++)
        {
            Mend(cold);
            cold.Ticks(1);
            if (tick > 180) { all += Far(bone, cold.Player); ticks++; }
            if (bone.Blind && !blind) (from, shots) = (Far(bone, cold.Player), shots + 1);
            if (!bone.Blind && blind && Far(bone, cold.Player) > from) made++;
            blind = bone.Blind;
        }
        Check.That(all / ticks > 3.4, $"The bone slime keeps {all / ticks:0.0} tiles off.");
        Check.That(shots > 4 && made > shots * 0.6, $"And makes off while its skull is out ({made} of {shots} times).");
    }

    [Test]
    public static void WhatTheyAreAtIsSaved()
    {
        using var temp = new TempFolder("manners");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        GameSession s = first.Session;
        s.Spawning.Quiet = true;
        (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        for (int x = -6; x <= 6; x++)
            for (int y = -4; y <= 4; y++)
            {
                s.World.SetTile(TileLayer.Ground, px + x, py + y, Tiles.EarthGround);
                s.World.SetTile(TileLayer.Object, px + x, py + y, Tiles.None);
                s.World.SetTile(TileLayer.Wall, px + x, py + y, Tiles.None);
            }
        ushort[] kinds = [Creatures.Mossback, Creatures.Stoneback, Creatures.Plateback, Creatures.Plateback, Creatures.MossSlime, Creatures.BoneSlime];
        for (int k = 0; k < kinds.Length; k++) s.Mobs.Spawn(kinds[k], s.Player.Body.X + (k % 3 - 1) * 34, s.Player.Body.Y + (k < 3 ? -40 : 40));
        for (int i = 0; i < 100; i++) s.Step();
        // One of them shut up in its shell, and one running.
        foreach (Mob mob in s.Mobs.All.Where(m => m.Kind.Id == Creatures.Stoneback).ToList())
            for (int k = 0; k < 9 && !mob.ShutUp; k++) { mob.SafeFor = 0; s.Fighting.Land(mob, new Hit(4, 0, 0, s.Player)); s.Step(); }
        while (s.Flight.All.Count > 0) s.Step();
        Check.That(s.Mobs.All.Any(m => m.ShutUp) && s.Mobs.All.Select(m => m.Does).Distinct().Count() >= 2, $"They are at different things ({string.Join(", ", s.Mobs.All.Select(m => m.Does))}).");
        ulong now = s.Hash();
        Check.That(first.Saving.SaveNow().Done, "The world is saved.");
        for (int i = 0; i < 900; i++) s.Step();
        ulong end = s.Hash();
        first.Dispose();

        using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
        Check.That(again.Notices.Count == 0, $"It opens with nothing to tell: {string.Join(" ", again.Notices)}");
        Check.Equal(now, again.Session.Hash(), "Opened again it is as it was.");
        again.Session.Spawning.Quiet = true;
        for (int i = 0; i < 900; i++) again.Session.Step();
        Check.Equal(end, again.Session.Hash(), "And fought on, it goes as it would have.");
    }

    // How a fight goes for somebody with a stone sword and nothing on, who notices a warning so late: how long it takes, and how much it costs them, in hearts.
    static (double Seconds, double Hearts, int Left) Fought(ushort kind, int many, double notices, int seed, string metal = "stone")
    {
        Play play = Broad(seed).Give(Items.Named($"{metal}-sword")!.Id);
        foreach (string piece in new[] { "helmet", "breastplate", "leggings" })
            if (Items.Named($"{metal}-{piece}") is { } worn) play.Player.Bag.Put(Bag.FirstGear + Array.IndexOf(Bag.GearWear, worn.Wear), new ItemStack(worn.Id, 1));
        for (int k = 0; k < many; k++) play.Spawn(kind, 25.5 + k % 2, 14 + 1.6 * k);
        // One that lies in wait has been walked up to.
        if (Creatures.Of(kind) is { Hides: true } or { Files: true }) play.Session.Mobs.All[0].Body.X = 22 * TS;
        if (Creatures.Of(kind).Tether > 0)
        {
            // (What grows stays where it is brought.)
            foreach (Mob grows in play.Session.Mobs.All.ToList()) play.Session.Mobs.LetGo(grows);
            for (int k = 0; k < many; k++) play.Spawn(kind, 22.5, 14 + 1.6 * k);
        }
        var who = new BeastFighter(notices) { Wakes = Creatures.Of(kind).Hides };
        double lost = 0;
        int tick = 0;
        for (; tick < 60 * 60 && play.Session.Mobs.All.Any(m => m.Alive); tick++)
        {
            double had = play.Player.Health;
            (double x, double y, double ax, double ay, bool strikes) = who.Tick(play.Session, GameSession.Tick);
            play.Walk(x, y).AimAt(ax / TS, ay / TS).Use(strikes);
            play.Ticks(1);
            lost += Math.Max(0, had - play.Player.Health);
            play.Player.Health = play.Player.MaxHealth;
        }
        return (tick / 60.0, lost / Player.PerHeart, play.Session.Mobs.All.Count(m => m.Alive));
    }

    // How somebody bears themselves among them: they stand, or walk about without a pause, or fight.
    enum Bears { Stands, Walks, Fights }

    /// <summary>The seconds from one of them beginning a blow to the next, after the first: how long nobody makes ready to strike.</summary>
    static List<double> Quiet(ushort[] kinds, Bears bears, int seed)
    {
        Play play = Broad(seed);
        for (int k = 0; k < kinds.Length; k++) play.Spawn(kinds[k], 26.5 + 0.8 * (k % 2), 15.5 + 1.4 * (k - (kinds.Length - 1) / 2.0));
        var gaps = new List<double>();
        var who = new BeastFighter(0.3);
        double last = -1, turned = 0, wx = 0, wy = 0;
        var at = new Dictionary<int, double>();
        var h = new Mulberry32((uint)seed * 77);
        for (int tick = 0; tick < 25 * 60; tick++)
        {
            Mob[] all = [.. play.Session.Mobs.All.Where(m => m.Alive)];
            if (all.Length == 0 || kinds.Length > 1 && all.Length < 2) break;
            play.Player.Health = play.Player.MaxHealth;
            Player you = play.Player;
            GameSession s = play.Session;
            if (bears == Bears.Fights) (s.Input.MoveX, s.Input.MoveY, s.Input.AimX, s.Input.AimY, s.Input.UseHeld) = who.Tick(s, GameSession.Tick);
            else if (bears == Bears.Walks)
            {
                // Another way each second or so, and back toward the middle once they are far from it.
                double cx = 20 * TS - you.Body.X, cy = 15 * TS - you.Body.Y, off = Math.Sqrt(cx * cx + cy * cy);
                if ((turned -= GameSession.Tick) <= 0) (turned, (wx, wy)) = (h.Between(0.5, 1.5), off > 6 * TS ? (cx / off, cy / off) : Way(h.Next()));
                (s.Input.MoveX, s.Input.MoveY) = (wx, wy);
            }
            s.Step();
            // One makes ready: it was not at a blow a tick ago, or it wheels round and goes again on the heels of the last.
            bool ready = false;
            foreach (Mob m in all)
            {
                double now = m.State == MobState.Attack ? m.StateTime : -1;
                ready |= now >= 0 && (!at.TryGetValue(m.Id, out double was) || was < 0 || now < was);
                at[m.Id] = now;
            }
            if (!ready) continue;
            if (last >= 0 && play.Session.Clock - last > 0.05) gaps.Add(play.Session.Clock - last);
            last = play.Session.Clock;
        }
        return gaps;

        static (double, double) Way(double of) => (Math.Cos(of * 2 * Math.PI), Math.Sin(of * 2 * Math.PI));
    }

    static readonly (string Name, ushort[] Kinds)[] bands =
    [
        ("a mossback", [Creatures.Mossback]), ("three mossbacks", [Creatures.Mossback, Creatures.Mossback, Creatures.Mossback]), ("five platebacks", [Creatures.Plateback, Creatures.Plateback, Creatures.Plateback, Creatures.Plateback, Creatures.Plateback]),
        ("a hornback", [Creatures.Hornback]), ("three cinderbacks", [Creatures.Cinderback, Creatures.Cinderback, Creatures.Cinderback]), ("four emberbacks", [Creatures.Emberback, Creatures.Emberback, Creatures.Emberback, Creatures.Emberback]),
        ("a scorchback", [Creatures.Scorchback]), ("three moss slimes", [Creatures.MossSlime, Creatures.MossSlime, Creatures.MossSlime]), ("two petal slimes", [Creatures.PetalSlime, Creatures.PetalSlime]), ("two bone slimes", [Creatures.BoneSlime, Creatures.BoneSlime]),
        ("three cave bats", [Creatures.CaveBat, Creatures.CaveBat, Creatures.CaveBat]), ("two slate bats", [Creatures.SlateBat, Creatures.SlateBat]), ("three rattlers", [Creatures.Rattler, Creatures.Rattler, Creatures.Rattler]), ("an old guard", [Creatures.OldGuard]),
        ("one of each", [Creatures.Mossback, Creatures.Plateback, Creatures.Plateback, Creatures.Hornback, Creatures.MossSlime]),
    ];

    [Test]
    public static void ItIsNeverQuietForLong()
    {
        // The owner, of the first film: "there is a little bit of a long window where none of them try to attack the player - maybe because he is moving around messing with their distance criteria?"
        foreach ((string name, ushort[] kinds) in bands)
            foreach (Bears bears in new[] { Bears.Stands, Bears.Walks, Bears.Fights })
            {
                var gaps = Enumerable.Range(1, 8).SelectMany(seed => Quiet(kinds, bears, seed)).Order().ToList();
                // (A bone slime can do nothing until it has its skull back; and one with a horn has run a long way.)
                double most = kinds.Length > 2 ? 2.7 : kinds[0] == Creatures.BoneSlime ? 5.8 : kinds.Length > 1 ? 4.2 : 5.8;
                Check.That(gaps.Count >= 8, $"{name}: they strike again and again ({gaps.Count} times, {bears}).");
                Check.That(gaps[gaps.Count * 9 / 10] <= most, $"{name}: nine times in ten one of them makes ready again within {most} s ({gaps[gaps.Count * 9 / 10]:0.0}, {bears}).");
            }
    }

    [Test]
    public static void HowLongItIsQuiet()
    {
        // For the owner, and whoever changes a number: SANDBOX_MEASURE=1 tools/check.sh MannerTests.
        if (Environment.GetEnvironmentVariable("SANDBOX_MEASURE") != "1") return;
        Console.WriteLine("  seconds from one of them making ready to strike to the next: half of them are shorter than, nine of ten, the longest");
        foreach ((string name, ushort[] kinds) in bands)
        {
            var told = new List<string>();
            foreach (Bears bears in new[] { Bears.Stands, Bears.Walks, Bears.Fights })
            {
                var gaps = Enumerable.Range(1, 8).SelectMany(seed => Quiet(kinds, bears, seed)).Order().ToList();
                told.Add(gaps.Count == 0 ? $"{bears}: none" : $"{bears}: {gaps[gaps.Count / 2],4:0.0} {gaps[gaps.Count * 9 / 10],4:0.0} {gaps[^1],4:0.0}");
            }
            Console.WriteLine($"  {name,-18} {string.Join("    ", told)}");
        }
    }

    [Test]
    public static void HowHardAWraithIs()
    {
        // For the owner, and whoever changes a number: SANDBOX_MEASURE=1 tools/check.sh MannerTests (decision 0275: "generally make all wraiths substantially harder, hitting more often etc.!").
        if (Environment.GetEnvironmentVariable("SANDBOX_MEASURE") != "1") return;
        Console.WriteLine("  one of them against somebody with a sword of a metal and all its armour: seconds, and hearts it costs of ten (a careful one, a careless one)");
        foreach (ushort kind in new[] { Creatures.Wraith, Creatures.FlameWraith, Creatures.MothWraith, Creatures.SnowWraith, Creatures.Gleaner })
            foreach (string metal in new[] { "stone", "copper", "bronze", "iron" })
            {
                var told = new List<string>();
                foreach (double notices in new[] { 0.2, 0.75 })
                {
                    var all = Enumerable.Range(1, 12).Select(seed => Fought(kind, 1, notices, seed, metal)).ToList();
                    told.Add($"{all.Average(f => f.Seconds),5:0.0} s {all.Average(f => f.Hearts),5:0.0} hearts{(all.Sum(f => f.Left) > 0 ? $" ({all.Sum(f => f.Left)} left)" : "")}");
                }
                Console.WriteLine($"  {Creatures.Of(kind).Name,-13} {metal,-7} {string.Join("   ", told)}");
            }
        Console.WriteLine("  seconds from one making ready to the next, with somebody who stands, walks about, fights: half are shorter than, nine of ten, the longest");
        foreach (ushort kind in new[] { Creatures.Wraith, Creatures.FlameWraith, Creatures.MothWraith, Creatures.SnowWraith, Creatures.Gleaner })
            Console.WriteLine($"  {Creatures.Of(kind).Name,-13} " + string.Join("    ", new[] { Bears.Stands, Bears.Walks, Bears.Fights }.Select(b => Enumerable.Range(1, 8).SelectMany(seed => Quiet([kind], b, seed)).Order().ToList()).Select(g => g.Count == 0 ? "none" : $"{g[g.Count / 2],4:0.0} {g[g.Count * 9 / 10],4:0.0} {g[^1],4:0.0}")));
    }

    [Test]
    public static void HowHardEachOfThemIs()
    {
        // For the owner, and whoever changes a number: SANDBOX_MEASURE=1 tools/check.sh MannerTests.
        if (Environment.GetEnvironmentVariable("SANDBOX_MEASURE") != "1") return;
        Console.WriteLine("  each against somebody with a stone sword and no armour: seconds, and hearts it costs (a careful one, a careless one)");
        foreach ((ushort kind, int many) in new[] { (Creatures.Mossback, 1), (Creatures.Mossback, 2), (Creatures.Mossback, 4), (Creatures.Stoneback, 1), (Creatures.Plateback, 3), (Creatures.Hornback, 1), (Creatures.Cinderback, 1), (Creatures.Cinderback, 2), (Creatures.Slagback, 1), (Creatures.Emberback, 3), (Creatures.Scorchback, 1),
            (Creatures.MossSlime, 2), (Creatures.PetalSlime, 2), (Creatures.PuddleSlime, 1), (Creatures.EmberSlime, 2), (Creatures.BoneSlime, 1),
            (Creatures.CaveBat, 3), (Creatures.LeafBat, 2), (Creatures.CinderBat, 3), (Creatures.SlateBat, 1), (Creatures.SlateBat, 2), (Creatures.Rattler, 1), (Creatures.Rattler, 2), (Creatures.Rattler, 3), (Creatures.Candlebones, 1), (Creatures.OldGuard, 1), (Creatures.BoneArcher, 1), (Creatures.Hexbones, 1),
            (Creatures.Crockling, 1), (Creatures.Crockling, 2), (Creatures.Flowerpot, 1), (Creatures.PotPile, 1), (Creatures.CrabJar, 1), (Creatures.Shroud, 1), (Creatures.Shroud, 2), (Creatures.Drowned, 1), (Creatures.Drowned, 2), (Creatures.DeadMiner, 1), (Creatures.LanternKeeper, 1), (Creatures.Peeper, 1), (Creatures.Peeper, 2),
            (Creatures.Wraith, 1), (Creatures.FlameWraith, 1), (Creatures.MothWraith, 1), (Creatures.SnowWraith, 1), (Creatures.Gleaner, 1), (Creatures.Ghost, 1), (Creatures.Ghost, 2), (Creatures.GreyLady, 1), (Creatures.Gravedigger, 1), (Creatures.LittleGhost, 1), (Creatures.Gargoyle, 1), (Creatures.RoofGargoyle, 1),
            (Creatures.CaveSpider, 1), (Creatures.CaveSpider, 2), (Creatures.WhiteWeaver, 1), (Creatures.Skater, 1), (Creatures.Skater, 2), (Creatures.PetalSpider, 1), (Creatures.PetalSpider, 2), (Creatures.Wolpertinger, 1), (Creatures.Drizzle, 1),
            (Creatures.Cactus, 1), (Creatures.Cactus, 2), (Creatures.Snapper, 1), (Creatures.Snapper, 2), (Creatures.Stoolie, 1), (Creatures.Stoolie, 3), (Creatures.Stumper, 1), (Creatures.Pitcher, 1), (Creatures.Pitcher, 2),
            (Creatures.Goblin, 1), (Creatures.Goblin, 2), (Creatures.Goblin, 3), (Creatures.GoblinArcher, 1), (Creatures.GoblinBrute, 1), (Creatures.GoblinWitch, 1), (Creatures.SootGoblin, 2), (Creatures.MineGoblin, 2), (Creatures.ShoreGoblin, 2) })
        {
            var told = new List<string>();
            foreach (double notices in new[] { 0.2, 0.75 })
            {
                var all = Enumerable.Range(1, 8).Select(seed => Fought(kind, many, notices, seed)).ToList();
                told.Add($"{all.Average(f => f.Seconds),5:0.0} s {all.Average(f => f.Hearts),5:0.0} hearts{(all.Sum(f => f.Left) > 0 ? $" ({all.Sum(f => f.Left)} left)" : "")}");
            }
            Console.WriteLine($"  {many} {Creatures.Of(kind).Name,-18} {string.Join("   ", told)}");
        }
    }
}
