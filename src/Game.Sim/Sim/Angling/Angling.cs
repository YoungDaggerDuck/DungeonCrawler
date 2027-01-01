// Fishing (decision 0157; the owner, 25 December 2026: "Quest lines with some of the NPCs (e.g., fishing …"). With a rod in hand a press on water within its reach throws the line there. Something comes to the float after a while, sooner where bubbles rise; it nibbles, which is to be left alone, and
// takes the float under, which is to be struck, within a moment. Then it is on the line: held, the line comes in, and while the fish rests that is all there is to it; while it fights the line grows tight if it is held, and breaks if it is held too long, and let out too long it is gone. Whoever
// leans the other way than it runs has an easier line. What fish there are, where and when, is Content's Fishes.
//
//   Angling.cs         the line from the throw to the bank
//   Angling.Water.cs   where a line may lie, and where the fish are
//   Angling.Caught.cs  what is in the hand then, and what has been caught so far
//
// Nobody walks with a line out: to walk is to pull it in, once one has stood still with it. All of its chance is the session's.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Angling(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How long the swing takes, the float's flight, a nibble, what is out of the water until it is in the hand, and an empty line; and for how long before it is at the float whatever comes can be seen coming, in seconds.</summary>
    public const double Swings = 0.30, Flies = 0.42, Dips = 0.26, Lands = 0.62, ComesIn = 0.34, Seen = 2.4;

    /// <summary>For how long Grandfather lies at the bank and looks at whoever has him, until he goes home; and for how long the one that got away does, with Birger there (Errands.Waits.cs).</summary>
    public const double Meets = 4.2, MeetsAgain = 10.5;

    /// <summary>How long it takes until what is on the line is in the hand.</summary>
    public double LandsFor(AnglingState st) => st.Fish == Fishes.Grandfather ? Meets : s.Errands.Again(st) ? MeetsAgain : Lands;

    /// <summary>For how long a bite waits to be struck; and for how much longer with a sharp hook.</summary>
    public const double Window = 0.80, Sharper = 0.3;

    /// <summary>How long before it begins to fight it can be seen that it will; how long a leap lasts.</summary>
    public const double Warns = 0.30, Leap = 0.72;

    /// <summary>How much of the way a second of pulling brings in what is of common weight; how fast it goes out by itself while it rests and while it fights; and how far out it is gone.</summary>
    public const double Pulls = 0.27, Drifts = 0.05, Runs = 0.13, Free = 1.5;

    /// <summary>How far from the bank a landing net reaches, as a share of the way; and how long before something rare is at the float the little bell rings, in seconds.</summary>
    public const double Nets = 0.18, RingsAt = 1.7;

    /// <summary>How tight a line is that is pulled while nothing fights; how much less a fight tightens it for whoever leans against it.</summary>
    public const double Taut = 0.42, Leans = 0.5;

    readonly GameSession s = session;

    /// <summary>The line that is out; nothing while none is.</summary>
    public AnglingState? State { get; private set; }

    /// <summary>True while whoever fishes goes nowhere.</summary>
    public bool Holds => State != null;

    /// <summary>Something happened on the line that is to be seen: what, and where in the world.</summary>
    public event Action<AngleMoment, double, double>? Told;

    void Tell(AngleMoment moment, double x, double y, string sound, double loud = 1)
    {
        s.Sounds.At(sound, x, y, loud);
        Told?.Invoke(moment, x, y);
    }

    /// <summary>Throws the line towards a place, with the rod in hand. It says whether there was water to throw it into.</summary>
    internal bool Throw(ItemKind rod, double aimX, double aimY)
    {
        if (State != null || Reaches(rod, aimX, aimY) is not { } at) return false;
        (double bankX, double bankY) = Bank(at.X, at.Y);
        State = new AnglingState { Act = AngleAct.Swings, ToX = at.X, ToY = at.Y, X = at.X, Y = at.Y, BankX = bankX, BankY = bankY, Water = WaterAt(at.X, at.Y), Rod = rod.Id };
        s.Player.LookTo(at.X - s.Player.Body.X, at.Y - s.Player.Body.Y);
        s.Sounds.At(Cues.LineThrown, s.Player.Body.X, s.Player.Body.Y);
        return true;
    }

    /// <summary>The line is let go of at once: whoever holds it is struck, or falls, or takes something else in hand.</summary>
    public void LetGo() => State = null;

    /// <summary>Puts back what a save says of it.</summary>
    public void Resume(AnglingState? state) => State = state;

    /// <summary>One tick, after the player has moved.</summary>
    public void Step(in PlayerInput input, double dt)
    {
        if (State is not { } st) return;
        Player player = s.Player;
        if (!player.Alive || player.SwallowedBy != 0 || player.Held.Item != st.Rod)
        {
            State = null;
            return;
        }
        double before = st.For;
        st.For += dt;
        bool walks = Math.Abs(input.MoveX) + Math.Abs(input.MoveY) > 0.3;
        if (!walks) st.Stood = true;
        if (st.Act is AngleAct.Waits or AngleAct.Nibbles or AngleAct.Bites && walks && st.Stood)
        {
            PullIn(st);
            return;
        }
        ItemKind rod = Items.Of(st.Rod);
        switch (st.Act)
        {
            case AngleAct.Swings when st.For >= Swings - dt / 2:
                To(st, AngleAct.Flies);
                break;
            case AngleAct.Flies when st.For >= Flies - dt / 2:
                To(st, AngleAct.Waits);
                Tell(AngleMoment.Falls, st.X, st.Y, Cues.FloatFalls);
                // It may have come down on something that is looked for there, and has hold of it at once.
                if (s.Herbal.Hooked(st.X, st.Y) is not Items.None and var hooked)
                {
                    (st.Fish, st.Thing, st.Count) = (null, hooked, 1);
                    Strike(st);
                    break;
                }
                // Or on a chest that lies on the bottom.
                if (s.Sites.SunkenAt(st.X, st.Y) != null)
                {
                    (st.Fish, st.Thing, st.Count) = (null, Items.Sunken, 1);
                    Strike(st);
                    Note("Something heavy. Pull!");
                    break;
                }
                Comes(st, rod, false);
                break;
            case AngleAct.Waits:
                if (input.UsePressed && before > 0)
                {
                    PullIn(st);
                    break;
                }
                bool far = st.Next > RingsAt;
                st.Next -= dt;
                if (far && st.Next <= RingsAt && Has(Tackle.RodBell) && st.Fish is { Grade: >= FishGrade.Rare }) Tell(AngleMoment.Rings, s.Player.Body.X, s.Player.Body.Y, Cues.RodRings);
                if (st.Next <= 0)
                {
                    if (st.Nibbles > 0) Nibble(st);
                    else Bite(st);
                }
                break;
            case AngleAct.Nibbles:
                Nibbling(st, input, rod, dt);
                break;
            case AngleAct.Bites:
                if (input.UsePressed) Strike(st);
                else if (st.For >= Window + (rod.RodSooner > 0 ? 0.15 : 0) + (Has(Tackle.SharpHook) ? Sharper : 0))
                {
                    // It has had what it wanted. Something else will come.
                    Tell(AngleMoment.Gone, st.X, st.Y, Cues.FishGone, 0.7);
                    To(st, AngleAct.Waits);
                    Comes(st, rod, true);
                }
                break;
            case AngleAct.Fights:
                Fights(st, input, rod, dt);
                break;
            case AngleAct.Lands when s.Errands.Again(st) && st.For < MeetsAgain - dt / 2:
                s.Errands.Looks(before, st.For);
                break;
            case AngleAct.Lands when st.For >= LandsFor(st) - dt / 2:
                Take(st);
                State = null;
                break;
            case AngleAct.ComesIn when st.For >= ComesIn - dt / 2:
                State = null;
                break;
        }
    }

    static void To(AnglingState st, AngleAct act) => (st.Act, st.For) = (act, 0);

    // An empty line comes in.
    void PullIn(AnglingState st)
    {
        (st.Fish, st.Thing) = (null, Items.None);
        To(st, AngleAct.ComesIn);
        s.Sounds.At(Cues.LineIn, s.Player.Body.X, s.Player.Body.Y);
    }

    // It is settled what comes next, and when: sooner where the bubbles are, with a better rod and a better hand, and later after something was scared off.
    void Comes(AnglingState st, ItemKind rod, bool scared)
    {
        Chooses(st);
        double wait = s.Random.Between(3.6, 8.5) * (Bubbles(st.X, st.Y) ? 0.42 : 1) / (1 + rod.RodSooner + (Has(Tackle.CorkFloat) ? 0.25 : 0) + (s.Rain.At(st.X, st.Y) ? Rain.BitesSooner : 0)) / s.Player.Times(Skill.Fishing);
        st.Next = Math.Max(Seen + 0.2, wait + (scared ? 2.5 : 0));
        st.Nibbles = st.Fish is { } fish ? s.Random.Between(0, fish.Nibbles) : 0;
    }

    void Nibble(AnglingState st)
    {
        st.Nibbles--;
        To(st, AngleAct.Nibbles);
        st.Next = Dips + s.Random.Between(0.45, 1.2);
        Tell(AngleMoment.Dips, st.X, st.Y, Cues.FishNibbles, 0.7);
    }

    // The float goes down a little and is up again. Whoever strikes now has struck too soon.
    void Nibbling(AnglingState st, in PlayerInput input, ItemKind rod, double dt)
    {
        if (input.UsePressed)
        {
            Tell(AngleMoment.TooSoon, st.X, st.Y, Cues.FishGone, 0.8);
            To(st, AngleAct.Waits);
            Comes(st, rod, true);
            return;
        }
        st.Next -= dt;
        if (st.Next > 0) return;
        if (st.Nibbles > 0) Nibble(st);
        else Bite(st);
    }

    void Bite(AnglingState st)
    {
        To(st, AngleAct.Bites);
        Tell(AngleMoment.Under, st.X, st.Y, Cues.FishBites);
    }

    void Strike(AnglingState st)
    {
        To(st, AngleAct.Fights);
        (st.Far, st.Tight, st.Fighting, st.Leaping, st.Fought, st.Dived, st.Aside) = (1, 0.2, false, false, 0, 0, 0);
        st.Side = s.Random.Chance(0.5) ? 1 : -1;
        st.Next = st.Fish is { } fish ? s.Random.Between(0.5, fish.Rests.Least) : 0;
        Tell(AngleMoment.Struck, st.X, st.Y, Cues.FishStruck);
    }

    // One tick with something on the line.
    void Fights(AnglingState st, in PlayerInput input, ItemKind rod, double dt)
    {
        bool pulls = input.UseHeld;
        // One that no line holds (Errands): it takes it as one takes a biscuit.
        if (s.Errands.Slips(st) && st.For > 1.5)
        {
            Tell(AngleMoment.Breaks, st.X, st.Y, Cues.LineBreaks);
            Note("One pull. That was no ordinary fish.");
            PullIn(st);
            s.Errands.Did("met-him");
            return;
        }
        double holds = (1 + rod.RodHolds + s.Player.Bag.HoldsLine + (Has(Tackle.WhiskerLine) ? 0.4 : 0)) * s.Player.Times(Skill.Fishing), weight = 1.15;
        if (st.Fish is { } fish)
        {
            weight = fish.Weight;
            st.Next -= dt;
            if (st.Next <= 0) Turns(st, fish);
            // Which way it runs, across the line; whoever leans the other way holds it easier.
            (double ux, double uy) = Out(st);
            double lean = -(input.MoveX * -uy + input.MoveY * ux) * st.Side;
            if (st.Fighting)
            {
                double less = lean > 0.4 ? Leans : 1;
                if (pulls) st.Tight += (st.Leaping ? 1.55 : fish.Strength) * less / holds * dt;
                else st.Tight = Near(st.Tight, 0.16, 1.7 * dt);
                st.Far += pulls ? lean > 0.4 ? -Pulls * 0.35 / weight * dt : 0 : Runs * Math.Min(1.4, fish.Strength) / Math.Sqrt(weight) * dt;
                if (!st.Leaping) st.Aside = Math.Clamp(st.Aside + st.Side * 30 * Math.Min(1.3, fish.Strength) * dt, -26, 26);
            }
            else
            {
                st.Tight = Near(st.Tight, pulls ? Taut : 0, (pulls ? 1.5 : 2.4) * dt);
                st.Far += pulls ? -Pulls / weight * dt : Drifts * dt;
                st.Aside -= Math.Clamp(st.Aside, -14 * dt, 14 * dt);
            }
            // The great ones go down again, each time one thinks they are had.
            if (st.Dived < fish.Dives && st.Far <= 1 - (st.Dived + 1.0) / (fish.Dives + 1))
            {
                st.Dived++;
                (st.Fighting, st.Leaping, st.Side) = (true, false, -st.Side);
                st.Next = fish.Fights.Most * 1.4;
                st.Far += 0.16;
                Tell(AngleMoment.Dives, st.X, st.Y, Cues.FishDives);
            }
        }
        else
        {
            // Some thing: it hangs there, and comes.
            if (st.Thing == Items.Sunken) weight = 2.4;
            st.Tight = Near(st.Tight, pulls ? 0.5 : 0, 1.5 * dt);
            st.Far += pulls ? -Pulls / weight * dt : 0;
        }
        if (pulls && (!st.Fighting || st.Tight < 1) && s.TickNo % 7 == 0) s.Sounds.At(Cues.LineTurns, s.Player.Body.X, s.Player.Body.Y, 0.35 + 0.5 * st.Tight);
        // The net does the last of the way.
        if (Has(Tackle.LandingNet) && !st.Fighting && st.Far <= Nets) st.Far = 0;
        Lies(st);
        if (st.Tight >= 1)
        {
            Tell(AngleMoment.Breaks, st.X, st.Y, Cues.LineBreaks);
            Note("The line broke. Let go while it fights.");
            PullIn(st);
        }
        else if (st.Far >= Free)
        {
            Tell(AngleMoment.GotAway, st.X, st.Y, Cues.FishGone);
            Note("It got away. Pull while it rests.");
            PullIn(st);
        }
        else if (st.Far <= 0)
        {
            To(st, AngleAct.Lands);
            (st.Fighting, st.Leaping) = (false, false);
            Tell(AngleMoment.Out, st.BankX, st.BankY, Cues.FishOut);
        }
    }

    // It begins to fight, or to rest again.
    void Turns(AnglingState st, FishKind fish)
    {
        if (st.Fighting)
        {
            if (st.Leaping) Tell(AngleMoment.FallsBack, st.X, st.Y, Cues.FishFalls);
            (st.Fighting, st.Leaping) = (false, false);
            // The longer it goes on, the more tired it is.
            st.Next = s.Random.Between(fish.Rests.Least, fish.Rests.Most) * (1 + 0.08 * Math.Min(6, st.Fought));
            return;
        }
        st.Fighting = true;
        st.Fought++;
        st.Side = s.Random.Chance(0.7) ? -st.Side : st.Side;
        st.Leaping = fish.Leaps && s.Random.Chance(0.6);
        st.Next = st.Leaping ? Leap : s.Random.Between(fish.Fights.Least, fish.Fights.Most);
        Tell(st.Leaping ? AngleMoment.Leaps : AngleMoment.Fights, st.X, st.Y, st.Leaping ? Cues.FishLeaps : Cues.FishFights);
    }

    static double Near(double now, double to, double most) => now + Math.Clamp(to - now, -most, most);

    void Note(string words) => s.Note(new Note(NoteKind.Told, words));

    /// <summary>All of it that decides what comes next, mixed into a hash.</summary>
    internal ulong Mixed(ulong h)
    {
        foreach ((int count, int best) in log) h = Hashing.Mix(h, ((ulong)(uint)count << 32) | (uint)best);
        h = Hashing.Mix(h, (ulong)(uint)Tackle);
        if (State is not { } st) return h;
        h = Hashing.Mix(h, ((ulong)(uint)st.Act << 60) | ((ulong)st.Rod << 40) | ((ulong)st.Thing << 24) | ((ulong)(uint)st.Count << 12) | ((ulong)(uint)st.Nibbles << 8) | ((ulong)(uint)(st.Side + 1) << 4) | (st.Fighting ? 1u : 0) | (st.Leaping ? 2u : 0) | (st.Stood ? 4u : 0));
        h = Hashing.Mix(h, ((ulong)(uint)Hash.Text(st.Fish?.Name ?? "") << 32) | ((ulong)(uint)st.Fought << 8) | (uint)st.Dived);
        foreach (double v in (ReadOnlySpan<double>)[st.For, st.Next, st.ToX, st.ToY, st.X, st.Y, st.Long, st.Far, st.Tight, st.Aside]) h = Hashing.Mix(h, v);
        return h;
    }
}
