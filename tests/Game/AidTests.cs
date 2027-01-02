// Useful things for iron and steel that are no weapon (decision 0286; Content's Items.Aids.cs, Game.Sim's Trinkets.Aids.cs, Player.Hook.cs and Dowsing.cs): what each of them says it does.

using Engine;
using Engine.Graphics;
using Engine.Platform;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class AidTests
{
    const int TS = World.TS;

    static Play Field(char of = '.', int seed = 1)
    {
        Play p = new(new TextMap([.. Enumerable.Repeat(new string(of, 64), 24)]), seed: seed);
        p.Player.StandAt(12.5 * TS, 10.5 * TS);
        return p;
    }

    static Play Wears(Play p, params ushort[] items)
    {
        for (int k = 0; k < items.Length; k++) p.Player.Bag.Put(Bag.FirstGear + 3 + k, new ItemStack(items[k], 1));
        return p;
    }

    [Test]
    public static void EachIsMadeOfWhatThereIsByThen()
    {
        string[] names = [.. Items.All.Where(static i => Items.IsAid(i.Id)).Select(static i => i.Name)];
        Check.Equal(Items.AidKinds, names.Length, "Ten of them.");
        foreach (string name in names)
        {
            Check.That(Items.Named(name)!.Says.Length is > 10 and < 90, $"It says what it does in a line: {Items.Named(name)!.Says}");
            RecipeKind way = Recipes.All.Single(r => r.Makes == name);
            Check.That(way.Needs.Length is >= 2 and <= 3 && way.Needs.All(static n => Items.Named(n.Item) != null), $"A {name} is made of a few things there are.");
        }
    }

    [Test]
    public static void AnOreHammerBreaksAnyLumpInABlowAndNothingElse()
    {
        foreach (ushort lump in Tiles.All.Where(static t => Tiles.IsLump(t.Id)).Select(static t => t.Id))
        {
            Play p = Field();
            p.World.SetTile(TileLayer.Object, 13, 10, lump);
            p.Give(Items.OreHammer).Hold(Items.OreHammer).PointAt(13, 10).Use().Step(0.5);
            Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Object, 13, 10), $"A {Tiles.Of(lump).Name} is gone at a blow.");
            Check.That(p.Session.Drops.All.Count > 0 || p.Player.Bag.CountOf(Items.Named(Tiles.Of(lump).Drops)!.Id) > 0, "And its ore lies there.");
        }
        Play q = Field();
        q.World.SetTile(TileLayer.Wall, 13, 10, Tiles.StoneWall);
        q.Give(Items.OreHammer).Hold(Items.OreHammer).PointAt(13, 10).Use().Step(3);
        Check.That(q.World.IsWall(13, 10), "It digs no rock.");
    }

    [Test]
    public static void AGreatLumpIsAMiddlingOneThenAndThatASmallOne()
    {
        // (Until this decision a great one, which lies over two tiles, was gone whole at the first break, and two thirds of its ore with it: decision 0187 had said otherwise.)
        foreach (int struck in new[] { 0, 1 })
        {
            Play p = Field();
            ushort Lump(string size) => Tiles.Named($"copper-lump-stone-{size}")!.Id;
            for (int k = 0; k < 2; k++) p.World.SetTile(TileLayer.Object, 20 + k, 10, Lump("great"), Tiles.PartState(Lump("great"), k, 0));
            void Breaks()
            {
                for (int k = 0; k < 60 && p.Session.Digging.Strike(20 + struck, 10, 300) != Strike.Broke; k++) { }
            }
            Breaks();
            Check.Equal(Lump("middling"), p.World.GetTile(TileLayer.Object, 20 + struck, 10), "A great lump leaves a middling one where it was struck.");
            Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Object, 21 - struck, 10), "And nothing beside it.");
            Breaks();
            Check.Equal(Lump("small"), p.World.GetTile(TileLayer.Object, 20 + struck, 10), "That one leaves a small one.");
            Breaks();
            Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Object, 20 + struck, 10), "And that nothing.");
            Check.That(p.Session.Drops.All.Count >= 3, "Each gave of its ore.");
        }
    }

    [Test]
    public static void WhatIsUsedUpIsSeenInTheHandThatTakesIt()
    {
        var art = new ArtLibrary();
        int seen = 0;
        foreach (ItemKind kind in Items.All.Where(static i => i.Wear == Wear.None && i.Trick == Trick.None && (i.Drinks > 0 || i.Hurries > 0 || i.Meal != MealKind.None || i.Hearts > 0 || i.Draught != Draught.None)))
        {
            SipArt.Look? look = art.Sips.At(kind.Id);
            Check.That(look != null, $"Something of {kind.Name} is seen in the hand.");
            foreach (PixelCanvas picture in new[] { look!.Lifted, look.Before, look.Aside, look.AsideLeft })
                Check.That(picture.Width <= 8 && picture.Height <= 8 && picture.Pixels.ToArray().Any(static p => p >> 24 == 255), $"{kind.Name}: small, and there.");
            Check.That(look.Bits.Distinct().Count() == 3, $"{kind.Name}: three tones of its own.");
            seen++;
        }
        Check.That(seen > 25, $"All there is to drink, eat and bind on ({seen}).");
        // The last of a stack is gone from its slot by the time it is seen; and who does something else has put it away.
        foreach (string name in new[] { "bandage", "apple", "tea-flask" })
        {
            var h = new Hands(NewGame.Start(4), art);
            h.Session.Spawning.Quiet = true;
            h.For(0.3);
            h.Player.Bag.Put(h.Player.Slot, new ItemStack(Items.Named(name)!.Id, 1));
            h.Player.Health = 20;
            h.Frame().Button(true).Frame().Button(false).For(0.2);
            Check.That(h.Player.Bag[h.Player.Slot].IsEmpty, $"The one {name} there was is used up.");
            SipArt.Look look = art.Sips.At(Items.Named(name)!.Id)!;
            Check.That(h.Playing.Scene.Movers.Any(m => m.Picture == look.Lifted || m.Picture == look.Before || m.Picture == look.Aside || m.Picture == look.AsideLeft), $"And yet it is seen in the hand ({name}).");
            h.For(0.7);
            Check.That(!h.Playing.Scene.Movers.Any(m => m.Picture == look.Lifted || m.Picture == look.Before || m.Picture == look.Aside || m.Picture == look.AsideLeft), "Until it is done.");
        }
    }

    [Test]
    public static void ARunnersBeltGathersWayAndLosesItAtATurn()
    {
        double Far(Play p, double seconds)
        {
            double x = p.Player.Body.X, y = p.Player.Body.Y;
            p.Step(seconds);
            return Math.Sqrt((p.Player.Body.X - x) * (p.Player.Body.X - x) + (p.Player.Body.Y - y) * (p.Player.Body.Y - y)) / seconds;
        }
        Play p = Wears(Field(), Items.RunnersBelt);
        p.Player.StandAt(3.5 * TS, 10.5 * TS);
        p.Walk(1, 0).Step(0.3);
        double first = Far(p, 0.5);
        p.Step(3.5);
        double later = Far(p, 0.5);
        Check.That(later / first is > 1.32 and < 1.50, $"After four seconds straight on they are well faster: {first:0} and {later:0} pixels a second.");
        Check.That(p.Session.Trinkets.Racing <= Trinkets.RaceMost + 1e-9, "And there is an end to it.");
        p.Walk(0, 1).Step(0.25);
        Check.That(p.Session.Trinkets.Racing < 0.25, "At a turn most of it is gone.");
        p.Walk(0, 0).Step(0.3);
        Check.Equal(0.0, p.Session.Trinkets.Racing, "And standing still all of it.");
    }

    [Test]
    public static void AKiteShieldLetsNothingOfEveryFourthBlowThrough()
    {
        Play p = Wears(Field(), Items.KiteShield);
        p.Step(0.1);
        Check.Equal(7, p.Player.Armour, "Seven armour.");
        int stopped = 0;
        p.Session.Trinkets.Told += (what, _, _) => stopped += what == TrinketMoment.ShieldStops ? 1 : 0;
        List<double> lost = [];
        for (int k = 0; k < 12; k++)
        {
            p.Player.Health = 100;
            double x = p.Player.Body.X;
            p.Session.Fighting.Land(p.Player, new Hit(20, 200, 0, null));
            lost.Add(100 - p.Player.Health);
            p.Ticks(4);
            Check.That(Math.Abs(p.Player.Body.X - x) < 1, "No hit pushes them back.");
            p.Step(1.2);
        }
        Check.Equal(3, stopped, "Three of twelve.");
        for (int k = 0; k < 12; k++) Check.That(k % 4 == 3 ? lost[k] == 0 : lost[k] > 5, $"Every fourth does nothing: {string.Join(", ", lost.Select(static l => l.ToString("0.0")))}.");
    }

    [Test]
    public static void NightBootsAreQuickInTheDarkAlone()
    {
        double Far(bool boots, bool torch, char ground)
        {
            Play p = Field(ground);
            if (boots) Wears(p, Items.NightBoots);
            if (torch)
                for (int x = 12; x < 30; x += 3) p.World.SetTile(TileLayer.Object, x, 9, Tiles.Torch);
            p.Walk(1, 0).Step(0.3);
            double from = p.Player.Body.X;
            p.Step(1.5);
            return p.Player.Body.X - from;
        }
        double plain = Far(false, false, '.');
        Check.That(Far(true, false, '.') / plain is > 1.33 and < 1.37, "A third as fast again where it is dark.");
        Check.That(Math.Abs(Far(true, true, '.') / plain - 1) < 0.01, "By torchlight no faster than anybody.");
        Check.That(Math.Abs(Far(true, false, '^') / plain - 1) < 0.01, "Nor under the open sky.");
    }

    [Test]
    public static void ARodTurnsToOreAndToTheOneBesideIt()
    {
        Play p = Field();
        p.World.SetTile(TileLayer.Wall, 20, 10, Tiles.Named("stone-copper-wall")!.Id);
        p.World.SetTile(TileLayer.Wall, 12, 22, Tiles.Named("slate-iron-wall")!.Id);
        p.World.SetTile(TileLayer.Wall, 60, 10, Tiles.Named("stone-copper-wall")!.Id);
        p.Give(Items.DowsingRod).Hold(Items.DowsingRod);
        int slot = p.Player.Slot;
        Check.Equal((20.5 * TS, 10.5 * TS), Dowsing.Nearest(p.World, p.Player.Body.X, p.Player.Body.Y, Dowsing.Wanted(p.Player.Bag, slot))!.Value, "To the nearest, whatever it is.");
        p.Player.Bag.Put(slot + 1, new ItemStack(Items.Named("iron-ore")!.Id, 1));
        Check.Equal((12.5 * TS, 22.5 * TS), Dowsing.Nearest(p.World, p.Player.Body.X, p.Player.Body.Y, Dowsing.Wanted(p.Player.Bag, slot))!.Value, "With iron in the slot beside it, to iron.");
        p.Player.Bag.Put(slot + 1, new ItemStack(Items.Torch, 1));
        Check.Equal(Items.None, Dowsing.Wanted(p.Player.Bag, slot), "What is no ore is no wish.");
        p.Player.Bag.Put(slot + 1, new ItemStack(Items.Named("lodestone")!.Id, 1));
        Check.That(Dowsing.Nearest(p.World, p.Player.Body.X, p.Player.Body.Y, Dowsing.Wanted(p.Player.Bag, slot)) == null, "And of what is not near there is nothing.");
    }

    [Test]
    public static void ABellRingsForAChestNobodyHasOpened()
    {
        Play p = Field();
        int rang = 0;
        (double X, double Y) at = default;
        p.Session.Trinkets.Told += (what, x, y) =>
        {
            if (what != TrinketMoment.Tolls) return;
            rang++;
            at = (x, y);
        };
        Chests.Lay(p.World, 24, 10, 0);
        Check.That(Chests.IsUnopened(p.World, 24, 10), "There is a chest nobody has opened.");
        p.Step(5);
        Check.Equal(0, rang, "Without a bell nothing rings.");
        p.Give(Items.ChestBell).Step(5);
        Check.That(rang >= 2, $"With one in the bag it rings now and then: {rang} times in five seconds.");
        Check.That(at.X > p.Player.Body.X + 10 && Math.Abs(at.Y - p.Player.Body.Y) < 12, "On the side it lies.");
        int far = rang;
        rang = 0;
        p.Player.StandAt(22.5 * TS, 10.5 * TS);
        p.Step(5);
        Check.That(rang > far + 1, $"Nearer it rings oftener: {rang} times.");
        p.World.SetTile(TileLayer.Object, 24, 10, Tiles.None);
        p.World.SetTile(TileLayer.Object, 25, 10, Tiles.None);
        rang = 0;
        p.Step(5);
        Check.That(rang <= 1, "And with no chest there it is still.");
    }

    [Test]
    public static void AFlaskHasSixGulpsAndIsFilledWhereThereIsFreshWater()
    {
        Play p = Field();
        ushort flask = Items.BigFlask;
        p.Give(flask).Hold(flask).PointAt(14, 10);
        for (int k = 1; k <= 6; k++)
        {
            p.Player.Health = 30;
            p.Use().Ticks(2).Use(false).Step(1);
            Check.Equal(55.0, p.Player.Health, $"Gulp {k} is two and a half hearts.");
            Check.Equal(k, p.Player.Bag.Gulped, "And it is counted.");
        }
        p.Player.Health = 30;
        p.Use().Ticks(2).Use(false).Step(1);
        Check.Equal(30.0, p.Player.Health, "Then it is empty.");
        Check.That(p.Notes.Any(static n => n.Text.StartsWith("Empty", StringComparison.Ordinal)), "And says so.");
        Check.Equal(1, p.Player.Bag.CountOf(flask), "The flask itself stays.");

        // The sea does not fill it, a pond does, and so does a spring in the rock.
        foreach ((ushort ground, bool fills) in new[] { (Tiles.SeaShallows, false), (Tiles.PoolWater, true) })
        {
            p.World.SetTile(TileLayer.Ground, 14, 10, ground);
            p.Use().Ticks(2).Use(false).Step(1);
            Check.Equal(fills ? 0 : 6, p.Session.Trinkets.Gulped, $"{Tiles.Of(ground).Name} {(fills ? "fills" : "does not fill")} it.");
        }
        Check.Equal(30.0, p.Player.Health, "Filling it is not drinking.");
        p.Use().Ticks(2).Use(false).Step(1);
        Check.Equal(55.0, p.Player.Health, "Full, one drinks again, water or no water.");
        p.World.SetTile(TileLayer.Wall, 14, 10, Tiles.SpringWall);
        p.Use().Ticks(2).Use(false).Step(1);
        Check.Equal(0, p.Session.Trinkets.Gulped, "A spring in the rock fills it too.");
        // And whoever is whole drinks nothing.
        p.World.SetTile(TileLayer.Wall, 14, 10, Tiles.None);
        p.World.SetTile(TileLayer.Ground, 14, 10, Tiles.StoneGround);
        p.Player.Health = p.Player.MaxHealth;
        p.Use().Ticks(2).Use(false).Step(1);
        Check.Equal(0, p.Session.Trinkets.Gulped, "Whoever is whole leaves it full.");
    }

    [Test]
    public static void WithSilverOnAWoundNothingBurnsOrPoisons()
    {
        Play p = Field();
        p.Player.Health = 50;
        p.Player.Suffer(Ailment.Poisoned, 9);
        p.Player.Suffer(Ailment.Burns, 9);
        p.Give(Items.SilverBandage, 2).Hold(Items.SilverBandage).Use().Ticks(2).Use(false).Ticks(2);
        Check.That(p.Player.Health is >= 69 and <= 70, $"Two hearts: {p.Player.Health:0.0}.");
        Check.That(!p.Player.Ails(Ailment.Poisoned) && !p.Player.Ails(Ailment.Burns), "What burnt and poisoned them is over.");
        p.Player.Suffer(Ailment.Poisoned, 9);
        p.Player.Suffer(Ailment.Burns, 9);
        p.Player.Suffer(Ailment.Slowed, 2);
        Check.That(!p.Player.Ails(Ailment.Poisoned) && !p.Player.Ails(Ailment.Burns) && p.Player.Ails(Ailment.Slowed), "And does not take hold again; slow they may still be.");
        p.Step(Items.Of(Items.SilverBandage).Clears + 0.2);
        p.Player.Suffer(Ailment.Poisoned, 3);
        Check.That(p.Player.Ails(Ailment.Poisoned), "After a while it does.");
    }

    [Test]
    public static void AGrapnelIsThrownAgainInTheAir()
    {
        // A chasm with a wall on its far side, and another wall off to one side half way over.
        Play p = Field();
        for (int y = 4; y < 20; y++)
            for (int x = 14; x < 22; x++) p.World.SetTile(TileLayer.Ground, x, y, Tiles.None);
        for (int y = 4; y < 20; y++) p.World.SetTile(TileLayer.Wall, 23, y, Tiles.StoneWall);
        for (int x = 14; x < 23; x++) p.World.SetTile(TileLayer.Wall, x, 3, Tiles.StoneWall);
        for (int x = 14; x < 22; x++) p.World.SetTile(TileLayer.Ground, x, 4, Tiles.StoneGround);
        p.Give(Items.Grapnel).Hold(Items.Grapnel).AimAt(23.5, 10.5).Use().Ticks(2).Use(false);
        Check.That(p.StepUntil(() => p.Player.Going.Kind == GoingKind.Hauled && p.Player.Body.X > 15.5 * TS, 2), "It bites, and pulls them out over the chasm.");
        p.AimAt(18.5, 3.5).Use().Ticks(2).Use(false);
        Check.That(p.Player.Second.Kind == GoingKind.Throws && p.Player.Going.Kind == GoingKind.Hauled, "A second line flies while the first still pulls.");
        Check.That(p.StepUntil(() => !p.Player.IsGoing, 3), "And then that one has them.");
        Check.That(p.Player.Body.Y < 5.2 * TS && p.Player.Body.X is > 15 * TS and < 21 * TS, $"They stand under the other wall: {p.Player.Body.X / TS:0.0}, {p.Player.Body.Y / TS:0.0}.");

        // A magpie's hook has one line, and is thrown less far.
        Play q = Field();
        q.World.SetTile(TileLayer.Wall, 22, 10, Tiles.StoneWall);
        q.Give(Items.MagpiesHook).Hold(Items.MagpiesHook).AimAt(22.5, 10.5).Use().Ticks(2).Use(false).Step(1.5);
        Check.That(q.Player.Body.X < 13 * TS, "Ten tiles are too far for a magpie's hook.");
        q.Give(Items.Grapnel).Hold(Items.Grapnel).Use().Ticks(2).Use(false).Step(1.5);
        Check.That(q.Player.Body.X > 20 * TS, "And not for a grapnel.");
    }

    [Test]
    public static void AllOfItIsSavedAndPlayedOn()
    {
        using var temp = new TempFolder("aids");
        var storage = new Storage(temp.Folder);
        using (OpenedWorld world = SavedGame.Begin(storage, 4, "w"))
        {
            GameSession s = world.Session;
            s.Spawning.Quiet = true;
            s.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.RunnersBelt, 1));
            s.Player.Bag.Put(Bag.FirstGear + 4, new ItemStack(Items.KiteShield, 1));
            s.Player.Bag.Put(0, new ItemStack(Items.BigFlask, 1));
            s.Player.Bag.Put(1, new ItemStack(Items.SilverBandage, 3));
            s.Player.Health = 40;
            s.Input.UseHeld = s.Input.UsePressed = true;
            for (int k = 0; k < 3; k++) s.Step();
            s.Input.UseHeld = s.Input.UsePressed = false;
            for (int k = 0; k < 70; k++) s.Step();
            s.Fighting.Land(s.Player, new Hit(3, 0, 0, null));
            s.Player.Suffer(Ailment.Poisoned, 4);
            s.Input.Slot = 1;
            s.Input.UseHeld = s.Input.UsePressed = true;
            for (int k = 0; k < 3; k++) s.Step();
            s.Input.UseHeld = s.Input.UsePressed = false;
            s.Input.MoveX = 1;
            for (int k = 0; k < 20; k++) s.Step();
            Check.That(s.Trinkets is { Gulped: 1, Clean: > 10 } && s.Trinkets.Keep().Aids.Blows == 1, $"There is something to keep: {s.Trinkets.Keep().Aids}.");
            ulong before = s.Hash();
            Check.That(world.Saving.SaveNow().Done, "It is saved.");
            Check.Equal(before, s.Hash(), "Saving changes nothing.");
            world.Dispose();
            using OpenedWorld again = SavedGame.Open(storage, "w", 4);
            Check.Equal(before, again.Session.Hash(), "And opened it is as it was.");
        }
    }

    [Test]
    public static void AGlassShowsWhatLiesBeyondTheWindow()
    {
        var h = new Hands(NewGame.Start(1));
        h.For(0.5);
        h.Player.Bag.Put(0, new ItemStack(Items.Spyglass, 1));
        h.Tap(Keys.D1);
        double Off() => h.Playing.Camera.X - h.Player.Body.X;
        h.PointAtScreen(Hands.Width - 8, Hands.Height / 2).For(0.5);
        Check.That(Math.Abs(Off()) < 1, "In the hand alone it does nothing.");
        h.Button(true).For(1.5);
        double half = Hands.Width / (2.0 * h.Playing.View.S);
        Check.That(Off() > 0.9 * half && Off() <= 28 * TS - half + 1, $"Held up, one sees on by as much again: {Off():0} of {half:0} pixels.");
        h.PointAtScreen(8, Hands.Height / 2).For(1.5);
        Check.That(Off() < -0.9 * half, "And the other way.");
        h.Button(false).For(1.5);
        Check.That(Math.Abs(Off()) < 1, "Let go of, the player is in the middle again.");
    }
}
