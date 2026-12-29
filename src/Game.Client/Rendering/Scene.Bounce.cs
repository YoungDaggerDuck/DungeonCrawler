// The glowcap hollow as a frame shows it (decision 0222; Scene.cs is the hub; Game.Sim's Sites.Bounce.cs throws whoever steps on a cap): caps that give and spring up, and what flies off them; whoever is in the air, or up on top; and the threads that run under the floor from the great glowcap to all that grow round it, along which its light goes out to them, a beat at a time,
// and comes back from any that throws somebody.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] BounceSpores = [Rgba.Hex("#ffe2c4"), Rgba.Hex("#f68e7c"), Rgba.Hex("#fff8ea")];
    static readonly Rgba ThreadDim = new(40, 128, 128), ThreadLit = new(150, 250, 224), BounceLight = new(255, 170, 140);

    /// <summary>How long a cap is pressed down, and then stands up higher than it was; how fast light goes along a thread, in pixels a second, and how often a beat of it leaves the great one.</summary>
    const double PressedFor = 0.09, SprungFor = 0.17, ThreadRuns = 88, ThreadBeats = 3.6;

    // The caps that have thrown somebody lately, by their tile, and when.
    readonly (int X, int Y, double At)[] sprung = new (int, int, double)[12];
    int nextSprung;
    double bounceNow;
    Func<int, int, int>? springOf;

    // The threads near: from a great glowcap to what grows round it, in art pixels, and each its own bend; found anew now and then.
    readonly List<(double X0, double Y0, double X1, double Y1, double Bend, int Number)> threadsNear = [];
    double threadsAt = -9;

    void AttachBounces(GameSession session)
    {
        for (int k = 0; k < sprung.Length; k++) sprung[k].At = -99;
        session.Sites.Told += (moment, x, y, number) =>
        {
            Dust dust = Temple.Dust;
            double now = session.Clock;
            switch (moment)
            {
                case SiteMoment.Bounces:
                    sprung[nextSprung] = (Num.FloorToInt(x / World.TS), Num.FloorToInt((y - 2) / World.TS), now);
                    nextSprung = (nextSprung + 1) % sprung.Length;
                    dust.Burst(x, y - 10, 10 + 3 * number, 60, 70, 0.55, BounceSpores, 1, 5, shines: true);
                    bursts.Add((x, y - 6, now, 3.4 + 0.5 * number, 0.4, BounceLight));
                    break;
                case SiteMoment.Lands: dust.Burst(x, y, 7, 34, 18, 0.35, FloorSmoke, 1, 3); break;
                case SiteMoment.Perches:
                    for (int k = 0; k < 70; k++)
                    {
                        (double sin, double cos) = Math.SinCos(k * 2.399);
                        dust.Burst(x + cos * (8 + k % 34), y - 78 + sin * 6 + Math.Abs(cos) * 14, 1, 60, 70, 1.5, CapDust, 1, 6, shines: true);
                    }
                    bursts.Add((x, y - 60, now, 13, 1.4, CapGlow));
                    (gulpShakes, gulpShakesBy) = (now, 1.4);
                    break;
            }
        };
    }

    int SpringOf(int x, int y)
    {
        for (int k = 0; k < sprung.Length; k++)
        {
            if (sprung[k].X != x || sprung[k].Y != y) continue;
            double since = bounceNow - sprung[k].At;
            if (since >= 0 && since < PressedFor) return 1;
            if (since >= 0 && since < PressedFor + SprungFor) return 2;
        }
        return 0;
    }

    void AddBounces(GameSession session, double clock)
    {
        bounceNow = clock;
        Temple.SpringOf = springOf ??= SpringOf;
        if (Math.Abs(clock - threadsAt) > 0.7)
        {
            threadsAt = clock;
            FindThreads(session.World);
        }
        for (int k = 0; k < threadsNear.Count; k++) AddThread(threadsNear[k], clock);
        // Now and then a spore goes up out of a cap near, and hangs in the light.
        if (threadsNear.Count > 0 && fishChance.Below(4) == 0)
        {
            (_, _, double x, double y, _, _) = threadsNear[fishChance.Below(threadsNear.Count)];
            Sparkle(x, y - 12, 26, 14, CapDust, 2.4);
        }
    }

    // From each great glowcap in sight to every glowcap, great or small, within nine tiles of it, but none through rock.
    void FindThreads(World world)
    {
        threadsNear.Clear();
        int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS), across = (int)(seenX / World.TS) + 6, down = (int)(seenY / World.TS) + 8;
        for (int gy = py - down; gy <= py + down; gy++)
            for (int gx = px - across; gx <= px + across; gx++)
            {
                if (world.GetTile(TileLayer.Object, gx, gy) is not (Tiles.GreatGlowcap or Tiles.GreatGlowcapDark)) continue;
                for (int y = gy - 9; y <= gy + 9 && threadsNear.Count < 40; y++)
                    for (int x = gx - 9; x <= gx + 9 && threadsNear.Count < 40; x++)
                    {
                        if (world.GetTile(TileLayer.Object, x, y) is not (Tiles.BounceCap or Tiles.TallGlowcap or Tiles.Glowcap) || (x - gx) * (x - gx) + (y - gy) * (y - gy) > 81) continue;
                        double x0 = (gx + 0.5) * World.TS, y0 = (gy + 0.8) * World.TS, x1 = (x + 0.5) * World.TS, y1 = (y + 0.8) * World.TS;
                        if (RockBetween(world, x0, y0, x1, y1)) continue;
                        threadsNear.Add((x0, y0, x1, y1, (Hash.Hash2(x, y, 0x7E1) - 0.5) * 0.5, threadsNear.Count));
                    }
            }
    }

    static bool RockBetween(World world, double x0, double y0, double x1, double y1)
    {
        double dx = x1 - x0, dy = y1 - y0, far = Math.Sqrt(dx * dx + dy * dy);
        for (double t = 8; t < far; t += 8)
            if (world.GetTile(TileLayer.Wall, Num.FloorToInt((x0 + dx * t / far) / World.TS), Num.FloorToInt((y0 + dy * t / far) / World.TS)) != Tiles.None) return true;
        return false;
    }

    void AddThread((double X0, double Y0, double X1, double Y1, double Bend, int Number) t, double clock)
    {
        double dx = t.X1 - t.X0, dy = t.Y1 - t.Y0, far = Math.Sqrt(dx * dx + dy * dy), beat = clock / ThreadBeats, at = (beat - Math.Floor(beat)) * ThreadBeats * ThreadRuns;
        // A beat that comes back from a cap that has just thrown somebody.
        double back = -99;
        int tx = Num.FloorToInt(t.X1 / World.TS), ty = Num.FloorToInt((t.Y1 - 4) / World.TS);
        for (int k = 0; k < sprung.Length; k++)
            if (sprung[k].X == tx && sprung[k].Y == ty && clock - sprung[k].At is >= 0 and < 3 and var since) back = far - since * ThreadRuns * 1.5;
        for (double s = 9; s < far - 4; s += 1)
        {
            double u = s / far, bow = Math.Sin(Math.PI * u) * t.Bend * far + 2.6 * Math.Sin(s * 0.11 + t.Number * 1.7), x = t.X0 + dx * u - dy / far * bow, y = t.Y0 + dy * u + dx / far * bow * 0.8;
            if (Math.Abs(x - PlayerX) > seenX + 4 || Math.Abs(y - PlayerY) > seenY + 4) continue;
            double lit = Math.Max(0, 1 - Math.Abs(s - at) / 13), home = Math.Max(0, 1 - Math.Abs(s - back) / 16), much = Math.Max(lit, home * 1.2);
            // (It is broken here and there: it runs under the floor.)
            if (much < 0.05 && Hash.Below((int)s / 5, t.Number, 0x7E2, 5) < 3) continue;
            Temple.Lights.Add(new TempleView.Point(Math.Round(x), Math.Round(y), much > 0.4 ? ThreadLit : ThreadDim, 0.22 + 0.62 * Math.Min(1, much)));
        }
    }

    // Whoever is off the ground is drawn as high as they are, their shadow under them on the floor.
    void LiftPlayer(Player player, Span<Mover> parts)
    {
        double high = Math.Round(player.High);
        if (high <= 0) return;
        foreach (ref Mover part in parts) part.H += high;
    }
}
