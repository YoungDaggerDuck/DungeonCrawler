// The shade under trees, in the ground's picture (decision 0194; TerrainPainter.cs is the hub, ObjectArt.Shade.cs says how broad each is). Under the open sky each tree has less light on the ground round its foot: a plain round, a little to the side the sun does not come from, in three flat
// steps, the outer two a pixel or two broad. Where the rounds of trees that stand close run into each other they are one shade. It is the ground itself with less of its colour left, whatever it is, grass or a path, as rock's shade is (TerrainPainter.Foot.cs). It never moves.

using System.Buffers;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // How far from its middle each step reaches, and how much of the shade is on it.
    static readonly (float Far, float Much)[] crownSteps = [(0.84f, 1), (0.93f, 0.70f), (1.0f, 0.36f)];

    // Of what rock takes from a ground in the sun (GroundLook.Sunless), how much leaves take; and how much under a sky with no sun in it.
    const float LeavesTake = 0.60f, DimSkyTakes = 0.34f;

    // Where its middle lies from a tree's foot: to the right and up the screen, as all shade of the day does.
    const float CrownEast = 2.5f, CrownNorth = 3.5f;

    static void TreeShade(World world, Span<uint> pixels, int stride, int tx0, int ty0, int tx1, int ty1)
    {
        int wide = (tx1 - tx0 + 1) * TS, high = (ty1 - ty0 + 1) * TS;
        byte[]? much = null;
        for (int ty = ty0 - Reads; ty <= ty1 + Reads; ty++)
            for (int tx = tx0 - Reads; tx <= tx1 + Reads; tx++)
            {
                ushort tree = world.GetTile(TileLayer.Object, tx, ty);
                (int Across, int Down) size = tree == Tiles.None ? (0, 0) : ObjectArt.CrownShade(tree);
                if (size.Across == 0) continue;
                ushort under = world.GetTile(TileLayer.Ground, tx, ty);
                if (under == Tiles.None || !Tiles.IsSky[under]) continue;
                if (much == null)
                {
                    much = ArrayPool<byte>.Shared.Rent(wide * high);
                    much.AsSpan(0, wide * high).Clear();
                }
                float cx = (tx - tx0) * TS + TS / 2 + CrownEast, cy = (ty + 1 - ty0) * TS - CrownNorth;
                int left = Math.Max(0, (int)(cx - size.Across) - 1), right = Math.Min(wide - 1, (int)(cx + size.Across) + 1);
                for (int y = Math.Max(0, (int)(cy - size.Down) - 1); y <= Math.Min(high - 1, (int)(cy + size.Down) + 1); y++)
                    for (int x = left; x <= right; x++)
                    {
                        float u = (x + 0.5f - cx) / size.Across, v = (y + 0.5f - cy) / size.Down, far = MathF.Sqrt(u * u + v * v);
                        if (far > 1) continue;
                        byte step = (byte)(far <= crownSteps[0].Far ? 3 : far <= crownSteps[1].Far ? 2 : 1);
                        ref byte here = ref much[y * wide + x];
                        if (step > here) here = step;
                    }
            }
        if (much == null) return;
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
            {
                ushort ground = world.GetTile(TileLayer.Ground, tx, ty);
                if (ground == Tiles.None || !Tiles.IsSky[ground] || Tiles.IsEdge[ground]) continue;
                var (r, g, b) = TerrainLooks.Ground(ground).Sunless;
                float takes = SunOn(ground) ? LeavesTake : DimSkyTakes;
                for (int y = (ty - ty0) * TS; y < (ty - ty0 + 1) * TS; y++)
                    for (int x = (tx - tx0) * TS; x < (tx - tx0 + 1) * TS; x++)
                    {
                        byte step = much[y * wide + x];
                        if (step == 0) continue;
                        float share = takes * crownSteps[3 - step].Much;
                        ref uint pixel = ref pixels[y * stride + x];
                        pixel = (uint)((pixel & 255) * (1 - share * (1 - r)) + 0.5f) | (uint)((pixel >> 8 & 255) * (1 - share * (1 - g)) + 0.5f) << 8 | (uint)((pixel >> 16 & 255) * (1 - share * (1 - b)) + 0.5f) << 16 | pixel & 0xFF000000;
                    }
            }
        ArrayPool<byte>.Shared.Return(much);
    }
}
