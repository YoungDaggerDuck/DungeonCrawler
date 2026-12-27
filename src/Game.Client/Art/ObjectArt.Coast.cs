// What stands in the island's shallows that is no wall (decision 0163; ObjectArt.cs is the hub): rocks. Each is one of the shore's own rocks (BeachDrawings.Rocks, the owner's boulders with no grass at their foot),
// set a little off its tile's middle, some with a handful of pebbles beside them, so that a group of them is no row of like stones; wet along its foot, as what stands in water is; and its shade on the water is
// the sea's own dark, not the sand's brown. Where its foot is, the sea asks (SeaRockFootAt), and breaks round it.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    // A setting of a rock in its tile: how far off the middle of the tile's south edge its foot is, across and down; and where a handful of pebbles lies beside it, if one does, from the same place.
    static readonly (int RockX, int RockY, bool Pebbles, int PebblesX, int PebblesY)[] SeaRockSettings = [(-2, -1, false, 0, 0), (2, -2, true, -6, 0), (-2, -3, true, 6, -1), (1, 0, false, 0, 0), (0, -2, true, 5, 1)];

    /// <summary>How many designs a rock in the sea has: each of the shore's rocks in each setting.</summary>
    public static int SeaRockDesigns => BeachDrawings.Rocks.Length * SeaRockSettings.Length;

    /// <summary>The shade of what stands in the sea, on the water: the sea's own dark.</summary>
    public static readonly Rgba SeaShade = Rgba.Hex("#12344e");

    // The box a rock in the sea is painted in, and the middle of its tile's south edge in it.
    const int SeaRockWide = 40, SeaRockHigh = 30, SeaRockOriginX = 20, SeaRockOriginY = 25;

    /// <summary>A rock that stands in the sea, one of SeaRockDesigns.</summary>
    public static Picture SeaRock(int design)
    {
        (int rockX, int rockY, bool pebbles, int pebblesX, int pebblesY) = SeaRockSettings[design % SeaRockSettings.Length];
        Drawing drawn = BeachDrawings.Rocks[design / SeaRockSettings.Length % BeachDrawings.Rocks.Length];
        var colour = new PixelCanvas(SeaRockWide, SeaRockHigh);
        void Lay(PixelCanvas of, int originX, int originY, int offX, int offY)
        {
            int left = SeaRockOriginX + offX - originX, top = SeaRockOriginY + offY - originY;
            for (int x = 0; x < of.Width; x++)
            {
                // Wet along its foot: the lowest two pixels of each column darker, the one above them a little.
                int foot = -1;
                for (int y = of.Height - 1; y >= 0 && foot < 0; y--)
                    if (of.GetPixel(x, y).A != 0) foot = y;
                for (int y = 0; y <= foot; y++)
                {
                    Rgba c = of.GetPixel(x, y);
                    if (c.A == 0 || left + x < 0 || top + y < 0 || left + x >= SeaRockWide || top + y >= SeaRockHigh) continue;
                    int up = foot - y;
                    colour.SetPixel(left + x, top + y, up < 2 ? c.Scaled(158, 168, 189) : up == 2 ? c.Scaled(204, 212, 224) : c);
                }
            }
        }
        // (What lies further up the screen is laid first, so the nearer is over it.)
        Picture small = ShorePebbles(design);
        if (pebbles && pebblesY < rockY) Lay(small.Colour, small.OriginX, small.OriginY, pebblesX, pebblesY);
        Lay(drawn.Colour(), drawn.OriginX, drawn.OriginY, rockX, rockY);
        if (pebbles && pebblesY >= rockY) Lay(small.Colour, small.OriginX, small.OriginY, pebblesX, pebblesY);
        return new Picture(colour, SeaRockOriginX, SeaRockOriginY) { Cast = Cast(colour, 0, SeaShade) };
    }

    /// <summary>Where the foot of the rock that stands in the sea at a tile is, off the middle of its tile's south edge, in pixels: the sea breaks round it there.</summary>
    public static (int X, int Y) SeaRockFootAt(int x, int y)
    {
        (int rockX, int rockY, _, _, _) = SeaRockSettings[PictureAt(Tiles.SeaRock, x, y, 0) % SeaRockSettings.Length];
        return (rockX, rockY);
    }
}
