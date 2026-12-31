// The small bats (decision 0256; Scene.Foes.cs is the hub): how high they are, how fast their wings beat, and what they do before they dart. Their way through the air is the rules' own (Mobs.Flutter); here it only goes up and down a little.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How high a bat flies over its shadow, how high under the roof the slate one goes before it falls, and how long one that was a leaf takes to be in the air.
    const double BatFlies = 13, BatRoof = 46, BatUp = 0.25;

    static readonly Rgba BatEmber = new(255, 138, 52);
    static readonly Rgba[] BatSparks = [Rgba.Hex("#ffc65a"), Rgba.Hex("#ff8a2c"), Rgba.Hex("#e0601e")], LeafBits = [Rgba.Hex("#88c05c"), Rgba.Hex("#5c9c4a"), Rgba.Hex("#407c42")];

    // The bats that were lying there as leaves a frame ago, by their numbers: a few bits of leaf fly as one gets up.
    readonly HashSet<int> batsLay = [];

    void AddBat(Mob mob, GameSession session, double between)
    {
        if (mob.State == MobState.Dying && (int)(mob.StateTime * 30) % 2 == 1) return;
        CreatureKind kind = mob.Kind;
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), feet = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH;
        bool lies = kind.Hides && mob.State == MobState.Idle;
        if (lies) batsLay.Add(mob.Id);
        else if (batsLay.Remove(mob.Id)) Temple.Dust.Burst(x, feet - 2, 9, 40, 60, 0.6, LeafBits, 1, 3);
        if (batsLay.Count > 64) batsLay.Clear();

        double beats = 12, high = BatFlies + 2.2 * Math.Sin(clock * 5.3 + mob.Id * 1.7);
        FoePose pose = FoePose.Fly0;
        bool flaps = !lies;
        if (lies) (pose, high) = (FoePose.Hides, 0);
        else if (kind.Hides && mob.State == MobState.Chase && mob.Held > 0) high *= Math.Clamp(1 - mob.Held / BatUp, 0, 1);
        if (mob.State == MobState.Dying) (flaps, pose, high) = (false, FoePose.Fly2, Math.Max(0, BatFlies * (1 - t / 0.22)));
        else if (mob.State == MobState.Attack && Blows.Named(kind.Blow) is { } blow)
        {
            if (blow.Hovers > 0)
            {
                // Up under the roof, and down; and there it lies for a moment, and does not know where it is.
                double up = Math.Clamp(t / (blow.Windup - 0.12), 0, 1), down = Math.Clamp((t - blow.Windup) / blow.Leaps, 0, 1);
                high = t < blow.Windup ? BatFlies + (BatRoof - BatFlies) * up * (2 - up) : BatRoof * (1 - down * down);
                if (t >= blow.Windup) (flaps, pose) = (false, down < 1 ? FoePose.Fly2 : FoePose.Fly1);
                beats = 22;
                if (down >= 1) AddBatStars(mob, x, feet, clock);
            }
            // It hangs there with its wings up and trembles; then it is gone, all of it one line.
            else if (t < blow.Windup) (beats, high) = (26, high + 5 * Math.Clamp(t / blow.Windup, 0, 1));
            else (flaps, pose, high) = (false, Charge.Running(mob) ? FoePose.Fly2 : FoePose.Fly0, Math.Max(6, BatFlies + 5 - 11 * Math.Clamp((t - blow.Windup) / 0.14, 0, 1)));
        }
        if (flaps) pose = ((int)Math.Floor(clock * beats + mob.Id * 0.73) & 3) switch { 0 => FoePose.Fly0, 2 => FoePose.Fly2, _ => FoePose.Fly1 };

        Picture picture = art.Foe(kind.Id).Of(mob.Heading, pose);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, StruckLeft(mob));
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet, H = high, Order = 3, Id = mob.Id, ShadowWidth = lies ? 0 : high > 26 ? 5 : 7 });
        if (kind.Id == Creatures.CinderBat)
        {
            Lights.Add(new MovingLight { X = x, Y = feet - 6, Reach = 2.0, Colour = BatEmber, Strength = 0.62 + 0.08 * Math.Sin(clock * 11 + mob.Id) });
            // It leaves a spark behind now and then; more of them as it darts.
            if (fishChance.Below(Charge.Running(mob) ? 2 : 14) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-4.0, 4.0), Y = feet, H = high - 1, VX = fishChance.Between(-8.0, 8.0), VY = 0, VH = fishChance.Between(-6.0, 12.0), Lasts = 0.5, Colour = BatSparks[fishChance.Below(BatSparks.Length)], Size = 1, Weight = 40, Shines = true });
        }
    }

    // Stars about one that has come down on its head.
    void AddBatStars(Mob mob, double x, double feet, double clock)
    {
        for (int i = 0; i < 3; i++)
        {
            double at = clock * 5.2 + mob.Id + i * 2 * Math.PI / 3, near = Math.Sin(at);
            PixelCanvas star = art.DazeStar(near > -0.2);
            Movers.Add(new Mover { Picture = star, Glow = star, OriginX = star.Width / 2, OriginY = star.Height / 2, X = x + Math.Cos(at) * 7, Y = feet, H = 11 - near * 2.6, Depth = feet + (near > 0 ? 0.2 : -0.2), Order = 3, Id = mob.Id * 4 + i });
        }
    }
}
