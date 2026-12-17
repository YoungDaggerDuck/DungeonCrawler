// Idle: a creature with nothing to chase. It stands a while, wanders a while, and goes after the player as
// soon as it sees them. A critter (decision 0074) never looks: it only wanders, and where the ground half a tile ahead
// is none it keeps to, standing on one that is, it turns its wander back. It draws as any creature does.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Idle
{
    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        if (!kind.Critter && Mobs.Sees(mob, s)) return MobState.Chase;

        mob.Wander.For -= dt;
        if (mob.Wander.For <= 0)
        {
            // Half the time it stands; else it ambles some way in a direction of its own.
            if (s.Random.Chance(0.5)) mob.Wander = (0, 0, s.Random.Between(1.0, 2.5));
            else
            {
                double turn = s.Random.Next() * Math.PI * 2;
                mob.Wander = (Engine.StableMath.Cos(turn), Engine.StableMath.Sin(turn), s.Random.Between(0.6, 1.6));
            }
        }
        if (Creatures.KeepsTo(kind.Id) is { } keeps && (mob.Wander.X != 0 || mob.Wander.Y != 0))
        {
            double ahead = World.TS / 2.0;
            int here = Num.FloorToInt(mob.Body.X / World.TS), hereY = Num.FloorToInt(mob.Body.Y / World.TS);
            int there = Num.FloorToInt((mob.Body.X + mob.Wander.X * ahead) / World.TS), thereY = Num.FloorToInt((mob.Body.Y + mob.Wander.Y * ahead) / World.TS);
            if (keeps[s.World.GetTile(TileLayer.Ground, here, hereY)] && !keeps[s.World.GetTile(TileLayer.Ground, there, thereY)])
                mob.Wander = (-mob.Wander.X, -mob.Wander.Y, mob.Wander.For);
        }
        mob.Face(mob.Wander.X, mob.Wander.Y);
        (mob.PushX, mob.PushY) = (mob.Wander.X * kind.Speed * 0.4 * Body.Drag, mob.Wander.Y * kind.Speed * 0.4 * Body.Drag);
        return MobState.Idle;
    }
}
