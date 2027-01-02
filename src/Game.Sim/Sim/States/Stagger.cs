// Stagger: a creature that has just been hit. For a moment it does nothing but be pushed; then it is after them again, in that same tick: if it is rested and they are near it strikes back at once, before the next stroke of a fast sword is there. (Until 1 January 2027 it had to wait for the tick after, in which that stroke came first: a goblin brute could be struck down without once having lifted its maul.)

using Game.Content;

namespace Game.Sim;

public static class Stagger
{
    /// <summary>Seconds a hit creature can do nothing, unless its line says otherwise (CreatureKind.Reels).</summary>
    public const double Lasts = 0.3;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt) =>
        kind.Bolts.Length > 0 ? MobState.Bolt : mob.StateTime >= kind.Reels ? Chase.Step(mob, kind, s, dt) : MobState.Stagger;
}
