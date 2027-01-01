// Critters come (decision 0074): the spawn director keeps two purses, one for critters and one for every other
// creature, and a line's crowd counts only its own sort; once a beat, if its tries in the band brought nothing, it aims
// one try at the ground of a natural place near, found in the census, so that a player walking in finds the place
// alive. The draws are the state's alone. On worlds made by hand, and on seed 1's first area.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class CritterSpawnTests
{
    const int TS = World.TS;

    // The game's critter lines alone, with no wait, so that a walk need not stand through two minutes first: what is
    // measured is how often the game's own rolls, groups and crowds bring critters to a place walked into. (The cave's
    // lines are left out, so that no mossback comes for the player on the way.)
    // The critters' lines these tests play: the grove's motewings, the mudhops, and of the meadow's animals (decision
    // 0083) its commonest, the butterfly, which took the motewing's place there. Where a message says motewings at a
    // meadow, it is butterflies now.
    static readonly WorldTables CrittersOnly = WorldTables.Game with { Spawns = [.. Spawns.All.Where(r => r.Creature is "motewing" or "mudhop" or "butterfly").Select(r => r with { After = 0 })] };

    // A cave floor of earth, 200 by 64: a pond at the west end, a meadow at the east, each a band of its own ground round
    // what is under the sky or the water. The player's row is 32; the pond's silt ends at x = 32 and the meadow's grass
    // begins at x = 152, each 60 tiles from x = 92.
    const int Row = 32, Start = 92, PondEdge = 32, MeadowEdge = 152, MeadowSky = 154;

    static TextMap Places()
    {
        var rows = new string[64];
        for (int y = 0; y < 64; y++)
        {
            var row = new char[200];
            for (int x = 0; x < 200; x++)
            {
                char c = '.';
                // The pond: water 12 by 6, silt two tiles round it.
                if (x >= 16 && x <= PondEdge && y >= 27 && y <= 36) c = x >= 18 && x <= 30 && y >= 29 && y <= 34 ? '~' : '_';
                // The meadow: sky grass 42 by 24, grass two tiles round it.
                if (x >= MeadowEdge && x <= 197 && y >= 18 && y <= 45) c = x >= MeadowSky && x <= 195 && y >= 20 && y <= 43 ? '^' : '"';
                row[x] = c;
            }
            rows[y] = new string(row);
        }
        return new TextMap(rows);
    }

    static (int X, int Y) TileOf(Body body) => (Num.FloorToInt(body.X / TS), Num.FloorToInt(body.Y / TS));

    // What a window shows round the player, in tiles each way: a window of 1920 by 1080 at the scale that fits it
    // (Camera.ScaleFor: 4) shows 480 by 270 art pixels, 30 tiles across and 17 down. A smaller window shows less.
    const int ViewAcross = 15, ViewDown = 8;

    // The creatures of a kind a window shows round the player.
    static int InView(GameSession s, ushort creature)
    {
        (int px, int py) = TileOf(s.Player.Body);
        return s.Mobs.All.Count(m => m.Kind.Id == creature && Math.Abs(TileOf(m.Body).X - px) <= ViewAcross && Math.Abs(TileOf(m.Body).Y - py) <= ViewDown);
    }

    [Test]
    public static void AWalkInFindsAPlaceAlive()
    {
        // For each of 200 lucks, the player walks in from 60 tiles off: east into the meadow and across to its middle, and
        // west to the pond until standing on its silt. The place is found alive if a window shows one of its critters on
        // the way in: from the first sky grass to the meadow's middle, or on arriving at the pond.
        TextMap map = Places();
        int meadowFound = 0, pondFound = 0, aimed = 0, beats = 0;
        double meadowSeen = 0, pondSeen = 0;
        const int Lucks = 200, MeadowMiddle = (MeadowSky + 195) / 2;
        for (int luck = 1; luck <= Lucks; luck++)
        {
            // East: the most a window shows at any tick from the first sky tile to the middle.
            var east = new Play(map, luck, CrittersOnly).Spawning().Stand(Start + 0.5, Row + 0.5).Walk(1, 0);
            GameSession s = east.Session;
            int most = 0;
            bool arrived = east.StepUntil(() =>
            {
                if (TileOf(s.Player.Body).X >= MeadowSky) most = Math.Max(most, InView(s, Creatures.Butterfly));
                return TileOf(s.Player.Body).X >= MeadowMiddle;
            }, 40);
            Check.That(arrived, $"The walk east arrives at the meadow's middle (luck {luck}).");
            Check.Equal(0, s.Mobs.All.Count(m => m.Kind.Id == Creatures.Mudhop), "Only the place walked to has its critters.");
            if (most > 0) meadowFound++;
            meadowSeen += most;
            aimed += s.Spawning.Aimed;
            beats += (int)(s.TickNo / Spawning.Every);

            // West: what a window shows on arriving at the pond's bank.
            var west = new Play(map, luck, CrittersOnly).Spawning().Stand(Start + 0.5, Row + 0.5).Walk(-1, 0);
            s = west.Session;
            Check.That(west.StepUntil(() => TileOf(s.Player.Body).X <= PondEdge, 30), $"The walk west arrives at the pond (luck {luck}).");
            Check.Equal(0, s.Mobs.All.Count(m => m.Kind.Id == Creatures.Motewing), "Only the place walked to has its critters.");
            int hops = InView(s, Creatures.Mudhop);
            if (hops > 0) pondFound++;
            pondSeen += hops;
            aimed += s.Spawning.Aimed;
            beats += (int)(s.TickNo / Spawning.Every);
        }
        Console.WriteLine($"  critters: walking in from 60 tiles, a window showed motewings on the way to the meadow's middle {meadowFound} times in {Lucks} " +
            $"({meadowSeen / Lucks:0.0} at most at once on the mean), mudhops on arriving at the pond {pondFound} times ({pondSeen / Lucks:0.0}); {aimed} tries aimed in {beats} beats");
        Check.That(meadowFound * 4 >= Lucks * 3, $"At least three walks in four find the meadow alive ({meadowFound} of {Lucks}).");
        Check.That(pondFound * 2 >= Lucks, $"At least one walk in two finds the pond alive ({pondFound} of {Lucks}).");
    }

    // A cave of stone, 120 by 120, the player at its middle: a field of earth to the east, a meadow to the west and a grove
    // to the north, each in the band and more than 16 tiles from the others, so that each is felt as itself; a pocket of
    // stone to the south, in the band, for creatures that stand by.
    static TextMap Purses()
    {
        var rows = new string[120];
        for (int y = 0; y < 120; y++)
        {
            var row = new char[120];
            for (int x = 0; x < 120; x++)
            {
                char c = ',';
                if (x >= 92 && x <= 102 && y >= 50 && y <= 70) c = '.';
                if (x >= 16 && x <= 30 && y >= 48 && y <= 72) c = x >= 18 && x <= 28 && y >= 50 && y <= 70 ? '^' : '"';
                if (x >= 48 && x <= 72 && y >= 14 && y <= 30) c = x >= 50 && x <= 70 && y >= 16 && y <= 28 ? '\'' : '"';
                if ((x, y) == (60, 60)) c = '@';
                row[x] = c;
            }
            rows[y] = new string(row);
        }
        return new TextMap(rows);
    }

    // A mossback on the field of earth in groups of five, its cap and crowd out of the way, and the game's critter lines.
    static WorldTables PurseTables(int crowd = 8) => WorldTables.Game with
    {
        Spawns =
        [
            new() { Creature = "mossback", Biome = "", On = ["earth-ground"], GroupLeast = 5, GroupMost = 5, OneIn = 1, Cap = 20, Crowd = crowd },
            .. CrittersOnly.Spawns,
        ],
    };

    // Steps until a creature of the kind comes of itself, at most for some seconds; gives back those that came on that
    // tick. The player is kept whole, so that the mossbacks that come do not end the test.
    static List<Mob> Until(Play play, ushort creature, double seconds)
    {
        GameSession s = play.Session;
        for (int t = 0; t < seconds / GameSession.Tick; t++)
        {
            s.Player.Health = s.Player.MaxHealth;
            int next = s.Mobs.NextId;
            s.Step();
            List<Mob> came = [.. s.Mobs.All.Where(m => m.Id >= next && m.Kind.Id == creature)];
            if (came.Count > 0) return came;
        }
        return [];
    }

    // True if a creature of the kind comes of itself where the biome is felt, within ten minutes.
    static bool CameTo(Play play, ushort creature, string biome)
    {
        int felt = play.Session.Rules.IndexOf(biome);
        for (int tries = 0; tries < 10; tries++)
            if (Until(play, creature, 60).Any(m => play.Session.Felt.At(TileOf(m.Body).X, TileOf(m.Body).Y) == felt)) return true;
        return false;
    }

    [Test]
    public static void CrittersAndCreaturesHaveAPurseEach()
    {
        // The critters' purse full, and eight roaming cinderbacks in the pocket to the south: mossbacks still come, in a
        // group cut to the two the other purse has room for.
        var full = new Play(Purses(), tables: PurseTables()).Spawning();
        for (int i = 0; i < Spawning.MostCritters; i++) full.Spawn(Creatures.Motewing, 19.5 + i % 4 * 3, 52.5 + i / 4 * 5, roaming: true);
        for (int i = 0; i < 8; i++) full.Spawn(Creatures.Cinderback, 50.5 + i * 3, 100.5, roaming: true);
        List<Mob> group = Until(full, Creatures.Mossback, 60);
        Check.Equal(2, group.Count, "With the critters' purse full, mossbacks still come, cut to the room their own purse leaves (10 − 8).");
        Check.Equal(Spawning.MostCritters, full.Session.Mobs.All.Count(m => m.Kind.Critter && m.Roaming), "And no critter comes past its purse.");

        // The other purse full: motewings still come, and no mossback.
        var most = new Play(Purses(), tables: PurseTables()).Spawning();
        for (int i = 0; i < Spawning.Most; i++) most.Spawn(Creatures.Cinderback, 40.5 + i * 3, 100.5, roaming: true);
        Check.That(Until(most, Creatures.Butterfly, 60).Count > 0, "With every other creature's purse full, motewings still come.");
        Check.Equal(0, most.Session.Mobs.All.Count(m => m.Kind.Id == Creatures.Mossback), "And no mossback.");

        // Motewings all round the field of earth, standing by, and a mossback's crowd of 2: they are not its crowd.
        var round = new Play(Purses(), tables: PurseTables(crowd: 2)).Spawning();
        for (int i = 0; i < 6; i++) round.Spawn(Creatures.Motewing, 94.5 + i % 2 * 6, 52.5 + i / 2 * 8);
        List<Mob> came = Until(round, Creatures.Mossback, 60);
        Check.That(came.Count > 0, "With motewings all round the field, a mossback whose crowd is 2 still comes.");
        (int cx, int cy) = TileOf(came[0].Body);
        int wings = round.Session.Mobs.All.Count(m => m.Kind.Critter && Math.Max(Math.Abs(TileOf(m.Body).X - cx), Math.Abs(TileOf(m.Body).Y - cy)) <= Spawning.CrowdReach);
        Check.That(wings >= 2, $"It came with {wings} critters within the crowd's reach: they count to no mossback's crowd.");
        // And mossbacks all round the meadow, standing by, are not a motewing's crowd.
        var meadow = new Play(Purses(), tables: PurseTables()).Spawning();
        for (int i = 0; i < 9; i++) meadow.Spawn(Creatures.Mossback, 20.5 + i % 3 * 3, 52.5 + i / 3 * 8);
        Check.That(CameTo(meadow, Creatures.Butterfly, "meadow"), "With mossbacks all round the meadow, motewings still come there.");

        // Eight motewings roaming in the grove, a crowd and more of the grove's own: the meadow's line is not shut, as a
        // cap of six counted by kind across lines would shut it.
        var grove = new Play(Purses(), tables: PurseTables()).Spawning();
        for (int i = 0; i < 8; i++) grove.Spawn(Creatures.Motewing, 52.5 + i * 2, 20.5, roaming: true);
        Check.That(CameTo(grove, Creatures.Butterfly, "meadow"), "With eight motewings in the grove, motewings still come to the meadow.");
        Check.That(grove.Session.Mobs.All.Count(m => m.Kind.Critter && m.Roaming) <= Spawning.MostCritters, "And never past the critters' purse.");
    }

    [Test]
    public static void APlaceTakesNoMoreThanItsShareOfThePurse()
    {
        // Standing by the meadow for five minutes, with the critters' lines and no wait: the motewings there come to the
        // meadow's line's PlaceMost and no more, though the purse has room for twelve (review 1).
        int most = Spawns.All.First(r => r.Biome == "meadow" && r.Creature == "butterfly").PlaceMost;
        Check.That(most is > 0 and < Spawning.MostCritters, $"A meadow keeps fewer than the whole purse ({most}).");
        var play = new Play(Places(), 5, CrittersOnly).Spawning().Stand(MeadowEdge - 36 + 0.5, Row + 0.5);
        GameSession s = play.Session;
        int highest = 0;
        for (int t = 0; t < 5 * 3600; t++)
        {
            s.Step();
            int wings = s.Mobs.All.Count(m => m.Roaming && m.Kind.Id == Creatures.Butterfly);
            highest = Math.Max(highest, wings);
            if (wings > most) Check.That(false, $"No more than {most} motewings roam at the meadow ({wings} at tick {t}).");
        }
        Console.WriteLine($"  critters: standing by a meadow five minutes, {highest} motewings at most, of a place's {most} and a purse of {Spawning.MostCritters}");
        Check.Equal(most, highest, "The meadow fills to its share.");

        // A meadow as broad as the game may lay one (review 2, S1): sky grass across all but its ring and a fringe of grass
        // three tiles round it, the player 36 tiles north of its middle, so that the band lies along the whole of it. Its
        // ends are farther apart than any one try's reach but the place's own breadth, and still it keeps its share.
        int breadth = StructureRules.Across(Structures.All.First(k => k.Name == "meadow")), across = breadth - 2, down = 32;
        Check.Equal(breadth, s.SpawnRules.All.First(l => l.Rule.Biome == "meadow").PlaceReach, "A meadow's line counts its wings over the breadth a meadow may be laid.");
        const int Left = 40, Top = 60;
        var rows = new string[Top + down + 18];
        for (int y = 0; y < rows.Length; y++)
            rows[y] = new string([.. Enumerable.Range(0, Left * 2 + across).Select(x =>
                x < Left || x >= Left + across || y < Top || y >= Top + down ? '.' :
                x >= Left + 3 && x < Left + across - 3 && y >= Top + 3 && y < Top + down - 3 ? '^' : '"')]);
        int broadest = 0, westmost = int.MaxValue, eastmost = int.MinValue;
        foreach (int luck in new[] { 1, 2, 3 })
        {
            var broad = new Play(new TextMap(rows), luck, CrittersOnly).Spawning().Stand(Left + across / 2 + 0.5, Top + down / 2 - 36 + 0.5);
            GameSession b = broad.Session;
            for (int t = 0; t < 10 * 3600; t++)
            {
                b.Step();
                int wings = 0;
                foreach (Mob mob in b.Mobs.All)
                {
                    if (!mob.Roaming || mob.Kind.Id != Creatures.Butterfly) continue;
                    wings++;
                    (westmost, eastmost) = (Math.Min(westmost, TileOf(mob.Body).X), Math.Max(eastmost, TileOf(mob.Body).X));
                }
                broadest = Math.Max(broadest, wings);
                if (wings > most) Check.That(false, $"Luck {luck}: no more than {most} motewings roam at a meadow {across} tiles across ({wings} at tick {t}).");
            }
        }
        Console.WriteLine($"  critters: a meadow {across} across, ten minutes in each of three lucks, {broadest} motewings at most, seen from x {westmost} to {eastmost}");
        Check.Equal(most, broadest, "The broad meadow fills to its share.");
        Check.That(eastmost - westmost > 30, $"Its wings come all along it ({westmost} to {eastmost}), farther apart than half a meadow's breadth.");
        string? refused = null;
        try { _ = new SpawnRules(WorldTables.Game with { Spawns = [Spawns.All.First(r => r.Biome == "meadow" && r.Creature == "butterfly") with { PlaceMost = 17 }] }, new BiomeRules(WorldTables.Game)); }
        catch (InvalidOperationException e) { refused = e.Message; }
        Check.That(refused?.Contains("round a place", StringComparison.Ordinal) == true, $"A place's share over its cap is refused: {refused}");
    }

    [Test]
    public static void TheTryAtAPlaceDrawsByTheStateAlone()
    {
        // The same world, walked to the meadow twice with the same luck: the same draws, the same critters.
        GameSession Walk()
        {
            var play = new Play(Places(), 7, CrittersOnly).Spawning().Stand(Start + 0.5, Row + 0.5).Walk(1, 0);
            play.Step(20);
            return play.Session;
        }
        GameSession a = Walk(), b = Walk();
        Check.That(a.Spawning.Aimed > 0 && a.Mobs.All.Count > 0, $"The walk aimed tries ({a.Spawning.Aimed}) and critters came ({a.Mobs.All.Count}).");
        Check.Equal(a.Hash(), b.Hash(), "Played twice, the same world draws the same and brings the same.");

        // With no place within the chunks of the band's square, a beat draws nothing for one: only the critters' lines, the
        // meadow 57 tiles off and the pond 63, each in a chunk past the square.
        var far = new Play(Places(), 3, CrittersOnly).Spawning().Stand(Start + 3.5, Row + 0.5);
        uint random = far.Session.Random.State;
        far.Step(30);
        Check.Equal(random, far.Session.Random.State, "With no place near, the beats draw nothing.");
        Check.Equal(0, far.Session.Spawning.Aimed, "And aim nothing.");
        far.Stand(MeadowEdge - 40 + 0.5, Row + 0.5);
        Check.That(far.StepUntil(() => far.Session.Spawning.Aimed > 0, 2), "Forty tiles off, a beat aims at the meadow.");

        // In the first two minutes, the game's own lines draw nothing, a place in the band or not.
        var calm = new Play(Places()).Spawning().Stand(MeadowEdge - 36 + 0.5, Row + 0.5);
        random = calm.Session.Random.State;
        calm.Step(119);
        Check.Equal(random, calm.Session.Random.State, "In the first two minutes, with a meadow in the band, the director draws nothing.");
        Check.That(calm.Session.Spawning.Tried == 0 && calm.Session.Spawning.Aimed == 0, "And tries nothing, aimed or not.");
        Check.That(calm.StepUntil(() => calm.Session.Spawning.Aimed > 0, 10), "Past two minutes, it aims at the meadow.");

        // Seed 1's first area, by its pond, played straight through and saved and opened between: the same, and each beat
        // tries at most three places and one aimed, and floods at most once.
        WorldTables eager = WorldTables.Game with { Spawns = [.. Spawns.All.Select(r => r with { After = 0 })] };
        const int Ticks = 2400, SaveAt = 1200;
        void StandByThePond(GameSession s)
        {
            Plan plan = s.Generation.Plan!;
            Laid pond = plan.PlacedIn(-120, -120, 120, 120).First(l => l.Kind == plan.Structures.IndexOf("pond"));
            s.Player.StandAt((pond.Go.X + 36 + 0.5) * TS, (pond.Go.Y + 0.5) * TS);
        }
        void Beats(GameSession s, int ticks)
        {
            for (int t = 0; t < ticks; t++)
            {
                int tried = s.Spawning.Tried, aimed = s.Spawning.Aimed, flooded = s.Spawning.Flooded;
                s.Player.Health = s.Player.MaxHealth;
                s.Step();
                if (s.Spawning.Tried - tried > Spawning.Tries || s.Spawning.Aimed - aimed > 1 || s.Spawning.Flooded - flooded > 1)
                    Check.That(false, $"A beat tries at most {Spawning.Tries} places and one aimed, and floods at most once (tick {s.TickNo}).");
            }
        }
        GameSession straight = NewGame.Start(1, tables: eager);
        StandByThePond(straight);
        Beats(straight, Ticks);
        Check.That(straight.Spawning.Aimed > 0 && straight.Mobs.All.Any(m => m.Kind.Id == Creatures.Mudhop),
            $"By seed 1's pond, tries are aimed ({straight.Spawning.Aimed}) and mudhops come.");

        using var temp = new TempFolder("critter-spawn");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w", tables: eager);
        StandByThePond(first.Session);
        Beats(first.Session, SaveAt);
        Check.That(first.Saving.SaveNow().Done, "It is saved.");
        first.Dispose();
        using OpenedWorld again = SavedGame.Open(storage, "w", 2, eager);
        Beats(again.Session, Ticks - SaveAt);
        Check.Equal(straight.Hash(), again.Session.Hash(), "Saved, opened and played on, it aims, draws and brings as the world played straight through.");
    }

    // A place of sky grass so wide and high, in earth, with three tiles of grass round it; the player north of its middle.
    static Play Grassy(int wide, int high, WorldTables tables, int luck)
    {
        const int Left = 50, Top = 60;
        var rows = new string[Top + high + 20];
        for (int y = 0; y < rows.Length; y++)
            rows[y] = new string([.. Enumerable.Range(0, Left * 2 + wide).Select(x =>
                x < Left || x >= Left + wide || y < Top || y >= Top + high ? '.' : x >= Left + 3 && x < Left + wide - 3 && y >= Top + 3 && y < Top + high - 3 ? '^' : '"')]);
        return new Play(new TextMap(rows), luck, tables).Spawning().Stand(Left + wide / 2 + 0.5, Top + high / 2 - 34 + 0.5);
    }

    [Test]
    public static void EachOfTheMeadowsLinesBringsItsAnimalAndAGladeHasTheSmallOnesAlone()
    {
        // Every line of the meadow's animals (decision 0083), played alone with no wait by a broad meadow: its animal
        // comes within ten minutes, on sky grass, and never more than its PlaceMost (review 4, S4: a line that cannot
        // bring its animal fails here). Then all the lines together: a broad meadow never holds more than its lines'
        // shares; and a place the size of the first area's glade never has a fox, a fawn, a white rabbit or the leaf
        // creature (review 4, S3).
        // (The living plants, the spiders in flowers, the hare with antlers and the small cloud, which are no animals, have lines of their own there, and tests of their own: decisions 0266, 0268 and 0269. So have insects, all but the butterfly: NetTests.)
        SpawnRule[] lines = [.. Spawns.All.Where(r => r.Biome == "meadow" && (Creatures.Named(r.Creature)! is { Critter: true, Small: false } || r.Creature is "petal-slime" or "butterfly"))];
        Check.Equal(9, lines.Length, "The meadow has nine lines: eight animals, and the petal slime (decision 0114).");
        foreach (SpawnRule line in lines)
        {
            ushort id = Creatures.Named(line.Creature)!.Id;
            Play play = Grassy(48, 30, WorldTables.Game with { Spawns = [line with { After = 0 }] }, 3);
            int most = 0, came = -1;
            for (int t = 0; t < 10 * 3600; t++)
            {
                play.Session.Step();
                int now = play.Session.Mobs.All.Count(m => m.Roaming && m.Kind.Id == id);
                if (now > 0 && came < 0) came = t;
                most = Math.Max(most, now);
            }
            Check.That(came >= 0, $"The line of the {line.Creature} brings one to a broad meadow within ten minutes.");
            Check.That(most <= line.PlaceMost, $"Never more than {line.PlaceMost} of the {line.Creature} at a meadow ({most}).");
        }
        WorldTables all = WorldTables.Game with { Spawns = [.. lines.Select(l => l with { After = 0 })] };
        int share = lines.Sum(l => l.PlaceMost);
        string[] big = ["fox", "turkey", "fawn", "white-rabbit", "leaf-creature", "petal-slime"];
        foreach ((string name, int wide, int high) in new[] { ("meadow", 48, 30), ("glade", 22, 17) })
        {
            int most = 0;
            var kinds = new HashSet<string>();
            foreach (int luck in new[] { 1, 2, 3 })
            {
                Play play = Grassy(wide, high, all, luck);
                for (int t = 0; t < 10 * 3600; t++)
                {
                    play.Session.Step();
                    if (t % 60 != 0) continue;
                    most = Math.Max(most, play.Session.Mobs.All.Count(m => m.Roaming));
                    foreach (Mob mob in play.Session.Mobs.All) kinds.Add(mob.Kind.Name);
                }
            }
            Console.WriteLine($"  critters: a {name} of {wide} by {high}, ten minutes in each of three lucks: {most} animals at most; {string.Join(", ", kinds.Order())}");
            if (name == "meadow")
            {
                Check.That(most <= share && most <= Spawning.MostCritters, $"A meadow holds its lines' shares at the most ({most} of {share}).");
                Check.That(big.Count(kinds.Contains) >= 3, $"The big animals come to a broad meadow ({string.Join(", ", kinds.Order())}).");
            }
            else
            {
                Check.That(!big.Any(kinds.Contains), $"No fox, fawn, white rabbit or leaf creature comes to a place the size of a glade ({string.Join(", ", kinds.Order())}).");
                Check.That(kinds.Count >= 2 && most <= 8, $"A glade has the small ones, eight at the most ({most}; {string.Join(", ", kinds.Order())}).");
            }
        }
    }
}
