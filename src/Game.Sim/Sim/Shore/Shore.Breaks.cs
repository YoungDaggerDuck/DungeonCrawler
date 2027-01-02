// What lies on the shore and is struck to pieces, and a cross that is dug at (Shore.cs is the hub; decision 0169). A blow finds them as it finds anything (Digging.cs), and how many they take is the table's (TileKind.Health); when one gives, all its tiles go at once, and what was in it is thrown out toward whoever struck it. A cross takes four
// strokes whatever it is dug with, each a spade's depth, and then the captain's own chest is free: one nobody has opened, which is opened as any chest is. The stroke that frees it ends what the hand was doing, so that it does not go on at the chest.

using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Shore
{
    /// <summary>A find has been struck to pieces, by its own tile.</summary>
    internal void Breaks(FindKind find, int x, int y)
    {
        ushort tile = s.World.GetTile(TileLayer.Object, x, y);
        (double fx, double fy) = FootOf(find, x, y);
        Clears(find, x, y);
        s.Sounds.At(tile switch { Tiles.SeaCask => Cues.CaskBursts, Tiles.NetFloats => Cues.NetTaken, Tiles.GreatShell => Cues.ShellTaken, _ => Cues.TakenApart }, fx, fy);
        Told?.Invoke(tile switch { Tiles.SeaCask => ShoreMoment.CaskBursts, Tiles.GreatShell => ShoreMoment.ShellTaken, _ => ShoreMoment.TakenApart }, fx, fy, tile);
        Flings(Draws(Hoards.Named(Tiles.Of(tile).Hoard)!), fx, fy - 6);
    }

    /// <summary>What a thing that is no find of the shore's holds, thrown out where it was broken open (a round stone out of deeprock).</summary>
    internal void Spills(string hoard, double x, double y) => Flings(Draws(Hoards.Named(hoard)!), x, y);

    /// <summary>A stroke at a cross. It says whether that freed what lies under it.</summary>
    internal bool DigsAt(int x, int y)
    {
        int dug = s.World.GetState(TileLayer.Object, x, y) + 1;
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS - 3;
        s.Sounds.At(Cues.SandDug, fx, fy);
        if (dug < Tiles.CrossDigs)
        {
            s.World.SetTile(TileLayer.Object, x, y, Tiles.BuriedCross, (byte)dug);
            Told?.Invoke(ShoreMoment.Digs, fx, fy, Tiles.BuriedCross);
            return false;
        }
        // (One that a torn map told of, out in the lands, has a chest of its own: decision 0236.)
        if (!s.Kit.DugUp(x, y))
        {
            Takes(Finds.Of(Tiles.BuriedCross)!, x, y);
            crosses.Remove((x, y));
            s.World.SetTile(TileLayer.Object, x, y, Tiles.CaptainsChest, Tiles.Sealed);
        }
        s.Sounds.At(Cues.ChestFound, fx, fy);
        Told?.Invoke(ShoreMoment.DugUp, fx, fy, Tiles.CaptainsChest);
        StepAside(x, y);
        s.Player.Enough();
        return true;
    }

    /// <summary>A chest that was found is opened: a grotto's is remembered as empty, so that the compass passes it by.</summary>
    internal void Found(int x, int y)
    {
        // (One that was dug up lies where its cross did, whose square is remembered already; and one that stands anywhere else is no find of the shore's.)
        (int gx, int gy) = Grottos.SquareOf(x, y);
        if (s.Generation.Plan?.Grottos?.In(gx, gy) is { } grotto && grotto.Chest == (x, y)) taken[(gx, gy, FindLies.Grotto)] = new ShoreTaken(gx, gy, FindLies.Grotto, -1, 0);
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
