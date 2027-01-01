// Blink: one with somebody too near it is suddenly somewhere else (decision 0259; the owner, 31 December 2026: "Mage goblin can teleport to safety when you get too close - shooting homing mage shots"). It lifts its staff, and for a moment it can still be struck: that is the warning. Then it is nowhere, and then it is there: some
// tiles from the player, in their sight and in the same cave, away from where they look if there is room. It cannot do it again for a while, and whoever is quick gets to it before then.
//
// A raven captain does the same to get at somebody (decision 0264, MoveKind.Behind): gone in a burst of feathers, there again right behind them, and it cuts at once. The flutter it goes with, and the time it takes to draw back, are what one has to turn round.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Blink
{
    /// <summary>How long it takes to be gone, and from then until it is there again, and how long it stands there before it does anything, in seconds.</summary>
    public const double Goes = 0.30, There = 0.50, Stands = 0.62;

    // How far from the player it turns up, in tiles, give or take a little: one of these, the first that has room.
    static readonly double[] offs = [6.2, 5.2, 7.2, 4.2], behinds = [1, 1.35, 0.8];
    const int Ways = 20;

    /// <summary>Whether it is to be somewhere else now.</summary>
    internal static bool Wants(Mob mob, CreatureKind kind, double far, bool sees) =>
        kind.Blinks > 0 && sees && mob.BlinkRest <= 0 && mob.Held <= 0 && mob.BoundFor <= 0 && !mob.Dazed && far < kind.Blinks * World.TS;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        double t = mob.StateTime, behind = mob.Behind;
        Body to = s.Company.QuarryOf(mob, out _).Body;
        if (t == 0) s.Sounds.At(behind > 0 ? Cues.RookVanishes : Cues.GoblinVanishes, mob.Body.X, mob.Body.Y);
        if (t < Goes) return MobState.Blinks;
        if (t - dt < Goes)
        {
            double fromX = mob.Body.X, fromY = mob.Body.Y;
            if (Spot(mob, to, s, behind) is not { } spot)
            {
                // Nowhere to go: it walks.
                mob.BlinkRest = 1;
                Repertoire.Over(mob);
                return MobState.Chase;
            }
            (mob.Body.X, mob.Body.Y, mob.Body.VX, mob.Body.VY) = (spot.X, spot.Y, 0, 0);
            mob.BlinkRest = s.Random.Between(kind.BlinksFrom, kind.BlinksTo);
            s.Fighting.Went(mob, fromX, fromY);
        }
        mob.Soars(t < There);
        if (t >= There && t - dt < There) s.Sounds.At(behind > 0 ? Cues.RookVanishes : Cues.GoblinAppears, mob.Body.X, mob.Body.Y);
        if (behind > 0)
        {
            if (t < There) return MobState.Blinks;
            // Behind them: it does the first thing on its list, and nothing keeps it waiting.
            Repertoire.Over(mob);
            (mob.Move, mob.Rest, mob.Mind) = (0, -1, (Ploy.Comes, 1, mob.Mind.Way, 0));
            return MobState.Chase;
        }
        if (t < Stands) return MobState.Blinks;
        // It has them where it wants them, and lets fly as soon as it may.
        (mob.Mind, mob.Rest) = ((Ploy.Looks, 0.6, mob.Mind.Way, mob.Manner.From), Math.Min(mob.Rest, 0.35));
        return MobState.Chase;
    }

    // Somewhere it can stand, in their sight: the best of so many ways at the first distance that has any. Best is where they do not look, and not where it was.
    static (double X, double Y)? Spot(Mob mob, Body from, GameSession s, double behind)
    {
        double ax = s.Input.AimX - from.X, ay = s.Input.AimY - from.Y, aims = Math.Max(1e-6, Math.Sqrt(ax * ax + ay * ay));
        int first = s.Random.Below(Ways);
        double more = behind > 0 ? behind : s.Random.Between(0.9, 1.12);
        foreach (double tiles in behind > 0 ? behinds : offs)
        {
            double off = tiles * more;
            (double X, double Y)? best = null;
            double most = double.NegativeInfinity;
            for (int k = 0; k < Ways; k++)
            {
                double turn = (first + k) % Ways * 2 * Math.PI / Ways, cx = StableMath.Cos(turn), cy = StableMath.Sin(turn), x = from.X + cx * off * World.TS, y = from.Y + cy * off * World.TS;
                if (!Wayfinding.Open(s.World, Num.FloorToInt(x / World.TS), Num.FloorToInt((y + mob.Body.HalfH) / World.TS)) || mob.Body.Overlaps(s.World, x, y) || !Collision.Clear(s.World, from.X, from.Y, x, y)) continue;
                double fx = x - mob.Body.X, fy = y - mob.Body.Y, score = -1.2 * (cx * ax + cy * ay) / aims + 0.25 * Math.Min(6, Math.Sqrt(fx * fx + fy * fy) / World.TS) - 0.02 * k;
                if (score > most) (most, best) = (score, (x, y));
            }
            if (best != null) return best;
        }
        return null;
    }
}
