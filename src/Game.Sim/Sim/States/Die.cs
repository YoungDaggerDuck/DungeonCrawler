// Dying: a creature that has been killed. It leaves what its kind leaves, and a moment later Mobs takes it away.

using Game.Content;

namespace Game.Sim;

public static class Die
{
    /// <summary>Seconds a dead creature is still there to be seen.</summary>
    public const double Lasts = 0.35;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        if (mob.StateTime == 0 && mob.Perched) s.Camps.Topples(mob);
        if (mob.StateTime == 0 && mob.OfWater) s.Drowned.Slain(mob);
        if (mob.StateTime == 0) Leaves(mob, kind, s);
        // ("Struck, it sets fire to what is beside it": decision 0270.)
        if (mob.StateTime == 0 && kind.Id == Creatures.Emberfly) s.Fires.Light(mob.Body.X, mob.Body.Y, 2.4);
        if (mob.StateTime == 0 && kind.Id == Creatures.RavenCaptain) s.Camps.CaptainFell(mob);
        if (mob.StateTime == 0 && mob.Purse > 0) s.Drops.Coins(mob.Purse, mob.Body.X, mob.Body.Y);
        if (mob.StateTime == 0 && Creatures.Named(kind.Splits) is { } half) Split(mob, half, kind.SplitsInto, s);
        return MobState.Dying;
    }

    /// <summary>What it had about it is thrown down: what its kind drops, what else one of them has now and then, and what is worth coming for.</summary>
    internal static void Leaves(Mob mob, CreatureKind kind, GameSession s)
    {
        if (Items.Named(kind.Drops) is { } item)
        {
            // From one to the most its kind drops, drawn only when there is a range (decision 0067).
            int count = Luck.Count(s.Random, 1, Math.Max(1, kind.DropsUpTo));
            for (int i = 0; i < count; i++) s.Drops.Burst(item.Id, 1, mob.Body.X, mob.Body.Y);
        }
        // What else it had about it (decision 0216): one time in so many.
        if (Items.Named(kind.Also) is { } also && Luck.One(s.Random, s.Spoils.Oftener(kind.AlsoOneIn))) s.Drops.Burst(also.Id, 1, mob.Body.X, mob.Body.Y);
        s.Spoils.Falls(mob);
    }

    // It comes apart (decision 0114): each part is thrown to a side of the blow that killed it, safe for a moment, so that one
    // stroke does not take them all, and goes for the player at once. A part roams if the whole did. Nothing is drawn.
    internal static void Split(Mob mob, CreatureKind half, int into, GameSession s)
    {
        double dx = mob.Body.X - s.Player.Body.X, dy = mob.Body.Y - s.Player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        (dx, dy) = far < 1e-6 ? (0, 1) : (dx / far, dy / far);
        for (int i = 0; i < into; i++)
        {
            double side = into == 1 ? 0 : 2.0 * i / (into - 1) - 1;
            Mob part = s.Mobs.Spawn(half.Id, mob.Body.X, mob.Body.Y, mob.Roaming);
            (part.Body.VX, part.Body.VY) = (dx * 120 - dy * side * 190, dy * 120 + dx * side * 190);
            part.SafeFor = 0.35;
            part.Rest = 0.6;
            part.Enter(MobState.Chase);
            // One goes round one way and one the other (decision 0171).
            part.Mind = (Ploy.Comes, 0, side > 0 ? 1 : -1, 0);
        }
    }
}
