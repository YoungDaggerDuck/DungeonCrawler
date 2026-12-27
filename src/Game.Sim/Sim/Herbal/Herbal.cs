// The rare flowers of Agnete's green book, out in the world (decision 0158; the owner, 25 December 2026: "finding flowers for herbologist, etc. that also rewards exploring"). A flower is there only while an errand asks for it (Errands, ErrandLines.Agnete.cs):
// it is given a place where the errand leads to, once the world there is made, and does what makes it what it is; and nothing takes it but the player, with E or a click, once they have found out how. It is not a tile, so nothing of the world is lost to it.
//
//   Herbal.Settles.cs    where each grows
//   Herbal.Quiet.cs      the shybell, which shuts for whoever moves; the nightlamp, which opens where no flame is; the emberwort, which wants one
//   Herbal.Water.cs      the skypad, for the rod
//   Herbal.Beasts.cs     the queen of the slimes and her petal; the crab and its garden
//   Herbal.Songs.cs      the echo lilies, which want their song sung back; the rockheart, which is heard through the rock
//
// All of it that decides anything is saved and hashed.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Herbal(GameSession session)
{
    const int TS = World.TS;

    /// <summary>From how far off a flower is taken, in art pixels.</summary>
    public const double PickReach = 27;

    readonly GameSession s = session;
    readonly List<FlowerState> grows = [];

    /// <summary>The flowers that are asked for now, whether they have a place yet or not.</summary>
    public IReadOnlyList<FlowerState> Grows => grows;

    /// <summary>Raised for what is seen and heard of a flower, at a place in the world. Nothing in the simulation listens.</summary>
    public event Action<FlowerMoment, FlowerState, double, double>? Told;

    /// <summary>True once a flower is pressed in the book.</summary>
    public bool Has(Flower flower)
    {
        foreach (ErrandState line in s.Errands.Each)
            for (int step = 0; step <= line.Step && step < line.Line.Errands.Length; step++)
            {
                Lead[] leads = line.Line.Errands[step].Leads;
                for (int k = 0; k < leads.Length; k++)
                    if (leads[k].Flower == flower) return step < line.Step || line.Taken && k < line.Places.Length && line.Places[k].Met;
            }
        return false;
    }

    /// <summary>True once the player has been lent the book.</summary>
    public bool Lent
    {
        get
        {
            foreach (ErrandState line in s.Errands.Each)
                if (line.Line.Name == ErrandLines.GreenBook) return line.Taken || line.Step > 0;
            return false;
        }
    }

    /// <summary>One that is out there now; nothing if it is not asked for.</summary>
    public FlowerState? Find(Flower flower)
    {
        foreach (FlowerState f in grows)
            if (f.Kind.Is == flower) return f;
        return null;
    }

    /// <summary>One tick: what is asked for is there, and each does as it does while the player is about.</summary>
    public void Step(double dt)
    {
        if (s.TickNo % 20 == 0) Gather();
        for (int k = grows.Count - 1; k >= 0; k--)
        {
            FlowerState f = grows[k];
            if (!f.Stands || Math.Abs(f.X - s.Player.Body.X) > Rings.Active * TS || Math.Abs(f.Y - s.Player.Body.Y) > Rings.Active * TS) continue;
            f.For += dt;
            f.Since = Math.Min(9, f.Since + dt);
            switch (f.Kind.Is)
            {
                case Flower.Shybell: Shy(f, dt); break;
                case Flower.Nightlamp: Dark(f, dt); break;
                case Flower.Emberwort: Burns(f, dt); break;
                case Flower.Skypad: Drifts(f, dt); break;
                case Flower.QueensPetal: Reigns(f, dt); break;
                case Flower.CrabThrift: Scuttles(f, dt); break;
                case Flower.EchoLily: Sings(f, dt); break;
                case Flower.Rockheart: Beats(f, dt); break;
            }
        }
    }

    // What the errands ask for just now is among what grows, and nothing else is; and what has no place yet is given one, if the world is made there.
    void Gather()
    {
        for (int k = grows.Count - 1; k >= 0; k--)
            if (Asked(grows[k].Kind.Is).Wide == 0) grows.RemoveAt(k);
        foreach (ErrandState line in s.Errands.Each)
            if (line is { Taken: true, Now: { } now })
                for (int k = 0; k < now.Leads.Length && k < line.Places.Length; k++)
                    if (now.Leads[k].Flower is not Flower.None and var flower && !line.Places[k].Met && line.Places[k].At.Wide > 0 && Find(flower) == null) grows.Add(new FlowerState { Kind = Flowers.Of(flower) });
        foreach (FlowerState f in grows)
            if (!f.Stands) Settles(f, Asked(f.Kind.Is));
    }

    /// <summary>Where an errand under way says that a flower grows, in tiles; nowhere if none asks for it.</summary>
    public (int X, int Y, int Wide, int High) Asked(Flower flower)
    {
        foreach (ErrandState line in s.Errands.Each)
            if (line is { Taken: true, Now: { } now })
                for (int k = 0; k < now.Leads.Length && k < line.Places.Length; k++)
                    if (now.Leads[k].Flower == flower && !line.Places[k].Met) return line.Places[k].At;
        return default;
    }

    // Everything that can be used of them from where the player is (Wild.cs).
    internal void Offers(ref Wild.Search look)
    {
        foreach (FlowerState f in grows)
        {
            if (!f.Stands) continue;
            int which = (int)f.Kind.Is;
            switch (f.Kind.Is)
            {
                case Flower.Shybell when f.Open > 0.9: look.Offer(WildThing.Flower, which, f.X, f.Y, 22, 34, PickReach); break;
                case Flower.Nightlamp: look.Offer(WildThing.Flower, which, f.X, f.Y, 22, 28, PickReach); break;
                case Flower.Emberwort when f.Act != FlowerAct.Wakes: look.Offer(WildThing.Flower, which, f.X, f.Y, 22, 26, PickReach); break;
                // (Not to a rod: a click on it with one in hand is a throw.)
                case Flower.Skypad when s.Player.Held.IsEmpty || Items.Of(s.Player.Held.Item).Rod == 0: look.Offer(WildThing.Flower, which, f.X, f.Y, 26, 24, 5 * TS); break;
                case Flower.QueensPetal when f.Act == FlowerAct.Ripe && f.For > 0.9: look.Offer(WildThing.Flower, which, f.X, f.Y, 22, 22, PickReach); break;
                case Flower.CrabThrift when f.Act == FlowerAct.Rests && Before(f): look.Offer(WildThing.Flower, which, f.X, f.Y, 24, 30, PickReach + 3); break;
                case Flower.EchoLily when f.Act is FlowerAct.Rests or FlowerAct.Listens or FlowerAct.Ripe:
                    for (int k = 0; k < Lilies; k++) look.Offer(WildThing.Flower, which + 16 * k, f.X + LilyAt(k).X, f.Y + LilyAt(k).Y, 20, 32, 46, clicked: 84);
                    break;
                case Flower.Rockheart when f.Act == FlowerAct.Ripe: look.Offer(WildThing.Flower, which, f.X, f.Y, 22, 24, PickReach + 4); break;
            }
        }
    }

    /// <summary>The player reaches for one: what comes of it is each one's own. It says whether anything did.</summary>
    internal bool Use(int index)
    {
        if (Find((Flower)(index % 16)) is not { Stands: true } f) return false;
        switch (f.Kind.Is)
        {
            case Flower.Shybell when f.Open > 0.9:
            case Flower.Nightlamp when f.Open > 0.9:
            case Flower.Emberwort when f.Act == FlowerAct.Ripe:
            case Flower.QueensPetal when f.Act == FlowerAct.Ripe:
            case Flower.CrabThrift when f.Act == FlowerAct.Rests && Before(f):
            case Flower.Rockheart when f.Act == FlowerAct.Ripe:
                Pick(f, f.X, f.Y);
                return true;
            case Flower.Nightlamp:
                Say("Something burns here. It stays shut.");
                return false;
            case Flower.Emberwort when f.Act == FlowerAct.Rests:
                if (Flame) Catches(f);
                else Say("Cold as a coal. It wants fire.");
                return true;
            case Flower.Skypad:
                Say("Too far out for any hand. A line would reach it.");
                return false;
            case Flower.EchoLily:
                return Sung(f, index / 16);
            default:
                return false;
        }
    }

    void Say(string words) => s.Note(new Note(NoteKind.Told, words));

    // It is in the player's hand, and then in the book.
    internal void Pick(FlowerState f, double x, double y)
    {
        grows.Remove(f);
        s.Giving.Give(Items.Named(f.Kind.Name)!.Id, x, y - 8);
        Told?.Invoke(FlowerMoment.Taken, f, x, y);
        s.Errands.Found(f.Kind.Is);
    }

    void Tell(FlowerMoment moment, FlowerState f, double x, double y, string cue = "", double loud = 1)
    {
        if (cue.Length > 0) s.Sounds.At(cue, x, y, loud);
        Told?.Invoke(moment, f, x, y);
    }

    // How far the player is from it, in art pixels.
    double Away(FlowerState f)
    {
        double dx = s.Player.Body.X - f.X, dy = s.Player.Body.Y + s.Player.Body.HalfH - f.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>Puts back what a save says is out there.</summary>
    public void Resume(IEnumerable<FlowerState> saved)
    {
        grows.Clear();
        grows.AddRange(saved);
    }

    /// <summary>All of it that decides what comes next, mixed into a hash.</summary>
    internal ulong Mixed(ulong h)
    {
        foreach (FlowerState f in grows)
        {
            h = Hashing.Mix(h, ((ulong)(uint)f.Kind.Is << 56) | ((ulong)(uint)f.Act << 48) | ((ulong)(uint)f.Count << 40) | ((ulong)(uint)f.Song << 24) | ((ulong)(uint)f.Heard << 16) | ((ulong)(uint)(f.Way + 1) << 8) | ((ulong)(uint)(f.Last + 1) << 1) | (f.Stands ? 1u : 0));
            foreach (double v in (ReadOnlySpan<double>)[f.X, f.Y, f.For, f.Open, f.HomeX, f.HomeY, f.Fast, f.Since]) h = Hashing.Mix(h, v);
        }
        return h;
    }
}
