// A rift in the ground (milestone 31; the hub is TerrainPainter.cs): a tile of it is painted as any low ground is, with what lies higher hanging over its edge; and then whatever of it is the rift's own is taken out of the picture again, for what is seen there is painted each frame (WorldRenderer.Rift.cs). The shade under its edge stays, and one sees through it.

using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>Leaves the rifts open in a picture of the ground whose first tile is at a place, for the tiles from one corner to another, both of them too.</summary>
    public static void OpenRifts(World world, PixelCanvas picture, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1)
    {
        GroundLook? look = null;
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
            {
                if (world.GetTile(TileLayer.Ground, tx, ty) != Tiles.Rift || world.GetTile(TileLayer.Floor, tx, ty) != Tiles.None) continue;
                look ??= TerrainLooks.Ground(Tiles.Rift);
                for (int y = (ty - originTy) * TS; y < (ty - originTy + 1) * TS; y++)
                    for (int x = (tx - originTx) * TS; x < (tx - originTx + 1) * TS; x++)
                    {
                        // (Its own is the one grey blue there is, as it is or in some shade or other.)
                        Rgba c = picture.GetPixel(x, y), own = look.Tones[1];
                        double r = c.R / (double)own.R, g = c.G / (double)own.G, b = c.B / (double)own.B, least = Math.Min(r, Math.Min(g, b)), most = Math.Max(r, Math.Max(g, b));
                        if (most - least > 0.30 || most > 1.25 || b < least + 0.001 && most - least > 0.10) continue;
                        picture.SetPixel(x, y, most > 0.90 ? Rgba.Clear : new Rgba(28, 36, 54, (byte)(225 * (1 - most))));
                    }
            }
    }
}
