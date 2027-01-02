// How whoever walks looks while they do (the owner, 27 December 2026, of the backs: "There seems to be a lot of twitching when they walk"; and once that was mended: "Think it was the pixels changing too much before! Remember this! And also that we just have 4 directions!"). A walk is a body that moves, not a
// picture made anew: its colours lie still on it, only what goes, goes, and its steps are few and as long as its legs. The first mossbacks of that day were drawn in eight steps to eleven pixels of ground, and shaded afresh in each: a pixel of them changed its colour twenty times a second. So that is what is counted
// here, for the backs and for everybody else who walks; and a new creature that walks is added to the list.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;

namespace Tests.Game;

public static class WalkTests
{
    /// <summary>The most often a pixel of a body may change its colour in a second, on the mean, as it walks at its own pace.</summary>
    const double Most = 10.5;

    // How much of what is in both pictures has another colour in the second, laid where it fits best, a pixel or two either way: that a body bounces is no change of colour.
    static double Changed(Picture a, Picture b)
    {
        double least = 1;
        for (int oy = -2; oy <= 2; oy++)
            for (int ox = -1; ox <= 1; ox++)
            {
                int both = 0, other = 0;
                for (int y = 0; y < a.Height; y++)
                    for (int x = 0; x < a.Width; x++)
                    {
                        Rgba p = a.Colour.GetPixel(x, y), q = b.Colour.GetPixel(x - a.OriginX + b.OriginX + ox, y - a.OriginY + b.OriginY + oy);
                        if (p.A == 0 || q.A == 0) continue;
                        both++;
                        if (Math.Max(Math.Abs(p.R - q.R), Math.Max(Math.Abs(p.G - q.G), Math.Abs(p.B - q.B))) > 24) other++;
                    }
                if (both > 0) least = Math.Min(least, other / (double)both);
            }
        return least;
    }

    // A walk of so many steps, so many of them a second.
    static double Walk(int steps, double aSecond, Func<int, Picture> at) => aSecond * Enumerable.Range(0, steps).Average(k => Changed(at(k), at((k + 1) % steps)));

    [Test]
    public static void ColoursLieStillOnWhoeverWalks()
    {
        var art = new ArtLibrary();
        var all = new List<(string Name, double Changes)>();
        foreach (CreatureKind kind in Creatures.All.Where(c => BackArt.Draws(c.Id)))
            foreach (Heading way in Enum.GetValues<Heading>())
                all.Add(($"{kind.Name}, {way}", Walk(BackPictures.Steps, kind.Speed / BackArt.WayOf(kind.Id) * BackPictures.Steps, k => art.Back(kind.Id).Of(way, BackPose.Walk + k))));
        // The enemies of the wide world that go on feet (decision 0256).
        // (The hare goes by hops, four pictures to one, decision 0269.)
        foreach (CreatureKind kind in Creatures.All.Where(c => CreatureArt.IsFoe(c.Id) && c.Hops != null))
            foreach (Heading way in Enum.GetValues<Heading>())
                all.Add(($"{kind.Name}, {way}", Walk(4, 4 / (kind.Hops!.Squats + kind.Hops.Air + kind.Hops.Rests), k => art.Foe(kind.Id).Of(way, k == 0 ? FoePose.Ready0 : FoePose.Fly0 + k - 1))));
        foreach (CreatureKind kind in Creatures.All.Where(c => CreatureArt.IsFoe(c.Id) && !c.Flies && c.Hops == null))
            foreach (Heading way in Enum.GetValues<Heading>())
                foreach (bool up in way is Heading.East or Heading.West ? new[] { false, true } : [false])
                    all.Add(($"{kind.Name}, {way}{(up ? ", up" : "")}", Walk(FoePictures.Steps, kind.Speed / (Creatures.IsGoblin(kind.Id) ? Scene.GoblinWay : Scene.FoeWay) * FoePictures.Steps, k => art.Foe(kind.Id).Of(way, FoePose.Walk0 + k, up))));
        foreach (Folk who in new[] { Folk.Tilde, Folk.Knud, Folk.Agnete })
        {
            var pictures = new FolkPictures(who);
            foreach (SpotWay way in Enum.GetValues<SpotWay>())
                all.Add(($"{who}, {way}", Walk(6, Tavern.SeatPace / Scene.FolkStride * 6, k => pictures.Of(way, FolkAct.Walk + k) is var look ? new Picture(look.Colour, look.OriginX, look.OriginY) : null!)));
        }
        foreach (Heading way in Enum.GetValues<Heading>()) all.Add(($"explorer, {way}", Walk(8, Player.Speed / (2 * global::Game.Worlds.World.TS) * 8, k => art.Figure(FigureLook.Player, way, FigurePose.Walk + k))));
        foreach (Facing facing in Enum.GetValues<Facing>()) all.Add(($"turkey, {facing}", Walk(4, 1 / 0.16, k => art.Creature(Creatures.Turkey, facing, frame: 6 + k))));
        foreach ((string name, double changes) in all) Console.WriteLine($"  {name,-24} {changes:0.0}");
        foreach ((string name, double changes) in all) Check.That(changes <= Most, $"A pixel of the {name} changes its colour {changes:0.0} times a second as it walks: {Most:0.0} is the most.");
    }
}
