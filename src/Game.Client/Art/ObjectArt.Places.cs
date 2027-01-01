// What stands in the livelier places (decision 0129; the owner, 23 December 2026: "AS LIVELY, INTERESTING, and less bare!"): the tent, the fire and the chest of somebody who camped at an oasis. PlaceDrawings.g.cs holds the pictures, written by
// tools/mockups/export_places.py. ObjectArt.cs is the hub.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfCamp(ushort kind) => kind is >= Tiles.Tent and <= Tiles.Campfire;

    // The travellers' cloths, each pitched each of the three ways (Content's Tents.cs): by the place it stands at.
    const int TravellersTents = Tents.OfTravellers * Tents.Shapes;

    static Picture CampPicture(ushort kind, int design, int frame)
    {
        if (Tiles.Of(kind).Unseen) return new Picture(new PixelCanvas(1, 1), 0, 1);
        Drawing drawing = kind switch
        {
            Tiles.Tent => PropDrawings.Tents[Tents.Of(Tents.Cloths.Length - Tents.OfTravellers, 0) + design % TravellersTents],
            _ => PlaceDrawings.Campfire[frame % PlaceDrawings.Campfire.Length],
        };
        PixelCanvas colour = drawing.Colour();
        return new Picture(colour, drawing.OriginX, drawing.OriginY, drawing.Shining()) { Cast = kind == Tiles.Campfire ? null : Cast(colour, 0, SandShade) };
    }

    // The shade of a palm on its sand (decision 0128): its fronds, seven of them, to the lower right of its foot, their edge ragged as leaves are. Its corner is the picture's.
    static PixelCanvas FrondShade(int footX, int footY, int design)
    {
        const double r = 27, flat = 0.55;
        double cx = footX + 9, cy = footY + 2;
        var shade = new PixelCanvas(footX + 9 + 30, footY + 2 + 17);
        Rgba tone = ArtLibrary.ShadeGreen.WithAlpha(CastLight); // (on sand it is warm: ArtLibrary.OnSand)
        for (int y = Math.Max(0, (int)(cy - r * flat)); y < shade.Height; y++)
            for (int x = 0; x < shade.Width; x++)
            {
                double u = (x - cx) / r, v = (y - cy) / (r * flat), a = Math.Atan2(v, u);
                double edge = 0.98 - 0.46 * Math.Pow(0.5 + 0.5 * Math.Cos(a * 7 + design * 1.7), 1.6) + 0.20 * (Engine.Hash.Hash2(x >> 1, y >> 1, 0xF20 + design) - 0.5);
                if (u * u + v * v < edge * edge) shade.SetPixel(x, y, tone);
            }
        return shade;
    }
}
