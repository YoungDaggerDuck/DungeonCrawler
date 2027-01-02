// Slip: whoever goes upright over ice may find now and then that its feet are gone (CreatureKind.Slips; the owner, 1 January 2027: "Have a rare mechanic where penguins can slip and fall (cute)"). It comes down on its back and goes on for a while the way it went, turning as
// it goes; then it sits there, gets up, and looks round whether anybody has seen it. Everybody of its kind who is near has: they stop, and look. On its belly nobody slips. What is seen of it is the client's (Scene.Small.cs).

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Slip
{
    /// <summary>For how long all of it takes, in seconds; and for how much of that it slides.</summary>
    public const double Lasts = 3.7, Slides = 1.7;

    // How fast it goes as its feet go, in pixels a second; how far off it is seen, in tiles; and for how long they look.
    const double Fast = 66, Seen = 5, Look = 1.9;

    /// <summary>Whether one that goes over ice does so on its feet: all do, but for one that flees, which lies down and slides.</summary>
    public static bool Upright(Mob mob) => !mob.Fleeing;

    /// <summary>True where it is smooth as ice.</summary>
    public static bool Smooth(World world, double x, double y) => Tiles.Of(world.GetTile(TileLayer.Ground, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS))).Family == "ice";

    /// <summary>A tick of one that may slip: true while it is at it, and does nothing else.</summary>
    internal static bool Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        Body body = mob.Body;
        if (mob.Slipping <= 0)
        {
            double fast = Math.Sqrt(body.VX * body.VX + body.VY * body.VY);
            if (fast < 4 || mob.Held > 0 || !Upright(mob) || !Smooth(s.World, body.X, body.Y) || !s.Random.Chance(dt / kind.Slips)) return false;
            mob.Slipping = Lasts;
            mob.Wander = (body.VX / fast, body.VY / fast, Lasts);
            s.Sounds.At(Cues.Slips, body.X, body.Y);
            Shedding.Startled(mob, s);
            IReadOnlyList<Mob> all = s.Mobs.All;
            for (int i = 0; i < all.Count; i++)
                if (all[i] is { Slipping: <= 0, State: MobState.Idle } other && other.Kind == kind && Crowd.Far2(other, mob) < Seen * World.TS * Seen * World.TS)
                {
                    other.Held = Math.Max(other.Held, Look);
                    other.Face(body.X - other.Body.X, body.Y - other.Body.Y);
                }
            return true;
        }
        double since = Lasts - mob.Slipping;
        mob.Slipping = Math.Max(0, mob.Slipping - dt);
        if (mob.Slipping <= 0) mob.Wander = (0, 0, 0.8);
        // (It stops where the ice does.)
        else if (since < Slides && Smooth(s.World, body.X + 10 * mob.Wander.X, body.Y + 10 * mob.Wander.Y))
        {
            double goes = Fast * (1 - since / Slides) * Body.Drag;
            (mob.PushX, mob.PushY) = (mob.Wander.X * goes, mob.Wander.Y * goes);
        }
        return true;
    }
}
