// Roaming creatures let go (decision 0063; Spawning.cs is the hub). The creatures the director brought roam, and are
// let go far from the player, as the guide's §8.6 lets wild creatures far away simply go: one more than LetGoBeyond
// tiles from the player's tile, across or down, for LetGoAfter ticks running is taken out, leaving nothing. Every
// roaming creature in the world is looked at each tick, stepped or not, so one standing in the ring that is loaded
// and not stepped goes too. A roaming creature in a chunk that is put away goes with it rather than be kept
// (Keeping.Away). One dying goes as well: in the ring that is not stepped it would never end its dying, and would
// count to the most for as long as it stood there. Nothing asks whether it is seen: at 48 tiles no creature notices the player, and no window shows
// the world that far. Generation's creatures and the console's never roam, and are kept with their chunks.

using Engine;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Spawning
{
    /// <summary>A roaming creature farther than this from the player's tile, across or down, counts towards being let go.</summary>
    public const int LetGoBeyond = 48;

    /// <summary>How many ticks running it must be that far to be let go: 20 s.</summary>
    public const int LetGoAfter = 1200;

    /// <summary>A counter for tests, a session's own: roaming creatures let go, far away or with their chunk.</summary>
    public int LetGo { get; private set; }

    // Every roaming creature in the world: a tick nearer being let go if it is far, none if it is not; let go at the end.
    // Walked from last to first, as Mobs.Step walks, so that one taken out never makes another be skipped.
    void LetGoFar()
    {
        int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Mob mob = all[i];
            if (!mob.Roaming) continue;
            int x = Num.FloorToInt(mob.Body.X / World.TS), y = Num.FloorToInt(mob.Body.Y / World.TS);
            mob.FarFor = Math.Max(Math.Abs(x - px), Math.Abs(y - py)) > LetGoBeyond ? mob.FarFor + 1 : 0;
            if (mob.FarFor < LetGoAfter) continue;
            s.Mobs.LetGo(mob);
            LetGo++;
        }
    }

    /// <summary>Counts roaming creatures let go with a chunk put away (Keeping).</summary>
    internal void LetGoWithChunk(int count) => LetGo += count;
}
