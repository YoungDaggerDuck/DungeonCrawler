// What still glows between columns of basalt (decision 0172), in the floor and low down in a wall's front: drawn once more after the world's light, so that the dark never dims it, at the depth of the tile it is of, so that a wall or whoever stands before
// it hides it. It breathes slowly, one place after another, by the clock and the place alone. And the ground round it is a little lit by it. WorldRenderer.cs is the hub; what glows where is TerrainPainter.Columns.cs's.

using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    /// <summary>How far what glows between columns lights the ground, in tiles, in what colour and how brightly at the most.</summary>
    const double EmberReach = 2.6, EmberStrength = 0.46;
    static readonly Rgba emberColour = new(255, 112, 42);

    // How brightly it glows at a place of the world, in pixels.
    static double EmberBreath(double clock, double wx, double wy) => 0.80 + 0.20 * Math.Sin(clock * 1.7 + wx / 23 + wy / 15);

    // Its light, among the still ones: a chunk's worth.
    void LightEmbers(BakedChunk chunk, double clock, int tx0, int ty0, int tx1, int ty1)
    {
        foreach ((int x, int y, bool wall, float hot) in chunk.Embers)
        {
            if (x + EmberReach < tx0 - LightMargin || x - EmberReach > tx1 + LightMargin + 1 || y + EmberReach + 1 < ty0 - LightMargin || y - EmberReach > ty1 + LightMargin + 1) continue;
            if (!stamps.TryGetValue((x, y, true), out LightStamp? stamp))
            {
                stamp = new LightStamp();
                // What glows in a wall's front lights the ground at its foot.
                stamp.Make(world, x + 0.5, wall ? y + 1.25 : y + 0.5, EmberReach, soft: true);
                stamps[(x, y, true)] = stamp;
                StampsMade++;
            }
            light.Add(stamp, emberColour, EmberStrength * hot * EmberBreath(clock, x * TS, y * TS));
        }
    }

    // What glows itself, after the light has been laid.
    void DrawEmbers(in View view, double clock, double south, double span, int tx0, int ty0, int tx1, int ty1)
    {
        int s = view.S;
        renderer.Depth = DepthMode.Read;
        foreach (BakedChunk chunk in seen)
        {
            foreach ((int x, int y, bool wall, _) in chunk.Embers)
            {
                if (x < tx0 || x > tx1 || y < ty0 || y > ty1 || (wall ? chunk.WallGlow : chunk.GroundGlow) is not { } glow) continue;
                (int lx, int ly) = (x - chunk.Cx * Chunk.Size, y - chunk.Cy * Chunk.Size);
                renderer.Z = (south - (y + 1) * TS) / span;
                renderer.Alpha = EmberBreath(clock, x * TS, y * TS);
                if (wall) renderer.DrawImage(glow, lx * TS, ly * TerrainPainter.BlockHeight, TS, TerrainPainter.BlockHeight, view.TileX(x), view.TileY(y) - Look.TopRise * s, TS * s, TerrainPainter.BlockHeight * s);
                else renderer.DrawImage(glow, lx * TS, ly * TS, TS, TS, view.TileX(x), view.TileY(y), TS * s, TS * s);
            }
        }
        (renderer.Alpha, renderer.Depth, renderer.Z) = (1, DepthMode.Off, 0);
    }
}
