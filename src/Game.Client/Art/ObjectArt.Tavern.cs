// What stands in Amberhollow and in its tavern (decision 0140, tools/mockups/tavern.py): the furniture of thirteen rooms, what is out of doors, the owner's trees in amber, gold and russet, lamps on posts. Each was built of cubes in the mock-up and is
// seen from above, its top and then its front; TavernDrawings.g.cs holds the pictures, written by tools/mockups/export_tavern.py, and a tile's state says which it is. Most stand a few pixels off their tile's middle, as they stood there: a
// picture's foot is told from the tile it is drawn from. What moves there, or changes, is drawn by Rendering/Scene.Tavern.cs. ObjectArt.cs is the hub.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    static readonly GroveThing[] tavernThings = TavernDrawings.Things;
    static readonly Drawing[] amberTrees = TavernDrawings.Trees, tavernBushes = TavernDrawings.Bushes;

    static bool OfTavern(ushort kind) => Tiles.IsTavernObject(kind) || kind is Tiles.AmberTree;

    static int TavernDesigns(ushort kind) => kind switch
    {
        Tiles.TavernThing or Tiles.TavernBit or Tiles.TavernCandle or Tiles.TavernBright or Tiles.TavernCold => tavernThings.Length,
        Tiles.AmberTree => amberTrees.Length,
        Tiles.TavernBush => tavernBushes.Length,
        _ => 1,
    };

    static Picture TavernPicture(ushort kind, int design)
    {
        if (Tiles.Of(kind).Unseen) return new Picture(new PixelCanvas(1, 1), 0, 1);
        return kind switch
        {
            Tiles.TavernThing or Tiles.TavernBit or Tiles.TavernCandle or Tiles.TavernBright or Tiles.TavernCold => Of(tavernThings[design]),
            Tiles.TavernBush => Standing(tavernBushes[design], GroveFoot),
            Tiles.AmberTree => AmberTree(design),
            Tiles.TavernLamp => Standing(TavernDrawings.Lamps[0], TavernLampFoot),
            Tiles.TavernLampLit => Standing(TavernDrawings.Lamps[1], TavernLampFoot),
            _ => throw new ArgumentException($"There is no picture for '{Tiles.Of(kind).Name}'."),
        };

        static Picture Of(GroveThing thing)
        {
            PixelCanvas colour = thing.Drawing.Colour();
            return new Picture(colour, thing.Drawing.OriginX, thing.Drawing.OriginY, thing.Drawing.Shining()) { Back = thing.Back, Cast = thing.Casts ? Cast(colour) : null };
        }

        static Picture Standing(Drawing drawing, int foot)
        {
            PixelCanvas colour = drawing.Colour();
            return new Picture(colour, drawing.OriginX, drawing.OriginY + foot, drawing.Shining()) { Back = foot, Cast = Cast(colour) };
        }
    }

    /// <summary>One of the owner's trees as it is in autumn. It stands and stops feet; its leaves come down all the while (Sheds).</summary>
    static Picture AmberTree(int design)
    {
        Drawing drawing = amberTrees[design];
        PixelCanvas colour = drawing.Colour();
        var tree = new Picture(colour, drawing.OriginX, drawing.OriginY + AmberFoot) { Back = AmberFoot, Dappled = false };
        return tree with { Cast = CrownShade(tree, 21, 9, design) };
    }

    /// <summary>How far north of its tile's south edge an amber tree has its foot, and a lamp on a post, in pixels.</summary>
    public const int AmberFoot = 3, TavernLampFoot = 5;
}
