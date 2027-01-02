// The trinkets that have to do with blows (Trinkets.cs is the hub; decision 0211): asked by Fighting.Land for every hit that lands, on the player or by them.

using Game.Content;

namespace Game.Sim;

public sealed partial class Trinkets
{
    /// <summary>Which of their hits counts double: every so-manyth. How hard whoever strikes them is stung and thrown back, and from how near, in tiles. And how many hearts the feather leaves them, and for how long nothing can strike them then.</summary>
    public const int EchoesEvery = 5, FeatherLeaves = 2;
    public const double Stings = 15, StungBack = 170, StingsWithin = 2.6, FeatherSafe = 1.2;

    int counted, heldUpOn = -1;

    /// <summary>One more hit of the player's has landed: true if it is the one that counts double.</summary>
    internal bool Echoes(Player player, double x, double y)
    {
        if (!player.Bag.Has(Trick.Echoes)) return false;
        if (++counted < EchoesEvery) return false;
        counted = 0;
        Tell(TrinketMoment.Echoes, x, y);
        return true;
    }

    /// <summary>True if the feather may hold them up still today.</summary>
    public bool FeatherHolds => s.Player.Bag.Has(Trick.Feather) && heldUpOn != Day;

    /// <summary>What would have been the last hit leaves them some hearts, once a day. It says whether it did.</summary>
    internal bool HoldsUp(Player player)
    {
        if (!FeatherHolds) return false;
        heldUpOn = Day;
        (player.Health, player.SafeFor) = (FeatherLeaves * Player.PerHeart, FeatherSafe);
        Tell(TrinketMoment.Feather, player.Body.X, player.Body.Y);
        s.Note(new Note(NoteKind.Spared, "The feather held you up"));
        return true;
    }

    /// <summary>Somebody has struck them: whoever did so from up close is stung.</summary>
    internal void Struck(Player player, Being? by)
    {
        StruckRares(player);
        if (by is not Mob { Alive: true } mob || !player.Bag.Has(Trick.Thorns)) return;
        double dx = mob.Body.X - player.Body.X, dy = mob.Body.Y - player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far > StingsWithin * TS) return;
        (double wayX, double wayY) = far > 1e-6 ? (dx / far, dy / far) : (0.0, 1.0);
        if (s.Fighting.Land(mob, new Hit(Stings, wayX * StungBack, wayY * StungBack, player))) Tell(TrinketMoment.Stings, mob.Body.X, mob.Body.Y);
    }
}
