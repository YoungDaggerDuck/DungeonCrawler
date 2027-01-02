// Burning ground (decision 0114): the small fires an ember slime leaves where it lands and where it bursts. Each burns a few
// seconds and is gone, and whoever of the player's side stands in one is burnt, a little, as often as they can be hurt. They
// are hashed, and like the shots they are not saved (decision 0024): each is gone in moments.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Fires(GameSession s)
{
    /// <summary>Seconds a fire burns, how near its middle it burns in tiles, the harm it does, and the seconds between two burns.</summary>
    public const double Lasts = 3.6, Reach = 0.45, Harm = 4, BurnsEvery = 0.5;

    /// <summary>The most that burn at once: a new one puts out the oldest.</summary>
    public const int Most = 48;

    readonly List<Fire> all = [];

    public IReadOnlyList<Fire> All => all;

    int nextId = 1;

    // Seconds until the player may be burnt again, by whichever fire.
    double wait;

    /// <summary>Lights the ground at a place, if there is ground there to burn on and nothing solid: not water, waded or not, nor a pit.</summary>
    public void Light(double x, double y, double lasts = Lasts, bool thrown = false)
    {
        int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt(y / World.TS);
        ushort ground = s.World.GetTile(TileLayer.Ground, tx, ty);
        if (s.World.IsWall(tx, ty) || Tiles.NoFooting(ground) || Tiles.IsStarWater(ground) || Tiles.IsWade[ground]) return;
        // One already burning there burns on from the beginning.
        for (int i = 0; i < all.Count; i++)
        {
            double dx = all[i].X - x, dy = all[i].Y - y;
            if (dx * dx + dy * dy < 25) { all.RemoveAt(i); break; }
        }
        if (all.Count >= Most) all.RemoveAt(0);
        all.Add(new Fire { Id = nextId++, X = x, Y = y, Lasts = lasts, Thrown = thrown });
    }

    /// <summary>Rain falls round a place, so far in tiles: what burns there is out (decision 0269).</summary>
    internal void Douses(double x, double y, double reach)
    {
        for (int i = all.Count - 1; i >= 0; i--)
        {
            double dx = all[i].X - x, dy = all[i].Y - y;
            if (dx * dx + dy * dy >= reach * World.TS * reach * World.TS) continue;
            s.Sounds.At(Cues.FireHisses, all[i].X, all[i].Y, 0.6);
            all.RemoveAt(i);
        }
    }

    /// <summary>What one out of a jar does to a creature that stands in it, each time it burns it (decision 0236): that burns whoever is in it, the one who threw it too.</summary>
    public const double ThrownHarm = 7;

    // Seconds until those out of a jar burn whatever stands in them again: all of them at once.
    double thrownWait;

    /// <summary>One tick: each burns on, and burns the player if they stand in it.</summary>
    public void Step(double dt)
    {
        Player player = s.Player;
        wait = Math.Max(0, wait - dt);
        Scorch(dt);
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Fire fire = all[i];
            fire.Age += dt;
            if (fire.Age >= fire.Lasts)
            {
                all.RemoveAt(i);
                continue;
            }
            double dx = player.Body.X - fire.X, dy = player.Body.Y + player.Body.HalfH - fire.Y, reach = Reach * World.TS;
            if (wait <= 0 && dx * dx + dy * dy < reach * reach && !player.Bag.Has(Trick.Soles) && s.Fighting.Land(player, new Hit(Harm, 0, 0, null, Slight: true))) wait = BurnsEvery;
        }
    }

    // Creatures in what has been thrown: each once a beat, however many fires it stands in. (What is of fire itself takes nothing.)
    void Scorch(double dt)
    {
        thrownWait = Math.Max(0, thrownWait - dt);
        if (thrownWait > 0) return;
        bool any = false;
        for (int i = 0; i < all.Count && !any; i++) any = all[i].Thrown;
        if (!any) return;
        thrownWait = BurnsEvery;
        double reach = (Reach + 0.15) * World.TS;
        for (int k = 0; k < s.Mobs.All.Count; k++)
        {
            Mob mob = s.Mobs.All[k];
            if (!mob.Alive || mob.Airborne || mob.Side != Side.Wild || mob.Kind.Burns) continue;
            for (int i = 0; i < all.Count; i++)
            {
                double dx = mob.Body.X - all[i].X, dy = mob.Body.Y + mob.Body.HalfH - all[i].Y;
                if (!all[i].Thrown || dx * dx + dy * dy >= reach * reach) continue;
                s.Fighting.Land(mob, new Hit(ThrownHarm, 0, 0, s.Player, Slight: true));
                break;
            }
        }
    }

    internal ulong Hash(ulong h)
    {
        if (wait > 0) h = Hashing.Mix(h, wait);
        if (thrownWait > 0) h = Hashing.Mix(h, -40 - thrownWait);
        foreach (Fire fire in all)
        {
            // (Its number is for its picture alone, and is counted from the opening of the world: it is not in it.)
            h = Hashing.Mix(h, 0xF12EUL);
            h = Hashing.Mix(h, fire.X);
            h = Hashing.Mix(h, fire.Y);
            h = Hashing.Mix(h, fire.Age);
            h = Hashing.Mix(h, fire.Lasts);
            if (fire.Thrown) h = Hashing.Mix(h, 0x7480UL);
        }
        return h;
    }
}
