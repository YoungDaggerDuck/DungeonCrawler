// The two dragons of stone (decision 0274; Scene.Foes.cs is the hub): a statue; a statue that cracks along its joints, with dust running off it and two lights coming on; one that goes by heavy hops with its wings out; one that comes down where a ring on the floor says; one that folds its wings about it and is a statue again; and a heap of stones. All of it is read from the
// creature and the clock.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] StoneBits_ = [Rgba.Hex("#bdc7ca"), Rgba.Hex("#97a2aa"), Rgba.Hex("#707a8a"), Rgba.Hex("#50566b")], OldDust = [Rgba.Hex("#b8b6ac"), Rgba.Hex("#98989c"), Rgba.Hex("#7c7c88")];
    static readonly Rgba BrowLight = new(255, 190, 92);

    // How high one goes up to be over somebody, in art pixels; and in how long.
    const double GoesUp = 52, UpIn = 0.62;

    void AddGargoyle(Mob mob, GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick, tick = session.TickNo;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between), feet = y + mob.Body.HalfH, aside = 0, high = 0;
        bool dying = mob.State == MobState.Dying, asleep = mob.State == MobState.Idle;
        double rises = !dying && mob.State == MobState.Chase && !mob.ShutUp && mob.Held > 0 ? Math.Clamp(1 - mob.Held / mob.Kind.Rises, 0, 1) : 1;
        int shade = 22;
        FoePose pose;
        if (dying)
        {
            if (wentDown.Count > 64) wentDown.Clear();
            if (wentDown.Add(mob.Id))
            {
                Temple.Dust.Burst(x, feet - 8, 44, 110, 130, 0.9, StoneBits_, 3, 10);
                Temple.Dust.Puff(x, feet, 26, OldDust, 0.7);
            }
            if (t > mob.Kind.GoesIn - 0.35 && (int)(t * 26) % 2 == 1) return;
            pose = FoePose.Down0 + Math.Min(3, (int)(t / 0.07));
        }
        else if (asleep) pose = FoePose.Hides;
        else if (mob.ShutUp)
        {
            // Stone again; and before it opens it stirs.
            pose = FoePose.Out;
            if (mob.ShutFor < Shell.Stirs)
            {
                aside = (int)(clock * 32) % 2 == 0 ? 0.5 : -0.5;
                if (fishChance.Below(2) == 0) Crumbs(x, feet, 8);
            }
        }
        else if (rises < 1)
        {
            // It cracks along every joint, and dust runs off it; then it looks at somebody; then its wings come up.
            aside = rises < 0.62 ? (int)(clock * 34) % 2 == 0 ? 0.5 : -0.5 : 0;
            pose = rises < 0.38 ? FoePose.Hides : rises < 0.70 ? FoePose.Stand : FoePose.Other0;
            for (int k = 0; k < (rises < 0.7 ? 2 : 1); k++) Crumbs(x, feet, 11);
        }
        else if (mob.State == MobState.Attack && mob.Blow is { } blow)
        {
            double since = t - blow.Windup, down = since - blow.Leaps;
            if (blow.Hovers > 0)
            {
                double up = Math.Clamp((t - 0.20) / UpIn, 0, 1), falls = Math.Clamp((since + 0.02) / (blow.Leaps + 0.02), 0, 1);
                high = down >= 0 ? 0 : GoesUp * (1 - (1 - up) * (1 - up)) * (1 - falls * falls);
                pose = t < 0.20 ? FoePose.Ready : since < -0.20 ? FoePose.Fly0 + (int)Math.Floor(clock * 9) % 3 : down < 0 ? FoePose.Strike0 : down < 0.30 ? FoePose.Strike1 : down < 0.60 ? FoePose.Strike2 : FoePose.Stand;
                if (since > -blow.SetFor - 0.25 && down < 0) Marked(x, feet - 2, blow.Radius * World.TS, Math.Clamp(1 + (since - blow.Leaps) / (blow.SetFor + blow.Leaps + 0.25), 0, 1), moves: since < -blow.SetFor);
                shade = (int)Num.Lerp(22, 30, high / GoesUp);
            }
            else
            {
                pose = since < 0 ? t < 0.14 ? FoePose.Ready0 : FoePose.Ready : down < 0 ? since < blow.Leaps * 0.45 ? FoePose.Fly0 : since < blow.Leaps * 0.72 ? FoePose.Fly1 : FoePose.Strike0 : down < 0.28 ? FoePose.Strike1 : down < 0.56 ? FoePose.Strike2 : FoePose.Stand;
                high = 1.7 * Springs(mob, blow, x, feet, t);
            }
            // Down: dust out on all sides, and bits of the floor.
            if (down is >= 0 and < GameSession.Tick * 1.5 && slammed.Add((mob.Id, session.TickNo / 20)))
            {
                if (slammed.Count > 64) slammed.Clear();
                Temple.Dust.Puff(x, feet - 2, blow.Radius * World.TS * 1.5, OldDust, 0.6);
                Temple.Dust.Burst(x, feet, 18, 90, 120, 0.7, StoneBits_, 2, 10);
            }
            if (down is >= 0 and < 0.26) RingOut(x, feet - 2, blow.Radius * World.TS * (0.5 + 0.9 * Math.Sqrt(down / 0.26)), 0.8 * (1 - down / 0.26), OldDust[0], 2);
        }
        else if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs || mob.Dazed) pose = FoePose.Hurt;
        else if (mob.HopFor >= 0 && mob.Kind.Hops is { } hops)
        {
            double at = mob.HopFor + (between - 1) * GameSession.Tick, u = (at - hops.Squats) / hops.Air;
            pose = u < 0 ? FoePose.Ready0 : u < 0.34 ? FoePose.Fly0 : u < 0.62 ? FoePose.Fly1 : u < 1 ? FoePose.Fly2 : FoePose.Strike2;
            if (u is > 0 and < 1) high = 13 * 4 * u * (1 - u);
            if (u is >= 1 and < 1.06) Temple.Dust.Burst(x, feet, 2, 40, 22, 0.4, OldDust, 2, 8);
        }
        else pose = FoePose.Stand;

        Picture picture = art.Foe(mob.Kind.Id).Of(dying ? Heading.South : mob.Heading, pose);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, StruckLeft(mob));
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x + aside, Y = feet, H = high, Order = 3, Id = mob.Id, ShadowWidth = shade });
        if (dying) return;
        if (asleep)
        {
            Glints(session, mob, x, feet, clock);
            // Now and then a little of it comes off.
            if (fishChance.Below(240) == 0) Crumbs(x, feet, 8);
            return;
        }
        if (!mob.ShutUp && rises > 0.4) Lights.Add(new MovingLight { X = x + 9 * mob.LooksAlong.X, Y = feet - 6 + 8 * mob.LooksAlong.Y, Reach = 1.9, Colour = BrowLight, Strength = 0.22 });
        Stars(mob, x, feet, clock, 30, 10);
    }

    // Where one has come down already, by its number and when: so that the floor breaks once.
    readonly HashSet<(int, long)> slammed = [];

    void Crumbs(double x, double feet, double broad) =>
        Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-broad, broad), Y = feet, H = fishChance.Between(6.0, 26.0), VX = fishChance.Between(-8.0, 8.0), VH = -4, Weight = 220, Lasts = 0.9, Colour = (fishChance.Below(3) == 0 ? StoneBits_ : OldDust)[fishChance.Below(3)], Size = fishChance.Below(4) == 0 ? 2 : 1 });
}
