// What lies frozen in a wall of ice (milestone 30; TerrainPainter.Walls.cs is the hub): the thing's own picture from the bag, seen through the ice. Its colours go over into the ice's, the white cracks and edges of the ice run over it, and along its upper left it is darker,
// where the ice closes round it. Which thing it is, is the wall's state (Content/InIce.cs), so that anything there is can be found so.

using System.Collections.Concurrent;
using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // Each picture once: what is in the ice is painted as often as its block is.
    static readonly ConcurrentDictionary<ushort, PixelCanvas> held = new();

    static readonly Rgba clearIce = Rgba.Hex("#8fcbec"), clearDeep = Rgba.Hex("#74b7e0");

    static void InTheIce(ushort item, Span<uint> cell, int stride)
    {
        PixelCanvas picture = held.GetOrAdd(item, static k => ItemArt.Paint(k));
        int west = (TS - picture.Width) / 2, down = Look.BlockHigh - 2 - picture.Height;
        bool On(int u, int v) => u >= 0 && v >= 0 && u < picture.Width && v < picture.Height && picture.GetPixel(u, v).A > 0;
        // First the ice about it: clear, so that one sees into it, a tone deeper toward its foot.
        for (int y = Look.TopRise; y < Look.BlockHigh - 1; y++)
            for (int x = 1; x < TS - 1; x++)
            {
                int at = y * stride + x;
                Rgba was = Rgba.Unpack(cell[at]);
                if (was.A == 0 || was.R > 236) continue;
                double near = 9;
                for (int v = -2; v <= 2; v++)
                    for (int u = -2; u <= 2; u++)
                        if (On(x - west + u, y - down + v)) near = Math.Min(near, Math.Sqrt(u * u + v * v));
                if (near < 2.9) cell[at] = Pack(Palette.Between(was, y > Look.BlockHigh - 8 ? clearDeep : clearIce, 0.82));
            }
        for (int v = -1; v <= picture.Height; v++)
            for (int u = -1; u <= picture.Width; u++)
            {
                int x = west + u, y = down + v;
                if ((uint)x >= TS || y < Look.TopRise || y >= Look.BlockHigh) continue;
                int at = y * stride + x;
                if (cell[at] == 0) continue;
                Rgba ice = Rgba.Unpack(cell[at]);
                int light = (ice.R * 30 + ice.G * 59 + ice.B * 11) / 100;
                if (On(u, v))
                {
                    Rgba own = picture.GetPixel(u, v);
                    // (Seen through ice all things are a little bluer and paler.)
                    Rgba cold = new((byte)(own.R * 0.78 + 18), (byte)(own.G * 0.86 + 24), (byte)Math.Min(255, own.B * 0.90 + 42));
                    cell[at] = Pack(Palette.Between(ice, cold, light > 232 ? 0.45 : 0.86));
                }
                else if (light <= 226 && (On(u + 1, v) || On(u, v + 1))) cell[at] = Pack(new Rgba((byte)(ice.R * 0.66), (byte)(ice.G * 0.76), (byte)(ice.B * 0.86)));
                else if (On(u - 1, v) || On(u, v - 1)) cell[at] = Pack(Palette.Between(ice, Rgba.White, 0.55));
            }
    }
}
