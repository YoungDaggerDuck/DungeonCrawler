// What is seen as somebody does something in the Blushgrove (Scene.Grove.cs is the hub): a line of light round what E would use and the key over it; what the old man thinks of, in a bubble over his head; crumbs, tea leaves and a cup that go from hand to hand; a koi that leaps; sparks where
// something was lit. And, wherever one is, what is given to them (decision 0138): it comes to over their head and hangs there in light while they hold up both arms to it; and petals that whirl up round whoever has just put on the last of a set, and spring up in their steps from then on.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] Embers = [new(255, 206, 120), new(255, 236, 178), new(255, 160, 76)], WaterLight = [new(232, 250, 246), new(206, 236, 236)], HeartReds = [new(232, 72, 92), new(255, 138, 142)], LeafGreens = [new(124, 176, 72), new(200, 228, 116)], Golds = [new(255, 224, 140), new(255, 246, 210)];

    // What the old man thinks of and since when; when crumbs were thrown, and which have fallen in; when a koi leapt; when leaves, or a cup, went from one to the other, and from where to where; when a set was made whole; and what E would use, and since when.
    GroveThought thought;
    double thinksSince = -99, crumbsSince = -99, leapsSince = -99, passesSince = -99, wholeSince = -99, chosenSince, giftAt;
    int crumbsIn, passes;
    (double X, double Y) passesFrom, passesTo, crumbsFrom;
    bool passesToHand;
    GroveUse chosenLast;
    double stepsAt;

    // What was last used, and when: the key stays away from it for a moment, so as not to be in the way of what comes of it.
    GroveUse usedLast;
    double usedSince = -99;
    const double KeyWaits = 2.4;

    void AttachGrove(GameSession session)
    {
        session.Blushgrove.Told += (moment, number, x, y) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            if (moment is not (GroveMoment.WindRings or GroveMoment.KoiLeaps or GroveMoment.Pours or GroveMoment.CupReady or GroveMoment.Mends or GroveMoment.ManGoes) && chosenLast.Spot != GroveSpot.None) (usedLast, usedSince) = (chosenLast, now);
            switch (moment)
            {
                case GroveMoment.Thinks: (thought, thinksSince) = ((GroveThought)number, now); break;
                case GroveMoment.TakesLeaves: Pass(now, 7, (PlayerX, PlayerY - 12), (x, y - 14), false); break;
                case GroveMoment.Picks:
                    Pass(now, 6, (x, y - 14), (PlayerX, PlayerY - 11), true);
                    dust.Burst(x, y - 6, 7, 26, 50, 0.6, LeafGreens);
                    break;
                case GroveMoment.Drinks: for (int k = 0; k < 14; k++) Sparkle(x, y - 6, 9, 14, HeartReds, 0.9); break;
                case GroveMoment.Crumbs: (crumbsSince, crumbsIn, crumbsFrom) = (now, 0, (PlayerX, PlayerY - 14)); break;
                case GroveMoment.KoiLeaps:
                    leapsSince = now;
                    dust.Burst(x + 12, y, 16, 50, 90, 0.6, WaterLight, 1);
                    break;
                case GroveMoment.LightsSet: for (int k = 0; k < 6; k++) Sparkle(x, y, 14, 4, Embers, 0.8); break;
                case GroveMoment.StepsIn or GroveMoment.StepsOut: dust.Burst(x, y, 14, 46, 60, 0.5, WaterLight, 1); break;
                case GroveMoment.Mends: for (int k = 0; k < 6; k++) Sparkle(x, y, 8, 8, HeartReds, 0.9); break;
                case GroveMoment.Rings or GroveMoment.WindRings:
                    (grove.Rung[number], grove.RungHow[number]) = (now, moment == GroveMoment.Rings ? 1 : 0.42);
                    if (moment == GroveMoment.Rings) for (int k = 0; k < 6; k++) Sparkle(x, y - 24, 8, 8, PetalLights, 0.8);
                    break;
                case GroveMoment.ChestComes: for (int k = 0; k < 36; k++) Sparkle(x, y, 24, 6, k % 2 == 0 ? PetalLights : Golds, 1.3); break;
                case GroveMoment.ChestOpens: for (int k = 0; k < 26; k++) Sparkle(x, y - 8, 10, 6, Golds, 1.1); break;
                case GroveMoment.FlameTaken or GroveMoment.FlameOut: Lit(x, y); break;
                case GroveMoment.LanternLit: Lit(x, y - 22); break;
                case GroveMoment.CordLit: Lit(x, y - 44); break;
                case GroveMoment.PapersLit: Lit(x, y - 40); break;
                case GroveMoment.AltarLit:
                    Lit(x, y - 22);
                    for (int k = 0; k < 26; k++) Sparkle(x, y - 16, 22, 10, Embers, 1.4);
                    break;
                case GroveMoment.FoxGives: for (int k = 0; k < 24; k++) Sparkle(x, y - 6, 12, 12, FoxSparks, 1.1); break;
                case GroveMoment.TreeWakes:
                    Shaking(1, 0.8);
                    for (int k = 0; k < 90; k++) Sparkle(x, y - 6, 74, 10, PetalLights, 2.4);
                    break;
            }
        };
        session.Giving.Took += (item, set) =>
        {
            if (set is { Petals: true }) wholeSince = session.Clock;
            if (Items.Of(item).Hearts > 0) for (int k = 0; k < 30; k++) Sparkle(PlayerX, PlayerY - 8, 10, 16, HeartReds, 1.2);
        };

        void Lit(double x, double y)
        {
            for (int k = 0; k < 9; k++) Sparkle(x, y, 5, 5, Embers, 0.7);
        }

        void Pass(double now, int many, (double, double) from, (double, double) to, bool toHand) => (passesSince, passes, passesFrom, passesTo, passesToHand) = (now, many, from, to, toHand);
    }

    void AddUse(GameSession session, GroveState st)
    {
        GroveArt own = GroveOf;
        double t = groveNow;

        // What E would use: a line of light round it, that breathes, and the key over it.
        GroveUse use = session.Blushgrove.Chosen;
        if (use.Spot != chosenLast.Spot || use.Index != chosenLast.Index) (chosenLast, chosenSince) = (use, t);
        if (use.Spot == usedLast.Spot && use.Index == usedLast.Index && t - usedSince is >= 0 and < KeyWaits) chosenSince = t;
        else if (use.Spot != GroveSpot.None && session.Giving.Now == null)
        {
            double shown = Math.Clamp((t - chosenSince) / 0.14, 0, 1);
            (double keyX, double keyY) = Shape(session, st, use, shown * (0.72 + 0.22 * Math.Sin(t * 5)));
            Picture key = own.KeyCap[0];
            Marks.Add(new Mark { Picture = key.Colour, X = Math.Round(keyX) - key.OriginX, Y = Math.Round(keyY + Math.Sin(t * 3.4)) - key.OriginY, Strength = shown });
        }

        // What the old man thinks of.
        double thinks = t - thinksSince;
        if (thinks is >= 0 and < 3.4)
        {
            Picture bubble = own.Bubbles[(int)thought];
            Marks.Add(new Mark { Picture = bubble.Colour, X = Math.Round(groveLeft + manShown.X) - bubble.OriginX, Y = Math.Round(groveTop + manShown.Y - 32 + Math.Sin(t * 2.4)) - bubble.OriginY, Strength = Math.Clamp(Math.Min(thinks / 0.12, (3.4 - thinks) / 0.25), 0, 1) });
        }

        // Leaves that go from hand to hand.
        for (int k = 0; k < passes; k++)
        {
            double v = (t - passesSince - 0.035 * k) / 0.45;
            if (v is <= 0 or >= 1) continue;
            (double toX, double toY) = passesToHand ? (PlayerX, PlayerY - 11) : passesTo;
            Picture leaf = own.Leaves[k % 2];
            Marks.Add(new Mark { Picture = leaf.Colour, X = Math.Round(passesFrom.X + (toX - passesFrom.X) * v + 2 * k - passes), Y = Math.Round(passesFrom.Y + (toY - passesFrom.Y) * v - 13 * Math.Sin(Math.PI * v)), Strength = 0.95 });
        }

        // Crumbs, thrown and then afloat until they are eaten.
        double thrown = t - crumbsSince;
        if (thrown is >= 0 and < 7)
            for (int k = 0; k < 12; k++)
            {
                double x = BlushgrovePlan.Feeding.X + 26 * (Own(k, 1, 91) - 0.5), y = BlushgrovePlan.Feeding.Y + 18 * (Own(k, 2, 91) - 0.5), takes = 0.42 + 0.25 * Own(k, 3, 91), v = (thrown - 0.05) / takes;
                if (v is > 0 and < 1)
                {
                    double ax = crumbsFrom.X - 4 + (groveLeft + x - crumbsFrom.X + 4) * v, ay = crumbsFrom.Y + (groveTop + y - crumbsFrom.Y) * v - 13 * Math.Sin(Math.PI * v);
                    Temple.Lights.Add(new TempleView.Point(ax, ay, new Rgba(243, 217, 162), 1, 1, true));
                }
                else if (v >= 1)
                {
                    if ((crumbsIn & 1 << k) == 0)
                    {
                        crumbsIn |= 1 << k;
                        Ripple(x, y, 0.5, 2.5);
                    }
                    if (thrown < 1.8 + 3.6 * Own(k, 4, 91)) Temple.OnFloor.Add(new TempleView.Point(groveLeft + x, groveTop + y, new Rgba(243, 217, 162)));
                }
            }
        double leaps = (t - leapsSince) / 0.84;
        if (leaps is >= 0 and < 1)
        {
            Put(own.Leaps[Math.Min(2, (int)(leaps * 3))], BlushgrovePlan.Feeding.X + 12 - 13 * leaps, BlushgrovePlan.Feeding.Y - 19 * Math.Sin(Math.PI * leaps), BlushgrovePlan.Feeding.Y + 30);
            if (leaps + grovePassed / 0.84 >= 1) Ripple(BlushgrovePlan.Feeding.X - 1, BlushgrovePlan.Feeding.Y, 1.5, 4);
        }
    }

    // Lays the line of light round something, so strong, and says where the key goes: over its top.
    (double X, double Y) Shape(GameSession session, GroveState st, in GroveUse use, double strength)
    {
        GroveArt own = GroveOf;
        double x = use.X - groveLeft, y = use.Y - groveTop;
        switch (use.Spot)
        {
            case GroveSpot.Man:
                (Reel reel, int frame, double mx, double my, double line) = manShown;
                return Round(reel.Frames[frame], reel.OriginX, reel.OriginY, mx, my, line);
            case GroveSpot.Cup: return Round(own.Cup.Colour, own.Cup.OriginX, own.Cup.OriginY, BlushgrovePlan.Cup.X, BlushgrovePlan.Cup.Y, GrovePlaces.House.Y + 72.4);
            case GroveSpot.Bell:
                double a = use.Index * 1.2566 - 1.5708, bx = GrovePlaces.Bells.X + 58 * Math.Cos(a) - 4, by = GrovePlaces.Bells.Y + 2 + 33 * Math.Sin(a);
                bool still = groveNow - grove.Rung[use.Index] > 1.2;
                (double kx, double ky) = Round(own.Bells[use.Index].Frames[0], own.Bells[use.Index].OriginX, own.Bells[use.Index].OriginY, bx, by, by, still ? 1 : 0);
                return (kx + 4, ky);
            case GroveSpot.Chest: return Round(own.Chest[0].Colour, own.Chest[0].OriginX, own.Chest[0].OriginY, GrovePlaces.Bells.X, GrovePlaces.Bells.Y + 7, GrovePlaces.Bells.Y + 6);
            case GroveSpot.Hearth: return Round(own.Hearth.Frames[0], own.Hearth.OriginX, own.Hearth.OriginY, GrovePlaces.House.X + 176, GrovePlaces.House.Y + 138, GrovePlaces.House.Y + 138);
            case GroveSpot.Cushion: return Round(own.Seat.Colour, own.Seat.OriginX, own.Seat.OriginY, BlushgrovePlan.Cushion.X, BlushgrovePlan.Cushion.Y + 3, BlushgrovePlan.Cushion.Y - 6);
            case GroveSpot.Tree:
                (int tx, int ty) = GrovePlaces.Tree;
                Put(own.Blank, own.OldRim.Glow ?? own.OldRim.Colour, own.OldRim.OriginX, own.OldRim.OriginY, tx, ty, ty + 0.5, 1 - strength);
                return (groveLeft + tx + 4, groveTop + ty - 46);
            case GroveSpot.Papers:
                // The three that hang on that side.
                double topY = double.MaxValue, midX = 0;
                int many = 0;
                foreach ((int hx, int hy, int long_, int kind) in GrovePlaces.Hung)
                {
                    if (hx < GrovePlaces.Tree.X != (use.Index == 0)) continue;
                    (_, double top) = Round(own.Papers[kind].Colour, own.Papers[kind].OriginX, own.Papers[kind].OriginY, hx, hy + long_, GrovePlaces.Tree.Y + 1.2);
                    (topY, midX, many) = (Math.Min(topY, top), midX + hx, many + 1);
                }
                return (groveLeft + midX / Math.Max(1, many), topY);
            case GroveSpot.Spring: return (use.X, use.Y - 8);
            default:
                // A tile's own picture: a lantern, a pole, the altar, a tile of tea, the crock.
                int wx = Num.FloorToInt(use.X / World.TS), wy = Num.FloorToInt(use.Y / World.TS);
                ushort kind_ = session.World.GetTile(TileLayer.Object, wx, wy);
                if (kind_ == Tiles.None) return (use.X, use.Y - use.High);
                Picture of = art.Object(kind_, ObjectArt.ShapeAt(session.World, kind_, wx, wy));
                return Round(of.Colour, of.OriginX, of.OriginY, (wx + 0.5) * World.TS - groveLeft, (wy + 1) * World.TS - groveTop, (wy + 1) * World.TS - groveTop - of.Back);
        }

        (double, double) Round(PixelCanvas picture, int originX, int originY, double fx, double fy, double line, double much = 1)
        {
            Put(own.Blank, own.Rim(picture), originX + 1, originY + 1, fx, fy, line + 0.15, 1 - strength * much);
            int top = 0;
            while (top < picture.Height - 1 && Empty(picture, top)) top++;
            return (groveLeft + fx - originX + picture.Width / 2.0, groveTop + fy - originY + top - 3);
        }

        static bool Empty(PixelCanvas picture, int row)
        {
            for (int i = 0; i < picture.Width; i++)
                if (picture.GetPacked(i, row) != 0) return false;
            return true;
        }
    }

    // ---- what is given, wherever one is ----

    void AddGiven(GameSession session, double clock)
    {
        Player player = session.Player;
        if (session.Giving.Now is { } given && player.Alive)
        {
            GroveArt own = GroveOf;
            double v = given.For, k = Smooth(v / 0.5), toX = PlayerX, toY = PlayerY + player.Body.HalfH - 29;
            double x = given.FromX + (toX - given.FromX) * k, y = given.FromY + (toY - given.FromY) * k - 13 * Math.Sin(Math.PI * k), down = Math.Clamp((v - Giving.Lasts + 0.25) / 0.25, 0, 1);
            y += 14 * down + (v > 0.5 && down <= 0 ? Math.Round(0.9 * Math.Sin(v * 5)) : 0);
            double light = Math.Clamp((v - 0.35) / 0.2, 0, 1) * (1 - down);
            if (light > 0)
            {
                PixelCanvas behind = own.Radiance[(int)(clock * 10) % GroveArt.Turns];
                Marks.Add(new Mark { Picture = behind, X = Math.Round(toX) - behind.Width / 2, Y = Math.Round(toY - 8) - behind.Height / 2, Strength = 0.62 * light });
            }
            PixelCanvas item = art.Item(given.Item);
            Marks.Add(new Mark { Picture = item, X = Math.Round(x) - item.Width / 2, Y = Math.Round(y) - item.Height, Strength = Math.Min(1, v / 0.12) * (1 - 0.8 * down) });
            Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = 3.4, Colour = LampLight, Strength = 0.5 * light });
            giftAt = clock;
        }

        // Petals that rise in two strands round whoever has just made a set whole.
        double whirls = clock - wholeSince;
        if (whirls is > 0 and < 1.7)
        {
            GroveArt own = GroveOf;
            for (int k = 0; k < 44; k++)
            {
                double q = whirls - 0.014 * k;
                if (q is <= 0 or >= 1) continue;
                double a = Math.PI * (k % 2) + 2 * Math.PI * (0.050 * k + 1.15 * q), r = 10 + 7 * Math.Sin(Math.PI * q) + 4 * (Own(k, 3, 72) - 0.5), foot = PlayerY + player.Body.HalfH + 5 * Math.Sin(a);
                PixelCanvas flake = own.Flakes[1 + k % 3, k % 4];
                Movers.Add(new Mover { Picture = flake, Glow = flake, Dims = 0.35, X = PlayerX + r * Math.Cos(a), Y = foot, H = 34 * q - 5 * (Own(k, 4, 72) - 0.5), Depth = foot + 0.3, Order = 5, Id = 900 + k });
            }
        }

        // And petals in the steps of whoever wears it: one or two spring up at each few pixels of the way, and drift off.
        if (player.Alive && player.Walking && player.Bag.WornSet is { Petals: true } && clock > stepsAt)
        {
            stepsAt = clock + 0.085;
            Temple.Dust.Add(new Dust.Speck
            {
                X = PlayerX + poolChance.Between(-4.5, 4.5), Y = PlayerY + player.Body.HalfH - 1, H = 1, VX = poolChance.Between(-6.0, 6.0) - player.Body.VX * 0.10, VY = poolChance.Between(-3.0, 3.0), VH = poolChance.Between(10.0, 19.0), Weight = 13, Lasts = poolChance.Between(1.0, 1.7),
                Colour = PetalCover.Tones[1 + poolChance.Below(4)], Size = poolChance.Below(3) == 0 ? 2 : 1,
            });
        }
        else if (stepsAt > clock + 1) stepsAt = clock;
    }
}
