// Hives (Sites.cs is the hub; the owner's choice of 29 December 2026). The honey of one is there for whoever takes it, and it has more after a day (the growth table's). But the bees remember for a while: take from another before they have forgotten, or knock a hive over, and all of them come. They are fast and
// they sting, one can beat them off, and they lose whoever gets into water, or keeps out of reach long enough.
//
// There are two better ways (decision 0233). A fire beside a hive smokes, and in smoke bees are drowsy: whoever takes the honey then is not noticed. And whoever brings them a flower is a friend: some of them come along for a minute and a half,
// and go for whatever is after that friend.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>How long bees remember, in seconds; and how long they are after somebody.</summary>
    public const double RemembersFor = 75, AfterThemFor = 10;

    /// <summary>How near a fire must be to a hive to smoke it, in tiles; for how long bees come along with whoever brought them a flower, in seconds; how fast they fly and how far from that friend they go, in art pixels; and how often they sting, and how hard.</summary>
    public const int SmokesWithin = 2;
    public const double SwarmFor = 90, SwarmFlies = 170, SwarmSees = 6 * TS, SwarmStings = 0.4, SwarmHarm = 5;

    // Seconds until the bees have forgotten that somebody took from them.
    double stirred;

    SiteSwarm? swarm;

    /// <summary>The bees that have come along with the player; nothing if none have.</summary>
    public SiteSwarm? Swarm => swarm;

    /// <summary>Whether there is smoke about a hive: a fire within two tiles of it.</summary>
    public bool Drowsy(int x, int y)
    {
        for (int j = -SmokesWithin; j <= SmokesWithin; j++)
            for (int i = -SmokesWithin; i <= SmokesWithin; i++)
                if (Tiles.IsFire[s.World.GetTile(TileLayer.Object, x + i, y + j)]) return true;
        return false;
    }

    // E at a hive: a flower in the hand is for the bees, else it is the honey one is after.
    bool UsesHive(int x, int y) => s.Player.Held.Item == Items.Bloom ? BringsFlower(x, y) : TakeHoney(x, y);

    bool BringsFlower(int x, int y)
    {
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS;
        if (stirred > 0 && !Drowsy(x, y))
        {
            s.Note(new Note(NoteKind.Told, "They want nothing from you just now"));
            return true;
        }
        s.Player.Bag.Take(s.Player.Slot, 1);
        swarm = new SiteSwarm(fx, fy - 6, SwarmFor, 0);
        s.Sounds.At(Cues.BeesCome, fx, fy - 6);
        Tell(SiteMoment.BeesCome, fx, fy);
        s.Note(new Note(NoteKind.Told, "The bees like it. Some of them come along"));
        return true;
    }

    // They stay about their friend, and go for whatever is after them.
    void StepSwarm(double dt)
    {
        if (swarm is not { } w) return;
        Player p = s.Player;
        double left = w.Left - dt, next = Math.Max(0, w.Next - dt);
        if (left <= 0 || !p.Alive || InWater())
        {
            swarm = null;
            Tell(SiteMoment.BeesGo, w.X, w.Y);
            return;
        }
        Mob? foe = null;
        double least = SwarmSees * SwarmSees;
        for (int k = 0; k < s.Mobs.All.Count; k++)
        {
            Mob mob = s.Mobs.All[k];
            if (!mob.Alive || mob.Side != Side.Wild || mob.State is MobState.Idle or MobState.Dying || mob.Kind.Id == Creatures.Bees) continue;
            double mx = mob.Body.X - p.Body.X, my = mob.Body.Y - p.Body.Y, far = mx * mx + my * my;
            if (far < least) (least, foe) = (far, mob);
        }
        double dx = (foe?.Body.X ?? p.Body.X) - w.X, dy = (foe?.Body.Y ?? p.Body.Y) - w.Y, off = Math.Sqrt(dx * dx + dy * dy), goes = Math.Min(off, Math.Min(SwarmFlies, 30 + 5 * off) * dt);
        (double x, double y) = off < 1e-6 ? (w.X, w.Y) : (w.X + dx / off * goes, w.Y + dy / off * goes);
        if (foe != null && off < 10 + foe.Body.HalfW && next <= 0)
        {
            next = SwarmStings;
            s.Fighting.Land(foe, new Hit(SwarmHarm, 0, 0, p, Slight: true));
        }
        swarm = new SiteSwarm(x, y, left, next);
    }

    /// <summary>True while the bees remember that somebody has taken from them.</summary>
    public bool Stirred => stirred > 0;

    bool TakeHoney(int x, int y)
    {
        s.World.SetTile(TileLayer.Object, x, y, Tiles.HiveEmpty);
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS;
        s.Drops.Burst(Items.Honey, 2 + s.Random.Below(2), fx, fy + 2);
        s.Sounds.At(Cues.HoneyTaken, fx, fy - 6);
        Tell(SiteMoment.HoneyTaken, fx, fy);
        if (Drowsy(x, y)) return true;
        if (stirred > 0) Rise(fx, fy - 8);
        else s.Note(new Note(NoteKind.Told, "The bees grow restless. Leave the other hives be"));
        stirred = RemembersFor;
        return true;
    }

    /// <summary>A hive that had honey in it has been struck to pieces: its bees come out at once.</summary>
    internal void HiveBroken(int x, int y)
    {
        Rise((x + 0.5) * TS, (y + 1) * TS - 8);
        stirred = RemembersFor;
    }

    void Rise(double x, double y)
    {
        Mob bees = s.Mobs.Spawn(Creatures.Bees, x, y, roaming: true);
        bees.Enter(MobState.Chase);
        s.Sounds.At(Cues.BeesRise, x, y);
        Tell(SiteMoment.BeesRise, x, y);
    }

    void StepBees(double dt)
    {
        stirred = Math.Max(0, stirred - dt);
        StepSwarm(dt);
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Mob mob = all[i];
            if (mob.Kind.Id != Creatures.Bees || !mob.Alive) continue;
            mob.Lived += dt;
            if (mob.Lived < AfterThemFor && !InWater()) continue;
            Tell(SiteMoment.BeesGo, mob.Body.X, mob.Body.Y);
            s.Mobs.LetGo(mob);
        }
    }

    // In water, to the shins or to the chin: bees do not go there.
    bool InWater()
    {
        int x = Engine.Num.FloorToInt(s.Player.Body.X / TS), y = Engine.Num.FloorToInt((s.Player.Body.Y + s.Player.Body.HalfH - 1) / TS);
        return Bathes || Tiles.IsWade[s.World.GetTile(TileLayer.Ground, x, y)] && s.World.GetTile(TileLayer.Floor, x, y) == Tiles.None;
    }
}
