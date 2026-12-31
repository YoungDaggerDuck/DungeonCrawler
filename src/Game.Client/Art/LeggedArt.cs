// The chest with legs (decision 0212): its pictures, painted from LeggedDrawings.g.cs (written by tools/mockups/export_home.py from found.py). Four ways of eight each: standing, the six steps of its run, and gasping, its lid up; and two of it getting up, which it does toward us.
// Sitting it is the chest it says it is (ObjectArt.Home.cs), pixel for pixel, or anybody would know.

using Engine.Graphics;
using Game.Content;
using Game.Sim;

namespace Game.Art;

public static class LeggedArt
{
    public const int Ways = 8, Steps = 6, Gasps = 7;

    /// <summary>How far it goes with each of its steps, in art pixels.</summary>
    public const double Stride = 5.5;

    static readonly Lazy<Picture[]> all = new(() => [.. LeggedDrawings.Runs.Concat(LeggedDrawings.Rises).Append(HomeDrawings.ChestsSealed[FoundChests.PictureOf(FoundChests.Of("restless"))]).Select(d => new Picture(d.Colour(), d.OriginX, d.OriginY))]);

    static Picture[] All => all.Value;

    static int WayOf(Heading heading) => heading switch { Heading.South => 0, Heading.East => 1, Heading.North => 2, _ => 3 };

    /// <summary>Standing, at one of its steps (from 0), or getting its breath, and which way it looks.</summary>
    public static Picture Standing(Heading heading) => All[WayOf(heading) * Ways];
    public static Picture Running(Heading heading, int step) => All[WayOf(heading) * Ways + 1 + step % Steps];
    public static Picture Gasping(Heading heading) => All[WayOf(heading) * Ways + Gasps];

    /// <summary>Getting up: 0 just off the ground, 1 nearly up.</summary>
    public static Picture Rising(int step) => All[4 * Ways + step];

    /// <summary>What it is while it sits there: its chest, whole.</summary>
    public static Picture Sitting => All[^1];
}
