// What becomes of a fish that is not eaten (decision 0159): it lives in a bowl that one sets down at home; one that is rare is held up in light of its own colour; and some nobody holds over a fire. Pictures go to build/shots/fishing/life.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class FishLifeTests
{
    const int TS = World.TS;

    static ushort Item(string name) => Items.Named(name)!.Id;

    static Play Room() => new(new TextMap(
        "##########",
        "#........#",
        "#........#",
        "#..@.....#",
        "#........#",
        "##########"));

    [Test]
    public static void TheLastOneSetDownStaysWhereItIsWhileTheButtonIsHeld()
    {
        // (A bare hand digs up a bowl at a blow: a click held a little too long picked it up again.)
        var play = new Play(new TextMap("########", "#......#", "#.@....#", "#......#", "########"));
        play.Player.Bag.Put(0, new ItemStack(Items.FishBowl, 1));
        play.Hold(Items.FishBowl).PointAt(4, 2).Use().Step(1.5);
        Check.Equal(Tiles.FishBowl, play.World.GetTile(TileLayer.Object, 4, 2), "The bowl stands where it was set down.");
        Check.That(play.Player.Held.IsEmpty, "And the hand is empty.");
        play.Use(false).Step(0.1).Use().Step(0.6);
        Check.Equal(Tiles.None, play.World.GetTile(TileLayer.Object, 4, 2), "Struck anew, a bare hand takes it up again.");
    }

    [Test]
    public static void ItIsSeenInItsBowlWhereverThatStands()
    {
        // (Once it was seen only near the middle of the world.)
        var h = new Hands(NewGame.Start(1));
        h.Say("/go meadow").For(0.5);
        var scene = new Scene(new ArtLibrary());
        (int x, int y) = ((int)Math.Floor(h.Player.Body.X / TS) + 2, (int)Math.Floor(h.Player.Body.Y / TS));
        int Fish()
        {
            scene.Build(h.Session, 1);
            return scene.Movers.Count(static m => m.Id >= 3_200_000 && m.Id < 3_300_000);
        }
        h.World.SetTile(TileLayer.Object, x, y, Tiles.FishBowl);
        int empty = Fish();
        h.World.SetTile(TileLayer.Object, x, y, Tiles.FishBowl, (byte)(Fishes.IndexOf("cloudlet") + 1));
        Check.Equal(empty + 1, Fish(), "One more thing is seen there: the fish.");
    }

    [Test]
    public static void AFishLivesInABowl()
    {
        var play = Room();
        World world = play.World;
        Player player = play.Player;
        int x = (int)(player.Body.X / TS) + 1, y = (int)(player.Body.Y / TS);
        world.SetTile(TileLayer.Object, x, y, Tiles.FishBowl);
        void Use()
        {
            play.Step(0.1);
            play.Session.Input.InteractPressed = true;
            play.Session.Step();
            play.Session.Input.InteractPressed = false;
            play.Step(0.2);
        }

        Use();
        Check.Equal(0, (int)world.GetState(TileLayer.Object, x, y), "With nothing to put in and nothing in it, nothing comes of it.");
        player.Bag.Add(Item("sunscale"), 2);
        player.Bag.Add(Item("mudwink"), 1);
        play.Hold(Item("sunscale"));
        Use();
        Check.Equal("sunscale", Bowls.In(world.GetState(TileLayer.Object, x, y))?.Name, "The fish in the hand goes in.");
        Check.Equal(1, player.Bag.CountInSlots(Item("sunscale")), "One of them.");
        play.Hold(Item("mudwink"));
        Use();
        Check.Equal("mudwink", Bowls.In(world.GetState(TileLayer.Object, x, y))?.Name, "Another takes its place,");
        Check.Equal((2, 0), (player.Bag.CountInSlots(Item("sunscale")), player.Bag.CountInSlots(Item("mudwink"))), "and the first comes back.");
        play.HoldNothing();
        Use();
        Check.That(Bowls.In(world.GetState(TileLayer.Object, x, y)) == null && player.Bag.CountInSlots(Item("mudwink")) == 1, "With an empty hand it is taken out.");

        // Dug up, a bowl gives up itself and its fish.
        world.SetTile(TileLayer.Object, x, y, Tiles.FishBowl, (byte)(Fishes.IndexOf("mudwink") + 1));
        play.Session.Digging.Strike(x, y, 5);
        play.Step(1.5);
        Check.Equal((1, 2), (player.Bag.CountInSlots(Items.FishBowl), player.Bag.CountInSlots(Item("mudwink"))), "The bowl and the fish are both had.");
    }

    [Test]
    public static void SomeNobodyHoldsOverAFire()
    {
        foreach (FishKind fish in Fishes.All) Check.Equal(fish.Grade == FishGrade.Legend || fish.Name == "pond-dragon", fish.Spared, $"{fish.Title}: whether it is spared.");
        var play = Room();
        Player player = play.Player;
        int x = (int)(player.Body.X / TS) + 1, y = (int)(player.Body.Y / TS);
        play.World.SetTile(TileLayer.Object, x, y, Tiles.Campfire);
        foreach ((string name, bool eaten) in ((string, bool)[])[("pond-dragon", false), ("old-first", false), ("mudwink", true)])
        {
            player.Bag.Add(Item(name), 1);
            play.Hold(Item(name)).PointAt(x, y).Step(0.1).Use().Step(0.1).Use(false).Step(1.5);
            Check.Equal(eaten ? 0 : 1, player.Bag.CountInSlots(Item(name)), $"{name}: {(eaten ? "it is grilled" : "it is still there")}.");
        }
    }

    [GpuTest]
    public static void ARareOneIsHeldUpInItsOwnLight(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "fishing", "life"));
        h.For(0.5);
        Angling angling = h.Session.Angling;
        double x = h.Player.Body.X, y = h.Player.Body.Y;
        h.Player.Bag.Add(Items.GoodRod, 1);
        h.Hold(Items.GoodRod).For(0.1);
        foreach ((string fish, string shot) in ((string, string)[])[("copperback", "01-common"), ("other-angler", "02-rare"), ("moon-ray", "03-very-rare"), ("dawnray", "04-hardly-ever-seen")])
        {
            FishKind kind = Fishes.Named(fish)!;
            angling.Resume(new AnglingState { Act = AngleAct.Lands, ToX = x, ToY = y - 40, BankX = x, BankY = y - 14, X = x, Y = y - 14, Water = FishWater.Pool, Rod = Items.GoodRod, Fish = kind, Long = kind.Most - 3 });
            Check.That(h.Until(() => h.Session.Giving.Now is { For: > 1.4 }, 6), $"{kind.Title} is held up.");
            window.Save(shot);
            Check.That(h.Interface.Gifts.Now is { } card && card.Grade == kind.Grade && card.Told.Contains(GradeInks.Word(kind.Grade), StringComparison.Ordinal), "Its card says how rare it is.");
            h.For(Giving.Lasts + GiftCards.Shows);
        }
        // A second one of what is very rare is held up too; of what is common, no more.
        FishKind ray = Fishes.Named("moon-ray")!, copper = Fishes.Named("copperback")!;
        foreach ((FishKind kind, bool up) in ((FishKind, bool)[])[(copper, false), (ray, true)])
        {
            angling.Resume(new AnglingState { Act = AngleAct.Lands, ToX = x, ToY = y - 40, BankX = x, BankY = y - 14, X = x, Y = y - 14, Water = FishWater.Pool, Rod = Items.GoodRod, Fish = kind, Long = kind.Least + 1 });
            h.For(Angling.Lands + 0.2);
            Check.Equal(up, h.Session.Giving.Now != null, $"Another {kind.Title}: whether it is held up.");
            h.For(Giving.Lasts + 0.5);
        }
    }

    [GpuTest]
    public static void BowlsStandAtHome(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "fishing", "life"));
        h.For(0.5);
        int px = (int)Math.Floor(h.Player.Body.X / TS), py = (int)Math.Floor(h.Player.Body.Y / TS), k = 0;
        string[] fish = ["sunscale", "pond-dragon", "", "moon-ray", "pinchling", "lantern-jelly", "parrotfin"];
        for (int i = 0; i < fish.Length; i++)
        {
            (int bx, int by) = (px - 3 + i, py - 2);
            if (!h.World.IsOpen(bx, by)) continue;
            h.World.SetTile(TileLayer.Object, bx, by, Tiles.FishBowl, fish[i].Length > 0 ? (byte)(Fishes.IndexOf(fish[i]) + 1) : (byte)0);
            k++;
        }
        Check.That(k > 3, "There is room for some.");
        h.PointAtScreen(1180, 90).For(1.5);
        window.Save("05-bowls");
        // With a fish in the hand and a bowl before them, there is the key over it.
        h.Player.Bag.Add(Item("mudwink"), 1);
        h.Hold(Item("mudwink")).For(0.3);
        h.Player.StandAt((px - 0.5) * TS, (py - 0.6) * TS);
        h.For(0.3);
        Check.Equal(WildThing.Bowl, h.Session.Wild.Chosen.Thing, "A bowl is what E would use.");
        window.Save("06-a-fish-for-a-bowl");
    }

    [Test]
    public static void ThereIsFishInTheSoup()
    {
        GameSession session = NewGame.Start(1);
        ErrandState birger = session.Errands["birger"];
        Check.Equal("Berit's stew", TavernDish.Of(TavernServed.Stew, session.Tavern.Soup)!.Title, "It is a stew to begin with.");
        birger.Step = Array.FindIndex(birger.Line.Errands, static e => e.Name == "soup") + 1;
        Check.Equal("Berit's fish soup", TavernDish.Of(TavernServed.Stew, session.Tavern.Soup)!.Title, "Once there is perch in it, it is a soup.");
    }
}
