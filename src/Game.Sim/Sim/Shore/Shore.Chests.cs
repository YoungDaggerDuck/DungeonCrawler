// A chest of the shore as it is opened, and a cross that is dug at (Shore.cs is the hub; decision 0168). A chest: its lid goes up, one sees what is in it, and then the one thing nothing else gives comes to the player's hand while the rest jumps out round it; after a while it stands there empty. A cross: four times E, and the sand is off a chest
// that is the captain's own.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Shore
{
    /// <summary>How many ticks after the player's hand is on it a chest's lid is up, what it holds comes out, and it is empty; how many ticks each step of its lid takes on the way; and the state it is in with its lid up.</summary>
    public const int LidUp = 21, GivesAt = 38, EmptyAt = 130, LidStep = 7, StandsOpen = 4;

    /// <summary>How many times one digs at a cross.</summary>
    public const int Digs = 4;

    readonly List<ShoreChest> opening = [];

    /// <summary>The chests that are being opened: one, as a rule, or none.</summary>
    public IReadOnlyList<ShoreChest> Opening => opening;

    bool Unlocks(int x, int y, ushort tile)
    {
        s.World.SetTile(TileLayer.Object, x, y, tile, 1);
        opening.Add(new ShoreChest { X = x, Y = y });
        (double fx, double fy) = ((x + 0.5) * TS, (y + 1) * TS - 1);
        s.Sounds.At(Cues.ChestCreaks, fx, fy);
        Told?.Invoke(ShoreMoment.ChestCreaks, fx, fy, tile);
        // (One that was dug up lies where its cross did, whose square is remembered already.)
        if (tile != Tiles.CaptainsChest) Takes(Finds.Of(tile)!, x, y);
        return true;
    }

    void StepChests()
    {
        for (int k = opening.Count - 1; k >= 0; k--)
        {
            ShoreChest c = opening[k];
            ushort tile = s.World.GetTile(TileLayer.Object, c.X, c.Y);
            // (Far off, its chunk is put away: it waits.)
            if (s.World.ChunkAt(c.X, c.Y) == null) continue;
            if (tile is not (Tiles.SeaChest or Tiles.CaptainsChest or Tiles.SunkenChest))
            {
                opening.RemoveAt(k);
                continue;
            }
            c.For++;
            double fx = (c.X + 0.5) * TS, fy = (c.Y + 1) * TS - 1;
            if (c.For < LidUp && c.For % LidStep == 0) s.World.SetTile(TileLayer.Object, c.X, c.Y, tile, (byte)(1 + c.For / LidStep));
            if (c.For == LidUp)
            {
                s.World.SetTile(TileLayer.Object, c.X, c.Y, tile, StandsOpen);
                s.Sounds.At(Cues.ChestOpens, fx, fy);
                Told?.Invoke(ShoreMoment.ChestOpens, fx, fy, tile);
            }
            if (c.For == GivesAt)
            {
                Hoard hoard = Hoards.Named(tile == Tiles.CaptainsChest ? "captains-chest" : "sea-chest")!;
                Told?.Invoke(ShoreMoment.ChestGives, fx, fy, tile);
                (ushort, int)? loads = null;
                if (Deals(hoard) is { } treasure)
                {
                    s.Giving.Give(treasure, fx, fy - 12);
                    if (Items.Named(Items.Of(treasure).Loads) is { } load) loads = (load.Id, FoundLoads);
                }
                Spills(hoard, fx, fy - 8, loads);
            }
            if (c.For < EmptyAt) continue;
            s.World.SetTile(TileLayer.Object, c.X, c.Y, tile == Tiles.SunkenChest ? Tiles.BareSunkenChest : Tiles.BareChest, tile == Tiles.CaptainsChest ? (byte)1 : (byte)0);
            opening.RemoveAt(k);
        }
    }

    bool DigsAt(int x, int y)
    {
        int dug = s.World.GetState(TileLayer.Object, x, y) + 1;
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS - 3;
        s.Sounds.At(Cues.SandDug, fx, fy);
        if (dug < Digs)
        {
            s.World.SetTile(TileLayer.Object, x, y, Tiles.BuriedCross, (byte)dug);
            Told?.Invoke(ShoreMoment.Digs, fx, fy, Tiles.BuriedCross);
            return true;
        }
        Takes(Finds.Of(Tiles.BuriedCross)!, x, y);
        crosses.Remove((x, y));
        s.World.SetTile(TileLayer.Object, x, y, Tiles.CaptainsChest);
        s.Sounds.At(Cues.ChestFound, fx, fy);
        Told?.Invoke(ShoreMoment.DugUp, fx, fy, Tiles.CaptainsChest);
        StepAside(x, y);
        return true;
    }

    // Whoever stood on the cross itself does not stand in the chest: they are beside it, before it if there is room.
    void StepAside(int x, int y)
    {
        Player player = s.Player;
        if (!player.Body.Covers(x, y)) return;
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(0, 1), (1, 0), (-1, 0), (0, -1)])
        {
            if (Body.Blocked(s.World, x + dx, y + dy)) continue;
            player.StandAt((x + dx + 0.5) * TS, (y + dy + 0.5) * TS);
            player.LookTo(-dx, -dy);
            return;
        }
    }
}
