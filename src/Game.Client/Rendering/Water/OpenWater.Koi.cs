// The koi of the Blushgrove's pond (OpenWater.cs is the hub; decision 0137): great slow fish, painted from above at whatever way they go, a body that bends as it swims, fins, a tail like cloth. Each goes to one place after another, turning as slowly as such a
// fish turns, and none comes near the shore; and when somebody throws crumbs they come, one after the other, and stand round them with their heads in. They are the client's, by a chance of their own. Drawn after tools/mockups/cozy.py's koi.

using System.Numerics;
using Engine;
using Engine.Graphics;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    struct Carp
    {
        public double X, Y, Way, Speed, ToX, ToY, Tail;
        public byte Coat;
        public byte Long;
    }

    Carp[] carp = [];
    readonly record struct Coat(Vector4 Side, Vector4 Back, Vector4 Patch, Vector4 Rim, Vector4 Fin, Vector4 Tail);

    static Coat Of(string side, string back, string patch, string rim, string fin, string tail) => new(Tone(side), Tone(back), Tone(patch), Tone(rim), Tone(fin), Tone(tail));

    // Red, white, gold, and ink.
    static readonly Coat[] KoiCoats =
    [
        Of("#e8542c", "#ff7e44", "#fff4e6", "#c23a24", "#f0d8c8", "#ffb890"), Of("#f4e8e0", "#ffffff", "#ee5a34", "#cbb8b8", "#f9d9cc", "#ffffff"),
        Of("#e8a02c", "#ffd05a", "#fff0b8", "#b8741e", "#ffe08a", "#ffe9a0"), Of("#3a3850", "#5c5a78", "#f8ece4", "#26243a", "#e8603c", "#a8a4bc"),
    ];

    static readonly byte[] KoiOrder = [0, 1, 2, 0, 3, 1, 2, 0, 1], KoiLengths = [16, 18, 14, 12, 16, 13, 17, 18, 11];

    /// <summary>Where somebody has thrown crumbs, in the world's art pixels, while there are any: the koi come to them. Nothing else does.</summary>
    public (double X, double Y)? Called { get; set; }

    /// <summary>How far the evening has come over it, from 0 to 1, for a water that has one.</summary>
    public double Dusk { get; set; }

    void StockKoi()
    {
        if (look.KoiOneTo == 0) return;
        var put = new List<Carp>();
        for (int k = 0; k < Math.Clamp(Tiled / look.KoiOneTo, 0, 16); k++)
            if (WellOut() is { } at && WellOut() is { } to) put.Add(new Carp { X = at.X, Y = at.Y, ToX = to.X, ToY = to.Y, Way = chance.Between(0.0, 6.28), Speed = 9, Tail = k, Coat = KoiOrder[k % KoiOrder.Length], Long = KoiLengths[k % KoiLengths.Length] });
        carp = [.. put];
    }

    (double X, double Y)? WellOut()
    {
        for (int k = 0; k < 40; k++)
        {
            double x = Left + chance.Between(0.0, 1.0) * Wide, y = Top + chance.Between(0.0, 1.0) * High;
            if (Out(x, y) > 19) return (x, y);
        }
        return null;
    }

    void SwimKoi(double dt, float t)
    {
        for (int k = 0; k < carp.Length; k++)
        {
            ref Carp c = ref carp[k];
            (double toX, double toY, double fast) = (c.ToX, c.ToY, 8 + 3 * Math.Sin(t * 0.31 + k * 1.7));
            bool eats = false;
            if (Called is { } crumbs && k < 11)
            {
                // Round the crumbs, each at a place of its own, and looking in.
                double a = 2 * Math.PI * k / Math.Min(11, carp.Length) + 0.16 * Math.Sin(t * 0.8 + k), r = 17 + 7 * (k % 2);
                (toX, toY, fast) = (crumbs.X + r * Math.Cos(a), crumbs.Y + 0.66 * r * Math.Sin(a), 46 - 2.2 * k);
                eats = Math.Abs(toX - c.X) + Math.Abs(toY - c.Y) < 7;
                if (eats) (toX, toY, fast) = (crumbs.X, crumbs.Y, Math.Abs(crumbs.X - c.X) + Math.Abs(crumbs.Y - c.Y) > r - 2 ? 2 : -1);
            }
            double dx = toX - c.X, dy = toY - c.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (!eats && far < 12 && WellOut() is { } next) (c.ToX, c.ToY) = (next.X, next.Y);
            // Away from the shore, sooner than anywhere else.
            double ahead = Out(c.X + Math.Cos(c.Way) * 13, c.Y + Math.Sin(c.Way) * 13), want = Math.Atan2(dy, dx), turns = eats || Called != null ? 3.4 : 1.15;
            if (ahead < 9 && Called == null)
            {
                double left = Out(c.X + Math.Cos(c.Way - 0.9) * 15, c.Y + Math.Sin(c.Way - 0.9) * 15), right = Out(c.X + Math.Cos(c.Way + 0.9) * 15, c.Y + Math.Sin(c.Way + 0.9) * 15);
                (want, turns) = (c.Way + (left > right ? -1.4 : 1.4), 2.6);
            }
            double off = Math.IEEERemainder(want - c.Way, 2 * Math.PI);
            c.Way += Math.Clamp(off, -turns * dt, turns * dt);
            c.Speed += (fast - c.Speed) * Math.Min(1, dt * 1.8);
            double x = c.X + Math.Cos(c.Way) * c.Speed * dt, y = c.Y + Math.Sin(c.Way) * c.Speed * dt * 0.8;
            if (Out(x, y) > 3) (c.X, c.Y) = (x, y);
            c.Tail += dt * (2.4 + 0.13 * c.Speed + (eats ? 2 : 0));
            Draw(c);
        }
    }

    void Draw(in Carp c)
    {
        double long_ = c.Long, cos = Math.Cos(c.Way), sin = Math.Sin(c.Way), swing = Math.Sin(c.Tail) * 0.00448;
        double x0 = c.X - Left, y0 = c.Y - Top;
        if (x0 < ax - 20 || y0 < ay - 20 || x0 > bx + 20 || y0 > by + 20) return;
        Coat coat = KoiCoats[c.Coat];
        // Its shade on the bottom first, and then the fish.
        for (int pass = 0; pass < 2; pass++)
        {
            for (double u = -long_ * 0.86; u < -long_ * 0.44; u += 0.5)
            {
                double f = (-long_ * 0.44 - u) / (long_ * 0.42), w = 0.6 + 2.5 * Math.Pow(f, 0.8), notch = Math.Max(0, f - 0.55) * 4;
                for (double v = -w; v <= w; v += 0.5)
                    if (Math.Abs(v) >= notch) Put(u, v, Math.Abs(v) > w * 0.45 ? coat.Tail : coat.Fin, pass);
            }
            for (double u = -long_ * 0.62; u < long_ * 0.5; u += 0.45)
            {
                double f = (u + long_ * 0.5) / long_, w = f > 0.05 ? 2.6 * Math.Pow(Math.Sin(Math.Clamp(f, 0, 1) * Math.PI * 0.86 + 0.28), 0.8) : 0.7;
                for (double v = -w; v <= w + 0.01; v += 0.45)
                {
                    bool patch = Math.Sin(u * 0.9 + (c.Coat == 1 ? 1.2 : 0)) + 0.5 * Math.Sin(v * 1.4 + u * 0.4) > 0.35;
                    Put(u, v, v > w - 0.6 ? coat.Rim : patch && Math.Abs(v) < w - 0.4 ? coat.Patch : v < 0 ? coat.Back : coat.Side, pass);
                }
            }
            for (int side = -1; side <= 1; side += 2)
                for (int k = 0; k < 3; k++) Put(long_ * 0.17 - k * 0.9, side * (2.4 + k * 0.6), k > 0 ? coat.Tail : coat.Fin, pass);
        }

        void Put(double u, double v, Vector4 tone, int pass)
        {
            v += (0.5 * long_ - u) * (0.5 * long_ - u) * swing;
            int x = (int)Math.Round(x0 + u * cos - v * sin), y = (int)Math.Round(y0 + u * sin + v * cos);
            if (pass == 0)
            {
                if (InView(x + 2, y + 6) && under[(y + 6) * Wide + x + 2].W >= 0) under[(y + 6) * Wide + x + 2] = (under[(y + 6) * Wide + x + 2] * 0.66f) with { W = -1 };
            }
            else if (InView(x, y)) under[y * Wide + x] = tone * 0.93f + new Vector4(6, 12, 12, 0);
        }
    }
}
