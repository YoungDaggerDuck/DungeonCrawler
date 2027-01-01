// A creature whose head is on a vine (decision 0266; the snapper: "has a "long" vine and can reach up to 2-3 tiles (root stays) head tries to reach and attack"). Its body is its head: that is what bites, and what can be struck, wherever it is. Where it grows is its root. The head goes out with a blow that runs (Charge.cs), stays where it bit for as long as the blow lasts, and goes home.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Mob
{
    /// <summary>Where it grows, in art pixels.</summary>
    public (double X, double Y) Root { get; internal set; }

    /// <summary>Whether its head is where it grows, and not out on its vine.</summary>
    public bool IsHome => (Body.X - Root.X) * (Body.X - Root.X) + (Body.Y - Root.Y) * (Body.Y - Root.Y) < 1;

    /// <summary>A tick in which nothing moves it but its vine: home it goes, at its own pace, unless it is biting or has died out there.</summary>
    internal void GoesHome(double dt)
    {
        (PushX, PushY, Body.VX, Body.VY) = (0, 0, 0, 0);
        if (State is MobState.Attack or MobState.Dying) return;
        double dx = Root.X - Body.X, dy = Root.Y - Body.Y, far = Math.Sqrt(dx * dx + dy * dy), step = Kind.Speed * dt;
        if (far <= step) (Body.X, Body.Y) = (Root.X, Root.Y);
        else (Body.X, Body.Y) = (Body.X + dx / far * step, Body.Y + dy / far * step);
    }
}
