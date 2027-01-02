// A sword's blade hits each as it gets to them (decision 0246; Content's BladeWay.cs, Sim/Fighting.Blades.cs, Sim/Player.Blades.cs): whoever stands where it sets off first and whoever stands where it ends last, coming back the other way
// round, nobody twice in a stroke; it stands still for a moment at the first of them, and the rest comes that much later; and a stroke that is saved while its blade is on its way goes on as it was.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class BladeTests
{
    const int TS = World.TS;

    static Play Hall() => new Play(new TextMap([.. Enumerable.Range(0, 15).Select(static y => string.Concat(Enumerable.Range(0, 25).Select(x => x is 0 or 24 || y is 0 or 14 ? '#' : ',')))]), 1).Stand(12.5, 7.5);

    static (double X, double Y) At(Play p, double degrees, double far)
    {
        (double sin, double cos) = Math.SinCos(degrees * Math.PI / 180);
        return (p.Player.Body.X / TS + cos * far, p.Player.Body.Y / TS + sin * far);
    }

    // In which tick of which stroke each of some is hit, over so many strokes; they are put back where they stood and mended each tick, and strike nobody.
    static List<(int Stroke, BlowKind Blow, int Tick, int Who)> Hits(Play p, List<Mob> all, int strokes)
    {
        var places = all.Select(static m => (m.Body.X, m.Body.Y)).ToList();
        var hits = new List<(int, BlowKind, int, int)>();
        int stroke = 0;
        void Landed(HitLanded hit) => hits.Add((stroke, p.Player.Struck!, (int)Math.Round(p.Player.SinceUse / GameSession.Tick), all.IndexOf((Mob)hit.Target)));
        p.Session.Fighting.Landed += Landed;
        BlowKind? last = null;
        double since = double.PositiveInfinity;
        for (int k = 0; k < 400 && stroke <= strokes; k++)
        {
            for (int n = 0; n < all.Count; n++)
            {
                (all[n].Body.X, all[n].Body.Y) = places[n];
                all[n].Health = all[n].Kind.Health;
                (p.Player.Health, all[n].Body.VX, all[n].Body.VY) = (p.Player.MaxHealth, 0, 0);
            }
            p.Ticks(1);
            if (p.Player.SinceUse < since || p.Player.Struck != last) stroke++;
            (since, last) = (p.Player.SinceUse, p.Player.Struck);
        }
        p.Session.Fighting.Landed -= Landed;
        return hits;
    }

    [Test]
    public static void EachIsHitAsTheBladeGetsToThem()
    {
        foreach (ushort sword in (ushort[])[Items.Arm(ArmKind.Sword, Metal.Iron), Items.Railcutter, Items.Whalebone])
            foreach (double aim in (double[])[0, 100, 190, 300])
            {
                Play p = Hall().Give(sword).Hold(sword);
                List<Mob> three = [.. ((double[])[-66, 0, 66]).Select(aside => { (double x, double y) = At(p, aim + aside, 1.9); return p.Spawn(Creatures.Mossback, x, y); })];
                (double ax, double ay) = At(p, aim, 5);
                var hits = Hits(p.AimAt(ax, ay).Use(), three, 3);
                string who = $"{Items.Of(sword).Name} aimed {aim} degrees round";
                foreach (int stroke in (int[])[1, 2])
                {
                    var of = hits.Where(h => h.Stroke == stroke).ToList();
                    Check.Equal(3, of.Count, $"{who}: each of the three is hit, and once, by stroke {stroke}");
                    if (of.Count != 3) return;
                    // From their right as it is seen, which for one who looks west is the other way round; and back.
                    bool turns = p.Player.Heading == Heading.West != (of[0].Blow.Stroke == BlowStroke.Back);
                    Check.That(of[0].Who == (turns ? 2 : 0) && of[1].Who == 1 && of[2].Who == (turns ? 0 : 2), $"{who}: stroke {stroke} meets them one after the other, the way it goes round");
                    Check.That(of[0].Tick < of[1].Tick && of[1].Tick < of[2].Tick, $"{who}: and not at once ({of[0].Tick}, {of[1].Tick}, {of[2].Tick})");
                    Check.That(of[0].Tick >= of[0].Blow.Blade!.SetsOff && of[2].Tick <= of[2].Blow.Blade!.Ends + of[2].Blow.Stops, $"{who}: while its blade is on its way");
                    Check.That(of[2].Tick < Math.Round(of[2].Blow.Lasts / GameSession.Tick), $"{who}: and all of it before the next can follow");
                }
            }
    }

    [Test]
    public static void AStrokeAllTheWayRoundComesToEachInTurn()
    {
        Play p = Hall().Give(Items.Starfall).Hold(Items.Starfall);
        List<Mob> six = [.. Enumerable.Range(0, 6).Select(k => { (double x, double y) = At(p, -120 + 60 * k, 2.0); return p.Spawn(Creatures.Mossback, x, y); })];
        (double ax, double ay) = At(p, 0, 5);
        var round = Hits(p.AimAt(ax, ay).Use(), six, 4).Where(static h => h.Blow.Stroke == BlowStroke.Round).ToList();
        Check.That(round.Select(static h => h.Who).SequenceEqual([0, 1, 2, 3, 4, 5]), $"from where it sets off all the way round, each once ({string.Join(' ', round.Select(static h => h.Who))})");
        Check.That(round.Count == 6 && round[5].Tick - round[0].Tick >= 7, "over as long as it is seen to take");
    }

    [Test]
    public static void ALineGoesOutToWhoeverStandsInItsWay()
    {
        Play p = Hall().Give(Items.Petalfall).Hold(Items.Petalfall);
        List<Mob> row = [.. ((double[])[1.4, 2.7, 4.0]).Select(far => p.Spawn(Creatures.Mossback, 12.5 + far, 7.5))];
        var line = Hits(p.AimAt(20, 7.5).Use(), row, 4).Where(static h => h.Blow.Stroke == BlowStroke.Lunge).ToList();
        Check.That(line.Select(static h => h.Who).SequenceEqual([0, 1, 2]), $"the nearest first, and each once ({string.Join(' ', line.Select(static h => h.Who))})");
        Check.That(line.Count == 3 && line[2].Tick > line[0].Tick, "and the farthest later than the nearest");
    }

    [Test]
    public static void ItStandsStillAsItMeetsTheFirst()
    {
        // The one at the far end is hit so much later if there is somebody at the near end.
        ushort sword = Items.Railcutter;
        int[] ticks = [.. ((bool[])[false, true]).Select(both =>
        {
            Play p = Hall().Give(sword).Hold(sword);
            (double x, double y) = At(p, 66, 1.9);
            List<Mob> there = [p.Spawn(Creatures.Mossback, x, y)];
            if (both) there.Add(p.Spawn(Creatures.Mossback, At(p, -66, 1.9).X, At(p, -66, 1.9).Y));
            return Hits(p.AimAt(20, 7.5).Use(), there, 2).First(static h => h.Stroke == 1 && h.Who == 0).Tick;
        })];
        BlowKind blow = Blows.Named(Items.Of(sword).Blow)!;
        Check.Equal((int)blow.Stops, ticks[1] - ticks[0], $"a blade that has met somebody stands still for {blow.Stops} ticks");
        Check.That(blow.Now(3, -1) == 3 && blow.Now(9, 9) == 9 && blow.Now(9 + blow.Stops, 9) == 9 && blow.Now(9 + blow.Stops + 1, 9) == 10, "and then goes on from where it was");
    }

    [Test]
    public static void AStrokeSavedOnItsWayGoesOn()
    {
        foreach (ushort sword in (ushort[])[Items.Arm(ArmKind.Sword, Metal.Iron), Items.Starfall])
            SavedOn.Ends($"a stroke of {Items.Of(sword).Name} with its blade on its way", 1, s =>
            {
                s.Player.Bag.Put(0, new ItemStack(sword, 1));
                (double x, double y) = (s.Player.Body.X, s.Player.Body.Y);
                foreach (double aside in (double[])[-66, 0, 66]) s.Mobs.Spawn(Creatures.Mossback, x + 30 * Math.Cos(aside * Math.PI / 180), y + 30 * Math.Sin(aside * Math.PI / 180));
                s.Input = new PlayerInput { AimX = x + 60, AimY = y, UseHeld = true };
                for (int k = 0; k < 40 && s.Player.StruckMet < 0; k++) s.Step();
                Check.That(s.Player.StruckMet >= 0, "it has met the first of them");
            }, static (s, k) => s.Input = s.Input with { UseHeld = k < 2 }, 90);
    }
}
