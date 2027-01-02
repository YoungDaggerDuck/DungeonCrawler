// The finds of the shore as rules (decisions 0168 and 0169): what lies there and how thickly, what a cross, a letter, a clam and the rest give (a chest is ChestTests.cs's, a grotto GrottoTests.cs's), what is worn and called and fired, what the sea brings again, and that all of it is saved. How it looks is ShoreLooksTests.cs; the film of it ShoreFilmTests.cs.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class ShoreTests
{
    const int TS = World.TS;

    // A broad piece of floor with nothing on it, the player in the middle of it, at (12, 8).
    static Play Beach(int seed = 1, ushort ground = Tiles.ShoreSand)
    {
        var play = new Play(new TextMap([.. Enumerable.Repeat(new string('.', 40), 8), new string('.', 12) + "@" + new string('.', 27), .. Enumerable.Repeat(new string('.', 40), 9)]), seed);
        for (int y = 0; y < 18; y++)
            for (int x = 0; x < 40; x++) play.World.SetTile(TileLayer.Ground, x, y, ground);
        play.Step(0.05);
        return play;
    }

    // E, once.
    static void E(Play p)
    {
        p.Session.Input = p.Session.Input with { InteractPressed = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { InteractPressed = false };
    }

    static void Say(GameSession s, string line)
    {
        s.Orders.Add(Order.Command(line));
        s.Step();
    }

    // What the player has of a thing, in their bag or on them.
    static int Has(Player player, ushort item)
    {
        int has = player.Bag.CountOf(item);
        for (int k = Bag.FirstGear; k < Bag.AllSlots; k++) has += player.Bag[k].Item == item ? 1 : 0;
        return has;
    }

    // Goes to each thing that lies about, once it may be taken up.
    static void Gather(Play p)
    {
        p.Step(1.3);
        for (int k = 0; k < 40 && p.Session.Drops.All.Count > 0; k++)
        {
            Drop drop = p.Session.Drops.All[0];
            p.Player.StandAt(drop.Body.X, drop.Body.Y);
            p.Step(0.1);
        }
    }

    static int Held(Play p, ushort item) => p.Player.Bag.CountOf(item) + p.Session.Drops.All.Where(d => d.Item == item).Sum(d => d.Count) + p.Session.Giving.All.Count(g => g.Item == item);

    // ---- the tables ----

    [Test]
    public static void EveryFindAndEveryHoardIsWholeAndNamed()
    {
        foreach (FindKind find in Finds.All)
        {
            TileKind tile = Tiles.Named(find.Tile) ?? throw new InvalidOperationException($"The find '{find.Name}' is a tile '{find.Tile}', which there is not.");
            Check.Equal(find.Wide > 1, tile.Blocks && find.Wide > 1, $"The find '{find.Name}', {find.Wide} tiles long, stops feet on all of them.");
        }
        foreach (FindLies lies in (ReadOnlySpan<FindLies>)[FindLies.Sand, FindLies.Shallows]) Check.Equal(100, Finds.All.Where(f => f.Lies == lies).Sum(f => f.Share), $"The shares of what lies in {lies} are a hundred together.");
        foreach (TileKind tile in Tiles.All) Check.That(tile.Hoard.Length == 0 || Hoards.Named(tile.Hoard) != null, $"The tile '{tile.Name}' holds a hoard there is ('{tile.Hoard}').");
        // Whatever lies there is taken in one of three ways: by hand, struck to pieces for what is in it, or, the cross, dug at.
        foreach (FindKind find in Finds.All)
            Check.That(find.Tile is "letter-bottle" or "coral-clam" or "violet-clam" or "buried-cross" ? Tiles.Named(find.Tile)!.Hoard.Length == 0 : Tiles.Named(find.Tile) is { Health: > 0, Hoard.Length: > 0, Stores: false }, $"'{find.Name}' is struck to pieces and gives what is in it, unless it is a bottle, a clam or a cross.");
        foreach (Hoard hoard in Hoards.All)
        {
            foreach (string item in hoard.Sure.Select(l => l.Item).Concat(hoard.Some.SelectMany(s => s.Of).Select(l => l.Item)).Concat(hoard.Treasures).Concat(hoard.First)) Check.That(Items.Named(item) != null, $"The hoard '{hoard.Name}' holds '{item}', which is an item.");
            foreach (HoardLine line in hoard.Sure.Concat(hoard.Some.SelectMany(s => s.Of))) Check.That(line.Least >= 1 && line.Up >= line.Least && line.Weight > 0, $"The line '{line.Item}' of '{hoard.Name}' gives something.");
            Check.That(hoard.First.All(hoard.Treasures.Contains), $"What '{hoard.Name}' holds first is among what it holds.");
        }
        // The owner: "generally not just gold": something to eat, an ore, something of use and coins round the treasure, in every chest.
        Hoard chest = Hoards.Named("sea-chest")!;
        Check.That(chest.Some.Length >= 3 && chest.Sure.Any(l => l.Item == "coin") && chest.Treasures.Length >= 8, "A chest holds one treasure of many, an ore, something to eat, what is of use, and coins.");
        foreach (ItemKind item in Items.All) Check.That(item.Loads.Length == 0 || (item.Shoots.Length > 0 && Items.LoadOf(item.Loads) != Items.None), $"The item '{item.Name}' fires with '{item.Loads}', which there is.");
    }

    // ---- where they lie ----

    [Test]
    public static void TheyLieAlongTheShoreAFewScreensApartAndClamsAreRarest()
    {
        int all = 0, clams = 0, violet = 0, crosses = 0, tiles = 0;
        for (int seed = 1; seed <= 4; seed++)
        {
            var plan = new Plan(seed);
            Island island = plan.Map.Island!;
            (int R, HashSet<(int, int)> Squares) = ((int)island.Reach / Washed.Across + 2, []);
            var lie = new Dictionary<(int, int), Find>();
            for (int sy = -R; sy <= R; sy++)
                for (int sx = -R; sx <= R; sx++)
                    foreach (FindLies lies in (ReadOnlySpan<FindLies>)[FindLies.Sand, FindLies.Shallows])
                    {
                        if (plan.Washed!.In(sx, sy, lies) is not { } f) continue;
                        Check.Equal((sx, sy), Washed.SquareOf(f.X, f.Y), $"The find at ({f.X}, {f.Y}) of seed {seed} lies in the square that has it.");
                        Check.That(f.Kind.Lies == FindLies.Sand == plan.Map.Island!.Shore(f.X, f.Y) > 0, $"'{f.Kind.Name}' at ({f.X}, {f.Y}) of seed {seed} lies in {f.Kind.Lies}.");
                        if (plan.Washed.In(sx, sy, lies == FindLies.Sand ? FindLies.Shallows : FindLies.Sand) is { } o) Check.That(Math.Max(Math.Abs(o.X - f.X), Math.Abs(o.Y - f.Y)) >= 3, $"Two finds of a square of seed {seed} do not lie side by side: '{f.Kind.Name}' and '{o.Kind.Name}' at ({f.X}, {f.Y}).");
                        lie[(f.X, f.Y)] = f;
                        all++;
                        if (f.Kind.Lies == FindLies.Shallows) clams++;
                        if (f.Kind.Name == "violet-clam") violet++;
                        if (f.Kind.Name == "cross") crosses++;
                    }
            // What the plan says lies there is what a chunk made there holds: a dozen of them, tile by tile.
            var made = new Dictionary<(int, int), Chunk>();
            (ushort Object, byte State) Made(int x, int y)
            {
                (int cx, int cy) = (Num.FloorDiv(x, Chunk.Size), Num.FloorDiv(y, Chunk.Size));
                if (!made.TryGetValue((cx, cy), out Chunk? chunk)) made[(cx, cy)] = chunk = ChunkGen.Make(plan, cx, cy);
                int at = (y - cy * Chunk.Size) * Chunk.Size + x - cx * Chunk.Size;
                return (chunk.Tiles(TileLayer.Object)[at], chunk.States(TileLayer.Object)[at]);
            }
            foreach (Find f in lie.Values.Where((_, k) => k % 19 == 0))
            {
                Check.Equal(Tiles.Named(f.Kind.Tile)!.Id, Made(f.X, f.Y).Object, $"'{f.Kind.Name}' lies at ({f.X}, {f.Y}) of seed {seed}.");
                for (int i = 0; i < f.Kind.Wide; i++)
                {
                    int x = f.X - Washed.Lead(f.Kind.Wide) + i;
                    (ushort tile, byte state) = Made(x, f.Y);
                    Check.Equal(f.X, Tiles.RootOf(tile, state, x), $"Each tile of '{f.Kind.Name}' at ({f.X}, {f.Y}) of seed {seed} says where the thing itself is.");
                }
                // Nothing lies loose right beside it.
                for (int oy = -1; oy <= 1; oy++)
                    for (int x = f.X - Washed.Lead(f.Kind.Wide) - 1; x <= f.X - Washed.Lead(f.Kind.Wide) + f.Kind.Wide; x++)
                        if (oy != 0 || x < f.X - Washed.Lead(f.Kind.Wide) || x >= f.X - Washed.Lead(f.Kind.Wide) + f.Kind.Wide)
                            Check.Equal(Tiles.None, Made(x, f.Y + oy).Object, $"The tiles round '{f.Kind.Name}' at ({f.X}, {f.Y}) of seed {seed} are bare.");
                tiles++;
            }
        }
        Console.WriteLine($"    an island has {all / 4.0:0} finds on the mean, {crosses / 4.0:0.0} crosses and {clams / 4.0:0.0} clams, {violet / 4.0:0.0} of them violet; {tiles} looked at tile by tile");
        Check.That(all / 4.0 is > 100 and < 400, $"An island has some hundred and fifty finds ({all / 4.0:0} on the mean).");
        Check.That(clams / 4.0 is >= 2 and < 9, $"And a handful of clams, no more ({clams / 4.0:0.0} on the mean): they are rarer than anything.");
    }

    // ---- what they give ----

    // One press of the button on a tile, and let go again once the blow has landed.
    static void Strike(Play p, int x, int y)
    {
        p.Session.Input = p.Session.Input with { AimX = (x + 0.5) * TS, AimY = (y + 0.5) * TS, UseHeld = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { UseHeld = false };
        p.Step(0.6);
    }

    [Test]
    public static void ACrossIsDugAtFourTimesWithWhateverIsInTheHand()
    {
        foreach (ushort tool in (ushort[])[Items.None, Items.StonePick])
        {
            Play p = Beach();
            if (tool != Items.None) p.Player.Bag.Put(0, new ItemStack(tool, 1));
            p.World.SetTile(TileLayer.Object, 12, 8, Tiles.BuriedCross);
            p.Step(0.1);
            E(p);
            p.Step(0.1);
            Check.Equal((byte)0, p.World.GetState(TileLayer.Object, 12, 8), "E does nothing at a cross.");
            for (int k = 0; k < Tiles.CrossDigs; k++)
            {
                Check.Equal(Tiles.BuriedCross, p.World.GetTile(TileLayer.Object, 12, 8), $"After {k} strokes the hole is there still.");
                Check.Equal((byte)k, p.World.GetState(TileLayer.Object, 12, 8), "As deep as it has been dug.");
                Strike(p, 12, 8);
            }
            Check.Equal((Tiles.CaptainsChest, Tiles.Sealed), (p.World.GetTile(TileLayer.Object, 12, 8), p.World.GetState(TileLayer.Object, 12, 8)), "Under it was a chest, and nobody has opened it.");
            Check.That(!p.Player.Body.Covers(12, 8), "Whoever stood on it stands beside it.");
        }
    }

    [Test]
    public static void AHoldThatDigsUpAChestStopsThere()
    {
        Play p = Beach();
        p.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
        p.World.SetTile(TileLayer.Object, 13, 8, Tiles.BuriedCross);
        var heard = new List<string>();
        p.Session.Sounds.Heard += s => heard.Add(s.Name);
        p.Session.Input = p.Session.Input with { AimX = 13.5 * TS, AimY = 8.5 * TS, UseHeld = true };
        p.Step(4);
        Check.Equal((Tiles.CaptainsChest, Tiles.Sealed), (p.World.GetTile(TileLayer.Object, 13, 8), p.World.GetState(TileLayer.Object, 13, 8)), "Held down, the pick digs it up.");
        Check.That(!heard.Contains("dig.wood"), "And does not go on at the chest.");
    }

    [Test]
    public static void WhatTheSeaHasLeftGivesWhatItIsMadeOf()
    {
        (ushort Tile, ushort Gives, int Least)[] all = [(Tiles.Driftlog, Items.Driftwood, 3), (Tiles.NetFloats, Items.FloatAmber, 1), (Tiles.OldAnchor, Items.OldIron, 5), (Tiles.OldBoat, Items.Wood, 7), (Tiles.SeaCask, Items.Wood, 1), (Tiles.GreatShell, Items.ShellHorn, 1)];
        foreach ((ushort tile, ushort gives, int least) in all)
        {
            FindKind kind = Finds.Of(tile)!;
            int west = 12 - Washed.Lead(kind.Wide);
            // Struck at each of the tiles it lies over: they are one thing.
            for (int at = 0; at < kind.Wide; at++)
            {
                Play p = Beach();
                p.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
                for (int i = 0; i < kind.Wide; i++) p.World.SetTile(TileLayer.Object, west + i, 7, west + i == 12 ? tile : Tiles.FindSide, west + i == 12 ? (byte)0 : (byte)(Tiles.SideMiddle + west + i - 12));
                p.Player.StandAt((west + at + 0.5) * TS, 8.5 * TS);
                p.Step(0.1);
                E(p);
                p.Step(0.1);
                Check.Equal(tile, p.World.GetTile(TileLayer.Object, 12, 7), $"E does nothing to '{kind.Name}': it is struck.");
                int strokes = 0;
                while (p.World.GetTile(TileLayer.Object, 12, 7) == tile && strokes < 9)
                {
                    Strike(p, west + at, 7);
                    strokes++;
                }
                Check.That(strokes is >= 1 and <= 5, $"'{kind.Name}' gives way after {strokes} strokes of a stone pick.");
                for (int i = 0; i < kind.Wide; i++) Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Object, west + i, 7), $"All of '{kind.Name}' is gone at once.");
                Check.That(Held(p, gives) >= least, $"'{kind.Name}' gives {Items.Of(gives).Title} ({Held(p, gives)}).");
                Check.Equal(0, p.Session.Giving.All.Count, "It lies there to be picked up; nothing is handed over.");
                p.Step(2);
                Gather(p);
                Check.That(p.Player.Bag.CountOf(gives) >= least, $"And what '{kind.Name}' gives can be gathered up.");
            }
        }
        // A cask, a net and a shell go to pieces at a blow of a bare fist; an anchor rings off it, and off a wooden pick.
        foreach ((ushort tile, ushort tool, bool gives) in (ReadOnlySpan<(ushort, ushort, bool)>)[(Tiles.SeaCask, Items.None, true), (Tiles.GreatShell, Items.None, true), (Tiles.OldAnchor, Items.None, false), (Tiles.OldAnchor, Items.WoodPick, false)])
        {
            Play p = Beach();
            if (tool != Items.None) p.Player.Bag.Put(0, new ItemStack(tool, 1));
            p.World.SetTile(TileLayer.Object, 12, 7, tile);
            p.Step(0.1);
            Strike(p, 12, 7);
            Check.Equal(gives, p.World.GetTile(TileLayer.Object, 12, 7) == Tiles.None, $"'{Tiles.Of(tile).Name}' struck with '{Items.Of(tool).Name}' {(gives ? "gives" : "does not give")}.");
        }
    }

    [Test]
    public static void AClamGivesItsPearlOnlyWhileItStandsOpenAndMakesAnother()
    {
        Play p = Beach(ground: Tiles.SeaShallows);
        p.World.SetTile(TileLayer.Object, 12, 7, Tiles.VioletClam);
        bool Open() => Finds.Openness(p.Session.Clock, 12, 7) >= Finds.OpenEnough;
        Check.That(p.StepUntil(() => !Open(), 60), "It shuts now and then.");
        p.Step(0.1);
        Check.That(p.Session.Wild.Chosen.Thing != WildThing.Washed, "Shut, there is nothing to take.");
        E(p);
        Check.Equal(Tiles.VioletClam, p.World.GetTile(TileLayer.Object, 12, 7), "And nothing is taken.");
        Check.That(p.StepUntil(Open, 60), "And it opens.");
        p.Step(0.05);
        E(p);
        Check.Equal(Tiles.VioletClamBare, p.World.GetTile(TileLayer.Object, 12, 7), "Its pearl is taken.");
        Check.Equal(1, Held(p, Items.MoonPearl), "A moon pearl.");
        Check.That(p.World.ChunkAt(12, 7)!.Timers.Length > 0, "And it will have another, by and by.");
    }

    [Test]
    public static void ALetterTellsOfTheNearestCrossAndDiggingThereEndsIt()
    {
        GameSession s = NewGame.Start(1);
        s.Spawning.Quiet = true;
        s.Step();
        Washed washed = s.Generation.Plan!.Washed!;
        Say(s, "/go strand");
        s.Step();
        (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        for (int oy = -2; oy <= 2; oy++)
            for (int ox = -2; ox <= 2; ox++) s.World.SetTile(TileLayer.Object, px + ox, py + oy, Tiles.None);
        s.World.SetTile(TileLayer.Object, px, py, Tiles.LetterBottle);
        var notes = new List<Note>();
        s.Noted += notes.Add;
        s.Step();
        s.Input = s.Input with { InteractPressed = true };
        s.Step();
        s.Input = s.Input with { InteractPressed = false };
        Check.Equal(1, s.Shore.Crosses.Count, "The letter told of a cross.");
        (int cx, int cy) = s.Shore.Crosses[0];
        Find nearest = washed.Nearest(px, py, 90, static k => k.Name == "cross", static _ => true)!.Value;
        Check.Equal((nearest.X, nearest.Y), (cx, cy), "The nearest there is.");
        Check.That(notes.Any(n => n.Text.Contains("steps") && n.Text.Contains("The cross lies")), "And the player is told how far and which way.");
        for (int k = 0; k < 200; k++) s.Step();
        Check.Equal(0, s.Player.Bag.CountOf(Items.SeaLetter), "The letter lies with the map, not in the bag.");
        Say(s, $"/go {cx} {cy}");
        for (int k = 0; k < 30; k++) s.Step();
        Check.Equal(Tiles.BuriedCross, s.World.GetTile(TileLayer.Object, cx, cy), "The cross is where the letter says.");
        s.Player.StandAt((cx + 0.5) * TS, (cy + 1.2) * TS);
        for (int k = 0; k < Tiles.CrossDigs; k++)
        {
            s.Input = s.Input with { AimX = (cx + 0.5) * TS, AimY = (cy + 0.5) * TS, UseHeld = true };
            s.Step();
            s.Input = s.Input with { UseHeld = false };
            for (int n = 0; n < 36; n++) s.Step();
        }
        Check.Equal(0, s.Shore.Crosses.Count, "Dug up, it is on the map no more.");
    }

    // ---- what is worn, called and fired ----

    static void Wear(Play p, ushort item) => p.Player.Bag.Put(Bag.FirstGear + Array.IndexOf(Bag.GearWear, Items.Of(item).Wear), new ItemStack(item, 1));

    [Test]
    public static void WhatIsWornFromTheShoreDoesWhatItSays()
    {
        // A crab's claw: a fifth more strokes in the same time.
        int Strokes(bool claw)
        {
            Play p = Beach();
            if (claw) Wear(p, Items.CrabClaw);
            p.Give(Items.StoneSword).Hold(Items.StoneSword).AimAt(20, 8).Use();
            int strokes = 0;
            for (int k = 0; k < 60 * 12; k++)
            {
                p.Session.Step();
                if (p.Player.SinceUse < 1.5 / 60) strokes++;
            }
            return strokes;
        }
        (int bare, int with) = (Strokes(false), Strokes(true));
        Check.That(with >= bare * 1.12 && with <= bare * 1.28, $"With the claw one strikes a fifth more often ({bare}, {with}).");
        // The moon mends in water, and only there.
        double Mended(ushort ground, bool moon)
        {
            Play p = Beach(ground: ground);
            if (moon) Wear(p, Items.MoonPendant);
            p.Session.Fighting.Land(p.Player, new Hit(60, 0, 0, null));
            double had = p.Player.Health;
            p.Step(5);
            return p.Player.Health - had;
        }
        double wet = Mended(Tiles.SeaShallows, true), dry = Mended(Tiles.ShoreSand, true), none = Mended(Tiles.SeaShallows, false);
        Check.That(wet > dry + 12 && wet > none + 12, $"The moon mends whoever wears it in water ({wet:0.0}), not on the sand ({dry:0.0}), and nobody else ({none:0.0}).");
        // The captain is paid.
        int Coins(bool hat)
        {
            Play p = Beach(7);
            if (hat) Wear(p, Items.CaptainsHat);
            for (int k = 0; k < 30; k++)
            {
                Mob mob = p.Spawn(Creatures.Named("moss-slime")!.Id, 20, 8);
                p.Session.Fighting.Land(mob, new Hit(500, 0, 0, p.Player));
                p.Step(1);
            }
            return p.Session.Drops.All.Sum(static d => Money.Of(d.Item) * d.Count) + p.Player.Bag.Coins;
        }
        Check.Equal(0, Coins(false), "Whoever has no hat is paid nothing for what they beat.");
        Check.That(Coins(true) is > 12 and < 60, $"The captain is, every other time ({Coins(true)} coins for thirty).");
        // The pearls.
        Play q = Beach();
        var shelf = new TavernShelf { Who = Folk.Gudrun, Since = 0 };
        int plain = Tavern.Gives(shelf, Items.Pearl, 4);
        Wear(q, Items.PearlString);
        Check.Equal(plain * 5 / 4, Tavern.Gives(shelf, Items.Pearl, 4, q.Player.Bag.Shore.Sells), "Whoever trades gives a quarter more to whoever wears pearls.");
    }

    [Test]
    public static void AHornHoldsWhatHuntsAndGullsStrikeWhatOnePointsAt()
    {
        Play p = Beach();
        Mob near = p.Spawn(Creatures.Named("mossback")!.Id, 17, 8), far = p.Spawn(Creatures.Named("mossback")!.Id, 36, 8);
        p.Give(Items.ShellHorn).Hold(Items.ShellHorn).AimAt(17, 8);
        double glow = p.Player.Glow;
        p.Use();
        p.Step(0.1);
        p.Use(false);
        Check.That(near.Held > 3 && far.Held == 0, $"The horn holds whoever hears it ({near.Held:0.0} s), and nobody past its reach ({far.Held:0.0} s).");
        Check.That(p.Player.Glow < glow, "It takes some Glow.");
        double nearX = near.Body.X;
        p.Step(2);
        Check.That(Math.Abs(near.Body.X - nearX) < 3, "Held, it goes nowhere.");
        p.Step(4);
        p.Give(Items.GullWhistle).Hold(Items.GullWhistle).AimAt(near.Body.X / TS, near.Body.Y / TS);
        double had = near.Health;
        p.Use();
        p.Step(0.05);
        p.Use(false);
        Check.Equal(Shore.Gulls, p.Session.Shore.InTheAir.Count, "Three gulls are on their way.");
        p.Step(0.5);
        Check.Equal(had, near.Health, "They take a moment.");
        p.Step(2.2);
        Check.That(near.Health < had - 20 || !near.Alive, $"And strike ({had:0} to {near.Health:0}).");
        Check.Equal(0, p.Session.Shore.InTheAir.Count, "And are gone again.");
    }

    [Test]
    public static void AHarpoonBringsWhatItHitsAndAGunFiresAFanForABullet()
    {
        Play p = Beach();
        Mob mob = p.Spawn(Creatures.Named("mossback")!.Id, 19.5, 8.5);
        p.Session.Drops.Spawn(Items.Stone, 3, 16.5 * TS, 8.5 * TS).TakenAfter = 0;
        p.Give(Items.Harpoon).Hold(Items.Harpoon).AimAt(19.5, 8.5);
        double had = mob.Health, far = mob.Body.X - p.Player.Body.X;
        p.Use();
        p.Session.Step();
        p.Use(false);
        Check.That(p.Session.Flight.IsOut(p.Player), "The harpoon is out.");
        Check.That(p.StepUntil(() => !p.Session.Flight.IsOut(p.Player), 3), "And comes home.");
        Check.That(mob.Health < had, "It hit.");
        Check.That(mob.Body.X - p.Player.Body.X < far * 0.5, $"And brought what it hit along ({far:0} pixels off, then {mob.Body.X - p.Player.Body.X:0}).");
        p.Step(0.6);
        Check.That(p.Player.Bag.CountOf(Items.Stone) == 3, "And what lay in its way.");

        p = Beach();
        mob = p.Spawn(Creatures.Named("mossback")!.Id, 15, 8.5);
        p.Give(Items.PiratesGun).Give(Items.Bullets, 2).Hold(Items.PiratesGun).AimAt(16, 8.5);
        had = mob.Health;
        double x = mob.Body.X;
        p.Use();
        p.Session.Step();
        Check.Equal(5, p.Session.Flight.All.Count(b => b.Kind.Name == "small-ball"), "Five balls fly.");
        Check.Equal(1, p.Player.Bag.CountOf(Items.Bullets), "For one bullet.");
        p.Step(0.4);
        Check.That(had - mob.Health > 12 && mob.Body.X > x + 4, $"Several of them hit somebody near ({had - mob.Health:0} harm), and push ({mob.Body.X - x:0} pixels).");
        p.Step(3);
        Check.Equal(0, p.Player.Bag.CountOf(Items.Bullets), "The second goes too.");
        int balls = p.Session.Flight.NextId;
        p.Step(3);
        Check.Equal(balls, p.Session.Flight.NextId, "And then it only clicks.");
        Check.Equal(1, p.Player.Bag.CountOf(Items.PiratesGun), "The gun is still there.");
    }

    [Test]
    public static void AChartDrawsTheCoastOnTheMap()
    {
        GameSession s = NewGame.Start(1);
        s.Spawning.Quiet = true;
        s.Step();
        for (int k = 0; k < Bag.Hotbar; k++) s.Player.Bag.Put(k, k == 0 ? new ItemStack(Items.SeaChart, 2) : ItemStack.Empty);
        s.Input = s.Input with { Slot = 0 };
        s.Step();
        void Press()
        {
            s.Input = s.Input with { UsePressed = true, UseHeld = true };
            s.Step();
            s.Input = s.Input with { UsePressed = false, UseHeld = false };
            for (int k = 0; k < 260; k++) s.Step();
        }
        Press();
        Check.Equal(2, s.Player.Bag.CountOf(Items.SeaChart), "At home there is no sea to hold it against, and it is not used up.");
        Say(s, "/go strand");
        for (int k = 0; k < 10; k++) s.Step();
        (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        int Known()
        {
            int known = 0;
            for (int y = py - 200; y <= py + 200; y += 3)
                for (int x = px - 200; x <= px + 200; x += 3) known += s.Chart.At(x, y) == Tiles.None ? 0 : 1;
            return known;
        }
        int before = Known();
        Press();
        Check.Equal(1, s.Player.Bag.CountOf(Items.SeaChart), "By the sea it is used up.");
        int after = Known();
        Check.That(after > before + 1200, $"And the coast round about is on the map ({before} of the tiles looked at before, {after} after).");
    }

    // ---- the sea brings more ----

    [Test]
    public static void TheSeaBringsSmallThingsAgainAndNeverAChest()
    {
        using var temp = new TempFolder("washes");
        var storage = new Storage(temp.Folder);
        OpenedWorld world = SavedGame.Begin(storage, 1, "w");
        try
        {
            GameSession s = world.Session;
            s.Spawning.Quiet = true;
            s.Step();
            Say(s, "/go strand");
            Washed washed = s.Generation.Plan!.Washed!;
            (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
            // The nearest thing of the kind that comes again, taken.
            Find small = washed.Nearest(px, py, 40, static k => k.ComesAgain && k.Lies == FindLies.Sand, static _ => true)!.Value;
            Say(s, $"/go {small.X} {small.Y + 1}");
            for (int k = 0; k < 20; k++) s.Step();
            s.Player.StandAt((small.X + 0.5) * TS, (small.Y + 1.9) * TS);
            s.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
            s.Step();
            // By hand if it is a bottle, else with the pick.
            for (int k = 0; k < 8 && s.World.GetTile(TileLayer.Object, small.X, small.Y) != Tiles.None; k++)
            {
                s.Input = s.Input with { InteractPressed = true, AimX = (small.X + 0.5) * TS, AimY = (small.Y + 0.5) * TS, UseHeld = true };
                s.Step();
                s.Input = s.Input with { InteractPressed = false, UseHeld = false };
                for (int n = 0; n < 40; n++) s.Step();
            }
            Check.Equal(Tiles.None, s.World.GetTile(TileLayer.Object, small.X, small.Y), $"'{small.Kind.Name}' is taken.");
            Check.Equal(1, s.Shore.TakenFrom, "And its stretch of sand remembered.");
            ShoreTaken was = s.Shore.Keep().Taken[0];
            Check.That(!was.Back && was.At > 0, "It may come again.");

            // A long while later, which nobody need wait here: it is put into the save.
            Check.That(world.Saving.SaveNow().Done, "It is saved.");
            world.Dispose();
            string file = Directory.EnumerateFiles(temp.Folder, "world.json", SearchOption.AllDirectories).Single(), text = File.ReadAllText(file);
            string at = $"\"at\": {was.At}";
            Check.That(text.Contains(at), "The save says when it was taken.");
            File.WriteAllText(file, text.Replace(at, $"\"at\": {Math.Max(0, was.At - 60)}").Replace($"\"tick\": {s.TickNo}", $"\"tick\": {s.TickNo + (long)(Shore.WashesWithin * 60)}"));
            world = SavedGame.Open(storage, "w", newSeed: 9);
            s = world.Session;
            washed = s.Generation.Plan!.Washed!;
            s.Spawning.Quiet = true;
            Check.Equal(1, s.Shore.TakenFrom, "Opened, it is remembered still.");
            for (int k = 0; k < 400; k++) s.Step();
            Check.That(!s.Shore.Keep().Taken[0].Back, "While somebody is near, nothing comes.");
            // Off, out of sight of it but in reach of the world that is kept.
            for (int k = 0; k < 900 && !s.Shore.Keep().Taken[0].Back; k++)
            {
                s.Player.StandAt((small.X + 60.5) * TS, (small.Y + 1.5) * TS);
                s.Step();
            }
            ShoreTaken there = s.Shore.Keep().Taken[0];
            Check.That(there.Back, "Once they are out of sight, something lies there again.");
            Find next = washed.Again(there.X, there.Y, there.Times)!.Value;
            Check.Equal(Tiles.Named(next.Kind.Tile)!.Id, s.World.GetTile(TileLayer.Object, next.X, next.Y), $"Where the sea has put it: '{next.Kind.Name}'.");
            for (int times = 1; times < 60; times++)
                for (int k = -4; k <= 4; k++)
                    if (washed.Again(there.X + k, there.Y, times) is { } f) Check.That(f.Kind.ComesAgain, $"What comes again is never a chest ('{f.Kind.Name}').");
        }
        finally
        {
            world.Dispose();
        }
    }

    // ---- saving ----

    [Test]
    public static void AllOfItIsSavedAndPlaysOnAsIfThereHadBeenNoSave()
    {
        using var temp = new TempFolder("shore");
        var storage = new Storage(temp.Folder);
        OpenedWorld world = SavedGame.Begin(storage, 1, "w");
        try
        {
            GameSession S() => world.Session;
            S().Spawning.Quiet = true;
            S().Step();
            Say(S(), "/go strand");
            for (int k = 0; k < 5; k++) S().Step();
            (int px, int py) = (Num.FloorToInt(S().Player.Body.X / TS), Num.FloorToInt(S().Player.Body.Y / TS));
            for (int oy = -3; oy <= 3; oy++)
                for (int ox = -4; ox <= 4; ox++) S().World.SetTile(TileLayer.Object, px + ox, py + oy, Tiles.None);
            S().Player.Bag.Put(0, new ItemStack(Items.SeaChart, 1));
            S().World.SetTile(TileLayer.Object, px, py, Tiles.LetterBottle);
            S().Step();
            Press();
            S().World.SetTile(TileLayer.Object, px, py - 1, Tiles.SeaChest, Tiles.Sealed);
            S().Step();
            S().Input = S().Input with { Slot = 0, UsePressed = true, UseHeld = true };
            S().Step();
            S().Input = S().Input with { UsePressed = false, UseHeld = false };
            Press();
            // In the middle of all of it: a chest whose lid is going up, a chart being drawn, a letter read, a square taken from.
            for (int round = 0; round < 3; round++)
            {
                for (int k = 0; k < 13 + 9 * round; k++) S().Step();
                // (What is in flight is not saved: decision 0024.)
                while (S().Flight.All.Count > 0) S().Step();
                Check.That(world.Saving.SaveNow().Done, "It is saved.");
                ulong at = S().Hash(), later = PlayOn();
                ShoreKept kept = S().Shore.Keep();
                world.Dispose();
                world = SavedGame.Open(storage, "w", newSeed: 9);
                S().Spawning.Quiet = true;
                Check.Equal(at, S().Hash(), $"Opened, it is as it was ({round}).");
                Check.Equal(later, PlayOn(), $"And plays on the same ({round}).");
                Check.Equal(kept.Crosses.Count, S().Shore.Crosses.Count, "Its crosses with it.");
                world.Dispose();
                world = SavedGame.Open(storage, "w", newSeed: 9);
                S().Spawning.Quiet = true;
            }

            void Press()
            {
                S().Input = S().Input with { InteractPressed = true };
                S().Step();
                S().Input = S().Input with { InteractPressed = false };
            }

            ulong PlayOn()
            {
                for (int k = 0; k < 240; k++) S().Step();
                return S().Hash();
            }
        }
        finally
        {
            world.Dispose();
        }
    }
}
