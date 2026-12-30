// The chests one finds out in the lands (decision 0212; Chests.cs is the hub; the table is Content's FoundChests.cs, and where they lie Game.Gen's Caches.cs says, and the places that have one). Each is a chest as one has at home, with a seal in its east tile's state that says nobody has
// opened it, and which line of the table it is. Most just open. A strongbox wants its key, which stays in it. The moon's opens by night: as the hour comes its moon is lit, and as it goes it is out again, near the player as they see it, and elsewhere as its part of the world comes back.
//
// Which have been opened is remembered, by their tiles, for whoever looks for one that has not been (the firefly), and is saved.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Chests
{
    /// <summary>When it is night for the moon's chest, in hours of the day: from the one until the other.</summary>
    public const double NightFrom = 20, NightUntil = 6;

    /// <summary>Every how many ticks the moon's chests are looked to, and how many chunks round the player.</summary>
    const int MoonsEvery = 30, MoonsWithin = 2;

    readonly HashSet<(int X, int Y)> opened = [];

    /// <summary>True for a chest nobody has opened yet, by its tile (its west one).</summary>
    public static bool IsUnopened(World world, int x, int y) =>
        world.GetTile(TileLayer.Object, x, y) is var tile && Tiles.IsHomeChest(tile) ? SealAt(world, x, y) >= 0 : Tiles.IsSealed(tile, world.GetState(TileLayer.Object, x, y));

    /// <summary>Which line of FoundChests a chest of the lands that nobody has opened is, by its west tile; -1 for any other.</summary>
    public static int SealAt(World world, int x, int y) =>
        Tiles.IsHomeChest(world.GetTile(TileLayer.Object, x, y)) && world.GetTile(TileLayer.Object, x + 1, y) == world.GetTile(TileLayer.Object, x, y) ? Tiles.SealOf(world.GetState(TileLayer.Object, x + 1, y)) : -1;

    /// <summary>Lays a chest of the lands that nobody has opened over a tile and the one east of it, by its line of FoundChests.</summary>
    public static void Lay(World world, int x, int y, int line)
    {
        ushort chest = Tiles.Named(FoundChests.All[line].Chest + "-chest")!.Id;
        world.SetTile(TileLayer.Object, x, y, chest, Tiles.PartState(chest, 0, 0));
        world.SetTile(TileLayer.Object, x + 1, y, chest, Tiles.SealedState(chest, line));
    }

    /// <summary>A chest somebody else has put away, empty or never opened, by its west tile (a raven camp's, decision 0216): nothing is remembered of it.</summary>
    internal void Clears(int x, int y)
    {
        all.Remove((x, y));
        opened.Remove((x, y));
        for (int k = 0; k < 2; k++)
            if (Tiles.IsHomeChest(s.World.GetTile(TileLayer.Object, x + k, y))) s.World.SetTile(TileLayer.Object, x + k, y, Tiles.None);
    }

    /// <summary>True for one that has been opened, by its tile.</summary>
    public bool WasOpened(int x, int y) => opened.Contains((x, y));

    /// <summary>True while it is night, for the moon's chests.</summary>
    public bool IsNight => s.Tavern.Hours % 24 is >= NightFrom or < NightUntil;

    internal void Tell(ChestMoment moment, double x, double y, ushort tile) => Told?.Invoke(moment, x, y, tile);

    // What is in one nobody has opened, as its lid goes up: of a chest of the lands by its line, of any other by its kind; and for whoever wears a lucky tooth something more (decision 0211).
    List<(ushort Item, int Count)> Drawn(Hoard hoard)
    {
        List<(ushort Item, int Count)> all = s.Shore.Draws(hoard);
        for (int more = (int)s.Player.Bag.Of(static k => k.MoreInChests); more > 0; more--)
            if (s.Shore.OneMore(hoard) is { } one) all.Add(one);
        return all;
    }

    Hoard HoardOf(int x, int y) => Hoards.Named(SealAt(s.World, x, y) is >= 0 and var line ? FoundChests.All[line].Hoard : Tiles.Of(s.World.GetTile(TileLayer.Object, x, y)).Hoard)!;

    // Whether one nobody has opened lets itself be opened now. What does not says why.
    bool Unlocks(int x, int y)
    {
        if (SealAt(s.World, x, y) is not (>= 0 and var line)) return true;
        (double fx, double fy) = FootOf(x, y);
        switch (FoundChests.All[line].Lock)
        {
            case ChestLock.Key:
                if (s.Player.Bag.TakeOut(Items.RavenKey, 1, s.Player.Slot) > 0)
                {
                    s.Sounds.At(Cues.LockOpens, fx, fy);
                    return true;
                }
                s.Sounds.At(Cues.LockHolds, fx, fy);
                s.Note(new Note(NoteKind.Told, "It is locked. Their captain has the key"));
                Told?.Invoke(ChestMoment.Holds, fx, fy, s.World.GetTile(TileLayer.Object, x, y));
                return false;
            case ChestLock.Night:
                s.Sounds.At(Cues.LockHolds, fx, fy);
                s.Note(new Note(NoteKind.Told, "It will not open. The moon on its lid is dark"));
                Told?.Invoke(ChestMoment.Holds, fx, fy, s.World.GetTile(TileLayer.Object, x, y));
                return false;
            case ChestLock.Turns: return s.Watchers.Turns(x, y);
            default: return true;
        }
    }

    /// <summary>Takes hold of one with legs, by the creature's number.</summary>
    internal bool Catches(int id)
    {
        foreach (Mob mob in s.Mobs.All)
            if (mob.Id == id && mob.Kind.Bolts.Length > 0) return Bolt.GivesUp(mob, s);
        return false;
    }

    // One with legs that is up can be taken hold of.
    void OffersLegs(ref Wild.Search look)
    {
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
            if (all[i] is { State: MobState.Bolt or MobState.Stagger, Held: <= 0 } mob && mob.Kind.Bolts.Length > 0) look.Offer(WildThing.Legs, mob.Id, mob.Body.X, mob.Body.Y + mob.Body.HalfH, 28, 30, 21, 24);
    }

    // The moon's chests about the player, by the hour.
    void StepMoons()
    {
        if (s.TickNo % MoonsEvery != 0) return;
        bool night = IsNight;
        (int cx, int cy) = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        for (int j = cy - MoonsWithin; j <= cy + MoonsWithin; j++)
            for (int i = cx - MoonsWithin; i <= cx + MoonsWithin; i++)
            {
                if (s.Census.Count(i, j, moonChest) == 0) continue;
                for (int y = j * Chunk.Size; y < (j + 1) * Chunk.Size; y++)
                    for (int x = i * Chunk.Size; x < (i + 1) * Chunk.Size; x++)
                    {
                        if (s.World.GetTile(TileLayer.Object, x, y) != moonChest || Tiles.PartOf(moonChest, s.World.GetState(TileLayer.Object, x, y)).East != 1) continue;
                        int line = Tiles.SealOf(s.World.GetState(TileLayer.Object, x, y)), now = night ? FoundChests.MoonByNight : FoundChests.MoonByDay;
                        if (line is not (FoundChests.MoonByDay or FoundChests.MoonByNight) || line == now) continue;
                        s.World.SetTile(TileLayer.Object, x, y, moonChest, Tiles.SealedState(moonChest, now));
                        if (night) s.Sounds.At(Cues.MoonLights, x * TS, (y + 1) * TS, 0.6);
                    }
            }
    }

    static readonly ushort moonChest = Tiles.Named("moon-chest")!.Id;

    /// <summary>
    /// The chest nearest to a tile, within so many tiles, that lies somewhere in the lands or along the shore and that nobody has opened, by its tile; nothing if there is none. It is told from where generation lays them, and from which have been opened: none is made for it.
    /// </summary>
    public (int X, int Y)? NearestUnopened(int x, int y, int within)
    {
        if (s.Generation.Plan is not { } plan) return NearestAbout(x, y, within);
        (int X, int Y)? best = null;
        long least = (long)within * within + 1;
        void Offer(int cx, int cy)
        {
            long dx = cx - x, dy = cy - y, far = dx * dx + dy * dy;
            // One in a part of the world that is there now has to be there still, and shut.
            if (far >= least || opened.Contains((cx, cy)) || s.World.ChunkAt(cx, cy) != null && !IsUnopened(s.World, cx, cy)) return;
            (least, best) = (far, (cx, cy));
        }
        if (plan.Caches?.Nearest(x, y, within, c => !c.Runs && !opened.Contains((c.X, c.Y)) && (s.World.ChunkAt(c.X, c.Y) == null || IsUnopened(s.World, c.X, c.Y))) is { } cache) Offer(cache.X, cache.Y);
        foreach ((int cx, int cy) in ChestsOfPlaces(plan, x, y, within)) Offer(cx, cy);
        return best;
    }

    // Those that stand in a place of its own (a camp, a hall), of what is there now round about.
    IEnumerable<(int X, int Y)> ChestsOfPlaces(Gen.Plan plan, int x, int y, int within)
    {
        if (NearestAbout(x, y, Math.Min(within, 3 * Chunk.Size)) is { } near) yield return near;
    }

    // The nearest of those that stand in the world as it is there now.
    (int X, int Y)? NearestAbout(int x, int y, int within)
    {
        (int X, int Y)? best = null;
        long least = (long)within * within + 1;
        foreach (Chunk chunk in s.World.Chunks)
            for (int at = 0; at < Chunk.Size * Chunk.Size; at++)
            {
                ushort tile = chunk.Tiles(TileLayer.Object)[at];
                if (!Tiles.IsChest[tile]) continue;
                int cx = chunk.TileX + at % Chunk.Size, cy = chunk.TileY + at / Chunk.Size;
                long dx = cx - x, dy = cy - y, far = dx * dx + dy * dy;
                // (Of two as near, the one further north, and west: the world's chunks come in no order.)
                if (far > least || far == least && best is { } b && (cy, cx).CompareTo((b.Y, b.X)) >= 0 || far > (long)within * within) continue;
                if (Tiles.IsBroad[tile] && Tiles.PartOf(tile, s.World.GetState(TileLayer.Object, cx, cy)).East > 0 || !IsUnopened(s.World, cx, cy)) continue;
                (least, best) = (far, (cx, cy));
            }
        return best;
    }
}
