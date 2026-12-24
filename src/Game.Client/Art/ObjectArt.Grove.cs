// What stands in the Blushgrove (decision 0137, tools/mockups/blushgrove.py): the furniture of the old man's house, what is out of doors, the great stones at the waters, bushes on a real shape, stone lanterns dark and alight, rows of tea. Each was built
// of cubes in the mock-up and is seen from above, its top and then its front; GroveDrawings.g.cs holds the pictures, written by tools/mockups/export_grove.py, and a tile's state says which it is. Most stand a few pixels off their tile's middle, as
// they stood there: a picture's foot is told from the tile it is drawn from. What moves there, or changes as one uses it, is drawn by Rendering/Scene.Grove.cs. ObjectArt.cs is the hub.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

/// <summary>A thing of the Blushgrove: its picture, how far north of its tile's south edge its base line is, and whether it throws a shadow (within the house the floor has the shade of all that stands there in it).</summary>
public sealed record GroveThing(Drawing Drawing, int Back, bool Casts);

public static partial class ObjectArt
{
    static readonly int groveThings = GroveDrawings.Things.Length, groveBoulders = GroveDrawings.Boulders.Length, groveBushes = GroveDrawings.Bushes.Length, groveLanterns = GroveDrawings.Lanterns.Length / 2, groveTea = GroveDrawings.Tea.Length;

    static bool OfGrove(ushort kind) => Tiles.IsGroveObject(kind);

    static int GroveDesigns(ushort kind) => kind switch
    {
        Tiles.GroveThing or Tiles.GroveBit => groveThings,
        Tiles.GroveBoulder => groveBoulders,
        Tiles.GroveBush => groveBushes,
        Tiles.GroveLantern or Tiles.GroveLanternLit => groveLanterns,
        Tiles.GroveTea or Tiles.GroveTeaPicked => groveTea,
        _ => 1,
    };

    static Picture GrovePicture(ushort kind, int design)
    {
        if (Tiles.Of(kind).Unseen) return new Picture(new PixelCanvas(1, 1), 0, 1);
        return kind switch
        {
            Tiles.GroveThing or Tiles.GroveBit => Of(GroveDrawings.Things[design]),
            Tiles.GroveBoulder => Of(GroveDrawings.Boulders[design]),
            Tiles.GroveBush => Standing(GroveDrawings.Bushes[design], GroveFoot),
            Tiles.GroveLantern => Standing(GroveDrawings.Lanterns[design], GroveFoot),
            Tiles.GroveLanternLit => Standing(GroveDrawings.Lanterns[groveLanterns + design], GroveFoot),
            Tiles.GroveTea => Standing(GroveDrawings.Tea[design], 2),
            Tiles.GroveTeaPicked => Standing(GroveDrawings.Tea[(design + (design < 24 ? 6 : 5)) % groveTea], 2), // each row whole, then without its young leaves: two of six tiles, then two of five
            Tiles.GrovePole or Tiles.GrovePoleLit => Standing(GroveDrawings.Pole, GroveFoot),
            Tiles.GroveAltar or Tiles.GroveAltarLit => Standing(GroveDrawings.Altar, 0),
            Tiles.GroveBedLamp => Standing(GroveDrawings.BedLamp, 2) with { Cast = null },
            Tiles.GroveCrock => Standing(GroveDrawings.Crock, 6),
            _ => throw new ArgumentException($"There is no picture for '{Tiles.Of(kind).Name}'."),
        };

        static Picture Of(GroveThing thing)
        {
            PixelCanvas colour = thing.Drawing.Colour();
            return new Picture(colour, thing.Drawing.OriginX, thing.Drawing.OriginY, thing.Drawing.Shining()) { Back = thing.Back, Cast = thing.Casts ? Cast(colour) : null };
        }

        // A thing told from its own foot, which stands so many pixels north of its tile's south edge.
        static Picture Standing(Drawing drawing, int foot)
        {
            PixelCanvas colour = drawing.Colour();
            return new Picture(colour, drawing.OriginX, drawing.OriginY + foot, drawing.Shining()) { Back = foot, Cast = Cast(colour) };
        }
    }

    /// <summary>How far north of its tile's south edge a lantern, a pole or a bush of the grove has its foot, in pixels.</summary>
    public const int GroveFoot = 5;
}
