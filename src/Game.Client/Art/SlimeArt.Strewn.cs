// What is about a slime (SlimeArt.cs is the hub): the puddle slime lying as a puddle and the front of it round someone, drops
// thrown off, a ring running out where one lands, burning ground, a skull turning in the air, and the ember's blast.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class SlimeArt
{
    /// <summary>The moments of a blast and of a ring, and the ways round of a skull in the air.</summary>
    public const int BurstFrames = 6, RingFrames = 5, SkullTurns = 4;

    /// <summary>
    /// The puddle slime as it lies in wait: a pool on the floor as any other, but that it bubbles; and, just before it rises,
    /// that it has eyes. Its origin is its middle.
    /// </summary>
    public static Picture Lying(int tick, bool looks)
    {
        const int wide = 26, high = 11, ox = 14, oy = 7;
        var colour = new PixelCanvas(ox * 2, oy * 2);
        PixelCanvas? glow = null;
        Rgba[] tone = PuddleTones;
        static bool In(int u, int v)
        {
            double a = u / (wide / 2.0), b = v / (high / 2.0);
            return a * a + b * b <= 1 - 0.10 * Math.Sin(u * 0.9 + 1);
        }
        void Put(int u, int v, Rgba c) => colour.SetPixel(ox + u, oy + v, c);
        for (int v = -oy; v < oy; v++)
            for (int u = -ox; u < ox; u++)
            {
                if (!In(u, v)) continue;
                bool rim = !(In(u - 1, v) && In(u + 1, v) && In(u, v - 1) && In(u, v + 1));
                double a = u / (double)wide * 2, b = v / (double)high * 2;
                Put(u, v, tone[rim ? b < 0.2 ? 1 : 5 : Math.Abs(b + 0.35 + a * 0.12) < 0.16 && a is > -0.62 and < 0.1 ? 3 : 2]);
            }
        for (int u = -6; u < -3; u++) Put(u, -2, tone[4]);
        int k = tick * 2;
        if (k < 6)
        {
            Put(5, 1 - k / 3, tone[4]);
            Put(6, 1 - k / 3, tone[3]);
        }
        if ((k + 4) % 9 < 4) Put(-2, 2, tone[4]);
        if (looks)
        {
            glow = new PixelCanvas(colour.Width, colour.Height);
            foreach (int u in new[] { -4, 2 })
            {
                for (int i = 0; i < 2; i++) { Put(u + i, -1, Eye); Put(u + i, 0, Eye); }
                Put(u, -1, Shine);
                glow.SetPixel(ox + u, oy - 1, Shine);
            }
        }
        return new Picture(colour, ox, oy, glow);
    }

    /// <summary>
    /// The front of a slime with someone in it: its lip along the ground, the edge of it all round, its gloss, and bubbles, drawn
    /// over whoever it holds. The same place as the body in that pose.
    /// </summary>
    public static Picture Front(ushort kind, SlimePose pose, int tick)
    {
        Picture body = Paint(kind, Facing.Front, pose, SlimeMood.None, tick);
        var front = new PixelCanvas(body.Width, body.Height);
        Rgba gloss = Tone(kind, 4);
        bool Rim(int x, int y) => body.Colour.GetPixel(x - 1, y).A == 0 || body.Colour.GetPixel(x + 1, y).A == 0 || body.Colour.GetPixel(x, y - 1).A == 0 || body.Colour.GetPixel(x, y + 1).A == 0;
        for (int y = 0; y < body.Height; y++)
            for (int x = 0; x < body.Width; x++)
            {
                Rgba c = body.Colour.GetPixel(x, y);
                if (c.A == 0) continue;
                bool lip = y >= body.OriginY - 4 - (Math.Abs(x - body.OriginX) > 7 ? 1 : 0);
                if (lip || c == gloss || Rim(x, y)) front.SetPixel(x, y, c);
            }
        for (int i = 0; i < 4; i++)
        {
            int x = body.OriginX + i * 7 % 9 - 4, y = body.OriginY - 5 - (int)((tick * 2 + i * 5) * 0.8 % 18);
            front.SetPixel(x, y, gloss);
            if (i % 2 == 0) front.SetPixel(x + 1, y, Tone(kind, 3));
        }
        return new Picture(front, body.OriginX, body.OriginY);
    }

    /// <summary>A drop thrown off a slime, large or small: its light, its body, its shade and what lies deepest in it.</summary>
    public static PixelCanvas Drop(ushort kind, bool large)
    {
        Rgba[] t = TonesOf(SortOf(kind));
        var pal = new Pal { { 'u', t[6] }, { 's', t[1] }, { 'b', t[2] }, { 'l', t[3] }, { 'g', t[4] } };
        return Sprites.Sprite(large ? [".bb.", "bgls", "blbs", ".su."] : ["lb", "bs"], pal);
    }

    /// <summary>A ring running out over the floor from where a slime lands, at one of its moments: broken as it goes.</summary>
    public static PixelCanvas Ring(ushort kind, int frame)
    {
        double r = 8 + frame * 3.6;
        int half = (int)Math.Ceiling(r) + 2, up = half / 2 + 1;
        var ring = new PixelCanvas(half * 2, up * 2);
        Rgba light = Tone(kind, 4), body = Tone(kind, 3);
        for (int y = 0; y < up * 2; y++)
            for (int x = 0; x < half * 2; x++)
            {
                double dx = x + 0.5 - half, dy = (y + 0.5 - up) * 2, d = Math.Sqrt(dx * dx + dy * dy);
                if (Math.Abs(d - r) >= 1.5) continue;
                // It breaks up as it runs out: more and more of it is gone, in arcs.
                int arc = (int)Math.Floor((Math.Atan2(dy, dx) / Math.PI + 1) * 12);
                if (arc * 7 % 5 < frame - 1) continue;
                ring.SetPixel(x, y, dy < 0 ? body : light);
            }
        return ring;
    }

    /// <summary>In how many ways a patch of ground burns, so that a trail of them is no row of rungs (decision 0171).</summary>
    public const int FireWays = 4;

    // The flames of each: where each stands in its picture, from the back to the front, and whether it is a low one.
    static readonly (int X, int Y, bool Low)[][] fires =
    [
        [(0, 6, true), (11, 6, true), (5, 5, false)],
        [(9, 3, true), (2, 5, false)],
        [(3, 3, true), (8, 5, false), (0, 8, true)],
        [(6, 2, false), (0, 6, true), (10, 7, true)],
    ];

    /// <summary>A patch of burning ground, at one of three moments, in one of its ways; low for one that is nearly out. All of it is lit.</summary>
    public static Picture Fire(int moment, bool low, int way = 0)
    {
        var colour = new PixelCanvas(20, 12);
        (int X, int Y, bool Low)[] these = fires[way % FireWays];
        for (int i = 0; i < these.Length; i++)
        {
            // (Nearly out, the last of them is left, and low.)
            if (low && i < these.Length - 1) continue;
            string[] flame = Flames[(moment + these.Length - 1 - i) % 3];
            Sprites.Stamp(colour, low || these[i].Low ? flame[2..] : flame, FirePal, these[i].X, these[i].Y + (low && !these[i].Low ? 2 : 0));
        }
        return new Picture(colour, 10, 11, colour);
    }

    /// <summary>The bone slime's skull in the air, turned a quarter further each time.</summary>
    public static PixelCanvas SkullTurned(int turn)
    {
        PixelCanvas skull = Sprites.Sprite(Skull, SkullPal);
        for (int i = 0; i < (turn & 3); i++)
        {
            var next = new PixelCanvas(8, 8);
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++) next.SetPixel(7 - y, x, skull.GetPixel(x, y));
            skull = next;
        }
        return skull;
    }

    /// <summary>
    /// An ember slime's blast at one of its moments: flecks of fire flung out from its middle, white at first and red at last,
    /// and spouts of flame round it. All of it is lit. Its origin is the ground under its middle.
    /// </summary>
    public static Picture Burst(int frame)
    {
        const int wide = 92, high = 64, ox = 46, oy = 44;
        var colour = new PixelCanvas(wide, high);
        double k = (frame + 0.6) / BurstFrames;
        void Put(int x, int y, char c)
        {
            if ((uint)(ox + x) < wide && (uint)(oy + y) < high) colour.SetPixel(ox + x, oy + y, FirePal[c]);
        }
        for (int i = 0; i < 230; i++)
        {
            double a = i * 2.39996, d = 36 * Math.Pow(k, 0.6) * (0.5 * k + (1 - 0.5 * k) * (i * 37 % 100) / 100);
            int x = (int)Math.Round(Math.Cos(a) * d), y = (int)Math.Round(-7 + Math.Sin(a) * d * 0.62 - 7 * k);
            char c = k < 0.18 ? 'W' : i % 5 > 5 * k ? 'Y' : i % 7 > 6 * k ? 'y' : 'o';
            int n = (k < 0.5 ? 2 : 1) + i % 2;
            for (int v = 0; v < n; v++)
                for (int u = 0; u < n; u++) Put(x + u, y + v, c);
        }
        foreach ((int x, int y, int tall) in new[] { (-28, 3, 16), (-13, 12, 21), (15, 13, 18), (29, 1, 15), (3, -10, 19) })
        {
            int up = (int)(tall * Math.Sin(Math.PI * Math.Min(1, k * 1.1 + 0.08)));
            for (int q = 0; q < up; q++)
            {
                int half = q > up * 0.6 && q < up - 2 ? 2 : 1;
                for (int e = -half; e <= half; e++)
                    Put(x + e + ((q + frame) % 5 == 0 ? 1 : 0), y - q, Math.Abs(e) == half || q == up - 1 ? 'o' : (q + frame + x) % 4 == 0 ? 'W' : e <= 0 ? 'Y' : 'y');
            }
        }
        return new Picture(colour, ox, oy, colour);
    }
}
