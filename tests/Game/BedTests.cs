// The beds of a home (decision 0209; Content's Beds.cs, the simulation's Rest): each is made, set down and taken up again as one thing; whoever lies down in one gets up whole, by night of a morning and by day of an evening, unless something is after them; and from then on they wake there when they fall, for as long as it stands. What of it is under way is saved.

using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BedTests
{
    // A room of stone floor, forty tiles by eighteen, with nothing in it but whoever stands in the middle.
    internal static Play Room() =>
        new(new TextMap([.. Enumerable.Repeat(new string('.', 40), 8), new string('.', 12) + "@" + new string('.', 27), .. Enumerable.Repeat(new string('.', 40), 9)]));

    internal static void SetDown(World world, ushort bed, int x, int y)
    {
        TileKind kind = Tiles.Of(bed);
        for (int north = 0; north < kind.Deep; north++)
            for (int east = 0; east < kind.Wide; east++) world.SetTile(TileLayer.Object, x + east, y - north, bed, Tiles.PartState(bed, east, north));
    }

    static Play Beside(ushort bed)
    {
        Play play = Room();
        SetDown(play.World, bed, 14, 8);
        play.Stand(13.4, 8.6).Step(0.05);
        return play;
    }

    static void E(Play p)
    {
        p.Session.Input = p.Session.Input with { InteractPressed = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { InteractPressed = false };
    }

    static bool Told(Play p, string text) => p.Notes.Any(n => n.Text == text);

    static void Falls(Play p)
    {
        p.Player.SafeFor = 0;
        Check.That(p.Session.Fighting.Land(p.Player, new Hit(9999, 0, 0, null)) && !p.Player.Alive, "A blow like that is the end of anybody.");
    }

    [Test]
    public static void EachIsMadeSetDownAndTakenUpAgain()
    {
        for (int k = 0; k < Beds.All.Length; k++)
        {
            BedKind kind = Beds.All[k];
            ushort item = (ushort)(Items.MossBed + k), tile = (ushort)(Tiles.MossBed + k);
            Check.That(Items.Of(item).Name == kind.Name && Items.Of(item).Places == Tiles.Of(tile).Name && Tiles.Of(tile).Drops == Items.Of(item).Name, $"{kind.Title}: the item sets down its bed, and the bed gives back the item.");
            RecipeKind recipe = Recipes.All.Single(r => r.Makes == kind.Name);
            Check.That(recipe.Station == kind.Station && recipe.Needs.SequenceEqual(kind.Needs), $"{kind.Title} is made of what its line says.");
            Check.That(Tiles.IsBed(tile) && Tiles.Of(tile) is { Blocks: true, Low: true, Deep: 2 } && Tiles.Of(tile).Wide == kind.Wide, $"{kind.Title} lies over two tiles down the screen.");
            Check.That(ItemArt.Paint(item) is { Width: <= 18, Height: <= 18 }, $"{kind.Title} has a picture in the bag.");
            Check.Equal(4 * kind.Wide, ObjectArt.Pictures(tile), $"{kind.Title} is drawn in as many pieces as it is tiles broad, with nobody in it and with somebody, at either end of a breath.");

            Play p = Room();
            p.Give(item, 2).Give(Items.WoodPick).Hold(item).Stand(12.5, 9.4).PointAt(12, 8).Use();
            Check.That(p.StepUntil(() => p.World.GetTile(TileLayer.Object, 12, 8) == tile, 1), $"{kind.Title} is set down on the tile pointed at,");
            for (int north = 0; north < 2; north++)
                for (int east = 0; east < kind.Wide; east++)
                    Check.That(p.World.GetTile(TileLayer.Object, 12 + east, 8 - north) == tile && Tiles.PartOf(tile, p.World.GetState(TileLayer.Object, 12 + east, 8 - north)) == (east, north), "and over the others that belong to it.");
            Check.Equal(1, p.Player.Bag.CountOf(item), "One is gone from the bag.");
            p.Use(false).Step(0.1);
            p.Hold(Items.WoodPick).PointAt(12, 7).Use();
            Check.That(p.StepUntil(() => p.World.GetTile(TileLayer.Object, 12, 8) == Tiles.None, 6), "A pick on any of its tiles takes it up,");
            for (int north = 0; north < 2; north++)
                for (int east = 0; east < kind.Wide; east++) Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Object, 12 + east, 8 - north), "all of it,");
            p.Use(false).Stand(12.5, 7.9);
            Check.That(p.StepUntil(() => p.Player.Bag.CountOf(item) == 2, 3), "and gives one bed back.");
        }
    }

    [Test]
    public static void WhoeverSleepsGetsUpWholeAndItIsAnotherTimeOfDay()
    {
        for (int k = 0; k < Beds.All.Length; k++)
        {
            Play p = Beside((ushort)(Tiles.MossBed + k));
            (p.Player.Health, p.Player.Glow) = (30, 5);
            Check.That(p.Session.Wild.Chosen.Thing == WildThing.Bed, $"{Beds.All[k].Title}: E is on it.");
            double hours = p.Session.Tavern.Hours, day = Math.Floor(hours / 24);
            Check.That(hours - day * 24 is > Tavern.WakesAt and < Rest.Evening, "A world begins by day.");
            E(p);
            Check.That(p.Session.Rest.Holds, "They lie in it.");
            Check.Equal(1, Tiles.OwnOf(p.World.GetState(TileLayer.Object, 14, 8)), "Its blanket lies over them.");
            (double x, double y) = (p.Player.Body.X, p.Player.Body.Y);
            p.Session.Input = p.Session.Input with { MoveX = 1 };
            p.Step(Rest.FallsAsleep - 0.2);
            Check.That(p.Player.Health < 60, "They are not asleep yet.");
            p.Step(0.4);
            Check.That(p.Player.Health == p.Player.MaxHealth && p.Player.Glow > GlowStore.Most - 1, "Asleep, they have all their hearts and their Glow.");
            Check.Near(day * 24 + Rest.Evening, p.Session.Tavern.Hours, 0.02, "It is evening.");
            Check.That(Told(p, "It is evening") && Told(p, "You wake here from now on"), "They are told both.");
            p.Session.Input = p.Session.Input with { MoveX = 0 };
            Check.That(p.StepUntil(() => !p.Session.Rest.Holds, 3), "And they get up,");
            Check.Equal(0, Tiles.OwnOf(p.World.GetState(TileLayer.Object, 14, 8)), "and the blanket lies flat again,");
            Check.That(p.Player.Body.X == x && p.Player.Body.Y == y, "where they stood: nobody walks about in bed.");

            // By night it is the next morning, and what they were told of the bed is not said again.
            p.Notes.Clear();
            p.Step(0.6);
            while (p.Session.Tavern.Hours % 24 < Tavern.DrowsyFrom) p.Session.Step();
            double night = p.Session.Tavern.Hours;
            E(p);
            Check.That(p.StepUntil(() => p.Session.Rest.Holds, 0.2) && p.StepUntil(() => !p.Session.Rest.Holds, 5), "They sleep again.");
            Check.That(p.Session.Tavern.Hours >= (Math.Floor(night / 24) + 1) * 24 + Tavern.WakesAt - 0.01 && p.Session.Tavern.Hours < (Math.Floor(night / 24) + 1) * 24 + Tavern.WakesAt + 0.2, "It is the morning after.");
            Check.That(Told(p, "It is morning") && !Told(p, "You wake here from now on"), "It is said that it is morning, and no more.");
        }
    }

    [Test]
    public static void NobodyLiesDownWithSomethingAfterThem()
    {
        Play p = Beside(Tiles.StrawBed);
        Mob beast = p.Spawn(Creatures.Cinderback, 20.5, 8.5);
        Check.That(p.StepUntil(() => beast.State is MobState.Chase or MobState.Attack, 6), "A beast is after them.");
        E(p);
        Check.That(!p.Session.Rest.Holds && Told(p, "Not with something after you"), "They do not lie down.");
        beast.Health = 0;
        p.Session.Fighting.Land(beast, new Hit(1, 0, 0, p.Player));
        p.StepUntil(() => p.Session.Mobs.All.Count == 0 && p.Player.Sore <= 0, 12);
        p.Stand(13.4, 8.6).Step(0.1);
        E(p);
        Check.That(p.Session.Rest.Holds, "Once it is dead they do.");
        p.Step(0.5);
        p.Player.SafeFor = 0;
        p.Session.Fighting.Land(p.Player, new Hit(8, 0, 0, null));
        p.Step(0.05);
        Check.That(!p.Session.Rest.Holds, "Whoever is struck in bed is up at once.");
        // The bed taken away under somebody.
        p.StepUntil(() => p.Player.Sore <= 0, 12);
        E(p);
        Check.That(p.Session.Rest.Holds, "They lie down again.");
        SetGone(p.World, Tiles.StrawBed, 14, 8);
        p.Step(0.05);
        Check.That(!p.Session.Rest.Holds, "With no bed under them they are up.");
    }

    static void SetGone(World world, ushort bed, int x, int y)
    {
        for (int north = 0; north < 2; north++)
            for (int east = 0; east < Tiles.Of(bed).Wide; east++) world.SetTile(TileLayer.Object, x + east, y - north, Tiles.None);
    }

    [Test]
    public static void WhoeverFallsWakesInTheBedTheyLastSleptIn()
    {
        Play p = Beside(Tiles.PatchworkBed);
        double startX = 12.5 * World.TS, startY = 8.5 * World.TS;
        Falls(p);
        Check.That(p.StepUntil(() => p.Player.Alive, 6), "They wake,");
        Check.That(Math.Abs(p.Player.Body.X - startX) < 1 && Math.Abs(p.Player.Body.Y - startY) < 1, "where they began, for they never slept in it.");
        p.Stand(13.4, 8.6).Step(0.1);
        E(p);
        p.StepUntil(() => !p.Session.Rest.Holds, 5);
        (double x, double y) = (p.Player.Body.X, p.Player.Body.Y);
        Check.That(p.Player.Home == (x, y), "A compass points there from now on.");
        p.Stand(30.5, 3.5).Step(0.2);
        Falls(p);
        Check.That(p.StepUntil(() => p.Player.Alive, 6) && p.Player.Body.X == x && p.Player.Body.Y == y, "Now they wake there:");
        Check.That(p.Session.Rest.Holds && Tiles.OwnOf(p.World.GetState(TileLayer.Object, 14, 8)) == 1, "in their bed,");
        double slept = p.Session.Rest.Slept;
        Check.That(p.StepUntil(() => !p.Session.Rest.Holds, 2) && p.Session.Rest.Slept == slept && p.Player.Body.X == x, "out of which they get up, and it is no other time of day for that.");

        // Something set down where they stood: the nearest place that is free.
        p.Stand(30.5, 3.5).Step(0.2);
        p.World.SetTile(TileLayer.Wall, 13, 8, Tiles.StoneWall);
        Falls(p);
        Check.That(p.StepUntil(() => p.Player.Alive, 6) && p.StepUntil(() => !p.Session.Rest.Holds, 2), "They wake, and get up,");
        double far = Math.Max(Math.Abs(p.Player.Body.X - x), Math.Abs(p.Player.Body.Y - y));
        (int tx, int ty) = ((int)Math.Floor(p.Player.Body.X / World.TS), (int)Math.Floor(p.Player.Body.Y / World.TS));
        Check.That(far is > 1 and < 3 * World.TS && p.World.GetTile(TileLayer.Wall, tx, ty) == Tiles.None && p.World.GetTile(TileLayer.Object, tx, ty) == Tiles.None, "beside it still, and not in the wall that is there now.");

        // A second bed: the last one counts. That taken away: where they began.
        SetDown(p.World, Tiles.Bedroll, 24, 12);
        p.Stand(23.4, 12.6).Step(0.1);
        E(p);
        p.StepUntil(() => !p.Session.Rest.Holds, 5);
        p.Stand(3.5, 3.5).Step(0.2);
        Falls(p);
        Check.That(p.StepUntil(() => p.Player.Alive, 6) && p.StepUntil(() => !p.Session.Rest.Holds, 2) && Math.Abs(p.Player.Body.X - 23.4 * World.TS) < 1, "It is the last bed they slept in where they wake.");
        SetGone(p.World, Tiles.Bedroll, 24, 12);
        p.Notes.Clear();
        Falls(p);
        Check.That(p.StepUntil(() => p.Player.Alive, 6) && Math.Abs(p.Player.Body.X - startX) < 1 && Math.Abs(p.Player.Body.Y - startY) < 1, "With that gone, they wake where they began,");
        Check.That(!p.Session.Rest.Holds, "on their feet,");
        Check.That(Told(p, "Your bed is gone") && p.Session.Rest.Wakes == null, "and are told why.");
    }

    [Test]
    public static void ASleepIsSavedInTheMiddle()
    {
        Play p = Beside(Tiles.IronBed);
        E(p);
        p.Step(0.8);
        SavedWorld saved = WorldJson.Read(WorldJson.Write(p.Session, 1, Plan.GenVersion, "a test"));
        Check.Equal(p.Session.Rest.Keep(), saved.Rest, "Where they lie and for how long is saved.");
        p.StepUntil(() => !p.Session.Rest.Holds, 5);
        saved = WorldJson.Read(WorldJson.Write(p.Session, 2, Plan.GenVersion, "a test"));
        Check.Equal(p.Session.Rest.Keep(), saved.Rest, "And afterwards what was slept away, and where they wake.");
        Check.That(saved.Rest.Slept > 0 && saved.Rest.Wakes is { X: 14, Y: 8 }, "That is this bed.");
        byte[] never = WorldJson.Write(Room().Session, 1, Plan.GenVersion, "a test");
        Check.That(never.AsSpan().IndexOf("\"rest\""u8) < 0 && WorldJson.Read(never).Rest == RestKept.None, "Of whoever never slept in one there is nothing in a save.");
    }
}
