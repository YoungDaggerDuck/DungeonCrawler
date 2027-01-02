// What is thrown and does something where it comes down (Kit.cs is the hub; decision 0236): a bomb, that lies there with its fuse burning and then takes everything round it along; a jar of fire, that burns the floor for a while; a berry, that sticks and glows.
//
// A bomb breaks what a bronze pick would (Power), and gives what that would give; a chest with something in it, and what cannot be dug at all, it leaves as they are. Whoever is near is hurt by how near: whoever threw it too. And one bomb sets off the next.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Kit
{
    /// <summary>What a bomb breaks rock like; what of its harm is left at the edge of it; what of it whoever is on the thrower's own side takes; and how much further than rock it reaches somebody, in tiles.</summary>
    public const int Power = 400;
    public const double AtTheEdge = 0.4, OwnShare = 0.5, FurtherOff = 0.8;

    readonly List<LitBomb> bombs = [];

    /// <summary>The bombs that lie about, with their fuses burning.</summary>
    public IReadOnlyList<LitBomb> Bombs => bombs;

    // Under so many tiles round it burns in one place alone.
    const double OneFire = 1;

    /// <summary>Something that was thrown has come down, and does there what it does beside a blow (Flight.cs).</summary>
    internal void ComesDown(ShotKind kind, double x, double y, bool wild = false)
    {
        if (kind.Fuse > 0)
        {
            bombs.Add(new LitBomb(kind, x, y, kind.Fuse));
            Tell(KitMoment.BombLies, x, y);
        }
        if (kind.Burns > 0 && kind.Burns < OneFire)
        {
            // A coal out of somebody's tongs (decision 0257): one small fire, and it is none of the player's.
            s.Fires.Light(x, y, kind.BurnsFor);
            Tell(KitMoment.CoalBursts, x, y);
        }
        else if (kind.Burns > 0) Burns(kind, x, y, thrown: !wild);
        if (Tiles.Named(kind.Sets) is { } sets) Sticks(sets, x, y);
    }

    void StepBombs(double dt)
    {
        for (int k = 0; k < bombs.Count; k++)
        {
            LitBomb bomb = bombs[k];
            bombs[k] = bomb with { Left = bomb.Left - dt };
            if (bomb.Left - dt > dt / 2) continue;
            bombs.RemoveAt(k--);
            GoesOff(bomb);
        }
    }

    void GoesOff(in LitBomb bomb)
    {
        double reach = bomb.Kind.Blasts, x = bomb.X, y = bomb.Y;
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS), far = (int)Math.Ceiling(reach), broke = 0;
        // From the middle out, so that what stands on something is gone before that is.
        for (int ring = 0; ring <= far; ring++)
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i++)
                {
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) != ring) continue;
                    double dx = (tx + i + 0.5) * TS - x, dy = (ty + j + 0.5) * TS - y;
                    if (dx * dx + dy * dy > reach * reach * TS * TS || s.Digging.TargetAt(tx + i, ty + j) is not { Layer: not TileLayer.Floor } target) continue;
                    if (target.Kind.Threshold >= Power || target.Kind.Stores || target.Kind.Handy > 0 || target.Kind.Id == Tiles.BuriedCross) continue;
                    if (s.Digging.Strike(tx + i, ty + j, Power, 99, heard: false) == Strike.Broke) broke++;
                }
        // Whoever is near: all sides alike, but its thrower's half as hard.
        double wide = (reach + FurtherOff) * TS;
        foreach (Being being in s.Fighting.Near(x - wide, y - wide, x + wide, y + wide).ToArray())
        {
            double dx = being.Body.X - x, dy = being.Body.Y - y, off = Math.Sqrt(dx * dx + dy * dy);
            if (off > wide + being.HurtRadius || being.Side == Side.Critter) continue;
            double share = 1 - (1 - AtTheEdge) * Math.Clamp(off / wide, 0, 1), harm = bomb.Kind.Harm * share * (being.Side == Side.Player ? OwnShare : 1);
            (double px, double py) = off > 1e-6 ? (dx / off, dy / off) : (0, 1);
            // (Who threw it is said for whoever is hostile to them alone: a hit from one's own side would not land.)
            s.Fighting.Land(being, new Hit(harm, px * bomb.Kind.Push * share, py * bomb.Kind.Push * share, being.Side == Side.Player ? null : s.Player, Breaks: true));
        }
        // What lies about flies, and another bomb goes with this one.
        for (int k = 0; k < s.Drops.All.Count; k++)
        {
            Drop drop = s.Drops.All[k];
            double dx = drop.Body.X - x, dy = drop.Body.Y - y, off = Math.Sqrt(dx * dx + dy * dy);
            if (off > wide) continue;
            // Out and up, each its own way: what one block was does not lie where the block stood.
            double fast = s.Random.Between(40.0, 190.0), aside = s.Random.Between(-90.0, 90.0);
            (double ox, double oy) = off > 1 ? (dx / off, dy / off) : (0, 1);
            (drop.Body.VX, drop.Body.VY) = (drop.Body.VX + ox * fast - oy * aside, drop.Body.VY + oy * fast + ox * aside);
            (drop.H, drop.VH) = (Math.Max(drop.H, 1), drop.VH + s.Random.Between(20.0, 90.0));
        }
        for (int k = 0; k < bombs.Count; k++)
        {
            double dx = bombs[k].X - x, dy = bombs[k].Y - y;
            if (dx * dx + dy * dy <= wide * wide) bombs[k] = bombs[k] with { Left = Math.Min(bombs[k].Left, 0.12) };
        }
        Tell(KitMoment.BombBursts, x, y, broke);
    }

    /// <summary>How near a pick's powder has to go off to hurt somebody, in tiles, and how much it does.</summary>
    public const double PopsNear = 1.7, PopsHarm = 46;

    /// <summary>The powder in a pick goes off (decision 0284): the eight blocks round the one it met go too, if the pick breaks such, and whoever is hostile and near is thrown back. It hurts nobody else.</summary>
    internal void Pops(int tx, int ty, int power)
    {
        double x = (tx + 0.5) * TS, y = (ty + 0.5) * TS, near = PopsNear * TS;
        int broke = 0;
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
            {
                if (i == 0 && j == 0 || s.Digging.TargetAt(tx + i, ty + j) is not { Layer: TileLayer.Wall } target || target.Kind.Threshold >= power) continue;
                if (s.Digging.Strike(tx + i, ty + j, power, 99, heard: false) == Strike.Broke) broke++;
            }
        foreach (Being being in s.Fighting.Near(x - near, y - near, x + near, y + near).ToArray())
        {
            double dx = being.Body.X - x, dy = being.Body.Y - y, off = Math.Sqrt(dx * dx + dy * dy);
            if (!Sides.Hostile(Side.Player, being.Side) || off > near + being.HurtRadius) continue;
            (double px, double py) = off > 1e-6 ? (dx / off, dy / off) : (0, 1);
            s.Fighting.Land(being, new Hit(PopsHarm, px * 320, py * 320, s.Player, Breaks: true));
        }
        Tell(KitMoment.PickBursts, x, y, broke);
    }

    // Fires in a round about the place: one in the middle, and two rings, each a little out of line with the last.
    void Burns(ShotKind kind, double x, double y, bool thrown)
    {
        s.Fires.Light(x, y, kind.BurnsFor, thrown);
        for (int ring = 1; ring <= 2; ring++)
        {
            int many = ring * 5;
            for (int k = 0; k < many; k++)
            {
                double turn = (k + 0.5 * (ring - 1)) * 2 * Math.PI / many, out_ = kind.Burns * TS * (ring == 1 ? 0.5 : 0.95), fx = x + StableMath.Cos(turn) * out_, fy = y + StableMath.Sin(turn) * out_ * 0.85;
                if (Collision.Clear(s.World, x, y, fx, fy)) s.Fires.Light(fx, fy, kind.BurnsFor * (ring == 1 ? 0.95 : 0.8), thrown);
            }
        }
        Tell(KitMoment.JarBursts, x, y);
    }

    // On the tile it came down on, or the nearest one beside it with nothing on it; if there is none, it lies there to be picked up.
    void Sticks(TileKind sets, double x, double y)
    {
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        if (Nearest.Tile(tx, ty, 1, (u, v) => !s.World.IsWall(u, v) && s.World.GetTile(TileLayer.Object, u, v) == Tiles.None && s.World.GetTile(TileLayer.Ground, u, v) != Tiles.None && s.World.ChunkAt(u, v) != null) is not { } at)
        {
            if (Items.Named(sets.Drops) is { } item) s.Drops.Burst(item.Id, 1, x, y);
            return;
        }
        s.World.SetTile(TileLayer.Object, at.X, at.Y, sets.Id);
        Tell(KitMoment.BerrySticks, (at.X + 0.5) * TS, (at.Y + 0.7) * TS);
    }
}
