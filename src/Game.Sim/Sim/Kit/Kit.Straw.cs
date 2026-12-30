// The straw man (Kit.cs is the hub; decision 0236): set up where one points, within reach. Whatever sees him goes for him and not for the player, until he falls apart or his time is up. Three stand at the most: with a fourth the oldest falls.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Kit
{
    public const int MostStraw = 3;

    /// <summary>How much further off than the player he is seen and gone for, as a share of how far a creature notices.</summary>
    public const double SeenFurther = 1.5;

    readonly List<StrawMan> straw = [];

    /// <summary>Those that stand.</summary>
    public IReadOnlyList<StrawMan> Straw => straw;

    // Their numbers as beings: far from everybody else's, and counted on, so that a tie between two goes the same way each time.
    internal int NextId { get; private set; } = 1_900_000_000;

    bool SetsUp(double aimX, double aimY)
    {
        Player p = s.Player;
        int tx = Num.FloorToInt(aimX / TS), ty = Num.FloorToInt(aimY / TS);
        if (p.Target is not { } at || at != (tx, ty) || Body.Blocked(s.World, tx, ty)) return false;
        if (straw.Count >= MostStraw) Falls(0);
        straw.Add(new StrawMan(this, NextId++, (tx + 0.5) * TS, (ty + 0.7) * TS));
        Tell(KitMoment.StrawUp, (tx + 0.5) * TS, (ty + 0.7) * TS);
        return true;
    }

    void StepStraw(double dt)
    {
        for (int k = straw.Count - 1; k >= 0; k--)
        {
            straw[k].Step(dt);
            if (!straw[k].Alive || straw[k].Left <= 0) Falls(k);
        }
    }

    void Falls(int k)
    {
        StrawMan man = straw[k];
        straw.RemoveAt(k);
        Tell(KitMoment.StrawFalls, man.Body.X, man.Body.Y);
    }

    /// <summary>Puts them where they can be hit (Fighting.Gather).</summary>
    internal void Stand(Action<Being> put)
    {
        for (int k = 0; k < straw.Count; k++) put(straw[k]);
    }

    /// <summary>The straw man a creature goes for, if it sees one: the nearest.</summary>
    public StrawMan? DrawnTo(Mob mob)
    {
        StrawMan? best = null;
        double least = mob.Kind.Notices * SeenFurther * TS;
        least *= least;
        for (int k = 0; k < straw.Count; k++)
        {
            StrawMan man = straw[k];
            double dx = man.Body.X - mob.Body.X, dy = man.Body.Y - mob.Body.Y, far = dx * dx + dy * dy;
            if (!man.Alive || far >= least || !Collision.Clear(s.World, mob.Body.X, mob.Body.Y, man.Body.X, man.Body.Y)) continue;
            (least, best) = (far, man);
        }
        return best;
    }
}
