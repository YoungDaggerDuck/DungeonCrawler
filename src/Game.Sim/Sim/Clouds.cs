// Clouds and pools (decision 0266): the spores a stoolie lets go of, and the sour sap a pitcher spits, or somebody throws. Each begins small, goes out as far as it goes, hangs there, and is gone; whoever of the other side is in it is harmed on a beat, however many of them they stand in, and has something of it in them for a while.
//
// As fires are (Fires.cs) they are hashed, and like shots they are not saved (decision 0024): each is gone in moments.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Clouds(GameSession s)
{
    /// <summary>The most there are at once: a new one takes the place of the oldest.</summary>
    public const int Most = 40;

    // Up the screen things are seen foreshortened, and so is a round on the ground.
    const double Flat = 1.25;

    readonly List<Cloud> all = [];
    int nextId = 1;

    // Seconds until they may do something to the player again, and to creatures: all of them at once.
    double yours, theirs;

    public IReadOnlyList<Cloud> All => all;

    /// <summary>One begins at a place on the ground: not in rock, and a pool not over water or a hole.</summary>
    public void Begins(CloudKind kind, double x, double y, Being of)
    {
        int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt(y / World.TS);
        if (s.World.IsWall(tx, ty) || kind.Lies && Tiles.NoFooting(s.World.GetTile(TileLayer.Ground, tx, ty))) return;
        if (all.Count >= Most) all.RemoveAt(0);
        all.Add(new Cloud { Id = nextId++, Kind = kind, X = x, Y = y, Of = of });
        s.Sounds.At(kind.Sound, x, y);
    }

    public void Step(double dt)
    {
        (yours, theirs) = (Math.Max(0, yours - dt), Math.Max(0, theirs - dt));
        Player player = s.Player;
        bool them = theirs <= 0, had = false;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Cloud cloud = all[i];
            cloud.Age += dt;
            if (cloud.Age >= cloud.Kind.Lasts - dt / 2)
            {
                all.RemoveAt(i);
                continue;
            }
            if (!cloud.Bites || cloud.Kind.Rains) continue;
            // (A web harms nobody: it only holds them up.)
            if (cloud.Kind.Harm <= 0)
            {
                if (player.Alive && !player.Airborne && Sides.Hostile(cloud.Of.Side, player.Side) && Holds(cloud, player)) player.Suffer(cloud.Kind.Ails, cloud.Kind.AilsFor);
                continue;
            }
            // (Whoever has air about their head breathes none of it, decision 0268; what lies on the ground is another matter.)
            if (!cloud.Kind.Lies && player.Bag.Breathes && cloud.Of.Side != Side.Player) continue;
            if (yours <= 0 && Sides.Hostile(cloud.Of.Side, player.Side) && Holds(cloud, player)
                && s.Fighting.Land(player, new Hit(cloud.Kind.Harm, 0, 0, null, Slight: true, Ails: cloud.Kind.Ails, AilsFor: cloud.Kind.AilsFor))) yours = cloud.Kind.Every;
            if (!them || cloud.Of.Side != Side.Player) continue;
            for (int k = 0; k < s.Mobs.All.Count; k++)
            {
                Mob mob = s.Mobs.All[k];
                if (!mob.Alive || mob.Airborne || !Sides.Hostile(Side.Player, mob.Side) || !Holds(cloud, mob)) continue;
                had = true;
                s.Fighting.Land(mob, new Hit(cloud.Kind.Harm, 0, 0, player, Slight: true));
                mob.BoundFor = Math.Max(mob.BoundFor, cloud.Kind.Slows);
            }
            // (One after another of them: whoever stands in two has the harm of both, which is what throwing two is for.)
            if (had) theirs = cloud.Kind.Every;
        }
    }

    static bool Holds(Cloud cloud, Being who)
    {
        double dx = who.Body.X - cloud.X, dy = (who.Body.Y + who.Body.HalfH - cloud.Y) * Flat, reach = cloud.Kind.ReachAt(cloud.Age) * World.TS + who.Body.HalfW;
        return dx * dx + dy * dy < reach * reach;
    }

    internal ulong Hash(ulong h)
    {
        if (yours > 0) h = Hashing.Mix(h, yours);
        if (theirs > 0) h = Hashing.Mix(h, -60 - theirs);
        foreach (Cloud cloud in all)
        {
            // (Its number is for its picture alone, and is counted from the opening of the world: it is not in it.)
            h = Hashing.Mix(h, 0xC10DUL ^ (ulong)(uint)Array.IndexOf(CloudKinds.All, cloud.Kind) << 16 ^ (ulong)(uint)cloud.Of.Side << 24);
            h = Hashing.Mix(h, cloud.X);
            h = Hashing.Mix(h, cloud.Y);
            h = Hashing.Mix(h, cloud.Age);
        }
        return h;
    }
}
