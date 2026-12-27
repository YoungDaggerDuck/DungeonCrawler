// The shore's crab (decision 0168), as the owner chose it (FindDrawings.g.cs): standing, in the middle of a step, its claws up.

namespace Game.Art;

public sealed class CrabArt
{
    public const int Stands = 0, Steps = 1, Threatens = 2;

    readonly Picture?[] made = new Picture?[3];

    /// <summary>A crab doing one of the three.</summary>
    public Picture Of(int doing)
    {
        Drawing drawn = FindDrawings.Crab[doing];
        if (made[doing] is { } picture) return picture;
        var whole = drawn.Colour();
        return made[doing] = new Picture(whole, drawn.OriginX, drawn.OriginY) { Cast = ObjectArt.Cast(whole, 0, ObjectArt.SandShade) };
    }
}
