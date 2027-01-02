// The hermit (milestone 29, decision 0215; the owner chose him from picture 114): he lives in his hollow, goes about in it by himself, and sleeps by his stove at night. Asked with E or a click, he says something: once a day it is a secret, a place in the world the player has not found, which
// goes on to their map. And there is his kettle, for anybody: three things go in, one by one out of the hand, it boils, and what has come of it is drunk (Brews.cs).
//
//   Hermit.Kettle.cs    what goes in, and what comes of it

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Hermit(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How fast he walks, in art pixels a second; how near the player is for a word with him; and how long he is somewhere, in seconds, at the least and at the most.</summary>
    public const double Pace = 24, Reach = 30, StaysLeast = 14, StaysMost = 40;

    // How long nobody has been near before he is somewhere else when they come back.
    const int Forgets = 60 * 60;

    readonly GameSession s = session;

    /// <summary>How it stands with him; nothing until somebody has come near his hollow.</summary>
    public HermitState? State { get; private set; }

    /// <summary>Raised as he says something, and for what is seen and heard: what, where in art pixels, and a number that goes with it.</summary>
    public event Action<string>? Says;
    public event Action<HermitMoment, double, double, int>? Told;

    /// <summary>One tick, after the player has moved.</summary>
    public void Step(double dt)
    {
        StepSprouts();
        if (State == null)
        {
            if (PlaceFinder.Near(s, "hermit", HermitPlan.Wide, HermitPlan.High, Tiles.Kettle, HermitPlan.KettleAt) is not { } at) return;
            State = new HermitState { X = at.X, Y = at.Y, Seen = s.TickNo };
            Settles(State);
        }
        HermitState st = State;
        if (!Rings.Within(s.Player.Body, st.X, st.Y, HermitPlan.Wide, HermitPlan.High, Rings.Ready)) return;
        if (s.TickNo - st.Seen > Forgets) Settles(st);
        st.Seen = s.TickNo;
        StepKettle(st, dt);
        Walker w = st.Self;
        (w.PreviousX, w.PreviousY) = (w.X, w.Y);
        if (st.Tells > 0)
        {
            st.Tells = Math.Max(0, st.Tells - dt);
            return;
        }
        HermitSpot spot = HermitPlan.Spots[st.Spot];
        if (!st.There)
        {
            if (s.Wayfinding.Walk(w, st.X * TS + spot.X, st.Y * TS + spot.Y, Pace, dt, out bool lost)) (st.There, w.Way, st.Stays) = (true, spot.Way, Lot(st, 1) * (StaysMost - StaysLeast) + StaysLeast);
            // (Somebody has built across his way: he stays where he is, and thinks of something else.)
            else if (lost) (st.There, st.Spot, st.Stays) = (false, Next(st), 0);
            return;
        }
        w.Way = spot.Way;
        st.Stays -= dt;
        if (st.Stays > 0 || spot.Act == HermitAct.Sleeps && Night) return;
        (st.Spot, st.There) = (Next(st), false);
    }

    bool Night => s.Tavern.Hour is >= HermitPlan.ToBed or < HermitPlan.Up;

    /// <summary>True while he sleeps.</summary>
    public bool Asleep => State is { There: true } st && HermitPlan.Spots[st.Spot].Act == HermitAct.Sleeps;

    // Where he goes next: to bed when it is late; else to his kettle every other time, and between that wherever he has not been last. No chance is drawn for it: it is of the tick alone.
    int Next(HermitState st)
    {
        int bed = HermitPlan.Spots.Length - 1;
        if (Night) return bed;
        if (st.Spot != 0 && Lot(st, 2) < 0.5) return 0;
        int next = 1 + (int)(Lot(st, 3) * (bed - 1));
        return next == st.Spot ? 1 + next % (bed - 1) : next;
    }

    double Lot(HermitState st, int what) => Hash.Bits(st.X + (int)(s.TickNo >> 3), st.Y, 0xE1D0 + what) / 4294967296.0;

    // Puts him where he would be by now.
    void Settles(HermitState st)
    {
        st.Spot = Next(st);
        HermitSpot spot = HermitPlan.Spots[st.Spot];
        st.Self.Put(st.X * TS + spot.X, st.Y * TS + spot.Y, spot.Way);
        (st.There, st.Stays, st.Tells) = (true, StaysLeast, 0);
    }

    internal void Offers(ref Wild.Search look)
    {
        if (State is { } st) look.Offer(WildThing.Hermit, 0, st.Self.X, st.Self.Y, 20, 30, Reach);
    }

    /// <summary>A word with him.</summary>
    internal bool Speaks()
    {
        if (State is not { } st) return false;
        if (Asleep && Night)
        {
            Say(HermitLines.Woken);
            return true;
        }
        st.Tells = 3.2;
        st.Self.Turn(s.Player.Body.X - st.Self.X, s.Player.Body.Y - st.Self.Y);
        if (!st.Met)
        {
            st.Met = true;
            Say(HermitLines.First);
        }
        else if (st.ToldOn != s.Tavern.DayNo && Secret(st.X, st.Y) is { } place)
        {
            st.ToldOn = s.Tavern.DayNo;
            s.Chart.Tell(place);
            Say(HermitLines.Of(s.Camps.NameOf(place.Name, place.X, place.Y) ?? place.Name)!);
            s.Sounds.At(Cues.HermitMarks, st.Self.X, st.Self.Y);
            Told?.Invoke(HermitMoment.Marks, st.Self.X, st.Self.Y, 0);
        }
        else Say(HermitLines.Besides[st.Said++ % HermitLines.Besides.Length]);
        return true;
    }

    /// <summary>The nearest place to a tile he has a word for that the player has neither found nor been told of. (Whoever sleeps in a nightcap dreams of such a one too: decision 0284.)</summary>
    internal ChartPlace? Secret(int x, int y)
    {
        if (s.Generation.Plan is not { } plan) return null;
        ChartPlace? best = null;
        long least = long.MaxValue;
        foreach (Laid laid in plan.Landmarks.Everywhere())
        {
            string name = plan.Structures.All[laid.Kind].Kind.Name;
            var place = new ChartPlace(name, laid.X, laid.Y, laid.Width, laid.Height);
            // (A clearing in which nobody lives is no secret.)
            if (HermitLines.Of(s.Camps.NameOf(name, laid.X, laid.Y) ?? name) == null) continue;
            if (s.Chart.Knows(place)) continue;
            long dx = place.Middle.X - x, dy = place.Middle.Y - y, far = dx * dx + dy * dy;
            if (far < least) (least, best) = (far, place);
        }
        return best;
    }

    void Say(string words) => Says?.Invoke(words);

    void Tell(HermitMoment moment, double x, double y, int number = 0) => Told?.Invoke(moment, x, y, number);

    /// <summary>True for a tile he stands in or is about to walk on to, so that a door stays open for him.</summary>
    internal bool Near(int x, int y) => State is { } st && Math.Abs(st.Self.X - (x + 0.5) * TS) < 18 && Math.Abs(st.Self.Y - (y + 0.5) * TS) < 18;

    internal void Resume(HermitState? state) => State = state;

    internal ulong Mixed(ulong h)
    {
        if (State is not { } st) return h;
        h = st.Self.Mixed(Hashing.Mix(h, ((ulong)(uint)st.X << 32) | (uint)st.Y));
        foreach (double v in (ReadOnlySpan<double>)[st.Stays, st.Tells, st.Boils]) h = Hashing.Mix(h, v);
        h = Hashing.Mix(h, (uint)(st.Spot | (st.There ? 64 : 0) | (st.Met ? 128 : 0)) | (ulong)(uint)st.ToldOn << 8 | (ulong)(uint)st.Said << 40);
        h = Hashing.Mix(h, (ulong)st.Seen);
        foreach (MealKind kind in st.In) h = Hashing.Mix(h, (ulong)kind + 1);
        return h;
    }
}
