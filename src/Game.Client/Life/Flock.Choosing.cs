// What the meadow's birds choose (decision 0101; Flock.cs is the hub), as the film's World did: which tree, which perch,
// when to go down to the grass and where, whom to follow, when to take fright and where to go then; how many come, and
// where a new one comes from. Every draw is the flock's own generator's.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Life;

public sealed partial class Flock
{
    // ---- coming and going

    // Brings birds while there are trees for them (one to a tree, at most Most), the first ones already sitting, later ones
    // flying in from out of sight; lets go of one far from the player.
    void Gather(World world)
    {
        for (int i = birds.Count - 1; i >= 0; i--)
        {
            Bird b = birds[i];
            if (b.State != BirdState.Flying && Apart(b.X, b.Y, playerX, playerY) > LetGoPast * TS) Leave(b);
        }
        birds.RemoveAll(static b => b.State == BirdState.Away);
        int want = trees.Count >= 2 ? Math.Min(Most, trees.Count) : 0;
        if (want == 0) { filled = false; return; }
        if (!filled)
        {
            filled = true;
            while (birds.Count < want && Arrive(seated: true)) { }
            arriveAt = now + Uniform(4, 9);
            return;
        }
        if (birds.Count < want && now >= arriveAt)
        {
            Arrive(seated: false);
            arriveAt = now + Uniform(4, 9);
        }
    }

    // A new bird (or a pair): to a tree with room more than six tiles from the player, sitting there already or flying in
    // from beyond the trees away from the player. False if there is no room.
    bool Arrive(bool seated)
    {
        int total = 0;
        foreach (BirdKind k in Kinds) total += k.Weight;
        int pick = random.Below(total);
        BirdKind kind = Kinds[0];
        foreach (BirdKind k in Kinds) { if (pick < k.Weight) { kind = k; break; } pick -= k.Weight; }
        Bird first = Made(kind);
        Roost? tree = Arrival(first, kind.Pairs ? 2 : 1);
        if (tree == null) return false;
        birds.Add(first);
        Came++;
        Settle(first, tree, seated);
        if (kind.Pairs && Free(tree, first) >= 2)
        {
            Bird mate = Made(kind);
            mate.Leader = first;
            birds.Add(mate);
            Came++;
            Settle(mate, tree, seated);
        }
        return true;
    }

    Bird Made(BirdKind kind) => new() { Kind = kind, Id = ++ids, Bold = Uniform(kind.BoldLeast, kind.BoldMost), Face = random.Below(2) == 0 ? -1 : 1 };

    Roost? Arrival(Bird bird, int room)
    {
        int count = 0;
        foreach (Roost r in trees)
            if (Others(r, bird, null) + room <= 2 && Free(r, bird) >= room && Apart(r.MiddleX, r.Foot, playerX, playerY) > 6 * TS) count++;
        if (count == 0) return null;
        int pick = random.Below(count);
        foreach (Roost r in trees)
            if (Others(r, bird, null) + room <= 2 && Free(r, bird) >= room && Apart(r.MiddleX, r.Foot, playerX, playerY) > 6 * TS && pick-- == 0) return r;
        return null;
    }

    void Settle(Bird b, Roost tree, bool seated)
    {
        int perch = FreePerch(tree, b);
        if (seated)
        {
            tree.Taken[perch] = b;
            (b.State, b.Tree, b.Perch) = (BirdState.Perched, tree, perch);
            (b.X, b.Y, b.H) = (tree.Perches[perch].X, tree.Foot, tree.Foot - tree.Perches[perch].Y);
            b.Timer = Uniform(1.5, b.Kind.SitMost);
            b.NextEvent = Uniform(0.5, 3);
            return;
        }
        // From beyond the trees, on the far side from the player, high.
        double side = tree.MiddleX >= playerX ? 1 : -1;
        (b.X, b.Y, b.H) = (tree.MiddleX + side * 16 * TS, tree.Foot - 20, 60);
        b.State = BirdState.Flying;
        ToTree(b, tree, perch, fast: false);
    }

    // Lets a bird go: off its perch, out of the flock.
    void Leave(Bird b)
    {
        if (b.State == BirdState.Perched && b.Tree != null && b.Tree.Taken[b.Perch] == b) b.Tree.Taken[b.Perch] = null;
        if (b.State == BirdState.Flying && b.ToTree != null && b.ToPerch >= 0 && b.ToTree.Taken[b.ToPerch] == b) b.ToTree.Taken[b.ToPerch] = null;
        b.State = BirdState.Away;
    }

    // ---- choosing where to go

    Bird? Follower(Bird bird)
    {
        foreach (Bird o in birds) if (o.Leader == bird && o.State != BirdState.Away) return o;
        return null;
    }

    // Whether a tree has room for the bird and its mate: two birds to a tree at most.
    bool Room(Roost r, Bird bird)
    {
        Bird? mate = Follower(bird);
        return Others(r, bird, mate) + (mate != null ? 2 : 1) <= 2 && Free(r, bird) >= (mate != null ? 2 : 1);
    }

