// What is given to the light thieves, and what they give (Wicks.cs is the hub; decision 0217). E at their heap with something bright in the hand (WickPlan.Brightness) gives it to them. They hop for joy, and then three of them bring something out of the heap, each its own, and set it down before it: a light, something found, and itself, for
// one of them would like to come along. One may be taken; what is left they take back. They wait for it, however long. With nothing bright in the hand E gives back every torch that was the player's.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Wicks
{
    /// <summary>How long they are glad, in seconds; how many hours nobody goes out for a torch after a gift, for each step of its brightness, and after they have given back what they took.</summary>
    public const double Glad = 2.0, StillFor = 48, ShameFor = 10;

    /// <summary>From how far off one of the three can be taken, in art pixels.</summary>
    public const double Taking = 26;

    // Where whoever shows a thing stands: at its left hand.
    static (double X, double Y) ShowOf(WickDen d, int which) => (d.X * TS + WickPlan.Shows[which].X + (which == WickPlan.Along ? 0 : -13), d.Y * TS + WickPlan.Shows[which].Y - (which == WickPlan.Along ? 0 : 1));

    WickDen? DenOf(int x, int y) => dens.Find(d => d.Here && x >= d.X && y >= d.Y && x < d.X + WickPlan.Wide && y < d.Y + WickPlan.High);

    /// <summary>What can be used of theirs: the heap, while there is anything to give or to have back, and each of the three things that lie there.</summary>
    internal void Offers(ref Wild.Search look)
    {
        for (int n = 0; n < dens.Count; n++)
        {
            WickDen d = dens[n];
            if (!d.Here) continue;
            double x = d.X * TS + WickPlan.Foot.X, y = d.Y * TS + WickPlan.Foot.Y;
            if (!d.Owes && (d.Taken > 0 || WickPlan.Brightness(s.Player.Held.Item) > 0)) look.Offer(WildThing.Wicks, n * 4 + 3, x, y, 48, 40, 40);
            foreach (Wick w in d.Folk)
                if (w.Act == WickAct.Shows) look.Offer(WildThing.Wicks, n * 4 + w.Thing, d.X * TS + WickPlan.Shows[w.Thing].X, d.Y * TS + WickPlan.Shows[w.Thing].Y, 18, 24, Taking);
        }
    }

    internal bool Use(int index)
    {
        if (index < 0 || index >= dens.Count * 4) return false;
        WickDen d = dens[index / 4];
        return d.Here && (index % 4 == 3 ? AtHeap(d) : Chooses(d, index % 4));
    }

    bool AtHeap(WickDen d)
    {
        if (d.Owes) return false;
        double x = d.X * TS + WickPlan.Foot.X, y = d.Y * TS + WickPlan.Foot.Y;
        ushort held = s.Player.Held.Item;
        int how = WickPlan.Brightness(held);
        if (how > 0)
        {
            s.Player.Bag.Take(s.Player.Slot, 1);
            (d.Gave, d.Owes, d.Cheer, d.Gifts, d.Quiet) = (how, true, Glad, d.Gifts + 1, Now + StillFor * how);
            foreach (Wick w in d.Folk)
                if (w.Act is WickAct.Rests or WickAct.Goes or WickAct.Stares or WickAct.Sorry) w.Does(WickAct.Cheers);
            s.Sounds.At(Cues.WickCheers, x, y);
            Tell(WickMoment.Given, x, y, held);
            return true;
        }
        if (d.Taken == 0) return false;
        s.Drops.Burst(Items.Torch, d.Taken, x, y + 6);
        (d.Taken, d.Quiet) = (0, Now + ShameFor);
        foreach (Wick w in d.Folk)
        {
            if (w.Act is not (WickAct.Rests or WickAct.Goes or WickAct.Stares)) continue;
            w.Self.Turn(s.Player.Body.X - w.Self.X, s.Player.Body.Y - w.Self.Y);
            w.Does(WickAct.Sorry);
        }
        s.Sounds.At(Cues.WickSqueaks, x, y);
        Tell(WickMoment.GivesBack, x, y);
        return true;
    }

    // They have been glad long enough: three of them go for something.
    void StepGifts(WickDen d, double dt)
    {
        if (d.Cheer <= 0) return;
        d.Cheer = d.Cheer - dt < dt / 2 ? 0 : d.Cheer - dt;
        if (d.Cheer > 0) return;
        for (int which = 0; which < 3; which++)
        {
            (double tx, double ty) = ShowOf(d, which);
            Wick? best = null;
            double least = double.MaxValue;
            foreach (Wick w in d.Folk)
            {
                if (w.Thing >= 0 || w.Torch) continue;
                double far = Math.Abs(w.Self.X - tx) + Math.Abs(w.Self.Y - ty);
                if (far < least) (least, best) = (far, w);
            }
            if (best == null) continue;
            best.Thing = which;
            best.Does(which == WickPlan.Along ? WickAct.Brings : WickAct.Fetches);
        }
    }

    void StepShowing(WickDen d, Wick w, int k, double dt)
    {
        Walker self = w.Self;
        double heapX = d.X * TS + WickPlan.Foot.X + (w.Thing == 0 ? -20 : 22), heapY = d.Y * TS + WickPlan.Foot.Y + 9;
        bool lost;
        switch (w.Act)
        {
            case WickAct.Fetches:
                if (s.Wayfinding.Walk(self, heapX, heapY, Goes, dt, out lost) || lost) w.Does(WickAct.Brings);
                return;
            case WickAct.Brings:
                (double x, double y) = ShowOf(d, w.Thing);
                if (s.Wayfinding.Walk(self, x, y, Strolls * 1.4, dt, out lost) || lost)
                {
                    self.Way = SpotWay.South;
                    w.Does(WickAct.Shows);
                }
                return;
            case WickAct.Shows:
                if (OffPlayer(self) < 6 * TS) self.Turn(s.Player.Body.X - self.X, s.Player.Body.Y + s.Player.Body.HalfH - self.Y);
                return;
            default:
                if (w.Thing != WickPlan.Along && !s.Wayfinding.Walk(self, heapX, heapY, Goes, dt, out lost) && !lost) return;
                w.Thing = -1;
                Another(d, w, k);
                return;
        }
    }

    // One of the three is taken; the others are carried back.
    bool Chooses(WickDen d, int which)
    {
        Wick? of = d.Folk.Find(w => w.Act == WickAct.Shows && w.Thing == which);
        if (of == null || !d.Owes) return false;
        double x = d.X * TS + WickPlan.Shows[which].X, y = d.Y * TS + WickPlan.Shows[which].Y;
        if (which == WickPlan.Along) Joins(d, of);
        else
        {
            (ushort item, int count) = WickPlan.Offer(d.X, d.Y, d.Gifts, d.Gave, which);
            if (count == 1) s.Giving.Give(item, x, y);
            else s.Drops.Burst(item, count, x, y - 4);
            of.Thing = -1;
            of.Does(WickAct.Rests);
            of.Stays = 3;
        }
        d.Owes = false;
        foreach (Wick w in d.Folk)
            if (w.Thing >= 0) w.Does(WickAct.Returns);
        s.Sounds.At(Cues.WickSqueaks, x, y);
        Tell(WickMoment.Chosen, x, y, which);
        return true;
    }
}
