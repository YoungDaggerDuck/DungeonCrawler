// Which of the things it can do a creature does next (decision 0263). It picks as its turn comes, among those that fit how far off whoever it is after is: each as often as its line says, and the one it did last much less often. What it has picked it keeps to for as long as that fits; so chance is asked once for each time it strikes, and not each
// tick. If nothing fits it comes nearer, for the first on its list.

using Game.Content;

namespace Game.Sim;

public static class Repertoire
{
    /// <summary>How much less often it does what it has just done.</summary>
    const double Again = 0.25;

    static bool Fits(MoveKind move, Mob mob, double far) => far >= move.From && far <= move.Within && mob.Health <= move.Under * mob.MaxHealth && (!mob.StandsAside || move.Shoots.Length > 0);

    /// <summary>Its turn may have come, and whoever it is after is so far off, in tiles: it makes up its mind what to do, unless it has.</summary>
    internal static void Chooses(Mob mob, double far, GameSession s)
    {
        MoveKind[] all = mob.Kind.Moves;
        if (all.Length == 0 || mob.Move >= 0 && mob.Move < all.Length && Fits(all[mob.Move], mob, far)) return;
        double sum = 0;
        for (int i = 0; i < all.Length; i++)
            if (Fits(all[i], mob, far)) sum += all[i].Often * (i == mob.Before ? Again : 1);
        if (sum <= 0)
        {
            mob.Move = -1;
            return;
        }
        double at = s.Random.Between(0.0, sum);
        for (int i = 0; i < all.Length; i++)
        {
            if (!Fits(all[i], mob, far)) continue;
            mob.Move = i;
            if ((at -= all[i].Often * (i == mob.Before ? Again : 1)) <= 0) return;
        }
    }

    /// <summary>What it does next is to be somewhere else, whatever it meant to do.</summary>
    internal static void Slips(Mob mob) => mob.Move = Array.FindIndex(mob.Kind.Moves, static m => m.Behind > 0);

    /// <summary>What it was at is over.</summary>
    internal static void Over(Mob mob)
    {
        if (mob.Kind.Moves.Length > 0) (mob.Before, mob.Move) = (mob.Move, -1);
    }
}
