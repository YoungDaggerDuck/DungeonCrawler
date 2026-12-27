// What a hoard gives as it is opened (Shore.cs is the hub; decision 0168; the table is Hoards.cs): one treasure that nobody has been dealt yet, while there is any, and round it the lines it always has and some of the rest, by the session's chance. Where a treasure is owed and all have been had, it is pearls instead.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Shore
{
    readonly List<string> dealt = [];

    /// <summary>The treasures that have been dealt out in this world, by the names of their items: none comes twice before all have come.</summary>
    public IReadOnlyList<string> Dealt => dealt;

    // Which treasure a hoard has: of those it holds first, else of all it may hold, one that has not been dealt; nothing if it holds none, and pearls if there is none left.
    ushort? Deals(Hoard hoard)
    {
        if (hoard.Treasures.Length == 0) return null;
        string[] left = [.. hoard.First.Where(t => !dealt.Contains(t))];
        if (left.Length == 0) left = [.. hoard.Treasures.Where(t => !dealt.Contains(t))];
        if (left.Length == 0)
        {
            // They have had them all: a chart, which is used up, or a pearl of the violet clam.
            return s.Random.Below(2) == 0 ? Items.SeaChart : Items.MoonPearl;
        }
        string one = left[s.Random.Below(left.Length)];
        dealt.Add(one);
        return Items.Named(one)!.Id;
    }

    /// <summary>How many a thing that fires something (ItemKind.Loads) is found with.</summary>
    const int FoundLoads = 16;

    /// <summary>How far what jumps out of a hoard lands from it, in art pixels, how high it jumps, and how long it lies there before it comes to whoever is near, in seconds: long enough to see what it is. And into how many coins fall apart.</summary>
    const double FliesLeast = 15, FliesMost = 29, FliesUp = 118, LiesFor = 1.1;
    const int CoinHeaps = 5;

    // Everything a hoard holds but its treasure jumps out from a place, and `more` with it.
    void Spills(Hoard hoard, double x, double y, (ushort Item, int Count)? more = null)
    {
        var out_ = new List<(ushort Item, int Count)>();
        foreach (HoardLine line in hoard.Sure) out_.Add((Items.Named(line.Item)!.Id, Luck.Count(s.Random, line.Least, line.Up)));
        foreach (HoardShare share in hoard.Some)
        {
            var left = new List<HoardLine>(share.Of);
            for (int n = 0; n < share.Many && left.Count > 0; n++)
            {
                int at = s.Random.Below(left.Sum(l => l.Weight)), k = 0;
                while ((at -= left[k].Weight) >= 0) k++;
                out_.Add((Items.Named(left[k].Item)!.Id, Luck.Count(s.Random, left[k].Least, left[k].Up)));
                left.RemoveAt(k);
            }
        }
        if (more is { } m) out_.Add(m);
        // Coins fly out in handfuls.
        for (int k = out_.Count - 1; k >= 0; k--)
        {
            (ushort item, int count) = out_[k];
            int heaps = item == Items.Coin ? Math.Min(CoinHeaps, count) : 1;
            if (heaps < 2) continue;
            out_.RemoveAt(k);
            for (int n = 0; n < heaps; n++) out_.Insert(Math.Min(k + 2 * n, out_.Count), (item, count / heaps + (n < count % heaps ? 1 : 0)));
        }
        Flings(out_, x, y);
    }

    // Each a way of its own: all round from a place that is free; out of what stands there, to the side whoever opened it is on, so that they need not go round it for what fell behind.
    void Flings(List<(ushort Item, int Count)> things, double x, double y)
    {
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        bool round = !Body.Blocked(s.World, tx, ty);
        (double fromX, double fromY, double toward) = round ? (x, y, 0) : (s.Player.Body.X, s.Player.Body.Y, 0.25);
        double least = double.MaxValue;
        for (int k = 0; k < 4 && !round; k++)
        {
            // East, south, west, north of it: quarters of a turn.
            (int ox, int oy) = k switch { 0 => (1, 0), 1 => (0, 1), 2 => (-1, 0), _ => (0, -1) };
            double ax = (tx + ox + 0.5) * TS - s.Player.Body.X, ay = (ty + oy + 0.5) * TS - s.Player.Body.Y, far = ax * ax + ay * ay;
            if (far >= least || Body.Blocked(s.World, tx + ox, ty + oy)) continue;
            (least, fromX, fromY, toward) = (far, (tx + 0.5) * TS + ox * (TS / 2 + 4), (ty + 0.5) * TS + oy * (TS / 2 + 4), k * 0.25);
        }
        double turned = round ? s.Random.Next() : 0;
        for (int k = 0; k < things.Count; k++)
        {
            (ushort item, int count) = things[k];
            if (count <= 0) continue;
            double part = (k + 0.5 + s.Random.Between(-0.3, 0.3)) / things.Count, a = 2 * Math.PI * (round ? turned + part : toward + 0.44 * (part - 0.5)), speed = s.Random.Between(FliesLeast, FliesMost) * Body.Drag;
            Drop drop = s.Drops.Spawn(item, count, fromX, fromY, StableMath.Cos(a) * speed, StableMath.Sin(a) * speed);
            (drop.H, drop.VH, drop.TakenAfter) = (round ? 3 : 10, FliesUp * s.Random.Between(0.85, 1.1), LiesFor);
        }
    }

    // One thing thrown up out of what it was in, as anything taken is.
    void Drops(ushort item, int count, double x, double y) => Flings([(item, count)], x, y);
}
