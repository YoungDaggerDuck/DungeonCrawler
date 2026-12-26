// Amberhollow and the tavern of the Sleepy Mole as a frame shows them (decision 0140; Scene.cs is the hub): all there that moves, or shines, or changes by the hour. What only stands there is in its tiles. The hour, who is there and what each of them does come from the
// session (Game.Sim's Tavern). Nothing here decides anything. Drawn after tools/mockups/tavern.py.
//
//   Scene.Tavern.cs        the house, its fires, its beds and its mole; the yard with the maple, the strings of lights, the donkey and the hens
//   Scene.Tavern.Stalls.cs the stalls, and what lies on them
//   Scene.Tavern.Air.cs    smoke and steam, the day that falls in, leaves in the air
//   Scene.Tavern.Folk.cs   the people
//   Scene.Dare.cs          the fight with the Stranger, and what the house does meanwhile (Scene.Dare.House.cs)
//   Scene.Tavern.Use.cs    the key over what can be used, and what is seen as something is done
//
// Every place here is in art pixels from the hollow's north-west corner, as TavernPlaces.g.cs has them. What it is drawn with (Put, Hang, Lamp, Glow) is Scene.Grove.cs's.

using System.Runtime.InteropServices;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba JarLight = new(255, 190, 112);

    // What of the hollow goes on only to the eye.
    sealed class TavernShow
    {
        public PetalCover? Leaves;
        public World? Of;
        public readonly Hen[] Hens = [.. TavernPlaces.Hens.Select(static (at, k) => new Hen { X = at.X, Y = at.Y, ToX = at.X, ToY = at.Y, Kind = k % 3 })];
        public readonly Laid[] Tables = new Laid[TavernPlaces.Stalls.Length];
        public bool New = true;
    }

    // A hen goes about the yard and pecks: from where to where, since when, and what it does now.
    struct Hen
    {
        public double X, Y, ToX, ToY, Until;
        public int Kind;
        public bool West, Pecks;
    }

    TavernShow tavern = new();
    double tavernClock = double.NaN;
    readonly Mulberry32 henChance = new(0x4E25);
    TavernArt TavernOf => art.Tavern;

    // What burns there does so at this hour: the great fire low by day, the candles hardly.
    Func<ushort, double>? tavernHour;
    double TavernHour(ushort kind) => kind switch
    {
        Tiles.TavernHearth => (0.42 + 0.58 * Temple.AmberDusk) * (1 - 0.42 * dareDark) * (1 - 0.35 * dareGloom),
        Tiles.TavernStove => (0.45 + 0.55 * Temple.AmberDusk) * (1 - 0.3 * dareDark),
        Tiles.TavernFire => 0.40 + 0.60 * Temple.AmberDusk,
        // They burn blue, and low, while the Stranger is up, whatever the hour (decision 0149).
        Tiles.TavernCandle => Math.Max(0.55 * Glass(0.30, Temple.AmberDusk), 0.5 * Math.Min(1, cold / 90)) * (1 - 0.72 * dareDark),
        Tiles.TavernBright => Math.Max(0.72 * Glass(0.22, Temple.AmberDusk), 0.6 * Math.Min(1, cold / 90)) * (1 - 0.72 * dareDark),
        Tiles.TavernLampLit => 0.92,
        _ => 1,
    };

    void AddTavern(GameSession session, double between)
    {
        if (session.Tavern.State is not { } st || !session.Tavern.Near) return;
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        placePassed = double.IsNaN(tavernClock) ? 0 : Math.Clamp(clock - tavernClock, 0, 0.1);
        (tavernClock, placeNow) = (clock, clock);
        (placeLeft, placeTop) = (st.X * World.TS, st.Y * World.TS);
        (placeX, placeY, placeDusk) = (PlayerX - placeLeft, PlayerY - placeTop, Calendar.Dusk(session.Tavern.Hour));
        if (tavern.Of != session.World) tavern = new TavernShow { Of = session.World };
        TempleView view = Temple;
        (view.Leaves, view.AmberDusk, view.AmberHour) = (tavern.Leaves ??= new PetalCover(session.World, Strewn.Leaves), placeDusk, tavernHour ??= TavernHour);
        AddInn(session);
        AddEarned(session);
        AddYard(session);
        AddMaple();
        AddFolk(session);
        AddDare(session, between);
        AddTavernUse(session, st);
        wordsAt.Clear();
        AddTavernAir(session);
        tavern.New = false;
    }

    // ---- the house ----

    void AddInn(GameSession session)
    {
        TavernArt own = TavernOf;
        (int hx, int hy) = TavernPlaces.House;
        double glass = Glass(0.30);
        int eighth = (int)(placeNow * 8);
        for (int k = 0; k < own.Windows.Length && glass > 0; k++) Put(own.Blank, own.Windows[k].Colour, own.Windows[k].OriginX, own.Windows[k].OriginY, TavernDrawings.WindowsAt[k].X, TavernDrawings.WindowsAt[k].Y, TavernDrawings.WindowsAt[k].Y + 0.05, 1 - (0.55 + 0.45 * glass), k);
        for (int k = 0; k < own.Sunny.Length && placeDusk < 0.7; k++) Put(own.Blank, own.Sunny[k].Colour, own.Sunny[k].OriginX, own.Sunny[k].OriginY, TavernDrawings.SunnyAt[k].X, TavernDrawings.SunnyAt[k].Y, TavernDrawings.SunnyAt[k].Y + 0.1, Math.Min(1, placeDusk * 1.4), k);

        void Burns(Reel reel, (int X, int Y) at, int salt = 0) => Put(reel, (eighth + salt) % reel.Count, at.X, at.Y, at.Y);
        Burns(own.Hearth, TavernPlaces.Hearth);
        Glow(TavernPlaces.Hearth.X, TavernPlaces.Hearth.Y - 16, 34, 0.26 + 0.30 * placeDusk, FireLight);
        Burns(own.Stove, TavernPlaces.Stove, 3);
        Burns(own.Oven, TavernPlaces.Oven, 5);
        Burns(own.Kettle, TavernPlaces.Kettle, 1);
        Put(own.Brew, (int)(placeNow * 6) % own.Brew.Count, TavernPlaces.Vat.X, TavernPlaces.Vat.Y, TavernPlaces.Vat.Y + 0.1);
        Glow(TavernPlaces.Vat.X - 10, TavernPlaces.Vat.Y - 48, 16, 0.42, JarLight);
        Lamp(TavernPlaces.Vat.X - 8, TavernPlaces.Vat.Y - 22, 3.8, 0.55, JarLight);
        Burns(own.Boiler, TavernPlaces.Boiler, 4);
        Burns(own.IronStove, TavernPlaces.SnugStove, 2);
        Burns(own.LowStove, TavernPlaces.LongStove, 6);
        // A candle on the edge of each tub.
        for (int k = 0; k < TavernPlaces.Tubs.Length; k++)
        {
            (int tx, int ty) = TavernPlaces.Tubs[k];
            Put(own.Tub, (int)(placeNow * 6 + 5 * k) % own.Tub.Count, tx, ty, ty);
            Glow(tx + 14, ty - 51, 13, 0.40, JarLight);
            Lamp(tx + 8, ty - 26, 4.0, 0.58, JarLight);
        }
        Put(own.Lute, TavernPlaces.Lute.X, TavernPlaces.Lute.Y, TavernPlaces.Lute.Y);
        for (int k = 0; k < own.Beds.Length; k++) Put(own.Beds[k], 0, TavernDrawings.BedsAt[k].X, TavernDrawings.BedsAt[k].Y, TavernDrawings.BedsAt[k].Y);

        // The mole breathes: in, and out, three and a half seconds to a breath.
        double breath = placeNow / 3.6;
        Put(own.Mole, (int)(breath * own.Mole.Count) % own.Mole.Count, TavernPlaces.Mole.X, TavernPlaces.Mole.Y, TavernPlaces.Mole.Y);

        // What falls out of its door and its windows onto the yard.
        (int dx, int dy) = TavernPlaces.Door;
        Lamp(dx, dy + 10, 5.6, 0.72 * glass, FireLight);
        foreach ((int wx, int wy) in panes)
        {
            Glow(wx, wy - 7, 20, 0.40 * glass, FireLight);
            Lamp(wx, wy + 11, 3.4, 0.46 * glass, FireLight);
        }
    }

    // The windows in its south walls, where the yard is before them: the middle of each, at the foot of its wall.
    static readonly (int X, int Y)[] panes = Panes();
    static (int X, int Y)[] Panes()
    {
        (int hx, int hy) = TavernPlaces.House;
        (int X, int Y)[] at = [(4, 24), (9, 24), (17, 16), (20, 16), (27, 16), (30, 16), (36, 30), (40, 30), (50, 30), (54, 30)];
        return [.. at.Select(p => (hx + p.X * 16, hy + p.Y * 16))];
    }

    // ---- the yard ----

    void AddYard(GameSession session)
    {
        TavernArt own = TavernOf;
        double glass = Glass(0.34);
        (int fx, int fy) = TavernPlaces.Fire;
        Put(own.Fire, (int)(placeNow * 8) % own.Fire.Count, fx, fy, fy);
        Glow(fx, fy - 12, 30, 0.22 + 0.34 * placeDusk, FireLight);

        // The sign swings in what wind there is.
        (int sx, int sy) = TavernPlaces.Sign;
        Put(own.Sign, Swung(Math.Sin(placeNow * 0.9) * (0.6 + 0.8 * Math.Max(0, Math.Sin(placeNow * 0.13))), 0.6), sx, sy, sy);

        // The strings of lights, and those in the maple.
        for (int n = 0; n < TavernPlaces.Cords.Length; n++)
        {
            (_, _, _, _, _, int line, (int X, int Y, int Kind)[] hangs) = TavernPlaces.Cords[n];
            (PixelCanvas cord, int cx, int cy) = own.Cords[n];
            Hang(cord, null, cord.Width / 2, 0, cx + cord.Width / 2, cy, line, id: n);
            for (int k = 0; k < hangs.Length; k++)
            {
                double lit = Math.Clamp(glass * (hangs.Length + 1) - k, 0, 1);
                Jar(hangs[k].Kind, lit, hangs[k].X + 0.8 * Math.Sin(placeNow * 1.1 + k * 0.7 + n), hangs[k].Y, line + 0.2, k);
                if (k % 3 == 1) Lamp(hangs[k].X, Math.Max(hangs[k].Y + 30, line - 24), 4.6, 0.36 * lit, JarLight);
            }
        }

        AddStalls(session, glass);

        AddDonkey(glass);
        AddHens(session);
    }

    void Jar(int kind, double lit, double x, double y, double line, int id)
    {
        Picture jar = TavernOf.Jars[lit < 0.5 ? kind : 3 + kind];
        Hang(jar.Colour, jar.Glow, jar.OriginX, jar.OriginY, x, y, line, lit < 0.5 ? 1 : 1 - (0.5 + 0.5 * lit), id);
        if (lit > 0.02) Glow(x, y + 5, 17, 0.42 * lit, JarLight);
    }

    // The donkey eats for a while, looks up for a while, and bows its head on the way between the two. Of an evening a jar is lit over its bales.
    void AddDonkey(double glass)
    {
        TavernArt own = TavernOf;
        (int x, int y) = TavernPlaces.Donkey;
        const double round = 23, eats = 13, bows = 0.36;
        double t = placeNow % round, way = Math.Min(t < eats ? t : t - eats, bows) / bows;
        if (way < 1) Put(own.DonkeyBows, (int)((t < eats ? way : 1 - way) * 2.999), x, y, y);
        else
        {
            Reel donkey = t < eats ? own.DonkeyEats : own.DonkeyStands;
            Put(donkey, (int)(placeNow * 6) % donkey.Count, x, y, y);
        }
        (int lx, int ly) = TavernPlaces.ShedLight;
        Jar(1, glass, lx + 0.5 * Math.Sin(placeNow * 1.0), ly, ly + 20, 70);
        Lamp(lx - 4, ly + 30, 5.2, 0.62 * glass, JarLight);
    }

    // The hens go a few steps, stop, peck; at night they are in the stable, and not seen.
    void AddHens(GameSession session)
    {
        if (placeDusk > 0.93) return;
        TavernArt own = TavernOf;
        for (int k = 0; k < tavern.Hens.Length; k++)
        {
            ref Hen hen = ref tavern.Hens[k];
            double dx = hen.ToX - hen.X, dy = hen.ToY - hen.Y, far = Math.Sqrt(dx * dx + dy * dy);
            bool goes = far > 0.8;
            // Whoever comes too near sends one off.
            double away = Math.Sqrt((hen.X - placeX) * (hen.X - placeX) + (hen.Y - placeY) * (hen.Y - placeY));
            if (away < 14 && placeNow > hen.Until - 60)
            {
                double ax = (hen.X - placeX) / Math.Max(1, away), ay = (hen.Y - placeY) / Math.Max(1, away);
                Sends(session, ref hen, hen.X + 30 * ax + 12 * (henChance.Next() - 0.5), hen.Y + 22 * ay + 12 * (henChance.Next() - 0.5));
                hen.Until = placeNow + 60.5;
            }
            else if (goes)
            {
                double step = Math.Min(far, (placeNow < hen.Until - 58 ? 52 : 17) * placePassed);
                hen.X += dx / far * step;
                hen.Y += dy / far * step;
                if (Math.Abs(dx) > 0.5) hen.West = dx < 0;
                hen.Pecks = false;
                if (far - step <= 0.8) hen.Until = placeNow + 0.6 + 2.2 * henChance.Next();
            }
            else if (placeNow >= hen.Until || hen.Until > placeNow + 30)
            {
                if (henChance.Below(5) < 3) (hen.Pecks, hen.Until) = (!hen.Pecks, placeNow + 0.5 + 1.6 * henChance.Next());
                else
                {
                    (int hx, int hy) = TavernPlaces.Hens[k];
                    Sends(session, ref hen, hx + 90 * (henChance.Next() - 0.5), hy + 54 * (henChance.Next() - 0.5));
                    hen.Until = placeNow + 4;
                }
            }
            bool down = hen.Pecks && (int)(placeNow * 5 + k) % 3 != 0;
            Picture picture = own.Hens[hen.Kind * 4 + (down ? 2 : 0) + (hen.West ? 1 : 0)];
            Put(picture.Colour, null, picture.OriginX, picture.OriginY + (goes && (int)(placeNow * 9 + k) % 2 == 0 ? 1 : 0), hen.X, hen.Y, hen.Y, id: 40 + k);
        }
    }

    void Sends(GameSession session, ref Hen hen, double x, double y)
    {
        for (int k = 1; k <= 4; k++)
        {
            double u = k / 4.0;
            int tx = Num.FloorToInt((placeLeft + hen.X + (x - hen.X) * u) / World.TS), ty = Num.FloorToInt((placeTop + hen.Y + (y - hen.Y) * u) / World.TS);
            ushort ground = session.World.GetTile(TileLayer.Ground, tx, ty);
            if (ground is not (Tiles.TavernGrass or Tiles.TavernEarth) || session.World.GetTile(TileLayer.Object, tx, ty) != Tiles.None) return;
        }
        (hen.ToX, hen.ToY) = (x, y);
    }

    // ---- the maple in the court ----

    void AddMaple()
    {
        TavernArt own = TavernOf;
        (int x, int y) = TavernPlaces.Tree;
        if (Far(x, y)) return;
        // Whoever stands behind it is seen through its crown, there where they are.
        if (placeY < y - 2 && placeY > y - own.MapleFoot && Math.Abs(placeX - x) < own.MapleWide / 2 + 6)
            foreach (ref Mover mover in CollectionsMarshal.AsSpan(Movers))
                if (mover.Order == WorldRenderer.PlayerOrder) mover.Seen = SeenThrough;
        Temple.OnGround.Add(new TempleView.Laid(own.MapleShade, placeLeft + x + 14, placeTop + y + 9, 1 - 0.45 * placeDusk));
        for (int k = 0; k < own.Maple.Length; k++)
        {
            GroveArt.Part part = own.Maple[k];
            Movers.Add(new Mover
            {
                Picture = part.Colour, Broad = true, OriginX = GroveArt.Piece / 2, OriginY = GroveArt.Piece / 2,
                X = placeLeft + x + part.X + GroveArt.Piece / 2, Y = placeTop + y + part.Y + GroveArt.Piece / 2, Depth = placeTop + y, Order = 1, Id = k,
            });
        }
        double lit = Glass(0.32);
        for (int k = 0; k < TavernPlaces.Hung.Length; k++) Jar(TavernPlaces.Hung[k].Kind, lit, TavernPlaces.Hung[k].X + 0.6 * Math.Sin(placeNow * 0.9 + k), TavernPlaces.Hung[k].Y, y + 1, 60 + k);
        Lamp(x, y + 6, 6.0, 0.72 * lit, JarLight);
    }
}
