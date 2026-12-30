// The waking stone (milestone 19, decision 0122): how it is woken, each of its tricks and what answers it, what breaks its stones, how it is freed and sleeps again, and that a game saved in the middle of
// it plays on as one played straight through. The whole of it is played by TempleFighter, who knows only what can be seen. It is filmed in the window by TempleFilmTests.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class WakingTests
{
    const int TS = World.TS;

    /// <summary>A session in the temple alone, the player at a tile of it with a stone pick and some torches, and nothing else about.</summary>
    public static GameSession Stage(double x = 20.5, double y = 21.5, int seed = 1, int torches = 20)
    {
        var s = new GameSession(TempleTests.Alone().World, new Mulberry32(seed), x * TS, y * TS);
        s.Spawning.Quiet = true;
        s.Player.Bag.Add(Items.StonePick, 1);
        if (torches > 0) s.Player.Bag.Add(Items.Torch, torches);
        return s;
    }

    /// <summary>One tick as somebody wishes it.</summary>
    public static void Step(GameSession s, TempleFighter.Wish wish)
    {
        int slot = s.Player.Bag.SlotOf(wish.Item);
        s.Input = new PlayerInput { MoveX = wish.X, MoveY = wish.Y, AimX = wish.AimX, AimY = wish.AimY, UseHeld = wish.Use, Slot = slot is >= 0 and < Bag.Hotbar ? slot : null };
        s.Step();
    }

    [Test]
    public static void TheStoneCanBeFreed()
    {
        // Ten times over, by ten turns of luck: whoever does what can be seen to be done wins, unhurt or nearly.
        var long_ = new List<double>();
        for (int seed = 1; seed <= 10; seed++)
        {
            GameSession s = Stage(seed: seed);
            var fighter = new TempleFighter(s);
            var acts = new HashSet<StoneAct>();
            int ticks = 0;
            for (; ticks < 60 * 240 && s.World.GetTile(TileLayer.Object, 20, 14) != Tiles.FreedStone && s.Player.Alive; ticks++)
            {
                Step(s, fighter.Next());
                if (s.Waking.State is { } st) acts.Add(st.Act);
            }
            Check.That(s.Player.Alive, $"Somebody who knows how lives through it (seed {seed}).");
            Check.Equal(Tiles.FreedStone, s.World.GetTile(TileLayer.Object, 20, 14), $"The stone is freed, and sleeps in its place (seed {seed}).");
            Check.That(s.Player.Health > 40, $"They are not much hurt (seed {seed}: {s.Player.Health:0} of 100).");
            foreach (StoneAct act in new[] { StoneAct.Stirs, StoneAct.Rises, StoneAct.Fists, StoneAct.Bows, StoneAct.Dives, StoneAct.Slides, StoneAct.Strands, StoneAct.Drinks, StoneAct.Hungers, StoneAct.Feeds, StoneAct.Frees })
                Check.That(acts.Contains(act), $"On the way it does each of its things: {act} (seed {seed}).");
            Check.Equal(1, s.World.GetState(TileLayer.Object, 20, 14), "Its tile says it has been freed once.");
            Check.Equal(Tiles.TempleCofferOpen, s.World.GetTile(TileLayer.Object, 20, 5), "The coffer is open.");
            Check.That(InCoffer(s, Items.GlowcapCrown) == 1 && InCoffer(s, Items.OldStonesTooth) == 1, "The crown lies in it, and one of the stone's own teeth.");
            Check.That(Count(s, Tiles.SpentTorch) == 0 && Count(s, Tiles.FloorBlock) == 0, "No torch is left spent, and no block up.");
            long_.Add(ticks / 60.0);
        }
        Console.WriteLine($"the fight: {long_.Min():0} to {long_.Max():0} s by one who knows how");
    }

    [Test]
    public static void ACarelessOneIsHurtAndCanStillWin()
    {
        // Somebody who does something about a sign only when it has been there for a third of a second, and every third moment strays somewhere else: how hard the fight is (decision 0123).
        const int turns = 10;
        double harm = 0, time = 0;
        int won = 0;
        for (int seed = 1; seed <= turns; seed++)
        {
            GameSession s = Stage(seed: seed);
            var fighter = new TempleFighter(s, 0.35);
            var luck = new Mulberry32((uint)seed);
            (double X, double Y)? stray = null;
            int ticks = 0;
            for (; ticks < 60 * 300 && s.World.GetTile(TileLayer.Object, 20, 14) != Tiles.FreedStone && s.Player.Alive; ticks++)
            {
                TempleFighter.Wish wish = fighter.Next();
                if (ticks % 24 == 0) stray = luck.Below(3) == 0 ? (luck.Below(3) - 1, luck.Below(3) - 1) : null;
                Step(s, stray is { } way ? wish with { X = way.X, Y = way.Y, Use = false } : wish);
            }
            if (s.World.GetTile(TileLayer.Object, 20, 14) == Tiles.FreedStone) won++;
            (harm, time) = (harm + 100 - s.Player.Health, time + ticks / 60.0);
        }
        Console.WriteLine($"the fight, by a careless one: won {won} of {turns}, {time / turns:0} s, {harm / turns:0} of 100 hearts' worth lost");
        Check.That(won >= turns - 2, $"The careless win, most times ({won} of {turns}).");
        Check.That(harm / turns is > 15 and < 70, $"But not unhurt ({harm / turns:0} of 100).");
    }

    static int Count(GameSession s, ushort tile)
    {
        int many = 0;
        foreach (Chunk chunk in s.World.Chunks) many += s.Census.Count(chunk.Cx, chunk.Cy, tile);
        return many;
    }

    // Plays until the stone does a thing (and more, if asked), with somebody who knows how.
    static WakingState Until(GameSession s, Func<WakingState, bool> done, double atMost = 120)
    {
        var fighter = new TempleFighter(s);
        for (int i = 0; i < atMost * 60; i++)
        {
            if (s.Waking.State is { } st && done(st)) return st;
            Step(s, fighter.Next());
        }
        throw new CheckFailedException("The stone never came to it.");
    }

    [Test]
    public static void ItWakesForWhoeverStaysInTheLock()
    {
        GameSession s = Stage(20.5, 20.8);
        for (int i = 0; i < 120; i++) s.Step();
        Check.That(s.Waking.State == null, "Outside the lock nothing stirs.");
        s.Player.StandAt(20.5 * TS, 17.5 * TS);
        for (int i = 0; i < 60; i++) s.Step();
        Check.That(s.Waking.State is { Act: StoneAct.Stirs, Lit: > 4 and < 16 }, "In it the signs light, one after another.");
        Check.That(!s.Waking.Awake && s.World.GetTile(TileLayer.Object, 20, 14) == Tiles.WakingStone, "It sleeps yet.");
        s.Player.StandAt(20.5 * TS, 20.8 * TS);
        for (int i = 0; i < 90; i++) s.Step();
        Check.That(s.Waking.State == null, "Gone out of the lock again, they go dark and it sleeps on.");
        s.Player.StandAt(20.5 * TS, 17.5 * TS);
        for (int i = 0; i < 200; i++) s.Step();
        Check.That(s.Waking.Awake && s.World.GetTile(TileLayer.Object, 20, 14) == Tiles.None, "Whoever stays wakes it.");
    }

    [Test]
    public static void AHandFallsOnTheTileItChoseAndSticks()
    {
        GameSession s = Stage();
        WakingState st = Until(s, w => w.Hands.Any(h => h.Act == HandAct.Aims));
        StoneHand hand = st.Hands.First(h => h.Act == HandAct.Aims);
        (int x, int y) = (hand.TileX, hand.TileY);
        ushort ground = s.World.GetTile(TileLayer.Ground, x, y);
        // Whoever stays is struck.
        double health = s.Player.Health;
        for (int i = 0; i < 60 && hand.Act != HandAct.Sticks; i++) Step(s, new TempleFighter.Wish(0, 0, st.X, st.Y, Items.StonePick, false));
        Check.That(s.Player.Health < health - 10, "It falls on whoever stays where it aims.");
        Check.Equal((x, y), (Num.FloorToInt(hand.X / TS), Num.FloorToInt((hand.Y - 4) / TS)), "It is on the tile it chose.");
        Check.That(Tiles.IsTempleFloor(ground) && (ground is not (Tiles.TempleFloor or Tiles.TempleFloorBroken) || s.World.GetTile(TileLayer.Ground, x, y) != ground), "The slab under it is broken.");
        for (int i = 0; i < 60; i++) s.Step();
        Check.Equal(HandAct.Sticks, hand.Act, "It sticks there for a while.");
        Check.That(s.World.GetTile(TileLayer.Floor, x + 1, y) == Tiles.MossCarpet || s.World.GetTile(TileLayer.Floor, x - 1, y) == Tiles.MossCarpet, "And moss grows out of the break.");
    }

    [Test]
    public static void OnlyAPickThatIsAMatchForStoneBreaksItsStones()
    {
        foreach ((ushort tool, bool works) in new[] { (Items.WoodPick, false), (Items.StoneSword, false), (Items.StonePick, true) })
        {
            GameSession s = Stage();
            s.Player.Bag.Put(1, new ItemStack(tool, 1));
            WakingState st = Until(s, w => w.Hands.Any(h => h.Act == HandAct.Sticks));
            StoneHand hand = st.Hands.First(h => h.Act == HandAct.Sticks);
            for (int i = 0; i < 90 && hand.Act == HandAct.Sticks; i++)
            {
                s.Player.StandAt(hand.X + 17, hand.Y - 3);
                s.Input = new PlayerInput { AimX = hand.X, AimY = hand.Y - 9, UseHeld = true, Slot = s.Player.Bag.SlotOf(tool) };
                s.Step();
            }
            Check.Equal(works, hand.Cuff < Waking.CuffHolds, $"A {Items.Of(tool).Title.ToLowerInvariant()} {(works ? "breaks" : "does nothing to")} a cuff.");
            Check.Equal(Waking.CuffHolds, st.Hands[0] == hand ? st.Hands[1].Cuff : st.Hands[0].Cuff, "The other cuff is whole.");
        }
    }

    [Test]
    public static void ItNeverLeavesTheMoss()
    {
        GameSession s = Stage(torches: 0);
        WakingState st = Until(s, w => w.Act == StoneAct.Slides);
        // Somebody who runs about the hall with no torch: it follows, bursts up now and then, and is never on bare stone.
        int bursts = 0, slid = 0;
        StoneAct was = st.Act;
        for (int i = 0; i < 60 * 40 && s.Player.Alive; i++)
        {
            double t = i / 60.0;
            Step(s, new TempleFighter.Wish(Math.Sign(Math.Sin(t * 1.3)), Math.Sign(Math.Cos(t * 0.9)), st.X, st.Y, Items.StonePick, false));
            s.Player.Health = 100;
            if (st.Act == StoneAct.Bursts && was != StoneAct.Bursts) bursts++;
            was = st.Act;
            if (st.Act != StoneAct.Slides) continue;
            slid++;
            (int x, int y) = (Num.FloorToInt(st.X / TS), Num.FloorToInt((st.Y - 6) / TS));
            Check.That(s.World.GetTile(TileLayer.Floor, x, y) == Tiles.MossCarpet && Moss.Now(s.World.GetState(TileLayer.Floor, x, y)) >= Moss.Deep, $"Where it slides, at ({x}, {y}), moss grows deep.");
        }
        Check.That(slid > 300 && bursts >= 2, $"It slides after them ({slid} ticks) and comes up under them ({bursts} times).");
        // Moss gone from over it, it is stranded.
        (int ux, int uy) = (Num.FloorToInt(st.X / TS), Num.FloorToInt((st.Y - 6) / TS));
        Until(s, w => w.Act == StoneAct.Slides);
        (ux, uy) = (Num.FloorToInt(st.X / TS), Num.FloorToInt((st.Y - 6) / TS));
        if (s.World.GetTile(TileLayer.Object, ux, uy) == Tiles.None) s.World.SetTile(TileLayer.Object, ux, uy, Tiles.Torch);
        for (int i = 0; i < 60 && st.Act is not (StoneAct.Strands or StoneAct.Bows); i++) s.Step();
        Check.That(st.Act is StoneAct.Strands or StoneAct.Bows, "A torch where it is strands it.");
    }

    [Test]
    public static void InItsHungerItDrinksTheLightAndComesForAFire()
    {
        GameSession s = Stage();
        s.World.SetTile(TileLayer.Object, 14, 15, Tiles.Torch);
        WakingState st = Until(s, w => w.Act == StoneAct.Hungers);
        Check.Equal(1.0, st.Dark, "It has drunk all the light.");
        Check.Equal(Tiles.SpentTorch, s.World.GetTile(TileLayer.Object, 14, 15), "The torch in the hall is spent.");
        Check.Equal(Tiles.TempleLamp, s.World.GetTile(TileLayer.Object, 17, 25), "The temple's lamps stand as they did.");
        // Blocks come up along a line, stand and go down; nobody is left inside one.
        int most = 0;
        for (int i = 0; i < 60 * 12; i++)
        {
            Step(s, new TempleFighter.Wish(0, 0, st.X, st.Y, Items.StonePick, false));
            s.Player.Health = 100;
            most = Math.Max(most, Count(s, Tiles.FloorBlock));
            Check.That(!s.Player.Body.Overlaps(s.World, s.Player.Body.X, s.Player.Body.Y), "Nobody is shut up in a block that has risen.");
        }
        Check.That(most >= 5, $"The floor comes up in lines ({most} blocks at once).");
        s.World.SetTile(TileLayer.Object, 18, 19, Tiles.Torch);
        for (int i = 0; i < 60 * 12 && st.Act != StoneAct.Feeds; i++)
        {
            s.Step();
            s.Player.Health = 100;
        }
        Check.Equal(StoneAct.Feeds, st.Act, "It comes for a torch that is set down.");
        Check.Equal((18, 19), s.Waking.Drinking(st), "It is that torch it is bent over.");
        for (int i = 0; i < 60 * 5 && st.Act == StoneAct.Feeds; i++) s.Step();
        Check.Equal(Tiles.SpentTorch, s.World.GetTile(TileLayer.Object, 18, 19), "Let be, it drinks it to the end.");
    }

    [Test]
    public static void LeftOrWonByItItSleepsAgainAsItWas()
    {
        foreach (bool dies in new[] { true, false })
        {
            GameSession s = Stage();
            Until(s, w => w.Act == StoneAct.Hungers && w.Waves.Count > 0 && w.Waves[0].Risen > 2);
            Check.That(Count(s, Tiles.SpentTorch) > 0 && Count(s, Tiles.FloorBlock) > 0, "In the middle of it torches are spent and blocks stand.");
            if (dies) s.Fighting.Land(s.Player, new Hit(10000, 0, 0, null));
            else s.Player.StandAt(24.5 * TS, 50.5 * TS);
            for (int i = 0; i < 5; i++) s.Step();
            string how = dies ? "the player dead" : "the player gone";
            Check.That(s.Waking.State == null, $"With {how} it sleeps.");
            Check.Equal(Tiles.WakingStone, s.World.GetTile(TileLayer.Object, 20, 14), $"With {how} it lies where it did.");
            Check.Equal(Tiles.WakingStoneSide, s.World.GetTile(TileLayer.Object, 19, 13), $"With {how}, all of it.");
            Check.That(Count(s, Tiles.SpentTorch) == 0 && Count(s, Tiles.FloorBlock) == 0, $"With {how} every torch burns again and no block stands.");
        }
    }

    [Test]
    public static void AMaskLaidOnTheAltarWakesItAgain()
    {
        GameSession s = Stage();
        Until(s, w => w.Act == StoneAct.Settles);
        for (int i = 0; i < 120; i++) s.Step();
        Check.Equal(Tiles.FreedStone, s.World.GetTile(TileLayer.Object, 20, 14), "It is free, and sleeps.");
        s.Player.StandAt(20.5 * TS, 17.5 * TS);
        for (int i = 0; i < 240; i++) s.Step();
        Check.That(s.Waking.State == null, "Freed, it does not wake for anybody in the lock.");
        s.Player.StandAt(20.5 * TS, 8.7 * TS);
        s.Player.Bag.Put(2, new ItemStack(Items.StoneMask, 1));
        for (int i = 0; i < 20; i++)
        {
            s.Input = new PlayerInput { AimX = 20.5 * TS, AimY = 7.5 * TS, UseHeld = i > 2, Slot = 2 };
            s.Step();
        }
        Check.That(s.Player.Bag[2].IsEmpty, "The mask is laid on the altar.");
        Check.Equal(Tiles.WakingStone, s.World.GetTile(TileLayer.Object, 20, 14), "The stone is bound again.");
        Check.Equal(1, s.World.GetState(TileLayer.Object, 20, 14), "And has not forgotten that it was free once.");
        Check.Equal(Tiles.TempleCoffer, s.World.GetTile(TileLayer.Object, 20, 5), "The coffer has shut.");
        s.Input = default;
        s.Player.StandAt(20.5 * TS, 17.5 * TS);
        WakingState st = Until(s, w => w.Act == StoneAct.Fists);
        Check.Equal(1, st.Times, "Awake again, it is the quicker for it.");
        Check.That(InCoffer(s, Items.TempleWall) == 0 && InCoffer(s, Items.GlowcapCrown) == 1, "What was left in the coffer is in it still, shut as it is, and none of the temple's stone yet.");
        Until(s, w => w.Act == StoneAct.Settles);
        Check.Equal(Tiles.TempleCofferOpen, s.World.GetTile(TileLayer.Object, 20, 5), "Freed again, it opens the coffer again.");
        Check.That(InCoffer(s, Items.TempleWall) >= 12, "In it, this time, is stone to build with.");
        Check.That(InCoffer(s, Items.GlowcapCrown) == 1 && InCoffer(s, Items.OldStonesTooth) == 1, "And no second crown, nor a second tooth.");
    }

    // How many of something lie in the coffer behind the altar: nothing is thrown out of it, and one looks into it (decision 0242).
    static int InCoffer(GameSession s, ushort item) => s.Chests.In(20, 5) is { } chest ? chest.Slots.Sum(slot => slot.Item == item ? slot.Count : 0) : 0;

    [Test]
    public static void SavedInTheMiddleOfItItPlaysOn()
    {
        // A world of its own, saved and opened again at some moment of each of the stone's tricks, against one never saved.
        (string What, Func<WakingState, bool> At)[] moments =
        [
            ("a hand stuck in the floor", w => w.Act == StoneAct.Fists && w.Hands.Any(h => h.Act == HandAct.Sticks && h.For > 0.2)),
            ("the stone under the moss", w => w.Act == StoneAct.Slides && w.For > 0.3),
            ("blocks up in the dark", w => w.Act == StoneAct.Hungers && w.Waves.Any(v => v.Risen > 3 && v.For < 1.9)),
            ("a fire being drunk", w => w.Act == StoneAct.Feeds && w.For > 0.1),
        ];
        foreach ((string what, Func<WakingState, bool> at) in moments)
        {
            using var temp = new TempFolder("waking");
            var storage = new Storage(temp.Folder);
            OpenedWorld first = SavedGame.Begin(storage, 1, "w");
            GameSession s = first.Session;
            At(s);
            Until(s, w => at(w) && s.Digging.Count == 0 && s.Flight.All.Count == 0 && s.Fires.All.Count == 0);
            SaveResult saved = first.Saving.SaveNow();
            Check.That(saved.Done, $"The save with {what} was written: {saved.Problem}");
            ulong then = s.Hash();
            ulong end = On(s);
            first.Dispose();
            using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
            Check.That(again.Notices.Count == 0, $"It opened with nothing to tell: {string.Join(" ", again.Notices)}");
            Check.Equal(then, again.Session.Hash(), $"Opened again with {what}, it is as it was.");
            again.Session.Spawning.Quiet = true;
            Check.Equal(end, On(again.Session), $"And played on from {what}, it goes as one never saved.");
        }

        static ulong On(GameSession s)
        {
            var fighter = new TempleFighter(s);
            for (int i = 0; i < 400; i++) Step(s, fighter.Next());
            return s.Hash();
        }

        // To the nearest temple, before its door, with what is needed.
        static void At(GameSession s)
        {
            s.Spawning.Quiet = true;
            s.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
            s.Player.Bag.Put(1, new ItemStack(Items.Torch, 30));
            s.Orders.Add(Order.Command("/go temple"));
            for (int i = 0; i < 30; i++) s.Step();
            (int X, int Y) stone = Stone(s) ?? throw new CheckFailedException("There is a temple to go to.");
            s.Player.StandAt((stone.X + 0.5) * TS, (stone.Y + 7.5) * TS);
            for (int i = 0; i < 30; i++) s.Step();
        }
    }

    // Where a stone sleeps, in the world round the player.
    static (int X, int Y)? Stone(GameSession s)
    {
        // The way up is to its south: /go stands the player at the foot of it.
        for (int i = 0; i < 40; i++)
        {
            foreach (Chunk chunk in s.World.Chunks)
                if (Array.IndexOf(chunk.Tiles(TileLayer.Object), Tiles.WakingStone) is var at and >= 0) return (chunk.TileX + at % Chunk.Size, chunk.TileY + at / Chunk.Size);
            s.Player.StandAt(s.Player.Body.X, s.Player.Body.Y - TS);
            for (int k = 0; k < 6; k++) s.Step();
        }
        return null;
    }
}
