// The shore's crab (decision 0168), as the owner chose it (FindDrawings.g.cs): standing, in the middle of a step, its claws up; and any of these as far out of the sand as it has come. What it does is Life/Crabs.cs.

using Engine.Graphics;

namespace Game.Art;

public sealed class CrabArt
{
    public const int Stands = 0, Steps = 1, Threatens = 2;

    readonly Picture?[] made = new Picture?[3 * 16];

    /// <summary>How many rows of it there are, from its feet up.</summary>
    public const int High = 12;

    /// <summary>A crab doing one of the three, its upper so many rows out of the sand: all of them, or fewer as it digs itself in.</summary>
    public Picture Of(int doing, int rows = High)
    {
        ref Picture? picture = ref made[doing * 16 + Math.Clamp(rows, 1, High)];
        if (picture != null) return picture;
        Drawing drawn = FindDrawings.Crab[doing];
        PixelCanvas whole = drawn.Colour();
        int seen = Math.Clamp(rows, 1, High) >= High ? whole.Height : Math.Min(rows, whole.Height);
        if (seen == whole.Height) return picture = new Picture(whole, drawn.OriginX, drawn.OriginY) { Cast = ObjectArt.Cast(whole, 0, ObjectArt.SandShade) };
        var part = new PixelCanvas(whole.Width, seen);
        for (int y = 0; y < seen; y++)
            for (int x = 0; x < whole.Width; x++) part.SetPixel(x, y, whole.GetPixel(x, y));
        return picture = new Picture(part, drawn.OriginX, seen);
    }
}
