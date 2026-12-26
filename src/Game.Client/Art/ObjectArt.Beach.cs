// The old whale of the hidden beach, and the shore's rocks (decision 0130, tools/mockups/fossil.py; BeachDrawings.g.cs holds the pictures, written by tools/mockups/export_beach.py). It lies on its back, so its ribs stand up out of the sand in two
// rows, each a thing of its own with a foot of its own: whoever walks through is behind the near row and before the far one. Its skull is cut in three, that stand side by side; the bones of its back lie flat, a tile each. Every piece has its
// share of the shade the whole throws, so none falls twice. ObjectArt.cs is the hub.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfBeach(ushort kind) => kind is >= Tiles.WhaleSkull and <= Tiles.ShoreRock;

    // How many of each there are, counted once: the lists of drawings are made as they are read, and this is asked for each thing near the view in every frame.
    static readonly int skulls = BeachDrawings.Skull.Length, ribs = BeachDrawings.Ribs.Length, bones = BeachDrawings.Bones.Length, shoreRocks = BeachDrawings.Rocks.Length;

    static int BeachDesigns(ushort kind) => kind switch
    {
        Tiles.WhaleSkull => skulls,
        Tiles.WhaleRib => ribs,
        Tiles.WhaleBone => bones,
        Tiles.ShoreRock => shoreRocks,
        _ => 1,
    };

    static Picture BeachPicture(ushort kind, int design)
    {
        if (Tiles.Of(kind).Unseen) return new Picture(new PixelCanvas(1, 1), 0, 1);
        if (kind == Tiles.WhaleBone) return Of(BeachDrawings.Bones[design]);
        if (kind == Tiles.ShoreRock)
        {
            Picture rock = Of(BeachDrawings.Rocks[design]);
            return rock with { Cast = Cast(rock.Colour, 0, SandShade) };
        }
        (Drawing drawn, Drawing under) = kind == Tiles.WhaleSkull ? BeachDrawings.Skull[design] : BeachDrawings.Ribs[design];
        var shade = new PixelCanvas(under.Width, under.Height);
        Rgba tone = SandShade.WithAlpha(CastLight);
        for (int y = 0; y < under.Height; y++)
            for (int x = 0; x < under.Width; x++)
                if (under.Rows[y][x] != '.') shade.SetPixel(x, y, tone);
        Picture piece = Of(drawn) with { Cast = shade };
        // The three pieces of the skull take their light from one place, the middle one's.
        return kind == Tiles.WhaleSkull ? piece with { LitAcross = 0.5 + 3 * (1 - design) } : piece;

        static Picture Of(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY);
    }
}
