// Where a dowsing rod turns to (decision 0286): the nearest ore in the rock or on the ground, seen or not. It is asked of the world whenever somebody wants to know, keeps nothing and decides nothing: the client asks it a few times a second while the rod is held up, and turns the rod.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Dowsing
{
    /// <summary>How far off ore may be, in tiles.</summary>
    public const int Within = 18;

    /// <summary>The ore that is looked for by whoever holds a rod in a slot of the hotbar: what lies in the slot after it, if that is something one digs out of rock; else any.</summary>
    public static ushort Wanted(Bag bag, int slot)
    {
        if (slot + 1 >= Bag.Hotbar || bag[slot + 1].IsEmpty) return Items.None;
        string name = Items.Of(bag[slot + 1].Item).Name;
        foreach (TileKind kind in Tiles.All)
            if (Tiles.OreOf(kind.Id) != OreOf.None && kind.Drops == name) return bag[slot + 1].Item;
        return Items.None;
    }

    /// <summary>The middle of the nearest tile with that ore, in art pixels, or of any ore for None; nothing if there is none near enough.</summary>
    public static (double X, double Y)? Nearest(World world, double x, double y, ushort wanted)
    {
        string name = wanted == Items.None ? "" : Items.Of(wanted).Name;
        int px = Num.FloorToInt(x / World.TS), py = Num.FloorToInt(y / World.TS), least = Within * Within + 1;
        (int X, int Y) at = default;
        for (int dy = -Within; dy <= Within; dy++)
            for (int dx = -Within; dx <= Within; dx++)
            {
                int far = dx * dx + dy * dy;
                if (far >= least) continue;
                ushort wall = world.GetTile(TileLayer.Wall, px + dx, py + dy), ore = wall != Tiles.None ? wall : world.GetTile(TileLayer.Object, px + dx, py + dy);
                if (ore == Tiles.None || Tiles.OreOf(ore) == OreOf.None || name.Length > 0 && Tiles.Of(ore).Drops != name) continue;
                (least, at) = (far, (px + dx, py + dy));
            }
        return least > Within * Within ? null : ((at.X + 0.5) * World.TS, (at.Y + 0.5) * World.TS);
    }
}
