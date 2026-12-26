// Play (engine guide §13 step 5; §8.3; §11): digging with wall health, drops, placing, the hotbar, and the
// fixed tick. A scripted player digs a tunnel and sets a torch, and the same intents give the same world.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class PlayTests
{
    const int TS = World.TS;

    // A room with earth along its east side and stone beyond.
    static readonly TextMap Dig = new(
        "#########",
        "#...eee##",
        "#.@.eee##",
        "#...eee##",
        "#########");

    static Play Digger() => new Play(Dig).Give(Items.WoodPick).Give(Items.Torch, 3).Hold(Items.WoodPick);

    [Test]
    public static void EveryNameInTheTablesIsAnswered()
    {
        foreach (TileKind tile in Tiles.All)
            if (tile.Drops.Length > 0) Check.That(Items.Named(tile.Drops) != null, $"The tile '{tile.Name}' drops '{tile.Drops}', which is an item.");
        foreach (ItemKind item in Items.All)
            if (item.Places.Length > 0) Check.That(Tiles.Named(item.Places) != null, $"The item '{item.Name}' places '{item.Places}', which is a tile.");
        // What an object leaves when taken is an object that stops feet only if it did, so that taking it never traps a body
        // (a blossom tree leaves a bare tree: decision 0076; a pot leaves sherds that are walked on: 0120), and never one that stops a shot where
        // what was there let it over; it may be lower than what stood (a felled tree leaves its stump: decision 0086).
        // Its yield is a range from its least (decisions 0066, 0067).
        foreach (TileKind tile in Tiles.All)
        {
            if (tile.Leaves.Length > 0)
                Check.That(tile.Layer == TileLayer.Object && Tiles.Named(tile.Leaves) is { Layer: TileLayer.Object } left && left.Id != Tiles.None &&
                    (!left.Blocks || (tile.Blocks && (left.Low || !tile.Low))),
                    $"The tile '{tile.Name}' leaves '{tile.Leaves}', an object that stops feet and shots only if it did, and is one itself.");
            Check.That(tile.DropsUpTo == 0 || tile.DropsUpTo >= tile.DropCount, $"The tile '{tile.Name}' drops {tile.DropCount} to {tile.DropsUpTo}: its most is at least its least.");
        }
        // A wall's own ground, and every name the world's tables give: resolving them refuses any not answered.
        foreach (TileKind tile in Tiles.All.Where(t => t.Layer == TileLayer.Wall && !t.Built)) // (what is built has no ground of its own, decision 0111)
            Check.That(Tiles.Named(tile.Under) is { Layer: TileLayer.Ground }, $"The wall '{tile.Name}' stands on '{tile.Under}', which is a ground.");
        var rules = new BiomeRules(WorldTables.Game);
        Check.Equal(Biomes.All.Length, rules.Biomes.Count, "Every biome of the table is resolved, every name it gives answered.");
        foreach (BiomeKind biome in Biomes.All)
            Check.That(biome.Zone.Length == 0 || WorldShape.Zones.Any(z => z.Name == biome.Zone), $"The biome '{biome.Name}' is in the zone '{biome.Zone}', which the world's shape has, or in none: a biome of places.");
        Check.Equal(Structures.All.Length, new StructureRules(WorldTables.Game, rules).All.Count, "Every structure of the table is resolved, every name it gives answered.");
        foreach (StructureKind kind in Structures.All)
            foreach (StructureSite site in kind.Sites)
                Check.That(Biomes.Named(site.Biome) != null, $"The structure '{kind.Name}' stands in '{site.Biome}', which is a biome.");
        Check.Equal(Spawns.All.Length, new SpawnRules(WorldTables.Game, rules).All.Count, "Every line of the spawn table is resolved, every name it gives answered.");
        Check.Equal(Growths.All.Length, new GrowthRules(WorldTables.Game).All.Count, "Every line of the growth table is resolved, every name it gives answered.");
        Check.That(Tiles.Of(Tiles.EarthWall).Health == 150 && Tiles.Of(Tiles.EarthWall).Threshold == 1, "Soft earth has 150 health and a threshold of 1.");
        Check.That(Tiles.Of(Tiles.StoneWall).Health == 445 && Tiles.Of(Tiles.StoneWall).Threshold == 81, "Stone has 445 health and a threshold of 81.");
    }

    [Test]
    public static void EarthBreaksInFourStrikesOfAWoodenPickAndLeavesEarth()
    {
        Play play = Digger().Stand(3.5, 2.5).PointAt(4, 2).Use();
        play.Step(GameSession.Tick);
        Check.Equal(1, play.Sounds.Count(s => s == "dig.earth"), "The first strike lands on the first tick use is held.");
        Check.Near(1 - 49 / 150.0, play.Session.Digging.HealthLeft(4, 2), 1e-9, "A strike of 50 takes 49 from earth: its harm less the threshold.");
        Check.Equal(Heading.East, play.Player.Heading, "The player turns to what they work on.");

        Check.That(play.StepUntil(() => !play.World.IsWall(4, 2), 3), "The earth breaks.");
        Check.Equal(3, play.Sounds.Count(s => s == "dig.earth"), "Three strikes hurt it.");
        Check.Equal(1, play.Sounds.Count(s => s == "break.earth"), "The fourth breaks it.");
        Check.Near(3 * 0.35, play.Session.Clock, GameSession.Tick * 2, "Four strikes take three swings of 0.35 seconds.");
        Check.Equal(1, play.Session.Drops.All.Count, "It leaves a drop.");
        Check.Equal(Items.Earth, play.Session.Drops.All[0].Item, "The drop is earth.");
        Check.Equal(0, play.Session.Digging.Count, "The broken tile's health is no longer kept.");
    }

    [Test]
    public static void AWeakToolDoesNothingToStoneAndThrowsThePlayerBack()
    {
        // Leaning into the wall, so that being thrown back does not carry the player out of reach.
        Play play = Digger().Stand(1.5, 1.5).PointAt(0, 1).Walk(-1, 0).Use();
        play.Step(3);
        Check.That(play.World.IsWall(0, 1), "Stone stands after three seconds of a wooden pick.");
        Check.Near(1, play.Session.Digging.HealthLeft(0, 1), 1e-9, "It has lost nothing: 50 is under its threshold of 81.");
        Check.That(play.Sounds.Count(s => s == "clank") >= 8, $"Each strike rings off it ({play.Sounds.Count(s => s == "clank")} in three seconds).");
        Check.That(!play.Sounds.Contains("dig.stone"), "None digs it.");

        play.Walk(0, 0).Use(false).Stand(1.5, 1.5).Step(0.5);
        double before = play.Player.Body.X;
        play.Use().Step(GameSession.Tick * 6);
        Check.That(play.Player.Body.X > before + 1, $"A strike that rings off throws the player back, away from the wall (from {before:0.0} to {play.Player.Body.X:0.0}).");
    }

    [Test]
    public static void AStruckWallIsWholeAgainAfterFiveSeconds()
    {
        Play play = Digger().Stand(3.5, 2.5).PointAt(4, 2).Use();
        play.Step(0.5).Use(false);
        double left = play.Session.Digging.HealthLeft(4, 2);
        Check.That(left < 1, "Two strikes have hurt the earth.");
        play.Step(4.5);
        Check.Equal(left, play.Session.Digging.HealthLeft(4, 2), "Four and a half seconds on it is still hurt.");
        play.Step(0.6);
        Check.Equal(1.0, play.Session.Digging.HealthLeft(4, 2), "After five seconds without a strike it is whole again.");
        Check.Equal(0, play.Session.Digging.Count, "And nothing is kept for it.");
    }

    [Test]
    public static void WhatFallsIsPickedUpAndCanBePlacedAgain()
    {
        Play play = Digger().Stand(3.5, 2.5).PointAt(4, 2).Use();
        Check.That(play.StepUntil(() => !play.World.IsWall(4, 2), 3), "The earth is dug out.");
        play.Use(false);
        Check.Equal(0, play.Player.Bag.CountOf(Items.Earth), "The drop is not taken up at once: it is seen to fall first.");

        // Walk onto where it fell.
        play.Walk(1, 0);
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Earth) == 1, 3), "Walking to the drop takes it up.");
        Check.Equal(0, play.Session.Drops.All.Count, "The drop is gone from the ground.");
        Check.That(play.Sounds.Contains("pickup"), "Taking it up can be heard.");

        // Step back and put it where it came from.
        play.Walk(0, 0).Stand(2.5, 2.5).Hold(Items.Earth).PointAt(4, 2).Use().Step(0.1);
        Check.That(play.World.IsWall(4, 2), "The earth is placed again.");
        Check.Equal(Tiles.EarthWall, play.World.GetTile(TileLayer.Wall, 4, 2), "It is an earth wall.");
        Check.Equal(0, play.Player.Bag.CountOf(Items.Earth), "It is no longer carried.");
        Check.That(play.Sounds.Contains("place.earth"), "Placing it can be heard.");
    }

    [Test]
    public static void NothingIsWorkedOnOutOfReach()
    {
        Play play = Digger().Stand(2.0, 2.5).PointAt(5, 2).Use();
        play.Step(2);
        Check.That(play.Player.Target == null, "A tile three and a half tiles away is out of reach.");
        Check.Equal(1.0, play.Session.Digging.HealthLeft(5, 2), "So it is not struck.");
        play.PointAt(4, 2).Step(GameSession.Tick);
        Check.Equal<(int, int)?>((4, 2), play.Player.Target, "A tile two and a half tiles away is within reach.");
    }

    [Test]
    public static void AWallCannotBePlacedOnThePlayerOrOverAPitOrOnAWall()
    {
        var play = new Play(new TextMap("#######", "#.@. .#", "#######")).Give(Items.Earth, 5).Hold(Items.Earth);
        TileKind earth = Tiles.Of(Tiles.EarthWall), torch = Tiles.Of(Tiles.Torch);
        Check.That(!play.Session.Building.CanPlace(earth, 2, 1), "A wall cannot be put where the player stands.");
        Check.That(play.Session.Building.CanPlace(torch, 2, 1), "A torch can: it does not block.");
        Check.That(!play.Session.Building.CanPlace(earth, 4, 1), "Nothing is put over a pit.");
        Check.That(!play.Session.Building.CanPlace(earth, 0, 1), "Nor on a wall.");
        Check.That(!play.Session.Building.CanPlace(earth, 30, 30), "Nor outside the world.");
        Check.That(play.Session.Building.CanPlace(earth, 3, 1), "Open ground beside the player takes one.");

        play.PointAt(2, 1).Use().Step(0.5);
        Check.Equal(5, play.Player.Bag.CountOf(Items.Earth), "Trying to wall oneself in spends nothing.");
        play.PointAt(3, 1).Step(0.1);
        Check.Equal(4, play.Player.Bag.CountOf(Items.Earth), "Placing one spends one.");
    }

    [Test]
    public static void ATorchIsSetAndTakenUpAgainByHand()
    {
        Play play = Digger().Hold(Items.Torch).Stand(1.5, 2.5).PointAt(2, 1).Use();
        play.Step(GameSession.Tick);
        Check.Equal(Tiles.Torch, play.World.GetTile(TileLayer.Object, 2, 1), "A torch is set on the tile aimed at.");
        Check.Equal(2, play.Player.Bag.CountOf(Items.Torch), "One of three is spent.");
        play.Use(false).Step(0.3);

        play.HoldNothing().Use();
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Object, 2, 1) == Tiles.None, 1), "A bare hand takes it up again.");
        play.Use(false);
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Torch) == 3, 3), "And it comes back to the hotbar.");
    }

    [Test]
    public static void TheBagStacksAndAPressIsSeenOnce()
    {
        var hotbar = new Bag();
        Check.Equal(0, hotbar.Add(Items.Earth, 150), "150 of earth fit.");
        Check.Equal(new ItemStack(Items.Earth, 99), hotbar[0], "The first slot fills to 99.");
        Check.Equal(new ItemStack(Items.Earth, 51), hotbar[1], "The rest go to the next.");
        Check.Equal(0, hotbar.Add(Items.Earth, 10), "More goes onto the stack that has room.");
        Check.Equal(61, hotbar[1].Count, "Not into a new slot.");
        Check.Equal(0, hotbar.Add(Items.WoodPick, 2), "Two picks fit.");
        Check.That(hotbar[2].Count == 1 && hotbar[3].Count == 1, "Each in a slot of its own: a pick does not stack.");
        Check.Equal(40, hotbar.Take(1, 40), "Forty are taken from a slot.");
        Check.Equal(21, hotbar.Take(1, 40), "Then only what is left.");
        Check.That(hotbar[1].IsEmpty, "And the slot is empty.");
        for (int i = 0; i < Bag.Slots; i++) hotbar.Add(Items.WoodPick, 1);
        Check.Equal(3, hotbar.Add(Items.WoodPick, 3), "When every slot of the bag is full, what does not fit is given back.");
        Check.That(!hotbar.Fits(Items.WoodPick) && !hotbar.Fits(Items.Earth), "And nothing more fits.");

        var input = new PlayerInput { UseHeld = true, UsePressed = true, InteractPressed = true, Slot = 3, MoveX = 1 };
        PlayerInput seen = input.Seen();
        Check.That(seen.UseHeld && seen.MoveX == 1, "What is held stays held after a step.");
        Check.That(!seen.UsePressed && !seen.InteractPressed && seen.Slot == null, "What was pressed is spent.");
    }

    /// <summary>
    /// The script of the tunnel: walk to the earth, dig three tiles east, walk in, set a torch. `eachTick` is
    /// called after every tick, for a test that wants to look at the run as it goes.
    /// </summary>
    public static ulong Tunnel(out Play play, Action<Play>? eachTick = null)
    {
        play = Digger();
        Play p = play;
        void Until(Func<bool> done, string what)
        {
            for (int tick = 0; tick < 600 && !done(); tick++)
            {
                p.Session.Step();
                eachTick?.Invoke(p);
            }
            Check.That(done(), what);
        }

        p.Walk(1, 0);
        Until(() => p.Player.Body.X > 3.6 * TS, "The player walks up to the earth.");
        for (int x = 4; x <= 6; x++)
        {
            int tile = x;
            p.Walk(0, 0).Hold(Items.WoodPick).PointAt(tile, 2).Use();
            Until(() => !p.World.IsWall(tile, 2), $"The player digs out the earth at ({tile}, 2).");
            p.Use(false).Walk(1, 0);
            Until(() => p.Player.Body.X > (tile + 0.6) * TS, "And walks into the gap.");
        }
        p.Walk(0, 0).Hold(Items.Torch).PointAt(5, 2).Use();
        Until(() => p.World.GetTile(TileLayer.Object, 5, 2) == Tiles.Torch, "The player sets a torch in the tunnel.");
        p.Use(false);
        for (int tick = 0; tick < 30; tick++)
        {
            p.Session.Step();
            eachTick?.Invoke(p);
        }
        return p.Session.Hash();
    }

    [Test]
    public static void AScriptedPlayerDigsATunnelAndSetsATorch()
    {
        ulong first = Tunnel(out Play play);
        for (int x = 4; x <= 6; x++) Check.That(play.World.IsOpen(x, 2), $"The tile ({x}, 2) is open: the tunnel is dug.");
        Check.That(play.World.IsWall(4, 1) && play.World.IsWall(4, 3), "The earth either side of it stands.");
        Check.Equal(Tiles.Torch, play.World.GetTile(TileLayer.Object, 5, 2), "A torch stands in it.");
        Check.That(play.Player.Bag.CountOf(Items.Earth) >= 2, "The player took up the earth they walked over.");
        Check.Equal(2, play.Player.Bag.CountOf(Items.Torch), "And has two torches left.");

        ulong second = Tunnel(out _);
        Check.Equal(first, second, "The same script, played again, gives the same world, player and drops.");
    }

    static ulong Wander(int seed, int ticks)
    {
        var map = new TextMap(
            "################",
            "#......ee......#",
            "#..@...ee..,,..#",
            "#......ee..,,..#",
            "#...eeeeee.....#",
            "#...e....e..  .#",
            "#...e....e.....#",
            "################");
        var play = new Play(map, seed);
        play.Give(Items.WoodPick).Give(Items.Torch, 20).Give(Items.Fence, 10).Give(Items.WoodSword).Give(Items.WoodBow);
        play.Spawn(Creatures.Mossback, 12.5, 2.5);
        play.Spawn(Creatures.Mossback, 6.5, 5.5);
        var intents = new Mulberry32(seed * 7919);
        for (int tick = 0; tick < ticks; tick++)
        {
            if (tick % 20 == 0)
            {
                play.Walk(intents.Below(3) - 1, intents.Below(3) - 1);
                play.Session.Input.AimX = play.Player.Body.X + intents.Between(-40.0, 40.0);
                play.Session.Input.AimY = play.Player.Body.Y + intents.Between(-40.0, 40.0);
                play.Session.Input.UseHeld = intents.Chance(0.7);
                play.Session.Input.Slot = intents.Below(Bag.Hotbar);
            }
            play.Session.Step();
        }
        return play.Session.Hash();
    }

    [Test]
    public static void TheSameIntentsForTenThousandTicksGiveTheSameWorld()
    {
        ulong first = Wander(3, 10_000), second = Wander(3, 10_000);
        Check.Equal(first, second, "The same seed and the same intents for 10,000 ticks give the same hash.");
        Check.That(first != Wander(4, 10_000), "Another seed and other intents give another.");
        Check.That(first != Wander(3, 9_999), "And one tick fewer gives another.");
    }
}
