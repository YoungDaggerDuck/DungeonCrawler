// A torch taken (Wicks.cs is the hub; decision 0217). While the player is near, one light thief after another goes out for one that stands within some forty tiles of the den, on a way it can walk; of all there are the one that lies best for the player to see it go. It lifts it out of the ground, carries it home over its head and adds it to
// the heap. Whoever comes up to it on the way has their torch back at once, and it runs. Near a torch the player stands by it waits, and gives up in the end.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Wicks
{
    /// <summary>How long after somebody has come near the first goes out, and how long it is from one torch to the next at the least and at the most, in seconds.</summary>
    public const double FirstOut = 14, NextLeast = 24, NextMost = 46;

    /// <summary>How far from the heap a torch may stand, in tiles, every way; how near the player may be to it; how near they are when one is caught; and how long it waits for them to go.</summary>
    public const int Range = 40;
    public const double Shy = 3.6 * TS, Catches = 19, Waits = 9;

    /// <summary>How long it takes to lift one out, and to set it on the heap, in seconds; and how many lie there before they have enough.</summary>
    public const double Lifts = 0.6, Setting = 0.7;
    public const int Enough = 12;

    // One goes out, if it is time and there is anything to go for.
    void StepOut(WickDen d, double dt)
    {
        d.Next -= dt;
        if (d.Next > 0 || d.Owes || d.Taken >= Enough || Now < d.Quiet) return;
        d.Next = NextLeast + (NextMost - NextLeast) * Lot(d, 9, 5);
        int who = -1;
        for (int k = 0; k < d.Folk.Count; k++)
        {
            if (d.Folk[k].Act is WickAct.Out or WickAct.Grabs or WickAct.Home) return;
            if (who < 0 && d.Folk[k].Act is WickAct.Rests or WickAct.Goes) who = k;
        }
        if (who < 0 || Aim(d) is not { } at) return;
        Wick w = d.Folk[who];
        (w.AtX, w.AtY) = at;
        w.Does(WickAct.Out);
    }

    // The torch to go for: not in the den, not beside the player, with a way to it; and of those the one most likely to be seen going.
    (int X, int Y)? Aim(WickDen d)
    {
        int hx = d.X + WickPlan.Heap.X + 1, hy = d.Y + WickPlan.Heap.Y + 1;
        double px = s.Player.Body.X / TS, py = s.Player.Body.Y / TS;
        Span<(double Much, int X, int Y)> best = [(double.MaxValue, 0, 0), (double.MaxValue, 0, 0), (double.MaxValue, 0, 0)];
        for (int cy = Num.FloorDiv(hy - Range, Chunk.Size); cy <= Num.FloorDiv(hy + Range, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(hx - Range, Chunk.Size); cx <= Num.FloorDiv(hx + Range, Chunk.Size); cx++)
                foreach (int i in s.Census.LightsIn(cx, cy))
                {
                    int x = cx * Chunk.Size + i % Chunk.Size, y = cy * Chunk.Size + i / Chunk.Size;
                    if (s.World.GetTile(TileLayer.Object, x, y) != Tiles.Torch || Math.Abs(x - hx) > Range || Math.Abs(y - hy) > Range) continue;
                    double far = Math.Sqrt((x + 0.5 - px) * (x + 0.5 - px) + (y + 0.5 - py) * (y + 0.5 - py));
                    if (far * TS < Shy) continue;
                    double much = Math.Abs(far - 8);
                    for (int k = 0; k < best.Length; k++)
                    {
                        if (much >= best[k].Much) continue;
                        for (int n = best.Length - 1; n > k; n--) best[n] = best[n - 1];
                        best[k] = (much, x, y);
                        break;
                    }
                }
        foreach ((double much, int x, int y) in best)
            if (much < double.MaxValue && s.Wayfinding.Next(hx, hy, x, y, out _)) return (x, y);
        return null;
    }

    void StepTaking(WickDen d, Wick w, int k, double dt)
    {
        Walker self = w.Self;
        double ax = (w.AtX + 0.5) * TS, ay = (w.AtY + 1) * TS, homeX = d.X * TS + WickPlan.Foot.X + (k % 2 == 0 ? -18 : 20), homeY = d.Y * TS + WickPlan.Foot.Y + 9;
        bool there = w.Act == WickAct.Out && s.World.GetTile(TileLayer.Object, w.AtX, w.AtY) == Tiles.Torch, lost;
        switch (w.Act)
        {
            case WickAct.Out:
                if (!there)
                {
                    // Somebody was sooner.
                    w.Does(WickAct.Goes);
                    return;
                }
                double px = s.Player.Body.X - ax, py = s.Player.Body.Y - ay, dx = ax - self.X, dy = ay - self.Y, off = Math.Sqrt(dx * dx + dy * dy);
                if (px * px + py * py < Shy * Shy && off < 5 * TS)
                {
                    // It does not dare. It stands where it is, and looks.
                    self.Turn(dx, dy);
                    w.Stays += dt;
                    if (w.Stays > Waits) w.Does(WickAct.Goes);
                    return;
                }
                if (off < 15)
                {
                    self.Turn(dx, dy - 6);
                    w.Does(WickAct.Grabs);
                    return;
                }
                s.Wayfinding.Walk(self, ax, ay - 7, Goes, dt, out lost);
                if (lost) w.Does(WickAct.Goes);
                return;
            case WickAct.Grabs:
                if (w.For < Lifts) return;
                if (s.World.GetTile(TileLayer.Object, w.AtX, w.AtY) != Tiles.Torch)
                {
                    w.Does(WickAct.Goes);
                    return;
                }
                s.World.SetTile(TileLayer.Object, w.AtX, w.AtY, Tiles.None);
                w.Torch = true;
                s.Sounds.At(Cues.WickTakes, ax, ay - 8);
                Tell(WickMoment.Takes, ax, ay, k);
                w.Does(WickAct.Home);
                return;
            case WickAct.Home:
                if (OffPlayer(self) < Catches && s.Player.Alive)
                {
                    w.Torch = false;
                    s.Drops.Burst(Items.Torch, 1, self.X, self.Y - 4);
                    s.Sounds.At(Cues.WickSqueaks, self.X, self.Y);
                    Tell(WickMoment.Caught, self.X, self.Y, k);
                    w.Does(WickAct.Flees);
                    return;
                }
                if (s.Wayfinding.Walk(self, homeX, homeY, Carries, dt, out lost)) w.Does(WickAct.Sets);
                else if (lost && w.For > 40)
                {
                    // (Its way home has been closed: it sets the torch down where it is.)
                    w.Torch = false;
                    s.Drops.Burst(Items.Torch, 1, self.X, self.Y - 4);
                    w.Does(WickAct.Goes);
                }
                return;
            case WickAct.Sets:
                self.Way = SpotWay.North;
                if (w.For < Setting) return;
                w.Torch = false;
                d.Taken++;
                s.Sounds.At(Cues.WickSets, self.X, self.Y - 10);
                Tell(WickMoment.Sets, self.X, self.Y - 12, k);
                Another(d, w, k);
                return;
            default:
                // Home as fast as it can, and behind the heap.
                if (s.Wayfinding.Walk(self, d.X * TS + WickPlan.Foot.X + (k % 2 == 0 ? -46 : 50), d.Y * TS + WickPlan.Foot.Y - 26, Runs, dt, out lost) || lost || w.For > 30) Another(d, w, k);
                return;
        }
    }
}
