// What is seen of the accessories that have a trick (decisions 0211 and 0235; Scene.cs is the hub; Game.Sim's Trinkets says what happens): a canary that sits on the head of whoever wears it and sings toward ore that lies hidden; a hook on its line;
// a firefly on its way; a bell whose rings go in and not out; a blow heard twice; thorns; and a grey feather that comes down where somebody should have fallen.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] LineTones = [new(214, 180, 124), new(150, 110, 70)], ThornTones = [new(126, 150, 74), new(84, 104, 52), new(214, 196, 140)], HomeTones = [new(255, 244, 196), new(255, 214, 118), new(232, 168, 74)];
    static readonly Rgba EchoTone = new(186, 214, 255), HomeTone = new(255, 214, 118), FlyTone = new(214, 255, 122), OreHint = new(255, 236, 150);

    // Notes on their way: from where, toward where, since when and which.
    readonly List<(double X, double Y, double ToX, double ToY, double At, int Look)> songs = [];
    readonly List<(double X, double Y, double At)> feathers = [];
    double sangAt = -9;

    void AttachTrinkets(GameSession session)
    {
        session.Trinkets.Told += (moment, x, y) =>
        {
            Dust dust = Temple.Dust;
            double now = session.Clock;
            switch (moment)
            {
                case TrinketMoment.Echoes:
                    bursts.Add((x, y - 6, now, 2.2, 0.35, EchoTone));
                    bursts.Add((x, y - 6, now + 0.11, 3.4, 0.45, EchoTone));
                    dust.Burst(x, y, 9, 90, 60, 0.4, [EchoTone, White], 2, 4, shines: true);
                    break;
                case TrinketMoment.Misses: dust.Settle(x, y + 6, 12, PaleDust, 0.3); break;
                case TrinketMoment.Feather:
                    feathers.Add((x, y, now));
                    bursts.Add((x, y - 8, now, 5, 1.0, White));
                    dust.Burst(x, y, 16, 60, 70, 0.9, [White, new Rgba(198, 196, 210)], 1, 5, shines: true);
                    break;
                case TrinketMoment.Stings: dust.Burst(x, y - 4, 12, 90, 50, 0.4, ThornTones, 2, 3); break;
                case TrinketMoment.Bites:
                    dust.Burst(x, y - 6, 8, 60, 50, 0.35, RailSparks, 1, 2, shines: true);
                    break;
                case TrinketMoment.Hauled: dust.Settle(x, y + 7, 14, PaleDust, 0.35); break;
                case TrinketMoment.Lights:
                    // It is set down with a flourish: a spark out of the hand, and the flame is there.
                    for (int k = 0; k < 6; k++) dust.Draw(PlayerX, PlayerY + 4, 12, x, y + 4, 12, 0.22 + 0.03 * k, RailSparks[k % 3]);
                    dust.Burst(x, y + 6, 8, 34, 60, 0.5, RailSparks, 1, 3, shines: true);
                    break;
                case TrinketMoment.Sings:
                    sangAt = now;
                    for (int k = 0; k < 3; k++) songs.Add((0, 0, x, y, now + 0.16 * k, k & 1));
                    break;
                case TrinketMoment.Breaks: dust.Burst(x, y, 6, 40, 30, 0.4, HomeTones, 1, 6, shines: true); break;
                case TrinketMoment.Home:
                    bursts.Add((x, y - 6, now, 6, 0.9, HomeTone));
                    for (int k = 0; k < 18; k++) Sparkle(x, y + 6, 16, 26, HomeTones, 1.1);
                    break;
                case TrinketMoment.LetOut or TrinketMoment.Leaves: dust.Burst(x, y - 8, 8, 30, 40, 0.7, [FlyTone, White], 1, 3, shines: true); break;
                case TrinketMoment.Finds:
                    bursts.Add((x, y - 6, now, 5, 1.2, FlyTone));
                    for (int k = 0; k < 14; k++) Sparkle(x, y + 4, 14, 22, [FlyTone, White], 1.2);
                    break;
            }
        };
    }

    void AddTrinkets(GameSession session, double between)
    {
        Player player = session.Player;
        double clock = session.Clock + between * GameSession.Tick;
        AddLine(player, between);
        AddFirefly(session, clock, between);
        AddHomeBell(session, clock);
        for (int k = feathers.Count - 1; k >= 0; k--)
        {
            (double x, double y, double at) = feathers[k];
            double t = (clock - at) / 2.4;
            if (t is < 0 or > 1)
            {
                feathers.RemoveAt(k);
                continue;
            }
            double sways = Math.Sin(t * 13);
            Picture look = art.GreyFeathers[sways > 0.35 ? 0 : sways < -0.35 ? 2 : Math.Cos(t * 13) > 0 ? 1 : 3];
            Movers.Add(new Mover { Picture = look.Colour, Glow = t < 0.6 ? look.Colour : null, Dims = t, OriginX = look.OriginX, OriginY = look.OriginY, X = x + 7 * sways, Y = y + 9, H = 38 * (1 - t), Order = 6, Id = 7_698_100 + k });
        }
        AddCanary(player, clock);
    }

    // The hook on its line: out, holding, or back again.
    void AddLine(Player player, double between)
    {
        // (A grapnel has two: decision 0286. Whichever was thrown last runs from the hand they hold out after it, the other from their side.)
        bool two = OnALine(player.Second);
        AddLine(player, player.Going, between, 7_698_000, player.Held.Item == Items.Grapnel, !two);
        AddLine(player, player.Second, between, 7_698_001, true, true);
    }

    static bool OnALine(Going going) => going.Kind is GoingKind.Throws or GoingKind.Slips or GoingKind.Hauled;

    /// <summary>Whether somebody has a hook out and holds its line: they are seen with an arm out after it.</summary>
    static bool HoldsALine(Player player) => OnALine(player.Going) || OnALine(player.Second);

    void AddLine(Player player, Going going, double between, int id, bool grapnel, bool fromTheHand)
    {
        if (!OnALine(going)) return;
        double u = going.Lasts > 0 ? Math.Clamp((going.Since + between * GameSession.Tick) / going.Lasts, 0, 1) : 1;
        (int atX, int atY, _) = art.Figures.Hand(player.Heading, FigurePose.Out);
        double hx = PlayerX + (fromTheHand ? atX : 0), hy = fromTheHand ? PlayerY + player.Body.HalfH + atY : PlayerY - 3, tx = going.AtX, ty = going.AtY - 4;
        if (going.Kind == GoingKind.Throws) (tx, ty) = (Num.Lerp(going.FromX, tx, u), Num.Lerp(going.FromY, ty, u));
        else if (going.Kind == GoingKind.Slips) (tx, ty) = (Num.Lerp(tx, going.FromX, u), Num.Lerp(ty, going.FromY, u) + 6 * Math.Sin(Math.PI * u));
        double dx = tx - hx, dy = ty - hy, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 3) return;
        // (It is slack as it flies and tight as it pulls.)
        double slack = going.Kind == GoingKind.Hauled ? 0.4 : 3.2;
        int steps = (int)(far / 1.6);
        for (int k = 1; k < steps; k++)
        {
            double v = k / (double)steps, wave = slack * Math.Sin(Math.PI * v) * Math.Sin(v * 9 - u * 14);
            Temple.Lights.Add(new TempleView.Point(Math.Round(hx + dx * v - dy / far * wave), Math.Round(hy + dy * v + dx / far * wave), LineTones[k / 2 % 2], 1, 1, Lit: true));
        }
        if (grapnel)
        {
            (int way, double turn) = Tilt(dx, dy);
            PixelCanvas claws = art.Aids.GrapnelHead[way == 0 ? 0 : 1];
            Movers.Add(new Mover { Picture = claws, OriginX = claws.Width / 2, OriginY = claws.Height / 2, X = tx, Y = ty + 12, H = 12, Turn = turn, Order = 6, Id = id });
            return;
        }
        Picture head = art.HookHeads[Math.Abs(dx) >= Math.Abs(dy) ? dx >= 0 ? 0 : 1 : dy >= 0 ? 2 : 3];
        Movers.Add(new Mover { Picture = head.Colour, OriginX = head.OriginX, OriginY = head.OriginY / 2 + 1, X = tx, Y = ty + 12, H = 12, Order = 6, Id = id });
    }

    void AddFirefly(GameSession session, double clock, double between)
    {
        if (session.Trinkets.Fly is not { } fly) return;
        double out_ = Math.Clamp(fly.For / 0.4, 0, 1), blink = 0.75 + 0.25 * Math.Sin(clock * 9), h = 12 + 3 * Math.Sin(clock * 5.3), x = fly.X + 2.2 * Math.Sin(clock * 6.1), y = fly.Y + 1.4 * Math.Cos(clock * 7.3);
        Temple.Lights.Add(new TempleView.Point(Math.Round(x), Math.Round(y - h), White, out_, 2));
        for (int k = 1; k < 7; k++)
        {
            double t = clock - 0.035 * k;
            Temple.Lights.Add(new TempleView.Point(Math.Round(fly.X + 2.2 * Math.Sin(t * 6.1) - 0), Math.Round(fly.Y + 1.4 * Math.Cos(t * 7.3) - 12 - 3 * Math.Sin(t * 5.3)), FlyTone, out_ * (0.7 - 0.1 * k)));
        }
        Shines_(x, y - 4, 4.2 * out_, FlyTone, 0.9 * blink * out_, 7);
        if (fishChance.Below(5) == 0) Temple.Dust.Add(new Dust.Speck { X = x, Y = y, H = h, VH = -9, Lasts = 0.8, Colour = FlyTone, Size = 1, Shines = true });
    }

    // Rings that close on whoever rings it: three, one a second, each a little brighter.
    void AddHomeBell(GameSession session, double clock)
    {
        double rings = session.Trinkets.RingsFor;
        if (rings < 0) return;
        for (int n = 0; n < 3; n++)
        {
            double t = rings - 0.85 * n;
            if (t is < 0 or > 1.1) continue;
            double reach = 46 * (1 - t / 1.1), much = (0.4 + 0.2 * n) * Math.Min(1, t / 0.2);
            for (int k = 0; k < 48; k++)
            {
                (double sin, double cos) = Math.SinCos(k * Math.Tau / 48 + n + clock * 0.4);
                Temple.Lights.Add(new TempleView.Point(Math.Round(PlayerX + cos * reach), Math.Round(PlayerY + 8 + sin * reach * 0.62), HomeTone, k % 2 == 0 ? much : 0.5 * much));
            }
        }
        Shines_(PlayerX, PlayerY + 4, 2 + 2 * rings / Trinkets.RingsUntil, HomeTone, 0.35 + 0.5 * rings / Trinkets.RingsUntil);
        if (fishChance.Below(3) == 0) Sparkle(PlayerX, PlayerY + 8, 12, 24, HomeTones, 0.8);
    }

    // It sits on their head, looks where they look, hops a little as they walk, and opens its beak when it sings: its notes go the way the ore lies, and for a moment the rock there glints.
    void AddCanary(Player player, double clock)
    {
        for (int k = songs.Count - 1; k >= 0; k--)
        {
            (double fx, double fy, double tx, double ty, double at, int look) = songs[k];
            double t = clock - at;
            if (t < 0) continue;
            if (fx == 0 && fy == 0)
            {
                (fx, fy) = (PlayerX, PlayerY - 22);
                songs[k] = (fx, fy, tx, ty, at, look);
            }
            if (t > 1.5)
            {
                songs.RemoveAt(k);
                continue;
            }
            double dx = tx - fx, dy = ty - fy, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), goes = Math.Min(far, 44 * t), much = Math.Clamp(1.5 - t, 0, 0.6) / 0.6;
            Temple.InAir.Add(new TempleView.Laid(art.SongNotes[look].Colour, fx + dx / far * goes + 3 * Math.Sin(t * 8 + k), fy + dy / far * goes - 6 * t, much));
            if (t > 0.35 && look == 0) Star(tx, ty - Look.TopRise, 1 + (int)Math.Round(2 * Math.Sin(Math.PI * (t - 0.35) / 1.15)), OreHint, 0.8 * much);
        }
        if (!player.Alive || !player.Bag.Has(Trick.Sings) || player.IsRavens || Hidden(player)) return;
        bool sings = clock - sangAt is >= 0 and < 0.7 && (int)(clock * 12) % 3 != 0;
        // The figure as it was laid down this frame says where that is, to the pixel: the bird sits on the head there is, and not on where a head would be (the owner, 30 December 2026: "Canary sit better on players head animation - doesn't follow nicely when walking").
        for (int k = Movers.Count - 1; k >= 0; k--)
        {
            Mover me = Movers[k];
            if (me.Order != WorldRenderer.PlayerOrder || me.Id != 0) continue;
            (int headX, int headY) = art.HeadOf(me.Picture);
            // (With nothing to sing of it looks about, now this way and now that.)
            int looks = sings || player.Striding ? 0 : (int)(clock / 0.9) % 11;
            (int aside, int shown) = player.Heading switch
            {
                Heading.East => (-1, sings ? 1 : looks == 7 ? 2 : 0), Heading.West => (1, sings ? 6 : looks == 7 ? 2 : 5), Heading.North => (0, looks == 4 ? 0 : looks == 8 ? 5 : 4), _ => (0, sings ? 3 : looks == 4 ? 0 : looks == 8 ? 5 : 2),
            };
            Picture bird = art.Canaries[shown];
            double hop = sings ? Math.Round(Math.Abs(Math.Sin(clock * 14)) * 1.6) : 0;
            Movers.Add(new Mover { Picture = bird.Colour, OriginX = bird.OriginX, OriginY = bird.OriginY, X = me.X + headX - me.OriginX + aside, Y = me.Y, H = me.H + me.OriginY - headY - 5 + hop, Depth = (me.Depth != 0 ? me.Depth : me.Y) + 0.15, Order = WorldRenderer.PlayerOrder, Id = 40 });
            break;
        }
    }

    // Whether there is nothing to be seen of them just now, or no head to sit on.
    static bool Hidden(Player player) => player.SwallowedBy != 0;
}
