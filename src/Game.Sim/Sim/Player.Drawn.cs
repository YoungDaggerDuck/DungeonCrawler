// The player on a weaver's thread (Player.cs is the hub; decision 0268): it has met them, and they are drawn in to her over the ground, as far as there is room before her. They can strike all the while, and be struck.

using Game.Worlds;

namespace Game.Sim;

public sealed partial class Player
{
    /// <summary>How fast a thread draws them in, in art pixels a second; and how near to her they come to their feet, in tiles.</summary>
    public const double DrawnAt = 13.5 * World.TS, DrawnUpTo = 1.15;

    /// <summary>A thread has met them. It says whether it has them.</summary>
    internal bool DrawnTo(Mob by)
    {
        if (!Alive || IsGoing || IsRavens || SwallowedBy != 0 || s.Riding.Holds || s.OldShells.Holds) return false;
        double dx = by.Body.X - Body.X, dy = by.Body.Y - Body.Y, far = Math.Sqrt(dx * dx + dy * dy) - DrawnUpTo * World.TS;
        if (far < 6 || LandsAt(dx, dy, far, 6) is not { } there) return false;
        double goes = Math.Sqrt((there.X - Body.X) * (there.X - Body.X) + (there.Y - Body.Y) * (there.Y - Body.Y));
        Going = new Going(GoingKind.Drawn, 0, goes / DrawnAt, Body.X, Body.Y, there.X, there.Y, by.Body.X, by.Body.Y);
        return true;
    }

    // A tick on it; it says whether it was one.
    bool IsDrawn(double dt)
    {
        if (Going.Kind != GoingKind.Drawn) return false;
        Going = Going with { Since = Going.Since + dt };
        (Body.VX, Body.VY) = (0, 0);
        double u = Going.Part;
        (Body.X, Body.Y) = (Going.FromX + (Going.ToX - Going.FromX) * u, Going.FromY + (Going.ToY - Going.FromY) * u);
        if (u >= 1) Going = default;
        return true;
    }
}
