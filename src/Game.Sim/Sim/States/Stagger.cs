// Stagger: a creature that has just been hit. For a moment it does nothing but be pushed; then it chases again.

using Game.Content;

namespace Game.Sim;

public static class Stagger
{
    /// <summary>Seconds a hit creature can do nothing, unless its line says otherwise (CreatureKind.Reels).</summary>
    public const double Lasts = 0.3;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt) =>
        kind.Bolts.Length > 0 ? MobState.Bolt : mob.StateTime >= kind.Reels ? MobState.Chase : MobState.Stagger;
}
