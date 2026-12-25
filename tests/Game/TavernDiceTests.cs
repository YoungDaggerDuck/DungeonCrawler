// The game of dice at the tavern (decision 0150): that it is played by its rules, that coins are neither made nor lost by it, that nobody plays so well or so ill that it is no game, and pictures of one in the window, build/shots/tavern/dice/.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class TavernDiceTests
{
    const int TS = World.TS;

    static readonly int[] seats = [.. Enumerable.Range(0, AmberhollowPlan.Spots.Length).Where(static k => AmberhollowPlan.Spots[k].Kind == TavernSpotKind.Dice)];

    /// <summary>Somebody sits at the table for dice, and the player across from them; they talk.</summary>
    static (Play Play, TavernState State) With(Folk who, int seed, int coins = 100)
    {
        // An evening on which they are there: whoever travels has a bed, and whoever lives near comes on most.
        Play play = TavernLifeTests.InTheCourt(seed);
        for (int k = 1; ; k++)
        {
            play.Step(0.2);
            TavernViewTests.Turn(play.Session, 19);
            TavernState here = play.Session.Tavern.State!;
            if (Folks.Of(who).Sort == FolkSort.Traveller && Tavern.Bed(here, who) == null) here.Stays[0] = here.Stays[0] with { Who = who, From = play.Session.Tavern.Hours - 20, Until = play.Session.Tavern.Hours + 40 };
            if (play.Session.Tavern.Due(here, who, play.Session.Tavern.Hours)) break;
            play = TavernLifeTests.InTheCourt(seed + 100 * k);
        }
        Tavern tavern = play.Session.Tavern;
        TavernState st = tavern.State!;
        st.People.Clear();
        play.Step(0.5);
        Across(tavern, st, who);
        play.Player.Bag.Add(Items.Coin, coins);
        TavernSpot seat = AmberhollowPlan.Spots[seats[1]];
        play.Stand(seat.FromX + 0.5, seat.FromY + 0.5).Step(0.1);
        tavern.Use(new TavernUse(TavernThing.Seat, seats[1], seat.X, seat.Y, 16, 14));
        play.Step(1.5);
        Check.That(tavern.Use(new TavernUse(TavernThing.Person, (int)who, AmberhollowPlan.Spots[seats[0]].X, AmberhollowPlan.Spots[seats[0]].Y, 18, 34)), "One can talk with whoever sits there.");
        play.Step(0.1);
        return (play, st);
    }

    /// <summary>Sets somebody down at the table for dice, for as long as it takes, and keeps its other seat free.</summary>
    static void Across(Tavern tavern, TavernState st, Folk who)
    {
        st.People.RemoveAll(g => g.Who == who || seats.Contains(g.Spot));
        TavernSpot spot = AmberhollowPlan.Spots[seats[0]];
        st.People.Add(new Guest { Who = who, X = spot.X, Y = spot.Y, Way = spot.Way, Step = GuestStep.There, Spot = seats[0], GoalX = spot.FromX, GoalY = spot.FromY, ToX = spot.X, ToY = spot.Y, ToWay = spot.Way, BackX = (spot.FromX + 0.5) * TS, BackY = (spot.FromY + 0.5) * TS, Stays = 3600 });
    }

    static bool Says(Play play, TavernAnswer answer, int index = -1)
    {
        IReadOnlyList<TavernChoice> choices = play.Session.Tavern.Choices;
        for (int k = 0; k < choices.Count; k++)
            if (choices[k].Answer == answer && choices[k].Can && (index < 0 || choices[k].Index == index))
            {
                play.Ask(Order.Say(k)).Step(1 / 60.0);
                return true;
            }
        return false;
    }

    [Test]
    public static void ItIsPlayedByItsRules()
    {
        var wins = new Dictionary<Folk, (int Games, int Won)>();
        double seconds = 0;
        int games = 0, throws = 0, moles = 0;
        foreach (Folk who in (Folk[])[Folk.Gudrun, Folk.Frode, Folk.Ulf, Folk.Magnus, Folk.Villads, Folk.Balder])
        {
            (Play play, TavernState st) = With(who, 5 + (int)who);
            Tavern tavern = play.Session.Tavern;
            Bag bag = play.Player.Bag;
            Check.That(Says(play, TavernAnswer.Play), $"{who} plays.");
            Check.Equal(TavernDice.Rules, st.You.Says, "Before the first game one is told how it is played.");
            double evening = Calendar.PlayedAt(tavern.Hours);
            int all_ = Environment.GetEnvironmentVariable("SANDBOX_MEASURE") == "1" ? 900 : 60;
            for (int n = 0; n < all_; n++)
            {
                // It is a long evening: nobody has to go home meanwhile.
                st.Slept -= Calendar.PlayedAt(tavern.Hours) - evening;
                int coins = bag.CountInSlots(Items.Coin), stake = n % 2 == 0 && tavern.Choices.Any(static c => c.Answer == TavernAnswer.Stake && c.Index == 2 && c.Can) ? 2 : 0;
                if (tavern.Dice != null) Check.That(Says(play, TavernAnswer.Back) && Says(play, TavernAnswer.Play), "Enough, and again.");
                Check.That(Says(play, TavernAnswer.Stake, stake), "One says what for.");
                DiceGame game = tavern.Dice!;
                Check.Equal(coins - stake, bag.CountInSlots(Items.Coin), "What one plays for is put on the table.");
                (int yours, int theirs, int pot, bool mine, int before) = (0, 0, 0, true, coins - stake);
                for (int tick = 0; tick < 60 * 400 && game.Step != DiceStep.Over; tick++)
                {
                    if (game.Step == DiceStep.Waits)
                    {
                        // The player plays by the book: nine, and keep.
                        if (game.Pot >= 9) Says(play, TavernAnswer.Keep);
                        else if (Says(play, TavernAnswer.Throw)) throws++;
                    }
                    else play.Step(1 / 60.0);
                    seconds += 1 / 60.0;
                    if (game.Mine != mine)
                    {
                        // A turn is over: either all of it was kept, or nothing.
                        int had = mine ? yours : theirs, now = mine ? game.Yours : game.Theirs;
                        Check.That(now == had || now == had + pot, $"What was thrown is kept or lost ({had}, {pot}, {now}).");
                        if (now == had) moles++;
                    }
                    (yours, theirs, pot, mine) = (game.Yours, game.Theirs, game.Pot, game.Mine);
                    Check.That(game.Yours <= TavernDice.Wins && game.Theirs <= TavernDice.Wins && game.Pot < TavernDice.Wins + TavernDice.Most, "Nobody has more than twenty.");
                }
                Check.Equal(DiceStep.Over, game.Step, "Every game ends.");
                games++;
                Check.That(game.Won ? game.Yours == TavernDice.Wins : game.Theirs == TavernDice.Wins, "Twenty wins.");
                Check.Equal(before + (game.Won ? 2 * stake : 0), bag.CountInSlots(Items.Coin), "Whoever wins has both.");
                (int all, int won) = wins.GetValueOrDefault(who);
                wins[who] = (all + 1, won + (game.Won ? 1 : 0));
            }
            Check.That(st.TieOf(who).Played == all_ && st.TieOf(who).Lost <= TavernDice.Purse, $"Nobody loses coins more than {TavernDice.Purse} times a day ({st.TieOf(who).Lost}).");
        }
        Console.WriteLine($"  {games} games, {seconds / games:0} s each; the player, by the book, won " + string.Join(", ", wins.Select(static q => $"{100.0 * q.Value.Won / q.Value.Games:0} of 100 against {q.Key}")));
        Check.That(seconds / games is > 20 and < 70, "A game is neither over at once nor goes on for ever.");
        Check.That(wins.Values.All(static q => q.Won > q.Games * 0.28 && q.Won < q.Games * 0.85), "Against everybody one may win and may lose.");
    }

    [Test]
    public static void GudrunGivesHerDieToWhoeverHasBeatenHerThreeTimes()
    {
        (Play play, TavernState st) = With(Folk.Gudrun, 11);
        Tavern tavern = play.Session.Tavern;
        for (int n = 0; n < TavernDice.HerDie; n++)
        {
            Check.That(Says(play, TavernAnswer.Play) && Says(play, TavernAnswer.Stake, 2), "They play for two coins.");
            tavern.Dice!.Yours = TavernDice.Wins - 1;
            while (tavern.Dice.Step != DiceStep.Over)
                if (tavern.Dice.Step != DiceStep.Waits || !Says(play, TavernAnswer.Throw)) play.Step(1 / 60.0);
            if (!tavern.Dice.Won) n--;
            if (n < TavernDice.HerDie - 1) Check.That(Says(play, TavernAnswer.Back), "And stop.");
            // A day later her purse is full again.
            st.TieOf(Folk.Gudrun).Lost = 0;
        }
        Check.Equal(TavernDice.HersGiven, st.You.Says, "The third time she says so.");
        play.Ask(Order.Say(-1)).Step(0.1);
        Check.That(play.StepUntil(() => play.Session.Giving.Now is { Item: Items.MoleDie }, 2), "And gives it to them as the talk is over.");
    }

    [Test]
    public static void HerDieTakesOneLastBlowInSix()
    {
        int stood = 0;
        const int blows = 600;
        for (int k = 0; k < blows; k++)
        {
            var play = new Play(new TextMap("....", ".@..", "...."), k + 1);
            play.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.MoleDie, 1));
            Mob mob = play.Session.Mobs.Spawn(Creatures.MossSlime, 40, 24);
            play.Session.Fighting.Land(play.Player, new Hit(9999, 0, 0, mob));
            if (!play.Player.Alive) continue;
            stood++;
            Check.Equal(Player.PerHeart, play.Player.Health, "What is left them is a heart.");
        }
        Console.WriteLine($"  {stood} of {blows} last blows were eaten by the mole");
        Check.That(Math.Abs(stood - blows / 6.0) < 30, $"One in six ({stood} of {blows}).");
    }

    [Test]
    public static void SomebodyComesToWhoeverSitsThereAlone()
    {
        double longest = 0;
        var came = new HashSet<Folk>();
        for (int seed = 1; seed <= 12; seed++)
        {
            Play play = TavernLifeTests.InTheCourt(seed);
            Tavern tavern = play.Session.Tavern;
            play.Step(0.2);
            TavernState st = tavern.State!;
            TavernViewTests.Turn(play.Session, 11 + seed);
            st.People.Clear();
            play.Step(6);
            st.People.RemoveAll(static g => seats.Contains(g.Spot));
            TavernSpot seat = AmberhollowPlan.Spots[seats[seed % 2]];
            play.Stand(seat.FromX + 0.5, seat.FromY + 0.5).Step(0.1);
            tavern.Use(new TavernUse(TavernThing.Seat, seats[seed % 2], seat.X, seat.Y, 16, 14));
            double waits = 0;
            for (; waits < 90 && tavern.At(seats[1 - seed % 2]) is not { There: true }; waits += 0.5) play.Step(0.5);
            Check.That(tavern.At(seats[1 - seed % 2]) is { There: true }, $"Somebody comes (seed {seed}, {tavern.Hour:0.0}h).");
            came.Add(tavern.At(seats[1 - seed % 2])!.Who);
            longest = Math.Max(longest, waits);
        }
        Console.WriteLine($"  somebody was there after {longest:0} s at the most: {string.Join(", ", came)}");
        Check.That(longest < 60, "Before one has to think that nobody will.");
    }

    [GpuTest]
    public static void AGameInTheWindow(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        (Hands h, TavernState st) = TavernYouTests.Evening(new Hands(NewGame.Start(1), art), 19, 60);
        Tavern tavern = h.Session.Tavern;
        using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "tavern", "dice"));
        Across(tavern, st, Folk.Gudrun);
        TavernSpot seat = AmberhollowPlan.Spots[seats[1]];
        h.Player.StandAt((st.X + seat.FromX + 0.5) * TS, (st.Y + seat.FromY + 0.5) * TS);
        h.For(0.2);
        tavern.Use(new TavernUse(TavernThing.Seat, seats[1], st.X * TS + seat.X, st.Y * TS + seat.Y, 16, 14));
        h.For(1.6);
        TavernYouTests.Meet(h, st, Folk.Gudrun);
        h.For(2);
        shots.Save("01-gudrun");
        TavernYouTests.Say(h, TavernAnswer.Play);
        h.For(3.4);
        shots.Save("02-what-for");
        TavernYouTests.Say(h, TavernAnswer.Stake);
        h.For(1.2);
        shots.Save("03-you-begin");
        int kept = 0, moles = 0;
        for (int k = 0; k < 60 * 90 && tavern.Dice is { Step: not DiceStep.Over } game; k++)
        {
            if (game.Step == DiceStep.Waits)
            {
                TavernAnswer answer = game.Pot >= 9 ? TavernAnswer.Keep : TavernAnswer.Throw;
                if (answer == TavernAnswer.Keep && kept++ == 0) shots.Save("06-keep-it");
                TavernYouTests.Say(h, answer);
                if (answer == TavernAnswer.Throw && kept == 0 && game.Pot > 0)
                {
                    h.For(0.3);
                    shots.Save("04-it-rolls");
                    h.For(0.85);
                    shots.Save("05-it-lies");
                }
                continue;
            }
            if (game is { Step: DiceStep.Lies, Face: TavernDice.Mole } && moles++ == 0)
            {
                h.For(0.5);
                shots.Save("07-the-mole");
            }
            h.Frame();
        }
        Check.Equal(DiceStep.Over, tavern.Dice?.Step ?? DiceStep.Waits, "The game is over.");
        h.For(1.5);
        shots.Save("08-over");
    }

    [GpuTest]
    public static void AFrameOfAGameMakesNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary { Letters = Tests.Engine.TextTests.Tiny };
        (Hands h, TavernState st) = TavernYouTests.Evening(new Hands(NewGame.Start(1), art), 19, 60);
        Tavern tavern = h.Session.Tavern;
        Across(tavern, st, Folk.Gudrun);
        TavernSpot seat = AmberhollowPlan.Spots[seats[1]];
        h.Player.StandAt((st.X + seat.FromX + 0.5) * TS, (st.Y + seat.FromY + 0.5) * TS);
        h.For(0.2);
        tavern.Use(new TavernUse(TavernThing.Seat, seats[1], st.X * TS + seat.X, st.Y * TS + seat.Y, 16, 14));
        h.For(1.6);
        TavernYouTests.Meet(h, st, Folk.Gudrun);
        TavernYouTests.Say(h, TavernAnswer.Play);
        TavernYouTests.Say(h, TavernAnswer.Stake);
        DiceGame game = tavern.Dice!;
        foreach ((DiceStep step, double at) in ((DiceStep, double)[])[(DiceStep.Waits, 0), (DiceStep.Rolls, 0.3), (DiceStep.Lies, 0.2)])
        {
            (game.Yours, game.Theirs, game.Pot, game.Before, game.Face, game.Step, game.For) = (7, 11, 9, 2 << 3 | 3, 4, step, at);
            // Once for every picture of theirs to be on the graphics card, shut eyes too; and once to count.
            InterfaceCostTests.Made(renderer, art, h, () => { });
            long made = InterfaceCostTests.Made(renderer, art, h, () => { });
            Check.Equal(0L, made, $"Its frames make nothing new, in bytes all told ({step}).");
        }
    }
}
