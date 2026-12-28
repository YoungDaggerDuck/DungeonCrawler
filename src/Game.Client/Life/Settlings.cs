// How much of what settles lies on whom (decision 0178): the player, whoever fights beside them, the beasts near. It is told by their steps and by nothing else: a step on what throws it up puts some on, a step anywhere else takes some off, and whoever stands still keeps what they have. A blow shakes some of it off, and so does going as
// ravens. It is the client's alone, as birds are (decision 0101): it decides nothing, so it is neither saved nor hashed. Should a land ever make somebody cold, the amount moves into the simulation, and all that is seen of it stays as it is.
//
// One kind lies on one body at a time: walking from ash into snow, the ash goes twice as fast, and the snow comes when it is gone.

using Engine;
using Game.Art;
using Game.Worlds;

namespace Game.Life;

public sealed class Settlings
{
    /// <summary>The player's number, and that of whoever goes with them; a creature has its own.</summary>
    public const int You = -1, Friend = -2;

    /// <summary>The most bodies it keeps count of; whoever was seen the longest ago is forgotten first. And how far somebody may go at once and be taken to have walked, in pixels.</summary>
    const int Most = 48, Walkable = 3 * World.TS;

    struct One
    {
        public int Who;
        public SettleKind? Kind;
        public double Much, X, Y, Last;
        public int Level;
    }

    /// <summary>What lies on somebody: of what, in how many of SettleArt.Levels, and how many of those it was before this moment, if some has just gone.</summary>
    public readonly record struct Lying(SettleKind? Kind, int Level, int Was);

    readonly One[] all = new One[Most];
    int count;

    int Find(int who)
    {
        for (int k = 0; k < count; k++)
            if (all[k].Who == who) return k;
        return -1;
    }

    /// <summary>What lies on somebody now.</summary>
    public Lying On(int who) => Find(who) is >= 0 and var k ? new Lying(all[k].Kind, all[k].Level, all[k].Level) : default;

    /// <summary>Somebody is at a place, on a ground that throws something up or does not: the way they came since the last time puts some on them or takes some off.</summary>
    public Lying Goes(int who, double x, double y, SettleKind? thrownUp, double clock)
    {
        int k = Find(who);
        if (k < 0)
        {
            // Nobody is kept count of on whom nothing can come.
            if (thrownUp == null) return default;
            if (count < Most) k = count++;
            else
                for (int other = k = 0; other < Most; other++)
                    if (all[other].Last < all[k].Last) k = other;
            all[k] = new One { Who = who, X = x, Y = y, Last = clock };
        }
        ref One one = ref all[k];
        double dx = x - one.X, dy = y - one.Y, way = Math.Sqrt(dx * dx + dy * dy);
        // Somebody who was away for a while, or was put somewhere else, has walked no way.
        double steps = way > Walkable || clock - one.Last > 2 || clock < one.Last ? 0 : way / World.TS;
        (one.X, one.Y, one.Last) = (x, y, clock);
        if (thrownUp != null && (one.Kind == null || one.Kind == thrownUp || one.Much <= 0)) (one.Kind, one.Much) = (thrownUp, Math.Min(1, one.Much + steps * thrownUp.Comes));
        else if (one.Kind is { } kind) one.Much = Math.Max(0, one.Much - steps * kind.Goes * (thrownUp != null ? 2 : 1));
        return Told(ref one);
    }

    /// <summary>Shakes a share of all there is room for off somebody.</summary>
    public Lying Shake(int who, double share)
    {
        int k = Find(who);
        if (k < 0) return default;
        all[k].Much = Math.Max(0, all[k].Much - share);
        return Told(ref all[k]);
    }

    /// <summary>Puts so much of a kind on somebody: for a test, or a film.</summary>
    public void Put(int who, SettleKind kind, double much, double x, double y, double clock)
    {
        Goes(who, x, y, kind, clock);
        int k = Find(who);
        (all[k].Kind, all[k].Much) = (kind, much);
        Told(ref all[k]);
    }

    public void Clear() => count = 0;

    static Lying Told(ref One one)
    {
        int was = one.Level;
        one.Level = one.Much <= 1e-9 ? 0 : Math.Clamp((int)Math.Ceiling(one.Much * SettleArt.Levels - 1e-6), 1, SettleArt.Levels);
        return new Lying(one.Kind, one.Level, was);
    }
}
