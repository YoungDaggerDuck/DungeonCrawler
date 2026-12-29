// The rock round a place, resolved (Content's Girdle, Girdles.cs): its wall, the ground under that, and what lies on what is open there and at its outer edge; none (Tiles.None) where the floor stays as it is.

using Game.Content;

namespace Game.Gen;

public sealed record GirdleRule(Girdle Kind, ushort Wall, ushort Under, ushort Floor, ushort Fringe)
{
    /// <summary>A line's rock resolved; null if a name in it is not answered as it must be, or it goes no way there is.</summary>
    public static GirdleRule? Of(Girdle girdle)
    {
        if (Tiles.Named(girdle.Wall) is not { Layer: TileLayer.Wall } wall || girdle.Least < 0 || girdle.Most < girdle.Least || !Ground(girdle.Under.Length > 0 ? girdle.Under : wall.Under, out ushort under) || under == Tiles.None) return null;
        if (!Ground(girdle.Floor, out ushort floor) || !Ground(girdle.Fringe, out ushort fringe) || (floor == Tiles.None && (fringe != Tiles.None || girdle.Bares))) return null;
        return new GirdleRule(girdle, wall.Id, under, floor, fringe == Tiles.None ? floor : fringe);
    }

    // A ground feet stand on, by its name; none for no name.
    static bool Ground(string name, out ushort ground)
    {
        ground = Tiles.None;
        if (name.Length == 0) return true;
        if (Tiles.Named(name) is not { Layer: TileLayer.Ground, Edge: false } kind) return false;
        ground = kind.Id;
        return true;
    }
}
