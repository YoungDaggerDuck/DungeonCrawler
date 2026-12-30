// The place of five fires as a frame shows it (decision 0240; Scene.cs is the hub; Game.Sim's Vigils says what happens): fire that runs from a bowl along its channel in the floor to the chest and burns on in it; what steps out of the flames, which is of ember itself; and the fires drawn into the chest before its lid goes up.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // The light out of a chest that has something in it.
    static readonly Rgba HeartLight = new(255, 206, 120);

    static readonly Rgba FireWhite = Rgba.Hex("#fff2c0"), FireGold = Rgba.Hex("#ffc858"), FireOrange = Rgba.Hex("#f58a34"), FireRed = Rgba.Hex("#c8462a");
    static readonly Rgba[] FireBits = [FireGold, FireOrange, FireWhite], AshBits = [Rgba.Hex("#8c8288"), Rgba.Hex("#5c545e"), FireRed];
    static readonly Rgba FireGlow = new(255, 160, 78);

    // The fires on their way into the chest: from where, to where, and since when.
    readonly List<(double X, double Y, double ToX, double ToY, double At)> drawnFires = [];
    double vigilHolds = -9;

    // Since when each thing in the chest has been there to be seen, by where it is in the row.
    readonly double[] heldSince = new double[24];
    int heldSeen;

    void AttachVigils(GameSession session)
    {
        session.Vigils.Told += (moment, x, y, number) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case VigilMoment.Lights:
                    dust.Burst(x, y - 18, 30, 60, 110, 0.8, FireBits, 1, 5, shines: true);
                    bursts.Add((x, y - 14, now, 8, 0.7, FireGlow));
                    break;
                case VigilMoment.Stood:
                    dust.Burst(x, y - 18, 26, 50, 130, 0.9, FireBits, 1, 5, shines: true);
                    bursts.Add((x, y - 14, now, 7, 0.6, FireGlow));
                    break;
                case VigilMoment.Lost: dust.Burst(x, y - 40, 14 * number, 70, 60, 1.2, AshBits, 1, 20); break;
                case VigilMoment.Reaches:
                    dust.Burst(x, y - 6, 24, 70, 70, 0.6, FireBits, 1, 4, shines: true);
                    for (int k = 0; k < 9; k++) Sparkle(x, y - 14, 15, 9, CoinLights, 0.9);
                    bursts.Add((x, y - 8, now, 6, 0.8, HeartLight));
                    (gulpShakes, gulpShakesBy) = (now, 1.0);
                    break;
                case VigilMoment.Steps:
                    dust.Burst(x, y - 6, 34, 80, 90, 0.7, FireBits, 1, 5, shines: true);
                    bursts.Add((x, y - 6, now, 4.5, 0.5, FireGlow));
                    break;
                case VigilMoment.Holds: vigilHolds = now; break;
                case VigilMoment.Draws:
                    foreach (Vigil v in session.Vigils.All)
                        if (v.Here && v.Opening >= 0) drawnFires.Add((x, y - 18, (v.X + VigilPlan.MiddleX + 0.5) * World.TS, (v.Y + VigilPlan.MiddleY + 1) * World.TS - 10, now));
                    dust.Burst(x, y - 18, 12, 30, 40, 0.9, AshBits, 1, 4);
                    break;
                case VigilMoment.Opens:
                    dust.Burst(x, y - 14, 50 + 20 * number, 110, 150, 1.1, FireBits, 1, 6, shines: true);
                    for (int k = 0; k < 10 + 6 * number; k++) Sparkle(x, y - 20, 24, 22, CoinLights, 1.6);
                    bursts.Add((x, y - 10, now, 9 + 2 * number, 1.5, HeartLight));
                    (gulpShakes, gulpShakesBy) = (now, 1.2 + 0.5 * number);
                    break;
                case VigilMoment.Dies: dust.Burst(x, y - 18, 20, 30, 50, 1.2, AshBits, 1, 5); break;
                case VigilMoment.Fades: dust.Burst(x, y - 4, 26, 40, 70, 1.0, AshBits, 1, 5); break;
            }
        };
    }

    void AddVigils(GameSession session, double clock)
    {
        for (int k = drawnFires.Count - 1; k >= 0; k--)
        {
            (double x, double y, double tx, double ty, double at) = drawnFires[k];
            double t = (clock - at) / 0.42;
            if (t > 1.5) { drawnFires.RemoveAt(k); continue; }
            for (int n = 0; n < 26; n++)
            {
                double u = t - n * 0.02;
                if (u is < 0 or > 1) continue;
                u *= u;
                double px = Num.Lerp(x, tx, u) + 3 * Math.Sin(n * 1.7 + clock * 30), py = Num.Lerp(y, ty, u) - 30 * u * (1 - u) + 2 * Math.Cos(n * 2.3 + clock * 26);
                Temple.Lights.Add(new TempleView.Point(Math.Round(px), Math.Round(py), n < 5 ? FireWhite : n < 14 ? FireGold : FireOrange, 1 - n / 30.0, n < 14 ? 2 : 1));
                if (n == 0) Lights.Add(new MovingLight { X = px, Y = py, Reach = 4, Colour = FireGlow, Strength = 0.8 });
            }
        }
        for (int i = 0; i < session.Vigils.All.Count; i++)
        {
            Vigil v = session.Vigils.All[i];
            if (!v.Here) continue;
            double cx = (v.X + VigilPlan.MiddleX + 0.5) * World.TS, cy = (v.Y + VigilPlan.MiddleY + 0.5) * World.TS;
            if (FarOff(cx, cy)) continue;
            AddHeld(v, cx, cy + 8, clock);
            if (v.Lit == 0) continue;
            int drawn = v.Opening >= 0 ? (int)(v.Opening / Vigils.DrawsEvery) : 0, nth = 0;
            for (int k = 0; k < v.Burns.Length; k++)
            {
                if (v.Burns[k] < 0)
                {
                    // The next is theirs to light: its coals breathe.
                    if (v.Asks && session.World.GetTile(TileLayer.Object, v.X + VigilPlan.Fires[k].X, v.Y + VigilPlan.Fires[k].Y) == Tiles.Brazier) Coals((v.X + VigilPlan.Fires[k].X + 0.5) * World.TS, (v.Y + VigilPlan.Fires[k].Y + 1) * World.TS, k, clock);
                    continue;
                }
                if (nth++ < drawn) continue;
                // (The fire of a wave that is not stood yet stays in its bowl.)
                double runs = k != v.Latest || v.Won == v.Lit ? 99 : v.Runs - Vigils.RunsAfter;
                if (runs >= 0) AddFireRun(cx, cy, k, runs, clock);
            }
            // The chest is warm with as many as have come to it; and gathers itself before it opens.
            double gathers = v.Opening >= 0 ? Math.Min(1, v.Opening) : 0;
            Lights.Add(new MovingLight { X = cx, Y = cy, Reach = 2.6 + 0.5 * v.Won + 2 * gathers, Colour = HeartLight, Strength = 0.14 * v.Won + 0.5 * gathers });
            if (gathers > 0 && fishChance.Below(2) == 0) Sparkle(cx, cy - 6, 20, 14, CoinLights, 0.7);
        }
    }

    // Coals nobody has lit yet, while whoever is there makes up their mind.
    void Coals(double x, double y, int own, double clock)
    {
        double breath = 0.5 + 0.5 * Math.Sin(clock * 2.6 + own * 1.7);
        Lights.Add(new MovingLight { X = x, Y = y - 4, Reach = 2.0 + 0.5 * breath, Colour = FireGlow, Strength = 0.30 + 0.30 * breath });
        for (int k = 0; k < 5; k++) Temple.Lights.Add(new TempleView.Point(Math.Round(x) - 4 + 2 * k, y - 17 - k % 2, k % 2 == 0 ? FireOrange : FireRed, 0.35 + 0.6 * breath));
        if (fishChance.Below(26) == 0) Temple.Dust.Burst(x, y - 17, 1, 8, 34, 1.0, FireBits, 1, 3, shines: true);
    }

    // What is in the chest so far, for everybody to see: over it, in one row or two, swaying a little, each with how many there are of it.
    void AddHeld(Vigil v, double cx, double foot, double clock)
    {
        if (v.Held.Count < heldSeen) heldSeen = 0;
        for (; heldSeen < Math.Min(v.Held.Count, heldSince.Length); heldSeen++) heldSince[heldSeen] = clock + 0.16 * (heldSeen % 4);
        if (v.Held.Count == 0) return;
        // (As it opens they sink back into it, and are thrown out of it for good.)
        double sinks = v.Opening >= 0 ? Math.Min(1, v.Opening / 0.5) : 0;
        int across = v.Held.Count <= 5 ? v.Held.Count : (v.Held.Count + 1) / 2;
        for (int k = 0; k < v.Held.Count && k < heldSince.Length; k++)
        {
            double u = Math.Clamp((clock - heldSince[k]) / 0.45, 0, 1), up = u * (2 - u) * (1 - sinks);
            if (up <= 0) continue;
            int row = k / across, inRow = Math.Min(across, v.Held.Count - row * across);
            double x = cx + (k % across - (inRow - 1) / 2.0) * 20 * up, h = (47 + 21 * row + 3 * Math.Cos((k % across - (inRow - 1) / 2.0) * 0.7) + 1.5 * Math.Sin(clock * 2.1 + k * 0.9)) * up;
            PixelCanvas of = art.Item(v.Held[k].Item);
            Movers.Add(new Mover { Picture = of, Glow = of, Dims = 0.25, OriginX = of.Width / 2, OriginY = of.Height, X = Math.Round(x), Y = foot, H = Math.Round(h), Depth = foot + 2 + row, Order = 6, Id = 7_730_000 + k });
            if (u >= 1 && sinks <= 0 && v.Held[k].Count > 1) AddCount(Math.Round(x) + of.Width / 2, foot - Math.Round(h), v.Held[k].Count);
        }
        Lights.Add(new MovingLight { X = cx, Y = foot - 6, Reach = 3.4, Colour = HeartLight, Strength = 0.30 * (1 - sinks) });
    }

    // How many there are of something, in small figures that end at a place.
    void AddCount(double right, double bottom, int count)
    {
        for (int at = 0; count > 0; at++, count /= 10)
        {
            string of = Digits[count % 10];
            for (int k = 0; k < 15; k++)
                if (of[k] == '#')
                {
                    double x = right - 3 - 4 * at + k % 3, y = bottom - 5 + k / 3;
                    Temple.Lights.Add(new TempleView.Point(x + 1, y + 1, DigitShade, 0.9));
                    Temple.Lights.Add(new TempleView.Point(x, y, FireWhite, 1));
                }
        }
    }

    static readonly Rgba DigitShade = Rgba.Hex("#2a2028");
    static readonly string[] Digits = ["####.##.##.####", ".#.##..#..#.###", "##...#.#.#..###", "##...#.#...###.", "#.##.####..#..#", "####..##...###.", ".###..####.####", "###..#.#..#..#.", "####.#####.####", "####.####..###."];

    // Fire in one of the channels, from its bowl toward the chest: small flames that stand in it, taller where it has just come to.
    void AddFireRun(double cx, double cy, int fire, double burns, double clock)
    {
        (int fx, int fy) = VigilPlan.Fires[fire];
        double dx = (fx - VigilPlan.MiddleX) * World.TS, dy = (fy - VigilPlan.MiddleY) * World.TS + 2, far = Math.Sqrt(dx * dx + dy * dy), ux = dx / far, uy = dy / far, from = far - 12, to = 26;
        double run = Math.Clamp(burns / Vigils.RunsFor, 0, 1), front = Num.Lerp(from, to, run);
        for (double s = front; s < from; s += 1.0)
        {
            int n = (int)(s * 2) + fire * 97;
            double near = run < 1 ? Math.Max(0, 1 - (s - front) / 14) : 0, own = Hash.Hash2(n, fire, 0xF17), licks = 0.5 + 0.5 * Math.Sin(clock * (7 + 6 * own) + own * 40), high = 1.6 + (3.4 + 6 * near) * licks * (0.25 + 1.35 * own * own);
            double x = Math.Round(cx + ux * s + (Hash.Hash2(n, fire, 0xF18) - 0.5) * 2.4), y = Math.Round(cy + uy * s + (Hash.Hash2(n, fire, 0xF19) - 0.5) * 1.8);
            for (int h = 0; h < high; h++) Temple.Lights.Add(new TempleView.Point(x, y - h, h == 0 ? FireGold : h < high * 0.55 ? FireOrange : FireRed, h == 0 ? 0.95 : 0.8));
            if (near > 0.6) Temple.Lights.Add(new TempleView.Point(x, y - 1, FireWhite, near));
        }
        for (double s = Math.Max(front, to); s < from; s += 22) Lights.Add(new MovingLight { X = cx + ux * s, Y = cy + uy * s, Reach = 2.5, Colour = FireGlow, Strength = 0.42 + 0.08 * Math.Sin(clock * 11 + s + fire) });
        if (run < 1) Lights.Add(new MovingLight { X = cx + ux * front, Y = cy + uy * front, Reach = 3.6, Colour = FireGlow, Strength = 0.9 });
        if (fishChance.Below(9) == 0) Temple.Dust.Burst(cx + ux * Num.Lerp(front, from, fishChance.Between(0.0, 1.0)), cy + uy * Num.Lerp(front, from, fishChance.Between(0.0, 1.0)), 1, 10, 46, 1.1, FireBits, 1, 2, shines: true);
    }

    // One that has stepped out of a fire: of ember all over, and it shines; sparks go up off it.
    void EmberOver(Mob mob, Span<Mover> parts, double clock)
    {
        foreach (ref Mover part in parts)
        {
            PixelCanvas hot = art.InEmber(part.Picture);
            (part.Picture, part.Glow, part.Dims) = (hot, hot, 0.26 + 0.10 * Math.Sin(clock * 6 + mob.Id));
        }
        Lights.Add(new MovingLight { X = mob.Body.X, Y = mob.Body.Y, Reach = 3.4, Colour = FireGlow, Strength = 0.62 + 0.08 * Math.Sin(clock * 8 + mob.Id) });
        if (fishChance.Below(7) == 0) Temple.Dust.Burst(mob.Body.X + fishChance.Between(-7.0, 7.0), mob.Body.Y - 6, 1, 14, 52, 0.9, FireBits, 1, 2, shines: true);
    }
}
