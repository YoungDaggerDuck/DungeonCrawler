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

    /// <summary>Which detail the tile (tx, ty) holds, if it is a tile of plain ground, or -1 for none.</summary>
    public int DetailAt(int tx, int ty)
    {
        if (DetailsOneIn == 0 || Details.Length == 0 || Hash.Below(tx, ty, Salt + 0xDE7, DetailsOneIn) != 0) return -1;
        return Hash.Below(tx, ty, Salt + 0xDE8, Details.Length);
    }

    /// <summary>
    /// Paints the tile (tx, ty)'s detail, if it has one, over its pixels as painted (pixels[0] its top left): at a place
    /// in the tile two pixels or more in from its edge, the grass's blade tips (tones 3 and 4) crossing the lowest row of
    /// what grows at about a third of its pixels.
    /// </summary>
    public void PaintDetail(int tx, int ty, Span<uint> pixels, int stride)
    {
        int which = DetailAt(tx, ty);
        if (which < 0) return;
        TileDetail detail = Details[which];
        byte[] design = (designs ??= Paint())[DesignAt(tx, ty)];
        int ox = 2 + Hash.Below(tx, ty, Salt + 0xDE9, TS - 3 - detail.Width), oy = 2 + Hash.Below(tx, ty, Salt + 0xDEA, TS - 3 - detail.Height);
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
