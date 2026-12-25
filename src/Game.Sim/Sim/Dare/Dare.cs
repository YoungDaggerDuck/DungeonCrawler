// The fight with the Stranger of the Sleepy Mole (decision 0149; the owner, 24 December 2026: "maybe the hooded stranger when talked to turns into a mini boss enemy! Barkeeper hides behind bar - panic across the room!"). He sits alone in the corner of the hall and does nothing. Across from him stands an empty
// chair, and nobody who knows the house sits on it. Whoever does is looked at. The candles turn blue, and if they are still there when the last has turned, he gets up.
//
// He is no creature but a system of his own, as the waking stone is: Dare.State is there from the moment he looks up until he sits again, and never else. What he does turns on what one can see coming:
//
//   his wings      drawn back, then through where one stood: step aside, and strike while there is nothing left in them (Dare.Tricks.cs)
//   his feathers   thrown in a fan, they stand in the floor, tremble, and come home to him: whoever has gone up to him to strike stands where they all meet (Dare.Tricks.cs)
//   one beat       for whoever will not leave his feet alone: it blows them, and their arrows, across the room (Dare.Tricks.cs)
//   the ravens     each time a third of him is gone he comes apart into them. They go round, and dive. One keeps away from the player, and has his eyes: strike it, and he sits on the floor (Dare.Ravens.cs)
//   abreast        later they come across the hall wing to wing, with one gap (Dare.Lines.cs)
//   his shadow     he goes into the floor, comes after somebody, and bursts out from under them (Dare.Shadow.cs)
//
// And when it looks as if it were over it is not: he gets up again as what he is, and has other tricks (Dare.Crown.cs; decision 0152).
//
// Meanwhile the house runs, hides and gives advice (Tavern.Panic.cs), and somebody behind the bar throws a mug to whoever looks as if they could do with one. Nobody dies of him: whoever he beats wakes in a bed upstairs, and he sits at his table. Beaten, he sits there too, pays for the glasses, and is
// willing to talk (Tavern.Stranger.cs).
//
// All places are in art pixels of the world; what is written here from the hollow's corner is said to be.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Dare(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How long he looks at whoever has sat down, and until when they can still get up as if nothing had been, in seconds; how long he takes to rise, and when in it his wings open.</summary>
    public const double StaresFor = 4.4, LetsGoUntil = 3.2, RisesFor = 2.0, WingsOpenAt = 1.25;

    /// <summary>In how many parts he is beaten, from which of them on he is in his second form, and what he holds in each: some ten blows of a stone sword.</summary>
    public const int Parts = 5, Crowned = 3;
    static readonly double[] holds = [210, 210, 210, 220, 230];

    /// <summary>What he holds in one part; in all of them; and what is left of him when one is over.</summary>
    public static double HoldsIn(int part) => holds[part];
    public static readonly double HoldsAll = holds.Sum();
    public static double LeftAfter(int part)
    {
        double left = 0;
        for (int k = part + 1; k < Parts; k++) left += holds[k];
        return left;
    }

    /// <summary>How much more he suffers while he sits on the floor, and for how long he does, by how many times he has come apart; and how much of what comes from how far off reaches him through his feathers, in his first form and in his second.</summary>
    public const double OpenSuffers = 1.25, FarSuffers = 0.5, FarCrowned = 0.25, FarOff = 52;
    static readonly double[] dazedFor = [3.6, 3.2, 3.2, 3.4];

    /// <summary>How near something must come to his middle to strike him.</summary>
    public const double HurtRadius = 12;

    /// <summary>For how long the player may be out of the hall before he sits down again.</summary>
    public const double GivesUpAfter = 2.6;

    /// <summary>What a mug on the floor gives back, how often one is thrown at the most (once a part), how long it flies and how long it stands.</summary>
    public const double MugMends = 25, MugFlies = 0.75, MugStands = 14, MugWhenUnder = 0.5;

    // Where he can be, from the hollow's corner: over the hall's floor, and clear of its walls and the bar.
    const double West = 356, East = 636, North = 162, South = 308;

    readonly GameSession s = session;

    /// <summary>The fight as it stands; nothing while he sits at his table and nobody has made him look up.</summary>
    public DareState? State { get; private set; }

    /// <summary>True once he has got up, until he sits again: then the house hides, and nobody at the tavern has time for anything.</summary>
    public bool On => State is { Act: not DareAct.Stares };

    /// <summary>True while whoever sits across from him cannot get up any more.</summary>
    public bool Holds => State is { Act: DareAct.Stares, For: > LetsGoUntil } or { Act: DareAct.Rises };

    /// <summary>True once his wings have opened: from then on it is every guest for themselves.</summary>
    public bool Scares => State is { } st && st.Act != DareAct.Stares && !(st.Act == DareAct.Rises && st.For < WingsOpenAt) && st.Act != DareAct.Leaves;

    /// <summary>What is seen and heard of the fight as it happens: where, in art pixels.</summary>
    public event Action<DareMoment, double, double>? Told;

    /// <summary>One tick, after everybody at the tavern has had theirs.</summary>
    public void Step(double dt)
    {
        if (s.Tavern.State is not { } tavern || !s.Tavern.Near)
        {
            State = null;
            return;
        }
        if (State is not { } st)
        {
            if (s.Tavern.Faces(tavern)) Look(tavern);
            return;
        }
        st.Him.BeginTick(dt);
        foreach (Raven raven in st.Ravens) raven.BeginTick(dt);
        st.For += dt;
        if (st.Act != DareAct.Stares)
        {
            Ends(st, dt);
            if (InReach(st) && st.Him.Health <= Math.Max(1, st.Him.Line))
            {
                if (st.Part + 1 >= Parts) Yield(st);
                else if (st.Part + 1 == Crowned) Falter(st);
                else if (st.Part >= Crowned) Rage(st);
                else Do(st, DareAct.Folds);
            }
        }
        (st.Him.Down, st.Him.Open, st.Him.Crowned) = (st.Act == DareAct.Dazed, st.Act is DareAct.Spent or DareAct.Reels, st.Part >= Crowned);
        switch (st.Act)
        {
            case DareAct.Stares: Stare(st, tavern); break;
            case DareAct.Rises: Rise(st, tavern); break;
            case DareAct.Hovers: Hover(st, dt); break;
            case DareAct.Draws: Draw(st, dt); break;
            case DareAct.Sweeps: Sweep(st); break;
            case DareAct.Spent: Rests(st, dt); break;
            case DareAct.Aims: Aim(st, dt); break;
            case DareAct.Looses: Loose(st, dt); break;
            case DareAct.Waits: Await(st, dt); break;
            case DareAct.Gathers: Gather(st, dt); break;
            case DareAct.Beats: Beat(st, dt); break;
            case DareAct.Folds: Fold(st, dt); break;
            case DareAct.Flocks: Flock(st); break;
            case DareAct.Falls: Fall(st); break;
            case DareAct.Dazed: Daze(st); break;
            case DareAct.Mends: Mend(st, dt); break;
            case DareAct.Falters: Lie(st, dt); break;
            case DareAct.Crowns: Crown(st, dt); break;
            case DareAct.Winds: WindUp(st, dt); break;
            case DareAct.Whirls: Whirl(st, dt); break;
            case DareAct.Reels: Reel(st, dt); break;
            case DareAct.Dips: Dip(st, dt); break;
            case DareAct.Writes: Write(st); break;
            case DareAct.Sinks: Sink(st, dt); break;
            case DareAct.Creeps: Creep(st, dt); break;
            case DareAct.Boils: Boil(st); break;
            case DareAct.Erupts: Erupt(st, dt); break;
            case DareAct.Calls: Call(st, dt); break;
            case DareAct.Soars: Soar(st, dt); break;
            case DareAct.Rains: Rain(st, dt); break;
            case DareAct.Plunges: Plunge(st, dt); break;
            case DareAct.Splits: Thrice(st, dt); break;
            case DareAct.Yields: if (st.For >= 1.9) Leave(st); break;
            case DareAct.Leaves: Home(st, tavern); break;
        }
        if (State != st) return;
        Fly(st, dt);
        Quills(st, dt);
        Rush(st, dt);
        Burn(st, dt);
        Mugs(st, tavern, dt);
    }

    // Begins an act.
    static void Do(DareState st, DareAct act) => (st.Act, st.For) = (act, 0);

    void Tell(DareMoment moment, double x, double y, double loudness = 1)
    {
        string cue = moment switch
        {
            DareMoment.Looks => Cues.CandlesTurn, DareMoment.Decides => Cues.ChairScrapes, DareMoment.LetsBe => Cues.CandlesTurnBack, DareMoment.Rises => Cues.WingsOpen, DareMoment.Sweeps => Cues.WingsSweep, DareMoment.Looses => Cues.FeathersFly, DareMoment.Stands => Cues.FeatherStands,
            DareMoment.Calls => Cues.FeathersCalled, DareMoment.Beats => Cues.WingsBeat, DareMoment.Bursts => Cues.RavensBurst, DareMoment.Caws => Cues.RavenCaws, DareMoment.Scatters => Cues.RavenScatters, DareMoment.Found => Cues.RavenFound, DareMoment.Drops => Cues.StrangerDrops,
            DareMoment.Falters => Cues.StrangerFalters, DareMoment.Darkens => Cues.CandlesOut, DareMoment.Crowned => Cues.KingRises, DareMoment.Winds => Cues.WindRises, DareMoment.Whirls => Cues.KingWhirls, DareMoment.Reels => Cues.KingReels, DareMoment.Writes => Cues.InkWritten, DareMoment.Burns => Cues.InkBurns,
            DareMoment.Sinks => Cues.ShadowSinks, DareMoment.Boils => Cues.ShadowBoils, DareMoment.Erupts => Cues.ShadowBursts, DareMoment.Abreast => Cues.RavensAbreast, DareMoment.Rushes => Cues.RavensRush, DareMoment.Soars => Cues.WingsSoar, DareMoment.Showers => Cues.FeathersAbove,
            DareMoment.Rains => Cues.FeathersRain, DareMoment.Plunges => Cues.KingFalls, DareMoment.Crashes => Cues.KingCrashes, DareMoment.Splits => Cues.HeIsThree, DareMoment.Wakes => Cues.WingsShake, DareMoment.Yields => Cues.StrangerYields, DareMoment.Won or DareMoment.Lost => Cues.StrangerSits, DareMoment.Throws => Cues.MugThrown, DareMoment.Lands => Cues.CupSet, DareMoment.Drinks => Cues.Drinks, _ => "",
        };
        if (cue.Length > 0) s.Sounds.At(cue, x, y, loudness);
        // The glass on his table is thrown off it by his wings.
        if (moment == DareMoment.Rises) s.Sounds.At(Cues.GlassBreaks, x + 8, y + 26);
        Told?.Invoke(moment, x, y);
    }

    // ---- how it begins ----

    // Somebody has sat down across from him: he looks up.
    void Look(TavernState tavern)
    {
        TavernSpot his = AmberhollowPlan.Spots[Tavern.HisSeat];
        double x = tavern.X * TS + his.X, y = tavern.Y * TS + his.Y;
        var him = new Stranger { Id = -2, Side = Side.Wild, MaxHealth = HoldsAll, Health = HoldsAll, HurtRadius = HurtRadius, Line = LeftAfter(0) };
        him.StandAt(x, y);
        State = new DareState { Act = DareAct.Stares, Him = him, Times = tavern.Dared };
        Tell(DareMoment.Looks, x, y);
    }

    void Stare(DareState st, TavernState tavern)
    {
        // Whoever gets up in time has only been looked at.
        if (!s.Tavern.Faces(tavern))
        {
            Tell(DareMoment.LetsBe, st.Him.Body.X, st.Him.Body.Y);
            State = null;
            return;
        }
        if (st.For >= LetsGoUntil && st.For - GameSession.Tick < LetsGoUntil) Tell(DareMoment.Decides, st.Him.Body.X, st.Him.Body.Y);
        if (st.For < StaresFor) return;
        s.Tavern.LeavesHisTable(tavern);
        Do(st, DareAct.Rises);
    }

    // Up, and up; and at one stroke of his wings the chair is empty.
    void Rise(DareState st, TavernState tavern)
    {
        if (st.For >= WingsOpenAt && st.For - GameSession.Tick < WingsOpenAt)
        {
            Tell(DareMoment.Rises, st.Him.Body.X, st.Him.Body.Y);
            s.Tavern.ThrowOff(tavern);
            s.Tavern.Scare(tavern);
        }
        // Over his table and into the room, as he opens them.
        double u = Math.Clamp((st.For - WingsOpenAt) / (RisesFor - WingsOpenAt), 0, 1), eased = u * u * (3 - 2 * u);
        TavernSpot his = AmberhollowPlan.Spots[Tavern.HisSeat];
        (double x, double y) = (tavern.X * TS + his.X, tavern.Y * TS + his.Y);
        (st.Him.Body.X, st.Him.Body.Y) = (x + 46 * eased, y - 6 * eased);
        st.Him.Face(Heading.South);
        if (st.For < RisesFor) return;
        st.Rest = 0.5;
        Do(st, DareAct.Hovers);
    }

    // ---- how it ends ----

    // Nobody left to go for: the player has fallen, or has been out of the hall for a while.
    void Ends(DareState st, double dt)
    {
        if (st.Act is DareAct.Yields or DareAct.Leaves) return;
        if (Scares) st.Since += dt;
        st.Away = s.Tavern.InHall(s.Player.Body.X, s.Player.Body.Y, 20) ? 0 : st.Away + dt;
        if (!s.Player.Alive) s.Tavern.CarriesUp();
        if (!s.Player.Alive || st.Away >= GivesUpAfter) Leave(st);
    }

    // He has had enough.
    void Yield(DareState st)
    {
        Clears(st);
        Tell(DareMoment.Yields, st.Him.Body.X, st.Him.Body.Y);
        Do(st, DareAct.Yields);
        st.Him.Health = 1;
        st.Him.Line = 0;
    }

    // Nothing of what he does is left in the hall.
    static void Clears(DareState st)
    {
        st.Quills.Clear();
        st.Ravens.Clear();
        st.Strokes.Clear();
        st.Shades.Clear();
        (st.Shower, st.ShowerFor, st.Storm) = (-1, 0, false);
    }

    /// <summary>How long he takes to be back at his table.</summary>
    public const double LeavesFor = 1.5;

    void Leave(DareState st)
    {
        Clears(st);
        (st.FromX, st.FromY) = (st.Him.Body.X, st.Him.Body.Y);
        Tell(DareMoment.Bursts, st.Him.Body.X, st.Him.Body.Y);
        Do(st, DareAct.Leaves);
    }

    /// <summary>True for a fight that he has lost.</summary>
    public static bool Beaten(DareState st) => st.Him.Line <= 0 && st.Him.Health <= 1 && st.Part == Parts - 1;

    // And he sits there as he always has.
    void Home(DareState st, TavernState tavern)
    {
        if (st.For < LeavesFor) return;
        TavernSpot his = AmberhollowPlan.Spots[Tavern.HisSeat];
        double x = tavern.X * TS + his.X, y = tavern.Y * TS + his.Y;
        bool won = Beaten(st);
        State = null;
        s.Tavern.SitsAgain(tavern, won);
        Tell(won ? DareMoment.Won : DareMoment.Lost, x, y);
    }

    // ---- what can be struck, and by whom ----

    /// <summary>True while he himself can be struck.</summary>
    static bool InReach(DareState st) => st.Act is DareAct.Hovers or DareAct.Draws or DareAct.Sweeps or DareAct.Spent or DareAct.Aims or DareAct.Looses or DareAct.Waits or DareAct.Gathers or DareAct.Beats or DareAct.Dazed
        or DareAct.Winds or DareAct.Reels or DareAct.Dips or DareAct.Writes or DareAct.Erupts or DareAct.Calls;

    /// <summary>Everything of the fight that can be struck now: he, or his ravens.</summary>
    internal void Stand(Action<Being> put)
    {
        if (State is not { } st) return;
        if (InReach(st)) put(st.Him);
        if (st.Act is DareAct.Falls or DareAct.Mends) return;
        foreach (Raven raven in st.Ravens) put(raven);
    }

    /// <summary>Whom of them somebody on the player's side would go for from a place: he, or the nearest raven; nobody while there is nothing to go for.</summary>
    public Being? Foe(double x, double y)
    {
        if (State is not { } st) return null;
        if (InReach(st)) return st.Him;
        if (st.Act != DareAct.Flocks) return null;
        Raven? nearest = null;
        double least = double.MaxValue;
        foreach (Raven raven in st.Ravens)
        {
            double dx = raven.Body.X - x, dy = raven.Body.Y - y, far = dx * dx + dy * dy;
            if (far < least) (least, nearest) = (far, raven);
        }
        return nearest;
    }

    /// <summary>
    /// What of the fight a pointer is on, as it is drawn, high over the floor it is over: a shot at it goes to where it can be struck. Nothing if it is on none of it.
    /// </summary>
    public (double X, double Y)? Aimed(double aimX, double aimY)
    {
        if (State is not { } st) return null;
        if (InReach(st) && Math.Abs(aimX - st.Him.Body.X) < 22 && aimY < st.Him.Body.Y + 10 && aimY > st.Him.Body.Y - 62) return (st.Him.Body.X, st.Him.Body.Y);
        if (st.Act is not (DareAct.Falls or DareAct.Mends))
            foreach (Raven raven in st.Ravens)
                if (Math.Abs(aimX - raven.Body.X) < 13 && Math.Abs(aimY - raven.Body.Y + RavenHigh) < 13) return (raven.Body.X, raven.Body.Y);
        return null;
    }

    /// <summary>How far over the place it can be struck at a raven is seen, in art pixels.</summary>
    public const double RavenHigh = 8;

    // Whom he is after: the player, or whoever walks with them if they are nearer.
    Being Quarry(DareState st) => s.Company.Drawn(st.Him.Body.X, st.Him.Body.Y);

    // Harms the player, and whoever walks with them, if they are so near a place; the push is away along a way. It says whether anybody was met.
    bool Harm(DareState st, double x, double y, double within, double harm, double pushX, double pushY)
    {
        bool met = Meets(s.Player);
        if (s.Company.Fights) met |= Meets(s.Company.With!);
        return met;

        bool Meets(Being being)
        {
            double dx = being.Body.X - x, dy = being.Body.Y - y, reach = within + being.HurtRadius;
            return dx * dx + dy * dy <= reach * reach && Lands(st, being, harm, pushX, pushY);
        }
    }

    // One hit of his, a little harder for each time he has been beaten.
    bool Lands(DareState st, Being being, double harm, double pushX, double pushY) => s.Fighting.Land(being, new Hit(harm * (1 + 0.06 * Math.Min(5, st.Times)), pushX, pushY, st.Him));

    // ---- the mug ----

    // Somebody behind the bar has seen how it stands: a mug comes flying, one in each part of the fight at the most.
    void Mugs(DareState st, TavernState tavern, double dt)
    {
        Player player = s.Player;
        if (st.Mug is { } mug)
        {
            double before = mug.For;
            mug.For += dt;
            if (before < MugFlies && mug.For >= MugFlies) Tell(DareMoment.Lands, mug.X, mug.Y);
            double dx = player.Body.X - mug.X, dy = player.Body.Y - mug.Y;
            if (mug.For >= MugFlies && player.Alive && player.Health < player.MaxHealth && dx * dx + dy * dy < 13 * 13)
            {
                player.Mend(MugMends);
                Tell(DareMoment.Drinks, mug.X, mug.Y);
                st.Mug = null;
            }
            else if (mug.For >= MugFlies + MugStands) st.Mug = null;
            return;
        }
        if (st.Mugs > st.Part || !player.Alive || player.Health > player.MaxHealth * MugWhenUnder || st.Act is DareAct.Rises or DareAct.Yields or DareAct.Leaves) return;
        if (s.Tavern.BehindTheBar(tavern) is not var (fromX, fromY)) return;
        // Somewhere near them where one can stand, and not right where they are.
        for (int k = 0; k < 12; k++)
        {
            double x = player.Body.X + tavern.Chance.Between(-34.0, 34.0), y = player.Body.Y + tavern.Chance.Between(-26.0, 26.0);
            if (Math.Abs(x - player.Body.X) + Math.Abs(y - player.Body.Y) < 16 || !s.Tavern.InHall(x, y, 0) || player.Body.Overlaps(s.World, x, y)) continue;
            st.Mug = new ThrownMug { FromX = fromX, FromY = fromY, X = x, Y = y };
            st.Mugs = st.Part + 1;
            Tell(DareMoment.Throws, fromX, fromY);
            return;
        }
    }

    // ---- as it is kept ----

    /// <summary>Puts the fight back as a save held it (Game.Saves).</summary>
    public void Resume(DareState? state) => State = state;

    /// <summary>The whole of the fight, mixed into a hash; nothing while he sits at his table.</summary>
    internal ulong Mixed(ulong h)
    {
        if (State is not { } st) return h;
        h = Hashing.Mix(h, ((ulong)st.Act << 40) | ((ulong)(uint)st.Times << 32) | ((ulong)(uint)st.Part << 24) | ((ulong)(uint)st.Turn << 8) | ((ulong)(uint)st.Again << 4) | (uint)st.Mugs);
        h = Hashing.Mix(h, ((ulong)(uint)st.Him.Heading << 1) | (st.Landed ? 1u : 0));
        foreach (double v in (ReadOnlySpan<double>)[st.For, st.Since, st.Rest, st.Near, st.Side, st.WayX, st.WayY, st.FromX, st.FromY, st.ToX, st.ToY, st.Dives, st.Away, st.Him.Body.X, st.Him.Body.Y, st.Him.Body.VX, st.Him.Body.VY, st.Him.Health, st.Him.Line, st.Him.SafeFor, st.Him.FlashFor]) h = Hashing.Mix(h, v);
        foreach (Raven r in st.Ravens)
        {
            h = Hashing.Mix(h, ((ulong)(uint)r.Number << 8) | ((ulong)r.Act << 4) | (r.Eyes ? 2u : 0) | (r.Landed ? 1u : 0));
            foreach (double v in (ReadOnlySpan<double>)[r.For, r.Body.X, r.Body.Y, r.Body.VX, r.Body.VY, r.WayX, r.WayY, r.SafeFor]) h = Hashing.Mix(h, v);
        }
        foreach (Quill q in st.Quills)
        {
            h = Hashing.Mix(h, ((ulong)q.Act << 2) | (q.Flung ? 2u : 0) | (q.Landed ? 1u : 0));
            foreach (double v in (ReadOnlySpan<double>)[q.For, q.X, q.Y, q.WayX, q.WayY, q.Left]) h = Hashing.Mix(h, v);
        }
        h = Hashing.Mix(h, ((ulong)(uint)(st.Shower + 1) << 1) | (st.Storm ? 1u : 0));
        h = Hashing.Mix(h, st.ShowerFor);
        foreach (Stroke k in st.Strokes)
            foreach (double v in (ReadOnlySpan<double>)[k.FromX, k.FromY, k.BendX, k.BendY, k.ToX, k.ToY, k.For]) h = Hashing.Mix(h, v);
        foreach (Shade e in st.Shades)
        {
            h = Hashing.Mix(h, ((ulong)(uint)e.Number << 2) | (e.Gone ? 2u : 0) | (e.Landed ? 1u : 0));
            foreach (double v in (ReadOnlySpan<double>)[e.X, e.Y, e.WayX, e.WayY, e.FromX, e.FromY, e.ToX, e.ToY]) h = Hashing.Mix(h, v);
        }
        if (st.Mug is { } mug)
            foreach (double v in (ReadOnlySpan<double>)[mug.FromX, mug.FromY, mug.X, mug.Y, mug.For]) h = Hashing.Mix(h, v);
        return h;
    }
}
