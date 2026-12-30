// A sword's strokes come in a row (decision 0244; Content/Blows.Swords.cs, Sim/Player.cs): from the right, from the left, and with seven of those there is only one of a third that is their own; left off for a moment, or with another in the hand, one begins again. Each is felt just as far as its arc is seen to go, to either side
// of where one aims, whichever way that is, and never behind them nor through rock. And what a sword does beside comes with the last of its row.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class SwordRowTests
{
    const int TS = World.TS;

    static readonly ushort[] Swords = [Items.WoodSword, Items.StoneSword, .. Enum.GetValues<Metal>().Select(static m => Items.Arm(ArmKind.Sword, m)), Items.Cutlass, .. Enumerable.Range(0, Items.RelicKinds).Select(static k => (ushort)(Items.FirstRelic + k))];
    static readonly ushort[] OfThree = [Items.OldStonesTooth, Items.StrangersQuill, Items.FifthEmber, Items.Starfall, Items.Petalfall, Items.Railcutter, Items.Whalebone];

    static Play Hall() => new Play(new TextMap([.. Enumerable.Range(0, 15).Select(static y => string.Concat(Enumerable.Range(0, 25).Select(x => x is 0 or 24 || y is 0 or 14 ? '#' : ',')))]), 1).Stand(12.5, 7.5);

    // The strokes that begin while a button is held for so long.
    static List<BlowStroke> Struck(Play p, double seconds)
    {
        var all = new List<BlowStroke>();
        double last = double.NaN;
        for (int k = 0; k < seconds / GameSession.Tick; k++)
        {
            p.Ticks(1);
            double began = Math.Round(p.Session.Clock - p.Player.SinceUse, 3);
            if (p.Player.Struck is not { } blow || double.IsNaN(last) == false && Math.Abs(began - last) < 0.002) continue;
            last = began;
            all.Add(blow.Stroke);
        }
        return all;
    }

    [Test]
    public static void EverySwordStrikesRightAndLeftAndSomeAThirdOfTheirOwn()
    {
        Check.Equal(18, Swords.Length, "all swords are asked");
        foreach (ushort sword in Swords)
        {
            Play p = Hall().Give(sword).Hold(sword).AimAt(20, 7).Use();
            List<BlowStroke> struck = Struck(p, 3);
            string name = Items.Of(sword).Name;
            int row = OfThree.Contains(sword) ? 3 : 2;
            Check.That(struck.Count >= 2 * row, $"{name} strikes again and again while the button is held ({struck.Count} times in three seconds)");
            for (int k = 0; k < struck.Count; k++)
                Check.That(struck[k] == (k % row == 0 ? BlowStroke.Cut : k % row == 1 ? BlowStroke.Back : struck[2]) && (row == 2 || struck[2] is BlowStroke.Round or BlowStroke.Lunge or BlowStroke.Smash), $"{name} goes right, left{(row == 3 ? " and its own" : "")}, and begins again (stroke {k} is {struck[k]})");
        }
    }

    [Test]
    public static void LeftOffForAMomentOneBeginsAgain()
    {
        Play p = Hall().Give(Items.Starfall).Hold(Items.Starfall).AimAt(20, 7).Use();
        p.Ticks(2).Use(false).Ticks(40);
        Check.Equal(BlowStroke.Cut, p.Player.Struck!.Stroke, "the first goes from the right");
        p.Use().Ticks(2).Use(false);
        Check.Equal(BlowStroke.Back, p.Player.Struck!.Stroke, "the next, soon after, from the left");
        p.Step(1.2).Use().Ticks(2).Use(false);
        Check.Equal(BlowStroke.Cut, p.Player.Struck!.Stroke, "after a while the next is the first again");
        p.Give(Items.Whalebone).Step(0.4).Hold(Items.Whalebone).Use().Ticks(2).Use(false);
        Check.Equal(BlowStroke.Cut, p.Player.Struck!.Stroke, "with another in the hand, too");
    }

    [Test]
    public static void ACutIsFeltJustWhereItsArcIsSeen()
    {
        foreach (ushort sword in (ushort[])[Items.Arm(ArmKind.Sword, Metal.Iron), Items.Starfall])
        {
            double reach = Blows.Named(Items.Of(sword).Blow)!.Sweeps;
            for (int way = 0; way < 8; way++)
            {
                double aim = way * 45 + 10;
                foreach ((double aside, double far, bool felt) in ((double, double, bool)[])[(0, reach, true), (74, reach * 0.8, true), (-74, reach * 0.8, true), (100, reach * 0.8, false), (180, reach * 0.8, false), (0, reach + 0.8, false)])
                {
                    Play p = Hall().Give(sword).Hold(sword);
                    (double x, double y) = At(p, aim + aside, far);
                    Mob mob = p.Spawn(Creatures.Mossback, x, y);
                    double had = mob.Health;
                    (double ax, double ay) = At(p, aim, 5);
                    p.AimAt(ax, ay).Use().Ticks(16).Use(false);
                    Check.Equal(felt, mob.Health < had, $"{Items.Of(sword).Name} aimed {aim} degrees round {(felt ? "meets" : "does not meet")} somebody {aside} degrees aside of that and {far:0.0} tiles off");
                }
            }
        }

        static (double X, double Y) At(Play p, double degrees, double far)
        {
            (double sin, double cos) = Math.SinCos(degrees * Math.PI / 180);
            return (p.Player.Body.X / TS + cos * far, p.Player.Body.Y / TS + sin * far);
        }
    }

    [Test]
    public static void WhatASwordDoesBesideComesWithTheLastOfItsRow()
    {
        foreach (ushort sword in Swords)
        {
            if (Items.Of(sword).Feat is Feat.None or Feat.Splinters) continue;
            Play p = Hall().Give(sword).Hold(sword).AimAt(16, 7);
            Mob mob = p.Spawn(Creatures.Named("plateback")!.Id, 14, 7);
            int row = OfThree.Contains(sword) ? 3 : 2, comes = 0, first = 0;
            p.Use();
            BlowKind? last = null;
            double began = double.NaN;
            for (int k = 0, stroke = 0; k < 150 && comes == 0; k++)
            {
                mob.Health = Math.Max(mob.Health, 40);
                p.Ticks(1);
                double now = Math.Round(p.Session.Clock - p.Player.SinceUse, 3);
                if (p.Player.Struck != last || double.IsNaN(began) || Math.Abs(now - began) > 0.002) (last, began, stroke) = (p.Player.Struck, now, stroke + 1);
                if (p.Session.Feats.All.Count > 0 || p.Session.Flight.All.Count > 0) (comes, first) = (stroke, k);
            }
            Check.Equal(row, comes, $"what {Items.Of(sword).Name} does beside comes with the last stroke of its row");
        }
    }
}
