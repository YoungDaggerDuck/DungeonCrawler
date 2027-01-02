// The spawn director (decision 0062, engine guide §8.6 "where they come from"): creatures come of themselves, at
// random, by the rules of the spawn table (Spawns.cs, resolved in SpawnRules.cs), in a band of distance in tiles from
// the player, the same for every window. It reads only tiles, bodies, the clock and the player's place, never the
// window, the camera or the zoom (guide §8.2's lesson); the client holds every window inside the band instead.
//
// On a beat (every Every ticks, at Offset) it tries a few places drawn at random in the band. A place must be in the
// world, open to feet and clear of bodies; the lines are taken in table order and the first whose conditions hold
// there and whose roll passes wins (Spawning.Places.cs). Unless the place is in a lit, closed home
// (Spawning.Home.cs), the line's group comes, its first at the place and the rest beside it (Spawning.Group.cs); the
// beat ends there either way. If none of those tries came to a line, one more is aimed at the ground of a natural place
// near, read from the census (Spawning.Aimed.cs, decision 0074), so that a small place in the band is not missed.
// Critters and other creatures have a purse each (Most and MostCritters), so that a meadow's wings never starve the
// caves, and a line's crowd counts only its own sort. All its chance comes from the session's one random source, in a
// number of draws that the state alone decides, and a beat no line could pass draws nothing. It keeps no state of its
// own but counters for tests, so a world saved and loaded goes on as one played straight through. What it brings
// roams, and is let go far from the player (Spawning.LetGo.cs, decision 0063). Its numbers are public constants here,
// where the system, the tests, the console and the client read them.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Spawning
{
    /// <summary>A beat comes every this many ticks, at this offset, so that it shares no tick with another slow system.</summary>
    public const int Every = 20, Offset = 7;

    /// <summary>How many places a beat tries at most.</summary>
    public const int Tries = 3;

    /// <summary>The most roaming creatures in the world at once, of every kind but critters.</summary>
    public const int Most = 10;

    /// <summary>The most roaming critters in the world at once: their own purse (decision 0074).</summary>
    public const int MostCritters = 16;

    /// <summary>
    /// The band creatures come in, in tiles from the player's tile, counted as the most of across and down: no nearer
    /// than Near, no farther than Far. The same on every window.
    /// </summary>
    public const int Near = 30, Far = 44;

    /// <summary>No window shows the world farther than this from the player, across or down (the client holds it).</summary>
    public const int Shown = Near - 2;

    /// <summary>A line's crowd counts the creatures within this many tiles of a place, across or down.</summary>
    public const int CrowdReach = 12;

    /// <summary>The most creatures one line may bring together: the buffer of a group is this long.</summary>
    public const int GroupMostOf = 8;

    readonly GameSession s;

    // Roaming creatures in the world, by kind, then all but critters, then critters: counted afresh at each beat.
    readonly int[] roaming = new int[Creatures.Count];
    int roamingAll, crittersAll, smallAll;

    // The biomes felt, or that the map may say, in some chunk a place of the band could be in: worked out afresh.
    readonly bool[] near;

    public Spawning(GameSession session)
    {
        s = session;
        near = new bool[s.Rules.Biomes.Count];
        ready = new bool[s.SpawnRules.All.Count];
        placeNear = new bool[s.SpawnRules.All.Count];
    }

    /// <summary>
    /// True for a run in which nothing comes: nothing is tried and nothing drawn. A setting of a run, as --calm is, and
    /// not saved: a test that a creature coming would disturb sets it, and a world made by hand (Play) starts with it.
    /// </summary>
    public bool Quiet { get; set; }

    /// <summary>Counters for tests, a session's own and never saved: places tried, creatures brought.</summary>
    public int Tried { get; private set; }
    public int Came { get; private set; }

    /// <summary>One tick: roaming creatures far away are let go (Spawning.LetGo.cs), then, on a beat, what comes.</summary>
    public void Step()
    {
        LetGoFar();
        if (s.TickNo % Every == (Offset + Every / 2) % Every) Smalls();
        if (s.TickNo % Every != Offset) return;
        Beat();
    }

    void Beat()
    {
        if (Quiet || !s.Player.Alive || s.Passing > 0 || s.Waking.State != null) return; // nothing comes while the stone is awake
        int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
        CountRoaming();
        if (roamingAll >= Most && crittersAll >= MostCritters) return;
        GroundsNear(px, py, small: false);
        if (!AnyCouldPass(px, py, small: false)) return;

        for (int i = 0; i < Tries; i++)
        {
            Tried++;
            int x = px + s.Random.Between(-Far, Far), y = py + s.Random.Between(-Far, Far);
            if (!InBand(x, y, px, py) || !Standable(x, y)) continue;
            if (Choose(x, y, small: false) is not { } line) continue;
            // The beat ends at its first flood, whatever it found.
            if (!InLitHome(x, y)) Bring(line, x, y, px, py);
            return;
        }
        // Nothing was brought and nothing flooded: one try at a place near, if there is one.
        AimAtAPlace(px, py);
    }

    // The roaming creatures in the world, every one, stepped or not: by kind, and in the purse of their sort.
    void CountRoaming()
    {
        Array.Clear(roaming);
        roamingAll = crittersAll = smallAll = 0;
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
        {
            // (A heap of bones that lies still is nobody: decision 0256.)
            if (!all[i].Roaming || all[i].State == MobState.Fallen && !all[i].Lit) continue;
            roaming[all[i].Kind.Id]++;
            if (all[i].Kind.Small) smallAll++;
            else if (all[i].Kind.Critter) crittersAll++;
            else roamingAll++;
        }
    }

    // How many more a line's purse lets roam: the critters' for a critter's line, the other creatures' for the rest.
    int Room(SpawnLine line) => line.Small ? MostSmall - smallAll : line.Critter ? MostCritters - crittersAll : Most - roamingAll;

    // Whether a line could pass on its wait, its cap and its purse alone.
    bool Ready(SpawnLine line) => s.Clock >= line.After && roaming[line.Creature] < line.Cap && Room(line) > 0;

    // True if some line could pass this beat, on the state alone: its wait is over, its kind is under its cap, its purse
    // has room, and its biome is felt (or may be the map's, where nothing is felt) in a chunk a place of the band could
    // be in. A line of a place passes only where a chunk of the band's square counts its grounds (GroundsNear, run
    // first): a chunk's corner says nothing of a place. Only a beat no line could pass is skipped, so skipping changes
    // nothing but what is drawn: in the first area's first two minutes, where only the ring's lines have no wait,
    // nothing is.
    bool AnyCouldPass(int px, int py, bool small)
    {
        IReadOnlyList<SpawnLine> lines = s.SpawnRules.All;
        bool waiting = false;
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].Small != small || !Ready(lines[i])) continue;
            if (lines[i].OfPlace)
            {
                if (placeNear[i]) return true;
                continue;
            }
            if (lines[i].Biome < 0) return true;
            waiting = true;
        }
        if (!waiting) return false;
        FeltNear(px, py);
        for (int i = 0; i < lines.Count; i++)
            if (!lines[i].OfPlace && lines[i].Small == small && Ready(lines[i]) && near[lines[i].Biome]) return true;
        return false;
    }

    // The biomes felt in the chunks a place of the band could be in. A chunk where none is felt may be any biome the
    // map says, so with a plan it leaves every biome possible; with none, it is none. A chunk's corner says nothing of a
    // natural place, so the rules gated by the ground underfoot are left out here (decision 0073).
    void FeltNear(int px, int py)
    {
        Array.Clear(near);
        int cx0 = Num.FloorDiv(px - Far, Chunk.Size), cx1 = Num.FloorDiv(px + Far, Chunk.Size);
        int cy0 = Num.FloorDiv(py - Far, Chunk.Size), cy1 = Num.FloorDiv(py + Far, Chunk.Size);
        for (int cy = cy0; cy <= cy1; cy++)
            for (int cx = cx0; cx <= cx1; cx++)
            {
                if (s.World.GetChunk(cx, cy) == null) continue;
                int felt = s.Felt.Strongest(cx * Chunk.Size, cy * Chunk.Size, gated: false);
                if (felt >= 0) near[felt] = true;
                else if (s.Generation.Plan != null)
                {
                    Array.Fill(near, true);
                    return;
                }
            }
    }
}
