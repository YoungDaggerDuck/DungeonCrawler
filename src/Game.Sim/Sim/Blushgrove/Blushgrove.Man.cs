// The old man of the tea house (Blushgrove.cs is the hub; the owner: "drop the frog. More like old man NPC vibe"). He waits by the way in for whoever comes, thinks of tea leaves, and goes home, or goes when it grows dark. There he stands at his counter by day and sits by his fire of an
// evening; and of the evenings after the old cherry woke he sits at the table under it. Brought four new leaves he fills a cup; when his guest has drunk it he gives them a hat, and later on a flask to take along each time. With nothing brought he thinks of
// whatever there is still to do: that is all the telling there is.
//
// He goes on foot along ways of the plan, each from his counter or to it, so wherever he has to be next he first goes to his counter.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Blushgrove
{
    /// <summary>How fast he walks, in pixels a second; how long he thinks before he goes; how many leaves a cup takes; how long he pours; how long after the cup he thinks of the hat.</summary>
    public const double ManSpeed = 34, ThinksFor = 2.4, PoursFor = 2.3, HatAfter = 1.2, ReadsFor = 3.4;
    public const int LeavesForACup = 4;

    /// <summary>How much health a cup gives back.</summary>
    public const double CupMends = 40;

    // His ways, and how far along each its corners are.
    static readonly (int X, int Y)[][] ways = [BlushgrovePlan.Way, BlushgrovePlan.ToChair, BlushgrovePlan.ToTable];
    static readonly double[][] lengths = [Lengths(BlushgrovePlan.Way), Lengths(BlushgrovePlan.ToChair), Lengths(BlushgrovePlan.ToTable)];

    static double[] Lengths((int X, int Y)[] way)
    {
        var far = new double[way.Length];
        for (int k = 1; k < way.Length; k++) far[k] = far[k - 1] + Math.Sqrt(Math.Pow(way[k].X - way[k - 1].X, 2) + Math.Pow(way[k].Y - way[k - 1].Y, 2));
        return far;
    }

    // Which way leads from one of his places to another, and whether it is gone from its beginning: the way home runs to the counter, the others from it.
    static (int Way, bool Onward) WayBetween(GroveSeat from, GroveSeat to) => (from, to) switch
    {
        (GroveSeat.Gate, _) => (0, true),
        (_, GroveSeat.Chair) => (1, true),
        (GroveSeat.Chair, _) => (1, false),
        (_, GroveSeat.Table) => (2, true),
        (GroveSeat.Table, _) => (2, false),
        _ => (0, true),
    };

    /// <summary>True while he is on his way from one of his places to another.</summary>
    public static bool ManWalks(GroveState st) => st.ManFrom != st.Man;

    /// <summary>Where he is, in the world's art pixels.</summary>
    public static (double X, double Y) ManAt(GroveState st)
    {
        (int which, bool onward) = WayBetween(st.ManFrom, st.Man);
        (int X, int Y)[] way = ways[which];
        double[] far = lengths[which];
        double gone = ManWalks(st) ? onward ? st.ManGone : far[^1] - st.ManGone : st.Man switch { GroveSeat.Gate => 0, GroveSeat.Counter => -1, _ => far[^1] };
        if (gone < 0 && !ManWalks(st)) (way, far, gone) = (ways[1], lengths[1], 0); // at his counter: where the way to his chair begins
        else if (!ManWalks(st) && st.Man != GroveSeat.Gate) (way, far, gone) = (ways[(int)st.Man - 1], lengths[(int)st.Man - 1], lengths[(int)st.Man - 1][^1]);
        int k = 1;
        while (k < far.Length - 1 && far[k] < gone) k++;
        double u = Math.Clamp((gone - far[k - 1]) / Math.Max(1e-6, far[k] - far[k - 1]), 0, 1);
        ((int ax, int ay), (int bx, int by)) = (way[k - 1], way[k]);
        return (st.X * TS + ax + (bx - ax) * u, st.Y * TS + ay + (by - ay) * u);
    }

    // Where he means to be.
    static GroveSeat Wanted(GroveState st) =>
        st.Man == GroveSeat.Gate ? (st.Told && st.ManFor >= ThinksFor) || st.Dusk > 0.55 || Awake(st) ? GroveSeat.Counter : GroveSeat.Gate : st.Tea != 0 ? GroveSeat.Counter : Party(st) ? GroveSeat.Table : st.Dusk > 0.55 ? GroveSeat.Chair : GroveSeat.Counter;

    void Man(GroveState st, double dt)
    {
        st.ManFor += dt;
        // (With something in his sleeve he shows it to whoever is near.)
        if (Owes(st) && s.TickNo % HintsEvery == 0 && s.Giving.Now == null && ManAt(st) is var (mx, my) && Math.Max(Math.Abs(s.Player.Body.X - mx), Math.Abs(s.Player.Body.Y - my)) < HintsWithin) Think(st, GroveThought.Heart);
        if (ManWalks(st))
        {
            st.ManGone += ManSpeed * dt;
            if (st.ManGone >= lengths[WayBetween(st.ManFrom, st.Man).Way][^1]) (st.ManFrom, st.ManGone, st.ManFor) = (st.Man, 0, 0);
        }
        else if (Wanted(st) is { } to && to != st.Man)
        {
            if (st.Man == GroveSeat.Gate) Tell(GroveMoment.ManGoes, ManAt(st).X, ManAt(st).Y);
            (st.ManFrom, st.Man, st.ManGone, st.ManFor) = (st.Man, st.Man == GroveSeat.Counter ? to : GroveSeat.Counter, 0, 0);
        }
        if (st.Tea == 0 || st.Man != GroveSeat.Counter || ManWalks(st)) return;
        double before = st.TeaFor;
        st.TeaFor += dt;
        // (Below 0 he still reads: MeetMan.)
        if (st.Tea == 1 && before <= 0 && st.TeaFor > 0) Tell(GroveMoment.Pours, ManAt(st).X, ManAt(st).Y);
        if (st.Tea == 1 && st.TeaFor >= PoursFor)
        {
            (double x, double y) = Pixel(st, BlushgrovePlan.Cup);
            if ((st.Gave & Hat) != 0)
            {
                // Whoever has had his tea before takes it along; but the second time he has folded something out of lantern paper while the water was hot (decision 0247).
                (st.Tea, st.TeaFor) = (0, 0);
                bool folded = (st.Gave & Cranes) == 0;
                st.Gave |= Cranes;
                s.Giving.Give(folded ? Items.PaperCranes : Items.TeaFlask, x, y);
                return;
            }
            (st.Tea, st.TeaFor) = (2, 0);
            Tell(GroveMoment.CupReady, x, y);
        }
        if (st.Tea == 3 && before < HatAfter && st.TeaFor >= HatAfter) Think(st, GroveThought.Hat);
    }

    void Think(GroveState st, GroveThought thought)
    {
        (double x, double y) = ManAt(st);
        Tell(GroveMoment.Thinks, x, y, (int)thought);
    }

    // E at him, or a click.
    void MeetMan(GroveState st)
    {
        if (!st.Told) (st.Told, st.ManFor) = (true, 0);
        if (Owes(st))
        {
            // All that can be done there has been done: he has kept a branch of the old tree, for whoever would wake it (decision 0238).
            st.Gave |= Branch;
            (double bx, double by) = ManAt(st);
            s.Giving.Give(Items.Petalfall, bx, by - 14);
            return;
        }
        if (st.Tea == 3)
        {
            (st.Tea, st.TeaFor) = (0, 0);
            st.Gave |= Hat;
            (double hx, double hy) = Pixel(st, BlushgrovePlan.Cup);
            s.Giving.Give(Items.BlossomHat, hx + 8, hy + 2);
            return;
        }
        if (st.Man != GroveSeat.Gate && !ManWalks(st) && st.Tea == 0 && !Party(st) && s.Player.Bag.CountInSlots(Items.OldLetter) > 0)
        {
            // A letter that is sixty years late (decision 0158): he reads it, twice; and then he puts the kettle on, and asks for no leaves.
            s.Player.Bag.TakeOut(Items.OldLetter, 1, s.Player.Slot);
            (st.Tea, st.TeaFor) = (1, -ReadsFor);
            Think(st, GroveThought.Heart);
            s.Note(new Note(NoteKind.Told, "He reads it. Then he reads it again."));
            s.Errands.Did("letter");
            return;
        }
        if (st.Man != GroveSeat.Gate && st.Tea == 0 && !Party(st) && s.Player.Bag.CountInSlots(Items.TeaLeaves) >= LeavesForACup)
        {
            s.Player.Bag.TakeOut(Items.TeaLeaves, LeavesForACup, s.Player.Slot);
            (st.Tea, st.TeaFor) = (1, 0);
            (double x, double y) = ManAt(st);
            Tell(GroveMoment.TakesLeaves, x, y);
            return;
        }
        Think(st, ToDo(st));
    }

    // How often he thinks of it while he has something to give, in ticks, and of whom, in art pixels.
    const int HintsEvery = 300;
    const double HintsWithin = 88;

    /// <summary>True once everything there has been given but what he keeps himself: whoever comes to him then is given that.</summary>
    static bool Owes(GroveState st) => st.Tea == 0 && (st.Gave & (AllButTheBranch | Branch)) == AllButTheBranch;

    /// <summary>What there is still to do there, as he thinks of it.</summary>
    public GroveThought ToDo(GroveState st) =>
        (st.Gave & Hat) == 0 ? GroveThought.Leaf : (st.Gave & Pearl) == 0 ? GroveThought.Koi : (st.Gave & Robe) == 0 ? GroveThought.Bell : Awake(st) ? GroveThought.Heart : st.Flame || Burning(st) > 0 ? GroveThought.Lantern : GroveThought.Flame;
}
