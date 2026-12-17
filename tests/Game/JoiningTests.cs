// Joining places by passages (Gen/Joining.cs, decision 0053): a passage is taken only if it can be walked, through the
// tiles the caller says open and inside its bounds; where no bend goes clear, a way is sought tile by tile if the
// caller asks, else the place is left unjoined, and given back; with roots, a place left becomes one to join to.

using Engine;
using Engine.Testing;
using Game.Gen;

namespace Tests.Game;

public static class JoiningTests
{
    // A field of 41 by 41 tiles round (0, 0), split by a wall down x = 0 with one gap, at y = 15.
    static bool Opens(int x, int y) => x != 0 || y == 15;
    static readonly (int, int, int, int) Field = (-20, -20, 20, 20);

    // Every tile the passages cover, a tile at each half step of each straight part, as the Joining samples them.
    static bool AllWalkable(List<Passage> passages, Func<int, int, bool> opens) =>
        passages.All(p => Joining.Walkable(p.X0, p.Y0, p.BendX, p.BendY, opens) && Joining.Walkable(p.BendX, p.BendY, p.X1, p.Y1, opens));

    [Test]
    public static void APassageIsLaidOnlyWhereItCanBeWalked()
    {
        // A step across a corner is walked only if both tiles beside it open.
        Check.That(Joining.Walkable(0, 0, 3, 3, (_, _) => true), "A line across open ground can be walked.");
        Check.That(!Joining.Walkable(0, 0, 3, 3, (x, y) => (x, y) != (2, 1)), "A diagonal step past a closed tile beside it cannot.");
        Check.That(!Joining.Walkable(-3, 5, 3, 5, Opens), "Nor a line through the wall.");

        for (int seed = 1; seed <= 50; seed++)
        {
            // Seeking, a place behind the wall is joined through its gap, every passage walkable.
            var passages = new List<Passage>();
            List<(int X, int Y)> left = Joining.Join(new Mulberry32(seed), [(-10, -10)], [(10, -10)], Opens, Field, passages, seek: true);
            Check.That(left.Count == 0 && passages.Count > 0, $"Seed {seed}: seeking, the place behind the wall is joined ({passages.Count} passages).");
            Check.That(AllWalkable(passages, Opens), $"Seed {seed}: every passage of the way it found can be walked.");
            var walked = new Reach(Field, (x, y) => Opens(x, y) && passages.Any(p => Ways.Covers(p, x, y, 0)) ? Reach.Free : Reach.Never, (-10, -10));
            Check.That(walked.Reached((10, -10)), $"Seed {seed}: along its passages the place is reached from the first.");

            // Not seeking, it is left unjoined and given back, with no passage laid for it.
            passages.Clear();
            left = Joining.Join(new Mulberry32(seed), [(-10, -10)], [(10, -10)], Opens, Field, passages);
            Check.That(left.SequenceEqual([(10, -10)]) && passages.Count == 0, $"Seed {seed}: not seeking, no bend joins it, and it is left for the pick.");

            // With roots, a place left is one to join to: the next, beside it, joins it and not the first.
            passages.Clear();
            List<(int X, int Y)> joined = [(-10, -10)];
            left = Joining.Join(new Mulberry32(seed), joined, [(10, -10), (10, -4)], Opens, Field, passages, roots: true);
            Check.That(left.SequenceEqual([(10, -10)]) && joined.Contains((10, -10)) && joined.Contains((10, -4)), $"Seed {seed}: with roots, the place left becomes a root and the next joins it.");
            Check.That(passages.Count == 1 && AllWalkable(passages, Opens) && passages[0].X0 == 10, $"Seed {seed}: by a passage on its own side of the wall.");

            // A bend outside the bounds is never taken.
            passages.Clear();
            Joining.Join(new Mulberry32(seed), [(-10, -18)], [(10, 18), (-18, 10)], (_, _) => true, (-12, -20, 12, 20), passages, seek: true);
            Check.That(passages.All(p => p.BendX >= -12 && p.BendX <= 12), $"Seed {seed}: every bend is inside the bounds.");
        }
    }
}
