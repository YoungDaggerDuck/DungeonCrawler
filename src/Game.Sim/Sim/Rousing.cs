// What the light of a lantern-keeper does (decision 0265; "The dead near its light get up again; strike the lantern out and they lie still"): every heap of bones it falls on gets up, with nothing that calls it but the light. So none of them stays down while it burns. Whoever strikes the keeper puts its lantern out: what it has got up
// falls where it stands, and until the lantern burns again the keeper stands there and sees to it.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Rousing
{
    /// <summary>For how long the lantern is out, and how much of that the keeper bends over it to light it, in seconds.</summary>
    public const double OutFor = 4.2, LightsFor = 0.8;

    internal static void Step(Mob mob, GameSession s, double dt)
    {
        if (!mob.Alive) return;
        if (mob.Out > 0)
        {
            mob.Out = mob.Out - dt < dt / 2 ? 0 : mob.Out - dt;
            if (mob.Out == 0) s.Sounds.At(Cues.LanternLit, mob.Body.X, mob.Body.Y);
            return;
        }
        double far = mob.Kind.Rouses * World.TS;
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
        {
            Mob o = all[i];
            if (!Heap.Waits(o) || Crowd.Far2(o, mob) > far * far || Collision.FirstTile(s.World, mob.Body.X, mob.Body.Y, o.Body.X, o.Body.Y, Layers.Terrain) != null) continue;
            o.CalledBy = mob.Id;
            Heap.Stirs(o, s);
        }
    }

    /// <summary>Its lantern goes out, because it was struck, or for good: and all that it has got up lie down.</summary>
    internal static void GoesOut(Mob mob, GameSession s)
    {
        if (mob.Out <= 0) s.Sounds.At(Cues.LanternOut, mob.Body.X, mob.Body.Y);
        mob.Out = OutFor;
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
            if (all[i] is { } other && other.CalledBy == mob.Id && other != mob) other.Collapses();
    }
}
