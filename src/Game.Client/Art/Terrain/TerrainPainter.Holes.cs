// A hole in the ground (Tiles.NoFooting where there is no water): one looks down into it from the south, so its far side is seen, the ground's own rock going down as a wall's front does and lost in the dark; of its sides a little; of its near side nothing.
// All of it is by the tile and the pixel's place, in the tones of the ground it is cut into, darker by steps.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // How far down the far side is seen, how wide a side is, in pixels, and how many steps it takes to the dark. (Not the whole of a tile: a hole one tile deep shows some dark under it too, or it looks like a log lying there.)
    const int HoleDeep = 11, HoleSide = 4, HoleSteps = 6;

    static uint HoleColour(in Around a, int tx, int ty, int lx, int ly, ushort north, bool wallNorth, int bulge, int wx, int wy)
    {
        // How far below the ground's curving edge, in pixels: under a wall's foot the edge is the tile's own.
        float down = north == Tiles.None ? 99 : ly + 0.5f - (wallNorth ? 0 : bulge / 8f);
        ushort west = a.Ground(tx - 1, ty), east = a.Ground(tx + 1, ty);
        float side = Math.Min(west != Tiles.None ? lx + 0.5f - bulge / 8f : 99, east != Tiles.None ? TS - lx - 0.5f - bulge / 8f : 99);
        if (down < HoleDeep)
        {
            GroundLook look = TerrainLooks.Ground(north);
            // Lumps of the rock, each with its light on the upper left, wedged in one another: broken ground, not laid.
            const float wide = 8.5f, high = 6.5f;
            float px = wx + 0.5f, py = down + ty * 40;
            int ci = (int)MathF.Floor(px / wide), cj = (int)MathF.Floor(py / high), whose = 0;
            float near = 99, next = 99, ox = 0, oy = 0;
            for (int j = cj - 1; j <= cj + 1; j++)
                for (int i = ci - 1; i <= ci + 1; i++)
                {
                    float mx = (i + 0.5f + 0.8f * (Value(i * 3.7f, j * 5.1f, 0x7A1) - 0.5f) + 0.5f * (j & 1)) * wide, my = (j + 0.5f + 0.7f * (Value(i * 4.3f, j * 2.9f, 0x7A2) - 0.5f)) * high;
                    float dx = px - mx, dy = (py - my) * 1.25f, far = MathF.Max(MathF.Abs(dx), MathF.Abs(dy)) + 0.55f * MathF.Min(MathF.Abs(dx), MathF.Abs(dy));
                    if (far < near) (next, near, ox, oy, whose) = (near, far, dx, dy, Hash.Below(i, j, 0x7A3, 3));
                    else if (far < next) next = far;
                }
            int tone = 2 + (whose > 0 ? 1 : 0) + (ox + oy < -1.6f ? 1 : ox + oy > 2.6f ? -1 : 0);
            if (next - near < 1.0f) tone = ox + oy < 0 ? tone : -1;
            if (down < 1) tone = look.Tones.Length;
            // Darker with every step down, and before the sides.
            // Slowly at first: a side that is dark from its brim on looks like a roll lying there, not like a way down.
            double step = Math.Min(1, ((int)(down * HoleSteps / HoleDeep) + (side < 2 ? 1 : 0)) / (double)HoleSteps);
            Rgba own = tone < 0 ? Palette.Between(look.Tones[0], Palette.Void, 0.3) : look.Tones[Math.Min(tone, look.Tones.Length - 1)];
            return Pack(Palette.Between(own, Palette.Void, down < 1 ? 0 : 0.26 + 0.74 * step * Math.Sqrt(step)));
        }
        if (side < HoleSide)
        {
            GroundLook look = TerrainLooks.Ground(west != Tiles.None && lx < TS / 2 ? west : east != Tiles.None ? east : west);
            return Pack(Palette.Between(look.Tones[1], Palette.Void, side < 1.2f ? 0.45 : side < 2.6f ? 0.68 : 0.86));
        }
        return Pack(Palette.Void);
    }
}
