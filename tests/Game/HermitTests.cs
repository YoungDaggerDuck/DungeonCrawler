// The hermit (milestone 29, decision 0215): he goes about his hollow by himself and is in bed at night; he tells one secret a day, which goes on to the map; three things in his kettle make a drink, the same three always the same; and what makes mushrooms grow.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class HermitTests
{
    const int TS = World.TS;

    // Somebody at the hermit's, in a world of a seed.
    static (Hands H, HermitState State) At(int seed)
    {
        GameSession s = NewGame.Start(seed);
        s.Spawning.Quiet = true;
        var h = new Hands(s);
        Laid laid = SiteLookTests.In(s.Generation.Plan!, "hermit");
        h.Player.StandAt((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
        h.For(0.3);
        Check.That(h.Until(() => s.Hermit.State != null, 3), "Whoever comes to his hollow finds him there.");
        return (h, s.Hermit.State!);
    }

    [Test]
    public static void HeGoesAboutHisHollow()
    {
        (Hands h, HermitState st) = At(3);
        GameSession s = h.Session;
        var been = new HashSet<int>();
        double most = 0;
        h.Session.Passing = 0;
        for (int k = 0; k < 60 * 60 * 6; k++)
        {
            double x = st.Self.X, y = st.Self.Y;
            s.Hermit.Step(GameSession.Tick);
            s.Resume(s.Clock + GameSession.Tick, s.TickNo + 1);
            most = Math.Max(most, Math.Abs(st.Self.X - x) + Math.Abs(st.Self.Y - y));
            if (st.There) been.Add(st.Spot);
            int tx = (int)Math.Floor(st.Self.X / TS), ty = (int)Math.Floor(st.Self.Y / TS);
            Check.That(Wayfinding.Open(s.World, tx, ty), $"He never walks through anything: at {tx - st.X}, {ty - st.Y} of his hollow.");
        }
        Check.That(been.Count >= 4 && been.Contains(0), $"In six minutes he has been at his kettle and elsewhere: at {string.Join(", ", been.Order())}.");
        Check.That(most < 1.2, $"And he walks there: no more than {most:0.00} pixels a tick.");
    }

    [Test]
    public static void AtNightHeIsInBed()
    {
        (Hands h, HermitState st) = At(3);
        h.Say("/time 23").For(1);
        for (int k = 0; k < 60 * 80; k++)
        {
            h.Session.Hermit.Step(GameSession.Tick);
            h.Session.Resume(h.Session.Clock + GameSession.Tick / 100, h.Session.TickNo + 1);
        }
        Check.That(h.Session.Hermit.Asleep, $"By night he sleeps: he is at {st.Spot}, {(st.There ? "there" : "on his way")}.");
        string said = "";
        h.Session.Hermit.Says += words => said = words;
        h.Player.StandAt(st.Self.X + 14, st.Self.Y);
        h.For(0.2).Tap(Keys.E).For(0.1);
        Check.Equal(HermitLines.Woken, said, "And wants to be left alone.");
    }

    [Test]
    public static void HeTellsOneSecretADay()
    {
        (Hands h, HermitState st) = At(3);
        GameSession s = h.Session;
        var said = new List<string>();
        s.Hermit.Says += said.Add;
        void Asks()
        {
            h.Player.StandAt(st.Self.X + 13, st.Self.Y);
            h.For(0.15).Tap(Keys.E).For(0.1);
        }
        Asks();
        Check.Equal(HermitLines.First, said[^1], "Whom he has never seen he greets.");
        Asks();
        Check.Equal(1, s.Chart.Told.Count, "The next time he tells of a place, and it goes on to the map.");
        ChartPlace place = s.Chart.Told[0];
        Check.Equal(HermitLines.Of(s.Camps.NameOf(place.Name, place.X, place.Y) ?? place.Name)!, said[^1], "What he says is of that place.");
        Asks();
        Check.Equal(1, s.Chart.Told.Count, "One a day.");
        Check.That(HermitLines.Besides.Contains(said[^1]), "Else he talks of something else.");
        h.Say("/time 1d").For(0.5);
        Asks();
        Check.Equal(2, s.Chart.Told.Count, "The next day there is another.");
        Check.That(s.Chart.Told[1] != place, "And it is another place.");
        h.Say($"/go {place.Middle.X} {place.Middle.Y}").For(1);
        h.Player.StandAt((place.Middle.X + 0.5) * TS, (place.Middle.Y + 0.5) * TS);
        h.For(1);
        Check.That(!s.Chart.Told.Contains(place) && s.Chart.Places.Contains(place), "Whoever has been there knows it for themselves.");
    }

    [Test]
    public static void WhatComesOfThreeThings()
    {
        MealKind[] all = [MealKind.Mends, MealKind.Sight, MealKind.Glow, MealKind.Stout, MealKind.Digs, MealKind.Blows, MealKind.Strides, MealKind.Luck];
        int odd = 0, feasts = 0, boots = 0, sprouts = 0;
        foreach (MealKind a in all)
        {
            Check.Equal((a, Brews.LastsLong), (Brews.Of(a, a, a).Meal, Brews.Of(a, a, a).For), "Three of a kind make a long drink of it.");
            foreach (MealKind b in all)
                foreach (MealKind c in all)
                {
                    Brew one = Brews.Of(a, b, c);
                    Check.That(one == Brews.Of(c, a, b) && one == Brews.Of(b, a, c), $"The order does not matter: {a}, {b}, {c}.");
                    Check.That(one.Look is >= 0 and < Brews.Looks && one.Says.Length > 0, "Each has a look and a word.");
                    if (a == b && b != c) Check.Equal((a, Brews.Lasts), (one.Meal, one.For), "Two of a kind make a drink of it.");
                    if (a >= b || b >= c) continue;
                    odd++;
                    if (one.Meal == MealKind.Feast) feasts++;
                    else if (one.Meal == MealKind.Sprouts) sprouts++;
                    else if (one.Look == Brews.Boots) boots++;
                }
        }
        Console.WriteLine($"    three different: {odd} ways; {feasts} all at once, {sprouts} mushrooms, {boots} boots");
        Check.That(feasts > 4 && sprouts > 4 && boots > 4, "Three different ones may be anything.");
        int goes = Enumerable.Range(1, Items.All.Length - 1).Count(k => Brews.Savour((ushort)k) != MealKind.None);
        Console.WriteLine($"    {goes} of {Items.All.Length} things go in");
        Check.That(Brews.Savour(Items.StonePick) == MealKind.None && Brews.Savour(Items.Ember) == MealKind.Blows && Brews.Savour(Items.Wood) == MealKind.Stout, "A pick does not, an ember is hot, wood is tough.");
    }

    [Test]
    public static void ADrinkOutOfTheKettle()
    {
        (Hands h, HermitState st) = At(3);
        GameSession s = h.Session;
        (int kx, int ky) = (st.X + HermitPlan.KettleAt.X, st.Y + HermitPlan.KettleAt.Y);
        h.Player.Bag.Add(Items.Ember, 3);
        h.Hold(Items.Ember);
        h.Player.StandAt((kx + 0.5) * TS, (ky + 1.6) * TS);
        for (int k = 0; k < 3; k++)
        {
            h.For(0.2).Tap(Keys.E).For(0.1);
            Check.Equal(k + 1, st.In.Count, "One thing at a time goes in.");
        }
        Check.Equal(0, h.Player.Bag.CountOf(Items.Ember), "All three of them.");
        Check.That(st.Boils > 0, "Then it boils.");
        h.Tap(Keys.E).For(0.2);
        Check.Equal(3, st.In.Count, "While it boils nobody drinks it.");
        h.For(Brews.Takes);
        Check.Equal((int)MealKind.Blows, s.World.GetState(TileLayer.Object, kx, ky), "It is done, and looks like what it is.");
        h.Tap(Keys.E).For(0.2);
        Check.That(h.Player.Ate(MealKind.Blows) && h.Player.MealFor > Brews.LastsLong - 2, "It is drunk, and three embers make one strike harder for ten minutes.");
        Check.Equal(0, s.World.GetState(TileLayer.Object, kx, ky), "And there is water in it again.");
    }

    [Test]
    public static void MushroomsComeUpBehindThem()
    {
        (Hands h, HermitState st) = At(3);
        GameSession s = h.Session;
        (ushort Item, MealKind What)[] things = [(Items.Ember, MealKind.Blows), (Items.Wood, MealKind.Stout), (Items.Stone, MealKind.Digs), (Items.Moss, MealKind.Sight), (Items.Honey, MealKind.Mends), (Items.Coin, MealKind.Luck)];
        (ushort Item, MealKind What)[] three = [];
        for (int a = 0; a < things.Length; a++)
            for (int b = a + 1; b < things.Length; b++)
                for (int c = b + 1; c < things.Length; c++)
                    if (Brews.Of(things[a].What, things[b].What, things[c].What).Meal == MealKind.Sprouts) three = [things[a], things[b], things[c]];
        Check.Equal(3, three.Length, "There are three things that make mushrooms of whoever drinks them.");
        h.Player.StandAt((st.X + HermitPlan.KettleAt.X + 0.5) * TS, (st.Y + HermitPlan.KettleAt.Y + 1.6) * TS);
        foreach ((ushort item, _) in three)
        {
            // (Coins go to their own slots: one of them is taken in hand.)
            h.Player.Bag.Put(4, new ItemStack(item, 1));
            h.Tap(Keys.D5).For(0.1).Tap(Keys.E).For(0.1);
        }
        h.For(Brews.Takes + 0.2).Tap(Keys.E).For(0.1);
        Check.Equal(MealKind.Sprouts, h.Player.Meal, "They have drunk it.");
        int before = Count(s);
        h.Player.StandAt((st.X + 2.5) * TS, (st.Y + 8.5) * TS);
        h.WalkTo(st.X + 9.5, st.Y + 8.5);
        h.WalkTo(st.X + 2.5, st.Y + 8.5);
        Check.That(Count(s) >= before + 3, $"They come up where one has walked: {Count(s) - before} of them.");

        int Count(GameSession session)
        {
            int n = 0;
            for (int y = 0; y < HermitPlan.High; y++)
                for (int x = 0; x < HermitPlan.Wide; x++)
                    if (session.World.GetTile(TileLayer.Object, st.X + x, st.Y + y) == Tiles.Mushrooms) n++;
            return n;
        }
    }

    [Test]
    public static void HeIsSavedAsHeStands() => SavedOn.Ends("The hermit on his way, and two things in his kettle", 3, s =>
    {
        s.Spawning.Quiet = true;
        Laid laid = SiteLookTests.In(s.Generation.Plan!, "hermit");
        s.Player.StandAt((laid.X + HermitPlan.KettleAt.X + 0.5) * TS, (laid.Y + HermitPlan.KettleAt.Y + 1.6) * TS);
        for (int k = 0; k < 90; k++) s.Step();
        s.Player.Bag.Add(Items.Ember, 2);
        s.Input = new PlayerInput { Slot = s.Player.Bag.SlotOf(Items.Ember) };
        s.Step();
        for (int k = 0; k < 2; k++)
        {
            s.Input = new PlayerInput { InteractPressed = true };
            for (int n = 0; n < 9; n++) s.Step();
        }
        Check.Equal(2, s.Hermit.State!.In.Count, "Two things are in the kettle.");
        for (int k = 0; k < 60 * 60 && s.Hermit.State.There; k++) s.Step();
        for (int k = 0; k < 30; k++) s.Step();
        Check.That(!s.Hermit.State.There, "And he is on his way somewhere.");
    }, (s, k) => { }, 1500);
}
