// What lives in the blind lake (OpenWater.cs is the hub; decision 0213): something long and dark, of which one sees little but the light it carries before its brow and the small ones down its side. It goes round and round down there,
// slowly. Whoever stands at the shore with no fire about them it comes to look at, as near as the water lets it, though it has no eyes to look with; a line in the water it goes to at once; and from fire it goes as far off as it can, with
// its light put out. It is the client's, by a chance of its own, and drawn like the koi, body and all, before the waves bend it: what shines of it is told in the fourth number of a pixel, which Lay reads.

using System.Numerics;
using Engine;
using Engine.Graphics;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    static readonly Vector4 LampBack = Tone("#22375c"), LampSide = Tone("#182844"), LampFin = Tone("#2c4a78"), LampSpot = Tone("#8fe0f8"), LampCore = Tone("#f2ffff"), LampNear = Tone("#66c4e6"), LampMid = Tone("#2f77a8"), LampFar = Tone("#1c4a74");

    double lampX = double.NaN, lampY, lampWay, lampSpeed, lampToX, lampToY, lampTail, lampBright = 1, lampRests;

    /// <summary>Who stands by it, in the world's art pixels, and whether there is fire about them; nothing with nobody near.</summary>
    public (double X, double Y, bool Fire)? Visited { get; set; }

    /// <summary>Where its light is, how bright, for the glow over the water (Scene.Sites.cs); nothing for a water nothing lives in.</summary>
    public (double X, double Y, double Bright)? Lamp => !look.Lamp || double.IsNaN(lampX) ? null : (lampX + Math.Cos(lampWay) * LampAhead, lampY + Math.Sin(lampWay) * LampAhead * 0.8, lampBright);

    // How long it is, and how far before its middle it carries its light.
    const double LampLong = 40, LampAhead = 27;

    void SwimLamp(double dt, float t)
    {
        if (!look.Lamp) return;
        if (double.IsNaN(lampX))
        {
            if (WellOut() is not { } at) return;
            (lampX, lampY, lampToX, lampToY, lampWay) = (at.X, at.Y, at.X, at.Y, chance.Between(0.0, 6.28));
        }
        (double toX, double toY, double fast, double bright, double turns) = (lampToX, lampToY, 11 + 4 * Math.Sin(t * 0.23), 1, 0.9);
        bool looks = false;
        if (Called is { } line)
        {
            // Round the line, slowly, with its light on it.
            double a = t * 0.35;
            (toX, toY, fast, turns) = (line.X + 24 * Math.Cos(a), line.Y + 16 * Math.Sin(a), 24, 1.6);
            looks = Math.Abs(line.X - lampX) + Math.Abs(line.Y - lampY) < 40;
        }
        else if (Visited is { Fire: true } fire)
        {
            // Away from it: of some places well out in the water, the one farthest from the fire.
            if (Far2(lampToX, lampToY, fire.X, fire.Y) < 70 * 70 || (lampRests -= dt) < 0)
            {
                double best = Far2(lampToX, lampToY, fire.X, fire.Y);
                for (int k = 0; k < 6; k++)
                    if (WellOut() is { } off && Far2(off.X, off.Y, fire.X, fire.Y) > best) (best, lampToX, lampToY) = (Far2(off.X, off.Y, fire.X, fire.Y), off.X, off.Y);
                lampRests = 2;
            }
            (toX, toY, fast, turns) = (lampToX, lampToY, 34, 2.4);
            bright = Math.Clamp((Math.Sqrt(Far2(lampX, lampY, fire.X, fire.Y)) - 90) / 90, 0.12, 1);
            if (Far2(toX, toY, lampX, lampY) < 14 * 14) fast = 3;
        }
        else if (Visited is { } who && Shoreward(who.X, who.Y) is { } near)
        {
            (toX, toY, fast, turns) = (near.X, near.Y, 20, 1.5);
            looks = Far2(near.X, near.Y, lampX, lampY) < 26 * 26;
            if (looks) (toX, toY) = (who.X, who.Y);
        }
        double dx = toX - lampX, dy = toY - lampY, far = Math.Sqrt(dx * dx + dy * dy);
        if (!looks && far < 16 && Called == null && Visited == null && WellOut() is { } next) (lampToX, lampToY) = (next.X, next.Y);
        double want = Math.Atan2(dy, dx), ahead = Out(lampX + Math.Cos(lampWay) * 24, lampY + Math.Sin(lampWay) * 20);
        if (looks) fast = far < 34 ? -2 : 1.5 * Math.Sin(t * 0.7);
        else if (ahead < 8)
        {
            double left = Out(lampX + Math.Cos(lampWay - 0.9) * 24, lampY + Math.Sin(lampWay - 0.9) * 20), right = Out(lampX + Math.Cos(lampWay + 0.9) * 24, lampY + Math.Sin(lampWay + 0.9) * 20);
            (want, turns, fast) = (lampWay + (left > right ? -1.3 : 1.3), 2.2, fast * 0.6);
        }
        double off_ = Math.IEEERemainder(want - lampWay, 2 * Math.PI);
        lampWay += Math.Clamp(off_, -turns * dt, turns * dt);
        lampSpeed += (fast - lampSpeed) * Math.Min(1, dt * 1.3);
        lampBright += (bright - lampBright) * Math.Min(1, dt * 1.6);
        double x = lampX + Math.Cos(lampWay) * lampSpeed * dt, y = lampY + Math.Sin(lampWay) * lampSpeed * dt * 0.8;
        if (Out(x, y) > 6) (lampX, lampY) = (x, y);
        lampTail += dt * (1.3 + 0.10 * Math.Abs(lampSpeed));
        DrawLamp(t);
    }

    static double Far2(double x, double y, double u, double v) => (x - u) * (x - u) + (y - v) * (y - v);

    // The place in it nearest to somebody that is broad enough for it, looked for a little at a time along the way from its middle to them.
    (double X, double Y)? Shoreward(double x, double y)
    {
        double fromX = Left + Wide / 2.0, fromY = Top + High / 2.0;
        (double, double)? best = null;
        for (int k = 0; k <= 24; k++)
        {
            double px = fromX + (x - fromX) * k / 24, py = fromY + (y - fromY) * k / 24;
            if (Out(px, py) > 15) best = (px, py);
        }
        return best;
    }

    void DrawLamp(float t)
    {
        double cos = Math.Cos(lampWay), sin = Math.Sin(lampWay), swing = Math.Sin(lampTail) * 0.0034, x0 = lampX - Left, y0 = lampY - Top;
        if (x0 < ax - 60 || y0 < ay - 60 || x0 > bx + 60 || y0 > by + 60) return;
        // Its light on the water round it, in flat steps, broken at their edges.
        double lx = x0 + cos * LampAhead, ly = y0 + sin * LampAhead * 0.8, beats = 0.94 + 0.06 * Math.Sin(t * 1.9);
        float lit = (float)(lampBright * beats);
        const int round = 34;
        for (int y = Math.Max(ay, (int)ly - round); y < Math.Min(by, (int)ly + round); y++)
            for (int x = Math.Max(ax, (int)lx - round); x < Math.Min(bx, (int)lx + round); x++)
            {
                int i = y * Wide + x;
                if (!water[i]) continue;
                double r = Math.Sqrt((x - lx) * (x - lx) + (y - ly) * (y - ly) * 1.5) + 1.6 * Math.Sin((x + Left) * 0.7 + (y + Top) * 0.9) + (SkyRough(Left + x, Top + y) ? 0 : 1.2);
                Vector4 tone = r < 6.5 ? LampNear : r < 14 ? LampMid : r < 25 ? LampFar : default;
                if (r >= 25) continue;
                float share = (r < 6.5 ? 0.80f : r < 14 ? 0.62f : 0.42f) * lit;
                under[i] = Vector4.Lerp(under[i], tone, share) with { W = share };
            }
        // Then the fish: its back a shade lighter than the water, and lighter still toward its light.
        for (double u = -LampLong * 0.92; u < -LampLong * 0.42; u += 0.5)
        {
            double f = (-LampLong * 0.42 - u) / (LampLong * 0.50), w = 0.8 + 7.5 * Math.Pow(f, 0.9), notch = Math.Max(0, f - 0.45) * 8;
            for (double v = -w; v <= w; v += 0.5)
                if (Math.Abs(v) >= notch) Put(u, v, Math.Abs(v) > w * 0.55 ? LampFin : LampSide, 0);
        }
        for (double u = -LampLong * 0.55; u < LampLong * 0.5; u += 0.45)
        {
            double f = (u + LampLong * 0.5) / LampLong, w = f > 0.03 ? 7.2 * Math.Pow(Math.Sin(Math.Clamp(f, 0, 1) * Math.PI * 0.80 + 0.36), 0.75) : 1.4;
            for (double v = -w; v <= w + 0.01; v += 0.45) Put(u, v, v < -w * 0.15 ? LampBack : LampSide, 0);
        }
        for (int side = -1; side <= 1; side += 2)
            for (int k = 0; k < 9; k++) Put(LampLong * 0.16 - k * 0.8, side * (6.4 + k * 0.8), LampFin, 0);
        for (int k = 0; k < 6; k++) Put(LampLong * 0.24 - k * 5, 1.4, LampSpot, 0.75f * lit);
        for (double u = LampLong * 0.42; u < LampAhead - 2; u += 0.5) Put(u, 1.6 * Math.Sin((u - LampLong * 0.42) * 0.5), LampFin, 0.2f * lit);
        for (double v = -2.4; v <= 2.4; v += 0.5)
            for (double u = -2.4; u <= 2.4; u += 0.5)
                if (u * u + v * v < 6) Put(LampAhead + u, v, Vector4.Lerp(LampFin, u * u + v * v < 2.6 ? LampCore : LampSpot, lit), lit);

        void Put(double u, double v, Vector4 tone, float shines)
        {
            if (u < 12) v += (0.5 * LampLong - u) * (0.5 * LampLong - u) * swing;
            int x = (int)Math.Round(x0 + u * cos - v * sin), y = (int)Math.Round(y0 + (u * sin + v * cos) * 0.8);
            if (!InView(x, y)) return;
            ref Vector4 here = ref under[y * Wide + x];
            here = shines > 0 ? tone with { W = shines } : Vector4.Lerp(here, tone * (1 + 1.1f * here.W), 0.86f) with { W = here.W * 0.7f };
        }
    }
}
