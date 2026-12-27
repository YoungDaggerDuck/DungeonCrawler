// A sea chunk's shore (SeaChunk.cs is the hub): which of its pixels are sea, by the terrain painter's own rounding of the tiles, and how far each lies from where sea and land meet. Near the shore that is counted pixel by pixel; farther
// out, where only the water's depth goes by it, from the tiles.

using Game.Art.Terrain;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class SeaChunk
{
    // A row of tiles of the shore's own picture: each tile all sea or all land if all the tiles round it are as it is, else as the painter rounds it (a rock that stands in the sea is taken for the sea it stands in). Says how many it
    // rounded, which is what takes time.
    int Mask(World world, Work w, int ly)
    {
        int rounded = 0;
        for (int lx = -Band; lx < Size + Band; lx++)
        {
            bool sea = w.Kind[T(lx, ly)] >= 0, same = true;
            for (int oy = -1; oy <= 1 && same; oy++)
                for (int ox = -1; ox <= 1; ox++)
                    same &= w.Kind[T(lx + ox, ly + oy)] >= 0 == sea;
            int at = (ly + Band) * TS * Wide + (lx + Band) * TS;
            if (same)
            {
                for (int y = 0; y < TS; y++) Array.Fill(w.Mask, sea, at + y * Wide, TS);
                continue;
            }
            rounded++;
            TerrainPainter.RoundSea(world, Cx * Size + lx, Cy * Size + ly, 0.9, w.Tile);
            for (int y = 0; y < TS; y++) Array.Copy(w.Tile, y * TS, w.Mask, at + y * Wide, TS);
        }
        return rounded;
    }

    // How far every pixel lies from the shore: across is 1 and corner to corner 1.4, as every water's is (OpenWater.Fathom). First out in the sea;
    static void Sound(Work w)
    {
        const float far = 400;
        for (int k = 0; k < w.Mask.Length; k++) (w.In[k], w.Out[k]) = w.Mask[k] ? (far, 0f) : (0f, far);
        Chamfer(w.In);
    }

    // then up the land, and, for its own pixels, that near the shore and the tiles' own count far from it, the one easing into the other.
    void Fathom(Work w)
    {
        Chamfer(w.Out);
        for (int y = 0; y < Px; y++)
        {
            float v = (y + 0.5f) / TS - 0.5f;
            int ty = (int)MathF.Floor(v);
            v -= ty;
            for (int x = 0; x < Px; x++)
            {
                int n = (y + Band * TS) * Wide + x + Band * TS;
                float near = w.Mask[n] ? w.In[n] - 0.4f : 0.4f - w.Out[n], a = MathF.Abs(near);
                if (a >= 26)
                {
                    float u = (x + 0.5f) / TS - 0.5f;
                    int tx = (int)MathF.Floor(u);
                    u -= tx;
                    float top = w.Far[C(tx, ty)] + (w.Far[C(tx + 1, ty)] - w.Far[C(tx, ty)]) * u, low = w.Far[C(tx, ty + 1)] + (w.Far[C(tx + 1, ty + 1)] - w.Far[C(tx, ty + 1)]) * u, tiles = top + (low - top) * v;
                    // The tiles' count never says land of what is sea, nor sea of what is land.
                    tiles = w.Mask[n] ? MathF.Max(tiles, 26) : MathF.Min(tiles, -26);
                    float t = Math.Clamp((a - 26) / 16, 0, 1);
                    near += (tiles - near) * (t * t * (3 - 2 * t));
                }
                Shore[y * Px + x] = Math.Clamp(near, -Inland, Farthest);
            }
        }
    }

    static void Chamfer(float[] far)
    {
        const float across = 1, corner = 1.4f;
        for (int y = 0; y < Wide; y++)
            for (int x = 0; x < Wide; x++)
            {
                int i = y * Wide + x;
                float d = far[i];
                if (d <= 0) continue;
                if (x > 0) d = MathF.Min(d, far[i - 1] + across);
                if (y > 0)
                {
                    d = MathF.Min(d, far[i - Wide] + across);
                    if (x > 0) d = MathF.Min(d, far[i - Wide - 1] + corner);
                    if (x < Wide - 1) d = MathF.Min(d, far[i - Wide + 1] + corner);
                }
                far[i] = d;
            }
        for (int y = Wide - 1; y >= 0; y--)
            for (int x = Wide - 1; x >= 0; x--)
            {
                int i = y * Wide + x;
                float d = far[i];
                if (d <= 0) continue;
                if (x < Wide - 1) d = MathF.Min(d, far[i + 1] + across);
                if (y < Wide - 1)
                {
                    d = MathF.Min(d, far[i + Wide] + across);
                    if (x < Wide - 1) d = MathF.Min(d, far[i + Wide + 1] + corner);
                    if (x > 0) d = MathF.Min(d, far[i + Wide - 1] + corner);
                }
                far[i] = d;
            }
    }
}
