// The five things that shoot which there is only one of, as they are in the hand and in the bag (decision 0247; ShooterDrawings.g.cs holds what they are made of, SwordPicture.cs paints that whichever way it points, in the explorer's own light). They are seen only while they are used, a
// little smaller than the trial of them was (the owner, 30 December 2026: "Nice weapons! Only in hand when using like sword! Maybe a tad smaller!"). The two bows have strings of their own, which are drawn here with what lies on them, since the hand that draws them is where it is for
// every bow (ToolArt.StringHand). What flies from them is ShooterPictures.cs.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class ShooterArt
{
    /// <summary>How large each is beside what it was drawn as: the crossbow and the bows, along the way they point and across it (they are seen from above and a little from before, so that they are broader than they are long), and the plate.</summary>
    public const double Along = 0.62, CrossbowAcross = 0.80, MothAcross = 0.80, LegsAcross = 0.76, ShellSize = 0.56;

    /// <summary>The side of a picture of one in the hand; the hand is its middle pixel.</summary>
    public const int Side = 47;

    // How long what lies on a string is, in pixels.
    const double ArrowLong = 19;

    static readonly Lazy<SwordPicture> loaded = new(static () => new SwordPicture(ShooterDrawings.Crossbow)), empty = new(static () => new SwordPicture(ShooterDrawings.CrossbowEmpty)), moth = new(static () => new SwordPicture(ShooterDrawings.Moth)),
        shell = new(static () => new SwordPicture(ShooterDrawings.Shell)), legs = new(static () => new SwordPicture(ShooterDrawings.Legs));

    /// <summary>Whether it is one of the two that are bows.</summary>
    public static bool IsBow(ushort item) => item == Items.Moonbow || item == Items.WeaversBow;

    /// <summary>One of the five as it lies in the bag, or null for what is none.</summary>
    public static PixelCanvas? InTheBag(ushort item) => Items.IsShooter(item) ? ShooterDrawings.Held[item - Items.FirstShooter].Colour() : null;

    /// <summary>The captain's crossbow pointing one of sixteen ways, with a bolt on it or with none.</summary>
    public static PixelCanvas Crossbow(int way, bool hasBolt)
    {
        var (whole, shines) = (new PixelCanvas(Side, Side), new PixelCanvas(Side, Side));
        (hasBolt ? loaded : empty).Value.Paint(whole, shines, Side / 2, Side / 2, way * 360.0 / ToolArt.Ways, size: Along, broad: CrossbowAcross);
        return whole;
    }

    /// <summary>The plate off the old shell, flat in the air, so many degrees round: seen from above, as the floor is.</summary>
    public static PixelCanvas Shell(double degrees)
    {
        var (whole, shines) = (new PixelCanvas(Side, Side), new PixelCanvas(Side, Side));
        shell.Value.Paint(whole, shines, Side / 2, Side / 2, degrees, size: ShellSize, broad: ShellSize);
        // Four fifths as deep as it is broad (docs/art/view.md).
        const int side = 19;
        var flat = new PixelCanvas(side, side);
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++) flat.SetPixel(x, y, whole.GetPixel(Side / 2 + x - side / 2, Side / 2 + (int)Math.Round((y - side / 2) / 0.8)));
        return flat;
    }

    /// <summary>One of the two bows pointing a way, its string as it is just then and what lies on it; what of it shines beside it. The hand that holds it is in the middle.</summary>
    public static Picture Bow(ushort item, int way, BowString is_)
    {
        bool light = item == Items.Moonbow;
        (SwordPicture bow, double hold, double tipX, double tipHalf, double across) = light ? (moth.Value, 4.0, 0.8, 17.2, MothAcross) : (legs.Value, 4.6, -6.4, 18.8, LegsAcross);
        (Rgba line, Rgba shaft, Rgba head) = light ? (Rgba.Hex("#a4d4ff"), Rgba.Hex("#f2fbff"), Rgba.Hex("#ffffff")) : (Rgba.Hex("#dcdae8"), Rgba.Hex("#a884c4"), Rgba.Hex("#ffffff"));
        const int middle = Side / 2;
        var (whole, shines) = (new PixelCanvas(Side, Side), new PixelCanvas(Side, Side));
        (double sin, double cos) = Math.SinCos(way * Math.Tau / ToolArt.Ways);
        bool on = is_ is BowString.Drawn or BowString.Nocked;
        // Behind the hand by as much as the other hand is; let go it flies a little past where it rests.
        double back = is_ == BowString.Drawn ? -ToolArt.StringDrawn : is_ == BowString.Nocked ? -ToolArt.StringRests : (tipX - hold) * Along + (is_ == BowString.Loosed ? 1.5 : 0), end = (tipX - hold) * Along, half = tipHalf * across;
        Line(end, -half, back, 0, line, light);
        Line(back, 0, end, half, line, light);
        bow.Paint(whole, shines, (int)Math.Round(middle - hold * Along * cos), (int)Math.Round(middle - hold * Along * sin), way * 360.0 / ToolArt.Ways, size: Along, broad: across);
        if (on)
        {
            double tip = back + ArrowLong;
            Line(back, 0, tip, 0, shaft, light);
            for (int side = -1; side <= 1; side++) Line(tip - 3, side * 1.6, tip + 1.5, 0, head, light);
            // (A little ball of silk behind the head.)
            if (!light)
                foreach (int side in (ReadOnlySpan<int>)[-1, 0, 1]) Line(tip - 5, side, tip - 4, side, line, false);
        }
        return new Picture(whole, middle, middle, light ? shines : null);

        // A line one pixel broad, from a place along and across the bow to another.
        void Line(double fromX, double fromY, double toX, double toY, Rgba tone, bool shining)
        {
            (double ax, double ay, double bx, double by) = (middle + fromX * cos - fromY * sin, middle + fromX * sin + fromY * cos, middle + toX * cos - toY * sin, middle + toX * sin + toY * cos);
            int steps = (int)Math.Ceiling(Math.Max(Math.Abs(bx - ax), Math.Abs(by - ay))) * 2 + 1;
            for (int k = 0; k <= steps; k++)
            {
                (int x, int y) = ((int)Math.Round(ax + (bx - ax) * k / steps), (int)Math.Round(ay + (by - ay) * k / steps));
                whole.SetPixel(x, y, tone);
                if (shining) shines.SetPixel(x, y, tone);
            }
        }
    }
}
