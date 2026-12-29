// The light thieves (milestone 29, decision 0217; the owner chose them of picture 120, 29 December 2026: "A torch of yours is gone, and a small light bobs off down the tunnel. Follow it. They do not fight."): little ones of wax, who love whatever shines. Six of them live round a hill of wax in the stone (WickPlan.cs). While somebody
// is near, one of them goes out now and then and carries off a torch that stands within some forty tiles, burning, so that one sees it go. They are harmed by nothing and harm nobody. Something bright in the player's hand draws them after it; given to them, they set out three things for it, of which one may be taken.
//
//   Wicks.Takes.cs     how a torch is found, taken and carried home, and what comes of being caught
//   Wicks.Gifts.cs     what is given to them and what they give, and torches given back
//   Wicks.Along.cs     one that comes along with the player for a day or more
//
// Nothing here draws a chance: what each does next is a number of its den, itself and the tick.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Wicks(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How fast one goes about at home, after something bright, out for a torch, home with one, and away from whoever has caught it, in art pixels a second.</summary>
    public const double Strolls = 30, Follows = 62, Goes = 60, Carries = 60, Runs = 104;

    /// <summary>From how far off, in art pixels, one sees something bright, and how many come to look; how near they stand to it.</summary>
    public const double Sees = 7.5 * TS, Forgets = 11 * TS, Stands = 21;
    public const int Come = 4;

    readonly GameSession s = session;
    readonly List<WickDen> dens = [];
    (int Cx, int Cy)? looked;

    /// <summary>What there is to be seen and heard: what, where in art pixels, and a number that goes with it.</summary>
    public event Action<WickMoment, double, double, int>? Told;

    /// <summary>The dens somebody has come near.</summary>
    public IReadOnlyList<WickDen> Dens => dens;

    double Now => s.Tavern.Hours;

    /// <summary>One tick, after the player has moved.</summary>
    public void Step(double dt)
    {
        StepFriend(dt);
        if (s.Generation.Plan is not { } plan) return;
        (int, int) chunk = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        if (looked != chunk)
        {
            looked = chunk;
            Finds(plan);
        }
        for (int k = 0; k < dens.Count; k++)
        {
            WickDen d = dens[k];
            if (!d.Here)
            {
                if (Rings.Within(s.Player.Body, d.X, d.Y, WickPlan.Wide, WickPlan.High, Rings.Ready) && s.World.GetTile(TileLayer.Object, d.X + WickPlan.Heap.X, d.Y + WickPlan.Heap.Y) == Tiles.WickHeap) Arrives(d);
                continue;
            }
            if (!Rings.Within(s.Player.Body, d.X, d.Y, WickPlan.Wide, WickPlan.High, Rings.Leaves)) Parts(d);
            else StepDen(d, dt);
        }
    }

    void Finds(Plan plan)
    {
        int x = Num.FloorToInt(s.Player.Body.X / TS), y = Num.FloorToInt(s.Player.Body.Y / TS);
        foreach (Laid laid in plan.PlacedIn(x - Rings.Ready, y - Rings.Ready, x + Rings.Ready, y + Rings.Ready))
            if (plan.Structures.All[laid.Kind].Kind.Name == "wick-den" && !dens.Exists(d => d.X == laid.X && d.Y == laid.Y)) dens.Add(new WickDen { X = laid.X, Y = laid.Y });
    }

    // The player comes near: they are all at home; and if something is owed, it lies there.
    void Arrives(WickDen d)
    {
        (d.Here, d.Cheer, d.Next) = (true, 0, FirstOut);
        d.Folk.Clear();
        for (int k = 0; k < WickPlan.Many; k++)
        {
            var w = new Wick { Spot = (k * 5 + (int)(Now / 7)) % WickPlan.Spots.Length, Stays = 2 + 9 * Lot(d, k, 1) };
            (double x, double y) = WickPlan.Spots[w.Spot];
            w.Self.Put(d.X * TS + x, d.Y * TS + y, SpotWay.South);
            ToHeap(d, w);
            d.Folk.Add(w);
        }
        if (!d.Owes) return;
        for (int k = 0; k < 3; k++)
        {
            Wick w = d.Folk[k];
            (double x, double y) = ShowOf(d, k);
            w.Thing = k;
            w.Self.Put(x, y, SpotWay.South);
            w.Does(WickAct.Shows);
        }
    }

    static void Parts(WickDen d)
    {
        d.Here = false;
        d.Folk.Clear();
    }

    void StepDen(WickDen d, double dt)
    {
        StepGifts(d, dt);
        StepOut(d, dt);
        int bright = d.Owes ? 0 : WickPlan.Brightness(s.Player.Held.Item), staring = 0;
        foreach (Wick w in d.Folk)
            if (w.Act == WickAct.Stares) staring++;
        for (int k = 0; k < d.Folk.Count; k++)
        {
            Wick w = d.Folk[k];
            Walker self = w.Self;
            w.For += dt;
            (self.PreviousX, self.PreviousY) = (self.X, self.Y);
            if (w.Act is WickAct.Rests or WickAct.Goes && bright > 0 && staring < Come && OffPlayer(self) < Sees)
            {
                w.Does(WickAct.Stares);
                if (staring++ == 0) Tell(WickMoment.Sees, self.X, self.Y, k);
            }
            switch (w.Act)
            {
                case WickAct.Rests:
                    if (w.For >= w.Stays) Another(d, w, k);
                    break;
                case WickAct.Goes:
                    (double sx, double sy) = WickPlan.Spots[w.Spot];
                    if (s.Wayfinding.Walk(self, d.X * TS + sx, d.Y * TS + sy, Strolls, dt, out bool lost)) Rests(d, w, k);
                    else if (lost) Another(d, w, k);
                    break;
                case WickAct.Stares: Stares(w, k, bright, dt); break;
                case WickAct.Cheers:
                    self.Turn(s.Player.Body.X - self.X, s.Player.Body.Y - self.Y);
                    if (d.Cheer <= 0) Another(d, w, k);
                    break;
                case WickAct.Sorry:
                    if (w.For > 2.6) Another(d, w, k);
                    break;
                case WickAct.Out or WickAct.Grabs or WickAct.Home or WickAct.Sets or WickAct.Flees: StepTaking(d, w, k, dt); break;
                default: StepShowing(d, w, k, dt); break;
            }
        }
    }

    // After whoever holds something bright: each to a side of its own, near enough to look up at it.
    void Stares(Wick w, int k, int bright, double dt)
    {
        Walker self = w.Self;
        Body body = s.Player.Body;
        double off = OffPlayer(self);
        if (bright == 0 || off > Forgets)
        {
            w.Does(WickAct.Goes);
            return;
        }
        (double sin, double cos) = (StableMath.Sin(0.7 + k * 1.05), StableMath.Cos(0.7 + k * 1.05));
        double tx = body.X + cos * Stands, ty = body.Y + body.HalfH + sin * Stands * 0.8, dx = tx - self.X, dy = ty - self.Y;
        // (They come a little late, and stand while they are near enough.)
        if (dx * dx + dy * dy < 7 * 7 || off < Stands * 1.1 && !self.Walks)
        {
            self.Walks = false;
            self.Turn(body.X - self.X, body.Y + body.HalfH - self.Y);
            return;
        }
        if (!Wayfinding.Open(s.World, Num.FloorToInt(tx / TS), Num.FloorToInt(ty / TS))) (tx, ty) = (body.X, body.Y + body.HalfH);
        s.Wayfinding.Walk(self, tx, ty, Follows, dt, out bool lost);
        if (lost) w.Does(WickAct.Goes);
    }

    void Rests(WickDen d, Wick w, int k)
    {
        w.Does(WickAct.Rests);
        w.Stays = 4 + 13 * Lot(d, k, 2);
        ToHeap(d, w);
    }

    // To another place by the heap, where none of the others is or is going.
    void Another(WickDen d, Wick w, int k)
    {
        int from = (int)(Lot(d, k, 3) * WickPlan.Spots.Length);
        for (int n = 0; n < WickPlan.Spots.Length; n++)
        {
            int spot = (from + n * 5) % WickPlan.Spots.Length;
            if (spot == w.Spot || d.Folk.Exists(o => o != w && o.Spot == spot)) continue;
            w.Spot = spot;
            break;
        }
        w.Does(WickAct.Goes);
    }

    static void ToHeap(WickDen d, Wick w) => w.Self.Turn(d.X * TS + WickPlan.Foot.X - w.Self.X, d.Y * TS + WickPlan.Foot.Y - 12 - w.Self.Y);

    double OffPlayer(Walker w)
    {
        double dx = s.Player.Body.X - w.X, dy = s.Player.Body.Y + s.Player.Body.HalfH - w.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    double Lot(WickDen d, int k, int what) => Hash.Bits(d.X + (int)(s.TickNo >> 2), d.Y + 97 * k, 0x3C1D + what) / 4294967296.0;

    void Tell(WickMoment moment, double x, double y, int number = 0) => Told?.Invoke(moment, x, y, number);

    /// <summary>What is saved of it: every den somebody has come near, and whoever has come along.</summary>
    public WicksKept Keep() => new([.. dens], Friend);

    internal void Resume(WicksKept kept)
    {
        dens.Clear();
        dens.AddRange(kept.Dens);
        Friend = kept.Friend;
    }

    internal ulong Mixed(ulong h)
    {
        foreach (WickDen d in dens) h = d.Mixed(h);
        return Friend is { } f ? f.Mixed(h) : h;
    }
}
