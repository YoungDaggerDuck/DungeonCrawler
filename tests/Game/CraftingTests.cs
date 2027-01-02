// Crafting in the simulation (Game.Sim's Crafting, decision 0036): a recipe takes what it needs and gives what
// it makes, never what is worn; one made at a station needs that station within reach, which a level of crafting
// stretches; each making trains crafting, once the tick's makings are done; what finds no room lies at the feet;
// nothing is made or lost but what a recipe says; the preview shows a making before its tick; and a world with
// makings in it saves, loads and plays on as one played straight through.
using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class CraftingTests
{
    const int TS = World.TS;

    // A room of earth floor, the player near its west end.
    static readonly TextMap Room = new(
        "eeeeeeeeeeeeeeee",
        "e..............e",
        "e.@............e",
        "e..............e",
        "e..............e",
        "eeeeeeeeeeeeeeee");

    static RecipeKind Recipe(string name) => Recipes.Named(name)!;

    static int Id(string name) => Recipe(name).Id;

    [Test]
    public static void WhatIsHeldIsSpentLast()
    {
        var play = new Play(Room);
        Bag bag = play.Player.Bag;
        for (int i = 0; i < Bag.Slots; i++) bag.Put(i, ItemStack.Empty);
        // Wood in two slots of the hotbar, and the later one held: the one not held is spent first.
        bag.Put(2, new ItemStack(Items.Wood, 4));
        bag.Put(7, new ItemStack(Items.Wood, 4));
        bag.Put(20, new ItemStack(Items.Moss, 10));
        play.Hold(Items.Wood);
        play.Session.Input.Slot = 7;
        play.Step(0.05);
        Check.Equal(7, play.Player.Slot, "Slot 7, with wood in it, is held.");
        play.Ask(Order.Craft(Id("torches"), 3)).Step(0.05);
        Check.Equal(6, bag.CountOf(Items.Torch), "Three makings of torches were made.");
        Check.That(bag[2] == new ItemStack(Items.Wood, 1) && bag[7] == new ItemStack(Items.Wood, 4),
            $"The wood not held went first, and what is in the hand was not touched ({bag[2].Count} and {bag[7].Count} left).");
        play.Ask(Order.Craft(Id("torches"), 3)).Step(0.05);
        Check.That(bag[2].IsEmpty && bag[7] == new ItemStack(Items.Wood, 2), "Only when nothing else will do is the slot held spent.");
    }

    [Test]
    public static void ARecipeTakesWhatItNeedsAndGivesWhatItMakes()
    {
        var play = new Play(Room);
        Bag bag = play.Player.Bag;
        // Wood in the hotbar and in a row of the bag, stone in the bag: the bag's rows are spent before the hotbar.
        bag.Put(2, new ItemStack(Items.Wood, 4));
        bag.Put(15, new ItemStack(Items.Wood, 3));
        bag.Put(30, new ItemStack(Items.Stone, 5));
        play.Ask(Order.Craft(Id("workbench"))).Step(GameSession.Tick);

        Check.Equal(1, bag.CountOf(Items.Workbench), "A workbench was made.");
        Check.Equal(1, bag.CountOf(Items.Wood), "Six of the seven wood were taken.");
        Check.Equal(3, bag.CountOf(Items.Stone), "Two of the five stone were taken.");
        Check.That(bag[15].IsEmpty && bag[2] == new ItemStack(Items.Wood, 1), "The wood in the bag's row went first, and the hotbar's last.");
        Check.That(play.Notes.Any(n => n.Kind == NoteKind.Made && n.Item == Items.Workbench && n.Count == 1), "The player is told a workbench was made.");
        Check.Equal(1, play.Sounds.Count(s => s == "craft"), "Making sounds once.");

        // Torches are made two at a time, by hand.
        bag.Put(31, new ItemStack(Items.Moss, 2));
        play.Ask(Order.Craft(Id("torches"), times: 5)).Step(GameSession.Tick);
        Check.Equal(2, bag.CountOf(Items.Torch), "Asked five times over, torches are made as many times as there is wood for: once.");
        Check.Equal(0, bag.CountOf(Items.Wood), "The last wood is spent.");
        Check.Equal(1, bag.CountOf(Items.Moss), "And one moss.");
        Check.That(play.Notes.Any(n => n.Kind == NoteKind.Made && n.Item == Items.Torch && n.Count == 2), "The player is told two torches were made.");

        play.Ask(Order.Craft(Id("torches"))).Step(GameSession.Tick);
        Note refused = play.Notes.Last();
        Check.Equal(NoteKind.CannotMake, refused.Kind, "With no wood left, no torch is made, and the player is told why.");
        Check.Equal("Needs 1 more wood.", refused.Text, "It says what is missing.");
        Check.Equal(2, bag.CountOf(Items.Torch), "And nothing changed.");
        Check.Equal(1, bag.CountOf(Items.Moss), "Nothing at all.");

        play.Ask(Order.Craft(-1)).Ask(Order.Craft(Recipes.Count)).Ask(Order.Craft(Id("torches"), times: 0)).Step(GameSession.Tick);
        Check.Equal(refused, play.Notes.Last(), "A recipe there is not, or none times over, does nothing and says nothing.");
    }

    [Test]
    public static void AWorkbenchRecipeNeedsAWorkbenchNear()
    {
        var play = new Play(Room);
        Bag bag = play.Player.Bag;
        bag.Add(Items.Wood, 20);
        bag.Add(Items.Stone, 20);
        play.Stand(2.5, 2.5).Ask(Order.Craft(Id("stone-pick"))).Step(GameSession.Tick);
        Check.Equal(0, bag.CountOf(Items.StonePick), "With no workbench anywhere, a stone pick is not made.");
        Check.Equal("Needs a workbench near.", play.Notes.Last().Text, "And the player is told why.");
        Check.Equal(20, bag.CountOf(Items.Wood), "Nothing was taken.");

        // A workbench three tiles from the player, middle to middle.
        play.World.SetTile(TileLayer.Object, 5, 2, Tiles.Workbench);
        Check.That(play.Session.Crafting.StationNear("workbench"), "A workbench three tiles away is near.");
        play.Ask(Order.Craft(Id("stone-pick"))).Step(GameSession.Tick);
        Check.Equal(1, bag.CountOf(Items.StonePick), "With it near, the stone pick is made.");

        // Just past four tiles from its middle, it is not near; just within, it is.
        play.Stand(5.5 - Crafting.Within - 0.05, 2.5);
        Check.That(!play.Session.Crafting.StationNear("workbench"), "Four tiles and a little more from it, the workbench is not near.");
        play.Stand(5.5 - Crafting.Within + 0.05, 2.5);
        Check.That(play.Session.Crafting.StationNear("workbench"), "A little less than four, it is.");
        play.Stand(13.5, 3.5).Ask(Order.Craft(Id("stone-sword"))).Step(GameSession.Tick);
        Check.Equal(0, bag.CountOf(Items.StoneSword), "Walked away to the far end of the room, the player cannot make at the workbench.");
        Check.That(play.Session.Crafting.StationNear(""), "What is made by hand is made anywhere.");
        Check.That(!play.Session.Crafting.StationNear("no-such-tile"), "A station there is no tile for is never near.");
    }

    [Test]
    public static void EachMakingTrainsCrafting()
    {
        var play = new Play(Room);
        Bag bag = play.Player.Bag;
        bag.Add(Items.Wood, 20);
        bag.Add(Items.Moss, 20);
        play.Ask(Order.Craft(Id("torches"))).Step(GameSession.Tick);
        Check.Equal(Skills.CraftExperience, play.Player.ExperienceIn(Skill.Crafting), "A making teaches crafting its experience, whatever it makes: two torches are one making.");
        play.Ask(Order.Craft(Id("torches"), 5)).Step(GameSession.Tick);
        Check.Equal(6 * Skills.CraftExperience, play.Player.ExperienceIn(Skill.Crafting), "Five times over are five makings.");
        play.Ask(Order.Craft(Id("stone-pick"))).Step(GameSession.Tick);
        Check.Equal(6 * Skills.CraftExperience, play.Player.ExperienceIn(Skill.Crafting), "A making refused teaches nothing.");
        Check.That(Skills.All.Where(k => k.Skill != Skill.Crafting).All(k => play.Player.ExperienceIn(k.Skill) == 0), "And making teaches no other skill.");
        Check.That(play.Notes.Any(n => n.Kind == NoteKind.LevelUp && n.Text == "Crafting is now level 2."), "Crafting's second level is told as a note.");
    }

    [Test]
    public static void ALevelOfCraftingLetsAStationStandFartherOff()
    {
        var play = new Play(Room);
        play.World.SetTile(TileLayer.Object, 9, 2, Tiles.Workbench);
        play.Stand(9.5 - Crafting.Within - 0.1, 2.5);
        Check.That(!play.Session.Crafting.StationNear("workbench") && play.Session.Crafting.NearestStation() == null,
            "At crafting's first level, a workbench a little more than four tiles off is not near.");
        play.Player.Train(Skill.Crafting, Skills.ExperienceFor(3));
        Check.Equal(3, play.Player.LevelIn(Skill.Crafting), "The player is trained to crafting's third level.");
        Check.That(play.Session.Crafting.StationNear("workbench"), "Then it is: a station is reached from 8% farther.");
        Check.Equal<(int, int)?>((9, 2), play.Session.Crafting.NearestStation(), "And it is the nearest station.");
        play.Stand(9.5 - Crafting.Within * (1 + 2 * Skills.CraftingPerLevel) - 0.05, 2.5);
        Check.That(!play.Session.Crafting.StationNear("workbench"), "But no farther than that.");
        play.World.SetTile(TileLayer.Object, 3, 2, Tiles.Workbench);
        play.Stand(5.5, 2.5);
        Check.Equal<(int, int)?>((3, 2), play.Session.Crafting.NearestStation(), "Of two workbenches near, the nearer is the nearest.");
    }

    [Test]
    public static void EveryMakingOfATickSeesOneReachAsThePreviewDoes()
    {
        var play = new Play(Room);
        Bag bag = play.Player.Bag;
        bag.Add(Items.Wood, 20);
        bag.Add(Items.Moss, 20);
        bag.Add(Items.Stone, 20);
        play.World.SetTile(TileLayer.Object, 9, 2, Tiles.Workbench);
        play.Stand(9.5 - Crafting.Within * (1 + Skills.CraftingPerLevel / 2), 2.5);
        play.Player.Train(Skill.Crafting, Skills.ExperienceFor(2) - 1);
        Check.That(!play.Session.Crafting.StationNear("workbench"), "One short of crafting's second level, the workbench is just out of reach.");
        // Torches by hand, which bring the second level, and then a stone pick at the workbench, in one tick.
        play.Session.Orders.Add(Order.Craft(Id("torches")));
        play.Session.Orders.Add(Order.Craft(Id("stone-pick")));
        Bag foreseen = play.Session.Orders.Preview(bag);
        int torches = foreseen.CountOf(Items.Torch), picks = foreseen.CountOf(Items.StonePick), wood = foreseen.CountOf(Items.Wood);
        play.Step(GameSession.Tick);
        Check.Equal(2, play.Player.LevelIn(Skill.Crafting), "The torches brought crafting's second level.");
        Check.That(bag.CountOf(Items.Torch) == torches && bag.CountOf(Items.StonePick) == picks && bag.CountOf(Items.Wood) == wood,
            $"The tick made what the preview showed ({bag.CountOf(Items.Torch)} torches and {bag.CountOf(Items.StonePick)} picks, foreseen {torches} and {picks}).");
        Check.Equal(0, picks, "The level came once the tick's makings were done, so the pick was not made in it.");
        play.Ask(Order.Craft(Id("stone-pick"))).Step(GameSession.Tick);
        Check.Equal(1, bag.CountOf(Items.StonePick), "At the next tick it is: the workbench is in reach now.");
    }

    [Test]
    public static void WhatIsWornIsNeverTakenForAMaking()
    {
        var play = new Play(Room);
        Bag bag = play.Player.Bag;
        bag.Put(Bag.FirstGear, new ItemStack(Items.MossHood, 1));
        Check.That(bag[Bag.FirstGear] == new ItemStack(Items.MossHood, 1), "A moss hood is worn.");
        bag.Add(Items.MossHood, 1);
        Check.Equal(1, bag.CountInSlots(Items.MossHood), "What is worn is not counted as carried for a making.");
        Check.Equal(1, bag.TakeOut(Items.MossHood, 2, play.Player.Slot), "Nor taken for one: only the hood carried.");
        Check.That(bag[Bag.FirstGear] == new ItemStack(Items.MossHood, 1), "The hood worn is worn still.");
    }

    [Test]
    public static void TheFirstThingsToWearAreMadeAtAWorkbench()
    {
        var play = new Play(Room);
        Bag bag = play.Player.Bag;
        bag.Add(Items.Wood, 10);
        bag.Add(Items.Moss, 20);
        bag.Add(Items.Stone, 10);
        play.Ask(Order.Craft(Id("moss-hood"))).Step(GameSession.Tick);
        Check.Equal(0, bag.CountOf(Items.MossHood), "With no workbench near, no hood is made.");
        play.World.SetTile(TileLayer.Object, 4, 2, Tiles.Workbench);
        foreach (string name in new[] { "moss-hood", "moss-tunic", "moss-leggings", "pebble-charm" })
        {
            play.Ask(Order.Craft(Id(name))).Step(GameSession.Tick);
            Check.Equal(1, bag.CountOf(Items.Named(name)!.Id), $"At a workbench, the {name} is made.");
        }
        Check.That(bag.CountOf(Items.Wood) == 10 - 1 - 2 - 1 && bag.CountOf(Items.Moss) == 20 - 3 - 5 - 4 - 1 && bag.CountOf(Items.Stone) == 10 - 3,
            "Of moss and wood, and stone for the charm, as the recipes say.");
    }

    [Test]
    public static void WhatDoesNotFitIsLeftAtTheFeet()
    {
        var play = new Play(Room);
        Bag bag = play.Player.Bag;
        // Every slot full: a whole stack of wood, one of moss, and earth in all the rest.
        bag.Put(0, new ItemStack(Items.Wood, 99));
        bag.Put(1, new ItemStack(Items.Moss, 99));
        for (int i = 2; i < Bag.Slots; i++) bag.Put(i, new ItemStack(Items.Earth, 99));
        play.Ask(Order.Craft(Id("torches"))).Step(GameSession.Tick);

        Check.Equal(98, bag.CountOf(Items.Wood), "The wood was taken.");
        Check.Equal(0, bag.CountOf(Items.Torch), "But the torches found no room in the bag.");
        Drop? lies = play.Session.Drops.All.SingleOrDefault(d => d.Item == Items.Torch);
        Check.That(lies is { Count: 2 }, "They lie on the ground, both of them.");
        Check.That(Math.Abs(lies!.Body.X - play.Player.Body.X) < TS && Math.Abs(lies.Body.Y - play.Player.Body.Y) < TS, "At the player's feet.");
        Check.That(play.Notes.Any(n => n.Kind == NoteKind.NoRoom && n.Item == Items.Torch && n.Count == 2), "And the player is told there was no room.");
    }

    [Test]
    public static void ThePreviewShowsAMakingBeforeItsTick()
    {
        var play = new Play(Room);
        Bag bag = play.Player.Bag;
        bag.Add(Items.Wood, 9);
        bag.Add(Items.Stone, 9);
        play.World.SetTile(TileLayer.Object, 4, 3, Tiles.Workbench);
        play.Ask(Order.Craft(Id("workbench"))).Ask(Order.Click(0)).Ask(Order.Craft(Id("stone-pick"), times: 2));
        Bag preview = play.Session.Orders.Preview(bag);
        Check.Equal(0, bag.CountOf(Items.Workbench), "The making has not happened before its tick.");
        Check.Equal(1, preview.CountOf(Items.Workbench), "But the preview shows the workbench made.");
        Check.That(!preview.Lifted.IsEmpty, "And the stack lifted after it.");
        int notesBefore = play.Notes.Count, soundsBefore = play.Sounds.Count, dropsBefore = play.Session.Drops.All.Count;
        play.Step(GameSession.Tick);
        Check.That(bag.SameAs(preview), "After the tick, the bag is what the preview showed.");
        Check.That(play.Notes.Count > notesBefore && play.Sounds.Count > soundsBefore, "The tick, and not the preview, said and sounded the makings.");
        Check.Equal(dropsBefore, play.Session.Drops.All.Count, "The preview laid nothing on the ground.");
    }

    [Test]
    public static void NothingIsMadeOrLostButWhatARecipeSays()
    {
        var random = new Mulberry32(20261211);
        for (int run = 0; run < 200; run++)
        {
            var play = new Play(Room, seed: run + 1);
            Bag bag = play.Player.Bag;
            if (random.Chance(0.5)) play.World.SetTile(TileLayer.Object, 3 + random.Below(10), 1 + random.Below(3), Tiles.Workbench);
            // A bag of anything, often nearly full, so that some makings find no room.
            int filled = random.Below(Bag.Slots + 1);
            for (int i = 0; i < filled; i++)
            {
                ushort item = (ushort)(1 + random.Below(Items.Count - 1));
                bag.Put(random.Below(Bag.Slots), new ItemStack(item, 1 + random.Below(Items.Of(item).Stack)));
            }
            if (random.Chance(0.3)) bag.Resume(new ItemStack(Items.Wood, 1 + random.Below(20)), random.Below(Bag.Slots));
            for (int step = 0; step < 12; step++)
            {
                play.Stand(1.5 + random.Below(140) / 10.0, 1.5 + random.Below(30) / 10.0);
                Dictionary<ushort, int> before = Held(play);
                int made = 0;
                Action<Note> count = note => { if (note.Kind == NoteKind.Made) made += note.Count; };
                play.Session.Noted += count;
                RecipeKind recipe = Recipes.Of(random.Below(Recipes.Count));
                play.Ask(Order.Craft(recipe.Id, 1 + random.Below(6))).Step(GameSession.Tick);
                play.Session.Noted -= count;
                Dictionary<ushort, int> after = Held(play);
                int times = made / recipe.Count;
                Check.Equal(made, times * recipe.Count, "What is made is a whole number of makings.");
                foreach (ItemKind item in Items.All.Skip(1))
                {
                    int expected = before.GetValueOrDefault(item.Id);
                    if (item.Name == recipe.Makes) expected += times * recipe.Count;
                    foreach ((string need, int n) in recipe.Needs)
                        if (need == item.Name) expected -= times * n;
                    Check.Equal(expected, after.GetValueOrDefault(item.Id), $"Run {run}, step {step}: of {item.Name}, carried and lying, there is just what the recipe '{recipe.Name}' made of it and took.");
                }
            }
        }
    }

    // How many of each item the player carries, lifted stack and all, and how many lie on the ground.
    static Dictionary<ushort, int> Held(Play play)
    {
        var counts = new Dictionary<ushort, int>();
        foreach (ItemKind item in Items.All.Skip(1)) counts[item.Id] = play.Player.Bag.CountOf(item.Id);
        foreach (Drop drop in play.Session.Drops.All) counts[drop.Item] = counts.GetValueOrDefault(drop.Item) + drop.Count;
        return counts;
    }

    // Of a seed's first cave: a free tile two from the player for the workbench; a block of its pillar of stone; and a free tile beside that.
    static ((int X, int Y) Bench, (int X, int Y) Stone, (int X, int Y) From) Places(int seed)
    {
        StartRoom room = new Plan(seed).Room;
        HashSet<(int X, int Y)> free = [.. room.Open.Except(room.Torches)];
        (int X, int Y) Beside((int X, int Y) t) => new[] { (t.X - 1, t.Y), (t.X + 1, t.Y), (t.X, t.Y + 1), (t.X, t.Y - 1) }.FirstOrDefault(free.Contains, (99, 99));
        (int X, int Y) stone = room.Pillar.First(p => Beside(p) != (99, 99));
        return (free.Except(room.Roots).Except(room.Stones).First(static t => Math.Abs(t.X) + Math.Abs(t.Y) == 2), stone, Beside(stone));
    }

    /// <summary>
    /// One tick of a scripted run in seed 1's start room: the player is given wood and stone, makes a workbench,
    /// sets it down, makes a stone pick at it, and digs the stone pillar with it. Every intent and order is
    /// written from the tick alone, so a session loaded midway is driven as one played straight through.
    /// </summary>
    static void Script(GameSession s, int tick)
    {
        var input = new PlayerInput { AimX = s.Player.Body.X, AimY = s.Player.Body.Y };
        // Where the workbench goes, and the stone and where one stands beside it, are the first cave's own (decision 0248).
        ((int X, int Y) bench, (int X, int Y) stone, (int X, int Y) from) = Places(s.World.Seed);
        switch (tick)
        {
            case 1: s.Orders.Add(Order.Command("/give wood 12")); s.Orders.Add(Order.Command("/give stone 6")); break;
            case 10: s.Orders.Add(Order.Craft(Id("workbench"))); break;
        }
        if (tick is >= 20 and < 30)
        {
            // Hold the workbench and set it down two tiles south of the player, out of the way to the pillar.
            int slot = s.Player.Bag.SlotOf(Items.Workbench);
            if (slot is >= 0 and < Bag.Hotbar) input.Slot = slot;
            (input.AimX, input.AimY, input.UseHeld) = ((bench.X + 0.5) * TS, (bench.Y + 0.5) * TS, tick >= 22);
        }
        if (tick == 40) s.Orders.Add(Order.Craft(Id("stone-pick")));
        if (tick >= 60)
        {
            // Beside the pillar, dig it with the stone pick.
            if (tick == 60) s.Player.StandAt((from.X + 0.5) * TS, (from.Y + 0.5) * TS);
            int slot = s.Player.Bag.SlotOf(Items.StonePick);
            if (slot is >= 0 and < Bag.Hotbar) input.Slot = slot;
            (input.AimX, input.AimY, input.UseHeld) = ((stone.X + 0.5) * TS, (stone.Y + 0.5) * TS, true);
        }
        s.Input = input;
    }

    [Test]
    public static void MakingsAreSavedLoadedAndPlayedOnAsPlayedStraightThrough()
    {
        const int RunTicks = 700;
        GameSession straight = NewGame.Start(1);
        var hashes = new Dictionary<int, ulong>();
        for (int tick = 0; tick < RunTicks; tick++)
        {
            Script(straight, tick);
            straight.Step();
            if (straight.Flight.All.Count == 0 && straight.Digging.Count == 0) hashes[tick + 1] = straight.Hash();
        }
        Check.Equal(Tiles.Workbench, straight.World.GetTile(TileLayer.Object, Places(1).Bench.X, Places(1).Bench.Y), "The run made a workbench and set it down.");
        Check.Equal(1, straight.Player.Bag.CountOf(Items.StonePick), "It made a stone pick at it.");
        Check.Equal(Tiles.None, straight.World.GetTile(TileLayer.Wall, Places(1).Stone.X, Places(1).Stone.Y), "And dug the stone pillar with it.");
        ulong end = straight.Hash();

        int[] moments = [.. new[] { 15, 35, 50, 120 }.Select(at => hashes.Keys.Where(k => k >= at).Min())];
        foreach (int at in moments)
        {
            using var temp = new TempFolder("crafting");
            var storage = new Storage(temp.Folder);
            OpenedWorld first = SavedGame.Begin(storage, 1, "w");
            for (int tick = 0; tick < at; tick++) { Script(first.Session, tick); first.Session.Step(); }
            Check.Equal(hashes[at], first.Session.Hash(), $"Up to tick {at}, the world being saved plays as the one played straight through.");
            Check.That(first.Saving.SaveNow().Done, $"The world is saved at tick {at}.");
            first.Dispose();
            using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
            Check.Equal(hashes[at], again.Session.Hash(), $"Opened again, it is the world saved at tick {at}.");
            for (int tick = at; tick < RunTicks; tick++) { Script(again.Session, tick); again.Session.Step(); }
            Check.Equal(end, again.Session.Hash(), $"Saved at tick {at}, loaded and played on, it ends as the world played straight through.");
            again.Saving.SaveNow();
        }
    }
}
