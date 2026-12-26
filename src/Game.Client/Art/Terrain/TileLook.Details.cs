// The rare details of a drawn tile (decision 0096): about one tile of plain grass in a hundred holds a small thing painted
// into it, a trio of flowers, a sprout, a few flat pebbles (TileDetail), chosen and placed by the tile's place alone, so a
// meadow of some 1,400 tiles holds a dozen or so and no two meadows hold them alike. Only a tile of plain ground all the
// way across holds one (TerrainPainter.Ground.cs, the plain path), so a detail never meets an edge, a lap, a wall or
// water, and a pixel still depends on its own tile alone. The rest of TileLook is in TileLook.cs.

using Engine;

namespace Game.Art.Terrain;

public sealed partial record TileLook
{
    /// <summary>What may be painted into a tile of this ground, one chosen alike from all. None for most grounds.</summary>
    public TileDetail[] Details { get; init; } = [];

    /// <summary>One tile in how many of plain ground holds a detail; 0 for none.</summary>
    public int DetailsOneIn { get; init; }

    /// <summary>
    /// One tile in how many within two tiles of water holds a detail, in place of DetailsOneIn; 0 for no difference. The
    /// skywell's patches of grass in its sand lie near the spring (decision 0108, the owner: "have grass patches specifically
    /// closer to the water rather than further away"). Such a ground's details are painted at the water's side too, where
    /// its tile is not plain, wherever they fall wholly on its own ground (TerrainPainter.Ground.cs).
    /// </summary>
    public int DetailsNearWaterOneIn { get; init; }

    /// <summary>How many of Details, from the first, lie by water and hardly anywhere else: the oasis's tufts of grass.</summary>
    public int DetailsByWater { get; init; }

    /// <summary>True for a ground whose details lie in handfuls (decision 0128): three times as many where a slow field over the world is high, and next to none between.</summary>
    public bool DetailsGather { get; init; }

    /// <summary>Which detail the tile (tx, ty) holds, if it is a tile of plain ground, or -1 for none; `nearWater` if water lies within two tiles.</summary>
    public int DetailAt(int tx, int ty, bool nearWater = false)
    {
        int oneIn = nearWater && DetailsNearWaterOneIn > 0 ? DetailsNearWaterOneIn : DetailsOneIn;
        if (DetailsGather) oneIn = Noise.Lattice(tx, ty, 2, Salt + 0xDEC) > 150 ? Math.Max(1, oneIn / 3) : oneIn * 4;
        if (oneIn == 0 || Details.Length == 0 || Hash.Below(tx, ty, Salt + 0xDE7, oneIn) != 0) return -1;
        int first = !nearWater && Hash.Below(tx, ty, Salt + 0xDED, 24) != 0 ? DetailsByWater : 0;
        return first + Hash.Below(tx, ty, Salt + 0xDE8, Details.Length - first);
    }

    /// <summary>
    /// Paints the tile (tx, ty)'s detail, if it has one, over its pixels as painted (pixels[0] its top left): at a place
    /// in the tile two pixels or more in from its edge, the grass's blade tips (tones 3 and 4) crossing the lowest row of
    /// what grows at about a third of its pixels. With `what` (the painter's material of each pixel, `whatStride` across),
    /// only where every pixel under it and one round it is `own`, unshaded: a detail never meets another ground or water.
    /// </summary>
    public void PaintDetail(int tx, int ty, Span<uint> pixels, int stride, bool nearWater = false, ReadOnlySpan<ushort> what = default, int whatStride = 0, ushort own = 0)
    {
        int which = DetailAt(tx, ty, nearWater);
        if (which < 0) return;
        TileDetail detail = Details[which];
        byte[] design = (designs ??= Paint())[DesignAt(tx, ty)];
        int ox = 2 + Hash.Below(tx, ty, Salt + 0xDE9, TS - 3 - detail.Width), oy = 2 + Hash.Below(tx, ty, Salt + 0xDEA, TS - 3 - detail.Height);
        if (!what.IsEmpty)
            for (int y = oy - 1; y <= oy + detail.Height; y++)
                for (int x = ox - 1; x <= ox + detail.Width; x++)
                    if (what[y * whatStride + x] != own) return;
        for (int j = 0; j < detail.Height; j++)
            for (int i = 0; i < detail.Width; i++)
            {
                char letter = detail.Rows[j][i];
                if (letter == '.') continue;
                int x = ox + i, y = oy + j;
                if (detail.Grows && j == detail.Height - 1 && design[y * TS + x] >= 3 && Hash.Below(tx * TS + x, ty * TS + y, Salt + 0xDEB, 100) < 35) continue;
                pixels[y * stride + x] = detail.Colours[letter].Packed;
            }
    }
}
