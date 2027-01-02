// What somebody loses now and then without being hurt (decision 0282; CreatureKind.Loses; the owner, 2 January 2027: "ways of obtaining we can be very unique and creative too!"): a quill as a bird takes fright, down as a penguin comes down on its back, silver behind a snail as it goes along. Nobody has to be struck for it: one only has to be there.
//
// The chance is the session's, and is drawn only for those that have something to lose.

using Game.Content;

namespace Game.Sim;

internal static class Shedding
{
    /// <summary>As it takes fright, or falls: one time in so many it loses something.</summary>
    internal static void Startled(Mob mob, GameSession s)
    {
        if (mob.Kind is { Loses: { Length: > 0 }, LosesEvery: <= 0 } kind && Luck.One(s.Random, kind.LosesOneIn)) Lets(mob, s);
    }

    /// <summary>A tick of one that goes along: about once in so many seconds it leaves something behind it.</summary>
    internal static void Going(Mob mob, GameSession s, double dt)
    {
        if (mob.Kind is { LosesEvery: > 0 } kind && (mob.Wander.X != 0 || mob.Wander.Y != 0) && s.Random.Chance(dt / kind.LosesEvery)) Lets(mob, s);
    }

    static void Lets(Mob mob, GameSession s)
    {
        if (Items.Named(mob.Kind.Loses) is { } item) s.Drops.Spawn(item.Id, 1, mob.Body.X, mob.Body.Y);
    }
}
