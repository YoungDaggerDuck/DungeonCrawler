// The player at the tavern as a frame shows them (decision 0145; Scene.Tavern.cs is the hub): on a bench with a mug before them, lifting it, asleep in their bed; what they could use from where they are, with a line of light round it and the key over it; and what is seen for a moment as
// something is set down, paid, drunk up. Nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] CoinLights = [new(255, 240, 170), new(246, 198, 72), new(217, 154, 52)], FoamLights = [new(255, 250, 240), new(240, 226, 200)];

    TavernUse tavernChosen;
    double tavernChosenSince;

    // Coins on their way from hand to hand: since when, how many, from where and to where in the world.
    double coinsSince = -99;
    int coinsPass;
    (double X, double Y) coinsFrom, coinsTo;

    void AttachTavern(GameSession session) => session.Tavern.Told += (moment, x, y, number) =>
    {
        double now = session.Clock;
        switch (moment)
        {
            case TavernMoment.Pays or TavernMoment.Paid:
                (double, double) you = (PlayerX, PlayerY - 14), them = session.Tavern is { State: { You.With: not Folk.None } st } ? (st.X * 16 + folkAt[(int)st.You.With].X, st.Y * 16 + folkAt[(int)st.You.With].Y - 14) : (x, y - 20);
                (coinsSince, coinsPass) = (now, Math.Clamp(number, 1, 9));
                (coinsFrom, coinsTo) = moment == TavernMoment.Pays ? (you, them) : (them, you);
                break;
            case TavernMoment.Served: for (int k = 0; k < 7; k++) Sparkle(x, y - 4, 6, 4, FoamLights, 0.6); break;
            case TavernMoment.Takes: for (int k = 0; k < 4; k++) Sparkle(x, y - 16, 6, 6, HeartReds, 0.8); break;
            case TavernMoment.Empties: for (int k = 0; k < 12; k++) Sparkle(x, y - 14, 10, 12, HeartReds, 1.1); break;
            case TavernMoment.Pats: for (int k = 0; k < 9; k++) Sparkle(x, y - 26, 16, 8, k % 2 == 0 ? HeartReds : CoinLights, 1.2); break;
            case TavernMoment.Morning: for (int k = 0; k < 10; k++) Sparkle(x, y - 14, 14, 14, CoinLights, 1.4); break;
        }
    };

    // The player where they sit or lie, once they are there. It says whether that is what is seen; on their way to it they walk.
    bool AddSeated(GameSession session, FigureLook look, TavernState st)
    {
        if (!session.Tavern.Settled(st)) return false;
        TavernVisit you = st.You;
        TavernSpot spot = AmberhollowPlan.Spots[you.Seat];
        double left = st.X * 16, top = st.Y * 16, clock = session.Clock;
        if (spot.Kind == TavernSpotKind.Bed)
        {
            Picture head = art.Asleep;
            Movers.Add(new Mover { Picture = head.Colour, OriginX = head.OriginX, OriginY = head.OriginY, X = left + spot.X, Y = top + spot.Y, Depth = top + spot.Line, Order = WorldRenderer.PlayerOrder });
            return true;
        }
        Heading heading = spot.Way switch { SpotWay.North => Heading.North, SpotWay.East => Heading.East, SpotWay.West => Heading.West, _ => Heading.South };
        bool lifts = you.TakesFor >= 0;
        FigurePose pose = lifts ? you.TakesFor < 0.95 ? FigurePose.SitDrink : FigurePose.SitHold : clock % EyesShutEvery < EyesShutFor ? FigurePose.SitShut : FigurePose.Sit;
        Picture sits = art.Figure(look, heading, pose);
        Movers.Add(new Mover { Picture = sits.Colour, OriginX = sits.OriginX, OriginY = sits.OriginY, X = left + spot.X, Y = top + spot.Y + 3, Depth = top + spot.Line, Order = WorldRenderer.PlayerOrder });
        if (you.Before != TavernServed.None && spot.Tabled && !(lifts && you.Before is TavernServed.Mug or TavernServed.HalfMug or TavernServed.Tea))
        {
            Picture before = art.Tavern.Tabled[(int)you.Before - 1];
            Movers.Add(new Mover { Picture = before.Colour, Glow = before.Glow, OriginX = before.OriginX, OriginY = before.OriginY, X = left + spot.MugX, Y = top + spot.MugY, Depth = top + spot.MugLine, Order = 1, Id = 199 });
        }
        return true;
    }

    // What E would use: a line of light round it that breathes, and the key over it; and coins from hand to hand.
    void AddTavernUse(GameSession session, TavernState st)
    {
        double t = placeNow;
        TavernUse use = session.Tavern.Chosen;
        if (use.Thing != tavernChosen.Thing || use.Index != tavernChosen.Index) (tavernChosen, tavernChosenSince) = (use, t);
        if (use.Thing != TavernThing.None && session.Giving.Now == null && !session.Tavern.Talking)
        {
            double shown = Math.Clamp((t - tavernChosenSince) / 0.14, 0, 1);
            (double keyX, double keyY) = TavernShape(st, use, shown * (0.72 + 0.22 * Math.Sin(t * 5)));
            Picture key = art.Grove.KeyCap[0];
            // Over what they or somebody beside them is saying, if anybody is; keyX and keyY are the world's, what is said the hollow's.
            double kx = Math.Round(keyX) - key.OriginX, ky = placeTop + AboveWords(kx - placeLeft, Math.Round(keyY) - key.OriginY - placeTop, key.Colour.Width, key.Colour.Height);
            Marks.Add(new Mark { Picture = key.Colour, X = kx, Y = ky + Math.Round(Math.Sin(t * 3.4)), Strength = shown });
        }
        for (int k = 0; k < coinsPass; k++)
        {
            double v = (t - coinsSince - 0.05 * k) / 0.42;
            if (v is <= 0 or >= 1) continue;
            double x = coinsFrom.X + (coinsTo.X - coinsFrom.X) * v + 2.4 * (k % 3 - 1), y = coinsFrom.Y + (coinsTo.Y - coinsFrom.Y) * v - 15 * Math.Sin(Math.PI * v);
            for (int j = 0; j < 4; j++) Temple.Lights.Add(new TempleView.Point(Math.Round(x) + j % 2, Math.Round(y) + j / 2, CoinLights[(j + (int)(t * 14) + k) % 3], 1, 1, true));
        }
    }

    // Lays the line of light round something, so strong, and says where the key goes: over its top.
    (double X, double Y) TavernShape(TavernState st, in TavernUse use, double strength)
    {
        GroveArt lines = art.Grove;
        double x = use.X - placeLeft, y = use.Y - placeTop;
        switch (use.Thing)
        {
            case TavernThing.Person:
                (PixelCanvas? seen, int ox, int oy, double px, double py, double line) = folkSeen[use.Index];
                return seen == null ? (use.X, use.Y - 36) : Round(seen, ox, oy, px, py, line);
            case TavernThing.Cup:
                TavernSpot at = AmberhollowPlan.Spots[st.You.Seat];
                Picture before = TavernOf.Tabled[(int)st.You.Before - 1];
                (double X, double Y) over = Round(before.Colour, before.OriginX, before.OriginY, at.MugX, at.MugY, at.MugLine);
                // Over it would be over the face of whoever looks out of the picture: then the key goes under it.
                return at.Way == SpotWay.South ? (over.X, placeTop + at.MugY + 17) : over;
            case TavernThing.Mole:
                Reel mole = TavernOf.Mole;
                return Round(mole.Frames[(int)(placeNow / 3.6 * mole.Count) % mole.Count], mole.OriginX, mole.OriginY, TavernPlaces.Mole.X, TavernPlaces.Mole.Y, TavernPlaces.Mole.Y);
            case TavernThing.Seat or TavernThing.Dare:
                // The seat itself: a ring of light on it, as broad as whoever sits there.
                TavernSpot seat = AmberhollowPlan.Spots[use.Index];
                Picture ring = art.SeatRing;
                Put(lines.Blank, ring.Colour, ring.OriginX, ring.OriginY, seat.X, seat.Y - seat.Seat + 2, seat.Line + 12, 1 - strength);
                return (use.X, use.Y - seat.Seat - 12);
            case TavernThing.Bed:
                // The one of all the beds that is theirs.
                int bed = 0;
                for (int k = 1; k < TavernOf.Beds.Length; k++)
                    if (Math.Abs(TavernDrawings.BedsAt[k].X - x) + Math.Abs(TavernDrawings.BedsAt[k].Y - y) < Math.Abs(TavernDrawings.BedsAt[bed].X - x) + Math.Abs(TavernDrawings.BedsAt[bed].Y - y)) bed = k;
                Reel sheets = TavernOf.Beds[bed];
                return Round(sheets.Frames[0], sheets.OriginX, sheets.OriginY, TavernDrawings.BedsAt[bed].X, TavernDrawings.BedsAt[bed].Y, TavernDrawings.BedsAt[bed].Y);
            default: return (use.X, use.Y - use.High + 4);
        }

        (double, double) Round(PixelCanvas picture, int originX, int originY, double fx, double fy, double line, double much = 1)
        {
            Put(lines.Blank, lines.Rim(picture), originX + 1, originY + 1, fx, fy, line + 0.15, 1 - strength * much);
            return (placeLeft + fx - originX + picture.Width / 2.0, placeTop + fy - originY - 2);
        }
    }

    // How each of them was drawn last: the picture, its place on them, and where they are.
    readonly (PixelCanvas? Picture, int OriginX, int OriginY, double X, double Y, double Line)[] folkSeen = new (PixelCanvas?, int, int, double, double, double)[Enum.GetValues<Folk>().Length];
}
