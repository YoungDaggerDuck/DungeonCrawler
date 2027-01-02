// Calling up the fallen (decision 0256): the hexer sees a heap of bones near it and calls it up again, a second of it, standing still with its staff up. Any hit puts it off, so it is the one to get first; and as it falls, so do all it has called.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Calling
{
    /// <summary>How long a call takes, and when in it the heap hears it, in seconds; how near a heap must be, in tiles; and how many may be up at once that it has called.</summary>
    public const double Lasts = 1.25, HeardAt = 1.0, Within = 9;
    public const int Most = 3;

    /// <summary>How long it waits after a call before it does anything more, in seconds.</summary>
    const double RestsFrom = 1.8, RestsTo = 3.2;

    /// <summary>The heap it would call up now: the nearest that waits, with nothing between; nobody if it has as many as it can, or is not rested.</summary>
    internal static Mob? Wants(Mob mob, GameSession s)
    {
        if (!mob.Kind.CallsUp || mob.Rest > 0) return null;
        IReadOnlyList<Mob> all = s.Mobs.All;
        int up = 0;
        Mob? nearest = null;
        double least = Within * World.TS * Within * World.TS;
        for (int i = 0; i < all.Count; i++)
        {
            Mob o = all[i];
            if (o.CalledBy == mob.Id && (o.Alive || o.Up >= 0)) up++;
            if (!Heap.Waits(o)) continue;
            double far = Crowd.Far2(o, mob);
            if (far >= least || Collision.FirstTile(s.World, mob.Body.X, mob.Body.Y, o.Body.X, o.Body.Y, Layers.Terrain) != null) continue;
            (nearest, least) = (o, far);
        }
        return up < Most ? nearest : null;
    }

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        Mob? called = null;
        for (int i = 0; i < s.Mobs.All.Count && called == null; i++)
            if (s.Mobs.All[i].Id == mob.Calling) called = s.Mobs.All[i];
        if (mob.StateTime == 0) s.Sounds.At(Cues.HexCalls, mob.Body.X, mob.Body.Y);
        if (called != null) mob.Looks = (called.Body.X - mob.Body.X, called.Body.Y - mob.Body.Y);
        if (mob.StateTime < HeardAt && mob.StateTime + dt >= HeardAt && called != null && Heap.Waits(called))
        {
            called.CalledBy = mob.Id;
            Heap.Stirs(called, s);
        }
        if (mob.StateTime < Lasts) return MobState.Calls;
        (mob.Calling, mob.Rest) = (0, s.Random.Between(RestsFrom, RestsTo));
        return MobState.Chase;
    }
}
