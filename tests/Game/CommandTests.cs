// Tests of the developer's console (Game.Sim's Commands.cs and its parts): reading a line, finding a kind by
// its name, its title or its beginning, and answering a near miss; /give, /spawn, /time and /time pass,
// /find and /help, /go to a biome and back, /felt, each carried out at the start of the next tick and answered with
// a note.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class CommandTests
{
    const int TS = World.TS;

    static Play Room() => new Play(new TextMap(
        "################",
        "#..............#",
        "#..............#",
        "#......@.......#",
        "#..............#",
        "#..............#",
        "################")).AimAt(12.5, 3.5);

    [Test]
    public static void ALineIsReadIntoACommandANameAndACount()
    {
        Play play = Room();
        Note given = play.Command("/give wooden pick 2");
        Check.That(given.Kind == NoteKind.Reply && play.Player.Bag.CountOf(Items.WoodPick) == 2, $"A name of two words and a count: {given.Text}");
        Check.Equal("Gave 2 wooden picks.", given.Text, "And it says what it gave, in words.");
        Check.Equal("Gave 1 torch.", play.Command("/give Torch").Text, "By its title, in any case, and one if no count is given.");
        Check.Equal("Gave 3 moss.", play.Command("/GIVE moss 3").Text, "The command in any case, and a word that has no plural.");
        Check.Equal("Gave 5 wooden swords.", play.Command("/give wood-sword 5").Text, "By its name with its dash.");
        Check.Equal("Gave 1 wooden bow.", play.Command("/give wooden b").Text, "By the beginning of one title alone.");
        Check.Equal("Gave 4 earth.", play.Command("   /give   earth   4  ").Text, "Spaces about the words do not matter.");

        int carried = Carried(play.Player.Bag);
        Note wooden = play.Command("/give wood-");
        Check.Equal(NoteKind.Refused, wooden.Kind, "A beginning that fits more than one kind is refused.");
        Check.Equal("'wood-' could be wood-pick, wood-sword or wood-bow.", wooden.Text, "And it names each it could be, to choose from.");
        Check.Equal("'moss-' could be moss-hood, moss-tunic, moss-leggings, moss-tench, moss-bed or moss-back.", play.Command("/give moss-").Text,
            "The kinds a beginning fits are named by what can be typed, in the table's order.");
        Check.Equal(carried, Carried(play.Player.Bag), "Nothing was given by a name that fit several.");
        Check.Equal("Gave 1 wood.", play.Command("/give wood").Text, "A name that is a kind's own is that kind, though it begins others too.");
        Check.Equal("There is no item 'stne'. Did you mean stone?", play.Command("/give stne").Text, "A near miss is answered with the name nearest.");
        Check.Equal("Ask for 1 to 999 items at a time.", play.Command("/give earth 1000").Text, "A count past the most is refused.");
        Check.Equal("Ask for 1 to 999 items at a time.", play.Command("/give earth 0").Text, "So is none.");
        Check.Equal("Ask for 1 to 999 items at a time.", play.Command("/give earth 99999999999").Text, "And a count too long to read.");
        Check.Equal(NoteKind.Refused, play.Command("/give").Kind, "Nothing to give is refused.");
        Check.Equal("A command begins with a /. /help lists them.", play.Command("give earth").Text, "A line without its / is no command.");
        Check.Equal("Type a command after the /. /help lists them.", play.Command("/").Text, "Nor is a / alone.");
        Check.Equal("There is no command /gve. Did you mean /give? /help lists them.", play.Command("/gve stone").Text, "An unknown command is refused with the nearest.");
        Check.Equal("There is no command /dance. /help lists them.", play.Command("/dance").Text, "One near none is refused without a guess.");
    }

    [Test]
    public static void GiveFillsTheBagAndLeavesTheRestAtTheFeet()
    {
        Play play = Room();
        for (int i = 0; i < Bag.Slots - 1; i++) play.Player.Bag.Put(i, new ItemStack(Items.Moss, 99));
        Note note = play.Command("/give stone 150");
        Check.Equal("Gave 150 stone: 51 lie at your feet.", note.Text, "What fits goes into the bag, and the answer says what did not.");
        Check.Equal(99, play.Player.Bag.CountOf(Items.Stone), "The last slot is full of it.");
        Drop drop = play.Session.Drops.All.Single();
        Check.That(drop.Item == Items.Stone && drop.Count == 51, "The rest is one drop.");
        Check.That(Math.Abs(drop.Body.X - play.Player.Body.X) < 1e-9 && Math.Abs(drop.Body.Y - play.Player.Body.Y) < 1e-9, "Lying where the player stands, with nothing left to chance.");
        Check.Equal("Gave 1 stone: 1 lies at your feet.", play.Command("/give stone").Text, "One that does not fit lies there too.");
    }

    [Test]
    public static void SpawnBringsCreaturesNearTheAimAndNeverUnderThePlayer()
    {
        Play play = Room();
        Note note = play.Command("/spawn mossback 3");
        Check.Equal("Spawned 3 mossbacks.", note.Text, "It says how many it brought.");
        List<Mob> mobs = [.. play.Session.Mobs.All];
        Check.Equal(3, mobs.Count, "Three are in the world.");
        int px = (int)(play.Player.Body.X / TS), py = (int)(play.Player.Body.Y / TS);
        foreach (Mob mob in mobs)
        {
            int mx = (int)(mob.Body.X / TS), my = (int)(mob.Body.Y / TS);
            int d2 = (mx - px) * (mx - px) + (my - py) * (my - py);
            Check.That(d2 >= Commands.SpawnNearest * Commands.SpawnNearest && d2 <= Commands.SpawnFarthest * Commands.SpawnFarthest, $"Each is two to eight tiles from the player: ({mx}, {my}).");
            Check.That(play.World.IsOpen(mx, my), "On open ground.");
        }
        Check.That(Math.Abs(mobs[0].Body.X - 12.5 * TS) < 2 && Math.Abs(mobs[0].Body.Y - 3.5 * TS) < 2, "The first is on the tile aimed at, or making room for the next beside it.");
        Check.That(mobs.Select(m => (m.Body.X, m.Body.Y)).Distinct().Count() == 3, "Each on a tile of its own.");

        Play again = Room();
        again.Command("/spawn mossback 3");
        Check.That(again.Session.Mobs.All.Select(m => (m.Body.X, m.Body.Y)).SequenceEqual(mobs.Select(m => (m.Body.X, m.Body.Y))), "The same line in the same place spawns the same, with no chance drawn.");

        Check.Equal("Ask for 1 to 20 creatures at a time.", play.Command("/spawn mossback 21").Text, "More than twenty at once is refused.");
        Check.Equal(NoteKind.Refused, play.Command("/spawn dragon").Kind, "A creature there is not is refused.");

        var tight = new Play(new TextMap("#######", "#..@..#", "#######")).AimAt(5.5, 1.5);
        Check.Equal("Spawned 2 mossbacks: there was no room for more.", tight.Command("/spawn mossback 5").Text, "In a tunnel, only where there is open ground two tiles off.");
        var none = new Play(new TextMap("#####", "#.@.#", "#####"));
        Check.Equal("There is no open ground near you to spawn on.", none.Command("/spawn mossback").Text, "And with none, it is refused.");
    }

    [Test]
    public static void TimeSaysTheClockAndLetsTimePass()
    {
        Play play = Room();
        play.Step(83.5);
        Check.Equal("Played 1:23 (5,011 ticks). It is 11:05 on day 1.", play.Command("/time").Text, "It says how long the world has been played, and the ticks, counting the tick that carried it out.");

        play.Walk(1, 0);
        Check.Equal("2 seconds pass.", play.Command("/time pass 2s").Text, "Time asked to pass says so.");
        double x = play.Player.Body.X;
        play.Step(1.9);
        Check.That(Math.Abs(play.Player.Body.X - x) < 0.5, "While it passes, the player stands still though they walk.");
        play.Step(0.2);
        Check.That(play.Session.Passing == 0, "Then it is over.");
        double after = play.Player.Body.X;
        play.Step(0.3);
        Check.That(play.Player.Body.X > after + 4, "And the player walks again.");

        Check.Equal("1 minute passes.", play.Command("/time pass 1m").Text, "In minutes.");
        Check.Near(60 - GameSession.Tick, play.Session.Passing, 1e-9, "As seconds still to pass: the tick that carried it out was the first of them.");
        Check.Equal("90 seconds pass.", play.Command("/time pass 90").Text, "Seconds with no unit; a new span replaces what was left.");
        Check.Equal(NoteKind.Refused, play.Command("/time pass 11m").Kind, "More than ten minutes is refused.");
        Check.Equal(NoteKind.Refused, play.Command("/time pass soon").Kind, "So is what is not a span.");
        Check.Equal(NoteKind.Refused, play.Command("/time fly").Kind, "And anything else after /time.");
    }

    [Test]
    public static void FindSaysWhereTheNearestIs()
    {
        var play = new Play(new TextMap(
            "##########",
            "#........#",
            "#..@.....#",
            "#........#",
            "##########"));
        play.World.SetTile(TileLayer.Object, 7, 1, Tiles.Torch);
        play.World.SetTile(TileLayer.Object, 1, 3, Tiles.Torch);
        Note torch = play.Command("/find torch");
        Check.That(torch.Kind == NoteKind.Found && (torch.X, torch.Y) == (1, 3), $"The nearest of a kind of tile: {torch.Text}");
        Check.Equal("The nearest torch is 2 tiles west and 1 south, at (1, 3).", torch.Text, "The way is said in tiles and where it is.");

        Mob mob = play.Spawn(Creatures.Mossback, 8.5, 3.5);
        Note found = play.Command("/find mossback");
        Check.That(found.Kind == NoteKind.Found && (found.X, found.Y) == ((int)(mob.Body.X / TS), (int)(mob.Body.Y / TS)), $"A creature: {found.Text}");
        play.Session.Drops.Spawn(Items.Moss, 2, 5.5 * TS, 1.5 * TS);
        Note moss = play.Command("/find moss");
        Check.Equal((5, 1), (moss.X, moss.Y), "An item lying on the ground.");
        Check.Equal("The nearest stone wall is 2 tiles north, at (3, 0).", play.Command("/find stone wall").Text, "A tile by its title of two words; of two as near, the one further north.");
        Check.Equal("The start is where you stand, at (3, 2).", play.Command("/find start").Text, "The start, where the player wakes.");
        Check.Equal("This cave has no chambers: it was not made from a plan.", play.Command("/find chamber").Text, "A world written by hand has no chambers.");
        Check.Equal("There is no earth wall in the cave about you.", play.Command("/find earth wall").Text, "What is not there is said plainly.");
        Check.Equal(NoteKind.Refused, play.Command("/find nothing-at-all").Kind, "A name of nothing is refused.");

        GameSession game = NewGame.Start(1);
        var notes = new List<Note>();
        game.Noted += notes.Add;
        game.Orders.Add(Order.Command("/find chamber"));
        game.Step();
        Check.That(notes.Count == 1 && notes[0].Kind == NoteKind.Found, $"A world of a plan finds its nearest chamber: {notes.FirstOrDefault().Text}");
        Chamber nearest = game.Generation.Plan!.Chambers.OrderBy(c => c.X * c.X + c.Y * c.Y).First();
        Check.Equal((nearest.X, nearest.Y), (notes[0].X, notes[0].Y), "The one nearest the player.");

    }

    [Test]
    public static void HelpListsEveryCommandAndSaysMoreOfOne()
    {
        Play play = Room();
        Note list = play.Command("/help");
        foreach ((string name, _, _) in Commands.All)
            Check.That(list.Text.Contains("/" + name), $"/help names /{name}.");
        foreach ((string name, string usage, string says) in Commands.All)
        {
            Note more = play.Command("/help " + name);
            Check.Equal($"{usage}: {says}", more.Text, $"/help {name} says how it is typed and what it does.");
            Check.That(says.EndsWith('.') && usage.StartsWith("/" + name), $"Each command in the table has a usage and a sentence: {name}.");
        }
        Check.Equal(play.Command("/help give").Text, play.Command("/help /give").Text, "A command asked of with its / is the same.");
        Check.Equal(NoteKind.Refused, play.Command("/help gvie").Kind, "Help of a command there is not is refused.");
    }

    [Test]
    public static void ACommandIsCarriedOutAtTheNextTickAndChangesNothingBefore()
    {
        Play play = Room();
        play.Ask(Order.Command("/give earth 9"));
        Check.Equal(0, play.Player.Bag.CountOf(Items.Earth), "Asked for, nothing is given yet.");
        Check.Equal(0, play.Notes.Count, "Nor said.");
        play.Session.Step();
        Check.Equal(9, play.Player.Bag.CountOf(Items.Earth), "At the next tick it is.");
    }

    [Test]
    public static void ALineIsCompletedWithWhatItsCommandTakes()
    {
        var plan = new Plan(1);
        string Completed(string line) => string.Join(", ", Commands.Complete(line, plan));
        Check.Equal("/give moss, /give moss-hood, /give moss-tunic, /give moss-leggings, /give mole-die, /give moss-tench, /give moon-ray, /give moon-pearl, /give moon-pendant, /give moonheart, /give moonstone, /give mossy-chest, /give moon-chest, /give moss-bed, /give moonbow, /give moss-back", Completed("/give mo"),
            "After /give, only items: not the mossback, which is a creature.");
        Check.Equal("/spawn mossback, /spawn motewing, /spawn moss-slime, /spawn mouse, /spawn mouse-gold", Completed("/spawn mo"), "After /spawn, only creatures.");
        Check.Equal("/find mossrock-wall, /find moss-sprout, /find moss-clump, /find moss-carpet, /find moss-thicket, /find moss-thicket-low, /find moonheart, /find mossrock-copper-wall, /find mossy-chest, /find moon-chest, /find moss-bed, /find mosaic, /find mossy-tree, /find mossback, /find motewing, /find moss-slime, /find mouse, /find mouse-gold, /find moss, /find moss-hood, /find moss-tunic, /find moss-leggings, /find mole-die, /find moss-tench, /find moon-ray, /find moon-pearl, /find moon-pendant, /find moonstone, /find moonbow, /find moss-back, /find mossdeep, /find mother-lode", Completed("/find mo"),
            "After /find, tiles, creatures, items and biomes.");
        Check.Equal("/go mossdeep, /go mother-lode", Completed("/go mo"), "After /go, the biomes that can be stood in, and the places.");
        Check.Equal("/go strand, /go starwell, /go stone-forest, /go stone-garden, /go stillfire, /go start", Completed("/go st"), "And the start, after the biomes, the places and the border that begin as it does.");
        Check.Equal("/go rimestrand, /go rime-sea, /go rimstone-nook, /go rimstone-pools", Completed("/go rim"), "Not the band of rimstone, which is solid rock, but the rooms there are in a mass of it; and the cold shore.");
        Check.Equal("/go shallows, /go shrine, /go sheepfold", Completed("/go sh"), "The sea's shallows, which are waded, and not its shelf, which is open water.");
        Check.Equal("/go deeprock-nook, /go deeprock-hollow", Completed("/go dee"), "Nor the deep.");
        // The biomes are the session's plan's, from its tables (the review of milestone 12, N3).
        Check.Equal("/go earthy", string.Join(", ", Commands.Complete("/go ea", new Plan(1, TestTables.FourSectors))), "A plan of other tables completes its own biomes.");
        Check.Equal("", string.Join(", ", Commands.Complete("/go mo", new Plan(1, TestTables.FourSectors))), "And not the game's it does not have.");
        Check.Equal("/go start", string.Join(", ", Commands.Complete("/go ", null)), "A cave not made from a plan completes only the start.");
        Check.Equal("/find star-water, /find star-heart, /find star-heart-given, /find star-river, /find star-stone, /find starling, /find starfall, /find stalk-wood, /find starwell, /find start", Completed("/find sta"), "And its own words.");
        Check.Equal("/time pass", Completed("/time p"), "After /time, its one word.");
        Check.Equal("/help give", Completed("/help gi"), "After /help, a command's name.");
        Check.Equal("", Completed("/give stone 5") + Completed("/give stone "), "A count is not completed, nor anything after one.");
        Check.Equal("", Completed("/glow 2") + Completed("/dance m"), "Nor what a command takes no name for, or an unknown command's.");
        Check.Equal("/give, /go, /glow", Completed("/g"), "A command's own name, after the /.");
    }

    // A keeper that keeps in memory, and says some chunks wait on a file that cannot be read just now.
    sealed class Holding(Func<int, int, bool> held) : IChunkKeeper
    {
        readonly KeptAside kept = new();
        public void Attach(GameSession session) => kept.Attach(session);
        public void PutAway(KeptChunk chunk) => kept.PutAway(chunk);
        public KeptChunk? BringBack(int cx, int cy, out bool later) => kept.BringBack(cx, cy, out later);
        public bool WaitsFor(int cx, int cy) => held(cx, cy);
        public ulong Hash() => kept.Hash();
    }

    // Runs a line of the console at once, as the session's orders do, and gives back its answer.
    static Note Run(GameSession s, string line)
    {
        Note? answer = null;
        void Heard(Note note) => answer = note;
        s.Noted += Heard;
        s.Commands.Run(line);
        s.Noted -= Heard;
        return answer ?? throw new InvalidOperationException($"'{line}' was not answered.");
    }

    [Test]
    public static void GoAndFindKnowStructures()
    {
        GameSession s = NewGame.Start(1);
        Plan plan = s.Generation.Plan!;
        uint chance = s.Random.State;
        int shrine = plan.Structures.IndexOf("shrine");
        Laid nearest = plan.Placed.Where(l => l.Kind == shrine).OrderBy(l => (long)l.Go.X * l.Go.X + (long)l.Go.Y * l.Go.Y).First();

        Note found = Run(s, "/find shrine");
        Check.That(found.Kind == NoteKind.Found && (found.X, found.Y) == nearest.Go, $"/find shrine names the nearest shrine, where it stands the player: {found.Text}");
        Check.That(!found.Text.Contains("not as it was made", StringComparison.Ordinal), "As it was made, it says nothing more.");
        Note went = Run(s, "/go shrine");
        Check.That(went.Kind == NoteKind.Reply && went.Text.StartsWith("You are at a shrine", StringComparison.Ordinal), $"/go shrine goes: {went.Text}");
        Check.Equal(nearest.Go, TileOf(s), "It stands the player where the shrine stands them.");

        // Dug into, the shrine is not what the list says, and /find says so: it reads the tiles.
        (int wx, int wy) = Enumerable.Range(0, nearest.Width * nearest.Height).Select(i => (nearest.X + i % nearest.Width, nearest.Y + i / nearest.Width))
            .First(t => nearest.At(t.Item1, t.Item2) is { Wall: not Tiles.None });
        s.World.SetTile(TileLayer.Wall, wx, wy, Tiles.None);
        Note dug = Run(s, "/find shrine");
        Check.That(dug.Text.Contains("It is not as it was made: 1 of its tiles have been dug or built on.", StringComparison.Ordinal), $"Dug into, /find says the shrine is not as it was made: {dug.Text}");

        // A gate, and a barrow of the ring, whose plots are planned to find it.
        Note gate = Run(s, "/go gate");
        Check.That(gate.Kind == NoteKind.Reply && plan.Keys.Any(k => k.Laid.Go == TileOf(s)), $"/go gate stands the player in a gate's hall: {gate.Text}");
        Note barrow = Run(s, "/go barrow");
        Check.Equal(NoteKind.Reply, barrow.Kind, $"/go barrow goes: {barrow.Text}");
        Laid there = plan.PlacedIn(TileOf(s).X - 1, TileOf(s).Y - 1, TileOf(s).X + 1, TileOf(s).Y + 1).Single(l => l.Kind == plan.Structures.IndexOf("barrow"));
        Check.Equal(there.Go, TileOf(s), "It stands the player where a barrow stands them.");
        Check.Equal(plan.Rules.IndexOf("mossdeep"), plan.Map.At(there.Go.X, there.Go.Y).Biome, "In mossdeep.");
        Check.Equal(NoteKind.Refused, Run(s, "/go castle").Kind, "A name of no biome nor structure is refused.");
        Check.Equal(chance, s.Random.State, "None of it drew a chance.");
        Check.That(Commands.Complete("/go sh", plan).Contains("/go shrine") && Commands.Complete("/find war", plan).Contains("/find warren"), "The console completes the plan's structures' names.");
    }

    static (int X, int Y) TileOf(GameSession s) => ((int)Math.Floor(s.Player.Body.X / TS), (int)Math.Floor(s.Player.Body.Y / TS));

    [Test]
    public static void GoTakesThePlayerToTheNearestValley()
    {
        // Decision 0165. From the start, /go valley stands the player in a valley, under the sky, and it is the same place for two games of a seed whatever was asked of the valleys before; it draws no chance.
        foreach (int seed in new[] { 1, 2, 3 })
        {
            GameSession s = NewGame.Start(seed), other = NewGame.Start(seed);
            Plan plan = s.Generation.Plan!;
            uint chance = s.Random.State;
            // (The other game has been asked of the valleys far away first.)
            other.Generation.Plan!.Vales!.At(700, -650);
            Note went = Run(s, "/go valley");
            (int X, int Y) there = TileOf(s);
            Check.That(went.Kind == NoteKind.Reply && went.Text.StartsWith("You are in a valley", StringComparison.Ordinal), $"Seed {seed}: /go valley goes: {went.Text}");
            Check.That(GenTests.InAVale(plan, there.X, there.Y) && Tiles.IsSky[s.World.GetTile(TileLayer.Ground, there.X, there.Y)], $"Seed {seed}: it stands the player in a valley, under its sky, at ({there.X}, {there.Y}).");
            Check.That(plan.Vales!.At(there.X, there.Y).Mid < 3, $"Seed {seed}: by its middle line ({plan.Vales.At(there.X, there.Y).Mid:0.0} tiles from it).");
            Run(other, "/go valley");
            Check.Equal(there, TileOf(other), $"Seed {seed}: and a game asked of far valleys first goes to the same place.");
            Check.Equal(chance, s.Random.State, $"Seed {seed}: it draws no chance.");
        }
        Check.That(Commands.Complete("/go va", new Plan(1)).Contains("/go valley"), "The console completes it.");
        Check.Equal("", string.Join(", ", Commands.Complete("/go va", new Plan(1, TestTables.FourSectors))), "Not in a world of tables with no valleys.");
    }

    [Test]
    public static void GoTakesThePlayerToABiomeAndBack()
    {
        GameSession s = NewGame.Start(1);
        Plan plan = s.Generation.Plan!;
        uint chance = s.Random.State;

        Note went = Run(s, "/go mossdeep");
        (int X, int Y) there = TileOf(s);
        Check.Equal(NoteKind.Reply, went.Kind, $"/go mossdeep goes: {went.Text}");
        Check.Equal(plan.Rules.IndexOf("mossdeep"), plan.Map.At(there.X, there.Y).Biome, $"It stands the player in mossdeep, at ({there.X}, {there.Y}).");
        Check.That((Collision.At(s.World, there.X, there.Y) & Layers.Feet) == 0, "On ground open to feet.");
        int cx = there.X >> 4, cy = there.Y >> 4;
        for (int j = cy - 1; j <= cy + 1; j++)
            for (int i = cx - 1; i <= cx + 1; i++)
                Check.That(s.World.GetChunk(i, j) != null, $"With the chunks round it there at once ({i}, {j}).");
        Check.That(went.Text.Contains("Mossdeep", StringComparison.Ordinal), "And says where.");
        Check.Equal(chance, s.Random.State, "It drew no chance.");
        for (int i = 0; i < 30; i++) s.Step();
        chance = s.Random.State;

        Run(s, "/go start");
        Check.Equal((0, 0), TileOf(s), "/go start comes back to where the player wakes.");
        Check.Equal("Rimstone is solid rock: there is nowhere to stand.", Run(s, "/go rimstone").Text, "A band of solid rock is refused.");
        Check.Equal("The Deep is open water: there is nowhere to stand.", Run(s, "/go deep").Text, "And the sea past its shallows.");
        Check.Equal(NoteKind.Refused, Run(s, "/go nowhere").Kind, "And a name of no biome.");
        Check.Equal("Rimstone is solid rock: there is nowhere to stand.", Run(s, "/go 0 -106").Text, "A place in a band is refused by its biome.");
        Check.Equal("The Deep is open water: there is nowhere to stand.", Run(s, "/go 2000000000 -2000000000").Text, "And a place out at sea, however far.");
        Check.Equal((0, 0), TileOf(s), "None of them moved the player.");

        // A place given in tiles: the nearest open ground of the biome there.
        Note placed = Run(s, $"/go {there.X + 3} {there.Y - 2}");
        Check.Equal(NoteKind.Reply, placed.Kind, $"/go to a place in tiles goes: {placed.Text}");
        Check.Equal(plan.Rules.IndexOf("mossdeep"), plan.Map.At(TileOf(s).X, TileOf(s).Y).Biome, "To ground of the biome the place is in.");
        Check.That(Math.Abs(TileOf(s).X - there.X - 3) <= Commands.GoSeeks && Math.Abs(TileOf(s).Y - there.Y + 2) <= Commands.GoSeeks, $"Near the place ({TileOf(s)}).");
        Check.Equal(chance, s.Random.State, "It drew no chance.");
        Run(s, "/go start");

        // Walled in round where it lands, it is refused, and the player stays; one tile opened, it lands there.
        for (int y = there.Y - GoReach; y <= there.Y + GoReach; y++)
            for (int x = there.X - GoReach; x <= there.X + GoReach; x++)
                s.World.SetTile(TileLayer.Wall, x, y, Tiles.MossrockWall);
        Note walled = Run(s, "/go mossdeep");
        Check.That(walled.Kind == NoteKind.Refused && walled.Text.Contains("nowhere to stand", StringComparison.Ordinal), $"Walled in, /go says there is nowhere to stand: {walled.Text}");
        Check.Equal((0, 0), TileOf(s), "And the player stays where they were.");
        foreach ((int x, int y) in new[] { (there.X + 7, there.Y - 3), (there.X - 2, there.Y + 9) })
        {
            s.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
            s.World.SetTile(TileLayer.Ground, x, y, Tiles.Loam);
            s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
        }
        Run(s, "/go mossdeep");
        Check.Equal((there.X + 7, there.Y - 3), TileOf(s), "With a tile opened in the wall, it lands on the nearest open one the world has, not on what generation made.");
        Check.Equal(chance, s.Random.State, "None of the lines since drew a chance either.");

        // A part of the world that cannot be read just now: refused before anything is made, and nothing changes.
        GameSession held = NewGame.Start(1, new Holding((i, j) => i == cx && j == cy));
        ulong before = held.Hash();
        int made = held.Generation.Made;
        Note waits = Run(held, "/go mossdeep");
        Check.Equal("That part of the world cannot be read just now. Try again in a moment.", waits.Text, "With a region file held, /go is refused.");
        Check.That(held.Hash() == before && held.Generation.Made == made && TileOf(held) == (0, 0), "And nothing changes: no chunk made, the player where they were.");

        GameSession hand = new Play(new TextMap("...", ".@.", "...")).Session;
        Check.Equal(NoteKind.Refused, Run(hand, "/go mossdeep").Kind, "A cave written by hand has no biomes to go to.");
    }

    // How many tiles open to feet can be walked to from a tile, counted to `most` at most: a flood over what
    // `open` says, side by side.
    static int RoomFrom((int X, int Y) from, Func<int, int, bool> open, int most)
    {
        var seen = new HashSet<(int, int)> { from };
        var edge = new Queue<(int X, int Y)>([from]);
        while (edge.Count > 0 && seen.Count < most)
        {
            (int x, int y) = edge.Dequeue();
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                if (open(x + dx, y + dy) && seen.Add((x + dx, y + dy))) edge.Enqueue((x + dx, y + dy));
        }
        return seen.Count;
    }

    [Test]
    public static void GoNeverLandsInAPocketOfRock()
    {
        // Over a hundred seeds, the ground /go asks generation for in each biome of the ring has room to walk:
        // never a pocket sealed by rock and pits, as cinderways' narrow ways can make.
        int least = int.MaxValue;
        for (int seed = 1; seed <= 100; seed++)
        {
            var plan = new Plan(seed);
            bool Open(int x, int y)
            {
                (ushort ground, ushort wall, ushort obj) = ChunkGen.Tile(plan, x, y);
                return ground != Tiles.None && wall == Tiles.None && !Tiles.Of(obj).Blocks;
            }
            foreach (string name in new[] { "mossdeep", "cinderways" })
            {
                int biome = plan.Rules.IndexOf(name);
                (int mx, int my) = plan.Map.MiddleOf(biome);
                (int X, int Y)? ground = ChunkGen.OpenNear(plan, biome, mx, my, Commands.GoSeeks, Commands.GoRoom);
                Check.That(ground != null, $"Seed {seed}: there is open ground with room near the middle of {name}.");
                int room = RoomFrom(ground!.Value, Open, Commands.GoRoom);
                least = Math.Min(least, room);
                if (room < Commands.GoRoom) Check.Fail($"Seed {seed}: /go {name} asks for ground at {ground} with {room} tiles to walk to, fewer than {Commands.GoRoom}.");
            }
        }

        // Played: the seeds whose nearest open ground was a cell of one tile (cinderways, 3 and 32) or three (mossdeep, 33).
        foreach ((int seed, string name) in new[] { (3, "cinderways"), (32, "cinderways"), (33, "mossdeep") })
        {
            GameSession s = NewGame.Start(seed);
            Note went = Run(s, $"/go {name}");
            Check.Equal(NoteKind.Reply, went.Kind, $"Seed {seed}: /go {name} goes: {went.Text}");
            int room = RoomFrom(TileOf(s), (x, y) => (Collision.At(s.World, x, y) & Layers.Feet) == 0, Commands.GoRoom);
            Check.That(room >= Commands.GoRoom, $"Seed {seed}: /go {name} stands the player where {Commands.GoRoom} tiles can be walked to, not in a pocket ({room}).");
        }
    }

    // How far round where /go lands the test walls the world in: as far as /go reads it for a tile to stand on.
    const int GoReach = Commands.GoLands;

    [Test]
    public static void FindNamesTheNearestPlaceOfABiome()
    {
        GameSession s = NewGame.Start(1);
        Plan plan = s.Generation.Plan!;
        Note cinder = Run(s, "/find cinderways");
        Check.Equal(NoteKind.Found, cinder.Kind, $"/find cinderways finds it: {cinder.Text}");
        Check.Equal(plan.Rules.IndexOf("cinderways"), plan.Map.At(cinder.X, cinder.Y).Biome, "Its place is in cinderways.");
        double far = Math.Sqrt((double)cinder.X * cinder.X + (double)cinder.Y * cinder.Y);
        double inner = WorldShape.Zones[1].Outer;
        Check.That(far >= inner - WorldShape.Warp && far <= inner + WorldShape.Warp + 2, $"The nearest is at the ring's inner edge ({far:0.0} tiles out).");
        Check.That(cinder.Text.StartsWith("Cinderways is ", StringComparison.Ordinal) && cinder.Text.EndsWith($"at ({cinder.X}, {cinder.Y}).", StringComparison.Ordinal), $"And says where, in words: {cinder.Text}");
        for (int r = 0; r < (int)far - 2; r += 3)
            for (int b = 0; b < Bearing.Turn; b += 512)
            {
                (int x, int y) = Bearing.Point(b, r);
                if (plan.Map.At(x, y).Biome == plan.Rules.IndexOf("cinderways")) Check.That(false, $"No tile of cinderways is nearer ({x}, {y}).");
            }
        Check.Equal("Clay Hollows is where you stand, at (0, 0).", Run(s, "/find clay hollows").Text, "A biome by its title; the one the player is in, where they stand.");
        Check.That(!Run(s, "/find moss").Text.Contains("Mossdeep", StringComparison.Ordinal), "A name that only begins a biome's is not the biome: moss is still the item.");
        Check.Equal((2 * Generation.Around + 1) * (2 * Generation.Around + 1), s.Generation.Made, "Finding a biome makes nothing.");
    }

    // How many things a bag holds, in all its slots.
    static int Carried(Bag bag)
    {
        int count = 0;
        for (int i = 0; i < Bag.AllSlots; i++) count += bag[i].Count;
        return count;
    }
    [Test]
    public static void FeltSaysWhatIsFeltHereAndDrawsNoChance()
    {
        // Nine chunks of loam with a glowcap in a corner, the player in the middle.
        var rows = new string[48];
        for (int y = 0; y < 48; y++)
            rows[y] = new string([.. Enumerable.Range(0, 48).Select(x => (x, y) == (24, 24) ? '@' : (x, y) == (0, 0) ? 'g' : 'j')]);
        var play = new Play(new TextMap(rows));
        uint random = play.Session.Random.State;
        // (Everybody who comes in that land, each once, in the order of the table.)
        string could = string.Join(", ", Spawns.All.Where(l => l.Biome == "mossdeep").Select(l => Creatures.Named(l.Creature)!.Title).Distinct());
        Check.That(could.Contains("Rattler") && could.Contains("Moss slime") && could.Contains("Goblin"), "The dead, the slimes and the goblins come there.");
        Check.Equal($"Felt here: Mossdeep, 2,311 of 480 (Loam 2,303, Glowcap 1 × 8). Could come: {could}.", play.Command("/felt").Text,
            "/felt says the biome felt where the player stands, its score against what it needs, the tiles counted, and what could come.");
        Check.Equal(random, play.Session.Random.State, "It draws no chance.");
        Check.Equal(NoteKind.Refused, play.Command("/felt here").Kind, "/felt takes nothing after it.");

        var bare = new Play(new TextMap(
            "................",
            ".......@........"));
        Check.Equal("Nothing is felt here, and no map says what it is. Nearest: Clay Hollows, 32 of 900 (Earth 32). Nothing would come here.", bare.Command("/felt").Text,
            "Where nothing is felt it says so, and which biome came nearest.");

        var hands = NewGame.Start(1);
        hands.Orders.Add(Order.Command("/felt"));
        string? said = null;
        hands.Noted += note => said = note.Text;
        hands.Step();
        Check.That(said != null && said.StartsWith("Felt here: Clay Hollows, ", StringComparison.Ordinal), $"At the start of a new world, the hollows are felt: {said}");
    }
}
