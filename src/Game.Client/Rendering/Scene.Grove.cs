// The Blushgrove as a frame shows it (decision 0137; Scene.cs is the hub): all there that moves, or shines, or changes as one uses it. What only stands there is in its tiles. What is lit, and how far the evening has come, comes from the session (Game.Sim's Blushgrove); how far each light
// has got on its way to burning is here, by the clock. Nothing here decides anything. Drawn after tools/mockups/blushgrove.py.
//
//   Scene.Grove.cs        the old cherry, the house, what hangs and floats, the bells, the waterfall
//   Scene.Grove.Life.cs   the old man, his guest, the cat, the bathers, the fox of light
//   Scene.Grove.Air.cs    steam, light that falls, fireflies, and what is seen as the old cherry wakes
//   Scene.Grove.Petals.cs the petals that are not still
//   Scene.Grove.Use.cs    the key over what can be used, what somebody thinks of, and what is seen as something is done
//
// Every place here is in art pixels from the place's north-west corner, as GrovePlaces.g.cs has them.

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
    static readonly Rgba LampLight = new(255, 192, 116), FireLight = new(255, 178, 100), TableLight = new(255, 176, 116), PinkLight = new(255, 158, 198), FoxLight = new(150, 206, 255);

    /// <summary>How long a lantern takes to burn, a cord of them, and the old cherry to wake, in seconds.</summary>
    const double KindlesIn = 0.35, CordIn = 1.3, WakesIn = 3.0;

    // How far each light has got, from 0 to 1, and what else of the place goes on only to the eye.
    sealed class GroveShow
    {
        public PetalCover? Petals;
        public World? Of;
        public readonly double[] Cords = new double[5], Rung = [-99, -99, -99, -99, -99], RungHow = new double[5];
        public double Papers, Boats, Altar, Bloom, Found, Lid, Cloth;

        // True until its first frame, in which every light is as it is and not on its way.
        public bool New = true;
    }

    GroveShow grove = new();
    double groveClock = double.NaN;

    // The place that is being put into the frame, this one or the tavern's hollow (Scene.Tavern.cs): where its corner is in the world, where the player is from it, how far its evening has come; the frame's clock, and how long since the last.
    double placeLeft, placeTop, placeX, placeY, placeDusk, placeNow, placePassed;
    GroveArt GroveOf => art.Grove;

    // Too far from the player for anything of it to reach into any window, now or soon (Rings.Ready). Whatever is nearer is put into the frame, and the renderer leaves out what does not touch the view: so no thing of a place, however
    // broad, comes into sight all at once (decision 0151).
    bool Far(double x, double y) => Math.Abs(x - placeX) > Rings.Ready * World.TS || Math.Abs(y - placeY) > Rings.Ready * World.TS;

    // Off this frame's screen by more than so much: for what is small, soft and many (a petal, a puff, a spark), and costs something to work out.
    // The first is asked in the place's own pixels, the second in the world's: asked the wrong way round, nothing of it is ever seen, and nothing says so.
    bool PlaceOffScreen(double x, double y, double by = 0) => Math.Abs(x - placeX) > seenX + by || Math.Abs(y - placeY) > seenY + by;
    bool OffScreen(double x, double y, double by = 0) => Math.Abs(x - PlayerX) > seenX + by || Math.Abs(y - PlayerY) > seenY + by;

    static double Smooth(double t)
    {
        t = Math.Clamp(t, 0, 1);
        return t * t * (3 - 2 * t);
    }

    static void Towards(ref double now, bool on, double takes, double passed) => now = Math.Clamp(now + (on ? passed : -passed) / takes, 0, 1);

    // How far under the Blushgrove's open sky the player is, from 0 to 1, and when that was. Their own small light is none there by day, where it would be a patch of lighter shade that goes along with them (its shade holds still: the owner, 24 December 2026), and no more than a glow of an evening, so that
    // its evening is one. It is by how much of the ground about them is under that sky, and takes most of a second to come or go. In a hall of marble likewise, which is light through and through (decision 0183): there it was a brighter disc on the stone.
    double underSky, underSkyAt = double.NaN;

    double UnderGroveSky(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, passed = clock - underSkyAt;
        int open = 0, tx = Num.FloorToInt(PlayerX / World.TS), ty = Num.FloorToInt(PlayerY / World.TS);
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++)
                if (session.World.GetTile(TileLayer.Ground, tx + i, ty + j) is var ground && (Tiles.IsHall(ground) || session.Blushgrove.Here && Tiles.IsSky[ground])) open++;
        double to = Math.Min(1, open / 12.0), most = passed / 0.8;
        underSky = passed is >= 0 and < 0.5 ? underSky + Math.Clamp(to - underSky, -most, most) : to;
        underSkyAt = clock;
        return underSky;
    }

    // Something of the place: its foot at (x, y), the line it stands on, how much of its glow is not seen.
    void Put(PixelCanvas picture, PixelCanvas? glow, int originX, int originY, double x, double y, double line, double dims = 0, int id = 0)
    {
        if (Far(x, y)) return;
        Movers.Add(new Mover { Picture = picture, Glow = dims < 0.98 ? glow : null, Dims = dims, OriginX = originX, OriginY = originY, X = placeLeft + x, Y = placeTop + y, Depth = placeTop + line, Order = 1, Id = id });
    }

    // Something that hangs over the line it belongs to: it is lit, and lies in water, as if it stood on that.
    void Hang(PixelCanvas picture, PixelCanvas? glow, int originX, int originY, double x, double y, double line, double dims = 0, int id = 0)
    {
        if (Far(x, y)) return;
        Movers.Add(new Mover { Picture = picture, Glow = dims < 0.98 ? glow : null, Dims = dims, OriginX = originX, OriginY = originY, X = placeLeft + x, Y = placeTop + line, H = line - y, Depth = placeTop + line, Order = 1, Id = id });
    }

    void Put(Picture picture, double x, double y, double line, double dims = 0, int id = 0) => Put(picture.Colour, picture.Glow, picture.OriginX, picture.OriginY, x, y, line, dims, id);

    void Put(Reel reel, int frame, double x, double y, double line, double dims = 0) => Put(reel.Frames[frame], reel.Shine[frame], reel.OriginX, reel.OriginY, x, y, line, dims);

    void Lamp(double x, double y, double reach, double strength, Rgba colour, int halo = 0, double high = 0)
    {
        if (strength <= 0.02 || Far(x, y)) return;
        Lights.Add(new MovingLight { X = placeLeft + x, Y = placeTop + y, Reach = reach, Colour = colour, Strength = strength, HaloRadius = halo, HaloHeight = high });
    }

    // What a light of the place burns with at this hour: his fire low by day, the lamp by his bed not at all.
    Func<ushort, double>? hourOf;
    double HourOf(ushort kind) => kind switch
    {
        Tiles.GroveHearth => 0.34 + 0.66 * Temple.Dusk,
        Tiles.GroveStove => 0.45 + 0.55 * Temple.Dusk,
        Tiles.GroveBedLamp => Glass(0.36, Temple.Dusk),
        Tiles.GroveLanternLit => 0.66,
        Tiles.OldCherryAwake => grove.Bloom * (0.30 + 0.70 * Temple.Dusk),
        _ => 1,
    };

    /// <summary>How far from the player the view goes, in art pixels, so that what is worth looking at is seen: the old cherry, whole, as it wakes.</summary>
    public (double X, double Y) Looks { get; private set; }

    // Lamps and windows light one after the other as it grows dark.
    double Glass(double from) => Glass(from, placeDusk);
    static double Glass(double from, double dusk) => Math.Clamp((dusk - from * 0.86) / 0.10, 0, 1);

    void AddGrove(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        placePassed = double.IsNaN(groveClock) ? 0 : Math.Clamp(clock - groveClock, 0, 0.1);
        (groveClock, placeNow) = (clock, clock);
        TempleView view = Temple;
        (view.Petals, view.Dusk, view.Hour) = (null, 0, null);
        (view.Leaves, view.AmberDusk, view.AmberHour) = (null, 0, null);
        if (grove.Of != session.World) grove = new GroveShow { Of = session.World };
        Looks = (0, 0);
        AddGiven(session, clock);
        if (session.Blushgrove.State is not { } st) return;
        (placeLeft, placeTop) = (st.X * World.TS, st.Y * World.TS);
        (placeX, placeY, placeDusk) = (PlayerX - placeLeft, PlayerY - placeTop, st.Dusk);
        // Far from all of it there is nothing to see.
        if (!session.Blushgrove.Near) return;
        (view.Petals, view.Dusk, view.Hour) = (grove.Petals ??= new PetalCover(session.World, Strewn.Petals), st.Dusk, hourOf ??= HourOf);
        Kindle(session, st);
        AddTreesShade(session, st);
        AddOldCherry(st);
        AddHouse(session, st);
        AddHanging();
        AddOutdoors(session, st);
        AddLife(session, st);
        AddAir(session, st);
        AddUse(session, st);
        foreach (OpenWater water in Waters)
        {
            if (water.Kind != Tiles.GroveWater) continue;
            water.Dusk = st.Dusk;
            water.Called = st.CrumbsFor >= 0.5 ? (placeLeft + BlushgrovePlan.Feeding.X, placeTop + BlushgrovePlan.Feeding.Y) : null;
        }
        grove.New = false;
    }

    // How far every light has got.
    void Kindle(GameSession session, GroveState st)
    {
        ushort At((int X, int Y) tile) => session.World.GetTile(TileLayer.Object, st.X + tile.X, st.Y + tile.Y);
        double passed = grove.New ? 100 : placePassed;
        bool way = At(BlushgrovePlan.Poles[2]) == Tiles.GrovePoleLit, door = At(BlushgrovePlan.Poles[0]) == Tiles.GrovePoleLit, spring = At(BlushgrovePlan.Lanterns[Blushgrove.SpringLantern]) == Tiles.GroveLanternLit;
        for (int k = 0; k < grove.Cords.Length; k++) Towards(ref grove.Cords[k], k switch { 0 => way, 1 or 2 => spring, _ => door }, CordIn, passed);
        Towards(ref grove.Papers, st.Papers, 0.8, passed);
        Towards(ref grove.Boats, st.Boats, 1.6, passed);
        Towards(ref grove.Altar, At(BlushgrovePlan.Altar) == Tiles.GroveAltarLit, KindlesIn, passed);
        Towards(ref grove.Bloom, st.WakesFor >= 0, WakesIn, passed);
        ushort chest = At(BlushgrovePlan.Chest);
        Towards(ref grove.Found, chest is Tiles.GroveChest or Tiles.GroveChestOpen, 0.9, passed);
        Towards(ref grove.Lid, chest == Tiles.GroveChestOpen, 0.45, passed);
    }

    // The young ones that stand about it, whose shade falls broad on the grass as the old one's does.
    static readonly (int X, int Y)[] young = [.. BlushgrovePlan.Sets.Single(s => s.Tile == "blossom-tree").At.Select(at => (at.X, at.Y))];

    void AddTreesShade(GameSession session, GroveState st)
    {
        for (int k = 0; k < young.Length; k++)
        {
            (int tx, int ty) = young[k];
            double x = (tx + 0.5) * World.TS, y = (ty + 1) * World.TS - 4;
            if (Far(x, y) || session.World.GetTile(TileLayer.Object, st.X + tx, st.Y + ty) is not (Tiles.BlossomTree or Tiles.BareTree)) continue;
            Temple.OnGround.Add(new TempleView.Laid(GroveOf.YoungShades[k % 4], placeLeft + x + 9, placeTop + y + 3, 1 - 0.5 * placeDusk));
        }
    }

    // ---- the old cherry ----

    // How clearly the player is seen through it.
    const double SeenThrough = 0.5;

    void AddOldCherry(GroveState st)
    {
        GroveArt own = GroveOf;
        (int x, int y) = GrovePlaces.Tree;
        if (Far(x, y)) return;
        double wake = Smooth(grove.Bloom);
        // Whoever stands behind it is seen through its crown, faintly, there where they are. It stays whole.
        if (placeY < y - 2 && placeY > y - own.OldFoot && Math.Abs(placeX - x) < own.OldWide / 2 + 8)
            foreach (ref Mover mover in CollectionsMarshal.AsSpan(Movers))
                if (mover.Order == WorldRenderer.PlayerOrder) mover.Seen = SeenThrough;
        // Its shade on the grass, broad, to the lower right of it.
        Temple.OnGround.Add(new TempleView.Laid(own.OldShade, placeLeft + x + 26, placeTop + y + 16, 1 - 0.5 * placeDusk));
        for (int k = 0; k < own.Old.Length; k++)
        {
            GroveArt.Part part = own.Old[k];
            double middle = x + part.X + GroveArt.Piece / 2.0, mid = y + part.Y + GroveArt.Piece / 2.0;
            // The light goes up its trunk and out through its boughs, brightest where it has just come to.
            double out_ = Math.Sqrt((middle - x) * (middle - x) + (mid - y + 40) * (mid - y + 40)) / 150, come = grove.Bloom * WakesIn - 0.3 - 1.25 * out_, shine = Smooth(come / 0.5) * (0.66 + 0.06 * Math.Sin(placeNow * 1.3) + 0.34 * (1 - Smooth((come - 0.4) / 0.9)));
            Movers.Add(new Mover
            {
                Picture = part.Colour, Glow = shine > 0.02 ? part.Glow : null, Dims = 1 - shine, Broad = true, OriginX = GroveArt.Piece / 2, OriginY = GroveArt.Piece / 2,
                X = placeLeft + middle, Y = placeTop + mid, Depth = placeTop + y, Order = 1, Id = k,
            });
        }
        if (wake > 0) Lamp(x, y + 12, 9.5, 0.5 * wake * (0.35 + 0.65 * placeDusk), PinkLight);

        // The paper lanterns that hang in it, each on its thread, and what they light: the leaves about them, and the table.
        double lit = grove.Papers;
        for (int k = 0; k < GrovePlaces.Hung.Length; k++)
        {
            (int hx, int hy, int long_, int kind) = GrovePlaces.Hung[k];
            Hang(own.Threads[k], null, 0, 0, hx, hy, y + 1, id: k);
            Paper(kind, lit, hx + Math.Sin(placeNow * 0.9 + k * 1.3), hy + long_, y + 1.1);
            if (k is 0 or 2 or 3 or 4) Lamp(hx, hy + 48, 4.8, 0.34 * lit, LampLight);
        }
        (int tx, int ty) = GrovePlaces.Table;
        Lamp(tx, ty - 14, 7, 0.62 * lit, TableLight);
        if (lit > 0) Put(own.Floats[0], tx + 17, ty - 21, ty + 0.6, 1 - lit);
        // The guest's cushion at the table.
        Put(own.Seat, BlushgrovePlan.Cushion.X, BlushgrovePlan.Cushion.Y + 3, BlushgrovePlan.Cushion.Y - 6);
    }

    // A paper lantern of a kind, as far as it is lit, and the light in the air round it.
    void Paper(int kind, double lit, double x, double y, double line)
    {
        GroveArt own = GroveOf;
        Picture paper = own.Papers[lit < 0.5 ? kind : 3 + kind];
        Hang(paper.Colour, paper.Glow, paper.OriginX, paper.OriginY, x, y, line, lit < 0.5 ? 1 : 1 - (0.55 + 0.45 * lit));
        if (lit > 0.02) Glow(x, y + 5, 24, 0.55 * lit, LampLight);
    }

    // Light in the air round a place, added to what is there.
    void Glow(double x, double y, int radius, double strength, Rgba colour)
    {
        if (strength <= 0.02 || Far(x, y)) return;
        Temple.InAir.Add(new TempleView.Laid(art.Halo(radius, colour), placeLeft + x, placeTop + y, strength));
    }

    // ---- the old man's house ----

    void AddHouse(GameSession session, GroveState st)
    {
        GroveArt own = GroveOf;
        (int hx, int hy) = GrovePlaces.House;
        double glass = Glass(0.38), lamp = Glass(0.36);
        for (int k = 0; k < own.Windows.Length && glass > 0; k++) Put(own.Blank, own.Windows[k].Colour, own.Windows[k].OriginX, own.Windows[k].OriginY, GroveDrawings.WindowsAt[k].X, GroveDrawings.WindowsAt[k].Y, GroveDrawings.WindowsAt[k].Y + 0.05, 1 - (0.55 + 0.45 * glass), k);
        for (int k = 0; k < own.Sunny.Length && placeDusk < 0.7; k++) Put(own.Blank, own.Sunny[k].Colour, own.Sunny[k].OriginX, own.Sunny[k].OriginY, GroveDrawings.SunnyAt[k].X, GroveDrawings.SunnyAt[k].Y, GroveDrawings.SunnyAt[k].Y + 0.1, placeDusk, k);
        int eighth = (int)(placeNow * 8);
        Put(own.Stove, eighth % own.Stove.Count, hx + 35, hy + 37, hy + 37);
        Put(own.Hearth, eighth % own.Hearth.Count, hx + 176, hy + 138, hy + 138);
        Glow(hx + 176, hy + 118, 30, 0.30 + 0.35 * placeDusk, FireLight);
        if (lamp > 0) Put(own.Floats[0], hx + 190, hy + 49, hy + 71.5, 1 - lamp);
        Lamp(hx + 200, hy + 66, 5, 0.42 * lamp, LampLight);

        // The cloth in the door parts for whoever comes through it.
        (int dx, int dy) = GrovePlaces.Door;
        (double mx, double my) = Blushgrove.ManAt(st);
        double near = Math.Min(Math.Sqrt((placeX - dx) * (placeX - dx) + (placeY - dy + 2) * (placeY - dy + 2)), Math.Sqrt((mx - placeLeft - dx) * (mx - placeLeft - dx) + (my - placeTop - dy + 2) * (my - placeTop - dy + 2)));
        grove.Cloth += (Math.Clamp(1.7 - near / 18, 0, 1) - grove.Cloth) * Math.Min(1, placePassed * 12);
        Put(own.Cloth, (int)Math.Round(grove.Cloth * (own.Cloth.Count - 1)), hx + 176, hy + 190, hy + 191);

        for (int k = 0; k < GrovePlaces.Eaves.Length; k++) Paper(GrovePlaces.Eaves[k].Kind, glass, GrovePlaces.Eaves[k].X + 0.6 * Math.Sin(placeNow + k), GrovePlaces.Eaves[k].Y, dy + 2);
        for (int k = 0; k < 6 && glass > 0; k++)
        {
            (int wx, int wy) = k switch { 0 => (hx + 36, hy + 90), 1 => (hx + 66, hy + 90), 2 => (hx + 118, hy + 186), 3 => (hx + 236, hy + 186), 4 => (hx + 212, hy + 186), _ => (hx + 288, hy + 138) };
            Glow(wx, wy, 22, 0.42 * glass, FireLight);
        }
        // What falls out of its door and its windows onto the grass.
        Lamp(dx, dy + 12, 5, 0.72 * glass, FireLight);
        Lamp(hx + 128, dy + 10, 3, 0.42 * glass, FireLight);
        Lamp(hx + 224, dy + 10, 3, 0.42 * glass, FireLight);
        Lamp(hx + 56, hy + 108, 3.4, 0.46 * glass, FireLight);
        Lamp(hx + 288, hy + 156, 3.2, 0.42 * glass, FireLight);

        if (st.Tea == 2) Put(own.Cup, BlushgrovePlan.Cup.X, BlushgrovePlan.Cup.Y, hy + 72.4);
    }

    // ---- what hangs ----

    void AddHanging()
    {
        GroveArt own = GroveOf;
        for (int n = 0; n < GrovePlaces.Cords.Length; n++)
        {
            (_, _, _, _, _, int line, (int X, int Y, int Kind)[] hangs) = GrovePlaces.Cords[n];
            (PixelCanvas cord, int cx, int cy) = own.Cords[n];
            // Lit as the ground under its middle is.
            Hang(cord, null, cord.Width / 2, 0, cx + cord.Width / 2, cy, line, id: n);
            for (int k = 0; k < hangs.Length; k++)
            {
                // The flame goes along it, from the end where it was lit.
                double lit = Math.Clamp(Smooth(grove.Cords[n]) * (hangs.Length + 0.5) - (n == 3 ? hangs.Length - 1 - k : k), 0, 1);
                Paper(hangs[k].Kind, lit, hangs[k].X + 0.9 * Math.Sin(placeNow * 1.1 + k * 0.7 + n), hangs[k].Y, line + 0.2);
                if (k == 1 || k == hangs.Length - 2) Lamp(hangs[k].X, hangs[k].Y + 42, 4.8, 0.44 * lit, LampLight);
            }
        }
    }

    // ---- out of doors ----

    void AddOutdoors(GameSession session, GroveState st)
    {
        GroveArt own = GroveOf;
        TempleView view = Temple;

        // Where the brook comes down out of the rock.
        (int sx, int sy) = GrovePlaces.Source;
        int twelfth = (int)(placeNow * 12);
        Put(own.FallWater, twelfth % own.FallWater.Count, sx, sy, sy - 2);
        Put(own.FallFoam, twelfth % own.FallFoam.Count, sx, sy, sy + 11.5);
        // The stones about its channel are up on the rock, and lit as the pool it falls into is.
        for (int k = 0; k < own.Banks.Length; k++)
            Put(own.Banks[k].Colour, null, own.Banks[k].OriginX, own.Banks[k].OriginY - GroveDrawings.BanksAt[k].Y, sx + GroveDrawings.BanksAt[k].X, sy + 4, sy + GroveDrawings.BanksAt[k].Line + 0.1, id: k);

        // The pads on the pond, and the lights somebody set out on it.
        for (int k = 0; k < own.Pads.Length; k++)
        {
            (int px, int py) = GroveDrawings.PadsAt[k];
            if (Far(px, py)) continue;
            Picture pad = own.Pads[k];
            double x = placeLeft + px + 0.8 * Math.Sin(placeNow * 0.5 + k) - pad.OriginX, y = placeTop + py + 0.5 * Math.Sin(placeNow * 0.7 + k) - pad.OriginY;
            view.OnGround.Add(new TempleView.Laid(own.PadShades[k], x + own.PadShades[k].Width / 2, y + own.PadShades[k].Height / 2));
            view.OnGround.Add(new TempleView.Laid(pad.Colour, x + pad.Width / 2, y + pad.Height / 2));
        }
        for (int k = 0; k < GrovePlaces.Boats.Length && grove.Boats > 0; k++)
        {
            (int bx, int by, int kind) = GrovePlaces.Boats[k];
            bool still = by < 236 && bx > 892; // on the spring they hardly move
            double t = placeNow, x = bx + (still ? 2 * Math.Sin(t * 0.2 + kind) : 7 * Math.Sin(t * 0.16 + kind * 2 + bx)), y = by + (still ? 1.2 * Math.Sin(t * 0.3 + kind) : 3 * Math.Sin(t * 0.21 + kind + by));
            // Those that were just set out come from the bridge, one after the other.
            double out_ = Smooth((st.BoatsFor - 0.25 * k) / 3.2);
            if (st.Boats && out_ < 1) (x, y) = (BlushgrovePlan.Feeding.X + (x - BlushgrovePlan.Feeding.X) * out_, BlushgrovePlan.Feeding.Y + (y - BlushgrovePlan.Feeding.Y) * out_);
            if (st.Boats && st.BoatsFor < 0.25 * k) continue;
            Put(own.Floats[kind], x, y, y + 1, 1 - grove.Boats, k);
            Glow(x, y - 5, 18, 0.5 * grove.Boats, LampLight);
            Lamp(x, y, 3, 0.36 * grove.Boats, LampLight);
        }

        // The bellflowers sway, and swing as they ring; those of the tune that were rung go on glowing, and all of them once it was whole.
        bool up = grove.Found > 0;
        for (int k = 0; k < 5; k++)
        {
            double a = k * 1.2566 - 1.5708, x = GrovePlaces.Bells.X + 58 * Math.Cos(a), y = GrovePlaces.Bells.Y + 2 + 33 * Math.Sin(a), rung = grove.RungHow[k] * Math.Exp(-1.5 * Math.Max(0, placeNow - grove.Rung[k]));
            bool glows = up;
            for (int j = 0; j < st.Tune; j++) glows |= Blushgrove.TheTune[j] == k;
            int swing = Math.Clamp((int)Math.Round(0.5 * Math.Sin(placeNow * 1.2 + k) + rung * Math.Sin(placeNow * 16) * 2.4), -2, 2), frame = swing switch { -2 => 1, -1 => 2, 1 => 3, 2 => 4, _ => 0 };
            double lit = Math.Max(Math.Min(1, 1.4 * rung), glows ? 0.55 : 0);
            Put(own.Bells[k], frame + (lit > 0.04 ? 5 : 0), x - 4, y, y, 1 - lit);
            Glow(x + 2, y - 26, 20, 0.55 * lit, PinkLight);
            Lamp(x, y + 4, 2.6, 0.4 * lit, PinkLight);
        }
        if (up)
        {
            // It comes up out of the blossom of tiles, and lies open once its lid has been lifted.
            Picture chest = own.Chest[(int)Math.Round(3 * grove.Lid)];
            int under = (int)(24 * (1 - Smooth(grove.Found)));
            Put(own.Sunk(chest.Colour, under), under == 0 ? chest.Glow : null, chest.OriginX, chest.OriginY, GrovePlaces.Bells.X, GrovePlaces.Bells.Y + 7 + under, GrovePlaces.Bells.Y + 6);
            Lamp(GrovePlaces.Bells.X, GrovePlaces.Bells.Y, 4, 0.45 * grove.Found, LampLight);
        }

        // The hammock and the swing, in what wind there is.
        Put(own.Hammock, Swung(Math.Sin(placeNow * 1.2) * 1.4, 0.7), GrovePlaces.Hammock.X, GrovePlaces.Hammock.Y, GrovePlaces.Hammock.Y - 4);
        Put(own.Swing, Swung(Math.Sin(placeNow * 1.5) * 1.25, 0.6), GrovePlaces.Swing.X, GrovePlaces.Swing.Y, GrovePlaces.Tree.Y + 2);

        // The bamboo fills, tips over, empties itself and knocks.
        double ago = (placeNow - Blushgrove.BambooFrom + Blushgrove.BambooEvery) % Blushgrove.BambooEvery, tip = ago < 0.95 ? Smooth(ago / 0.35) : 1 - Smooth((ago - 0.95) / 0.16);
        if (ago > 1.11) tip += 0.10 * Math.Exp(-6 * (ago - 1.11)) * Math.Sin((ago - 1.11) * 38);
        int tilt = (int)Math.Round((own.Spout.Count - 1) * Math.Clamp(tip, 0, 1));
        (int ox, int oy) = GrovePlaces.Spout;
        Put(own.Spout, tilt, ox, oy, oy);
        Trickle(ox + 10, oy - 40, oy - (ago is > 1.1 or < 0.1 ? 26 : 10));
        if (ago is > 0.22 and < 1.0)
        {
            (int lipX, int lipY) = GroveDrawings.Mouths[tilt];
            Trickle(ox + lipX, oy + lipY, oy - 10);
            Trickle(ox + lipX + 1, oy + lipY, oy - 10);
        }

        // The shrine wakes with its altar.
        if (grove.Altar > 0)
        {
            Put(own.Blank, own.ShrineLit.Glow, own.ShrineLit.OriginX, own.ShrineLit.OriginY, GrovePlaces.Shrine.X, GrovePlaces.Shrine.Y, GrovePlaces.Shrine.Y + 0.1, 1 - grove.Altar);
            int frame = (int)(placeNow * 11);
            (int ax, int ay) = GrovePlaces.Altar;
            for (int k = 0; k < 3; k++)
            {
                (int dx, int dy, int tall) = k switch { 0 => (-2, 0, 1), 1 => (2, 1, 2), _ => (0, 1, 0) };
                Put(own.Flames[tall * 8 + (frame + 3 * k) % 8], ax + dx, ay - 19 + dy, ay + 0.2 + 0.01 * dy, 1 - grove.Altar, k);
            }
            Glow(ax, ay - 24, 34, 0.6 * grove.Altar, FireLight);
        }
    }

    // Which of five frames something hangs in that swings: still, then to either side, half and whole.
    static int Swung(double by, double half) => by < -1.5 * half ? 1 : by < -0.5 * half ? 2 : by > 1.5 * half ? 4 : by > 0.5 * half ? 3 : 0;

    // A thread of water, a pixel wide.
    void Trickle(int x, int from, int to)
    {
        if (PlaceOffScreen(x, from, 40)) return;
        for (int y = from; y < to; y++)
            if ((y * 3 + (int)(placeNow * 60)) % 5 != 0) Temple.Lights.Add(new TempleView.Point(placeLeft + x, placeTop + y, new Rgba(206, 236, 240), 0.65, 1, true));
    }
}
