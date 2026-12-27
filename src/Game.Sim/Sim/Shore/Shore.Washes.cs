// What the sea brings again (Shore.cs is the hub; decision 0168): some while after one of the small things was taken, another lies in the same stretch of sand, somewhere else in it: a cask, a letter, driftwood. So a beach is worth going back to. What somebody hid there, and what is too great to be washed about, comes once.
//
// It is laid while the player is too far off to see it come, in a part of the world that is made and in the world; until both are so, it waits.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Shore
{
    /// <summary>How many ticks lie between two looks, and how long after it was emptied a stretch of sand has something again, in seconds: at the least and by its place at the most.</summary>
    const int WashesEvery = 90;
    public const double WashesAfter = 18 * 60, WashesWithin = 34 * 60;

    readonly Dictionary<(int, int, FindLies), ShoreTaken> taken = [];
    readonly List<(int, int, FindLies)> due = [];

    /// <summary>How many squares of the shore have been taken from.</summary>
    public int TakenFrom => taken.Count;

    // A find is gone from where it lay.
    void Takes(FindKind kind, int x, int y)
    {
        (int sx, int sy) = Washed.SquareOf(x, y);
        int times = taken.TryGetValue((sx, sy, kind.Lies), out ShoreTaken? before) ? before.Times : 0;
        // (What stands somewhere else, a cask in a grotto, is not what its square has.)
        if (s.Generation.Plan?.Washed is { } washed && ((before == null ? washed.In(sx, sy, kind.Lies) : washed.Again(sx, sy, times)) is not { } its || (its.X, its.Y) != (x, y))) return;
        taken[(sx, sy, kind.Lies)] = new ShoreTaken(sx, sy, kind.Lies, kind.ComesAgain ? s.TickNo : -1, times);
    }

    void Washes()
    {
        if (taken.Count == 0 || s.Generation.Plan?.Washed is not { } washed) return;
        due.Clear();
        foreach (ShoreTaken t in taken.Values)
        {
            if (t.Back || t.At < 0) continue;
            double after = WashesAfter + (WashesWithin - WashesAfter) * Hash.Hash2(t.X * 7 + t.Times, t.Y, s.World.Seed ^ 0x3A5E);
            if (s.TickNo - t.At >= after / GameSession.Tick) due.Add((t.X, t.Y, t.Lies));
        }
        due.Sort();
        foreach ((int, int, FindLies) key in due)
        {
            ShoreTaken t = taken[key];
            int times = t.Times + 1;
            if (washed.Again(t.X, t.Y, times) is not { } find)
            {
                taken[key] = t with { Times = times };
                continue;
            }
            // Out of sight, and where the world is.
            if (Rings.Within(s.Player.Body, find.X - 2, find.Y - 1, 5, 3, Rings.Ready) || !Room(find)) continue;
            Lay(find);
            taken[key] = t with { Times = times, Back = true };
            Told?.Invoke(ShoreMoment.WashedUp, (find.X + 0.5) * TS, (find.Y + 1) * TS, Tiles.Named(find.Kind.Tile)!.Id);
        }
    }

    // Whether the world has room for it now: its tiles made, bare, and the shore's own sand still.
    bool Room(Find f)
    {
        int west = f.X - Washed.Lead(f.Kind.Wide);
        for (int i = 0; i < f.Kind.Wide; i++)
            if (s.World.ChunkAt(west + i, f.Y) == null || !Spots.Bare(s.World, west + i, f.Y) || s.World.GetTile(TileLayer.Ground, west + i, f.Y) != Tiles.ShoreSand || s.World.GetTile(TileLayer.Floor, west + i, f.Y) != Tiles.None) return false;
        return true;
    }

    void Lay(Find f)
    {
        int west = f.X - Washed.Lead(f.Kind.Wide);
        for (int i = 0; i < f.Kind.Wide; i++)
            s.World.SetTile(TileLayer.Object, west + i, f.Y, west + i == f.X ? Tiles.Named(f.Kind.Tile)!.Id : Tiles.FindSide, west + i == f.X ? (byte)0 : (byte)(Tiles.SideMiddle + west + i - f.X));
    }
}
