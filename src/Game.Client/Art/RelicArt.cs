// The swords there is only one of (decision 0238): as the bag shows them (tools/mockups/bagswords.py, written out into RelicDrawings.g.cs), and as they are in the hand, where each is a solid thing that the light finds afresh whichever way it points (SolidSword.cs, SwordModels.g.cs). The captain's is the cutlass of the shore,
// the eighth of them.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class RelicArt
{
    const int Captains = 7;

    /// <summary>How many ways round such a blade is drawn, for each of those a common tool has, and in all.</summary>
    public const int Fine = 3, Ways = Fine * ToolArt.Ways;

    /// <summary>Which of the pictures an item is, or -1 for what is none of these.</summary>
    public static int Of(ushort item) =>
        item == Items.Cutlass ? Captains : item < Items.FirstRelic || item >= Items.FirstRelic + Items.RelicKinds ? -1 : item - Items.FirstRelic is var k && k < Captains ? k : k + 1;

    /// <summary>One as it lies in the bag, or null for what is none.</summary>
    public static PixelCanvas? Held(ushort item) => Of(item) is >= 0 and var k ? RelicDrawings.Held[k].Colour() : null;

    /// <summary>The thing itself.</summary>
    public static SolidSword Solid(ushort item) => SwordModels.Relics[Of(item)];

    /// <summary>How far it reaches from the hand to its end, in art pixels.</summary>
    public static double Reach(ushort item) => Solid(item) is var s ? s.Long - s.Hold : 0;

    /// <summary>One in the hand, pointing one of its ways (0 to the right, then as the clock turns); mirrored, its other side leads. Its own pixel is the one that is held.</summary>
    public static Picture Turned(ushort item, int way, bool mirrored = false) => Seen(Solid(item), way * Math.Tau / Ways, mirrored, Solid(item).Long);

    static Picture Seen(SolidSword sword, double turn, bool mirrored, double length)
    {
        int far = (int)Math.Ceiling(Math.Max(length - sword.Hold, sword.Hold)) + 9;
        var (whole, shines) = (new PixelCanvas(2 * far + 1, 2 * far + 1), new PixelCanvas(2 * far + 1, 2 * far + 1));
        sword.Paint(whole, shines, far, far, turn, mirrored, length);
        return Cut(whole, shines, far);
    }

    // Only as much of a picture as there is anything on, held where it was.
    static Picture Cut(PixelCanvas whole, PixelCanvas shines, int middle)
    {
        (int left, int right, int top, int bottom) = (whole.Width, -1, whole.Height, -1);
        bool alight = false;
        for (int y = 0; y < whole.Height; y++)
            for (int x = 0; x < whole.Width; x++)
            {
                if (whole.GetPacked(x, y) != 0) (left, right, top, bottom) = (Math.Min(left, x), Math.Max(right, x), Math.Min(top, y), Math.Max(bottom, y));
                alight |= shines.GetPacked(x, y) != 0;
            }
        return new Picture(Part(whole), middle - left, middle - top, alight ? Part(shines) : null);

        PixelCanvas Part(PixelCanvas of)
        {
            var part = new PixelCanvas(right - left + 1, bottom - top + 1);
            for (int y = 0; y < part.Height; y++)
                for (int x = 0; x < part.Width; x++)
                    if (of.GetPacked(left + x, top + y) != 0) part.SetPixel(x, y, of.GetPixel(left + x, top + y));
            return part;
        }
    }

    // How long it is seen to be at each of the places of a stroke over the head, toward us or away from us: up, coming over, end on, and down.
    static readonly double[] Lengths = [0.92, 0.66, 0.40, 0.62, 0.96];

    /// <summary>One brought down over the head, at one of five places from lifted to struck (FigureArt.Chops): up the screen, foreshortened as it comes over, and then before them.</summary>
    public static Picture Chopped(ushort item, bool toward, int place)
    {
        SolidSword sword = Solid(item);
        return Seen(sword, toward && place >= 2 ? Math.PI / 2 : -Math.PI / 2, mirrored: true, sword.Guard + (sword.Long - sword.Guard) * Lengths[place]);
    }
}
