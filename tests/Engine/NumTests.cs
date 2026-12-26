// The number helpers, the nearest tile, and the transform both painters share.

using Engine;
using Engine.Graphics;
using Engine.Testing;

namespace Tests.Engine;

public static class NumTests
{
    [Test]
    public static void FloorDivRoundsDownOnBothSidesOfZero()
    {
        Check.Equal(0, Num.FloorDiv(15, 16), "15 is in chunk 0.");
        Check.Equal(1, Num.FloorDiv(16, 16), "16 is in chunk 1.");
        Check.Equal(-1, Num.FloorDiv(-1, 16), "-1 is in chunk -1, not chunk 0.");
        Check.Equal(-1, Num.FloorDiv(-16, 16), "-16 is in chunk -1.");
        Check.Equal(-2, Num.FloorDiv(-17, 16), "-17 is in chunk -2.");
        Check.Equal(15, Num.FloorMod(-1, 16), "-1 is the last tile of its chunk.");
        Check.Equal(0, Num.FloorMod(-16, 16), "-16 is the first tile of its chunk.");
    }

    [Test]
    public static void ApproachNeverPassesItsTarget()
    {
        Check.Equal(3.0, Num.Approach(1, 10, 2), "It steps towards a larger target.");
        Check.Equal(10.0, Num.Approach(9, 10, 2), "It stops at a larger target.");
        Check.Equal(-1.0, Num.Approach(1, -10, 2), "It steps towards a smaller target.");
        Check.Equal(0.5, Num.Smoothstep(0, 1, 0.5), "Smoothstep is half way at the middle.");
        Check.Equal(0.0, Num.Smoothstep(2, 4, 1), "Smoothstep is 0 below its first edge.");
        Check.Equal(1.0, Num.Smoothstep(2, 4, 9), "Smoothstep is 1 above its second edge.");
        Check.Equal(3, Num.RoundToInt(2.5), "Halves round up.");
        Check.Equal(-2, Num.RoundToInt(-2.5), "Halves round up below zero too.");
    }

    [Test]
    public static void ATransformAndItsInverseUndoEachOther()
    {
        Affine m = Affine.Identity.Translate(7, -3).Scale(2, 4).Rotate(0.5).Translate(1, 1);
        Affine back = m.Inverse();
        double x = m.ApplyX(3, 5), y = m.ApplyY(3, 5);
        Check.Near(3, back.ApplyX(x, y), 1e-9, "The inverse brings x back.");
        Check.Near(5, back.ApplyY(x, y), 1e-9, "The inverse brings y back.");
        Check.That(Affine.Identity.Scale(-3, 2).Translate(4, 4).IsAxisAligned, "Scaling and moving keep the sides level.");
        Check.That(!m.IsAxisAligned, "A turn does not.");
        Check.Near(2, Affine.Identity.Scale(2, 2).Rotate(1).ScaleFactor, 1e-12, "A uniform scale's factor survives a turn.");
    }

    [Test]
    public static void ARectangleKnowsWhatItHolds()
    {
        var r = new Rect(2, 3, 4, 5);
        Check.That(r.Contains(2, 3) && r.Contains(5.9, 7.9), "It holds its top-left corner and everything short of its far edges.");
        Check.That(!r.Contains(6, 4) && !r.Contains(3, 8), "It does not hold its far edges.");
        Check.That(r.Intersects(new Rect(5, 7, 4, 4)) && !r.Intersects(new Rect(6, 3, 2, 2)), "It meets what overlaps it and not what only touches.");
        Check.Equal(new Rect(1, 2, 6, 7), r.Inflate(1), "Inflating grows it on every side.");
    }

    [Test]
    public static void TheNearestTileIsTrulyTheNearestAndTiesGoNorthThenWest()
    {
        // A corner of the third square out (3, 3) is further than the middle of a side of the fourth (4, 0).
        var accepted = new HashSet<(int, int)> { (13, 13), (14, 10) };
        Check.Equal<(int, int)?>((14, 10), Nearest.Tile(10, 10, 8, (x, y) => accepted.Contains((x, y))), "The nearest is found past the first square that holds one.");
        // Of four as near, the one further north, then further west.
        var ring = new HashSet<(int, int)> { (12, 10), (8, 10), (10, 12), (10, 8) };
        Check.Equal<(int, int)?>((10, 8), Nearest.Tile(10, 10, 8, (x, y) => ring.Contains((x, y))), "Ties go to the lower row.");
        ring.Remove((10, 8));
        Check.Equal<(int, int)?>((8, 10), Nearest.Tile(10, 10, 8, (x, y) => ring.Contains((x, y))), "Then to the column further west.");
        Check.Equal<(int, int)?>(null, Nearest.Tile(10, 10, 2, (x, y) => accepted.Contains((x, y))), "Nothing past how far it looks.");
        // It asks no square past the one that settles it.
        int furthest = 0;
        Nearest.Tile(0, 0, 50, (x, y) => { furthest = Math.Max(furthest, Math.Max(Math.Abs(x), Math.Abs(y))); return x == 5 && y == 0; });
        Check.Equal(5, furthest, "Found at 5 straight across, it looks no further than the fifth square.");
    }
}
