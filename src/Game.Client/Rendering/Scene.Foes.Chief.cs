// A goblin chief's great moves (decision 0263; Scene.Foes.cs is the hub, Scene.Foes.Goblins.cs draws the chief himself): the leap, with the place on the ground it goes for marked while it is in the air, and what flies up as it lands; the whirl, its blade a pale ring about it; and the roar that throws back whoever stands by. All of it is worked
// out from the creature and the moment; only which landing has been seen already is remembered.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>How high a chief leaps, in art pixels; how often a second it goes round in its whirl.</summary>
    const double LeapHigh = 30, ChiefTurns = 3.4;

    // The six sides one is seen from as it goes round, one after another.
    static readonly (Heading, bool)[] Rounds = [(Heading.South, false), (Heading.East, false), (Heading.East, true), (Heading.North, true), (Heading.West, true), (Heading.West, false)];

    static readonly Rgba WarnTone = Rgba.Hex("#ff9c58");
    static readonly Rgba[] BladeTones = [Rgba.Hex("#ffffff"), Rgba.Hex("#dfe6ee"), Rgba.Hex("#a9b6c8"), Rgba.Hex("#7c8aa2")], ClodTones = [Rgba.Hex("#8a7458"), Rgba.Hex("#6a563f"), Rgba.Hex("#a99270"), Rgba.Hex("#4c3e30")];

    // Whose landing, by number, has been seen already, and when.
    readonly Dictionary<int, double> chiefLanded = [];

    // Where the highest pixel of a picture is, from its foot: the end of what somebody holds up. Looked for once a picture.
    readonly Dictionary<PixelCanvas, (int X, int Y)> tips = [];

    // Light runs over a blade that is up, in the moment from which it can no longer be turned (BlowKind.Glints): step aside now.
    void AddGlint(Picture of, double x, double feet, double since) => AddGlint(of.Colour, of.OriginX, of.OriginY, x, feet, since);

    void AddGlint(PixelCanvas of, int originX, int originY, double x, double feet, double since)
    {
        if (since is < -0.03 or > 0.17) return;
        if (!tips.TryGetValue(of, out (int X, int Y) tip))
        {
            ReadOnlySpan<uint> pixels = of.Pixels;
            int at = 0;
            while (at < pixels.Length && pixels[at] >> 24 == 0) at++;
            if (tips.Count > 128) tips.Clear();
            tips[of] = tip = (at % of.Width - originX, at / of.Width - originY);
        }
        double u = (since + 0.03) / 0.20, far = 5.5 * Math.Sin(Math.PI * u), gx = Math.Round(x) + tip.X, gy = Math.Round(feet) + tip.Y + 2;
        Temple.Lights.Add(new TempleView.Point(gx, gy, Rgba.White, 1, 2));
        for (int k = 1; k <= (int)Math.Round(far); k++)
        {
            double much = 1 - 0.16 * k;
            Temple.Lights.Add(new TempleView.Point(gx + k, gy, BladeTones[0], much, 1));
            Temple.Lights.Add(new TempleView.Point(gx - k, gy, BladeTones[0], much, 1));
            Temple.Lights.Add(new TempleView.Point(gx, gy + k, BladeTones[1], much, 1));
            Temple.Lights.Add(new TempleView.Point(gx, gy - k, BladeTones[1], much, 1));
        }
    }

    // Up, over and down: how high it is now. Where it will land is marked for as long as it is in the air, and closes as it comes; and as it lands the ground flies up all round.
    double AddLeap(Mob mob, BlowKind blow, double x, double feet, double t)
    {
        double u = (t - blow.Windup) / blow.Leaps;
        if (u < 0) return 0;
        if (u < 1)
        {
            double left = 1 - u, lx = x + mob.Strikes.X * World.TS * left, ly = feet + mob.Strikes.Y * World.TS * left;
            Marked(lx, ly, blow.Radius * World.TS, u);
            return LeapHigh * 4 * u * (1 - u);
        }
        double now = chiefLanded.GetValueOrDefault(mob.Id, -9), clock = t - blow.Windup - blow.Leaps;
        if (clock < 0.12 && Math.Abs(now - mob.StateTime) > 0.3)
        {
            if (chiefLanded.Count > 32) chiefLanded.Clear();
            chiefLanded[mob.Id] = mob.StateTime;
            Temple.Dust.Burst(x, feet - 1, 26, 118, 96, 0.55, ClodTones, 2, 4);
            Temple.Dust.Burst(x, feet - 1, 16, 74, 30, 0.6, SmokeBits, 3, 6);
        }
        else if (clock >= 0.4) chiefLanded.Remove(mob.Id);
        // Two rings go out over the ground from where it came down.
        for (int k = 0; k < 2; k++)
        {
            double v = (clock - 0.05 * k) / 0.30;
            if (v is > 0 and < 1) RingOut(x, feet - 1, blow.Radius * World.TS * (0.35 + 0.75 * Math.Sqrt(v)), 1 - v, k == 0 ? ShieldSparks[0] : WarnTone, k == 0 ? 2 : 1);
        }
        return 0;
    }

    // A place on the ground that something is coming down on (Art/WarnArt.cs): a line round it, and a round within that grows until it reaches the line.
    void Marked(double x, double y, double wide, double u, bool moves = false)
    {
        u = Math.Clamp(u, 0, 1);
        Temple.Burning.Add(new TempleView.Laid(art.Warn.Round(Math.Max(3, wide * u)), x, y, 0.18 + 0.16 * u, Moves: moves));
        Temple.Burning.Add(new TempleView.Laid(art.Warn.Ring(wide), x, y, 0.55 + 0.4 * u, Moves: moves));
    }

    // A line that goes out over the ground from something that has come down, or is called out.
    void RingOut(double x, double y, double wide, double much, Rgba tone, int broad)
    {
        int many = Math.Max(16, (int)(wide * 4));
        for (int k = 0; k < many; k++)
        {
            double at = k * 2 * Math.PI / many;
            Temple.OnFloor.Add(new TempleView.Point(Math.Round(x + wide * Math.Cos(at)), Math.Round(y + 0.66 * wide * Math.Sin(at)), tone, much, broad));
        }
    }

    // The blade as it goes round: an arc that runs about it, white at its edge and fainter the longer ago it was there; dust comes off its feet.
    void AddWhirl(Mob mob, BlowKind blow, double x, double feet, double t, double clock)
    {
        double at = t - blow.Windup;
        if (at < 0)
        {
            Marked(x, feet, blow.Radius * World.TS, 1 + at / blow.Windup, true);
            return;
        }
        if (at >= blow.Spins) return;
        // A crescent: broad and white where the blade is, and narrower, bluer and fainter the longer ago it was there.
        double wide = blow.Radius * World.TS + 4, head = clock * ChiefTurns * 2 * Math.PI, back = 3.9;
        int steps = (int)(wide * back * 1.25);
        for (int k = steps; k >= 0; k--)
        {
            double u = k / (double)steps, a = head - u * back, c = Math.Cos(a), s = Math.Sin(a), thick = 5.2 * Math.Pow(1 - u, 0.8) * Math.Min(1, 0.35 + k * 0.10);
            for (int n = 0; n < thick; n++)
            {
                double r = wide - n;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x + r * c), Math.Round(feet - 9 + 0.62 * r * s), BladeTones[Math.Min(3, (int)(u * 3.2) + (n > 2 ? 1 : 0))], Math.Min(1, 1.25 * (1 - u)), 1));
            }
        }
        if (fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-9.0, 9.0), Y = feet, H = 1, VX = fishChance.Between(-30.0, 30.0), VY = fishChance.Between(-12.0, 12.0), VH = fishChance.Between(14.0, 34.0), Lasts = 0.4, Colour = ClodTones[fishChance.Below(4)], Size = 1, Weight = 90 });
    }

    // Three rings, one after another, that go out from it over the ground and push all before them.
    void AddRoar(Mob mob, double x, double feet, double t)
    {
        for (int k = 0; k < 4; k++)
        {
            double v = (t - Mustering.Throws + 0.08 - 0.16 * k) / 0.42;
            if (v is <= 0 or >= 1) continue;
            RingOut(x, feet - 2, 8 + (Mustering.Within * World.TS - 8) * v, 0.9 * (1 - v), k == 0 ? ShieldSparks[0] : RageMotes[Math.Min(2, k)], k == 0 ? 2 : 1);
        }
        Lights.Add(new MovingLight { X = x, Y = feet - 8, Reach = 3.0, Colour = RageLight, Strength = 0.6 * Math.Clamp(1.4 - Math.Abs(t - Mustering.Throws - 0.2) * 2, 0, 1) });
    }
}
