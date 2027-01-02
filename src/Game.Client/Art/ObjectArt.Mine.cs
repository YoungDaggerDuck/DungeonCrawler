// What is in an old mine (decision 0214; ObjectArt.cs is the hub; the drawings are MineDrawings.g.cs, written by tools/mockups/export_sites.py from mine.py). The rails are the ground's (Terrain/TerrainPainter.Rails.cs), and a cart that moves is the scene's (Rendering/Scene.Riding.cs).

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfMine(ushort kind) => kind is > Tiles.Rail and <= Tiles.LastMine;

    // Which way a cart or a buffer stands is its tile's state.
    static bool MineByState(ushort kind) => kind is Tiles.MineCart or Tiles.MineCartFull or Tiles.RailBuffer;

    static Drawing[] MineDrawingsOf(ushort kind) => kind switch
    {
        Tiles.MineCart => MineDrawings.Carts, Tiles.MineCartFull => MineDrawings.CartsFull, Tiles.MineProp => MineDrawings.Props, Tiles.MinePropLit => MineDrawings.PropsLit, Tiles.MineBeam => MineDrawings.Beams, Tiles.MineBeamLit => MineDrawings.BeamsLit, Tiles.RailBuffer => MineDrawings.Buffers,
        Tiles.MineCrate => MineDrawings.Crates, Tiles.MineSpoil => MineDrawings.Spoil, _ => MineDrawings.StuckPick,
    };

    // Counted once: the drawings are made anew each time they are asked for.
    static class MineCounts
    {
        public static readonly int[] Of = [.. Enumerable.Range(0, Tiles.Count).Select(k => OfMine((ushort)k) ? MineDrawingsOf((ushort)k).Length : 0)];
    }

    static int MineDesigns(ushort kind) => MineCounts.Of[kind];

    static Picture MinePicture(ushort kind, int design)
    {
        Drawing drawn = MineDrawingsOf(kind)[design % MineDesigns(kind)];
        PixelCanvas colour = drawn.Colour();
        var picture = new Picture(colour, drawn.OriginX, drawn.OriginY, drawn.Shining());
        // (Props have no shadow of their own: the beam's would lie across the rails, a gallery away from what throws it. That of a beam laid from rock to rock falls beside it, on the floor under it, and says how high up it is.)
        if (kind is Tiles.MineBeam or Tiles.MineBeamLit)
        {
            // (On a canvas broad enough for its shade: a drawing is cut to what there is of it.)
            const int half = 22;
            return new Picture(Placed(colour, 2 * half, colour.Height, half - drawn.OriginX, 0), half, drawn.OriginY, drawn.Shining() is { } shines ? Placed(shines, 2 * half, colour.Height, half - drawn.OriginX, 0) : null)
            {
                Ground = BeamShade(2 * half, colour.Height, half, drawn.OriginY),
                // (It lies on the rock before the gallery, and so before that rock's top.)
                Back = -(Look.TS + 1),
            };
        }
        return kind is Tiles.MineProp or Tiles.MinePropLit ? picture : picture with { Cast = Cast(colour, 0, ShadePlum) };
    }

    // The shade of a beam on the floor of a gallery three tiles deep: as broad as it is, some fourteen pixels to the right of it, so that the floor is seen between them, lighter along its edges.
    static PixelCanvas BeamShade(int wide, int high, int x0, int foot)
    {
        var shade = new PixelCanvas(wide, high);
        for (int y = Math.Max(0, foot - 3 * Look.TS + 5); y < Math.Min(high, foot - 1); y++)
            for (int x = x0 + 8; x < Math.Min(wide, x0 + 21); x++) shade.SetPixel(x, y, ShadePlum with { A = (byte)(x == x0 + 8 || x == x0 + 20 ? 50 : 96) });
        return shade;
    }

    /// <summary>A cart on its way, by which way it stands: an eighth of half a turn on from the rails that run across, each.</summary>
    public static Picture CartAt(int yaw)
    {
        Drawing drawn = MineDrawings.Carts[yaw & 7];
        return new Picture(drawn.Colour(), drawn.OriginX, drawn.OriginY);
    }
}
