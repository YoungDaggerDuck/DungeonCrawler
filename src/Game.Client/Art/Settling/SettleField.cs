// What settling needs to know of one picture of somebody (decision 0178): how light each of its pixels is, which part of them it is of, and how near us it lies, if whoever painted it can say. It is filled again for each picture that is looked at, so looking makes nothing new. FigureParts fills it for the player from their layers; for whoever
// has nothing but a picture, Read fills it from the picture alone. SettleMap.cs works out from it where things lie.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class SettleField
{
    /// <summary>The most a picture may be, across and down: nothing settles on anybody larger.</summary>
    public const int Wide = FigureParts.Wide, High = FigureParts.High;

    /// <summary>Where their feet are in it: the middle of its lowest rows.</summary>
    public const int FeetX = FigureParts.FeetX, FeetY = FigureParts.FeetY;

    /// <summary>For each pixel how light it is, from 1 to 7; 0 where nothing can lie: nobody is there, or it is a face, a hand, or something that shines.</summary>
    public readonly byte[] Light = new byte[Wide * High];

    /// <summary>For each pixel which part of them it is of: what lies on a hat does not lie on an arm that goes by before it. 0 where nobody is.</summary>
    public readonly byte[] Part = new byte[Wide * High];

    /// <summary>For each pixel how near us it lies, as FigureParts tells it; all 0 if nobody knows.</summary>
    public readonly byte[] Near = new byte[Wide * High];

    /// <summary>A place on them that goes where the upper half of them goes: what lies on them goes with it, and never slides over them as they walk.</summary>
    public int AnchorX, AnchorY;

    /// <summary>True if it is known how near each pixel lies.</summary>
    public bool Deep;

    public void Clear()
    {
        Array.Clear(Light);
        Array.Clear(Part);
        Array.Clear(Near);
        (AnchorX, AnchorY, Deep) = (0, 0, false);
    }

    /// <summary>Fills it from a picture alone: how light a pixel is is told by the others of the picture, and nothing lies on what shines, or is as dark as an eye.</summary>
    public bool Read(in Seen picture)
    {
        Clear();
        int left = FeetX - picture.OriginX, top = FeetY - picture.OriginY;
        if (left < 0 || top < 0 || left + picture.Width > Wide || top + picture.Height > High) return false;
        int low = 255, high = 0;
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                Rgba c = picture.Colour.GetPixel(x, y);
                if (c.A == 0) continue;
                int light = LightOf(c);
                (low, high) = (Math.Min(low, light), Math.Max(high, light));
            }
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                Rgba c = picture.Colour.GetPixel(x, y);
                if (c.A == 0) continue;
                int at = (y + top) * Wide + x + left;
                Part[at] = 1;
                bool shines = picture.Glow is { } glow && glow.GetPixel(x, y).A > 0;
                if (!shines && LightOf(c) > 40) Light[at] = (byte)(1 + Math.Clamp((LightOf(c) - low) * 7 / Math.Max(1, high - low), 0, 6));
            }
        return true;
    }

    static int LightOf(Rgba c) => (c.R * 30 + c.G * 59 + c.B * 11) / 100;
}
