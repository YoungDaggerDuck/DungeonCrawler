// The spiders as a frame shows them (decision 0268; Scene.Foes.cs is the hub; the hare and the cloud are in Scene.Foes.Sky.cs): which of their poses shows at a moment; the thread one hangs on, comes down and goes up again; the thread a weaver throws, and whoever is on the end of it; her web on the ground;
// rings on the water under one that runs over it; petals.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>How high the roof is over the floor for what hangs under it, in art pixels.</summary>
    const double RoofHigh = 58;

    static readonly Rgba[] SilkTones = [Rgba.Hex("#ffffff"), Rgba.Hex("#d6d6ea"), Rgba.Hex("#a4a6ca")];
    static readonly Rgba[] SpiderBits = [Rgba.Hex("#b88a60"), Rgba.Hex("#8e6246"), Rgba.Hex("#644234")], WeaverBits = [Rgba.Hex("#ecebf4"), Rgba.Hex("#b8b6d0"), Rgba.Hex("#5a7cc4")];
    static readonly Rgba[] BubbleBits = [Rgba.Hex("#e4fbff"), Rgba.Hex("#78c4dc"), Rgba.Hex("#f0a0dc"), Rgba.Hex("#fce898")];
    static readonly Rgba[] PetalRose = [Rgba.Hex("#fcaab8"), Rgba.Hex("#f0789c"), Rgba.Hex("#ffd4d4")], PetalGold = [Rgba.Hex("#fcdc64"), Rgba.Hex("#eebc38"), Rgba.Hex("#fff0a0")], PetalPale = [Rgba.Hex("#fafcff"), Rgba.Hex("#dce0f0"), Rgba.Hex("#bcc0d8")], PetalNight = [Rgba.Hex("#c0a8f0"), Rgba.Hex("#9a7cd8"), Rgba.Hex("#e0d0fc")];

    static Rgba[] BitsOfSpider(ushort kind) => kind switch { Creatures.WhiteWeaver => WeaverBits, Creatures.Skater => BubbleBits, Creatures.PetalSpider => PetalRose, Creatures.PetalSpiderGold => PetalGold, Creatures.PetalSpiderWhite => PetalPale, Creatures.PetalSpiderViolet => PetalNight, _ => SpiderBits };

    // Who was a flower a frame ago, by number: petals fly as one gets up.
    readonly HashSet<int> wereFlowers = [];

    void AddSpider(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between), feet = y + mob.Body.HalfH;
        if (mob.Kind.Hangs && mob.State == MobState.Idle)
        {
            // (It was down here a moment ago, and has lost sight of them: up it goes.)
            double went = mob.StateTime / Climb.Up;
            if (session.Clock > 0.6 && went < 1 && foesWent.ContainsKey(mob.Id)) Hanging(mob, x, feet, RoofHigh * went * went, FoePose.Hides, clock);
            else Dangles(mob, x, feet, clock, 1);
            Glints(session, mob, x, feet - 12, clock);
            return;
        }
        if (mob.State == MobState.Climbs)
        {
            if (t < Climb.Up) Hanging(mob, x, feet, RoofHigh * Math.Pow(Math.Clamp(t / Climb.Up, 0, 1), 2), FoePose.Hides, clock);
            else if (t < Climb.Up + Climb.Away) Dangles(mob, x, feet, clock, Math.Clamp((t - Climb.Up - Climb.Away + Climb.Signs) / 0.2, 0, 1));
            else Hanging(mob, x, feet, RoofHigh * (1 - Math.Pow(Math.Clamp((t - Climb.Up - Climb.Away) / Climb.Down, 0, 1), 2)), FoePose.Other0, clock);
            return;
        }
        bool dying = mob.State == MobState.Dying, waits = mob.Kind.Hides && mob.State == MobState.Idle;
        if (dying && Goes(mob, x, feet, t)) return;
        double rises = mob.Kind.Hides && mob.State == MobState.Chase && mob.Held > 0 && mob.Kind.Rises > 0 ? Math.Clamp(1 - mob.Held / mob.Kind.Rises, 0, 1) : 1;
        if (mob.Kind.Hangs && rises < 1)
        {
            Hanging(mob, x, feet, RoofHigh * (1 - rises * rises), FoePose.Other0, clock);
            return;
        }
        if (waits) wereFlowers.Add(mob.Id);
        else if (wereFlowers.Remove(mob.Id)) Temple.Dust.Burst(x, feet - 4, 9, 40, 60, 0.7, BitsOfSpider(kind), 1, 4);
        if (wereFlowers.Count > 64) wereFlowers.Clear();

        (double way, int shade) = kind switch { Creatures.WhiteWeaver => (25.0, 26), Creatures.Skater => (24.0, 20), Creatures.CaveSpider => (20.0, 20), _ => (15.0, 14) };
        double aside = 0, high = 0;
        FoePose pose;
        if (dying) pose = FoePose.Down0 + Math.Min(3, (int)(t / 0.10));
        else if (waits) pose = FoePose.Hides;
        else if (rises < 1) (pose, aside) = rises < 0.45 ? (FoePose.Hides, (int)(clock * 30) % 2 == 0 ? 0.5 : -0.5) : (FoePose.Stand, 0);
        else if (mob.State == MobState.Attack) (pose, high) = SpiderStrikes(mob, t);
        else if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs || mob.Dazed) pose = FoePose.Hurt;
        else pose = Goes(mob) ? FoeStep(mob, x, y, way) : FoePose.Stand;

        Picture picture = art.Foe(kind).Of(dying || waits ? Heading.South : mob.Heading, pose);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, StruckLeft(mob));
        bool wet = kind == Creatures.Skater && !dying && OnItsWater(session, mob, x, feet);
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x + aside, Y = feet, H = high, Order = 3, Id = mob.Id, ShadowWidth = waits ? 8 : wet ? shade / 2 : shade });
        if (dying) return;
        if (waits) Glints(session, mob, x, feet, clock);
        Stars(mob, x, feet, clock, art.Foe(kind).Top + 2, 8);
        // From her hind part to the ground as she spins.
        if (kind == Creatures.WhiteWeaver && mob.State == MobState.Attack && mob.Blow is { Clouds.Length: > 0 } && t is > 0.16 and < 0.95)
        {
            (double lx, double ly) = mob.LooksAlong;
            double bx = x - lx * 11, by = feet - ly * 8 - 9, sways = Math.Sin(t * 24) * 4;
            Line(bx, by, bx + sways - lx * 2, feet - ly * 6 + 2, 0.6, clock, 1);
        }
        if (mob.State == MobState.Attack && mob.Shoots == "weaver-thread") AddThread(session, mob, x, feet, clock, between);
    }

    // Up in front, and then through the air and down; a run is a slide with its legs laid back, and it rocks as it stops; and while she spins her hind part is up.
    (FoePose Pose, double High) SpiderStrikes(Mob mob, double t)
    {
        if (mob.Shoots.Length > 0) return (t < 0.13 ? FoePose.Ready0 : t < Attack.Aims ? FoePose.Ready : t < Attack.Aims + 0.07 ? FoePose.Strike0 : FoePose.Strike1, 0);
        BlowKind blow = mob.Blow!;
        double since = t - blow.Windup;
        if (blow.Clouds.Length > 0) return (t < 0.14 ? FoePose.Other1 : since < 0.12 ? (int)(t * 9) % 3 == 2 ? FoePose.Other1 : FoePose.Other0 : FoePose.Stand, 0);
        if (since < 0) return (t < 0.12 ? FoePose.Ready0 : FoePose.Ready, 0);
        if (blow.Runs > 0) return Charge.Running(mob) ? ((int)(t * 16) % 2 == 0 ? FoePose.Fly0 : FoePose.Fly1, 0) : since < blow.Runs + 0.30 ? ((int)(since * 14) % 2 == 0 ? FoePose.Other0 : FoePose.Other1, 0) : (FoePose.Stand, 0);
        if (since < blow.Leaps) return (since < blow.Leaps * 0.7 ? FoePose.Strike0 : FoePose.Strike1, 30 * since / blow.Leaps * (1 - since / blow.Leaps));
        return (since < blow.Leaps + 0.16 ? FoePose.Strike1 : since < blow.Leaps + 0.28 ? FoePose.Strike2 : FoePose.Stand, 0);
    }

    // ---- on a thread ----

    // One that is on its thread, so high over the floor.
    void Hanging(Mob mob, double x, double feet, double high, FoePose pose, double clock)
    {
        foesWent[mob.Id] = (x, feet, 0);
        if (high > RoofHigh - 4) return;
        Picture picture = art.Foe(mob.Kind.Id).Of(mob.Heading, high < 4 ? FoePose.Stand : pose);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, StruckLeft(mob));
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet, H = high, Order = 3, Id = mob.Id, ShadowWidth = (int)(20 - 12 * high / RoofHigh) });
        if (high > 3) Thread(x, feet - high - 24, feet - RoofHigh - 26, clock, 1);
    }

    // And only the thread, with whoever is on it out of sight: it sways, and its end is some way over the floor. A small shade on the floor under it.
    void Dangles(Mob mob, double x, double feet, double clock, double there)
    {
        if (there <= 0) return;
        double sways = 1.6 * Math.Sin(clock * 1.3 + mob.Id);
        Thread(x + sways, feet - 24, feet - RoofHigh - 26, clock, there, sways);
        double beads = (clock * 0.45 + mob.Id * 0.31) % 1;
        Temple.Lights.Add(new TempleView.Point(Math.Round(x + sways), Math.Round(feet - 24), SilkTones[0], there, 1, Lit: true));
        // (A light runs down it now and then.)
        if (beads < 0.5) Temple.Lights.Add(new TempleView.Point(Math.Round(x + sways * (1 - beads)), Math.Round(feet - RoofHigh - 20 + (RoofHigh - 6) * beads * 2), SilkTones[0], there, 1, Lit: true));
        Temple.OnFloor.Add(new TempleView.Point(Math.Round(x) - 2, Math.Round(feet), new Rgba(20, 14, 22), 0.28 * there, 4));
        Temple.OnFloor.Add(new TempleView.Point(Math.Round(x) - 3, Math.Round(feet) + 1, new Rgba(20, 14, 22), 0.20 * there, 6));
    }

    // A thread that goes up into the dark: less and less of it is seen.
    void Thread(double x, double from, double to, double clock, double there, double sways = 0)
    {
        int length = (int)(from - to);
        for (int k = 0; k < length; k++)
        {
            double u = k / (double)length, much = (1 - u) * (1 - u) * 0.9 * there;
            if (much > 0.06) Temple.Lights.Add(new TempleView.Point(Math.Round(x - sways * u), Math.Round(from - k), SilkTones[k % 7 == 3 ? 0 : 1], much, 1, Lit: true));
        }
    }

    // A thread between two places, slack by so much, in waves that go along it.
    void Line(double x0, double y0, double x1, double y1, double slack, double clock, double there)
    {
        double dx = x1 - x0, dy = y1 - y0, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 2) return;
        int steps = (int)(far * 1.1);
        for (int k = 0; k <= steps; k++)
        {
            double v = k / (double)steps, wave = slack * Math.Sin(Math.PI * v) * Math.Sin(v * 10 - clock * 22);
            Temple.Lights.Add(new TempleView.Point(Math.Round(x0 + dx * v - dy / far * wave), Math.Round(y0 + dy * v + dx / far * wave), SilkTones[k % 5 == 2 ? 0 : 1], there, 1, Lit: true));
        }
    }

    // ---- the weaver's ----

    // What she has thrown, from her mouth to its end.
    void AddThread(GameSession session, Mob mob, double x, double feet, double clock, double between)
    {
        (double lx, double ly) = mob.LooksAlong;
        double mx = x + lx * 8, my = feet - 7 + ly * 5;
        if (!mob.Strikes.Equals(default) && mob.StateTime < Attack.Aims && mob.StateTime > 0.15)
        {
            // A little of it shows between her forelegs as she winds it.
            double turns = clock * 15;
            for (int k = 0; k < 5; k++) Temple.Lights.Add(new TempleView.Point(Math.Round(mx + Math.Cos(turns + k * 0.5) * 3), Math.Round(my - 4 + Math.Sin(turns + k * 0.5) * 2), SilkTones[k == 0 ? 0 : 1], 1, 1, Lit: true));
        }
    }

    bool AddWebShot(GameSession session, Shot shot, double x, double y, double clock, double between)
    {
        switch (shot.Kind.Name)
        {
            case "weaver-thread":
                double fx = shot.Owner.Body.X, ffeet = shot.Owner.Body.Y + shot.Owner.Body.HalfH;
                Line(fx + shot.DirX * 8, ffeet - 7 + shot.DirY * 5, x, y - 6, 2.2, clock, 1);
                Movers.Add(new Mover { Picture = art.Webs.Ball, OriginX = 3, OriginY = 3, X = x, Y = y, H = 6, Order = 5, Id = shot.Id, ShadowWidth = 4 });
                return true;
            case "silk-ball":
                Movers.Add(new Mover { Picture = art.Webs.Ball, OriginX = 3, OriginY = 3, X = x, Y = y, H = 9, Order = 5, Id = shot.Id, ShadowWidth = 4 });
                for (int k = 1; k < 9; k++) Temple.Lights.Add(new TempleView.Point(Math.Round(x - shot.DirX * k * 2 - shot.DirY * 2 * Math.Sin(clock * 30 - k)), Math.Round(y - 9 - shot.DirY * k * 2 + shot.DirX * 2 * Math.Sin(clock * 30 - k)), SilkTones[1], 1 - k * 0.11, 1, Lit: true));
                return true;
            case "antler":
                PixelCanvas antler = art.Item(Items.Antler);
                Movers.Add(new Mover { Picture = antler, OriginX = antler.Width / 2, OriginY = antler.Height / 2, X = x, Y = y, H = 9, Turn = clock * 21, Order = 5, Id = shot.Id, ShadowWidth = 9 });
                return true;
            case "rain-bottle":
                PixelCanvas bottle = art.Item(Items.RainBottle);
                Movers.Add(new Mover { Picture = bottle, OriginX = bottle.Width / 2, OriginY = bottle.Height / 2, X = x, Y = y, H = shot.HighAt((between - 1) * GameSession.Tick) + 6, Turn = clock * 9, Order = 5, Id = shot.Id, ShadowWidth = 7 });
                return true;
        }
        return false;
    }

    // The player on the end of it: it is tight now, and there is dust under their feet.
    void AddDrawn(Player player, double clock)
    {
        if (player.Going is not { Kind: GoingKind.Drawn } going) return;
        Line(going.AtX, going.AtY + 2, PlayerX, PlayerY - 4, 0.3, clock, 1);
        if (fishChance.Below(2) == 0) Temple.Dust.Burst(PlayerX, PlayerY + player.Body.HalfH, 2, 24, 14, 0.35, PaleDust, 2, 3);
    }

    // Her web where it lies: it grows from its middle, and at its end it is taken apart from its edge.
    void AddWeb(Cloud cloud, double age, double goes, double clock)
    {
        double grown = Math.Clamp(age / 0.5, 0, 1) * (0.25 + 0.75 * goes);
        Temple.OnGround.Add(new TempleView.Laid(art.Webs.Web(cloud.Id, grown), cloud.X, cloud.Y, 0.86 * Math.Min(1, goes * 2)));
        // Somewhere on it a light goes by.
        double u = (clock * 0.5 + cloud.Id * 0.23) % 1, turn = Math.Floor(clock * 0.5 + cloud.Id * 0.23) * 2.4;
        if (grown > 0.9 && u < 0.5) Temple.OnFloor.Add(new TempleView.Point(Math.Round(cloud.X + Math.Cos(turn) * 20 * u * 2), Math.Round(cloud.Y + Math.Sin(turn) * 14 * u * 2), SilkTones[0], 0.9, 1));
    }

    // ---- under the water ----

    /// <summary>How many rows of whoever goes along the bottom of a pond are under the water.</summary>
    const int UnderTo = 12;

    // The bubble about their head, and air that comes up out of it now and then.
    void AddBubble(double x, double y, double clock)
    {
        PixelCanvas bubble = art.Webs.Bubble;
        double sways = Math.Sin(clock * 2.1) > 0 ? 0 : 1;
        Movers.Add(new Mover { Picture = bubble, OriginX = bubble.Width / 2, OriginY = bubble.Height / 2, X = x, Y = y, H = 20 + sways, Depth = y + 0.3, Order = WorldRenderer.PlayerOrder, Id = 7_760_000 });
        if (fishChance.Below(24) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-5.0, 5.0), Y = y, H = 30, VH = 14, Weight = 0, Lasts = 0.6, Colour = BubbleBits[fishChance.Below(2)], Size = fishChance.Below(3) == 0 ? 2 : 1 });
    }

    // ---- over the water ----

    // Whether it stands on water; and then rings go out from under its feet.
    bool OnItsWater(GameSession session, Mob mob, double x, double feet)
    {
        ushort ground = session.World.GetTile(TileLayer.Ground, Num.FloorToInt(x / World.TS), Num.FloorToInt((feet - 2) / World.TS));
        if (!Tiles.IsEdge[ground] && !Tiles.IsWade[ground]) return false;
        bool runs = Charge.Running(mob);
        if (session.TickNo % (runs ? 3 : Goes(mob) ? 9 : 40) == 0)
        {
            foreach (OpenWater water in Waters) if (water.Wet(x, feet)) water.Surface?.Press(x + fishChance.Between(-9.0, 9.0), feet - fishChance.Between(0.0, 5.0), 1.3, 2.4);
            if (runs) Temple.Dust.Burst(x, feet, 3, 34, 40, 0.35, SeaDrops, 1, 3);
        }
        return true;
    }
}
