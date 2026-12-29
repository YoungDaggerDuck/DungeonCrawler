// Hives (Sites.cs is the hub; the owner's choice of 29 December 2026). The honey of one is there for whoever takes it, and it has more after a day (the growth table's). But the bees remember for a while: take from another before they have forgotten, or knock a hive over, and all of them come. They are fast and
// they sting, one can beat them off, and they lose whoever gets into water, or keeps out of reach long enough.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>How long bees remember, in seconds; and how long they are after somebody.</summary>
    public const double RemembersFor = 75, AfterThemFor = 10;

    // Seconds until the bees have forgotten that somebody took from them.
    double stirred;

    /// <summary>True while the bees remember that somebody has taken from them.</summary>
    public bool Stirred => stirred > 0;

    bool TakeHoney(int x, int y)
    {
        s.World.SetTile(TileLayer.Object, x, y, Tiles.HiveEmpty);
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS;
        s.Drops.Burst(Items.Honey, 2 + s.Random.Below(2), fx, fy + 2);
        s.Sounds.At(Cues.HoneyTaken, fx, fy - 6);
        Tell(SiteMoment.HoneyTaken, fx, fy);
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
