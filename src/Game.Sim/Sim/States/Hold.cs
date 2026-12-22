// Hold: a slime with the player inside it (decision 0114). It goes nowhere, and neither do they; every so often it squeezes,
// and they are hurt. They are let go when they have struck it often enough (Mob.Grip), when it tires, or when it dies.
// What the player may do meanwhile is the player's (Player.SwallowedBy).

using Game.Content;

namespace Game.Sim;

public static class Hold
{
    /// <summary>Seconds between squeezes, the most it holds for, and the blows that open it.</summary>
    public const double SqueezesEvery = 0.75, Lasts = 5;
    public const int Grip = 3;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        Player player = s.Player;
        if (!player.Alive || player.SwallowedBy != mob.Id || mob.StateTime >= Lasts) return MobState.Chase;
        // Round them, wherever they are pushed.
        (mob.Body.X, mob.Body.Y, mob.Body.VX, mob.Body.VY) = (player.Body.X, player.Body.Y, 0, 0);
        int before = (int)(mob.StateTime / SqueezesEvery), now = (int)((mob.StateTime + dt) / SqueezesEvery);
        if (now > before && Blows.Named(kind.Blow) is { } blow) s.Fighting.Land(player, new Hit(blow.Harm, 0, 0, mob));
        return MobState.Hold;
    }
}
