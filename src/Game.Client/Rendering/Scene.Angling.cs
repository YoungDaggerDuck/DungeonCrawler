// A line in the water as a frame shows it (decision 0157; Scene.cs is the hub): the rod in the hands of whoever fishes, which bends as the line grows tight; the line, that hangs slack or stands straight, and turns from white to red before it breaks; the float, red by day and blue by night, on the real water, which it sets moving; what comes
// to it, a shape under the surface; and what leaps out of it, and lands in the hand. While a rod is held, bubbles rise where there are fish, and a ring shows where the line would fall. All of it is read from Game.Sim's Angling; nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How long the rods are, in art pixels.
    const double OldRod = 25, GoodRod = 29, HisRod = 31;

    // Where the figure's feet are that hold the rod, how much a step lifts it, and where the rod's tip was drawn, in the world's art pixels as seen.
    double RodFeet, tipX, tipY;
    int RodUp;

    // Drops in the air: where, how high, and how they go.
    struct Splashed
    {
        public double X, Y, H, VX, VY, VH;
        public bool Large;
    }

    readonly Splashed[] thrown = new Splashed[90];
    int nextThrown;
    double droppedTo = double.NaN, pressed, rungAt = -99;
    readonly Mulberry32 fishChance = new(0xF157);

    void AttachAngling(GameSession session) => session.Angling.Told += (moment, x, y) => OnTheLine(session, moment, x, y);

    // What happens on the line sets the water going, and throws drops up.
    void OnTheLine(GameSession session, AngleMoment moment, double x, double y)
    {
        double now = session.Clock;
        switch (moment)
        {
            case AngleMoment.Falls:
                Touch(now, x, y, 1.5, 4);
                Splash(x, y, 7, 22, 40);
                break;
            case AngleMoment.Dips:
                Touch(now, x, y, 0.7, 3);
                break;
            case AngleMoment.Under:
                Touch(now, x, y, 1.7, 5);
                Splash(x, y, 5, 16, 34);
                break;
            case AngleMoment.TooSoon or AngleMoment.Gone:
                Touch(now, x, y, 1.1, 5);
                break;
            case AngleMoment.Struck:
                Touch(now, x, y, 2.0, 6);
                Splash(x, y, 10, 30, 52);
                break;
            case AngleMoment.Fights:
                Touch(now, x, y, 1.8, 6);
                Splash(x, y, 9, 32, 46);
                break;
            case AngleMoment.Leaps or AngleMoment.Out:
                Touch(now, x, y, -2.0, 7);
                Splash(x, y, 14, 34, 74);
                break;
            case AngleMoment.FallsBack:
                Touch(now, x, y, 2.8, 8);
                Touch(now + 0.35, x, y, -1.2, 6);
                Splash(x, y, 18, 44, 70);
                break;
            case AngleMoment.Dives:
                Touch(now, x, y, 3.4, 11);
                Splash(x, y, 24, 52, 86);
                break;
            case AngleMoment.Rings:
                rungAt = now;
                break;
            case AngleMoment.Breaks or AngleMoment.GotAway:
                Touch(now, x, y, 2.2, 7);
                Splash(x, y, 12, 38, 56);
                break;
        }
    }

    // Something touches whichever water that is.
    void Touch(double at, double x, double y, double how, double broad)
    {
        if (Pool is { Ready: true } pool && pool.Wet(x, y)) pool.Drop(at, x, y, how, broad);
        foreach (OpenWater water in Waters)
            if (water.Ready && water.Wet(x, y)) water.Surface!.Drop(at, x, y, how, broad);
    }

    void Splash(double x, double y, int many, double wide, double high)
    {
        for (int k = 0; k < many; k++)
        {
            double a = fishChance.Between(0, Math.Tau), much = fishChance.Between(0.25, 1.0);
            thrown[nextThrown] = new Splashed { X = x + 3 * Math.Cos(a), Y = y + 2 * Math.Sin(a), H = 1, VX = Math.Cos(a) * wide * much, VY = Math.Sin(a) * wide * 0.6 * much, VH = high * fishChance.Between(0.55, 1.1), Large = fishChance.Chance(0.4) };
            nextThrown = (nextThrown + 1) % thrown.Length;
        }
    }

    /// <summary>What whoever fishes is seen doing: the swing, a hand held out with the rod, and both to it while they pull.</summary>
    static FigurePose PoseOf(AnglingState st, bool pulls) => st.Act switch
    {
        AngleAct.Swings => FigurePose.Blow + Math.Clamp((int)(SwingAt(st) * FigureArt.Blows), 0, FigureArt.Blows - 1),
        AngleAct.Fights => pulls ? FigurePose.Draw : FigurePose.Out,
        AngleAct.Lands => st.Fish == Fishes.Grandfather ? st.For < 0.95 ? FigurePose.Draw : FigurePose.Out : st.For > Angling.Lands + 0.1 ? FigurePose.Out : FigurePose.Bear,
        _ => FigurePose.Out,
    };

    // Back slowly, and over at once.
    static double SwingAt(AnglingState st) => Math.Pow(Math.Clamp(st.For / Angling.Swings, 0, 1), 1.7);

    void AddAngling(GameSession session, double between)
    {
        fishing = session;
        double clock = session.Clock + between * GameSession.Tick;
        for (int k = 0; k < Waters.Count; k++) Waters[k].Shades.Clear();
        Drip(clock);
        beatAt = clock;
        Twinkle(clock);
        Player player = session.Player;
        AddGrilling(session, clock, between);
        if (!player.Alive || player.Held.IsEmpty || Items.Of(player.Held.Item) is not { Rod: > 0 } rod) return;
        AddBubbles(session, clock);
        if (session.Angling.State is not { } st)
        {
            // Where the line would fall.
            if (session.Input is { UseHeld: false } && session.Angling.Reaches(rod, session.Input.AimX, session.Input.AimY) is var (x, y))
            {
                PixelCanvas ring = art.Fish.Aim;
                Marks.Add(new Mark { Picture = ring, X = Math.Round(x) - ring.Width / 2, Y = Math.Round(y) - ring.Height / 2, Strength = 0.55 + 0.2 * Math.Sin(clock * 5) });
            }
            return;
        }
        AddLine(session, st, clock, between);
    }

    // A fish held over a fire on a stick, for as long as it takes (Player.Grill): raw, and then brown, and smoke from it.
    void AddGrilling(GameSession session, double clock, double between)
    {
        Player player = session.Player;
        double since = player.SinceUse + between * GameSession.Tick;
        if (player.Grilled == Items.None || since >= Player.GrillTime || player.Target is not var (tx, ty) || !Tiles.Of(session.World.GetTile(TileLayer.Object, tx, ty)).Fire) return;
        double u = since / Player.GrillTime, x = (tx + 0.5) * World.TS, y = (ty + 1) * World.TS + 1, h = 23 + Math.Round(Math.Sin(clock * 6));
        PixelCanvas fish = art.Item(u < 0.5 ? (ushort)(player.Grilled - Items.FirstGrilled + Items.FirstFish) : player.Grilled);
        (int handX, int handY, _) = art.Figures.Hand(player.Heading, FigurePose.Out);
        double fromX = PlayerX + handX, fromY = PlayerY + player.Body.HalfH + handY, dx = x - fromX, dy = y - h - fromY;
        PixelCanvas stick = art.Fish.Dot(OldWood[2]);
        int steps = (int)Math.Max(Math.Abs(dx), Math.Abs(dy));
        for (int k = 0; k <= steps; k++) Movers.Add(new Mover { Picture = stick, X = Math.Round(fromX + dx * k / Math.Max(1, steps)), Y = y, H = Math.Round(y - fromY - dy * k / Math.Max(1, steps)), Depth = y + 0.2, Order = 5, Id = 6100 + k });
        Movers.Add(new Mover { Picture = fish, OriginX = fish.Width / 2, OriginY = fish.Height / 2, X = x, Y = y, H = h, Depth = y + 0.3, Order = 5, Id = 6099 });
        for (int k = 0; k < 4; k++)
        {
            double t = (clock * 0.9 + k * 0.25) % 1;
            if (u < 0.2) break;
            PixelCanvas puff = art.Fish.Dot(t < 0.5 ? SmokePale : SmokeDark);
            Movers.Add(new Mover { Picture = puff, X = x + 3 * Math.Sin(clock * 3 + k * 2) + (k - 2) * 2, Y = y, H = h + 6 + 16 * t, Depth = y + 0.4, Order = 5, Id = 6090 + k });
        }
    }

    static readonly Rgba SmokePale = Rgba.Hex("#e4dcd8"), SmokeDark = Rgba.Hex("#a89ca4");

    // Small bubbles that rise where there are fish just now, and burst.
    void AddBubbles(GameSession session, double clock)
    {
        const double square = Angling.BubblesEvery * World.TS;
        int cx = Num.FloorToInt(PlayerX / square), cy = Num.FloorToInt(PlayerY / square);
        for (int j = -2; j <= 2; j++)
            for (int i = -3; i <= 3; i++)
            {
                if (session.Angling.BubblesIn(cx + i, cy + j, clock) is not var (x, y, much)) continue;
                for (int k = 0; k < 5; k++)
                {
                    // Each rises, stands a moment on the water, and is gone; the next comes up a little beside it.
                    double t = clock * 0.9 + k * 0.2 + 0.37 * (i + 3) + 0.21 * (j + 2), turn = Math.Floor(t), u = t - turn;
                    double much_ = Hash.Hash2(cx + i + k * 31, cy + j, 0xB0B + (int)(turn % 977)), aside = Hash.Hash2(cx + i, cy + j + k * 17, 0xB0C + (int)(turn % 977));
                    if (much_ > 0.35 + 0.6 * much) continue;
                    int size = u < 0.18 ? 0 : u < 0.4 ? 1 : u < 0.86 ? aside > 0.5 ? 2 : 1 : 3;
                    PixelCanvas bubble = art.Fish.Bubble(size);
                    double bx = x + (aside - 0.5) * 20, by = y + (much_ - 0.4) * 15;
                    Movers.Add(new Mover { Picture = bubble, OriginX = bubble.Width / 2, OriginY = bubble.Height / 2, X = bx, Y = by, Order = 2, Id = 5000 + 64 * (i + 3) + 8 * (j + 2) + k });
                }
                if (fishChance.Below(70) == 0) Touch(clock, x + fishChance.Between(-8.0, 8.0), y + fishChance.Between(-6.0, 6.0), 0.5, 3);
            }
    }

    // The drops in the air, moved on by the clock; each that falls back into water touches it.
    void Drip(double clock)
    {
        double dt = double.IsNaN(droppedTo) || clock - droppedTo is < 0 or > 0.2 ? 0 : clock - droppedTo;
        droppedTo = clock;
        for (int k = 0; k < thrown.Length; k++)
        {
            ref Splashed d = ref thrown[k];
            if (d.H <= 0) continue;
            d.VH -= 230 * dt;
            (d.X, d.Y, d.H) = (d.X + d.VX * dt, d.Y + d.VY * dt, d.H + d.VH * dt);
            if (d.H <= 0)
            {
                if (d.Large) Touch(clock, d.X, d.Y, 0.35, 2.4);
                continue;
            }
            PixelCanvas drop = art.Fish.Drop(d.Large);
            Movers.Add(new Mover { Picture = drop, OriginX = 0, OriginY = drop.Height, X = d.X, Y = d.Y, H = d.H, Order = 5, Id = 6000 + k });
        }
    }

    // ---- The rod ----

    static readonly Rgba[] OldWood = [Rgba.Hex("#5a3430"), Rgba.Hex("#84523a"), Rgba.Hex("#ad7848"), Rgba.Hex("#cf9f62")], GoodWood = [Rgba.Hex("#7a3626"), Rgba.Hex("#ab5530"), Rgba.Hex("#d47c40"), Rgba.Hex("#f0a45a")],
        Grip = [Rgba.Hex("#7a5a44"), Rgba.Hex("#c2a47c")], GoodGrip = [Rgba.Hex("#86243c"), Rgba.Hex("#da4c44")],
        HisWood = [Rgba.Hex("#46282e"), Rgba.Hex("#683c38"), Rgba.Hex("#8e5644"), Rgba.Hex("#b47a58")], HisGrip = [Rgba.Hex("#22406e"), Rgba.Hex("#4a83ba")];
    static readonly Rgba Brass = Rgba.Hex("#f6d45c"), Silver = Rgba.Hex("#e6eff6");

    // The rod from the hand to its tip, a pixel at a time, bent towards what pulls at it; and the fingers round it.
    void AddRod(GameSession session, AnglingState st, FigureLook look, FigurePose pose, FigurePose legs, double between)
    {
        Player player = session.Player;
        (int handX, int handY, bool beyond) = art.Figures.Hand(player.Heading, pose);
        bool his = st.Rod == Items.BirgersRod, good = his || st.Rod == Items.GoodRod, pulls = session.Input.UseHeld && st.Act == AngleAct.Fights;
        double clock = session.Clock + between * GameSession.Tick, long_ = his ? HisRod : good ? GoodRod : OldRod;
        double dx = st.X - PlayerX, dy = st.Y - PlayerY, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        (dx, dy) = (dx / far, dy / far);
        // How steeply it stands: over the shoulder and down to the water in the swing; low while one waits; drawn back while one pulls.
        double swing = SwingAt(st), stands = st.Act switch
        {
            AngleAct.Swings => 2.5 - 2.1 * swing,
            AngleAct.Flies => 0.4 + 0.35 * Math.Min(1, st.For / 0.3),
            AngleAct.Fights => pulls ? 1.18 : 0.85,
            AngleAct.Lands => st.Fish == Fishes.Grandfather && st.For > 0.95 ? 0.55 : 1.25,
            AngleAct.ComesIn => 0.75 + 0.6 * Math.Min(1, st.For / Angling.ComesIn),
            _ => 0.72,
        };
        double across = Math.Cos(stands) * long_, up = Math.Sin(stands) * long_ * 0.92;
        (double ax, double ay) = (dx * across, dy * across * 0.72 - up);
        // Bent by the line, and shaken as it comes near to breaking.
        double tight = st.Act == AngleAct.Fights ? st.Tight : st.Act == AngleAct.Bites ? 0.25 : 0.04, bend = 1.5 + 13 * tight, shake = tight > 0.72 ? (tight - 0.72) * 5 : 0;
        (double lx, double ly) = (st.X - PlayerX - handX - ax, st.Y - RodFeet - handY - ay);
        double l = Math.Max(1, Math.Sqrt(lx * lx + ly * ly));
        (double bx, double by) = (lx / l * bend + shake * Math.Sin(clock * 71), ly / l * bend + shake * Math.Cos(clock * 83));
        Rgba[] wood = his ? HisWood : good ? GoodWood : OldWood, grip = his ? HisGrip : good ? GoodGrip : Grip;
        int steps = (int)(long_ * 1.6), lastX = int.MinValue, lastY = 0, id = 20;
        double front = beyond ? RodFeet - 0.1 : RodFeet + 0.1;
        for (int k = -5; k <= steps; k++)
        {
            double t = k / (double)steps, bends = t > 0 ? t * t : 0;
            int x = (int)Math.Round(handX + ax * t + bx * bends), y = (int)Math.Round(handY + ay * t + by * bends) - RodUp;
            if (x == lastX && y == lastY) continue;
            (lastX, lastY) = (x, y);
            bool held = t < 0.16, thick = t < 0.42, ring = good && k % 9 == 4 && !held;
            Dot(x, y, held ? grip[(k & 3) < 2 ? 1 : 0] : ring ? his ? Silver : Brass : wood[t < 0.6 ? 2 : 3]);
            if (thick) Dot(x + (Math.Abs(ay) > Math.Abs(ax) ? 1 : 0), y + (Math.Abs(ay) > Math.Abs(ax) ? 0 : 1), held ? grip[0] : wood[ring ? 3 : 1]);
        }
        (tipX, tipY) = (PlayerX + handX + ax + bx, RodFeet + handY + ay + by - RodUp);
        // The little bell under its tip, and what one sees of its ringing (Tackle.RodBell).
        if (session.Angling.Has(Tackle.RodBell))
        {
            double rung = clock - rungAt, swings = rung is >= 0 and < 1.7 ? Math.Sin(rung * 38) * (1 - rung / 1.7) : 0;
            Marks.Add(new Mark { Picture = art.Fish.Dot(Brass), X = Math.Round(tipX + swings), Y = Math.Round(tipY) + 1, Strength = 1 });
            Marks.Add(new Mark { Picture = art.Fish.Dot(Brass), X = Math.Round(tipX + 1.6 * swings), Y = Math.Round(tipY) + 2, Strength = 0.8 });
            for (int k = 0; k < 6 && swings != 0; k++)
            {
                double a = Math.PI * (0.15 + 0.14 * k) + Math.PI, r = 5 + 7 * (rung * 2.2 - Math.Floor(rung * 2.2));
                Marks.Add(new Mark { Picture = art.Fish.Dot(Brass), X = Math.Round(tipX + r * Math.Cos(a)), Y = Math.Round(tipY + r * Math.Sin(a)), Strength = (1 - (r - 5) / 7) * (1 - rung / 1.7) });
            }
        }
        if (!beyond && art.Fist(look, player.Heading, pose, legs, RodUp) is { } fist) Movers.Add(new Mover { Picture = fist.Colour, OriginX = fist.OriginX, OriginY = fist.OriginY, X = PlayerX, Y = RodFeet, Depth = RodFeet + 0.15, Order = WorldRenderer.PlayerOrder, Id = 2 });

        void Dot(int x, int y, Rgba tone) => Movers.Add(new Mover { Picture = art.Fish.Dot(tone), X = PlayerX + x, Y = RodFeet, H = -y, Depth = front, Order = WorldRenderer.PlayerOrder, Id = id++ });
    }

    // ---- The line, and what is on it ----

    static readonly Rgba LineSlack = Rgba.Hex("#e6eef2"), LineWarm = Rgba.Hex("#ffe08a"), LineHot = Rgba.Hex("#ff9a4a"), LineRed = Rgba.Hex("#ff4a44");

    /// <summary>The colour of a line that is so tight: white while there is nothing to it, then yellow, and red before it breaks.</summary>
    public static Rgba LineTone(double tight) => tight < 0.5 ? LineSlack : tight < 0.66 ? LineWarm : tight < 0.82 ? LineHot : LineRed;

    void AddLine(GameSession session, AnglingState st, double clock, double between)
    {
        FishArt own = art.Fish;
        int hour = FishArt.FloatHour(session.Tavern.Hour);
        double t = st.For + between * GameSession.Tick, x = st.X, y = st.Y, h = 0;
        // Pulled under, it burns on, and lights whatever has it.
        if (st.Act is AngleAct.Bites or AngleAct.Fights or AngleAct.Lands) Lights.Add(new MovingLight { X = x, Y = y, Reach = 3.4, Colour = FloatLights[hour], Strength = 0.7 });
        if (st.Fish == Fishes.Grandfather && st.Act is AngleAct.Nibbles or AngleAct.Bites or AngleAct.Fights or AngleAct.Lands) Gleams(st, clock);
        switch (st.Act)
        {
            case AngleAct.Swings:
                return;
            case AngleAct.Flies:
            {
                double u = Math.Clamp(t / Angling.Flies, 0, 1);
                // From the tip, over, and down.
                (x, y, h) = (tipX + (st.X - tipX) * u, RodFeet + (st.Y - RodFeet) * u, (RodFeet - tipY) * (1 - u) + 20 * Math.Sin(Math.PI * u));
                Float(x, y, h, 0, false);
                Line(x, y - h - 4, 0.25);
                return;
            }
            case AngleAct.ComesIn:
            {
                double u = Math.Clamp(t / Angling.ComesIn, 0, 1), v = u * u;
                (x, y, h) = (st.X + (tipX - st.X) * v, st.Y + (RodFeet - st.Y) * v, (RodFeet - tipY) * v + 12 * Math.Sin(Math.PI * u));
                Float(x, y, h, 0, false);
                Line(x, y - h - 4, 0.6);
                return;
            }
            case AngleAct.Waits:
                Comes(session, st, clock);
                h = 0.7 * Math.Sin(clock * 2.3);
                if (clock - pressed > 0.9 || clock < pressed)
                {
                    pressed = clock;
                    Touch(clock, x, y, 0.22, 2.6);
                }
                Float(x, y, h, 0, true);
                Line(x, y - h - 4, 0.12);
                return;
            case AngleAct.Nibbles:
            {
                // Down a little and up again; between two, it only trembles.
                double u = t / Angling.Dips, down = u < 1 ? Math.Sin(Math.PI * u) : 0;
                Below(st, st.X + 5 * Math.Cos(clock * 1.7), st.Y + 4 + 2 * Math.Sin(clock * 1.3), -Math.PI / 2, 1.1, 0.85);
                Float(x, y, -2.6 * down + 0.4 * Math.Sin(clock * 9), down > 0.45 ? 2 : 0, true);
                Line(x, y - 3, 0.2 + 0.3 * down);
                return;
            }
            case AngleAct.Bites:
                Below(st, st.X + 2 * Math.Sin(clock * 16), st.Y + 3, -Math.PI / 2 + 0.3 * Math.Sin(clock * 11), 2.4, 1);
                if ((int)(clock * 12) % 3 != 0) Float(x + Math.Round(Math.Sin(clock * 22)), y, -4, 4, true);
                Line(x, y, 0.62);
                if (clock - pressed > 0.16)
                {
                    pressed = clock;
                    Touch(clock, x, y, 0.9, 4);
                }
                Bitten(t);
                return;
            case AngleAct.Fights:
                OnTheHook(session, st, clock);
                return;
            case AngleAct.Lands when st.Fish == Fishes.Grandfather:
                Meets(st, t, clock);
                return;
            case AngleAct.Lands when session.Errands.Again(st):
                MeetsHer(st, t, clock);
                return;
            case AngleAct.Lands:
            {
                double u = Math.Clamp(t / Angling.Lands, 0, 1), s = u * u * (3 - 2 * u), toX = PlayerX, toY = PlayerY + session.Player.Body.HalfH;
                (x, y, h) = (st.BankX + (toX - st.BankX) * s, st.BankY + (toY - st.BankY) * s, 30 * s + 22 * Math.Sin(Math.PI * u));
                bool west = toX < st.BankX;
                Caught(st, x, y, h, -58 + 70 * u, west);
                Line(x, y - h - 4, 0.5);
                if (u < 0.7 && fishChance.Below(4) == 0) Splash(x, y - 2, 1, 8, 6);
                return;
            }
        }

        // The float, its foot at the water: `sunk` rows of it are under.
        void Float(double fx, double fy, double fh, int sunk, bool lies)
        {
            PixelCanvas float_ = own.Float(hour, sunk);
            Movers.Add(new Mover { Picture = float_, Glow = sunk == 0 ? own.FloatGlow(hour) : null, Dims = 0.45, OriginX = 2, OriginY = float_.Height, X = Math.Round(fx), Y = fy, H = sunk > 0 ? 0 : fh, Order = 2, Id = 4990, ShadowWidth = lies ? 0 : 4 });
            Lights.Add(new MovingLight { X = fx, Y = fy, Reach = 3.0, Colour = FloatLights[hour], Strength = 0.62 });
        }

        // The line from the tip of the rod to a place, as it is seen: it hangs the lower the slacker it is, and trembles when it is about to break.
        void Line(double toX, double toY, double tight) => Hangs(toX, toY, tight, clock);

        void Bitten(double since)
        {
            PixelCanvas sign = own.Bitten;
            double pops = Math.Min(1, since / 0.1), hop = 3 * Math.Abs(Math.Sin(clock * 9));
            Marks.Add(new Mark { Picture = sign, X = Math.Round(PlayerX) - 3, Y = Math.Round(RodFeet - 54 - hop + 6 * (1 - pops)), Strength = pops });
        }
    }

    // The float is a small lamp too, so that it is seen where it is dark: in the colour of the hour.
    static readonly Rgba[] FloatLights = [new(255, 150, 120), new(255, 190, 110), new(120, 180, 255)];
    static readonly Rgba LampGlow = new(255, 224, 130), AnglerGlow = new(120, 246, 212), JellyGlow = new(222, 160, 250);

    // The colours of what is rare, very rare, and hardly ever seen, as light on the water and round what is held up (GradeInks has the same for what is written).
    static readonly Rgba[] Rarity = [Rgba.Hex("#8cc8ff"), Rgba.Hex("#dca4ff"), Rgba.Hex("#ffd878")];

    void Hangs(double toX, double toY, double tight, double clock)
    {
        double dx = toX - tipX, dy = toY - tipY, far = Math.Sqrt(dx * dx + dy * dy), sag = far * 0.30 * Math.Pow(1 - Math.Clamp(tight, 0, 1), 2.2);
        double shakes = tight > 0.7 ? (tight - 0.7) * 4 : 0;
        PixelCanvas dot = art.Fish.Dot(LineTone(tight));
        int steps = Math.Max(2, (int)(far * 1.25)), lastX = int.MinValue, lastY = 0;
        for (int k = 0; k <= steps; k++)
        {
            double u = k / (double)steps;
            int x = (int)Math.Floor(tipX + dx * u + shakes * Math.Sin(clock * 90 + u * 9) * Math.Sin(Math.PI * u)), y = (int)Math.Floor(tipY + dy * u + 4 * sag * u * (1 - u));
            if (x == lastX && y == lastY) continue;
            (lastX, lastY) = (x, y);
            // Thin: now and then a pixel of it is hardly seen.
            Marks.Add(new Mark { Picture = dot, X = x, Y = y, Strength = tight > 0.5 ? 0.95 : k % 5 == 3 ? 0.35 : 0.72 });
        }
    }

    // How long a fish is seen to be, in art pixels: the larger ones are not as large as they are.
    static double Seems(AnglingState st) => st.Fish is { } fish ? fish == Fishes.Grandfather ? 34 : 9 + 11 * Math.Sqrt(st.Long / 60) : 10;

    static double Broad(AnglingState st) => st.Fish?.Broad ?? 0.7;

    void Below(AnglingState st, double x, double y, double way, double beats, double much)
    {
        foreach (OpenWater water in Waters)
            if (water.Ready && water.Wet(x, y)) water.Shades.Add(st.Fish is { } fish ? new OpenWater.Shade(x, y, way, Seems(st), Broad(st), beatAt * (3 + 5 * beats), beats, 0.95 * much, art.Fish.Tones(fish).Back, art.Fish.Tones(fish).Side) : new OpenWater.Shade(x, y, way, Seems(st), Broad(st), 0, 0, 0.9 * much));
        if (st.Fish is not { } has) return;
        // Some carry a lamp of their own.
        if (has.Name is "lampfish" or "other-angler" or "lantern-jelly") Lights.Add(new MovingLight { X = x, Y = y, Reach = 2.4, Colour = has.Name == "lampfish" ? LampGlow : has.Name == "other-angler" ? AnglerGlow : JellyGlow, Strength = 0.75 * much });
        // Over one that is rare the water glints, in the colour of how rare it is; and one that hardly anybody has seen lights it.
        if (has.Grade < FishGrade.Rare || has == Fishes.Grandfather) return;
        Rgba tone = Rarity[(int)has.Grade - (int)FishGrade.Rare];
        if (has.Grade == FishGrade.Legend) Lights.Add(new MovingLight { X = x, Y = y, Reach = 4.6, Colour = tone, Strength = 0.7 * much });
        if (beatAt - gleamed is < 0 or > 0.07 && fishChance.Below(4 - (int)has.Grade + (int)FishGrade.Rare) == 0) Gleam(x, y, 11, 7, tone);
    }

    double beatAt;

    // What will bite is seen on its way to the float: from somewhere out in the water, in a curve, slower as it comes near.
    void Comes(GameSession session, AnglingState st, double clock)
    {
        beatAt = clock;
        if (st.Next > Angling.Seen || st.Fish == null) return;
        double u = 1 - Math.Clamp(st.Next / Angling.Seen, 0, 1), far = 58 * Math.Pow(1 - u, 1.5) + 7, from = Hash.Hash2((int)st.ToX, (int)st.ToY, st.Fish.Name.Length + (int)(st.Long * 7)) * Math.Tau, turns = from + 1.9 * (1 - u) * (1 - u);
        double x = st.X + Math.Cos(turns) * far, y = st.Y + 3 + Math.Sin(turns) * far * 0.8, way = Math.Atan2(st.Y + 3 - y, st.X - x) + 0.5 * (1 - u);
        Below(st, x, y, way, 1.2 + 0.8 * (1 - u), Math.Min(1, u * 3));
    }

    // Something is on the line: it runs, thrashes, leaps, or only hangs there.
    void OnTheHook(GameSession session, AnglingState st, double clock)
    {
        beatAt = clock;
        double x = st.X, y = st.Y;
        if (st.Leaping && st.Fish is { } leaps)
        {
            double u = 1 - Math.Clamp(st.Next / Angling.Leap, 0, 1), h = 25 * Math.Sin(Math.PI * u) - 1;
            bool west = st.Side < 0 == (st.ToY < st.BankY);
            Caught(st, x, y, h, -62 + 124 * u, west);
            Hangs(x, y - h, st.Tight, clock);
            if (u < 0.5 && fishChance.Below(3) == 0) Splash(x, y, 1, 10, 10);
            Gauge(st, clock);
            return;
        }
        double dx = st.ToX - st.BankX, dy = st.ToY - st.BankY, way = Math.Atan2(dy, dx);
        bool warns = !st.Fighting && st.Fish != null && st.Next < Angling.Warns;
        if (st.Fighting) way += st.Side * 0.95 + 0.35 * Math.Sin(clock * 17);
        else way += warns ? 0.6 * Math.Sin(clock * 34) : 0.18 * Math.Sin(clock * 5);
        if (st.Fish != null) Below(st, x, y, way, st.Fighting ? 3.2 : warns ? 2.6 : 1.1, 1);
        else Below(st, x, y + 1, way, 0, 0.8);
        // It is felt on the surface: a wake as it runs, and foam where it thrashes.
        if (clock - pressed > (st.Fighting ? 0.07 : 0.22) || clock < pressed)
        {
            pressed = clock;
            Touch(clock, x + fishChance.Between(-3.0, 3.0), y + fishChance.Between(-2.0, 2.0), st.Fighting ? 0.75 : 0.35, st.Fighting ? 4.5 : 3.2);
            if (st.Fighting && fishChance.Below(3) == 0) Splash(x, y, 2, 24, 34);
        }
        Hangs(x, y - 1, st.Tight, clock);
        Gauge(st, clock);
    }

    // The old water shines where he goes: a light about him, and small gleams that he leaves behind and that go out one by one.
    readonly (double X, double Y, double At, Rgba Tone)[] gleams = new (double, double, double, Rgba)[70];
    int nextGleam;
    double gleamed;
    static readonly Rgba OldWater = new(120, 240, 214);

    void Gleams(AnglingState st, double clock)
    {
        double comes = st.Act == AngleAct.Lands ? Math.Clamp((Angling.Meets - st.For) / 0.9, 0, 1) : st.Act == AngleAct.Fights ? 1 : 0.5;
        Lights.Add(new MovingLight { X = st.X, Y = st.Y, Reach = 6.4, Colour = OldWater, Strength = 0.95 * comes });
        if (clock - gleamed > 0.045 || clock < gleamed) Gleam(st.X, st.Y, 20, 13, OldGleam);
    }

    // One more gleam about a place.
    void Gleam(double x, double y, double wide, double high, Rgba tone)
    {
        gleamed = beatAt;
        gleams[nextGleam] = (x + fishChance.Between(-wide, wide), y + fishChance.Between(-high, high), beatAt, tone);
        nextGleam = (nextGleam + 1) % gleams.Length;
    }

    // Those there are.
    void Twinkle(double clock)
    {
        PixelCanvas drop = art.Fish.Bubble(1);
        for (int k = 0; k < gleams.Length; k++)
        {
            (double x, double y, double at, Rgba tone) = gleams[k];
            double age = clock - at;
            if (age is < 0 or > 2.6 || fishing is { } s && s.Angling.WaterAt(x, y) == FishWater.None) continue;
            // It comes up, twinkles, and is gone.
            double much = Math.Min(1, age / 0.3) * (1 - age / 2.6) * (0.7 + 0.3 * Math.Sin(age * 14 + k));
            PixelCanvas picture = k % 6 == 0 && age < 1.2 ? drop : art.Fish.Dot(tone);
            Movers.Add(new Mover { Picture = picture, Glow = picture, Dims = 1 - much, OriginX = 0, OriginY = 0, X = x, Y = y - 4 * age, Depth = y, Order = 2, Id = 7000 + k });
        }
    }

    static readonly Rgba OldGleam = Rgba.Hex("#a8f6e0");
    GameSession? fishing;
    double metAt = -1;

    // Grandfather, had at last: he comes up out of the water once, all of him, and falls back; lies at the bank with his head out of it, and looks at whoever has him; and then he turns and goes home.
    void Meets(AnglingState st, double t, double clock)
    {
        beatAt = clock;
        const double leaps = 0.95, looks = 3.3;
        double dx = st.ToX - st.BankX, dy = st.ToY - st.BankY, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), x = st.BankX + dx / far * 13, y = st.BankY + dy / far * 13;
        bool west = PlayerX < x;
        if (t < leaps)
        {
            double u = t / leaps, h = 34 * Math.Sin(Math.PI * u) - 2;
            Caught(st, x, y, h, -64 + 128 * u, west);
            Hangs(x, y - h - 6, 0.5, clock);
            if (fishChance.Below(2) == 0) Splash(x, y, 1, 12, 8);
            metAt = -1;
            return;
        }
        if (metAt < 0)
        {
            metAt = clock;
            Touch(clock, x, y, 4.2, 13);
            Touch(clock + 0.4, x, y, -1.8, 9);
            Splash(x, y, 34, 60, 96);
        }
        if (t < looks)
        {
            // His head and his back are out of the water, and rise and sink a little as he breathes.
            PixelCanvas him = art.Fish.Tilted(Fishes.Grandfather, -14, west);
            double breath = Math.Sin((t - leaps) * 2.4);
            int seen = 25 + (int)Math.Round(breath);
            PixelCanvas out_ = art.Fish.Above(him, seen, west);
            Movers.Add(new Mover { Picture = out_, OriginX = out_.Width / 2, OriginY = out_.Height, X = x, Y = y + 5, Order = 2, Id = 4991 });
            if (clock - pressed > 0.7)
            {
                pressed = clock;
                Touch(clock, x, y + 3, 0.6, 9);
            }
            Hangs(x + (west ? -12 : 12), y - 9, 0.05, clock);
            return;
        }
        // And home: a shape that goes out into the water and is gone.
        double away = (t - looks) / (Angling.Meets - looks), way = Math.Atan2(dy, dx) + 0.5 * Math.Sin(away * 4);
        Below(st, x + dx / far * 60 * away * away, y + dy / far * 60 * away * away, way, 1.6, 1 - away);
        if (clock - pressed > 0.12)
        {
            pressed = clock;
            Touch(clock, x + dx / far * 60 * away * away, y + dy / far * 60 * away * away, 0.9 * (1 - away), 6);
        }
    }

    // What is out of the water: a fish at a tilt, or some thing.
    void Caught(AnglingState st, double x, double y, double h, double tilt, bool west)
    {
        PixelCanvas picture = st.Fish is { } fish ? art.Fish.Tilted(fish, tilt, west) : art.Item(st.Thing);
        Movers.Add(new Mover { Picture = picture, OriginX = picture.Width / 2, OriginY = picture.Height / 2, X = x, Y = y, H = h, Depth = y + 6, Order = 5, Id = 4991, ShadowWidth = 7 });
    }

    // How tight the line is, over their head while something is on it: green, yellow, red; full, it breaks.
    void Gauge(AnglingState st, double clock)
    {
        PixelCanvas frame = art.Fish.Gauge;
        double shakes = st.Tight > 0.82 ? Math.Round(Math.Sin(clock * 60)) : 0, x = Math.Round(PlayerX) - frame.Width / 2 + shakes, y = Math.Round(RodFeet) + (st.ToY < PlayerY + 4 ? 5 : -46);
        Marks.Add(new Mark { Picture = frame, X = x, Y = y, Strength = 0.95 });
        int full = (int)Math.Round((frame.Width - 4) * Math.Clamp(st.Tight, 0, 1));
        Rgba tone = st.Tight < 0.5 ? Easy : LineTone(st.Tight);
        PixelCanvas dot = art.Fish.Dot(tone), light = art.Fish.Dot(Rgba.Lerp(tone, LineSlack, 110));
        for (int k = 0; k < full; k++)
        {
            Marks.Add(new Mark { Picture = light, X = x + 2 + k, Y = y + 2, Strength = 1 });
            Marks.Add(new Mark { Picture = dot, X = x + 2 + k, Y = y + 3, Strength = 1 });
        }
    }

    static readonly Rgba Easy = Rgba.Hex("#8fd06a");
}
