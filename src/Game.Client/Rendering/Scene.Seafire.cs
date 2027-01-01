// Where the isle of fire meets the sea (decision 0280; Scene.cs is the hub): the water steams. Along the shore there are places where what is under the sand is hot, more of them the nearer lava lies; from each puffs rise one after another, lean a little with the wind, grow and are
// gone. Which places those are is told by the shore's own tiles, looked for twice a second; when and where a puff is, by the clock.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    readonly List<(int X, int Y, double Much)> seeps = [];
    double seepsLook = double.NegativeInfinity;
    World? seepsOf;

    /// <summary>How many places of a shore steam near the player: for tests to read.</summary>
    public int Steaming => seeps.Count;

    // How far lava is felt, in tiles; and one in how many tiles of the shore steams beside it, and with none near.
    const int Felt = 7, SeepsNear = 2, SeepsFar = 15;

    void AddSeafire(World world, double clock)
    {
        if (seepsOf != world || clock >= seepsLook || clock < seepsLook - 1)
        {
            (seepsOf, seepsLook) = (world, clock + 0.5);
            FindSeeps(world);
        }
        foreach ((int tx, int ty, double much) in seeps)
            for (int k = 0; k < 3; k++)
            {
                double own = Hash.Hash2(tx, ty, 0x5E71 + k), u = Wrapped(clock * (0.11 + 0.05 * own) + own * 7), x = (tx + 0.2 + 0.6 * Hash.Hash2(ty, tx, 0x5E74 + k)) * World.TS, y = (ty + 0.2 + 0.6 * Hash.Hash2(tx + ty, tx, 0x5E77 + k)) * World.TS;
                Puff(art.Steams, x + 13 * u + 4 * Math.Sin(u * 5 + k + tx), y - (34 + 22 * much) * u, 3.5 + (9 + 5 * much) * u, (0.13 + 0.15 * much) * Math.Pow(Math.Sin(Math.PI * u), 0.8), tx * 3 + k);
            }
    }

    void FindSeeps(World world)
    {
        seeps.Clear();
        int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS), wide = (int)(seenX / World.TS) + 3, high = (int)(seenY / World.TS) + 5;
        for (int y = py - high; y <= py + high; y++)
            for (int x = px - wide; x <= px + wide; x++)
            {
                if (world.GetTile(TileLayer.Ground, x, y) != Tiles.CinderShallows || world.GetTile(TileLayer.Object, x, y) != Tiles.None) continue;
                // (At the very edge of the water, or a tile out.)
                bool edge = false;
                for (int k = 0; k < 9 && !edge; k++) edge = world.GetTile(TileLayer.Ground, x + k % 3 - 1, y + k / 3 - 1) == Tiles.CinderSand;
                if (!edge) continue;
                double near = 99;
                for (int oy = -Felt; oy <= Felt; oy++)
                    for (int ox = -Felt; ox <= Felt; ox++)
                        if (ox * ox + oy * oy < near * near && world.GetTile(TileLayer.Ground, x + ox, y + oy) == Tiles.Lava) near = Math.Sqrt(ox * ox + oy * oy);
                if (Hash.Below(x, y, 0x5E70, near <= Felt ? SeepsNear : SeepsFar) == 0) seeps.Add((x, y, near <= Felt ? 1 - (near - 4) / (2.0 * Felt) : 0.25));
            }
    }
}
