// A bridge in a roll (Kit.cs is the hub; decision 0236): pointed over water, or over nothing, it rolls out that way, a tile after another, until there is ground again or it is at its end. It lies there for good, and can be taken to pieces for its wood; it is not rolled up again. The open sea will not have it.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Kit
{
    /// <summary>How many tiles it reaches; how far off its first may be, in tiles; and how long each takes, in seconds.</summary>
    public const int BridgeLong = 8, BridgeFrom = 2;
    public const double EachRolls = 0.09;

    /// <summary>The bridge that is rolling out now.</summary>
    public RollingBridge? Bridge { get; private set; }

    bool Rolls(double aimX, double aimY)
    {
        if (Bridge != null) return false;
        Player p = s.Player;
        double ax = aimX - p.Body.X, ay = aimY - p.Body.Y;
        (int wx, int wy) = Math.Abs(ax) >= Math.Abs(ay) ? (ax < 0 ? -1 : 1, 0) : (0, ay < 0 ? -1 : 1);
        int tx = Num.FloorToInt(p.Body.X / TS), ty = Num.FloorToInt((p.Body.Y + p.Body.HalfH - 1) / TS), from = 0;
        // From the edge one stands at: the next tile that way, or the one after.
        for (int k = 1; k <= BridgeFrom && from == 0; k++)
            if (Gap(tx + wx * k, ty + wy * k)) from = k;
            else if (Body.Blocked(s.World, tx + wx * k, ty + wy * k)) break;
        if (from == 0)
        {
            s.Note(new Note(NoteKind.Told, IsSea(tx + wx, ty + wy) || IsSea(tx + 2 * wx, ty + 2 * wy) ? "The waves would carry it off" : "Stand at the edge of water, or of a hole, and point over it"));
            return false;
        }
        int x = tx + wx * from, y = ty + wy * from, long_ = 0;
        while (long_ < BridgeLong && Gap(x + wx * long_, y + wy * long_)) long_++;
        Bridge = new RollingBridge(x, y, wx, wy, 0, long_, EachRolls);
        return true;
    }

    // Water, or nothing, with nothing over it and nothing standing in it; and no sea.
    bool Gap(int x, int y)
    {
        World world = s.World;
        ushort ground = world.GetTile(TileLayer.Ground, x, y), thing = world.GetTile(TileLayer.Object, x, y);
        return world.ChunkAt(x, y) != null && !world.IsWall(x, y) && Tiles.NoFooting(ground) && !IsSea(x, y) && world.GetTile(TileLayer.Floor, x, y) == Tiles.None && (thing == Tiles.None || !Tiles.Of(thing).Blocks);
    }

    bool IsSea(int x, int y) => Tiles.IsCoast(s.World.GetTile(TileLayer.Ground, x, y));

    void StepBridge(double dt)
    {
        if (Bridge is not { } b) return;
        double since = b.Since + dt;
        if (since < EachRolls - dt / 2)
        {
            Bridge = b with { Since = since };
            return;
        }
        // (Whatever was put in its way meanwhile ends it there.)
        bool more = Gap(b.X, b.Y);
        if (more)
        {
            // (Its first tile is its west or north end if it goes east or south, and its east or south end if not.)
            bool on = b.WayX + b.WayY > 0, first = b.Laid == 0, last = b.Laid == b.Long - 1;
            byte state = (byte)((b.WayY != 0 ? Tiles.BridgeDown : 0) | ((on ? first : last) ? Tiles.BridgeNear : 0) | ((on ? last : first) ? Tiles.BridgeFar : 0));
            s.World.SetTile(TileLayer.Floor, b.X, b.Y, Tiles.RollBridge, state);
            Tell(KitMoment.BridgeRolls, (b.X + 0.5) * TS, (b.Y + 0.5) * TS, b.WayX != 0 ? b.WayX : 2 * b.WayY);
        }
        if (more && b.Laid + 1 < b.Long) Bridge = b with { X = b.X + b.WayX, Y = b.Y + b.WayY, Laid = b.Laid + 1, Since = 0 };
        else
        {
            Bridge = null;
            Tell(KitMoment.BridgeLies, (b.X + 0.5) * TS, (b.Y + 0.5) * TS, b.WayX != 0 ? b.WayX : 2 * b.WayY);
        }
    }
}
