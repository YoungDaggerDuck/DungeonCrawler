// The water of the blind lake (OpenWater.cs is the hub; decision 0221): black, and full of light that sleeps. Whatever stirs it wakes that where it stirs: a drop that falls from the roof, a wave as it goes over, a fish, a line that comes down, somebody's foot at its edge. It is a great many small sparks, most where the water moves most, and they are gone in a
// second or two. So what is in the lake is seen by its own light alone: shoals of small pale fish that draw it after them, weed along the shores through which it runs in long slow waves, lanterns no larger than a fist that open and close; and, for a moment as a ring goes over it, what lies on the bottom.
//
// It is the client's, by a chance of its own. How much a pixel shines is kept for each, and fades; Lay reads it as the fourth number of the bottom's colour (what shines of itself).

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    struct Small
    {
        public double X, Y, Vx, Vy, Beat;
        public byte Shoal, Look;
    }

    struct Shoal
    {
        public double X, Y, ToX, ToY, Rests;
    }

    struct Lantern
    {
        public double X, Y, ToX, ToY, Beat;
    }

    float[]? woken, bedded;
    uint[]? sunken;
    Small[] small = [];
    Shoal[] shoals = [];
    Lantern[] lanterns = [];
    double nextDrop;

    /// <summary>What has fallen from the roof and is on its way yet: where, and when it is down. The scene draws it (Scene.Lake.cs).</summary>
    public List<(double X, double Y, double At)> Falling { get; } = [];

    /// <summary>Where the light in it is brightest just now, for the glow it throws on the shore: a few places, and how bright each is.</summary>
    public List<(double X, double Y, double Bright)> Brights { get; } = [];

    // From what it is asleep to what is all but white.
    static readonly Vector4[] Woken = [Tone("#123a5c"), Tone("#1a6284"), Tone("#2394ac"), Tone("#4fcfd0"), Tone("#a2f4e4"), Tone("#eefff6")];
    static readonly Vector4 SmallBack = Tone("#74bcd8"), SmallSide = Tone("#d4fbf6"), SmallFin = Tone("#3f94bc");

    /// <summary>Wakes it at a place, so bright and so far round, in pixels.</summary>
    public void Wake(double x, double y, double bright, double round)
    {
        if (woken == null) return;
        int cx = (int)(x - Left), cy = (int)(y - Top), r = (int)Math.Ceiling(round);
        for (int v = Math.Max(1, cy - r); v <= Math.Min(High - 2, cy + r); v++)
            for (int u = Math.Max(1, cx - r); u <= Math.Min(Wide - 2, cx + r); u++)
            {
                double d = Math.Sqrt((u - cx) * (u - cx) + (v - cy) * (v - cy) * 1.7) / round;
                if (d >= 1 || !water[v * Wide + u]) continue;
                float much = (float)(bright * (1 - d * d));
                if (woken[v * Wide + u] < much) woken[v * Wide + u] = much;
            }
    }

    /// <summary>Something that went by its edge, or came down in it: the water is pushed, and wakes; and what swims near is off.</summary>
    public void Stirs(double x, double y, double how, double bright)
    {
        Surface?.Press(x, y, how, 3.5);
        Wake(x, y, bright, 7);
        for (int k = 0; k < small.Length; k++)
        {
            ref Small f = ref small[k];
            double dx = f.X - x, dy = f.Y - y, d = Math.Sqrt(dx * dx + dy * dy);
            if (d > 46) continue;
            (f.Vx, f.Vy) = (f.Vx + dx / Math.Max(3, d) * 80, f.Vy + dy / Math.Max(3, d) * 56);
        }
    }

    void StockLights()
    {
        if (!look.Lights) return;
        (woken, bedded, sunken) = (new float[Wide * High], new float[Wide * High], new uint[Wide * High]);
        chance = new Mulberry32(Hash.Bits(TileX, TileY, 0x11A7));
        // Weed along the shores, in patches; none out where it is deep.
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int i = y * Wide + x;
                if (!water[i] || far[i] < 3 || far[i] > 34) continue;
                double patch = Field(Left + x, (Top + y) * 1.35, 21, 77) - 0.012 * Math.Max(0, far[i] - 16);
                if (patch > 0.52) bedded[i] = (float)Math.Min(1, (patch - 0.52) * 7);
            }
        Sink();
        shoals = new Shoal[Math.Clamp(Tiled / 34, 1, 4)];
        var put = new List<Small>();
        for (int k = 0; k < shoals.Length; k++)
        {
            if (Deeply() is not { } at) continue;
            shoals[k] = new Shoal { X = at.X, Y = at.Y, ToX = at.X, ToY = at.Y };
            int many = 6 + chance.Below(5);
            for (int n = 0; n < many; n++) put.Add(new Small { X = at.X + chance.Between(-12.0, 12.0), Y = at.Y + chance.Between(-9.0, 9.0), Beat = chance.Between(0.0, 6.0), Shoal = (byte)k, Look = (byte)chance.Below(3) });
        }
        small = [.. put];
        lanterns = new Lantern[Math.Clamp(Tiled / 26, 2, 6)];
        for (int k = 0; k < lanterns.Length; k++)
            if (Deeply() is { } at) lanterns[k] = new Lantern { X = at.X, Y = at.Y, ToX = at.X, ToY = at.Y, Beat = chance.Between(0.0, 4.0) };
    }

    // What lies on its bottom: broken pillars and stones of something that stood there once, and, where the simulation says so, a chest. It is told apart from the bottom, and seen only by the light over it.
    void Sink()
    {
        ReadOnlySpan<ushort> ruins = [Tiles.TemplePillarBroken, Tiles.FallenStone, Tiles.TemplePillarBroken, Tiles.StonePrint];
        var luck = new Mulberry32(Hash.Bits(TileX, TileY, 0x51CC));
        int laid = 0;
        for (int tries = 0; tries < 160 && laid < Math.Clamp(Tiled / 13, 3, 9); tries++)
        {
            int tx = TileX + luck.Below(TilesWide), ty = TileY + luck.Below(TilesHigh);
            bool chest = Chested(tx, ty) || Chested(tx - 1, ty) || Chested(tx + 1, ty) || Chested(tx, ty - 1) || Chested(tx, ty + 1);
            if (chest || Out((tx + 0.5) * TS, (ty + 0.5) * TS) < 20 || Out((tx + 0.5) * TS, (ty - 0.5) * TS) < 12) continue;
            LieDown(art.Object(ruins[laid % ruins.Length], luck.Below(3)), (tx + 0.5) * TS + luck.Below(7) - 3, (ty + 1) * TS - 1, 0.8f);
            laid++;
        }
        for (int ty = TileY; ty < TileY + TilesHigh; ty++)
            for (int tx = TileX; tx < TileX + TilesWide; tx++)
                if (Chested(tx, ty)) LieDown(SunkenChest.Value, (tx + 1) * TS, (ty + 1) * TS - 2, 1.15f);
    }

    static readonly Lazy<Picture> SunkenChest = new(() => HomeDrawings.ChestsSealed[FoundChests.PictureOf(FoundChests.Of("lake"))] is var d ? new Picture(d.Colour(), d.OriginX, d.OriginY) : null!);

    bool Chested(int tx, int ty) => world.GetTile(TileLayer.Object, tx, ty) == Tiles.SunkenChest;

    void LieDown(Picture of, double x, double y, float bright)
    {
        ReadOnlySpan<uint> pixels = of.Colour.Pixels;
        for (int v = 0; v < of.Colour.Height; v++)
            for (int u = 0; u < of.Colour.Width; u++)
            {
                uint p = pixels[v * of.Colour.Width + u];
                int at = (int)x - Left - of.OriginX + u, down = (int)y - Top - of.OriginY + v;
                if (p >> 24 < 200 || at < 1 || down < 1 || at >= Wide - 1 || down >= High - 1 || !water[down * Wide + at]) continue;
                // In the colours of the water over it.
                float grey = ((p & 255) * 0.3f + ((p >> 8) & 255) * 0.59f + ((p >> 16) & 255) * 0.11f) * bright;
                sunken![down * Wide + at] = new Rgba((byte)Math.Min(255, ((p & 255) * 0.35f + grey * 0.35f) * bright), (byte)Math.Min(255, ((p >> 8) & 255) * 0.35f + grey * 0.75f), (byte)Math.Min(255, ((p >> 16) & 255) * 0.35f + grey * 0.85f)).Packed;
            }
    }

    /// <summary>What lay on the bottom is gone: the bottom is told anew.</summary>
    public void SinkAgain()
    {
        if (sunken == null) return;
        Array.Clear(sunken);
        Sink();
    }

    // A place well out in it, or as far out as a few tries find.
    (double X, double Y)? Deeply()
    {
        (double, double)? best = null;
        double most = 8;
        for (int k = 0; k < 14; k++)
        {
            double x = Left + chance.Between(0.0, 1.0) * Wide, y = Top + chance.Between(0.0, 1.0) * High, o = Out(x, y);
            if (o > most) (most, best) = (Math.Min(o, 26), (x, y));
        }
        return best;
    }

    void SwimLights(double dt, float t)
    {
        if (woken == null || dt <= 0) return;
        // What is awake goes to sleep again.
        float keeps = (float)Math.Exp(-dt * 1.5);
        for (int y = ay; y < by; y++)
            for (int i = y * Wide + ax; i < y * Wide + bx; i++) woken[i] = woken[i] < 0.02f ? 0 : woken[i] * keeps;
        // Drops from the roof, now here and now there.
        if ((nextDrop -= dt) <= 0 && Somewhere() is { } drop)
        {
            nextDrop = chance.Between(0.35, 1.7);
            Falling.Add((drop.X, drop.Y, t + 0.36));
        }
        for (int k = Falling.Count - 1; k >= 0; k--)
        {
            (double x, double y, double at) = Falling[k];
            if (at > t && at < t + 5) continue;
            Falling.RemoveAt(k);
            Stirs(x, y, 2.4, 1.1);
        }
        for (int k = 0; k < shoals.Length; k++)
        {
            ref Shoal s = ref shoals[k];
            double dx = s.ToX - s.X, dy = s.ToY - s.Y, d = Math.Sqrt(dx * dx + dy * dy);
            // They come to a line in the water, and stay about it.
            if (Called is { } line) (dx, dy, d, s.Rests) = (line.X + 16 * Math.Cos(t * 0.5 + k * 2) - s.X, line.Y + 11 * Math.Sin(t * 0.5 + k * 2) - s.Y, Math.Max(1, Math.Sqrt((line.X - s.X) * (line.X - s.X) + (line.Y - s.Y) * (line.Y - s.Y))), 1);
            else if (d < 7)
            {
                if ((s.Rests -= dt) > 0) continue;
                if (Deeply() is { } next) (s.ToX, s.ToY, s.Rests) = (next.X, next.Y, chance.Between(0.6, 3.0));
                continue;
            }
            double go = Math.Min(d, 24 * dt);
            (s.X, s.Y) = (s.X + dx / d * go, s.Y + dy / d * go * 0.8);
        }
        for (int k = 0; k < small.Length; k++) SwimSmall(ref small[k], k, dt, t);
        for (int k = 0; k < lanterns.Length; k++) Hang(ref lanterns[k], dt);
    }

    // Each keeps to its shoal, and off its neighbours; it turns back from the shore, and what it swims through wakes behind it.
    void SwimSmall(ref Small f, int k, double dt, float t)
    {
        ref Shoal s = ref shoals[f.Shoal];
        double a = k * 2.4 + t * 0.35, toX = s.X + 13 * Math.Cos(a) - f.X, toY = s.Y + 9 * Math.Sin(a * 1.1) - f.Y, off = Math.Sqrt(toX * toX + toY * toY), wants = Math.Clamp(off * 2.0, 5, 34);
        double ax_ = toX / Math.Max(1, off) * wants, ay_ = toY / Math.Max(1, off) * wants * 0.8;
        for (int n = 0; n < small.Length; n++)
        {
            if (n == k) continue;
            double dx = f.X - small[n].X, dy = f.Y - small[n].Y, d = dx * dx + dy * dy;
            if (d < 64 && d > 0.01) (ax_, ay_) = (ax_ + dx / d * 60, ay_ + dy / d * 46);
        }
        double pull = Math.Min(1, dt * 2.2);
        (f.Vx, f.Vy) = (f.Vx + (ax_ - f.Vx) * pull, f.Vy + (ay_ - f.Vy) * pull);
        double x = f.X + f.Vx * dt, y = f.Y + f.Vy * dt, speed = Math.Sqrt(f.Vx * f.Vx + f.Vy * f.Vy);
        if (Out(x, y) > 4) (f.X, f.Y) = (x, y);
        else (f.Vx, f.Vy) = (-f.Vx * 0.6, -f.Vy * 0.6);
        f.Beat += dt * (2 + speed * 0.30);
        if (speed > 9) Wake(f.X - f.Vx / speed * 4, f.Y - f.Vy / speed * 3, Math.Min(0.95, 0.16 + speed * 0.012), 2.6);
    }

    // A small lantern: it shuts, and is a hand's breadth further, and opens; and shines most as it shuts.
    void Hang(ref Lantern l, double dt)
    {
        double was = l.Beat;
        l.Beat += dt / 2.7;
        double u = l.Beat % 1, push = u < 0.22 ? Math.Sin(Math.PI * u / 0.22) : 0, dx = l.ToX - l.X, dy = l.ToY - l.Y, d = Math.Sqrt(dx * dx + dy * dy);
        if (d < 6 || Out(l.X + dx / Math.Max(1, d) * 10, l.Y + dy / Math.Max(1, d) * 8) < 9)
        {
            if (Deeply() is { } next) (l.ToX, l.ToY) = (next.X, next.Y);
            return;
        }
        (l.X, l.Y) = (l.X + dx / d * (2 + 22 * push) * dt, l.Y + dy / d * (2 + 18 * push) * dt);
        if (Math.Floor(was) != Math.Floor(l.Beat)) Wake(l.X, l.Y, 0.55, 13);
    }

    void DrawLights(WaterSurface surface, float t)
    {
        if (woken == null || bedded == null || sunken == null) return;
        Brights.Clear();
        float[] broads = surface.Broads;
        for (int y = ay + 1; y < by - 1; y++)
            for (int x = ax + 1; x < bx - 1; x++)
            {
                int i = y * Wide + x;
                if (!water[i]) continue;
                // A wave wakes what it goes over.
                float slope = MathF.Abs(broads[i]);
                if (slope is > 0.030f and < 0.9f) woken[i] = MathF.Max(woken[i], MathF.Min(1.15f, (slope - 0.026f) * 11));
                int wx = Left + x, wy = Top + y;
                float w = woken[i], weed = bedded[i];
                if (weed > 0)
                {
                    // Strands of it that lean this way and that, dim by themselves; a long wave of light goes through them, and any that comes by is stronger in them.
                    int sway = (int)MathF.Round(1.6f * MathF.Sin(t * 0.7f + wy * 0.16f + wx * 0.04f)), stalk = Num.FloorDiv(wx + sway, 2), blade = Num.FloorDiv(wy, 7), up = wy - blade * 7;
                    if (Hash.Below(stalk, blade, 0x3EF1, 100) < 34 + 40 * weed)
                    {
                        float through = MathF.Pow(0.5f + 0.5f * MathF.Sin(t * 0.55f - wx * 0.035f - wy * 0.022f + 1.5f * MathF.Sin(wy * 0.02f)), 6);
                        w = MathF.Max(w * 1.45f, (0.10f + 0.34f * through) * (0.55f + 0.45f * weed) * (up < 2 ? 1.5f : 1));
                        if (w < 0.13f) { under[i] = Vector4.Lerp(under[i], Woken[0], 0.75f); continue; }
                    }
                }
                if (w <= 0.05f && sunken[i] == 0) continue;
                if (sunken[i] is not 0 and var lies && w > 0.03f)
                {
                    float seen = MathF.Min(1, 0.15f + w * 1.5f);
                    under[i] = Vector4.Lerp(under[i], new Vector4(lies & 255, (lies >> 8) & 255, (lies >> 16) & 255, 0), seen) with { W = MathF.Min(0.85f, seen * 0.8f) };
                    // (The light over it is thin, so that it is seen.)
                    if (w < 0.8f) continue;
                }
                // Sparks: the brighter it is, the more of the pixels have their share of it.
                uint grain = Hash.Bits(wx, wy, 0x6A1);
                float g = (grain & 255) / 255f, v = w * (0.45f + 0.85f * g) + (w > 0.3f && (grain >> 8 & 63) == 0 ? 0.35f : 0);
                int step = v > 1.02f ? 5 : v > 0.74f ? 4 : v > 0.50f ? 3 : v > 0.30f ? 2 : v > 0.16f ? 1 : v > 0.09f ? 0 : -1;
                if (step < 0) continue;
                float share = step switch { 0 => 0.55f, 1 => 0.70f, 2 => 0.80f, 3 => 0.88f, 4 => 0.94f, _ => 1 };
                under[i] = Vector4.Lerp(under[i], Woken[step], share) with { W = 0.35f + 0.12f * step };
            }
        for (int k = 0; k < lanterns.Length; k++) DrawLantern(lanterns[k]);
        for (int k = 0; k < small.Length; k++) DrawSmall(small[k]);
        for (int k = 0; k < shoals.Length; k++) Brights.Add((shoals[k].X, shoals[k].Y, 0.34));
    }

    // Seven pixels long, and it bends as it goes: pale, for no light has ever been on it.
    void DrawSmall(in Small f)
    {
        double way = Math.Atan2(f.Vy, f.Vx), cos = Math.Cos(way), sin = Math.Sin(way), x0 = f.X - Left, y0 = f.Y - Top, bend = 0.9 * Math.Sin(f.Beat);
        if (x0 < ax - 8 || y0 < ay - 8 || x0 > bx + 8 || y0 > by + 8) return;
        float slow = Math.Abs(f.Vx) + Math.Abs(f.Vy) < 9 ? 0.72f : 1;
        // Seen from above: a slim body with a light line down its back, and a tail in two points.
        for (double u = -5.6; u <= 4.0; u += 0.4)
        {
            double wide = u < -3.6 ? 0.6 + (-3.6 - u) * 0.75 : u < -2.8 ? 0.5 : 1.55 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((u - 0.7) / 3.6, 2))), notch = u < -4.4 ? (-4.4 - u) * 0.9 : -1, side = bend * Math.Pow(Math.Max(0, 1.5 - u) / 6, 1.4) * 3.2;
            for (double v = -wide; v <= wide + 0.01; v += 0.4)
            {
                if (Math.Abs(v) < notch) continue;
                int x = (int)Math.Round(x0 + u * cos - (v + side) * sin), y = (int)Math.Round(y0 + (u * sin + (v + side) * cos) * 0.82);
                if (InView(x, y)) under[y * Wide + x] = (u < -2.8 ? SmallFin : Math.Abs(v) < 0.55 ? SmallSide : SmallBack) * new Vector4(slow, slow, slow, 0) + new Vector4(0, 0, 0, 0.80f * slow);
            }
        }
        int ex = (int)Math.Round(x0 + 2.6 * cos), ey = (int)Math.Round(y0 + 2.6 * sin * 0.82);
        if (f.Look == 0 && InView(ex, ey)) under[ey * Wide + ex] = Woken[5] with { W = 0.9f };
    }

    void DrawLantern(in Lantern l)
    {
        double u = l.Beat % 1, open = u < 0.22 ? 1 - 0.45 * Math.Sin(Math.PI * u / 0.44) : 0.55 + 0.45 * Math.Min(1, (u - 0.22) / 0.4), x0 = l.X - Left, y0 = l.Y - Top;
        if (x0 < ax - 10 || y0 < ay - 14 || x0 > bx + 10 || y0 > by + 14) return;
        float shines = (float)(u < 0.45 ? 1 - u / 0.45 * 0.6 : 0.4);
        double r = 3.0 + 2.2 * open;
        // Threads that hang after it, then the bell, lightest along its rim.
        for (int n = -2; n <= 2; n++)
            for (int s = 0; s < 6; s++)
            {
                int x = (int)Math.Round(x0 + n * r * 0.36 + 0.9 * Math.Sin(l.Beat * 9 + s * 0.8 + n)), y = (int)Math.Round(y0 + 2 + s);
                if ((s + n & 1) == 0 && InView(x, y)) under[y * Wide + x] = Woken[2] with { W = 0.4f * shines + 0.2f };
            }
        for (int dy = -5; dy <= 2; dy++)
            for (int dx = -6; dx <= 6; dx++)
            {
                double d = dx * dx / (r * r) + (dy < 0 ? dy * dy / (4.2 * 4.2) : dy * dy / (2.0 * 2.0));
                int x = (int)Math.Round(x0) + dx, y = (int)Math.Round(y0) + dy;
                if (d > 1 || !InView(x, y)) continue;
                int step = d > 0.62 ? 4 : dy < -2 && dx < 0 ? 4 : 3;
                under[y * Wide + x] = Vector4.Lerp(Woken[step - 1], Woken[step], shines) with { W = 0.45f + 0.45f * shines };
            }
        Brights.Add((l.X, l.Y, 0.30 + 0.45 * shines));
    }
}
