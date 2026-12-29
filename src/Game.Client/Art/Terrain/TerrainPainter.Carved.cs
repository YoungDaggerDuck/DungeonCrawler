// Ore that is carved (milestone 27, decision 0203): coal, iron and lodestone, and the gems of deeprock, each lying in a piece broken out of the rock, as the owner approved the gems on 29 December 2026 ("This is really good!"). The pictures are cut from solid shapes and not
// drawn by hand (tools/mockups/gemrock.py and orewall.py; GemPictures.g.cs, OrePictures.g.cs): here one is laid over the front of a block, once the rock is painted. The walls' hub is TerrainPainter.Walls.cs; copper and tin are laid piece by piece by TerrainPainter.Ore.cs.
//
// Which picture a block has goes by its place alone: every other block of a vein has a large one, the ones between them small ones. Light moves their tones by a step, as it does a metal's. Along the edges of a top small pieces lie level with the stone (OreInTop).

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // The picture a block has, and where its first pixel lies in the wall's cell: its foot is the middle of the block's, and a front ends with its tile.
    static (PixelCanvas Picture, int West, int Down) CarvedAt(int tx, int ty, OreLook ore)
    {
        Drawing[] all = ore.Carved!;
        int small = all.Length - ore.Large;
        int which = ((tx + ty) & 1) == 0 ? small + Hash.Below(tx, ty, 0x9E31, ore.Large) : Hash.Below(tx, ty, 0x9E32, small);
        return (ore.CarvedPictures[which], TS / 2 - all[which].OriginX, Look.TopRise + TS - all[which].OriginY);
    }

    static void CarvedInFront(int tx, int ty, OreLook ore, Span<uint> cell, Span<uint> form, int stride)
    {
        (PixelCanvas picture, int west, int down) = CarvedAt(tx, ty, ore);
        for (int v = 0; v < picture.Height; v++)
            for (int u = 0; u < picture.Width; u++)
            {
                int x = west + u, y = down + v;
                if (picture.GetPixel(u, v) is not { A: > 0 } tone || (uint)x >= TS || (uint)y >= Look.BlockHigh) continue;
                int at = y * stride + x;
                if (cell[at] == 0) continue; // where the rock itself is not
                (cell[at], form[at]) = (Pack(tone), Relief.Drawn(Math.Clamp(-0.06 * (x - TS / 2), -0.24, 0.24), 0.18, front: (form[at] & Relief.FrontBit) != 0, steps: true));
            }
    }

    // Where a star may stand on a block's ore: where a glint of it begins, one to a glint.
    static void CarvedStars(int tx, int ty, OreLook ore, List<(int X, int Y, int Row)> into)
    {
        (PixelCanvas picture, int west, int down) = CarvedAt(tx, ty, ore);
        for (int v = 0; v < picture.Height; v++)
            for (int u = 0; u < picture.Width; u++)
                if (Glints(u, v) && !Glints(u, v - 1) && !Glints(u - 1, v) && !Glints(u + 1, v - 1) && !Glints(u - 1, v - 1)) into.Add((tx * TS + west + u, ty * TS - Look.TopRise + down + v, ty));

        bool Glints(int u, int v) => u >= 0 && v >= 0 && u < picture.Width && picture.GetPixel(u, v) == ore.Tones[5];
    }
}
