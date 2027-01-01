// What shines in the Underglow of itself (milestone 30; WorldRenderer.cs is the hub): the threads in its earth and the shelves in its rock, drawn once more after the world's light. Through the threads light goes in waves, as if somebody had told them something and they passed it on: by the clock and the place alone.
// What glows where is TerrainPainter.Shelves.cs's.

using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    // How brightly a place of them shines: hardly, and now and then a good deal as a wave goes through.
    static double ThreadWave(double clock, double tx, double ty)
    {
        double at = clock * 0.32 - 0.070 * tx - 0.045 * ty + 0.9 * Engine.Noise.VNoise(tx / 11.0, ty / 11.0, 0x3EA5);
        at -= Math.Floor(at);
        double wave = at < 0.30 ? Math.Sin(Math.PI * at / 0.30) : 0;
        return 0.34 + 0.50 * wave;
    }

    void DrawThreads(in View view, double clock, double south, double span, int tx0, int ty0, int tx1, int ty1)
    {
        int s = view.S;
        renderer.Depth = DepthMode.Read;
        foreach (BakedChunk chunk in seen)
        {
            foreach ((int x, int y, int many, bool wall) in chunk.Threads)
            {
                if (x + many <= tx0 || x > tx1 || y < ty0 || y > ty1 || (wall ? chunk.WallGlow : chunk.GroundGlow) is not { } glow) continue;
                (int lx, int ly) = (x - chunk.Cx * Chunk.Size, y - chunk.Cy * Chunk.Size);
                renderer.Z = (south - (y + 1) * TS) / span;
                // (Magma that moves is painted whole by itself: OpenWater. This is for what of it lies still yet.)
                if (!wall && world.GetTile(TileLayer.Ground, x, y) == Tiles.Lava && Moves(x, y)) continue;
                renderer.Alpha = wall ? 0.86 : world.GetTile(TileLayer.Ground, x, y) == Tiles.Lava ? 1 : ThreadWave(clock, x + many / 2.0, y);
                if (wall) renderer.DrawImage(glow, lx * TS, ly * TerrainPainter.BlockHeight, TS, TerrainPainter.BlockHeight, view.TileX(x), view.TileY(y) - Look.TopRise * s, TS * s, TerrainPainter.BlockHeight * s);
                else renderer.DrawImage(glow, lx * TS, ly * TS, many * TS, TS, view.TileX(x), view.TileY(y), many * TS * s, TS * s);
            }
        }
        AnswerThreads(view, south, span);
        (renderer.Alpha, renderer.Depth, renderer.Z) = (1, DepthMode.Off, 0);
    }

    // Where a ring of light goes through them (Scene.Answers.cs) they shine once more: half a tile at a time, so that it is round.
    void AnswerThreads(in View view, double south, double span)
    {
        if (Temple is not { Rings.Count: > 0 } temple) return;
        const int half = TS / 2;
        double reach = TempleView.AnswersGo * TempleView.AnswersFor;
        (double west, double north, double east, double below) = (double.MaxValue, double.MaxValue, double.MinValue, double.MinValue);
        foreach (TempleView.Ring ring in temple.Rings)
            (west, north, east, below) = (Math.Min(west, ring.X - reach), Math.Min(north, ring.Y - reach), Math.Max(east, ring.X + reach), Math.Max(below, ring.Y + reach));
        int x0 = Engine.Num.FloorToInt(Math.Max(west, view.Left) / half), x1 = Engine.Num.FloorToInt(Math.Min(east, view.Right) / half), y0 = Engine.Num.FloorToInt(Math.Max(north, view.Top) / half), y1 = Engine.Num.FloorToInt(Math.Min(below, view.Bottom) / half);
        renderer.Blend = BlendMode.Lighter;
        foreach (BakedChunk chunk in seen)
        {
            if (chunk.GroundGlow is not { } glow) continue;
            int cx = chunk.Cx * Chunk.Size * 2, cy = chunk.Cy * Chunk.Size * 2;
            for (int y = Math.Max(y0, cy); y <= Math.Min(y1, cy + 2 * Chunk.Size - 1); y++)
                for (int x = Math.Max(x0, cx); x <= Math.Min(x1, cx + 2 * Chunk.Size - 1); x++)
                {
                    double there = temple.Answer((x + 0.5) * half, (y + 0.5) * half);
                    if (there < 0.04 || world.GetTile(TileLayer.Ground, x >> 1, y >> 1) != Tiles.Threadsoil) continue;
                    renderer.Z = (south - ((y >> 1) + 1) * TS) / span;
                    renderer.Alpha = there;
                    renderer.DrawImage(glow, (x - cx) * half, (y - cy) * half, half, half, view.SpeckX(x * half), view.SpeckY(y * half), half * view.S, half * view.S);
                }
        }
        renderer.Blend = BlendMode.SourceOver;
    }

    // And what stands there.
    void DrawAnswers(double south, double span, int s)
    {
        if (Temple is not { Rings.Count: > 0 }) return;
        renderer.Blend = BlendMode.Lighter;
        foreach (Standing item in standing)
        {
            if (item.Shines < 0.04f || item.Glow == null) continue;
            renderer.Z = (south - item.BaseY) / span;
            renderer.Alpha = 0.55 * item.Shines * (1 - item.Clear);
            if (item.Bend != 0) DrawStanding(item.Glow, item, s);
            else renderer.DrawImage(item.Glow, item.Dx, item.Dy, item.Glow.Width * s, item.Glow.Height * s);
        }
        (renderer.Blend, renderer.Alpha) = (BlendMode.SourceOver, 1);
    }
}
