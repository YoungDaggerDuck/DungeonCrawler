// The chests of a few places that have a way of their own to be opened (decision 0242; Chests.cs is the hub; the owner, 30 December 2026: "dont have chests just drop items. You open them like chests in terraria and can take what you want"): the one of the five seals, the one under the water, and yesterday's. The place they stand in says
// what they hold and when their lid is up. From then on they are chests as any other: one looks into them, takes what one wants, puts back what one does not, and what is left stays there. Their lid is not the player's to shut, and nobody takes them home.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Chests
{
    /// <summary>True for a chest whose lid a place has the say of, by its tile.</summary>
    public static bool IsOfAPlace(ushort tile) => tile is Tiles.VigilChest or Tiles.YesterChest or Tiles.DrownedChest or Tiles.TempleCoffer or Tiles.TempleCofferOpen or Tiles.HouseCoffer or Tiles.HouseCofferOpen;

    // True for anything one looks into.
    static bool Is(ushort tile) => Tiles.IsChest[tile] || IsOfAPlace(tile);

    // Whether the lid of such a one is up; and it is not under water.
    static bool StandsOpen(World world, int x, int y)
    {
        byte state = world.GetState(TileLayer.Object, x, y);
        return world.GetTile(TileLayer.Object, x, y) switch { Tiles.VigilChest => state == Vigils.OpenState, Tiles.YesterChest => state != 0, Tiles.DrownedChest => state >= Drowned.LidTurns && world.GetTile(TileLayer.Ground, x, y) != Tiles.DrownedWater, Tiles.TempleCofferOpen or Tiles.HouseCofferOpen => true, _ => false };
    }

    /// <summary>What there is in a hoard, for whoever opens it now: with something more for a lucky tooth.</summary>
    internal List<(ushort Item, int Count)> DrawnFrom(string hoard) => Drawn(Hoards.Named(hoard)!);

    /// <summary>The lid of one is up: this is in it, beside what was; and whoever stands before it looks into it at once.</summary>
    internal void Fills(int x, int y, List<(ushort Item, int Count)> with)
    {
        ushort tile = s.World.GetTile(TileLayer.Object, x, y);
        if (!all.TryGetValue((x, y), out Chest? chest)) all[(x, y)] = chest = new Chest(Tiles.Of(tile).Room);
        chest.Shines = true;
        (double fx, double fy) = FootOf(x, y);
        foreach ((ushort item, int count) in with)
            if (chest.PutIn(new ItemStack(item, count)) is > 0 and var left) s.Drops.Burst(item, left, fx, fy + 6);
        double dx = s.Player.Body.X - fx, dy = s.Player.Body.Y - fy;
        if (s.Player.Alive && dx * dx + dy * dy < (Reach + 8) * (Reach + 8)) Use(x, y);
    }
}
