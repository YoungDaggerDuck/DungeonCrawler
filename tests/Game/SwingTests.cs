// The swords and their strokes as they are painted (decision 0244; Art/SwordPicture.cs, SwingPainter.cs): whichever way one points it is the same sword, whole and of one piece; an arc reaches as far as its blow is felt and no farther, and nothing of it is in rock; and a stroke in the game is right, left and, for some, their own third, each seen
// from its first frame to its last, whichever way one aims, at no cost in memory. The pictures to look at are in build/shots/swings: every sword turned, and every sword's arc.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Tests.Support;

namespace Tests.Game;

public static class SwingTests
{
    static readonly ushort[] All = [.. Enumerable.Range(0, ItemsThere()).Select(static k => (ushort)k).Where(static k => SwordArt.Of(k) >= 0).OrderBy(static k => SwordArt.Of(k))];

    static int ItemsThere()
    {
        int many = 0;
        foreach (ItemKind _ in Items.All) many++;
        return many + 1;
    }

    static (PixelCanvas Seen, PixelCanvas Glow) Turned(ushort item, double degrees, double bend = 0, bool mirrored = false)
    {
        var (seen, glow) = (new PixelCanvas(181, 181), new PixelCanvas(181, 181));
        SwordArt.At(item, 0).Paint(seen, glow, 90, 90, degrees, bend, 1, mirrored);
        return (seen, glow);
    }

    [Test]
    public static void ASwordIsTheSameWhicheverWayItPoints()
    {
        Check.Equal(18, All.Length, "every sword has a picture for the hand");
        var sheet = new PixelCanvas(12 * 120, All.Length * 120);
        sheet.FillRect(0, 0, sheet.Width, sheet.Height, new Rgba(98, 90, 92));
        for (int j = 0; j < All.Length; j++)
        {
            int drawn = Many(Turned(All[j], -135).Seen);
            for (int i = 0; i < 12; i++)
            {
                (PixelCanvas seen, _) = Turned(All[j], i * 30, mirrored: (i & 1) == 1);
                int many = Many(seen);
                Check.That(Math.Abs(many - drawn) < 0.10 * drawn, $"{Items.Of(All[j]).Name} pointing {i * 30} degrees round is as large as it is drawn ({many} pixels, {drawn})");
                // (Drops leave the point of the one that flows, a pixel each: turned, one may be lost.)
                Check.That(Math.Abs(Reach(seen) - SwordArt.At(All[j], 0).Long) < (SwordArt.Gives(All[j]) ? 5 : 3), $"{Items.Of(All[j]).Name} pointing {i * 30} degrees round is as long as it is drawn ({Reach(seen):0.0}, {SwordArt.At(All[j], 0).Long:0.0})");
                sheet.DrawImage(seen, i * 120 - 30, j * 120 - 30, 181, 181);
            }
        }
        Repo.SaveShot("swings/turned.png", sheet);
    }

    static int Many(PixelCanvas of)
    {
        int many = 0;
        foreach (uint p in of.Pixels) if (p != 0) many++;
        return many;
    }

    static double Reach(PixelCanvas of)
    {
        double far = 0;
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPacked(x, y) != 0) far = Math.Max(far, Math.Sqrt((x - 90) * (x - 90) + (y - 90) * (y - 90)));
        return far;
    }

    [Test]
    public static void AnArcReachesAsFarAsItsBlow()
    {
        var painter = new SwingPainter();
        const int Cell = 2 * SwingPainter.Far + 1;
        var sheet = new PixelCanvas(6 * Cell, 6 * Cell);
        sheet.FillRect(0, 0, sheet.Width, sheet.Height, new Rgba(98, 90, 92));
        for (int k = 0; k < All.Length; k++)
        {
            SwingLook look = SwingLook.For(All[k])!;
            double reach = Blows.Named(Items.Of(All[k]).Blow)!.Sweeps * 16, aim = 20 + 45 * k;
            for (int part = 0; part < 2; part++)
            {
                painter.Begin(1000, 1000);
                if (part == 0) painter.Arc(look, 0, 1, aim, 1, -82, 88, reach, true, 0);
                else painter.Arc(look, 0, 1, aim, 1, -30, 94, reach, false, 0.4);
                if (part == 0 && look.Edge == SwingEdge.Stones) painter.Stones(look, 0, 1, aim, 1, 88, 1, 17, reach);
                double far = 0;
                foreach (PixelCanvas half in (PixelCanvas[])[painter.Beyond, painter.Before])
                    for (int y = 0; y < Cell; y++)
                        for (int x = 0; x < Cell; x++)
                            if (half.GetPacked(x, y) != 0) far = Math.Max(far, Math.Sqrt((x - SwingPainter.Far) * (x - SwingPainter.Far) + (y - SwingPainter.Far - 1) * (y - SwingPainter.Far - 1)));
                Check.That(Math.Abs(far - reach) < 3.6, $"the arc of {Items.Of(All[k]).Name} reaches as far as its blow is felt ({far:0.0} of {reach:0.0} art pixels)");
                int cx = (k % 3 * 2 + part) * Cell, cy = k / 3 * Cell;
                sheet.DrawImage(painter.Ground, cx, cy, Cell, Cell);
                sheet.DrawImage(painter.Beyond, cx, cy, Cell, Cell);
                sheet.DrawImage(painter.Before, cx, cy, Cell, Cell);
            }
        }
        Repo.SaveShot("swings/arcs.png", sheet);
    }

    [Test]
    public static void NothingOfAnArcIsInRock()
    {
        var painter = new SwingPainter();
        painter.Begin(1000, 1000);
        // Rock from two tiles east of them on, and from two tiles north.
        (int left, int top, int many) = painter.Tiles;
        int from = 1000 / 16 + 2, until = 1000 / 16 - 2;
        for (int y = top; y < top + many; y++)
            for (int x = left; x < left + many; x++)
                if (x >= from || y <= until) painter.Rock(x, y);
        painter.Arc(SwingLook.For(Items.Starfall)!, 0, 1, 0, 1, -140, 200, 48, true, 0);
        painter.Sword(SwordArt.At(Items.Starfall, 0), 8, 0, 0, 0, 1, false);
        int first = from * 16 - (1000 - SwingPainter.Far), seen = 0;
        foreach (PixelCanvas part in (PixelCanvas[])[painter.Beyond, painter.Before, painter.Blade, painter.Ground])
            for (int y = 0; y < part.Height; y++)
                for (int x = 0; x < part.Width; x++)
                    if (part.GetPacked(x, y) != 0)
                    {
                        seen++;
                        // (The middle of the pictures is over the feet: what is seen there is over the ground so much farther down; what lies on the ground is told as it lies.)
                        int ground = 1000 - SwingPainter.Far + y - (part == painter.Ground ? SwingPainter.High : 0);
                        Check.That(x < first && ground >= (until + 1) * 16, $"nothing of a stroke is seen where there is rock ({x}, {y})");
                    }
        Check.That(seen > 300, "what is not in the rock is seen");
    }
}