    // A tree to go to, not the one it is in, within twenty tiles, not too near the player: the nearest more likely
    // (`frightened`: the one farthest from the player, a little less for being far from the bird). Null if none.
    Roost? TreeFor(Bird bird, Roost? besides, bool frightened)
    {
        Roost? best = null;
        double bestScore = double.NegativeInfinity, weights = 0;
        foreach (Roost r in trees)
        {
            if (r == besides || !Room(r, bird)) continue;
            double d = Apart(bird.X, bird.Y, r.MiddleX, r.Foot);
            if (d > 20 * TS) continue;
            double fromPlayer = Apart(playerX, playerY, r.MiddleX, r.Foot) / TS;
            if (fromPlayer < bird.Kind.InTree + (frightened ? 3 : 1)) continue;
            if (frightened)
            {
                double score = fromPlayer - d / TS * 0.25;
                if (score > bestScore) (best, bestScore) = (r, score);
            }
            else
            {
                // A draw weighted by nearness, made in one pass: each tree replaces the choice by its share so far.
                double w = 1 / (1 + d / 120);
                weights += w;
                if (random.Next() * weights < w) best = r;
            }
        }
        return best;
    }

    // A spot on the grass under the sky with nothing on it: near the bird and clear of the player, or a few tiles from a
    // player who stands still. Null if none of forty tries finds one.
    (double X, double Y)? Spot(World world, Bird bird, bool nearPlayer)
    {
        for (int i = 0; i < 40; i++)
        {
            double x, y;
            if (nearPlayer)
            {
                double a = Uniform(0, 2 * Math.PI), r = Uniform(2.6, 3.4) * TS;
                (x, y) = (playerX + Math.Cos(a) * r, playerY + Math.Sin(a) * r * 0.7);
            }
            else
            {
                (x, y) = (bird.X + Uniform(-90, 90), bird.Y + Uniform(-60, 40));
                if (Apart(x, y, playerX, playerY) < (bird.Kind.OnGround + 1.5) * TS) continue;
            }
            if (Grassy(world, x, y)) return (x, y);
        }
        return null;
    }

    static bool Grassy(World world, double x, double y)
    {
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        ushort g = world.GetTile(TileLayer.Ground, tx, ty);
        return (g == Tiles.SkyGrass || g == Tiles.SkyDarkGrass || g == Tiles.SkyEarth)
            && world.GetTile(TileLayer.Object, tx, ty) == Tiles.None && world.GetTile(TileLayer.Wall, tx, ty) == Tiles.None;
    }

    // Its time to choose, perched or on the grass.
    void Decide(World world, Bird bird)
    {
        BirdKind k = bird.Kind;
        double r = random.Next();
        if (bird.State == BirdState.Perched)
        {
            if (r < k.Forage && Spot(world, bird, nearPlayer: false) is { } spot)
            {
                FlyTo(bird, spot.X, spot.Y, 0, BirdState.Ground, false, null, -1);
                return;
            }
            if (r < k.Forage + 0.2 && bird.Tree != null && Free(bird.Tree, bird) > 1)
            {
                int p = FreePerch(bird.Tree, bird, besides: bird.Perch);
                if (p >= 0) { ToTree(bird, bird.Tree, p, fast: false); return; }
            }
            if (TreeFor(bird, bird.Tree, frightened: false) is { } tree)
            {
                ToTree(bird, tree, FreePerch(tree, bird), fast: false);
                return;
            }
            bird.Timer = Uniform(k.SitLeast, k.SitMost);
        }
        else if (bird.State == BirdState.Ground)
        {
            if (TreeFor(bird, null, frightened: false) is { } tree) ToTree(bird, tree, FreePerch(tree, bird), fast: false);
            else bird.Timer = 2;
        }
    }

    // It takes fright: to the tree farthest from the player, or away if there is none; and those near it often go too, each
    // a moment later, the bolder less often.
    void Frighten(Bird bird)
    {
        Frights++;
        if (TreeFor(bird, bird.State == BirdState.Perched ? bird.Tree : null, frightened: true) is { } tree)
            ToTree(bird, tree, FreePerch(tree, bird), fast: true);
        else
        {
            double side = playerX > bird.X ? -1 : 1;
            FlyTo(bird, bird.X + side * 24 * TS, bird.Y - 40, 70, BirdState.Away, true, null, -1);
        }
        foreach (Bird o in birds)
            if (o != bird && (o.State == BirdState.Perched || o.State == BirdState.Ground) && o.AlarmAt < 0
                && Apart(o.X, o.Y, bird.X, bird.Y) < 5 * TS && random.Next() < 0.75 * (1 - 0.5 * o.Bold))
                o.AlarmAt = now + Uniform(0.12, 0.6);
    }
}
