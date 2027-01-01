// The five ghosts (decision 0274; Scene.Foes.cs is the hub). One sees through them a little, and they have some light of their own, so that they are seen in the dark; in rock, which they go through, they are a glimmer in it; and when they go they go up, and there is less and less of them. What each does beside that is seen here too: a candle, petals that fall,
// a cry that runs out over the floor in rings, a spade and what comes up where it went in. All of it is read from the creature and the clock.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] MistBits_ = [Rgba.Hex("#fafff6"), Rgba.Hex("#dcf4e6"), Rgba.Hex("#8cc2c0")], LinenMotes = [Rgba.Hex("#fffdf0"), Rgba.Hex("#e8e0cc"), Rgba.Hex("#cdc5bc")], LadyBits = [Rgba.Hex("#ffffff"), Rgba.Hex("#e8dcf8"), Rgba.Hex("#a492d2")], DaisyBits = [Rgba.Hex("#ffffff"), Rgba.Hex("#f8f6f0"), Rgba.Hex("#fcc84a")], GraveEarth = [Rgba.Hex("#a08a7e"), Rgba.Hex("#826c68"), Rgba.Hex("#50424e")];
    static readonly Rgba MistLight = new(150, 226, 214), LinenLight = new(226, 222, 200), LadyLight = new(196, 180, 255);

    static Rgba[] BitsOf(ushort kind) => kind switch { Creatures.Ghost => LinenMotes, Creatures.GreyLady => LadyBits, Creatures.LittleGhost => DaisyBits, _ => MistBits_ };

    void AddGhost(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick, tick = session.TickNo;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between), feet = y + mob.Body.HalfH, fast = Speed(mob);
        bool dying = mob.State == MobState.Dying, inRock = mob.Airborne && !dying, sheet = kind == Creatures.Ghost, little = kind == Creatures.LittleGhost, asleep = mob.Kind.LetsBe && mob.Health >= mob.MaxHealth;
        double high = 1.8 + 1.8 * Math.Sin(clock * 2.0 + mob.Id * 1.7), clear = sheet || little ? 0.10 : 0.20, glows = 0.42;
        FoePose pose;
        if (dying)
        {
            // It may go: up, and there is less and less of it.
            double u = Math.Clamp(t / mob.Kind.GoesIn, 0, 1);
            (pose, clear, high) = (FoePose.Hurt, Num.Lerp(clear, 1, u), high + 22 * u * u);
            if (fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-8.0, 8.0), Y = feet, H = high + fishChance.Between(4.0, 24.0), VX = fishChance.Between(-9.0, 9.0), VH = fishChance.Between(12.0, 34.0), Lasts = 0.7, Colour = BitsOf(kind)[fishChance.Below(3)], Size = fishChance.Below(4) == 0 ? 2 : 1, Shines = true });
            if (u > 0.96) return;
        }
        else if (mob.State == MobState.Attack)
        {
            pose = StrikePose(mob, t);
            if (mob.Blow is { } blow)
            {
                double since = t - blow.Windup;
                if (blow.Drives == Feat.BoneHands)
                {
                    // In with the spade, a foot on it that he has not got, and up with what is on it.
                    pose = since < 0 ? t < 0.16 ? FoePose.Ready0 : FoePose.Ready : since < 0.24 ? FoePose.Other0 : since < 0.52 ? FoePose.Other1 : FoePose.Stand;
                    if (since is > 0.20 and < 0.30) for (int k = 0; k < 3; k++) Temple.Dust.Add(new Dust.Speck { X = x + 7 * mob.Strikes.X + fishChance.Between(-4.0, 4.0), Y = feet + 4 * mob.Strikes.Y, H = 3, VX = -40 * mob.Strikes.X + fishChance.Between(-26.0, 26.0), VH = fishChance.Between(60.0, 120.0), Weight = 300, Lasts = 0.7, Colour = GraveEarth[fishChance.Below(3)], Size = 1 + fishChance.Below(2) });
                }
                else if (blow.Round) Wails(x, feet, since - blow.LandsAt + 0.10, blow.Radius * World.TS, t / blow.Windup, mob.Id);
                else if (kind == Creatures.Gravedigger) Crescent(x + 5 * mob.Strikes.X, feet - 9 + 4 * mob.Strikes.Y, mob.Strikes.X, mob.Strikes.Y, 20, 1.1, since - blow.LandsAt + 0.05, 0.22, SweepMist, 4);
                else if (kind == Creatures.Sleepwalker) Crescent(x + 4 * mob.Strikes.X, feet - 9 + 3 * mob.Strikes.Y, mob.Strikes.X, mob.Strikes.Y, 17, 1.1, since - blow.LandsAt + 0.05, 0.22, SweepFlame, 4);
                // Whoever goes through somebody leaves likenesses of themselves behind, each fainter.
                if (Charge.Running(mob))
                {
                    Picture was = art.Foe(kind).Of(mob.Heading, pose, mob.Upward);
                    for (int k = 1; k <= 3; k++) Movers.Add(new Mover { Picture = was.Colour, Glow = was.Colour, Dims = 0.5, Clear = (float)(0.40 + 0.17 * k), OriginX = was.OriginX, OriginY = was.OriginY, X = x - mob.Strikes.X * 8 * k, Y = feet - mob.Strikes.Y * 8 * k, H = high, Order = 3, Id = 7_762_000 + mob.Id * 4 + k });
                }
            }
        }
        else if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs || mob.Dazed) pose = FoePose.Hurt;
        else if (mob.Does == Ploy.Jeers)
        {
            pose = (int)(clock * 6) % 2 == 0 ? FoePose.Laugh0 : FoePose.Laugh1;
            high += 2.6 * Math.Abs(Math.Sin(clock * 9.4));
        }
        // (He hovers with his eyes shut for as long as nobody has woken him, whichever way he goes.)
        else if (fast > 12 && !asleep) pose = FoePose.Walk0 + (int)Math.Floor(clock * 6 + mob.Id * 0.4) % 4;
        else pose = FoePose.Fly0 + (int)Math.Floor(clock * 3.0 + mob.Id * 0.4) % 3;
        if (kind == Creatures.Sleepwalker && !asleep && pose is FoePose.Fly0 or FoePose.Fly1 or FoePose.Fly2) pose = kind == Creatures.Sleepwalker ? FoePose.Stand : pose;

        // In rock it is a glimmer, over the rock that is before it.
        if (inRock) (clear, glows) = (0.66 + 0.06 * Math.Sin(clock * 5 + mob.Id), 0.1);
        FoePictures own = art.Foe(kind);
        Picture picture = own.Of(mob.Heading, pose, mob.Upward);
        double struck = StruckLeft(mob);
        PixelCanvas colour = Struck(picture.Colour, picture.Glow, struck).Colour;
        Mover it = new() { Picture = colour, Glow = colour, Dims = glows, Clear = (float)clear, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet, H = high, Depth = inRock ? feet + 600 : 0, Order = 3, Id = mob.Id, ShadowWidth = inRock || dying ? 0 : little ? 9 : 12 };
        Movers.Add(it);
        // (What of it gives light is never dimmed: two eyes, and a candle.)
        if (picture.Glow != null && struck <= 0 && !dying) Movers.Add(it with { Picture = picture.Glow, Glow = picture.Glow, Dims = 0, Clear = inRock ? 0.3f : 0.01f, ShadowWidth = 0, Depth = it.Depth == 0 ? feet + 0.05 : it.Depth, Id = 7_763_000 + mob.Id });
        if (dying) return;

        switch (kind)
        {
            case Creatures.Sleepwalker:
                // His candle is most of what one sees of him.
                double cx = x + (mob.Heading switch { Heading.East => 12, Heading.West => -6, Heading.North => -9, _ => 8 });
                Lights.Add(new MovingLight { X = cx, Y = feet - 8, Reach = asleep ? 3.6 : 4.2, Colour = FlameLight, Strength = 0.72 + 0.06 * Math.Sin(clock * 11 + mob.Id) });
                if (tick % 7 == 0) Temple.Dust.Add(new Dust.Speck { X = cx + fishChance.Between(-1.0, 1.0), Y = feet, H = high + 25, VH = 20, VX = fishChance.Between(-4.0, 4.0), Lasts = 0.5, Colour = ColdFlames[fishChance.Below(3)], Shines = true });
                break;
            case Creatures.GreyLady:
                Lights.Add(new MovingLight { X = x, Y = feet - 8, Reach = 2.8, Colour = LadyLight, Strength = 0.42 });
                // Petals out of her wreath, and they are gone before they are down.
                if (tick % 11 == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-9.0, 9.0), Y = feet, H = high + fishChance.Between(16.0, 30.0), VX = fishChance.Between(-5.0, 5.0), VH = -12, Lasts = fishChance.Between(1.0, 1.7), Colour = LadyBits[fishChance.Below(3)], Size = 1 + fishChance.Below(2), Shines = true });
                break;
            case Creatures.LittleGhost:
                Lights.Add(new MovingLight { X = x, Y = feet - 6, Reach = 2.2, Colour = LinenLight, Strength = 0.36 });
                if (fast > 40 && tick % 4 == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-5.0, 5.0), Y = feet, H = high + 15, VX = fishChance.Between(-12.0, 12.0), VH = 6, Weight = 46, Lasts = 0.8, Colour = DaisyBits[fishChance.Below(3)], Size = 1 + fishChance.Below(2) });
                break;
            default:
                Lights.Add(new MovingLight { X = x, Y = feet - 8, Reach = 2.5, Colour = sheet ? LinenLight : MistLight, Strength = inRock ? 0.26 : 0.40 });
                break;
        }
        // And some of each stays behind it, for a moment.
        if (!inRock && tick % (fast > 30 ? 3 : 8) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-7.0, 7.0), Y = feet, H = high + fishChance.Between(0.0, 10.0), VX = fishChance.Between(-4.0, 4.0), VH = fishChance.Between(3.0, 11.0), Lasts = fishChance.Between(0.5, 1.0), Colour = BitsOf(kind)[fishChance.Below(3)], Shines = fishChance.Below(2) == 0 });
        Stars(mob, x, feet, clock, own.Top + 3, 8);
    }

    static readonly Rgba[] SweepMist = [Rgba.Hex("#fafff6"), Rgba.Hex("#a8ccd0"), Rgba.Hex("#629ca4")], SweepFlame = [Rgba.Hex("#f2feff"), Rgba.Hex("#98e6fd"), Rgba.Hex("#3a92e8")];

    // Her cry: as she draws breath what is about her goes to her; then it runs out in three rings, as far as it is heard.
    void Wails(double x, double feet, double since, double wide, double draws, int id)
    {
        if (since < 0)
        {
            double at = fishChance.Between(0.0, 6.28), out_ = fishChance.Between(0.5, 1.0) * wide * (1.1 - 0.5 * draws);
            for (int k = 0; k < 2; k++, at += 2.4) Temple.Dust.Add(new Dust.Speck { X = x + out_ * Math.Cos(at), Y = feet + 0.66 * out_ * Math.Sin(at), H = 6, VX = -1.9 * out_ * Math.Cos(at), VY = -1.3 * out_ * Math.Sin(at), VH = 10, Lasts = 0.5, Colour = LadyBits[fishChance.Below(3)], Shines = true });
            Marked(x, feet - 2, wide, 0.75 * Math.Clamp(draws, 0, 1));
            return;
        }
        for (int k = 0; k < 3; k++)
        {
            double u = (since - 0.10 * k) / 0.46;
            if (u is > 0 and < 1) RingOut(x, feet - 2, wide * (0.12 + 0.95 * Math.Sqrt(u)), (1 - u) * (0.95 - 0.2 * k), LadyBits[k], k == 0 ? 2 : 1);
        }
    }

    // Hands of bone, one after another, up through the ground: the ground lifts, the tips of the fingers, all of it; it shuts on whoever is there, and goes back.
    void AddHands(FeatAt f, double since)
    {
        FoePictures hands = art.FoeCalled("bone-hand");
        for (int k = 0; k < f.Steps; k++)
        {
            double t = since - k * f.Of.Each, up = f.Of.Strikes, stands = t - up;
            if (t < 0 || stands >= 0.66) continue;
            int at = stands < 0 ? t < up * 0.35 ? 0 : t < up * 0.72 ? 1 : 2 : stands < 0.06 ? 2 : stands < 0.40 ? 3 : stands < 0.50 ? 1 : 0;
            (double x, double y) = f.At(f.Of.Row[k] * World.TS);
            Picture hand = hands.Of(Heading.South, FoePose.Down0 + at);
            Movers.Add(new Mover { Picture = hand.Colour, OriginX = hand.OriginX, OriginY = hand.OriginY, X = x, Y = y + 5, Order = 3, Id = 7_745_000 + f.Id * 16 + k, ShadowWidth = at >= 2 ? 9 : 0 });
        }
    }
}
