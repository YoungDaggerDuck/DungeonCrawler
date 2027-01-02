// The living plants as a frame shows them (decision 0266; Scene.Foes.cs is the hub): which of their poses shows at a moment; a snapper's head on its vine; the spores that hang in the air and the pools that lie on the ground; roots that come up in a row; what flies from a cactus and from a pitcher; and what is seen of somebody who stands still with a flower of the one or the leaves of a rootling about them. All of it is read from the session: nothing is kept here.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba StoolieLight = new(112, 232, 216), SapLight = new(184, 104, 255);
    static readonly Rgba[] EarthBits = [Rgba.Hex("#9c7656"), Rgba.Hex("#7c5840"), Rgba.Hex("#5e4030")];
    static readonly Rgba[] CactusBits = [Rgba.Hex("#aedc84"), Rgba.Hex("#46945a"), Rgba.Hex("#ffa8b4"), Rgba.Hex("#fffbe0")], SnapperBits = [Rgba.Hex("#dcf080"), Rgba.Hex("#78ae48"), Rgba.Hex("#d44450"), Rgba.Hex("#fffbe0")];
    static readonly Rgba[] CapBits = [Rgba.Hex("#e8623c"), Rgba.Hex("#fff0dc"), Rgba.Hex("#e4c89c")], GlowBits = [Rgba.Hex("#8cf0e0"), Rgba.Hex("#4cc4bc"), Rgba.Hex("#e0fff8")], RootlingBits = [Rgba.Hex("#7cc84c"), Rgba.Hex("#317c38"), Rgba.Hex("#e8d8d0")];
    static readonly Rgba[] BarkBits = [Rgba.Hex("#d8ae6c"), Rgba.Hex("#926434"), Rgba.Hex("#6c4426"), Rgba.Hex("#7cc84c")], SapBits = [Rgba.Hex("#cd8cfa"), Rgba.Hex("#a24ee2"), Rgba.Hex("#7430b8"), Rgba.Hex("#f8e4ff")];
    static readonly Rgba[] SporeBits = [Rgba.Hex("#fbe8b8"), Rgba.Hex("#e8c684"), Rgba.Hex("#cc9c58")], ThornBits = [Rgba.Hex("#fffbe0"), Rgba.Hex("#e4d49c")];

    void AttachPlants(GameSession session)
    {
        session.Flight.CameDown += splash =>
        {
            if (splash.Kind.Name is not ("pitcher-orb" or "own-sap")) return;
            Temple.Dust.Burst(splash.X, splash.Y, 20, 74, 78, 0.5, SapBits, 2, 4);
            flares.Add(new Flare(splash.X, splash.Y, session.Clock, 0.25, 2.6, SapLight));
        };
        session.Flight.Met += (shot, _) =>
        {
            if (shot.Kind.Name is "cactus-thorns" or "needles") Temple.Dust.Burst(shot.X, shot.Y - 7, 3, 36, 40, 0.3, ThornBits, 1, 1);
        };
    }

    // How far each goes with a whole walk, in art pixels, and how broad a shade it throws.
    static (double Way, int Shade) PlantGait(ushort kind) => kind switch
    {
        Creatures.Stoolie => (15, 15), Creatures.StoolieSmall => (12, 11), Creatures.StoolieGlow => (11, 10), Creatures.Rootling or Creatures.RootlingCarrot or Creatures.RootlingBeet => (15, 9),
        Creatures.Stumper or Creatures.StumperBirch or Creatures.StumperBurnt => (17, 24), Creatures.Pitcher => (10, 17), Creatures.CactusBarrel => (10, 15), _ => (10, 14),
    };

    void AddPlant(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        if (kind == Creatures.Snapper)
        {
            AddSnapper(mob, between, clock, t);
            return;
        }
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between), feet = y + mob.Body.HalfH;
        bool dying = mob.State == MobState.Dying, waits = mob.Kind.Hides && mob.State == MobState.Idle;
        if (dying && Goes(mob, x, feet, t)) return;
        (double way, int shade) = PlantGait(kind);
        double rises = mob.Kind.Hides && mob.State is MobState.Chase or MobState.Flees && mob.Held > 0 && mob.Kind.Rises > 0 ? Math.Clamp(1 - mob.Held / mob.Kind.Rises, 0, 1) : 1, aside = 0, high = 0;
        double trembles = (int)(clock * 30) % 2 == 0 ? 0.5 : -0.5;
        FoePose pose;
        if (dying) pose = FoePose.Down0 + Math.Min(3, (int)(t / 0.10));
        else if (waits) pose = FoePose.Hides;
        else if (rises < 1)
        {
            if (kind is Creatures.Rootling or Creatures.RootlingCarrot or Creatures.RootlingBeet)
            {
                // Out it comes, both arms up, and bawls, hopping on the spot.
                pose = rises < 0.16 ? FoePose.Hides : FoePose.Ready;
                high = rises < 0.16 ? 0 : 4.5 * Math.Abs(Math.Sin(Math.PI * 3 * (rises - 0.16) / 0.84));
                if (rises is > 0.10 and < 0.30 && fishChance.Below(2) == 0) Temple.Dust.Burst(x, feet, 2, 30, 40, 0.4, EarthBits, 1, 3);
            }
            else
            {
                // It trembles, and opens its eyes; a stump tears its roots out of the ground first.
                pose = rises < 0.55 ? FoePose.Hides : FoePose.Stand;
                aside = rises < 0.75 ? trembles : 0;
                if (shade > 20 && rises < 0.7 && fishChance.Below(3) == 0) Temple.Dust.Burst(x + fishChance.Between(-9.0, 9.0), feet, 2, 26, 40, 0.5, EarthBits, 1, 3);
            }
        }
        else if (mob.State == MobState.Attack)
        {
            pose = PlantStrikes(mob, t);
            double ready = mob.Shoots.Length > 0 ? mob.AimsFor : mob.Blow!.Windup;
            // What is about to let go trembles with it.
            if (t < ready && t > ready - 0.32 && shade < 20) aside = trembles;
        }
        else if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs || mob.Dazed) pose = FoePose.Hurt;
        else pose = Goes(mob) ? FoeStep(mob, x, y, way) : FoePose.Stand;

        Picture picture = art.Foe(kind).Of(dying || waits ? Heading.South : mob.Heading, pose);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, StruckLeft(mob));
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x + aside, Y = feet, H = high, Order = 3, Id = mob.Id, ShadowWidth = waits && shade < 10 ? 0 : shade });
        if (dying) return;
        if (waits) Glints(session, mob, x, feet, clock);
        Stars(mob, x, feet, clock, art.Foe(kind).Top + 2, 8);
        if (kind == Creatures.StoolieGlow) Lights.Add(new MovingLight { X = x, Y = feet - 6, Reach = 3.2, Colour = StoolieLight, Strength = 0.72 + 0.05 * Math.Sin(clock * 2.3 + mob.Id) });
        if (kind == Creatures.Pitcher) Lights.Add(new MovingLight { X = x, Y = feet - 4, Reach = mob.State == MobState.Attack && t < mob.AimsFor ? 1.6 + 1.2 * t / mob.AimsFor : 1.6, Colour = SapLight, Strength = 0.5 });
        if (kind == Creatures.StumperBurnt && fishChance.Below(40) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-5.0, 5.0), Y = feet, H = fishChance.Between(6.0, 18.0), VH = 14, Lasts = 0.8, Colour = BatSparks[fishChance.Below(3)], Size = 1, Weight = -4, Shines = true });
        if (mob.State == MobState.Flees && Goes(mob) && fishChance.Below(5) == 0) Temple.Dust.Burst(x, feet, 1, 18, 12, 0.35, PaleDust, 2, 3);
    }

    // It makes ready for as long as its kind does, lets go, and is itself again.
    static FoePose PlantStrikes(Mob mob, double t)
    {
        bool shoots = mob.Shoots.Length > 0;
        double ready = shoots ? mob.AimsFor : mob.Blow!.Windup, lands = shoots ? 0 : mob.Blow!.LandsAt, since = t - ready;
        if (since < 0) return t < (ready > 0.9 ? 0.28 : 0.12) ? FoePose.Ready0 : FoePose.Ready;
        return since < Math.Max(0.04, lands * 0.7) ? FoePose.Strike0 : since < lands + 0.16 ? FoePose.Strike1 : since < lands + 0.28 ? FoePose.Strike2 : FoePose.Stand;
    }

    // ---- the snapper ----

    // How high over the ground the end of its neck is, and its head as it goes out.
    const double NeckHigh = 9, HeadHigh = 6;

    void AddSnapper(Mob mob, double between, double clock, double t)
    {
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), feet = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH, rx = mob.Root.X, ry = mob.Root.Y + mob.Body.HalfH;
        bool dying = mob.State == MobState.Dying;
        if (dying && Goes(mob, rx, ry, t)) return;
        FoePictures plant = art.Foe(Creatures.Snapper), heads = art.FoeCalled("snapper-head");
        double struck = StruckLeft(mob);
        bool bites = mob.State == MobState.Attack && mob.Blow is { } blow && t >= blow.Windup;
        void Stands(FoePictures of, FoePose pose, double atX, double atY, double high, int shade, int id)
        {
            Picture picture = of.Of(dying ? Heading.South : mob.Heading, pose);
            (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, struck);
            Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = atX, Y = atY, H = high, Order = 3, Id = id, ShadowWidth = shade });
        }
        if (dying || mob.IsHome && !bites)
        {
            FoePose pose = dying ? FoePose.Down0 + Math.Min(3, (int)(t / 0.10)) : mob.State == MobState.Attack ? t < 0.10 ? FoePose.Ready0 : FoePose.Ready : mob.State == MobState.Stagger ? FoePose.Hurt
                : mob.State == MobState.Chase && mob.Rest > 0.1 && (int)(clock * 2.2 + mob.Id) % 3 == 0 ? FoePose.Strike2 : FoePose.Stand;
            Stands(plant, pose, rx, ry, 0, 19, mob.Id);
            return;
        }
        // Its leaves stay where they are; its head is out.
        Stands(plant, FoePose.Empty, rx, ry, 0, 19, 7_730_000 + mob.Id * 40);
        bool runs = Charge.Running(mob);
        (double lx, double ly) = bites ? mob.Strikes : mob.LooksAlong;
        double ex = x - lx * 6, ey = feet - ly * 5, dx = ex - rx, dy = ey - ry, far = Math.Sqrt(dx * dx + dy * dy), taut = runs ? 1 : Math.Clamp(far / (mob.Kind.Tether * World.TS), 0, 1);
        int beads = Math.Clamp((int)(far / 2.4), 3, 24);
        for (int k = 0; k <= beads; k++)
        {
            double u = k / (double)beads, bow = 4 * u * (1 - u), wave = Math.Sin(u * 7 - clock * 9) * 1.8 * (1 - taut) * bow;
            double vx = rx + dx * u + (far > 1 ? -dy / far : 0) * wave, vy = ry + dy * u + (far > 1 ? dx / far : 0) * wave, high = Num.Lerp(NeckHigh, HeadHigh + 2, u) + (runs ? 2 : -5 * (1 - taut)) * bow;
            Movers.Add(new Mover { Picture = art.Green.Vine, OriginX = 2, OriginY = 2, X = vx, Y = vy, H = Math.Max(1, high), Order = 3, Id = 7_730_001 + mob.Id * 40 + k });
            if (k % 5 == 3) Movers.Add(new Mover { Picture = art.Green.VineLeaf[k / 5 & 1], OriginX = (k / 5 & 1) == 0 ? 5 : 0, OriginY = 3, X = vx, Y = vy + 0.1, H = Math.Max(1, high) + 1, Order = 3, Id = 7_730_027 + mob.Id * 40 + k / 5 });
        }
        Stands(heads, mob.State == MobState.Stagger ? FoePose.Hurt : runs ? FoePose.Strike0 : bites ? FoePose.Strike1 : FoePose.Stand, x, feet, HeadHigh, 11, mob.Id);
    }

    // ---- what comes up, hangs in the air, lies there ----

    // One after another along its way: the ground lifts, a root comes up through it, stands, and goes back.
    void AddRoots(FeatAt f, double since)
    {
        FoePictures roots = art.FoeCalled("stump-root");
        for (int k = 0; k < f.Steps; k++)
        {
            double t = since - k * f.Of.Each, up = f.Of.Strikes, stands = t - up;
            if (t < 0 || stands >= 0.52) continue;
            int at = stands < 0 ? t < up * 0.4 ? 0 : t < up * 0.72 ? 1 : 2 : stands < 0.32 ? 3 : stands < 0.40 ? 2 : stands < 0.46 ? 1 : 0;
            (double x, double y) = f.At(f.Of.Row[k] * World.TS);
            Picture root = roots.Of(Heading.South, FoePose.Down0 + at);
            Movers.Add(new Mover { Picture = root.Colour, OriginX = root.OriginX, OriginY = root.OriginY, X = x, Y = y + 5, Order = 3, Id = 7_740_000 + f.Id * 16 + k, ShadowWidth = at >= 2 ? 8 : 0 });
        }
    }

    void AddClouds(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        for (int i = 0; i < session.Clouds.All.Count; i++)
        {
            Cloud cloud = session.Clouds.All[i];
            double age = Math.Max(0, cloud.Age + (between - 1) * GameSession.Tick), left = cloud.Kind.Lasts - age, goes = Math.Clamp(left / cloud.Kind.Thins, 0, 1);
            if (cloud.Kind.Rains) AddRainCloud(cloud, age, goes, clock);
            else if (cloud.Kind.Name == "web") AddWeb(cloud, age, goes, clock);
            else if (cloud.Kind.Name is "cold-fire" or "cold-trail") ColdFire(cloud, age, goes, clock);
            else if (cloud.Kind.Lies) Lies(cloud, age, goes, clock);
            else Hangs(cloud, age, goes, clock);
        }
        AddStill(session, between, clock);
        AddDrawn(session.Player, clock);
    }

    // A pool: it runs out flat, bubbles, and dries up from its edge.
    void Lies(Cloud cloud, double age, double goes, double clock)
    {
        double wide = cloud.Kind.ReachAt(age) * World.TS * (0.55 + 0.45 * goes);
        PixelCanvas pool = art.Green.Pool(wide, (int)(clock * 5 + cloud.Id));
        Temple.OnGround.Add(new TempleView.Laid(pool, cloud.X, cloud.Y, 0.96));
        Lights.Add(new MovingLight { X = cloud.X, Y = cloud.Y, Reach = 1.2 + wide / World.TS, Colour = SapLight, Strength = 0.2 * goes });
        if (fishChance.Below(9) == 0) Temple.Dust.Add(new Dust.Speck { X = cloud.X + fishChance.Between(-0.7, 0.7) * wide, Y = cloud.Y + fishChance.Between(-0.5, 0.5) * wide, H = 1, VH = 16, Lasts = 0.5, Colour = SapBits[fishChance.Below(4)], Size = 1, Weight = 6 });
    }

    static readonly Rgba[] OwnSpores = [Rgba.Hex("#c8fff2"), Rgba.Hex("#6fd8d2"), Rgba.Hex("#8f7be0")], ShotSpores = [Rgba.Hex("#f4dcff"), Rgba.Hex("#b488e6"), Rgba.Hex("#7fe0c8")];

    // Spores: rounds of them that go out from the middle, each to a place of its own, and hang there; and single ones between them.
    void Hangs(Cloud cloud, double age, double goes, double clock)
    {
        const int Single = 34;
        // (Those out of the satchel, decision 0283, are the Underglow's own, and fewer: a small cloud of so many would be a clot.)
        // (And those out of a bullet, decision 0285, are violet, as what was ground for them is.)
        bool own_ = cloud.Kind.Name is "own-spores" or "shot-spores";
        Rgba[] tones = cloud.Kind.Name == "shot-spores" ? ShotSpores : OwnSpores;
        int Puffs = own_ ? 9 : 16;
        double reach = cloud.Kind.ReachAt(age) * World.TS, grows = Math.Clamp(age / 0.28, 0.25, 1);
        for (int k = 0; k < Puffs; k++)
        {
            double turn = k * 2.399963 + cloud.Id, far = Math.Sqrt((k + 0.4) / Puffs) * reach * 0.93, own = Engine.Hash.Hash2(cloud.Id, k, 0x5B0E);
            double px = cloud.X + Math.Cos(turn) * far + 1.2 * Math.Sin(clock * 2.1 + k), py = cloud.Y + Math.Sin(turn) * far * 0.8, high = 5 + 5 * own + 3 * age + 1.2 * Math.Sin(clock * 1.7 + 2 * k);
            int size = (int)Math.Round((1.8 + 2.3 * own) * grows * Math.Clamp(goes * 1.5 - 0.5 * own, 0, 1));
            if (size > 0) Temple.Soft.Add(new TempleView.Laid(own_ ? art.Tinted(art.Green.Puff(size, k), tones[1], 0.72) : art.Green.Puff(size, k), Math.Round(px), Math.Round(py - high), 0.60));
        }
        for (int k = 0; k < Single; k++)
        {
            double own = Engine.Hash.Hash2(cloud.Id, k, 0x5B0F), turn = own * 2 * Math.PI, far = (0.25 + 0.85 * Engine.Hash.Hash2(k, cloud.Id, 0x5B10)) * reach;
            if (goes < own) continue;
            Temple.Lights.Add(new TempleView.Point(cloud.X + Math.Cos(turn + clock * 0.3) * far, cloud.Y + Math.Sin(turn + clock * 0.3) * far * 0.8 - 4 - 9 * own - 5 * age, (own_ ? tones : SporeBits)[k % 3], 0.9, 1, Lit: !own_));
        }
    }

    // ---- what flies ----

    bool AddPlantShot(GameSession session, Shot shot, double x, double y, double clock, double between)
    {
        switch (shot.Kind.Name)
        {
            case "cactus-thorns" or "needles":
                (int way, double turn) = Tilt(shot.DirX, shot.DirY);
                PixelCanvas thorn = art.Green.Thorn(way);
                (double asideX, double asideUp) = shot.Owner == session.Player ? FromTheBow(session.Player, shot, between) : (0, 0);
                Movers.Add(new Mover { Picture = thorn, OriginX = thorn.Width / 2, OriginY = thorn.Height / 2, X = x + asideX, Y = y, H = ArrowHigh + asideUp, Turn = turn, Order = 5, Id = shot.Id, ShadowWidth = 3 });
                return true;
            case "pitcher-orb" or "own-sap":
                // (A pitcher's leaves it at its lip, which is well over the ground.)
                double more = (between - 1) * GameSession.Tick, u = Math.Clamp((shot.LeapFor + more) / shot.LeapLasts, 0, 1), high = shot.HighAt(more) + (shot.Owner == session.Player ? 8 : 20) * (1 - u) + 3;
                Picture orb = art.Green.Orb((int)Math.Floor(clock * 12 + shot.Id));
                Movers.Add(new Mover { Picture = orb.Colour, Glow = orb.Glow, OriginX = orb.OriginX, OriginY = orb.OriginY, X = x, Y = y, H = high, Order = 5, Id = shot.Id, ShadowWidth = 7 });
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 1.8, Colour = SapLight, Strength = 0.55 });
                if (fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-2.0, 2.0), Y = y, H = high - 3, Lasts = 0.4, Colour = SapBits[fishChance.Below(3)], Size = fishChance.Below(3) == 0 ? 2 : 1, Weight = 90 });
                return true;
        }
        return false;
    }

    // ---- whoever stands still ----

    // With the flower of a cactus about them thorns stand out from somebody; and under a rootling's cap they are leaves.
    void AddStill(GameSession session, double between, double clock)
    {
        Player p = session.Player;
        if (p.Braced)
        {
            double out_ = Math.Clamp((p.StillFor - Player.BracesAfter) / 0.12, 0, 1);
            ReadOnlySpan<(int X, int Y, int WayX, int WayY)> thorns = [(-7, -5, -1, 0), (7, -5, 1, 0), (-8, -12, -1, 0), (8, -12, 1, 0), (-7, -20, -1, -1), (7, -20, 1, -1), (-5, -1, -1, 1), (5, -1, 1, 1)];
            foreach ((int ax, int ay, int wx, int wy) in thorns)
                for (int k = 0; k < 1 + (int)Math.Round(2 * out_); k++) Temple.Lights.Add(new TempleView.Point(Math.Round(PlayerX) + ax + k * wx, Math.Round(PlayerY + p.Body.HalfH) + ay + k * wy, ThornBits[k == 0 ? 1 : 0], 1, 1, Lit: true));
        }
        if (!p.Leafy) return;
        Picture leaves = art.FoeCalled("leaf-hat").Of(Heading.South, FoePose.Stand);
        double settles = Math.Clamp((p.StillFor - Player.LeafsAfter) / 0.16, 0, 1);
        if (settles < 1 && fishChance.Below(2) == 0) Temple.Dust.Burst(PlayerX, PlayerY + p.Body.HalfH - 20, 1, 26, 20, 0.4, RootlingBits, 1, 4);
        Movers.Add(new Mover { Picture = leaves.Colour, OriginX = leaves.OriginX, OriginY = leaves.OriginY, X = PlayerX, Y = PlayerY + p.Body.HalfH + 0.4, H = 17 + 5 * (1 - settles) + 0.5 * Math.Sin(clock * 2.2), Order = 4, Id = 7_750_000 });
    }
}
