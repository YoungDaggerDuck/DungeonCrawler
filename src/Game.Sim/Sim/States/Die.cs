// Dying: a creature that has been killed. It leaves what its kind leaves, and a moment later Mobs takes it away.

using Game.Content;

namespace Game.Sim;

public static class Die
{
    /// <summary>Seconds a dead creature is still there to be seen.</summary>
    public const double Lasts = 0.35;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        if (mob.StateTime == 0 && Items.Named(kind.Drops) is { } item)
        {
            // From one to the most its kind drops, drawn only when there is a range (decision 0067).
            int count = Luck.Count(s.Random, 1, Math.Max(1, kind.DropsUpTo));
            for (int i = 0; i < count; i++) s.Drops.Burst(item.Id, 1, mob.Body.X, mob.Body.Y);
        }
        return MobState.Dying;
    }
}
