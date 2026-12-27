// A map of a seed's world (decisions 0047 and 0160): a pixel to a tile, out past the island's shore and its sea from the centre each way,
// each tile in its kind's colour: a wall in the middle tone of its face, open ground in its ground's body tone,
// a pit in the ink of the dark, and what gives light in its light's colour; and the rectangle of every structure
// generation placed outlined (decision 0052). It is made from the plan, chunk by chunk as generation makes them, with
// no window and no world: what generation makes, not what a player has changed. The client's Ui (WorldMapView) writes the biomes' names over it; --overview saves the two.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Rendering;

public static class WorldMap
{
    /// <summary>How far the map of a world with no island reaches from the centre each way, in tiles: the tests' own worlds, past their ring and its warp.</summary>
    public const int Radius = 344;

    /// <summary>How far past the last of an island's land its map goes: over its sea, into the dark.</summary>
    public const int PastTheShore = 72;

    /// <summary>How far the map of a plan's world reaches from the centre each way, in tiles: past its island's shore and sea, if it is one.</summary>
    public static int RadiusOf(Plan plan) => plan.Map.Island is { } island ? island.Reach + PastTheShore : Radius;

    /// <summary>The map of a plan's world, 2·radius pixels square; the centre is the pixel (radius, radius). With no radius given, as far as RadiusOf says.</summary>
    public static PixelCanvas Paint(Plan plan, int radius = 0)
    {
        if (radius <= 0) radius = RadiusOf(plan);
        var picture = new PixelCanvas(2 * radius, 2 * radius);
        int c0 = Num.FloorDiv(-radius, Chunk.Size), c1 = Num.FloorDiv(radius - 1, Chunk.Size);
        for (int cy = c0; cy <= c1; cy++)
            for (int cx = c0; cx <= c1; cx++)
            {
                Chunk chunk = ChunkGen.Make(plan, cx, cy);
                ushort[] ground = chunk.Tiles(TileLayer.Ground), wall = chunk.Tiles(TileLayer.Wall), obj = chunk.Tiles(TileLayer.Object);
                for (int i = 0; i < Chunk.Area; i++)
                {
                    int x = chunk.TileX + i % Chunk.Size + radius, y = chunk.TileY + i / Chunk.Size + radius;
                    if (x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) continue;
                    picture.SetPixel(x, y, ColourOf(ground[i], wall[i], obj[i]));
                }
            }
        // Where generation placed a structure, its rectangle is outlined.
        foreach (Laid laid in plan.PlacedIn(-radius, -radius, radius - 1, radius - 1))
            for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                for (int x = laid.X; x < laid.X + laid.Width; x++)
                {
                    bool edge = x == laid.X || y == laid.Y || x == laid.X + laid.Width - 1 || y == laid.Y + laid.Height - 1;
                    if (edge && x + radius >= 0 && y + radius >= 0 && x + radius < picture.Width && y + radius < picture.Height) picture.SetPixel(x + radius, y + radius, Mark);
                }
        return picture;
    }

    /// <summary>The colour a structure's outline is on the map: no tile's.</summary>
    public static readonly Rgba Mark = Palette.Bone[3];

    /// <summary>The colour a tile is on the map.</summary>
    public static Rgba ColourOf(ushort ground, ushort wall, ushort obj)
    {
        if (obj != Tiles.None && Tiles.Of(obj).Light is { } light) return light.Colour;
        if (wall != Tiles.None) return TerrainLooks.Wall(wall).Mid;
        if (ground == Tiles.None) return Palette.Ink;
        return TerrainLooks.Ground(ground).Tones[2];
    }
}
