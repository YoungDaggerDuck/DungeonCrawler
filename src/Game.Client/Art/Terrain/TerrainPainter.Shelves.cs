// What gives light of itself in the Underglow (milestone 30; the hubs are TerrainPainter.Walls.cs and TerrainPainter.Ground.cs): shelves that grow out of the face of its rock, and the threads in its earth. Both are painted as they are seen in any light, and once more, by what of them shines, into the picture that is
// drawn after the light (ChunkBaker.List says where, WorldRenderer.Threads.cs draws it). Which shelves a block has, and of which colour, goes by its place: some tiles together have one colour.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    const int ShelfDesigns = 4;
    static readonly Lazy<(PixelCanvas Colour, PixelCanvas? Shines)[]> shelves = new(() => [.. FarDrawings.Shelves.Select(d => (d.Colour(), d.Shining()))]);

    /// <summary>Which of the four colours what grows at a place of the Underglow has: one over some eight tiles each way.</summary>
    public static int UnderglowHue(int tx, int ty) => Tiles.UnderglowHue(tx, ty);

    /// <summary>Whether a block of its rock has shelves in its face: two in five.</summary>
    public static bool HasShelves(int tx, int ty) => Hash.Hash2(tx, ty, 0x3EA2) < 0.40;

    static void ShelvesInFront(int tx, int ty, Span<uint> cell, Span<uint> shines, int stride)
    {
        if (!HasShelves(tx, ty)) return;
        Drawing drawn = FarDrawings.Shelves[UnderglowHue(tx, ty) * ShelfDesigns + Hash.Below(tx, ty, 0x3EA3, ShelfDesigns)];
        (PixelCanvas colour, PixelCanvas? lit) = shelves.Value[UnderglowHue(tx, ty) * ShelfDesigns + Hash.Below(tx, ty, 0x3EA3, ShelfDesigns)];
        int west = TS / 2 - drawn.OriginX, down = Look.BlockHigh - drawn.OriginY;
        for (int v = 0; v < colour.Height; v++)
            for (int u = 0; u < colour.Width; u++)
            {
                int x = west + u, y = down + v, at = y * stride + x;
                if ((uint)x >= TS || y < 0 || y >= Look.BlockHigh || colour.GetPixel(u, v) is not { A: > 0 } tone || cell[at] == 0) continue;
                cell[at] = Pack(tone);
                if (!shines.IsEmpty && lit != null && lit.GetPixel(u, v) is { A: > 0 } light) shines[at] = Pack(light);
            }
    }

    // What of the threads in a rectangle's earth shines, by their own tones as they have just been painted.
    static void ThreadsShine(in Around a, ReadOnlySpan<uint> pixels, Span<uint> shining, int stride, int tx0, int ty0, int tx1, int ty1)
    {
        Rgba[] bits = TerrainLooks.Ground(Tiles.Threadsoil).Plain!.Bits;
        (uint faint, uint thread, uint knot) = (Pack(bits[0]), Pack(bits[1]), Pack(bits[2]));
        uint faintly = Pack(threadLight[0]), clearly = Pack(threadLight[1]), brightly = Pack(threadLight[2]);
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
            {
                if (a.Ground(tx, ty) != Tiles.Threadsoil || a.IsWall(tx, ty)) continue;
                for (int k = 0; k < TS * TS; k++)
                {
                    int at = ((ty - ty0) * TS + k / TS) * stride + (tx - tx0) * TS + k % TS;
                    uint p = pixels[at];
                    if (p == thread) shining[at] = clearly;
                    else if (p == knot) shining[at] = brightly;
                    else if (p == faint) shining[at] = faintly;
                }
            }
    }

    // Magma shines all over: all of it that is its own tone, as it has just been painted. (What moves of it is painted whole by OpenWater; this is for what lies still yet.)
    static void LavaShines(in Around a, ReadOnlySpan<uint> pixels, Span<uint> shining, int stride, int tx0, int ty0, int tx1, int ty1)
    {
        HashSet<uint> own = lavaTones.Value;
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
            {
                if (a.Ground(tx, ty) != Tiles.Lava || a.IsWall(tx, ty)) continue;
                for (int k = 0; k < TS * TS; k++)
                {
                    int at = ((ty - ty0) * TS + k / TS) * stride + (tx - tx0) * TS + k % TS;
                    if (own.Contains(pixels[at])) shining[at] = pixels[at];
                }
            }
    }

    static readonly Lazy<HashSet<uint>> lavaTones = new(() => TerrainLooks.Ground(Tiles.Lava).Water?.Living is { Tints: { } tints, Edge: { } edge } ? [.. tints.Select(Pack), Pack(edge)] : []);

    static readonly Rgba[] threadLight = Palette.Row("#34406a #4f74a6 #9ad4f2");
}
