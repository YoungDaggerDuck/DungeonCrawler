// The goblins' camps (milestone 29, decision 0258; the owner chose them, 31 December 2026: "Maybe they also have some camps here and there?"): how one grows by the day in either land; how they sleep in their huts, where nothing gets at them, and come out when it is loud; the one up in the tower, whom an arrow
// reaches and a blade does not; what comes of breaking a hut, or the tower; the chief's key; how a clearing goes from one folk to another; and that a camp is saved as it stands. With SANDBOX_MEASURE=1, how hard one is.

using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class GoblinCampTests
{
    const int TS = World.TS;

    static GameSession Begun(int seed)
    {
        GameSession s = NewGame.Start(seed);
        s.Spawning.Quiet = true;
        s.Step();
        return s;
    }

    static Camp Aged(GameSession s, double days, CampLand land = CampLand.Moss, int shape = -1)
    {
        Camp c = s.Camps.All.First(k => k.Land == land && (shape < 0 || k.Shape == shape));
        (c.Folk, c.Since, c.Beaten, c.Stage, c.Alive, c.Captive) = (CampFolk.Goblins, s.Tavern.Hours - 24 * days, null, 0, 0, 0);
        return c;
    }

    // Puts the player at the way in, or at a place in the clearing, and lets the world round it be made.
    static void Goes(GameSession s, Camp c, double x = -1, double y = -1)
    {
        s.Commands.Run($"/go {c.X + c.Layout.Wide / 2} {c.Y + c.Layout.High / 2}");
        s.Step();
        int row = Array.FindIndex(c.Layout.Rows, r => r.Contains('@'));
        s.Player.StandAt((c.X + (x < 0 ? c.Layout.Rows[row].IndexOf('@') + 0.5 : x)) * TS, (c.Y + (y < 0 ? row + 0.7 : y)) * TS);
        for (int k = 0; k < 4; k++) s.Step();
    }

    static void Away(GameSession s)
    {
        s.Commands.Run("/go start");
        for (int k = 0; k < 4; k++) s.Step();
    }

    static List<Mob> Of(GameSession s, Camp c) => [.. s.Mobs.All.Where(m => m.Camp == c.Number && m.Alive)];

    static string Who(GameSession s, Camp c) => string.Join(' ', Of(s, c).Select(m => m.Kind.Name).Order());

    static void Breaks(GameSession s, Camp c, CampThing thing) => s.World.SetTile(TileLayer.Object, c.X + thing.X, c.Y + thing.Y, Tiles.None);

    static void Hours(GameSession s, double hour) => s.Commands.Run($"/time {hour.ToString(System.Globalization.CultureInfo.InvariantCulture)}");

    [Test]
    public static void ItGrowsByTheDayInEitherLand()
    {
        GameSession s = Begun(3);
        Hours(s, 12);
        foreach ((CampLand land, double days, int stage, string who) in new[]
        {
            (CampLand.Moss, 0.5, 1, "goblin goblin"), (CampLand.Moss, 3.0, 2, "goblin goblin goblin goblin-archer goblin-runt"), (CampLand.Moss, 7.0, 3, "goblin goblin goblin goblin-archer goblin-archer goblin-brute goblin-chief goblin-runt goblin-witch"),
            (CampLand.Ash, 0.5, 1, "goblin soot-goblin"), (CampLand.Ash, 7.0, 3, "goblin goblin goblin-brute goblin-chief goblin-runt goblin-witch soot-goblin soot-goblin soot-goblin"),
        })
        {
            Camp c = Aged(s, days, land);
            Goes(s, c, 0.5, 0.5);
            Check.Equal(stage, c.Stage, $"{land}: after {days} days it is in stage {stage}.");
            Check.Equal(who, Who(s, c), "And these are at home.");
            foreach (CampThing thing in c.Setting.Things)
                Check.Equal(thing.Stage <= stage, s.World.GetTile(TileLayer.Object, c.X + thing.X, c.Y + thing.Y) == Tiles.Named(thing.Tile)!.Id, $"{land}, {days} days: {thing.Tile} at {thing.X}, {thing.Y} is {(thing.Stage <= stage ? "" : "not ")}there.");
            CampThing hut = c.Setting.Homes[0];
            int own = Tiles.OwnOf(s.World.GetState(TileLayer.Object, c.X + hut.X, c.Y + hut.Y));
            Check.That(land == CampLand.Ash ? own is >= Tiles.HutsOfHides and < Tiles.HutsOfHides + Tiles.HutsOfBasalt : own < Tiles.HutsOfHides, $"{land}: its huts are of what the land has ({own}).");
            Check.Equal(stage == 1 ? -1 : FoundChests.Of(stage == 2 ? "goblin" : "goblin-hoard"), Chests.SealAt(s.World, c.X + c.Setting.Chest.X, c.Y + c.Setting.Chest.Y), $"{land}: after {days} days its chest is what it should be.");
            Away(s);
            Check.That(Of(s, c).Count == 0, "Nobody of it is in the world while the player is far.");
            // The clearing is swept, for the next.
            for (int y = 0; y < c.Layout.High; y++)
                for (int x = 0; x < c.Layout.Wide; x++)
                    if (s.World.ChunkAt(c.X + x, c.Y + y) != null && Tiles.IsOfACamp(s.World.GetTile(TileLayer.Object, c.X + x, c.Y + y))) s.World.SetTile(TileLayer.Object, c.X + x, c.Y + y, Tiles.None);
            c.Since = null;
        }
    }

    [Test]
    public static void AtNightTheyAreInTheirHutsAndNothingGetsAtThem()
    {
        GameSession s = Begun(3);
        Hours(s, 1);
        Camp c = Aged(s, 3);
        Goes(s, c, 0.5, 0.5);
        List<Mob> people = Of(s, c);
        Check.That(people.All(m => m.Asleep), $"All of them are asleep: {people.Count(m => m.Asleep)} of {people.Count}.");
        List<Mob> inside = [.. people.Where(m => m.Inside)];
        Check.Equal(4, inside.Count, "All but the one that is meant to keep watch are in the huts.");
        Mob one = inside[0];
        double had = one.Health;
        Check.That(!s.Fighting.Near(one.Body.X - 40, one.Body.Y - 40, one.Body.X + 40, one.Body.Y + 40).Contains(one), "Whoever is in a hut is nowhere to be met.");
        s.Player.StandAt(one.Body.X, one.Body.Y + 40);
        for (int k = 0; k < 120; k++) s.Step();
        Check.That(one.Inside && one.Health == had, "One can walk about before it.");
        // The watch is asleep as well, and wakes as somebody stands beside it; and then it is loud.
        Mob watch = people.First(m => !m.Inside);
        s.Player.StandAt(watch.Body.X + 1.1 * TS, watch.Body.Y);
        for (int k = 0; k < 40; k++) s.Step();
        Check.That(!watch.Asleep, "The one outside wakes.");
        for (int k = 0; k < 60 * 4; k++)
        {
            s.Player.Health = s.Player.MaxHealth;
            s.Step();
        }
        Check.That(people.All(m => !m.Alive || !m.Inside && !m.Asleep), $"And soon all of them are out: {people.Count(m => m.Inside)} are not.");
    }

    [Test]
    public static void WithTheirHutBrokenTheyAreOutAndSeeStars()
    {
        GameSession s = Begun(3);
        Hours(s, 1);
        Camp c = Aged(s, 0.5);
        Goes(s, c, 0.5, 0.5);
        List<Mob> people = Of(s, c);
        Check.That(people.Count == 2 && people.All(m => m.Inside), "Two of them are in the only hut.");
        CampThing hut = c.Setting.Homes[0];
        s.Player.StandAt((c.X + hut.X + 1) * TS, (c.Y + hut.Y + 2.4) * TS);
        s.Digging.Strike(c.X + hut.X, c.Y + hut.Y, 1000);
        s.Step();
        Check.That(people.All(m => !m.Inside && m.Dazed && m.Held > 0.5), "With the hut gone they stand there and see stars.");
        Check.Equal(Tiles.None, s.World.GetTile(TileLayer.Object, c.X + hut.X + 1, c.Y + hut.Y - 1), "All of the hut is gone.");
        for (int k = 0; k < 90; k++) s.Step();
        Check.That(!c.Lived, "It was their only one: the camp is no more.");
        Check.That(people.All(m => m is { Camp: 0, Roaming: true }), "They go their own way.");
    }

    [Test]
    public static void TheOneInTheTowerIsReachedByAnArrowAndNoBlade()
    {
        GameSession s = Begun(3);
        Hours(s, 12);
        Camp c = Aged(s, 7);
        Goes(s, c, 0.5, 0.5);
        Mob up = Of(s, c).First(m => m.Perched);
        CampThing tower = c.Setting.Tower!.Value;
        double x = (c.X + tower.X + 1) * TS, foot = (c.Y + tower.Y + 1) * TS;
        Check.That(Math.Abs(up.Body.X - x) < 3 && Math.Abs(up.Body.Y + up.Body.HalfH - foot + Camps.TowerHigh) < 0.1, "It stands where it is seen, up in the tower.");
        foreach (Mob mob in Of(s, c).Where(m => m != up)) mob.Health = 0;
        for (int k = 0; k < 40; k++) s.Step();
        double had = up.Health;
        // A blade, from right behind the tower, where its place over the ground is.
        s.Player.StandAt(x, foot - 34);
        Check.Equal(0, s.Fighting.Blow(s.Player, Blows.Named("sword")!, 0, -1) + s.Fighting.Blow(s.Player, Blows.Named("sword")!, 0, 1), "No blade gets up there.");
        Check.Equal(had, up.Health, "It has not felt a thing.");
        // An arrow, from before the tower and from its side.
        foreach ((double fromX, double fromY) in new[] { (x, foot + 24), (x - 90, foot - 20) })
        {
            up.Health = up.MaxHealth;
            s.Player.StandAt(fromX, fromY);
            s.Flight.Loose(Shots.Named("arrow")!, s.Player, fromX, fromY, up.Body.X - fromX, up.Body.Y - 6 - fromY);
            for (int k = 0; k < 60; k++) s.Step();
            Check.That(up.Health < up.MaxHealth, $"An arrow from {(fromX - x) / TS:0.0}, {(fromY - foot) / TS:0.0} does: {up.Health} of {up.MaxHealth}.");
            Check.That(up.Perched, "And it is up there still.");
        }
        // It has seen them, and shoots down.
        s.Player.Health = s.Player.MaxHealth;
        s.Player.StandAt(x - 40, foot + 22);
        double lost = 0;
        for (int k = 0; k < 60 * 12; k++)
        {
            double before = s.Player.Health;
            s.Step();
            lost += Math.Max(0, before - s.Player.Health);
            s.Player.Health = s.Player.MaxHealth;
        }
        Check.That(lost > 0, "Whoever stands there is shot at.");
        // The tower goes, and it with it.
        had = up.Health = up.MaxHealth;
        s.Digging.Strike(c.X + tower.X, c.Y + tower.Y, 1000);
        s.Step();
        Check.That(!up.Perched && up.Dazed && up.Health < had, $"With the tower broken it lies on the ground and sees stars, and it hurt: {up.Health} of {had}.");
        Check.That(up.Body.Y > foot - 2, "Before where that stood.");
        for (int k = 0; k < 120; k++)
        {
            s.Player.Health = s.Player.MaxHealth;
            s.Step();
        }
        Check.That(up.Alive && up.State != MobState.Idle && !up.Perched, "Then it goes on like any other.");
    }

    [Test]
    public static void ShotItFallsAndWhatItHadLiesBeforeTheTower()
    {
        GameSession s = Begun(3);
        Hours(s, 12);
        Camp c = Aged(s, 7);
        Goes(s, c, 0.5, 0.5);
        Mob up = Of(s, c).First(m => m.Perched);
        double foot = (c.Y + c.Setting.Tower!.Value.Y + 1) * TS;
        int drops = s.Drops.All.Count;
        up.Health = 1;
        s.Fighting.Land(up, new Hit(20, 0, 0, s.Player));
        Check.That(up.Alive, "A blow does nothing to it.");
        s.Fighting.Land(up, new Hit(20, 0, 0, s.Player, Flies: true));
        for (int k = 0; k < 4; k++) s.Step();
        Check.That(!up.Perched && up.Body.Y > foot - 2, "It has come down.");
        for (int k = 0; k < 30; k++) s.Step();
        Check.That(s.Drops.All.Count > drops && s.Drops.All.Skip(drops).All(d => d.Body.Y > foot - 14), "And what it had with it.");
    }

    [Test]
    public static void ItSeesFartherThanAnybodyAndTellsThem()
    {
        GameSession s = Begun(3);
        Hours(s, 1);
        Camp c = Aged(s, 7, shape: 0);
        Goes(s, c, 0.5, 0.5);
        List<Mob> people = Of(s, c);
        Mob up = people.First(m => m.Perched);
        Check.That(!up.Asleep && people.Count(m => m.Inside) >= 6, $"At night one is awake, up there, and {people.Count(m => m.Inside)} are in the huts.");
        var told = new List<CampMoment>();
        s.Camps.Told += (moment, _, _, _) => told.Add(moment);
        // In the open, ten tiles off, where nobody else would notice.
        CampThing tower = c.Setting.Tower!.Value;
        s.Player.StandAt((c.X + 3.5) * TS, (c.Y + 7.5) * TS);
        int out_ = -1;
        for (int k = 0; k < 60 * 6; k++)
        {
            s.Player.Health = s.Player.MaxHealth;
            s.Step();
            // (But their chief, who leaves it to them for as long as he can: decision 0263.)
            if (out_ < 0 && people.All(m => !m.Alive || !m.Inside || m.Kind.Id == Creatures.GoblinChief)) out_ = k;
        }
        Check.That(told.Contains(CampMoment.Notices), "It has seen them.");
        Check.That(out_ > 0, $"And all of them are out of their huts after {out_ / 60.0:0.0} s.");
        Mob chief = people.First(m => m.Kind.Id == Creatures.GoblinChief);
        Check.That(chief.Inside && !told.Contains(CampMoment.Roars), "The chief leaves it to them for as long as more than two are left.");
        foreach (Mob mob in people.Where(m => m.Alive && m != chief).Skip(2).ToList()) s.Mobs.LetGo(mob);
        for (int k = 0; k < 60 * 6 && !told.Contains(CampMoment.Roars); k++)
        {
            s.Player.Health = s.Player.MaxHealth;
            s.Step();
        }
        Check.That(!chief.Inside && told.Contains(CampMoment.Roars), "With two of them left he comes out himself, and lets everybody know.");
        Check.That(!chief.Alive || chief.Boss(), "It is a foe with a bar of its own.");
    }

    static bool Boss(this Mob mob) => mob.Kind.Boss;

    [Test]
    public static void AtNightWhoeverIsInTheTowerSeesLessFarThanAnArrowFlies()
    {
        foreach ((int hour, bool seen) in new[] { (12, true), (1, false) })
        {
            GameSession s = Begun(3);
            Hours(s, hour);
            Camp c = Aged(s, 7, shape: 0);
            var told = new List<CampMoment>();
            s.Camps.Told += (moment, _, _, _) => told.Add(moment);
            CampThing tower = c.Setting.Tower!.Value;
            // Ten tiles west of it, at the other end of the clearing. (First in the rock north of it, where nobody can see them, until only whoever is up there is on their feet.)
            s.Generation.EnsureAround((c.X + 9) * TS, (c.Y - 9) * TS);
            for (int k = 0; k < 6; k++)
            {
                s.Player.StandAt((c.X + 9) * TS, (c.Y - 9) * TS);
                s.Step();
            }
            foreach (Mob mob in Of(s, c).Where(m => !m.Perched && !m.Inside)) s.Mobs.LetGo(mob);
            double x = (c.X + tower.X + 1 - 10) * TS, y = (c.Y + tower.Y - 1.4) * TS;
            Mob up = Of(s, c).First(m => m.Perched);
            for (int k = 0; k < 60; k++)
            {
                s.Player.StandAt(x, y);
                s.Player.Health = s.Player.MaxHealth;
                s.Step();
            }
            Check.That(up.State != MobState.Idle == seen, $"At {hour} o'clock whoever is up there {(seen ? "sees" : "does not see")} them ten tiles off.");
            if (seen) continue;
            // An arrow takes them down, and nobody wakes for it.
            s.Fighting.Land(up, new Hit(999, 0, 0, s.Player, Flies: true));
            for (int k = 0; k < 90; k++)
            {
                s.Player.StandAt(x, y);
                s.Step();
            }
            Check.That(!up.Alive && told.Contains(CampMoment.Tumbles) && !told.Contains(CampMoment.Notices) && Of(s, c).Count(m => m.Inside) >= 5, $"Down they come, and the others sleep on: {string.Join(" ", told)}.");
        }
    }

    [Test]
    public static void TheChiefsKeyOpensTheirChest()
    {
        GameSession s = Begun(3);
        Hours(s, 12);
        Camp c = Aged(s, 7);
        Goes(s, c, 0.5, 0.5);
        Mob chief = Of(s, c).First(m => m.Kind.Id == Creatures.GoblinChief);
        Check.That(chief.Inside, "By day too the chief is in its hut.");
        foreach (Mob mob in Of(s, c).Where(m => m != chief)) mob.Health = 0;
        CampThing hut = c.Setting.Homes[2];
        s.Player.StandAt((c.X + hut.X + 1) * TS, (c.Y + hut.Y + 2.4) * TS);
        s.Digging.Strike(c.X + hut.X, c.Y + hut.Y, 1000);
        for (int k = 0; k < 4; k++) s.Step();
        Check.That(!chief.Inside, "Without it, it is out.");
        s.Fighting.Land(chief, new Hit(9999, 0, 0, s.Player));
        for (int k = 0; k < 4; k++) s.Step();
        Check.That(s.Drops.All.Any(d => d.Item == Items.GoblinKey), "It had the key about it.");
        int x = c.X + c.Setting.Chest.X, y = c.Y + c.Setting.Chest.Y;
        var notes = new List<string>();
        s.Noted += n => notes.Add(n.Text);
        s.Player.StandAt((x + 1) * TS, (y + 1.5) * TS);
        for (int k = 0; k < 30; k++) s.Step();
        void Opens()
        {
            s.Input = new PlayerInput { InteractPressed = true, AimX = (x + 1) * TS, AimY = (y + 0.5) * TS };
            s.Step();
            s.Input = new PlayerInput { AimX = (x + 1) * TS, AimY = (y + 0.5) * TS };
            for (int k = 0; k < 60; k++) s.Step();
        }
        s.Player.Bag.TakeOut(Items.GoblinKey, 9, 0);
        Opens();
        Check.That(notes.Any(n => n.Contains("chief")) && Chests.IsUnopened(s.World, x, y), $"Without it the chest stays shut, and says why: {string.Join(" | ", notes)}");
        s.Player.Bag.Add(Items.GoblinKey, 1);
        Opens();
        Check.That(!Chests.IsUnopened(s.World, x, y) && s.Player.Bag.CountInSlots(Items.GoblinKey) == 0, "With it, it opens, and the key is used up.");
    }

    [Test]
    public static void AClearingGoesFromOneFolkToAnother()
    {
        GameSession s = Begun(3);
        Hours(s, 12);
        Camp c = s.Camps.All.First(k => k.Land == CampLand.Moss);
        (c.Folk, c.Since, c.Stage) = (CampFolk.Ravens, s.Tavern.Hours - 24 * 7, 0);
        Goes(s, c, 0.5, 0.5);
        Check.Equal(Tiles.RavenTent, s.World.GetTile(TileLayer.Object, c.X + c.Setting.Homes[0].X, c.Y + c.Setting.Homes[0].Y), "The raven thieves live here.");
        int before = s.Camps.All.Count(k => k.Lived && k.Folk == CampFolk.Ravens);
        foreach (CampThing tent in c.Setting.Homes) Breaks(s, c, tent);
        for (int k = 0; k < 70; k++) s.Step();
        Check.That(!c.Lived, "Until their tents are down.");
        Away(s);
        s.Commands.Run("/time 1d");
        for (int k = 0; k < 130; k++) s.Step();
        Check.Equal(before, s.Camps.All.Count(k => k.Lived && k.Folk == CampFolk.Ravens), "A day later as many of them live somewhere as before.");
        (c.Folk, c.Since, c.Beaten, c.Stage) = (CampFolk.Goblins, s.Tavern.Hours - 24 * 7, null, 0);
        Goes(s, c, 0.5, 0.5);
        foreach (CampThing thing in c.Setting.Things)
            Check.Equal(Tiles.Named(thing.Tile)!.Id, s.World.GetTile(TileLayer.Object, c.X + thing.X, c.Y + thing.Y), $"Goblins have moved in: {thing.Tile} is at {thing.X}, {thing.Y}.");
        for (int y = 0; y < c.Layout.High; y++)
            for (int x = 0; x < c.Layout.Wide; x++)
                Check.That(s.World.GetTile(TileLayer.Object, c.X + x, c.Y + y) is not (Tiles.Palisade or Tiles.CampBell or Tiles.RavenBanner or Tiles.CampGate), $"What the others left has gone: {x}, {y}.");
    }

    [Test]
    public static void ItIsSavedAsItStands()
    {
        SavedOn.Ends("A goblin camp asleep", 3, s =>
        {
            s.Step();
            Hours(s, 1);
            Camp c = Aged(s, 7);
            Goes(s, c, 0.5, 0.5);
            for (int k = 0; k < 20; k++) s.Step();
            Check.That(Of(s, c).Count(m => m.Inside) >= 6 && Of(s, c).Any(m => m.Perched), "They are in their huts, and one is up in the tower.");
        }, (s, k) => s.Player.Health = s.Player.MaxHealth, 300);
        SavedOn.Ends("A goblin camp in the middle of an alarm", 3, s =>
        {
            s.Step();
            Hours(s, 1);
            Camp c = Aged(s, 7, shape: 0);
            Goes(s, c, 3.5, 7.5);
            for (int k = 0; k < 60; k++) s.Step();
            Check.That(c.Rings > 0 && Of(s, c).Any(m => m.Inside), "It is loud, and some are still inside.");
        }, (s, k) => s.Player.Health = s.Player.MaxHealth, 400);
    }

    [Test]
    public static void HowHardOneIs()
    {
        // For the owner, and whoever changes a number: SANDBOX_MEASURE=1 tools/check.sh GoblinCampTests.
        if (Environment.GetEnvironmentVariable("SANDBOX_MEASURE") != "1") return;
        Console.WriteLine("  a goblin camp by its stage and land, by day, against somebody with a sword of a metal and all its armour: seconds, and hearts it costs of ten (a careful one, a careless one)");
        foreach (CampLand land in new[] { CampLand.Moss, CampLand.Ash })
            foreach ((double days, int stage) in new[] { (0.5, 1), (3.0, 2), (7.0, 3) })
                foreach (string metal in new[] { "stone", "copper", "bronze", "iron" })
                {
                    var told = new List<string>();
                    foreach (double notices in new[] { 0.2, 0.75 })
                    {
                        var all = Enumerable.Range(1, 4).Select(seed =>
                        {
                            GameSession s = Begun(seed);
                            Hours(s, 12);
                            return CampTests.Fought(s, Aged(s, days, land), metal, notices);
                        }).ToList();
                        told.Add($"{all.Average(f => f.Seconds),5:0} s {all.Average(f => f.Hearts),5:0.0} hearts{(all.Sum(f => f.Left) > 0 ? $" ({all.Sum(f => f.Left)} left)" : "")}");
                    }
                    Console.WriteLine($"  {land}, stage {stage}, {metal,-7} {string.Join("   ", told)}");
                }
    }
}
