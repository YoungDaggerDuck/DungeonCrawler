// Rails (decision 0214): laid over the ground as boards are, but the ground is seen between them. Which way a tile of them runs is Game.Sim's Rails to say, from the tiles beside it; where three or four come together they cross. Now and then a sleeper is broken.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // By the bits of the sides it runs to (Rails.Runs): across, down, and the four corners.
    static readonly (int Runs, int Drawing)[] railRuns = [(0b0101, 0), (0b1010, 1), (0b0110, 2), (0b0011, 3), (0b1100, 4), (0b1001, 5)];
    static readonly Lazy<(PixelCanvas Colour, int Left, int Top)[][]> railPictures = new(() => [.. new[] { MineDrawings.Rails, MineDrawings.RailsWorn }.Select(static all => all.Select(static d => (d.Colour(), d.OriginX, d.OriginY)).ToArray())]);

    static void RailTiles(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1)
    {
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
            {
                if (!Rails.At(world, tx, ty)) continue;
                int runs = Rails.Runs(Rails.Joins(world, tx, ty)), worn = Hash.Below(tx, ty, 0xD3A1, 5) == 0 ? 1 : 0;
                bool straight = false;
                foreach ((int all, int drawing) in railRuns)
                {
                    // A corner is drawn where nothing runs straight on.
                    if ((runs & all) != all || drawing >= 2 && straight) continue;
                    straight |= drawing < 2;
                    Lay(railPictures.Value[worn][drawing], (tx - originTx) * TS + TS / 2, (ty - originTy) * TS + TS);
                    if (drawing >= 2) break;
                }
            }

        void Lay((PixelCanvas Colour, int Left, int Top) rail, int x, int y)
        {
            Span<uint> pixels = into.Edit();
            ReadOnlySpan<uint> drawn = rail.Colour.Pixels;
            for (int j = 0; j < rail.Colour.Height; j++)
                for (int i = 0; i < rail.Colour.Width; i++)
                {
                    uint tone = drawn[j * rail.Colour.Width + i];
                    int px = x - rail.Left + i, py = y - rail.Top + j;
                    if (tone >> 24 != 0 && (uint)px < (uint)into.Width && (uint)py < (uint)into.Height) pixels[py * into.Width + px] = tone;
                }
        }
    }
}
