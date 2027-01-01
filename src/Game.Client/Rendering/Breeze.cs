// The wind over whatever lies open to the sky (decision 0192; the owner, 28 December 2026: "trees and flowers need to move just a little bit in the wind to make it feel more alive"): a light air that is always there, and gusts that come from the west and roll over a meadow, so that one sees them go by. It is by
// the place and the clock alone: nothing is kept, and the same tree leans the same way through any window. Under rock there is none.

using Engine;
using Game.Content;

namespace Game.Rendering;

public static class Breeze
{
    // A gust: how long and broad in tiles, how many tiles it goes in a second, and from where on its field it is felt and is whole.
    const double Long = 13, Broad = 8, Goes = 3.4, From = 0.46, Whole = 0.84;

    // How much of the wind there is always, and the slowest sway: turns in a second.
    const float Always = 0.48f;
    const double Slow = 0.21;

    /// <summary>How much of the wind comes to a ground: none under rock, a little in the still places under a dim sky, more on the coast and most in Whitefell.</summary>
    public static float Over(ushort ground) => ground == Tiles.None || !Tiles.IsSky[ground] || Tiles.IsHall(ground) || ground is Tiles.GroveRoom or Tiles.TavernRoom ? 0
        : Tiles.IsCoast(ground) ? 1.15f : Tiles.IsWhitefell(ground) ? 1.25f : ground == Tiles.SilverGrass || Tiles.IsLagoon(ground) ? 0.7f : 1;

    /// <summary>How much of a gust is over a tile, from 0 to 1.</summary>
    public static double Gust(int x, int y, double clock)
    {
        double gust = Math.Clamp((Noise.VNoise((x - clock * Goes) / Long, y / Broad + clock * 0.03, 0x7B21) - From) / (Whole - From), 0, 1);
        return gust * gust * (3 - 2 * gust);
    }

    /// <summary>The air of the Underglow, which hardly moves: what grows there sways all the same, slowly and both ways, as if it stood in deep water, one after another through the field. From -1 to 1.</summary>
    public static float Deep(int x, int y, double clock)
    {
        double own = Hash.Hash2(x, y, 0x7B24), turns = clock * (0.15 + 0.03 * own) + x * 0.055 + y * 0.035 + own * 0.12;
        return (float)(0.82 * Math.Sin(2 * Math.PI * turns) + 0.18 * Math.Sin(2 * Math.PI * (turns * 2.3 + own)));
    }

    /// <summary>The wind at a tile, as a share of a fresh one: over 0 to the east, seldom a little under.</summary>
    public static float At(int x, int y, double clock)
    {
        double gust = Gust(x, y, clock);
        double own = Hash.Hash2(x, y, 0x7B22), turns = clock * (Slow + 0.09 * own) + x * 0.07 + y * 0.045 + own * 0.35; // (no faster in a gust: that, times the clock, would leap)
        double sway = Math.Sin(2 * Math.PI * turns) + 0.35 * Math.Sin(2 * Math.PI * (turns * 2.7 + own));
        return (float)((Always + (1 - Always) * gust) * (0.52 + 0.42 * sway));
    }
}
