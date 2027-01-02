// The pictures of the slime that ate a chest (decision 0218; tools/mockups/gulp.py draws them, PropDrawings.g.cs has them): its body with nothing in it, in all its shapes; the light on its skin and the bubbles in it, for each of those; what hangs in it, seen through it, and the same once it is out; its faces; and what is left of it on the floor.

using Engine.Graphics;

namespace Game.Art;

public sealed class GulpPictures
{
    static Picture Of(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY);

    /// <summary>Its shapes: so many of a breath, and then low as it lands or has just spat, lower still, swollen, and swollen as far as it goes.</summary>
    public const int Breath = 6, Low = 6, Lower = 7, Swollen = 8, Bursting = 9;

    /// <summary>Its faces: asleep, awake, about to spit, struck.</summary>
    public const int Asleep = 0, Awake = 1, Shut = 2, Struck = 3;

    public readonly Picture[] Bodies = [.. PropDrawings.GulpBodies.Select(Of)], Shines = [.. PropDrawings.GulpShines.Select(Of)], BodiesLess = [.. PropDrawings.GulpBodiesLess.Select(Of)], ShinesLess = [.. PropDrawings.GulpShinesLess.Select(Of)], Things = [.. PropDrawings.GulpThings.Select(Of)], Spat = [.. PropDrawings.GulpSpat.Select(Of)], Faces = [.. PropDrawings.GulpFaces.Select(Of)],
        Puddles = [.. PropDrawings.GulpPuddles.Select(Of)];

    /// <summary>How many shapes of puddle there are; each is there whole, drying and all but dry, one after the other.</summary>
    public const int PuddleShapes = 3;

    /// <summary>How broad and how high a shape is, against how it is as it rests.</summary>
    public static (double Wide, double Tall) Of(int shape) => shape < Breath ? (1 + 0.030 * Math.Sin(Math.Tau * shape / Breath), 1 - 0.045 * Math.Sin(Math.Tau * shape / Breath)) : shape switch { Low => (1.10, 0.80), Lower => (1.17, 0.66), Swollen => (0.95, 1.12), _ => (0.91, 1.24) };

    /// <summary>Where each thing hangs in it, across from its middle and up from its foot: which of Things, and which of what it spits it is (Gulps.Supper); -1 for the chest, which it keeps.</summary>
    public static readonly (int Thing, int Supper, double X, double Up)[] Hangs =
    [
        (5, 0, -2, 24), (5, 0, 4, 22), (5, 0, -15, 23), (5, 0, 18, 23), (5, 0, -20, 42), (5, 0, 1, 48), (5, 0, 12, 50),
        (4, 1, -12, 51), (3, 2, -25, 28), (0, -1, -9, 38), (1, 4, 15, 36), (2, 3, 23, 31),
    ];

    /// <summary>What of Spat it is that it spits as each part of its supper: a coin, bones, the boot, the skull, the sword; and a gob of itself.</summary>
    public static readonly int[] Outside = [4, 3, 2, 1, 0, 5];
}
