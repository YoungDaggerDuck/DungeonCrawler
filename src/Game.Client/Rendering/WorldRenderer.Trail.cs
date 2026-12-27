// Where somebody has trodden in silver grass (decision 0175): under the ash it is green, and for a while one sees that. Of the ground as it is painted (BakedChunk.Ground) a small patch round each step is laid over it once more in green: the same blades, the same shade of a wall over them. Which step it is and how much of it is left the
// scene says (Scene.Silver.cs). A patch is made as its step is first seen, and there are so many places for them and no more.

using Engine;
using Engine.Graphics;
using Game.Art.Terrain;
using Game.Content;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    const int TreadWide = 37, TreadHigh = 27, Treads = 48;

    readonly (int Number, PixelCanvas Picture)[] treads = [.. Enumerable.Range(0, Treads).Select(_ => (0, new PixelCanvas(TreadWide, TreadHigh)))];
    Rgba[]? greens;

    // Each lightness silver grass can have, in green: its own tones by the green they are where the meadow has none on it, and what is between and under them as they are.
    static Rgba[] Greens()
    {
        PlainLook look = TerrainLooks.Ground(Tiles.SilverGrass).Plain!;
        var known = new List<(int Light, Rgba Green)>();
        foreach ((Rgba[] silver, int k) in new[] { (look.Ramp, 0), (look.Darker, 1), (look.Paler, 2) })
            for (int t = 0; t < silver.Length; t++) known.Add((LightOf(silver[t]), look.Green![k][t]));
        known.Sort((a, b) => a.Light - b.Light);
        var greens = new Rgba[256];
        for (int light = 0; light < 256; light++)
        {
            (int at, Rgba green) = known.MinBy(q => Math.Abs(q.Light - light));
            double by = Math.Clamp((double)light / at, 0, 1.12);
            greens[light] = new Rgba((byte)Math.Min(255, green.R * by), (byte)Math.Min(255, green.G * by), (byte)Math.Min(255, green.B * by));
        }
        return greens;
    }

    static int LightOf(Rgba c) => (c.R * 30 + c.G * 59 + c.B * 11) / 100;

    // With what lies on the ground, before the light.
    void DrawTrodden(in View view)
    {
        if (Temple is not { Trodden.Count: > 0 } temple) return;
        foreach (TempleView.Tread tread in temple.Trodden)
        {
            int x = Num.FloorToInt(tread.X) - TreadWide / 2, y = Num.FloorToInt(tread.Y) - TreadHigh / 2;
            ref (int Number, PixelCanvas Picture) kept = ref treads[tread.Number % Treads];
            if (kept.Number != tread.Number)
            {
                PaintTread(kept.Picture, x, y, tread.Large);
                kept.Number = tread.Number;
            }
            int left = view.SpeckX(x), top = view.SpeckY(y);
            if (left >= view.Width || top >= view.Height || left + TreadWide * view.S <= 0 || top + TreadHigh * view.S <= 0) continue;
            renderer.Alpha = Math.Clamp(tread.Strength, 0, 1);
            renderer.DrawImage(kept.Picture, left, top, TreadWide * view.S, TreadHigh * view.S);
        }
        renderer.Alpha = 1;
    }

    void PaintTread(PixelCanvas on, int left, int top, double large)
    {
        greens ??= Greens();
        on.Fill(Rgba.Clear);
        for (int y = 0; y < TreadHigh; y++)
            for (int x = 0; x < TreadWide; x++)
            {
                int wx = left + x, wy = top + y;
                double dx = (x - TreadWide / 2) / (11.0 * large), dy = (y - TreadHigh / 2) / (7.5 * large), d = Math.Sqrt(dx * dx + dy * dy) + 0.55 * (Hash.Hash2(wx >> 1, wy >> 1, 0x5B41) - 0.5), much = Math.Floor(Math.Clamp(1.5 * Math.Clamp(1.35 - d, 0, 1), 0, 1) * 4 + 0.5) / 4;
                if (much <= 0 || GroundAt(wx, wy) is not { } ground) continue;
                // Only the grass: neither a flower in it nor what lies beside it. Silver is a grey that leans to green and blue.
                if (ground.G < ground.R + 8 || ground.B < ground.R + 4 || Math.Abs(ground.G - ground.B) > 26) continue;
                on.SetPixel(x, y, greens[LightOf(ground)].WithAlpha((byte)(255 * 0.66 * much)));
            }
    }

    // The ground's pixel as it is painted, if it is silver grass and its chunk has been painted.
    Rgba? GroundAt(int x, int y)
    {
        int tx = Num.FloorDiv(x, TS), ty = Num.FloorDiv(y, TS), cx = Num.FloorDiv(tx, Worlds.Chunk.Size), cy = Num.FloorDiv(ty, Worlds.Chunk.Size);
        if (!baked.TryGetValue(Key(cx, cy), out BakedChunk? chunk) || world.GetTile(TileLayer.Ground, tx, ty) != Tiles.SilverGrass) return null;
        return chunk.Ground.GetPixel(x - cx * BakedChunk.Pixels, y - cy * BakedChunk.Pixels);
    }
}
