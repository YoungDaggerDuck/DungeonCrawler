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

    public static PixelCanvas Wall(ushort kind) => Block(kind, 4, 4, [0, 1, 3, 6, 7, 8, 9, 10, 12, 13, 15, 16, 18, 20, 22, 23]); // five rows of its eight of top, and eleven of its sixteen of face

    /// <summary>A block of rock that lies in layers (decision 0180), as it stands at a place where it shows what it is.</summary>
    public static PixelCanvas Rock(ushort kind)
    {
        (int x, int y) = kind switch
        {
            Tiles.SlateWall => (10, 2), Tiles.DeeprockWall => (5, 3), Tiles.SandstoneWall => (6, 7), Tiles.WhiteMarbleWall => (12, 2), Tiles.RoseMarbleWall => (10, 5), Tiles.NavyMarbleWall => (3, 5), _ => (6, 5),
        };
        // (In a slot nothing is lit, and the darkest of a dark rock would be a black ring round it: so it is shown as a torch near by would show it, every tone a quarter of the way to its lightest and past it.)
        Rgba light = Palette.Between(TerrainLooks.Wall(kind).Glint, new Rgba(255, 255, 255), 0.3);
        PixelCanvas icon = Block(kind, x, y, [0, 1, 2, 4, 6, 7, 8, 9, 10, 12, 14, 16, 18, 20, 22, 23]);
        if (kind is not (Tiles.SlateWall or Tiles.DeeprockWall or Tiles.NavyMarbleWall or Tiles.RimstoneWall)) return icon;
        if (kind == Tiles.RimstoneWall) light = Rgba.Hex("#7fcdb4"); // (its seams' own mint, or it turns grey)
        for (int py = 0; py < icon.Height; py++)
            for (int px = 0; px < icon.Width; px++)
                if (icon.GetPixel(px, py) is { A: > 0 } tone) icon.SetPixel(px, py, Palette.Between(tone, light, 0.24));
        return icon;
    }

    static PixelCanvas Block(ushort kind, int x0, int y0, ReadOnlySpan<int> rows)
    {
        var world = new World(0);
        world.AddChunk(new Chunk(0, 0));
        world.SetTile(TileLayer.Wall, x0, y0, kind);
        PixelCanvas block = TerrainPainter.BlockAlone(world, x0, y0);
        var icon = new PixelCanvas(TerrainPainter.BlockWidth, rows.Length);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < icon.Width; x++) icon.SetPixel(x, y, block.GetPixel(x, rows[y]));
        return icon;
    }
}
