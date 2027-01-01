// The five wraiths (decision 0274; Scene.Foes.cs is the hub): which of their poses shows at a moment, how high they hang, what is about each of them in the air, and what light is theirs. The hollow cloak has cold light that rises off it; the flame its sparks; the moth gold dust and small moths; the white one snow; and the gleaner chaff.
// Each falls to the floor in its own way: a cloak, a cloak with a small flame on it, snow; and the moth is as many moths as he is made of. All of it is read from the creature and the clock.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] ColdBits = [Rgba.Hex("#effdff"), Rgba.Hex("#a6ecf8"), Rgba.Hex("#62bde8")], ClothBits = [Rgba.Hex("#6379b2"), Rgba.Hex("#475a96"), Rgba.Hex("#354379")], ColdFlames = [Rgba.Hex("#f2feff"), Rgba.Hex("#98e6fd"), Rgba.Hex("#4aa4ee"), Rgba.Hex("#2660cc")], WingDust = [Rgba.Hex("#ffe9a8"), Rgba.Hex("#e6ad3c"), Rgba.Hex("#b39272")],
        SnowBits = [Rgba.Hex("#ffffff"), Rgba.Hex("#deeef2"), Rgba.Hex("#bcd6e4")], Chaff = [Rgba.Hex("#f0d690"), Rgba.Hex("#d2a85c"), Rgba.Hex("#a67c50")], WineBits = [Rgba.Hex("#b85a56"), Rgba.Hex("#983a46"), Rgba.Hex("#74283e")], BarkCloth = [Rgba.Hex("#7e6666"), Rgba.Hex("#5e4a50"), Rgba.Hex("#443640")],
        SweepCold = [Rgba.Hex("#f4feff"), Rgba.Hex("#a6ecf8"), Rgba.Hex("#5ba4dc")], SweepWing = [Rgba.Hex("#fff3c8"), Rgba.Hex("#e6ad3c"), Rgba.Hex("#8c5040")], SweepBlade = [Rgba.Hex("#ffffff"), Rgba.Hex("#dfe7ee"), Rgba.Hex("#a2adc0"), Rgba.Hex("#a82e3e")];
    static readonly Rgba ColdLight = new(126, 206, 255), FlameLight = new(104, 186, 255), WingLight = new(255, 200, 110), RoseLight = new(255, 120, 110);

    // What falls off each as it goes to pieces, and what it goes along the floor with.
    static Rgba[] ClothOf(ushort kind) => kind switch { Creatures.FlameWraith => WineBits, Creatures.MothWraith => WingDust, Creatures.SnowWraith => SnowBits, Creatures.Gleaner => BarkCloth, _ => ClothBits };
    static Rgba[] AirOf(ushort kind) => kind switch { Creatures.FlameWraith => ColdFlames, Creatures.MothWraith => WingDust, Creatures.SnowWraith => SnowBits, Creatures.Gleaner => Chaff, _ => ColdBits };

    // A flat cloak's five pictures: on its way down, and four as it goes along the floor.
    const FoePose Sags = FoePose.Down4, Lies0 = FoePose.Down5;

    void AddWraith(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick, tick = session.TickNo;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between), feet = y + mob.Body.HalfH;
        bool dying = mob.State == MobState.Dying, moth = kind == Creatures.MothWraith, flame = kind == Creatures.FlameWraith, flat = false;
        double rises = !dying && mob.State == MobState.Chase && mob.Held > 0 && mob.Kind.Rises > 0 && !mob.Dazed ? Math.Clamp(1 - mob.Held / mob.Kind.Rises, 0, 1) : 1, high = 1.6 + 1.6 * Math.Sin(clock * 2.3 + mob.Id * 1.7), fast = Speed(mob);
        FoePose pose;
        if (dying)
        {
            if (Goes(mob, x, feet, t)) return;
            pose = FoePose.Down0 + Math.Min(3, (int)(t / 0.13));
            high = 0;
            // What looked out of it goes.
            if (t < 0.9 && fishChance.Below(3) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-3.0, 3.0), Y = feet, H = 10 + 16 * t, VH = 24, VX = fishChance.Between(-6.0, 6.0), Lasts = 0.6, Colour = AirOf(kind)[fishChance.Below(3)], Shines = true });
        }
        else if (mob.State == MobState.Sinks)
        {
            double u = t / Sink.Falls;
            flat = u >= 1;
            high *= Math.Max(0, 1 - 1.6 * u);
            pose = moth ? u < 0.4 ? FoePose.Ready0 : FoePose.Ready : u < 0.34 ? FoePose.Other0 : u < 0.70 ? FoePose.Other1 : !flat ? Sags : Lies0 + (int)Math.Floor(clock * 9) % 4;
            if (moth && u > 0.62)
            {
                Swarm(mob, x, feet, clock, Math.Clamp((u - 0.62) / 0.3, 0, 1));
                return;
            }
            Slides(mob, kind, x, feet, flat, t);
        }
        else if (rises < 1)
        {
            high *= rises;
            if (moth && rises < 0.55)
            {
                Swarm(mob, x, feet, clock, 1 - 0.8 * rises / 0.55);
                return;
            }
            pose = moth ? rises < 0.8 ? FoePose.Ready : FoePose.Ready0 : rises < 0.22 ? Sags : rises < 0.50 ? FoePose.Other1 : rises < 0.80 ? FoePose.Other0 : FoePose.Stand;
            if (tick % 2 == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-9.0, 9.0), Y = feet, H = fishChance.Between(0.0, 8.0), VH = fishChance.Between(30.0, 60.0), Lasts = 0.45, Colour = AirOf(kind)[fishChance.Below(3)], Shines = true });
        }
        else if (mob.State == MobState.Attack)
        {
            pose = StrikePose(mob, t);
            if (mob.Blow is { Reaps: > 0 } reaps) Reaps(mob, reaps, x, feet, high, t, clock, session, between, ref pose);
            else if (mob.Blow is { } blow) Strikes(mob, kind, blow, x, feet, t, clock, ref pose);
        }
        else if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs) pose = FoePose.Hurt;
        else if (mob.Dazed) pose = FoePose.Out;
        else pose = fast > 14 ? FoePose.Walk0 + (int)Math.Floor(clock * 6.5 + mob.Id * 0.4) % 4 : FoePose.Fly0 + (int)Math.Floor(clock * 3.4 + mob.Id * 0.4) % 3;

        FoePictures own = art.Foe(kind);
        Picture picture = own.Of(dying || flat ? Heading.South : mob.Heading, pose, mob.Upward);
        double struck = StruckLeft(mob), up = mob.Does == Ploy.Springs ? Math.Clamp(mob.MindFor / Ploys.SpringsFor, 0, 1) : 0;
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, struck);
        high += 12 * up * (1 - up);
        if (Charge.Running(mob)) Rushes(mob, picture, x, feet, high);
        // (Flat on the floor it is under whoever it goes under.)
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet, H = high, Depth = flat ? feet - 15 : 0, Order = 3, Id = mob.Id, ShadowWidth = flat ? 0 : dying ? 18 : 15 });
        if (dying) return;
        if (!flat) About(mob, kind, x, feet, high, own.Top, clock, tick, fast);
        double burns = 0.5 + 0.5 * Math.Sin(clock * 13 + mob.Id) * Math.Sin(clock * 7.3);
        (double reach, double much, Rgba light) = kind switch { Creatures.FlameWraith => (flat ? 3.0 : 4.8, 0.86 + 0.10 * burns, FlameLight), Creatures.MothWraith => (2.4, 0.42, WingLight), Creatures.Gleaner => (2.0, 0.34, RoseLight), _ => (2.6, 0.46 + 0.05 * burns, ColdLight) };
        if (flame && mob.State == MobState.Attack && mob.AtIt) (reach, much) = (reach + 1.4 * Math.Min(1, t / 0.5), much + 0.15);
        Lights.Add(new MovingLight { X = x, Y = feet - (flat ? 2 : 10), Reach = reach, Colour = light, Strength = mob.Dazed && !flame ? much * 0.3 : much });
    }

    // How fast somebody has gone this tick, in art pixels a second.
    static double Speed(Mob mob)
    {
        double dx = mob.Body.X - mob.PreviousX, dy = mob.Body.Y - mob.PreviousY;
        return Math.Sqrt(dx * dx + dy * dy) / GameSession.Tick;
    }

    // What is in the air about one that hangs there.
    void About(Mob mob, ushort kind, double x, double feet, double high, int top, double clock, double tick, double fast)
    {
        switch (kind)
        {
            case Creatures.FlameWraith:
                // Sparks off its head, and now and then a lick of it that comes away.
                if (tick % 2 == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-4.5, 4.5), Y = feet, H = high + top - fishChance.Between(1.0, 12.0), VX = fishChance.Between(-7.0, 7.0), VH = fishChance.Between(22.0, 44.0), Lasts = fishChance.Between(0.3, 0.65), Colour = ColdFlames[fishChance.Below(3)], Size = fishChance.Below(4) == 0 ? 2 : 1, Shines = true });
                if (fast > 14 && fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-5.0, 5.0), Y = feet, H = high + fishChance.Between(3.0, 16.0), VH = 12, Lasts = 0.5, Colour = ColdFlames[1 + fishChance.Below(3)], Shines = true });
                break;
            case Creatures.MothWraith:
                // Dust sifts down from his wings, and three go round him who are not wings just now.
                if (tick % 3 == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-11.0, 11.0), Y = feet, H = high + fishChance.Between(6.0, 22.0), VX = fishChance.Between(-3.0, 3.0), VH = -9, Lasts = fishChance.Between(0.7, 1.3), Colour = WingDust[fishChance.Below(3)], Shines = fishChance.Below(3) == 0 });
                for (int k = 0; k < 3; k++) Flutters(x, feet, high + 14, 15 + 3 * k, clock * (1.5 + 0.35 * k) + k * 2.1 + mob.Id, k, clock, mob.Id);
                break;
            case Creatures.SnowWraith:
                if (tick % 2 == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-15.0, 15.0), Y = feet + fishChance.Between(-4.0, 5.0), H = fishChance.Between(20.0, 38.0), VX = 5 * Math.Sin(clock * 1.3 + fishChance.Below(6)), VH = -20, Lasts = fishChance.Between(1.0, 1.7), Colour = SnowBits[fishChance.Below(3)], Size = fishChance.Below(5) == 0 ? 2 : 1, Shines = true });
                break;
            case Creatures.Gleaner:
                // Chaff that goes round his hem, as it does over a stubble field before rain.
                if (tick % 3 == 0)
                {
                    double at = clock * 2.6 + fishChance.Below(4) * 1.57, out_ = fishChance.Between(9.0, 15.0);
                    Temple.Dust.Add(new Dust.Speck { X = x + out_ * Math.Cos(at), Y = feet + 0.5 * out_ * Math.Sin(at), H = fishChance.Between(1.0, 12.0), VX = -30 * Math.Sin(at), VY = 15 * Math.Cos(at), VH = fishChance.Between(2.0, 12.0), Lasts = fishChance.Between(0.5, 0.9), Colour = Chaff[fishChance.Below(3)], Size = fishChance.Below(4) == 0 ? 2 : 1 });
                }
                break;
            default:
                // Cold light that rises out of it, slowly, and is gone.
                if (tick % 5 == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-9.0, 9.0), Y = feet, H = fishChance.Between(0.0, 9.0), VX = fishChance.Between(-3.0, 3.0), VH = fishChance.Between(8.0, 17.0), Lasts = fishChance.Between(0.9, 1.6), Colour = ColdBits[fishChance.Below(3)], Shines = true });
                break;
        }
    }

    // One small moth on its way round something.
    void Flutters(double x, double feet, double high, double out_, double at, int k, double clock, int id, int shade = 0)
    {
        double wave = Math.Sin(clock * 5.1 + k * 1.9);
        PixelCanvas moth = art.Haunts.Moth((int)Math.Floor(clock * 15 + k * 1.3) switch { var f => (f & 3) switch { 0 => 0, 2 => 2, _ => 1 } }, (k & 1) == 1);
        double mx = x + out_ * Math.Cos(at), my = feet + 0.5 * out_ * Math.Sin(at);
        Movers.Add(new Mover { Picture = moth, Glow = moth, Dims = 0.55, OriginX = 3, OriginY = 2, X = mx, Y = my, H = Math.Max(1, high + 3.5 * wave), Order = 3, Id = 7_760_000 + id * 32 + k, ShadowWidth = shade });
    }

    // He is as many moths as he is made of: they come out of one place, go together, and go into it again. out_: how far apart they are, from 0 to 1.
    void Swarm(Mob mob, double x, double feet, double clock, double out_)
    {
        const int Many = 18;
        for (int k = 0; k < Many; k++)
        {
            double own = Engine.Hash.Hash2(mob.Id, k, 0x5307), turn = k * 2.399963 + clock * (2.2 + 2.6 * own) * ((k & 1) == 0 ? 1 : -1), far = (3 + 15 * Math.Sqrt((k + 0.5) / Many)) * out_;
            Flutters(x - mob.Body.VX * 0.09 * own, feet - mob.Body.VY * 0.09 * own, 3 + 17 * own, far, turn, k, clock, mob.Id, k == 0 ? (int)(9 + 9 * out_) : 0);
        }
        if (fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-9.0, 9.0), Y = feet, H = fishChance.Between(3.0, 18.0), VH = -12, Lasts = 0.8, Colour = WingDust[fishChance.Below(3)] });
        Lights.Add(new MovingLight { X = x, Y = feet - 6, Reach = 2.2, Colour = WingLight, Strength = 0.4 });
    }

    // It has let go of itself, and goes along the floor: what it leaves behind it there.
    void Slides(Mob mob, ushort kind, double x, double feet, bool flat, double t)
    {
        Rgba[] air = AirOf(kind), cloth = ClothOf(kind);
        if (!flat)
        {
            if (t > 0.5 * Sink.Falls && fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-12.0, 12.0), Y = feet, H = 1, VX = fishChance.Between(-30.0, 30.0), VH = 10, Lasts = 0.4, Colour = cloth[fishChance.Below(3)] });
            return;
        }
        for (int k = 0; k < 2; k++) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-9.0, 9.0), Y = feet + fishChance.Between(-7.0, 1.0), H = fishChance.Between(0.0, 2.0), VH = fishChance.Between(0.0, 14.0), Lasts = fishChance.Between(0.35, 0.8), Colour = air[fishChance.Below(3)], Size = fishChance.Below(6) == 0 ? 2 : 1, Shines = true });
    }

    // What is seen of a blow beside whoever strikes it.
    void Strikes(Mob mob, ushort kind, BlowKind blow, double x, double feet, double t, double clock, ref FoePose pose)
    {
        double since = t - blow.Windup, lands = since - blow.LandsAt;
        (double dx, double dy) = mob.Strikes;
        if (blow.Glints) AddGlint(art.Foe(kind).Of(mob.Heading, pose, mob.Upward), x, feet, t - (blow.Windup - blow.SetFor));
        switch (kind)
        {
            case Creatures.MothWraith when blow.Clouds.Length > 0:
                // His wings are open, and tremble; then they beat once.
                pose = since < 0 ? t < 0.16 ? FoePose.Ready0 : (int)(clock * 22) % 5 == 0 ? FoePose.Strike0 : FoePose.Ready : since < 0.14 ? FoePose.Strike0 : since < 0.30 ? FoePose.Strike1 : FoePose.Strike2;
                break;
            case Creatures.MothWraith when blow.Runs > 0:
                if (Charge.Running(mob)) for (int k = 0; k < 2; k++) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-9.0, 9.0), Y = feet, H = fishChance.Between(4.0, 22.0), VH = -7, Lasts = 0.7, Colour = WingDust[fishChance.Below(3)], Shines = fishChance.Below(2) == 0 });
                break;
            case Creatures.Wraith when blow.Runs > 0:
                // Both sleeves before it; what there is of it in the air streams after.
                if (Charge.Running(mob)) for (int k = 0; k < 2; k++) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-8.0, 8.0), Y = feet, H = fishChance.Between(2.0, 20.0), VX = -40 * dx, VY = -40 * dy, VH = 4, Lasts = 0.5, Colour = ColdBits[fishChance.Below(3)], Shines = true });
                break;
            case Creatures.SnowWraith when blow.Round: IceOut(mob, blow, x, feet, since); break;
            case Creatures.FlameWraith:
                // It burns up, and out: a ring of it, along the floor.
                if (since is >= 0 and < 0.34)
                {
                    double u = since / 0.34, out_ = (0.35 + 0.65 * Math.Sqrt(u)) * blow.Radius * World.TS;
                    for (int k = 0; k < 13; k++)
                    {
                        double at = k * 2 * Math.PI / 13 + 0.3;
                        Picture lick = art.Haunts.Flame((int)Math.Floor(clock * 14) + k);
                        Movers.Add(new Mover { Picture = lick.Colour, Glow = lick.Glow, Dims = Math.Max(0, 1.4 * u - 0.6), Clear = (float)Math.Clamp(1.5 * u - 0.7, 0, 0.9), OriginX = lick.OriginX, OriginY = lick.OriginY, X = x + out_ * Math.Cos(at), Y = feet - 3 + 0.72 * out_ * Math.Sin(at), Order = 3, Id = 7_761_000 + mob.Id * 16 + k });
                    }
                }
                else if (since < 0 && t > 0.1) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-12.0, 12.0), Y = feet, H = fishChance.Between(2.0, 12.0), VH = 40, Lasts = 0.4, Colour = ColdFlames[fishChance.Below(3)], Shines = true });
                break;
            case Creatures.Gleaner: Crescent(x + 5 * dx, feet - 9 + 4 * dy, dx, dy, 27, 1.75, lands + 0.05, 0.26, SweepBlade, 5); break;
            default:
                if (blow.Ahead > 0) Crescent(x + 4 * dx, feet - 8 + 3 * dy, dx, dy, 19, 1.35, lands + 0.05, 0.24, kind == Creatures.MothWraith ? SweepWing : SweepCold, 4);
                break;
        }
    }

    // What a stroke leaves in the air for a moment: a bow before whoever struck, which runs from one side to the other, thickest where it is, and is gone from behind. half: how far to either side of where it strikes it goes; since, lasts: in seconds.
    void Crescent(double x, double y, double dirX, double dirY, double radius, double half, double since, double lasts, Rgba[] tones, double broad)
    {
        double u = since / lasts;
        if (u is < 0 or >= 1) return;
        double way = Math.Atan2(dirY, dirX), head = -half + 2 * half * Math.Min(1, u * 2.1), tail = -half + 2 * half * Math.Clamp(u * 1.7 - 0.7, 0, 1), step = 0.8 / radius;
        for (double a = tail; a <= head; a += step)
        {
            double along = (a - tail) / Math.Max(0.01, head - tail), thick = broad * Math.Sin(Math.PI * Math.Clamp(0.06 + 0.86 * along, 0, 1)), cos = Math.Cos(way + a), sin = Math.Sin(way + a);
            for (double d = 0; d < thick; d += 0.9)
            {
                double r = radius - d, tone = d / Math.Max(1, thick) + 0.9 * (1 - along) * (tones.Length - 2) / tones.Length;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x + r * cos), Math.Round(y + 0.82 * r * sin), tones[Math.Min(tones.Length - 1, (int)(tone * (tones.Length - 1)))], Math.Min(1, 1.5 * along + 0.25) * (u < 0.7 ? 1 : (1 - u) / 0.3), 1));
            }
        }
    }

    // ---- what they throw, and where that burns on ----

    bool AddHauntShot(Shot shot, double x, double y, double clock)
    {
        switch (shot.Kind.Name)
        {
            case "cold-flame" or "candle-flame":
                bool small = shot.Kind.Name == "candle-flame";
                Picture ball = small ? art.Haunts.Flame((int)Math.Floor(clock * 14 + shot.Id)) : art.Haunts.Ball((int)Math.Floor(clock * 14 + shot.Id));
                Movers.Add(new Mover { Picture = ball.Colour, Glow = ball.Glow, OriginX = ball.OriginX, OriginY = small ? 5 : ball.OriginY, X = x, Y = y, H = 11 + 1.2 * Math.Sin(clock * 11), Order = 5, Id = shot.Id, ShadowWidth = 7 });
                Lights.Add(new MovingLight { X = x, Y = y, Reach = small ? 2.4 : 3.2, Colour = FlameLight, Strength = 0.75 });
                for (int k = 0; k < (small ? 1 : 2); k++) Temple.Dust.Add(new Dust.Speck { X = x - shot.DirX * 3 + fishChance.Between(-2.5, 2.5), Y = y, H = 11 + fishChance.Between(-3.0, 3.0), VX = -12 * shot.DirX, VY = -12 * shot.DirY, VH = 9, Lasts = fishChance.Between(0.25, 0.5), Colour = ColdFlames[fishChance.Below(4)], Size = fishChance.Below(4) == 0 ? 2 : 1, Shines = true });
                return true;
            case "ice-needles":
                (int way, double turn) = Tilt(shot.DirX, shot.DirY);
                PixelCanvas needle = art.Haunts.Needle(way);
                Movers.Add(new Mover { Picture = needle, Glow = needle, Dims = 0.4, OriginX = needle.Width / 2, OriginY = needle.Height / 2, X = x, Y = y, H = ArrowHigh, Turn = turn, Order = 5, Id = shot.Id, ShadowWidth = 3 });
                if (fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x, Y = y, H = ArrowHigh, VH = -8, Lasts = 0.5, Colour = SnowBits[fishChance.Below(3)], Shines = true });
                return true;
        }
        return false;
    }

    // Some of a cold flame, burning where it came down: a few small ones about a larger, and frost on the floor round them.
    void ColdFire(Cloud cloud, double age, double goes, double clock)
    {
        double wide = cloud.Kind.ReachAt(age) * World.TS;
        // (Of what it leaves along the floor as it slides there is less.)
        bool trail = cloud.Kind.Name == "cold-trail";
        int many = trail ? 2 : 6;
        for (int k = 0; k < many; k++)
        {
            double own = Engine.Hash.Hash2(cloud.Id, k, 0xC01D), turn = k * 2 * Math.PI / (many - 1), out_ = k == 0 ? 0 : wide * (0.55 + 0.35 * own);
            if (goes < 0.9 * own) continue;
            Picture lick = art.Haunts.Flame((int)Math.Floor(clock * (9 + 4 * own)) + k);
            Movers.Add(new Mover { Picture = lick.Colour, Glow = lick.Glow, OriginX = lick.OriginX, OriginY = lick.OriginY, X = cloud.X + out_ * Math.Cos(turn + own), Y = cloud.Y + 2 + 0.7 * out_ * Math.Sin(turn + own), Order = 3, Id = 7_770_000 + cloud.Id * 8 + k });
        }
        for (int k = 0; k < (trail ? 14 : 26); k++)
        {
            double own = Engine.Hash.Hash2(k, cloud.Id, 0xC01E), turn = k * 2 * Math.PI / (trail ? 14 : 26), out_ = wide * (0.95 + 0.35 * own) * Math.Min(1, age / 0.25);
            Temple.OnFloor.Add(new TempleView.Point(Math.Round(cloud.X + out_ * Math.Cos(turn)), Math.Round(cloud.Y + 0.72 * out_ * Math.Sin(turn)), SnowBits[k % 3], 0.7 * goes * (0.5 + 0.5 * own), own > 0.6 ? 2 : 1));
        }
        Lights.Add(new MovingLight { X = cloud.X, Y = cloud.Y, Reach = trail ? 1.7 : 2.6, Colour = FlameLight, Strength = (0.62 + 0.08 * Math.Sin(clock * 15 + cloud.Id)) * goes });
        if (fishChance.Below(4) == 0) Temple.Dust.Add(new Dust.Speck { X = cloud.X + fishChance.Between(-0.6, 0.6) * wide, Y = cloud.Y, H = 6, VH = 26, Lasts = 0.5, Colour = ColdFlames[fishChance.Below(3)], Shines = true });
    }
}
