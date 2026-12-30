// The swords there is only one of as solid things (decision 0238; Art/SolidSword.cs): whichever way one points it is the same sword, whole and of one piece; and as it turns, the light leaves one side of its blade for the other.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Tests.Support;

namespace Tests.Game;

public static class SolidSwordTests
{
    static readonly ushort[] All = [.. Enumerable.Range(0, ItemsThere()).Select(static k => (ushort)k).Where(static k => RelicArt.Of(k) >= 0)];

    static int ItemsThere() => Items.FirstRelic + Items.RelicKinds;

    [Test]
    public static void EachIsTheSameSwordWhicheverWayItPoints()
    {
        foreach (ushort item in All)
        {
            (int least, int most) = (int.MaxValue, 0);
            foreach (bool mirrored in (ReadOnlySpan<bool>)[false, true])
                for (int way = 0; way < RelicArt.Ways; way++)
                {
                    PixelCanvas seen = RelicArt.Turned(item, way, mirrored).Colour;
                    int there = 0, alone = 0;
                    for (int y = 0; y < seen.Height; y++)
                        for (int x = 0; x < seen.Width; x++)
                        {
                            if (seen.GetPacked(x, y) == 0) continue;
                            there++;
                            if (seen.GetPacked(x - 1, y) == 0 && seen.GetPacked(x + 1, y) == 0 && seen.GetPacked(x, y - 1) == 0 && seen.GetPacked(x, y + 1) == 0) alone++;
                        }
                    (least, most) = (Math.Min(least, there), Math.Max(most, there));
                    Check.That(alone == 0, $"no pixel of {Items.Of(item).Name} lies alone, pointing way {way}, but {alone} do");
                }
            Check.That(most <= least * 1.16, $"{Items.Of(item).Name} is as large whichever way it points: from {least} pixels to {most}");
        }
    }

    [Test]
    public static void TheLightLeavesOneSideForTheOtherAsItTurns()
    {
        // The iron of the watchers' lamp, held upright and then upside down: what was to our left is to our right.
        ushort lamp = All.First(static k => RelicArt.Of(k) == 3);
        double up = LeftOverRight(RelicArt.Turned(lamp, 3 * RelicArt.Ways / 4).Colour), down = LeftOverRight(RelicArt.Turned(lamp, RelicArt.Ways / 4).Colour);
        Check.That(up > 1.15 && down > 1.15, $"its left side is the lighter as the light comes from the left, whichever way it points: {up:0.00} and {down:0.00} times as light");
    }

    static double LeftOverRight(PixelCanvas seen)
    {
        (double left, double right, int l, int r) = (0, 0, 0, 0);
        for (int y = seen.Height / 3; y < seen.Height * 2 / 3; y++)
        {
            int from = 0, to = seen.Width - 1;
            while (from < seen.Width && seen.GetPacked(from, y) == 0) from++;
            while (to > from && seen.GetPacked(to, y) == 0) to--;
            if (to - from < 5) continue;
            (left, right, l, r) = (left + Luma(seen.GetPixel(from + 1, y)), right + Luma(seen.GetPixel(to - 1, y)), l + 1, r + 1);
        }
        return left / Math.Max(1, l) / Math.Max(1, right / Math.Max(1, r));
    }

    static double Luma(Rgba c) => 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;

    [Test]
    public static void AllOfThemInOnePicture()
    {
        const int Cell = 62, Turned = 8;
        var sheet = new PixelCanvas(Turned * Cell, All.Length * Cell);
        sheet.Edit().Fill(Rgba.Hex("#5c545a").Packed);
        for (int j = 0; j < All.Length; j++)
            for (int i = 0; i < Turned; i++)
            {
                Picture seen = RelicArt.Turned(All[j], i * RelicArt.Ways / Turned);
                (double sin, double cos) = Math.SinCos(Math.Tau * i / Turned);
                sheet.DrawImage(seen.Colour, i * Cell + Cell / 2 - (int)Math.Round(12 * cos) - seen.OriginX, j * Cell + Cell / 2 - (int)Math.Round(12 * sin) - seen.OriginY);
            }
        Repo.SaveShot("relics/turned.png", sheet);
    }
}
