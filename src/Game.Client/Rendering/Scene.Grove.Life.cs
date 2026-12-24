// Those who live in the Blushgrove, as a frame shows them (Scene.Grove.cs is the hub): the old man, at his counter, in his chair, on his way or at the table; Hazel, his guest, a badger, who sits by the fire and comes along to the table; the cat, who comes after her; the bathers in the
// spring; and the fox of light. Where the old man and the fox are is the session's to say; the others are only seen.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How far along their own ways to the table the guest and the cat are, in pixels; and where the fox last set a foot, and those it set.
    double hazelGone, catGone, foxLastX, foxLastY;
    readonly (double X, double Y, double At)[] prints = new (double, double, double)[28];
    int nextPrint;

    // From the fire to the table: out by the door after the old man, and round the table to a cushion of their own.
    static readonly (double X, double Y)[] HazelWay = Along([(267, 306), (257, 314)], 7, [(556, 450), (626, 447), (639, 421)]), CatWay = Along([(187, 312), (222, 323), (240, 338)], 10, [(560, 455), (595, 441)]);
    static readonly double HazelLong = LongOf(HazelWay), CatLong = LongOf(CatWay);

    static (double, double)[] Along((double, double)[] first, int from, (double, double)[] last) => [.. first, .. BlushgrovePlan.ToTable[from..^3].Select(p => ((double)p.X, (double)p.Y)), .. last];

    static double LongOf((double X, double Y)[] way)
    {
        double far = 0;
        for (int k = 1; k < way.Length; k++) far += Math.Sqrt((way[k].X - way[k - 1].X) * (way[k].X - way[k - 1].X) + (way[k].Y - way[k - 1].Y) * (way[k].Y - way[k - 1].Y));
        return far;
    }

    static (double X, double Y, bool West) On((double X, double Y)[] way, double gone)
    {
        for (int k = 1; k < way.Length; k++)
        {
            double dx = way[k].X - way[k - 1].X, dy = way[k].Y - way[k - 1].Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (gone <= far) return (way[k - 1].X + dx * gone / Math.Max(1e-6, far), way[k - 1].Y + dy * gone / Math.Max(1e-6, far), dx < 0);
            gone -= far;
        }
        return (way[^1].X, way[^1].Y, false);
    }

    void AddLife(GameSession session, GroveState st)
    {
        GroveArt own = GroveOf;
        int second = (int)groveNow;

        // The old man.
        (double mx, double my) = Blushgrove.ManAt(st);
        (mx, my) = (mx - groveLeft, my - groveTop);
        bool walks = Blushgrove.ManWalks(st);
        if (walks) (mx, my) = Aside(0, mx, my);
        else goers[0] = new Goer(mx, my, 0, 0, 0);
        (Reel man, double line) = walks || st.Man == GroveSeat.Gate ? (own.ManWalks, my) : st.Man switch { GroveSeat.Chair => (own.ManSits, my + 2), GroveSeat.Table => (own.ManOnMat, my + 7), _ => (st.Tea == 1 ? own.ManPours : own.ManStands, my) };
        // On his way he goes a little up and down, a step at a time.
        double step = walks ? Math.Abs(Math.Sin(st.ManGone * 0.27)) * 1.6 : 0;
        Put(man, second % man.Count, mx, my - Math.Round(step), line);
        manShown = (man, second % man.Count, mx, my, line);

        // His guest and the cat go after him to the table, and home again.
        bool party = st.Man == GroveSeat.Table;
        double lag = party && walks ? st.ManGone : 1e9;
        if (grove.New) (hazelGone, catGone) = party && !walks ? (HazelLong, CatLong) : (0, 0);
        double hazelWas = hazelGone, catWas = catGone;
        if (lag > 70) hazelGone = Math.Clamp(hazelGone + (party ? 36 : -36) * grovePassed, 0, HazelLong);
        if (lag > 104) catGone = Math.Clamp(catGone + (party ? 42 : -42) * grovePassed, 0, CatLong);
        (double gx, double gy, _) = On(HazelWay, hazelGone);
        if (hazelGone != hazelWas) (gx, gy) = Aside(1, gx, gy);
        double breath = groveNow % 3.4;
        Put(own.Hazel, breath < 0.17 ? 1 : breath is > 1.2 and < 2.4 ? 2 : 0, gx, gy - (hazelGone != hazelWas ? Math.Round(Math.Abs(Math.Sin(hazelGone * 0.24)) * 1.6) : 0), hazelGone >= HazelLong ? gy + 6 : gy);
        (double kx, double ky, bool west) = On(CatWay, catGone);
        if (catGone != catWas)
        {
            (kx, ky) = Aside(2, kx, ky);
            Picture cat = own.CatWalks[(int)(groveNow * 6) % 2];
            // Drawn as it goes west.
            bool turned = west == (catGone < catWas);
            Put(turned ? own.Turned(cat.Colour) : cat.Colour, null, turned ? cat.Width - 1 - cat.OriginX : cat.OriginX, cat.OriginY, kx, ky, ky);
        }
        else Put(own.CatSleeps[(int)(groveNow * 0.8) % 2], kx, ky, ky + 6);

        // The bathers, up to their chins; now and then a ring goes out from one.
        (int sx, int sy) = GrovePlaces.Spring;
        for (int k = 0; k < 5; k++)
        {
            (int dx, int dy, int which) = k switch { 0 => (-48, 6, 0), 1 => (34, 0, 1), 2 => (2, 27, 2), 3 => (62, -26, 0), _ => (24, 26, 3) };
            Put(own.Capybaras[which], sx + dx, sy + dy + Math.Round(0.8 * Math.Sin(groveNow * 1.1 + k * 1.7)), sy + dy, id: k);
            if (grovePassed > 0 && Math.Floor(groveNow * 0.33 + k * 0.3) != Math.Floor((groveNow - grovePassed) * 0.33 + k * 0.3)) Ripple(sx + dx + 2, sy + dy + 3, 1.6, which >= 2 ? 7 : 11);
        }

        AddFox(st);
    }

    // Each of the three on their way: where they were on it last, which way they go, and how far beside it they walk just now.
    record struct Goer(double X, double Y, double DX, double DY, double Off);
    readonly Goer[] goers = new Goer[3];

    // Whoever is on their way goes round the player, not through them: a little beside their way while the player stands on it.
    (double X, double Y) Aside(int who, double x, double y)
    {
        ref Goer g = ref goers[who];
        double dx = x - g.X, dy = y - g.Y, l = Math.Sqrt(dx * dx + dy * dy);
        if (l > 24) g = new Goer(x, y, 0, 0, 0);
        else if (l > 1e-6) (g.DX, g.DY) = (g.DX + (dx / l - g.DX) * 0.2, g.DY + (dy / l - g.DY) * 0.2);
        (g.X, g.Y) = (x, y);
        double px = PlayerX - groveLeft - x, py = PlayerY - groveTop - y, along = px * g.DX + py * g.DY, across = py * g.DX - px * g.DY;
        double room = Math.Max(0, 15 - Math.Abs(across)) * Smooth(1 - Math.Abs(along) / 27);
        g.Off += ((across >= 0 ? -room : room) - g.Off) * Math.Min(1, grovePassed * 9);
        return (x - g.DY * g.Off, y + g.DX * g.Off);
    }

    // The old man as he was drawn: for the line of light round him.
    (Reel Reel, int Frame, double X, double Y, double Line) manShown;

    // Something touches one of the waters of the place.
    void Ripple(double x, double y, double how, double broad)
    {
        foreach (OpenWater water in Waters)
            if (water.Ready && water.Wet(groveLeft + x, groveTop + y)) water.Surface!.Drop(groveNow, groveLeft + x, groveTop + y, how, broad);
    }

    void AddFox(GroveState st)
    {
        GroveArt own = GroveOf;
        // Where it set its feet: a light each, going out.
        for (int k = 0; k < prints.Length; k++)
        {
            double age = groveNow - prints[k].At;
            if (age is < 0 or > 3.4 || prints[k].At == 0) continue;
            Temple.Burning.Add(new TempleView.Laid(own.Print, groveLeft + prints[k].X, groveTop + prints[k].Y, Math.Clamp(age / 0.15, 0, 1) * Math.Clamp(1 - (age - 0.8) / 2.6, 0, 1)));
        }
        if (st.Fox == 0) return;
        double form = st.Fox == 1 ? Smooth(st.FoxFor / Blushgrove.FoxForms) : 1, x = st.FoxX, y = st.FoxY + 4;
        if (st.Fox == 1 && form < 0.55)
        {
            // It gathers out of sparks of light.
            for (int k = 0; k < 2; k++) Sparkle(groveLeft + x, groveTop + y - 6, 16, 16, FoxSparks, 0.7);
        }
        else
        {
            bool goes = st.Fox == 2 && (st.FoxX != st.FoxToX || st.FoxY != st.FoxToY || st.FoxFor > 0);
            goes &= st.Fox == 2;
            Reel reel = goes ? own.FoxWalks : own.FoxSits;
            int frame = goes ? (int)(groveNow * 12) % reel.Count : groveNow * 0.31 % 1 > 0.93 ? 5 : Swung(Math.Sin(groveNow * 1.6) * 2, 1);
            // Drawn as it looks east.
            PixelCanvas colour = reel.Frames[frame];
            PixelCanvas? shine = reel.Shine[frame];
            int origin = reel.OriginX;
            if (st.FoxWest) (colour, shine, origin) = (own.Turned(colour), shine == null ? null : own.Turned(shine), colour.Width - 1 - reel.OriginX);
            Put(colour, shine ?? colour, origin, reel.OriginY, x, y, y + 1, 0.06);
            if (goes && Math.Abs(x - foxLastX) + Math.Abs(y - foxLastY) > 9)
            {
                prints[nextPrint] = (x - 3, y - (nextPrint % 2 == 0 ? 0 : 3), groveNow);
                nextPrint = (nextPrint + 1) % prints.Length;
                (foxLastX, foxLastY) = (x, y);
            }
        }
        Lamp(x, y - 4, 4.6, 0.72 * form, FoxLight);
        Glow(x, y - 12, 40, 0.55 * form, FoxLight);
    }

    static readonly Rgba[] FoxSparks = [new(150, 206, 255), new(196, 230, 255), new(236, 248, 255)];
}
