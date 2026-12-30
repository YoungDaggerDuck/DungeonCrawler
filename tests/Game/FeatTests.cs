// What four of the swords there is only one of do beside their strokes, as the owner chose them on 30 December 2026 (decision 0245; Sim/Feats/Feats.cs, Flight.cs): stones that dig themselves up in a row, each farther out than the last; three bursts of fire along the ground; a call that goes with whoever
// called and drives everybody away from them; and a ball of water that bursts. That each comes with the last stroke of a row, SwordRowTests holds.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class FeatTests
{
    const int TS = World.TS;
    const double X = 12.5, Y = 7.5;

    static Play Hall() => new Play(new TextMap([.. Enumerable.Range(0, 15).Select(static y => string.Concat(Enumerable.Range(0, 25).Select(x => x is 0 or 24 || y is 0 or 14 ? '#' : ',')))]), 1).Stand(X, Y);

    // Struck towards the east with nobody there, until what the sword does beside its strokes has just begun; and all that is told and heard of it from then on.
    static Play Begun(ushort sword, List<(FeatMoment What, double X, double Y, int Number)> told, Action<World>? before = null)
    {
        Play p = Hall();
        before?.Invoke(p.Session.World);
        p.Give(sword).Hold(sword).AimAt(X + 8, Y);
        p.Session.Feats.Told += (what, x, y, _, _, number) => told.Add((what, x / TS, y / TS, number));
        p.Use();
        for (int k = 0; k < 240 && p.Session.Feats.All.Count == 0 && p.Session.Flight.All.Count == 0; k++) p.Ticks(1);
        Check.That(p.Session.Feats.All.Count + p.Session.Flight.All.Count == 1, $"{Items.Of(sword).Name} has done what it does");
        return p.Use(false);
    }

    // Somebody who stays there, and how often they are hurt.
    static (Mob Mob, Func<int> Hurt) Stands(Play p, double x, double y)
    {
        Mob mob = p.Spawn(Creatures.Mossback, x, y);
        int hurt = 0;
        p.Session.Fighting.Landed += hit => { if (hit.Target == mob) hurt++; };
        return (mob, () => hurt);
    }

    static double Off(Mob mob, double x, double y) => Math.Sqrt((mob.Body.X / TS - x) * (mob.Body.X / TS - x) + (mob.Body.Y / TS - y) * (mob.Body.Y / TS - y));

    [Test]
    public static void FourStonesDigThemselvesUpEachFartherOut()
    {
        var told = new List<(FeatMoment What, double X, double Y, int Number)>();
        Play p = Begun(Items.OldStonesTooth, told);
        (_, Func<int> last) = Stands(p, X + 5.4, Y + 0.2);
        (_, Func<int> past) = Stands(p, X + 7.4, Y);
        (_, Func<int> aside) = Stands(p, X + 2.7, Y + 1.9);
        p.Ticks(30);
        var stones = told.Where(static t => t.What == FeatMoment.StoneComes).ToList();
        Check.Equal(4, stones.Count, "four stones come up");
        for (int k = 0; k < 4; k++) Check.That(stones[k].Number == k && Math.Abs(stones[k].X - X - FeatKinds.Of(Feat.Stones)!.Row[k]) < 0.05 && Math.Abs(stones[k].Y - Y) < 0.1 && (k == 0 || stones[k].X > stones[k - 1].X + 1), $"stone {k + 1} comes up {stones[k].X - X:0.00} tiles out, where it is aimed");
        Check.Equal(1, last(), "whoever stands where the last of them comes up is struck once");
        Check.Equal(0, past(), "and nobody past it");
        Check.Equal(0, aside(), "nor two tiles aside of them");
        p.Step(2);
        Check.Equal(0, p.Session.Feats.All.Count, "and they are gone again");
    }

    [Test]
    public static void StonesStopWhereThereIsRock()
    {
        var told = new List<(FeatMoment What, double X, double Y, int Number)>();
        Play p = Begun(Items.OldStonesTooth, told, static world => { for (int y = 1; y < 14; y++) world.SetTile(TileLayer.Wall, 16, y, Tiles.StoneWall); });
        p.Ticks(60);
        Check.Equal(2, told.Count(static t => t.What == FeatMoment.StoneComes), "two come up before the rock, and none in it nor behind it");
    }

    [Test]
    public static void FireBurstsThreeTimesAndHurtsNobodyTwice()
    {
        var told = new List<(FeatMoment What, double X, double Y, int Number)>();
        Play p = Begun(Items.FifthEmber, told);
        (_, Func<int> near) = Stands(p, X + 2.7, Y);
        (_, Func<int> far) = Stands(p, X + 4.4, Y - 0.3);
        (_, Func<int> behind) = Stands(p, X - 2, Y);
        p.Ticks(40);
        var bursts = told.Where(static t => t.What == FeatMoment.FireBursts).Select(static t => t.X - X).ToList();
        Check.That(bursts.Count == 3 && bursts[0] < bursts[1] && bursts[1] < bursts[2], $"it bursts three times along the ground, each time farther out ({string.Join(", ", bursts.Select(static b => $"{b:0.0}"))})");
        Check.Equal(1, near(), "whoever stands between two bursts is hurt by one of them");
        Check.Equal(1, far(), "the last reaches as far as it is seen");
        Check.Equal(0, behind(), "and nobody behind is hurt");
    }

    [Test]
    public static void TheCallGoesWithWhoeverCalledAndDrivesAllAway()
    {
        var told = new List<(FeatMoment What, double X, double Y, int Number)>();
        Play p = Begun(Items.Whalebone, told);
        (double fromX, double fromY) = (p.Player.Body.X / TS, p.Player.Body.Y / TS);
        var round = ((double X, double Y)[])[(2.2, 0), (-2.2, 0), (0, 2.4), (0, -2.0), (1.8, 1.8)];
        var all = round.Select(r => (r.X, r.Y, Of: Stands(p, fromX + r.X, fromY + r.Y))).ToList();
        (_, Func<int> beyond) = Stands(p, fromX + 6.5, fromY);
        List<double> before = [.. all.Select(a => Off(a.Of.Mob, fromX, fromY))];
        p.Walk(0, 1);
        for (int k = 0; k < 20; k++)
        {
            p.Ticks(1);
            FeatAt ring = p.Session.Feats.All[0];
            Check.That(Math.Abs(ring.X - p.Player.Body.X) + Math.Abs(ring.Y - p.Player.Body.Y) < 2.5, "the ring's middle is whoever called, though they walk");
        }
        Check.That(p.Player.Body.Y / TS > fromY + 0.5, "(they have walked)");
        for (int k = 0; k < all.Count; k++)
        {
            Check.Equal(1, all[k].Of.Hurt(), $"somebody {all[k].X}, {all[k].Y} tiles from it is struck once");
            Check.That(Off(all[k].Of.Mob, fromX, fromY) > before[k] + 0.4, $"and driven away: {before[k]:0.0} tiles off, and then {Off(all[k].Of.Mob, fromX, fromY):0.0}");
        }
        Check.Equal(0, beyond(), "nobody farther off than it runs is struck");
    }

    [Test]
    public static void ABallOfWaterBurstsOnTheFirstItComesTo()
    {
        var told = new List<(FeatMoment What, double X, double Y, int Number)>();
        Play p = Begun(Items.Cutlass, told);
        (_, Func<int> first) = Stands(p, X + 4.2, Y);
        (_, Func<int> beside) = Stands(p, X + 4.2, Y + 1.0);
        (_, Func<int> behind) = Stands(p, X + 6.4, Y);
        p.Ticks(45);
        Check.Equal(1, first(), "it hits whoever it comes to, once");
        Check.Equal(1, beside(), "and splashes whoever stands beside them");
        Check.Equal(0, behind(), "but does not go on through them");
        Check.Equal(0, p.Session.Flight.All.Count, "and that is the end of it");
    }
}
