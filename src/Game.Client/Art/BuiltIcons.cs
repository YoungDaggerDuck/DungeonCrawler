// The icons of what a house is built of (decisions 0109 and 0111), made from the looks the world is painted from, so that the
// two cannot drift apart: a floor as a square of its boards with their ends below, a wall as a small block, its top over its
// face. ItemArt.cs asks for them.

using Engine.Graphics;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Art;

static class BuiltIcons
{
    const int Wide = 14, High = 14;

    public static PixelCanvas Floor(ushort kind)
    {
        FloorLook look = TerrainLooks.Floor(kind);
        var icon = new PixelCanvas(Wide, High);
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++)
            {
                int lip = y - (High - 3), tone = lip switch { 0 => 6, 1 => 4, 2 => 2, _ => y == 0 || x == 0 ? 5 : x == Wide - 1 ? 2 : look.At(x + 1, y + 1) };
                if (lip > 0 && x % 5 == 4) tone = 1;
                icon.SetPixel(x, y, look.Wood[tone]);
            }
        return icon;
    }

    public static PixelCanvas Wall(ushort kind)
    {
        var world = new World(0);
        world.AddChunk(new Chunk(0, 0));
        world.SetTile(TileLayer.Wall, 4, 4, kind);
        PixelCanvas block = TerrainPainter.BlockAlone(world, 4, 4);
        // Five rows of its sixteen of top, and eleven of its sixteen of face.
        ReadOnlySpan<int> rows = [0, 1, 3, 14, 15, 16, 17, 18, 20, 21, 23, 24, 26, 28, 30, 31];
        var icon = new PixelCanvas(TerrainPainter.BlockWidth, rows.Length);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < icon.Width; x++) icon.SetPixel(x, y, block.GetPixel(x, rows[y]));
        return icon;
    }
}
