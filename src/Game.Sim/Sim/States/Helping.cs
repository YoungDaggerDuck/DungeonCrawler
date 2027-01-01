// What a goblin does for the others (decision 0257): the witch mends whoever of them is hurt, or makes one furious who is in the middle of it; the runt blows its horn, once, and all of them that are near know where to. Each takes a while and is seen coming, and any hit puts them off it.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Helping
{
    /// <summary>How long it takes, and when in it it is done, in seconds: the witch's, and the horn's.</summary>
    public const double Lasts = 1.15, DoneAt = 0.80, Blows_ = 1.30, HeardAt = 0.50;

    /// <summary>How near whoever she helps must be, in tiles; under what share of its health one is hurt enough for it, and how much of it she gives back; for how long one is furious.</summary>
    public const double Within = 8.5, Hurt = 0.72, Gives = 0.38, FuriousFor = 7;

    /// <summary>How far a horn is heard, in tiles, through rock and all; and for how long they come on though they see nobody, in seconds.</summary>
    public const double HornHeard = 20, ComeFor = 9;

    const double RestsFrom = 3.0, RestsTo = 4.8;

    /// <summary>Whether it does something of the kind now: whom she would help, by number; 0 for the horn; nothing if there is nothing to do.</summary>
    internal static int? Wants(Mob mob, GameSession s)
    {
        if (mob.Rest > 0) return null;
        if (mob.Kind.Horn) return mob.Spent ? null : 0;
        if (!mob.Kind.Mends) return null;
        // Whoever is hurt worst; or else whoever is nearest to them and is not furious yet.
        IReadOnlyList<Mob> all = s.Mobs.All;
        Mob? hurt = null, next = null;
        double worst = Hurt, least = double.MaxValue;
        for (int i = 0; i < all.Count; i++)
        {
            Mob o = all[i];
            if (o == mob || !o.Alive || !Creatures.IsGoblin(o.Kind.Id) || o.Kind.Horn || o.State is MobState.Idle or MobState.Calls || Crowd.Far2(o, mob) > Within * World.TS * Within * World.TS) continue;
            if (Collision.FirstTile(s.World, mob.Body.X, mob.Body.Y, o.Body.X, o.Body.Y, Layers.Terrain) != null) continue;
            double share = o.Health / o.MaxHealth, far = Crowd.Far2(o, mob);
            if (share < worst) (worst, hurt) = (share, o);
            if (o.Fury <= 0 && (o.Kind.Shoots.Length == 0 || o.Kind.Moves.Length > 0) && far < least) (least, next) = (far, o);
        }
        return (hurt ?? next)?.Id;
    }

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        if (kind.Horn) return Horn(mob, s, dt);
        Mob? other = null;
        for (int i = 0; i < s.Mobs.All.Count && other == null; i++)
            if (s.Mobs.All[i].Id == mob.Calling && s.Mobs.All[i].Alive) other = s.Mobs.All[i];
        if (mob.StateTime == 0) s.Sounds.At(Cues.GoblinChants, mob.Body.X, mob.Body.Y);
        if (other != null) mob.Looks = (other.Body.X - mob.Body.X, other.Body.Y - mob.Body.Y);
        if (mob.StateTime < DoneAt && mob.StateTime + dt >= DoneAt && other != null)
        {
            bool mends = other.Health < other.MaxHealth * Hurt;
            if (mends) other.Health = Math.Min(other.MaxHealth, other.Health + Gives * other.MaxHealth);
            else other.Fury = FuriousFor;
            s.Sounds.At(mends ? Cues.GoblinMends : Cues.GoblinRages, other.Body.X, other.Body.Y);
            s.Fighting.Helps(mob, other, mends);
        }
        if (mob.StateTime < Lasts) return MobState.Calls;
        (mob.Calling, mob.Rest) = (0, s.Random.Between(RestsFrom, RestsTo));
        return MobState.Chase;
    }

    // The horn: all of them within hearing are after whoever it has seen, and it is off.
    static MobState Horn(Mob mob, GameSession s, double dt)
    {
        if (mob.StateTime == 0) s.Sounds.At(Cues.GoblinHorn, mob.Body.X, mob.Body.Y);
        if (mob.StateTime < HeardAt && mob.StateTime + dt >= HeardAt)
        {
            mob.Spent = true;
            for (int i = 0; i < s.Mobs.All.Count; i++)
            {
                Mob o = s.Mobs.All[i];
                if (o.Inside && Crowd.Far2(o, mob) < HornHeard * World.TS * HornHeard * World.TS) s.Camps.HearsHorn(o.Camp);
                if (o == mob || !o.Alive || o.Inside || !Creatures.IsGoblin(o.Kind.Id) || o.State != MobState.Idle || Crowd.Far2(o, mob) > HornHeard * World.TS * HornHeard * World.TS) continue;
                o.Asleep = false;
                o.Enter(MobState.Chase);
                Ploys.Notices(o, s);
                // (They come, though they see nobody yet.)
                o.Unseen = -ComeFor;
            }
        }
        if (mob.StateTime < Blows_) return MobState.Calls;
        mob.Mind = (Ploy.Flees, 1.6, mob.Mind.Way, mob.Kind.Manner.To);
        return MobState.Chase;
    }
}
