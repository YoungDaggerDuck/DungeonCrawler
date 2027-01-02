// What grows is in the grass and can be taken away (decision 0086, the owner's word of 18 December): each kind of
// thing in a natural place, struck with the tool that takes it, falls in its strokes, gives what its line says and
// leaves what its line says. The trees and their stump are here from step 5; the undergrowth, flowers and logs join as
// each is built.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TakingTests
{
    const int TS = World.TS;

    static readonly ushort[] Trees = [Tiles.LeafTree, Tiles.Birch, Tiles.GoldenBirch, Tiles.Spruce, Tiles.BareTree, Tiles.Greatfern];
    static readonly ushort[] Young = [Tiles.YoungTree, Tiles.YoungSpruce];

    static ushort ObjectAt(Play play, int x, int y) => play.World.GetTile(TileLayer.Object, x, y);

    // The player on sky grass with a thing two tiles east of them, holding an item or nothing.
    static Play Before(ushort thing, ushort held)
    {
        var play = new Play(new TextMap(
            "^^^^^^^^^^",
            "^@^^^^^^^^",
            "^^^^^^^^^^"));
        if (held != Items.None) play.Give(held).Hold(held);
        play.World.SetTile(TileLayer.Object, 4, 1, thing);
        return play.Stand(2.5, 1.5).PointAt(4, 1);
    }

    // How many strokes of an item's harm take a thing, struck straight (the swing's time is the player's: PlayTests).
    static int Strokes(ushort thing, ushort item)
    {
        Play play = Before(thing, Items.None);
        int strokes = 0;
        while (ObjectAt(play, 4, 1) == thing && strokes < 100)
        {
            if (play.Session.Digging.Strike(4, 1, Items.Of(item).Harm) == Strike.TooWeak) return -1;
            strokes++;
        }
        return strokes;
    }

    [Test]
    public static void ATreeIsFelledWithAPickAndLeavesNothing()
    {
        foreach (ushort tree in Trees)
        {
            string name = Tiles.Of(tree).Name;
            ushort woodOf = Items.Named(Tiles.Of(tree).Drops)!.Id; // each tree its own wood (decision 0109)
            Check.Equal(-1, Strokes(tree, Items.None), $"A bare hand rings off a {name}.");
            int stone = Strokes(tree, Items.StonePick), wood = Strokes(tree, Items.WoodPick);
            Check.That(stone is >= 4 and <= 6 && wood is >= 14 and <= 20, $"A stone pick fells a {name} in about five strokes and a wooden one in about seventeen ({stone} and {wood}).");

            // Played: the player holds a stone pick on it until it falls. The wood falls, and nothing is left where it stood (the owner, 29 December 2026: "Remove trunk after felling tree").
            Play play = Before(tree, Items.StonePick).Use();
            Check.That(play.StepUntil(() => ObjectAt(play, 4, 1) != tree, 10), $"Held on a {name}, a stone pick fells it.");
            Check.Equal(Tiles.None, ObjectAt(play, 4, 1), $"A felled {name} leaves no stump.");
            play.Use(false).Walk(1, 0);
            Check.That(play.StepUntil(() => play.Player.Bag.CountOf(woodOf) > 0 && play.Session.Drops.All.Count == 0, 6), $"The wood a {name} gave lies where it stood and is taken up as one walks there.");
            int got = play.Player.Bag.CountOf(woodOf);
            TileKind kind = Tiles.Of(tree);
            Check.That(got >= kind.DropCount && got <= kind.DropsUpTo, $"A {name} gives {kind.DropCount} to {kind.DropsUpTo} wood ({got}).");

            play.Walk(1, 0);
            Check.That(play.StepUntil(() => play.Player.Body.X > 4.4 * TS, 6), $"Feet walk where the {name} was.");
            play.Walk(0, 0);
        }
    }

    [Test]
    public static void AStumpThatStandsInAPlaceIsDugForItsWoodAndIsGone()
    {
        TileKind stump = Tiles.Of(Tiles.TreeStump);
        Check.That(stump.Blocks && stump.Low, "A stump stops feet and lets a shot over.");
        Check.Equal(-1, Strokes(Tiles.TreeStump, Items.None), "A bare hand rings off a stump.");
        Play play = Before(Tiles.TreeStump, Items.StonePick).Use();
        Check.That(play.StepUntil(() => ObjectAt(play, 4, 1) == Tiles.None, 6), "A stone pick digs a stump out, and the tile is open.");
        play.Use(false).Walk(1, 0);
        Check.That(play.StepUntil(() => play.Player.Body.X > 4.4 * TS, 6), "Feet walk where the stump was.");
        Check.That(play.Player.Bag.CountOf(Items.Wood) is >= 1 and <= 2, $"It gave one or two wood ({play.Player.Bag.CountOf(Items.Wood)}).");
        Check.That(Growths.All.All(g => g.Tile != "tree-stump" && g.Becomes != "leaf-tree"), "No tree grows back of itself: a stump is a stump until it is dug.");

        foreach (ushort young in Young)
        {
            string name = Tiles.Of(young).Name;
            Check.Equal(-1, Strokes(young, Items.None), $"A bare hand rings off a {name}.");
            Check.That(Strokes(young, Items.StonePick) is >= 1 and <= 2, $"A stone pick takes a {name} in a stroke or two.");
            Play felled = Before(young, Items.WoodPick).Use();
            Check.That(felled.StepUntil(() => ObjectAt(felled, 4, 1) != young, 10), $"A wooden pick fells a {name}.");
            Check.Equal(Tiles.None, ObjectAt(felled, 4, 1), $"A {name} leaves nothing.");
        }
    }

    [Test]
    public static void AFellingHalfDoneIsTheSamePlayTwice()
    {
        // Two strokes into a tree, the world is hashed; two plays that go on from there hash alike, and the tree falls
        // on the same tick. (What saving does to a felling half done is the next test.)
        Play a = Before(Tiles.Spruce, Items.StonePick), b = Before(Tiles.Spruce, Items.StonePick);
        foreach (Play play in new[] { a, b })
        {
            play.Use();
            play.StepUntil(() => play.Session.Digging.HealthLeft(4, 1) < Tiles.TreeHealth - 200, 5);
        }
        Check.Equal(a.Session.Hash(), b.Session.Hash(), "Two plays of a felling half done are the same play.");
        int ticksA = 0, ticksB = 0;
        while (ObjectAt(a, 4, 1) == Tiles.Spruce && ticksA < 600) { a.Session.Step(); ticksA++; }
        while (ObjectAt(b, 4, 1) == Tiles.Spruce && ticksB < 600) { b.Session.Step(); ticksB++; }
        Check.That(ticksA == ticksB && ticksA < 600, $"Both fell it on the same tick ({ticksA} and {ticksB}).");
        Check.Equal(a.Session.Hash(), b.Session.Hash(), "And are the same play after.");
    }

    [Test]
    public static void ATreeHalfFelledIsWholeWhenTheWorldIsOpenedAgain()
    {
        // A struck tile's hurt is never saved (decision 0024, engine guide §8.3): a tree two strokes into its felling
        // and saved stands whole when the world is opened again, as a wall half dug does, and takes a whole tree's
        // strokes. (Review 2, S3: the test above was named for saving and saved nothing.)
        using var temp = new TempFolder("taking");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        GameSession s = first.Session;
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        (int x, int y) = (px + 1, py);
        s.World.SetTile(TileLayer.Object, x, y, Tiles.Spruce);
        int harm = Items.Of(Items.StonePick).Harm;
        Check.Equal(Strike.Hurt, s.Digging.Strike(x, y, harm), "A stroke marks the spruce.");
        Check.Equal(Strike.Hurt, s.Digging.Strike(x, y, harm), "And another.");
        Check.That(first.Saving.SaveNow().Done, "The world is saved with the tree half felled.");
        first.Dispose();

        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        GameSession again = opened.Session;
        Check.Equal(Tiles.Spruce, again.World.GetTile(TileLayer.Object, x, y), "Opened again, the spruce stands.");
        Check.Equal(0, again.Digging.Count, "And no tile is struck.");
        int strokes = 0;
        while (again.World.GetTile(TileLayer.Object, x, y) == Tiles.Spruce && strokes < 40)
        {
            again.Digging.Strike(x, y, harm);
            strokes++;
        }
        Check.Equal((int)Math.Ceiling(Tiles.TreeHealth / (double)(harm - Tiles.TreeThreshold)), strokes, "It takes a whole tree's strokes: it simply healed.");
        Check.Equal(Tiles.None, again.World.GetTile(TileLayer.Object, x, y), "And is gone.");
    }

    // What a natural place strews that cannot be taken yet (decision 0086): each waits for the step that repaints it.
    // The list only shrinks. And what is never taken, by the decision.
    [Test]
    public static void UndergrowthIsClearedByHandAndGrowsFromWhatItLeaves()
    {
        // Tall grass, a fern, reeds and a fanleaf leave their own stubble, which is the same plant again in three to six minutes; mushrooms
        // leave their spawn, which fruits in six to ten. All are walked through, cut or whole.
        (ushort Thing, ushort Left, ushort Gives, int After, int Within)[] lines =
        [
            (Tiles.TallGrass, Tiles.CutGrass, Items.None, 3, 6), (Tiles.SeedGrass, Tiles.CutSeedGrass, Items.None, 3, 6),
            (Tiles.Pampas, Tiles.CutPampas, Items.None, 3, 6), (Tiles.Foxtails, Tiles.CutFoxtails, Items.None, 3, 6),
            (Tiles.Sedge, Tiles.CutSedge, Items.None, 3, 6),
            (Tiles.Fern, Tiles.CutFern, Items.None, 3, 6),
            (Tiles.Mushrooms, Tiles.MushroomSpawn, Items.Mushroom, 6, 10),
            (Tiles.AmberCaps, Tiles.AmberSpawn, Items.Mushroom, 6, 10),
            (Tiles.Reeds, Tiles.CutReeds, Items.None, 3, 6),
            (Tiles.Fanleaf, Tiles.CutFanleaf, Items.None, 3, 6),
        ];
        foreach ((ushort thing, ushort left, ushort gives, int after, int within) in lines)
        {
            string name = Tiles.Of(thing).Name;
            Check.Equal(1, Strokes(thing, Items.None), $"A bare hand clears {name} at a stroke.");
            Play play = Before(thing, Items.None);
            Check.That(!Body.Blocked(play.World, 4, 1), $"{name} is walked through.");
            play.Use();
            Check.That(play.StepUntil(() => ObjectAt(play, 4, 1) != thing, 4), $"Struck by hand, {name} is cleared.");
            play.Use(false);
            Check.Equal(left, ObjectAt(play, 4, 1), $"{name} leaves {Tiles.Of(left).Name}.");
            Check.That(Tiles.Of(left).Flat && !Tiles.Of(left).Blocks, $"{Tiles.Of(left).Name} lies flat and is walked over.");
            if (gives != Items.None)
            {
                play.Walk(1, 0);
                Check.That(play.StepUntil(() => play.Player.Bag.CountOf(gives) > 0 && play.Session.Drops.All.Count == 0, 4), $"{name} gives {Items.Of(gives).Name}.");
                Check.That(play.Player.Bag.CountOf(gives) is 1 or 2, $"One or two ({play.Player.Bag.CountOf(gives)}).");
                play.Walk(0, 0);
            }
            else Check.That(play.Step(1).Session.Drops.All.Count == 0 && play.Player.Bag.CountOf(Items.Wood) == 0, $"{name} gives nothing.");

            // The player stands back, so no stroke lands, and the minutes pass.
            play.Stand(1.5, 1.5).PointAt(0, 0);
            int back = -1;
            for (int t = 0; t < (within + 1) * 60 * 60 && back < 0; t++)
            {
                play.Session.Step();
                if (ObjectAt(play, 4, 1) == thing) back = t / 3600;
            }
            Check.That(back >= after && back <= within, $"{name} is back in {after} to {within} minutes (minute {back}).");

            // What is left, cleared in its turn, is gone for good.
            Play cleared = Before(left, Items.None);
            Check.Equal(Strike.Broke, cleared.Session.Digging.Strike(4, 1, Items.Of(Items.None).Harm), $"{Tiles.Of(left).Name} is cleared by hand.");
            Check.Equal(Tiles.None, ObjectAt(cleared, 4, 1), "And leaves nothing.");
            for (int t = 0; t < (within + 1) * 60 * 60; t++) cleared.Session.Step();
            Check.Equal(Tiles.None, ObjectAt(cleared, 4, 1), "Nothing grows where it was.");
        }
    }

    [Test]
    public static void FlowersPickedComeBackTheSameColour()
    {
        // A colour is a kind (decision 0087): each is picked by hand for a bloom or two, leaves stems of its own kind,
        // and flowers again from them in five to nine minutes, the colour it was. Stems cleared are gone for good.
        Check.Equal(Tiles.FlowerKinds.Length, Tiles.StemKinds.Length, "Each kind of flowers has its stems.");
        for (int i = 0; i < Tiles.FlowerKinds.Length; i++)
        {
            ushort flowers = Tiles.FlowerKinds[i], stems = Tiles.StemKinds[i];
            string name = Tiles.Of(flowers).Name;
            Check.Equal(Tiles.Of(stems).Name, Tiles.Of(flowers).Leaves, $"{name} leave stems of their own kind.");
            Check.That(!Tiles.Of(flowers).Blocks && !Tiles.Of(stems).Blocks && Tiles.Of(stems).Flat, $"{name} and their stems are walked through, and the stems lie flat.");
            Check.That(!Tiles.Of(flowers).Flat, "Flowers stand, as blue spikes do (decision 0091).");
            Check.Equal(1, Strokes(flowers, Items.None), $"A bare hand picks {name} at a stroke.");
            Play play = Before(flowers, Items.None).Use();
            Check.That(play.StepUntil(() => ObjectAt(play, 4, 1) == stems, 4), $"{name} picked leave their stems.");
            play.Use(false).Walk(1, 0);
            Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Bloom) > 0 && play.Session.Drops.All.Count == 0, 4), $"{name} give a bloom.");
            Check.That(play.Player.Bag.CountOf(Items.Bloom) is 1 or 2, $"One or two ({play.Player.Bag.CountOf(Items.Bloom)}).");
            play.Walk(0, 0).Stand(1.5, 1.5).PointAt(0, 0);
            int back = -1;
            for (int t = 0; t < 10 * 60 * 60 && back < 0; t++)
            {
                play.Session.Step();
                if (ObjectAt(play, 4, 1) != stems) back = t / 3600;
            }
            Check.Equal(flowers, ObjectAt(play, 4, 1), $"The stems of {name} flower again the same colour.");
            Check.That(back is >= 5 and <= 9, $"In five to nine minutes (minute {back}).");
            Check.Equal(1, Strokes(stems, Items.None), "Stems are cleared by hand at a stroke, and leave nothing.");
        }
    }

    [Test]
    public static void LitterIsPickedUpForGood()
    {
        Check.Equal(1, Strokes(Tiles.LeafClump, Items.None), "A bare hand clears a leaf clump at a stroke.");
        Check.Equal(1, Strokes(Tiles.Pebbles, Items.None), "A bare hand picks up pebbles at a stroke.");
        Play play = Before(Tiles.Pebbles, Items.None).Use();
        Check.That(play.StepUntil(() => ObjectAt(play, 4, 1) == Tiles.None, 4), "Pebbles struck by hand are gone, and leave nothing.");
        play.Use(false).Walk(1, 0);
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Stone) == 1 && play.Session.Drops.All.Count == 0, 4), "They give one stone.");
        Play leaves = Before(Tiles.LeafClump, Items.None).Use();
        Check.That(leaves.StepUntil(() => ObjectAt(leaves, 4, 1) == Tiles.None, 4), "A leaf clump struck by hand is gone, and leaves nothing.");
        Check.That(leaves.Use(false).Step(1).Session.Drops.All.Count == 0, "It gives nothing.");
        foreach (string name in new[] { "pebbles", "leaf-clump" })
            Check.That(Growths.All.All(g => g.Becomes != name), $"No timer brings {name} back.");
        foreach (ushort flat in new[] { Tiles.LeafClump, Tiles.Mushrooms, Tiles.CutGrass, Tiles.CutFern, Tiles.MushroomSpawn })
            Check.That(Tiles.Of(flat).Flat && !Tiles.Of(flat).Blocks, $"{Tiles.Of(flat).Name} lies flat and stops nothing.");
        Check.That(!Tiles.Of(Tiles.Pebbles).Flat && !Tiles.Of(Tiles.Pebbles).Blocks, "Pebbles stand in the turf (decision 0091) and stop nothing.");
    }

    [Test]
    public static void ABushIsCutWithAPickAndGrowsAgainAndCutTwiceIsGone()
    {
        Check.Equal(-1, Strokes(Tiles.Bush, Items.None), "A bare hand rings off a bush.");
        Check.Equal(3, Strokes(Tiles.Bush, Items.WoodPick), "A wooden pick cuts a bush in three strokes.");
        Check.Equal(1, Strokes(Tiles.Bush, Items.StonePick), "A stone pick cuts it in one.");
        Play play = Before(Tiles.Bush, Items.WoodPick).Use();
        Check.That(play.StepUntil(() => ObjectAt(play, 4, 1) != Tiles.Bush, 6), "Held on a bush, a wooden pick cuts it.");
        play.Use(false);
        Check.Equal(Tiles.CutBush, ObjectAt(play, 4, 1), "A bush cut leaves a cut bush.");
        Check.That(Body.Blocked(play.World, 4, 1) && Collision.At(play.World, 4, 1) == Layers.Low, "A cut bush stops feet and lets a shot over, as a bush does.");
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Wood) == 1 && play.Session.Drops.All.Count == 0, 4), "The bush gave one wood.");

        play.Stand(1.5, 1.5).PointAt(0, 0);
        int back = -1;
        for (int t = 0; t < 15 * 60 * 60 && back < 0; t++)
        {
            play.Session.Step();
            if (ObjectAt(play, 4, 1) == Tiles.Bush) back = t / 3600;
        }
        Check.That(back is >= 8 and <= 14, $"A cut bush is a bush again in 8 to 14 minutes (minute {back}).");

        Play twice = Before(Tiles.CutBush, Items.StonePick).Use();
        Check.That(twice.StepUntil(() => ObjectAt(twice, 4, 1) == Tiles.None, 6), "A cut bush struck again is gone.");
        twice.Use(false).Walk(1, 0);
        Check.That(twice.StepUntil(() => twice.Player.Body.X > 4.4 * TS, 6), "And feet walk where it stood.");
        Check.Equal(0, twice.Player.Bag.CountOf(Items.Wood), "It gives nothing more.");
    }

    [Test]
    public static void ABoulderIsBrokenWithAStonePickAndAShotFliesOverIt()
    {
        Check.Equal(-1, Strokes(Tiles.Boulder, Items.None), "A bare hand rings off a boulder.");
        Check.Equal(-1, Strokes(Tiles.Boulder, Items.WoodPick), "So does a wooden pick.");
        Check.Equal(5, Strokes(Tiles.Boulder, Items.StonePick), "A stone pick breaks a boulder in five strokes.");

        // A body stops at it and an arrow flies over it.
        Play shot = Before(Tiles.Boulder, Items.WoodBow);
        Check.That(Body.Blocked(shot.World, 4, 1) && Collision.At(shot.World, 4, 1) == Layers.Low, "A boulder stops feet and is low.");
        shot.Walk(1, 0).Step(2);
        Check.That(shot.Player.Body.X + shot.Player.Body.HalfW <= 4 * TS + 0.001, $"Feet stop at the boulder ({shot.Player.Body.X:0.0}).");
        shot.Walk(0, 0).AimAt(9.5, 1.5).Use().Step(GameSession.Tick);
        Check.Equal(1, shot.Session.Flight.All.Count, "The bow looses an arrow.");
        Shot arrow = shot.Session.Flight.All[0];
        shot.Use(false);
        double furthest = 0;
        Check.That(shot.StepUntil(() =>
        {
            furthest = Math.Max(furthest, arrow.X);
            return shot.Session.Flight.All.Count == 0;
        }, 3), "The arrow comes to an end.");
        Check.That(furthest > 5 * TS, $"It flew over the boulder (to {furthest:0.0}).");

        Play play = Before(Tiles.Boulder, Items.StonePick).Use();
        Check.That(play.StepUntil(() => ObjectAt(play, 4, 1) == Tiles.None, 6), "Held on a boulder, a stone pick breaks it, and the tile is open.");
        play.Use(false).Walk(1, 0);
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Stone) >= 2 && play.Session.Drops.All.Count == 0, 4), "Its stone is taken up.");
        Check.That(play.Player.Bag.CountOf(Items.Stone) is >= 2 and <= 4, $"A boulder gives two to four stone ({play.Player.Bag.CountOf(Items.Stone)}).");
        Check.That(Growths.All.All(g => g.Becomes != "boulder"), "No boulder comes back.");
    }

    [Test]
    public static void TheStrokeThatBreaksAPieceTakesTheWholeLog()
    {
        // A fallen log lies over three tiles, or two (decision 0084). Each piece stops feet and lets a shot over; a pick
        // breaks it, a bare hand does not; and the stroke that breaks one piece takes them all, two wood a piece. A log
        // lying end to end with it in the same row is another log, and stays.
        ushort[] pieces = [Tiles.LogWest, Tiles.LogMiddle, Tiles.LogEast, Tiles.LogShortWest, Tiles.LogShortEast];
        foreach (ushort piece in pieces)
        {
            TileKind kind = Tiles.Of(piece);
            Check.That(kind.Blocks && kind.Low && kind.Health > 0, $"A {kind.Name} stops feet, lets a shot over and can be broken.");
            Check.Equal(-1, Strokes(piece, Items.None), $"A bare hand rings off a {kind.Name}.");
            Check.Equal(2, Strokes(piece, Items.StonePick), $"A stone pick breaks a {kind.Name} in two strokes.");
        }
        Check.Equal(0, Tiles.Of(Tiles.LogWest).Piece + Tiles.Of(Tiles.LogShortWest).Piece, "A west piece is its log's west end.");
        Check.That(Tiles.Of(Tiles.LogMiddle).Piece == 1 && Tiles.Of(Tiles.LogEast).Piece == 2 && Tiles.Of(Tiles.LogShortEast).Piece == 1, "Each other piece says how far west its log's west end is.");
        Check.Equal(-1, Tiles.Of(Tiles.TreeStump).Piece, "A thing of one tile is no piece.");

        for (int struck = 0; struck < 3; struck++)
        {
            var play = new Play(new TextMap(
                "^^^^^^^^^^^^",
                "^@^^^^^^^^^^",
                "^^^^^^^^^^^^"));
            ushort[] row = [Tiles.LogWest, Tiles.LogMiddle, Tiles.LogEast, Tiles.LogShortWest, Tiles.LogShortEast, Tiles.LogWest];
            for (int i = 0; i < row.Length; i++) play.World.SetTile(TileLayer.Object, 3 + i, 1, row[i]);
            Check.Equal(Strike.Hurt, play.Session.Digging.Strike(3 + struck, 1, Items.Of(Items.StonePick).Harm), "The first stroke hurts the piece.");
            Check.Equal(Strike.Hurt, play.Session.Digging.Strike(3 + (struck + 1) % 3, 1, Items.Of(Items.StonePick).Harm), "And another piece struck once is hurt.");
            Check.Equal(Strike.Broke, play.Session.Digging.Strike(3 + struck, 1, Items.Of(Items.StonePick).Harm), "The second breaks it.");
            for (int i = 0; i < 3; i++) Check.Equal(Tiles.None, ObjectAt(play, 3 + i, 1), $"With piece {struck + 1} broken, piece {i + 1} of the log is gone.");
            Check.Equal(1.0, play.Session.Digging.HealthLeft(3 + (struck + 1) % 3, 1), "Nothing is left struck where the log lay.");
            Check.That(ObjectAt(play, 6, 1) == Tiles.LogShortWest && ObjectAt(play, 7, 1) == Tiles.LogShortEast && ObjectAt(play, 8, 1) == Tiles.LogWest, "The logs lying on in the same row stay.");
            Check.Equal(6, play.Session.Drops.All.Sum(d => d.Count), "A log of three pieces gives six wood.");
            Check.That(play.Session.Drops.All.All(d => d.Item == Items.Wood), "All of it wood.");

            // The short log, by either piece; and a west piece alone (its log cut off by the map's edge) goes alone.
            Check.Equal(Strike.Hurt, play.Session.Digging.Strike(6 + struck % 2, 1, Items.Of(Items.StonePick).Harm), "A short log's piece is hurt.");
            Check.Equal(Strike.Broke, play.Session.Digging.Strike(6 + struck % 2, 1, Items.Of(Items.StonePick).Harm), "And broken.");
            Check.That(ObjectAt(play, 6, 1) == Tiles.None && ObjectAt(play, 7, 1) == Tiles.None && ObjectAt(play, 8, 1) == Tiles.LogWest, "A short log goes whole, and the piece beyond it stays.");
            Check.Equal(10, play.Session.Drops.All.Sum(d => d.Count), "A short log gives four wood more.");
            Check.That(Growths.All.All(g => !g.Becomes.StartsWith("log-", StringComparison.Ordinal)), "No log comes back.");
        }

        // Played: a stone pick held on the west piece takes the log, and feet walk where it lay.
        Play held = Before(Tiles.LogWest, Items.StonePick);
        held.World.SetTile(TileLayer.Object, 5, 1, Tiles.LogMiddle);
        held.World.SetTile(TileLayer.Object, 6, 1, Tiles.LogEast);
        held.Use();
        Check.That(held.StepUntil(() => ObjectAt(held, 6, 1) == Tiles.None, 6), "Held on its west piece, a stone pick takes the whole log.");
        held.Use(false).Walk(1, 0);
        Check.That(held.StepUntil(() => held.Player.Body.X > 7.2 * TS, 8), "Feet walk the length of where it lay.");
        Check.Equal(6, held.Player.Bag.CountOf(Items.Wood), "And its six wood is taken up on the way.");
    }

    [Test]
    public static void TheCoastsRocksAreBrokenWithAStonePickAndACragGoesWhole()
    {
        // Decisions 0163 and 0164. A rock in the sea and a boulder on the strand are a boulder to a pick: a stone pick alone, two to four stone. A crag is two tiles of rock that a shot does not fly over, and the
        // stroke that breaks one of its pieces takes the other.
        foreach (ushort rock in new[] { Tiles.SeaRock, Tiles.StrandBoulder })
        {
            TileKind kind = Tiles.Of(rock);
            Check.That(kind.Blocks && kind.Low && kind.Piece < 0, $"A {kind.Name} stops feet, lets a shot over and is one tile.");
            Check.Equal(-1, Strokes(rock, Items.WoodPick), $"A wooden pick rings off a {kind.Name}.");
            Check.Equal(5, Strokes(rock, Items.StonePick), $"A stone pick breaks a {kind.Name} in five strokes.");
            Check.That(kind.Drops == "stone" && kind.DropCount == 2 && kind.DropsUpTo == 4, "It gives two to four stone.");
        }
        TileKind west = Tiles.Of(Tiles.SeaCragWest), east = Tiles.Of(Tiles.SeaCragEast);
        Check.That(west.Blocks && east.Blocks && !west.Low && !east.Low, "A crag stops feet, and a shot too: it stands too high.");
        Check.Equal(-1, Strokes(Tiles.SeaCragWest, Items.WoodPick), "A wooden pick rings off a crag.");
        int strokes = Strokes(Tiles.SeaCragWest, Items.StonePick);
        Check.That(strokes is > 5 and <= 12, $"A stone pick breaks a crag in more strokes than a boulder takes, and not many more ({strokes}).");
        for (int struck = 0; struck < 2; struck++)
        {
            var play = new Play(new TextMap(
                "^^^^^^^^^^",
                "^@^^^^^^^^",
                "^^^^^^^^^^"));
            ushort[] row = [Tiles.SeaCragWest, Tiles.SeaCragEast, Tiles.SeaCragWest, Tiles.SeaCragEast];
            for (int i = 0; i < row.Length; i++) play.World.SetTile(TileLayer.Object, 3 + i, 1, row[i]);
            for (int k = 1; k < strokes; k++) Check.Equal(Strike.Hurt, play.Session.Digging.Strike(3 + struck, 1, Items.Of(Items.StonePick).Harm), "A stroke hurts the piece.");
            Check.Equal(Strike.Broke, play.Session.Digging.Strike(3 + struck, 1, Items.Of(Items.StonePick).Harm), "The last breaks it.");
            Check.That(ObjectAt(play, 3, 1) == Tiles.None && ObjectAt(play, 4, 1) == Tiles.None, $"With its {(struck == 0 ? "west" : "east")} piece broken the crag is gone whole.");
            Check.That(ObjectAt(play, 5, 1) == Tiles.SeaCragWest && ObjectAt(play, 6, 1) == Tiles.SeaCragEast, "The crag standing on in the same row stays.");
            Check.That(play.Session.Drops.All.Sum(d => d.Count) is >= 4 and <= 8 && play.Session.Drops.All.All(d => d.Item == Items.Stone), $"It gives four to eight stone ({play.Session.Drops.All.Sum(d => d.Count)}).");
        }
        Check.That(Growths.All.All(g => g.Becomes is not ("sea-rock" or "sea-crag-west" or "sea-crag-east" or "strand-boulder")), "None of them comes back.");
    }

    static readonly string[] NotYetTaken = [];
    static readonly string[] NeverTaken = ["pale-lily", "lily-pads", "lagoon-pads", "tent", "tent-side", "ember-tree", "ember-tree-side", "isle-stone", "floating-dewleaf", "sunken-chest" /* it is fished up, decision 0221 */, "hive-sword" /* its sword is pulled out, and then it is a hive like any other: decision 0238 */,
        "ice-hole", "igloo", "punt", "mere-lily", "duckweed", "great-sword", "banyan", "hammock", "lighthouse" /* what somebody built or what is greater than any tool, in the far lands: decision 0271 */];

    [Test]
    public static void EverythingANaturalPlaceStrewsCanBeTakenAway()
    {
        // The owner's rule (18 December): what grows is in the grass, and the player can take it away. Every object a
        // line of a natural place strews has health, but for the few the decision names and those still to come.
        var strewn = new HashSet<string>();
        foreach (StructureKind kind in Structures.All.Where(k => k.Form == StructureForm.Ringed))
            foreach (RingStrewn line in kind.Ringed!.Strewn)
                foreach (char letter in line.Rows.Length > 0 ? string.Concat(line.Rows) : line.Letter.ToString())
                    if (Letters.Lay(letter, null, kind.Legend) is { Object: not Tiles.None } laid) strewn.Add(Tiles.Of(laid.Object).Name);
        foreach (string name in strewn)
        {
            TileKind tile = Tiles.Named(name)!;
            if (NeverTaken.Contains(name)) Check.Equal(0, tile.Health, $"A {name} is never taken (decisions 0086 and 0129).");
            else if (!NotYetTaken.Contains(name)) Check.That(tile.Health > 0, $"A {name}, which a natural place strews, can be taken away (decision 0086), or is on the list of those not yet.");
        }
        foreach (string name in NotYetTaken)
            Check.That(Tiles.Named(name)!.Health == 0, $"A {name} can be taken now: take it off the list of those not yet, which only shrinks.");
    }

    [Test]
    public static void WhatATakenThingLeavesKeepsAWayAsItWas()
    {
        // Taking a thing never traps a body and never closes a way: what it leaves stops feet as it did, or not at all (a pot's sherds, decision 0120), or is nothing.
        // What a timer brings back stops feet exactly as what it grew from (GrowthRules refuses any other line).
        foreach (TileKind kind in Tiles.All.Where(k => k.Layer == TileLayer.Object && k.Leaves.Length > 0))
        {
            TileKind left = Tiles.Named(kind.Leaves)!;
            Check.That(!left.Blocks || kind.Blocks, $"What a {kind.Name} leaves, a {left.Name}, stops feet only if it did.");
        }
        foreach (GrowthRule rule in Growths.All)
        {
            TileKind from = Tiles.Named(rule.Tile)!, to = Tiles.Named(rule.Becomes)!;
            Check.That(from.Blocks == to.Blocks && from.Low == to.Low, $"A {from.Name} grows into a {to.Name}, which stops feet and shots as it did.");
        }
    }
}
