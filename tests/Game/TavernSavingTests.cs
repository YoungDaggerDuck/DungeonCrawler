// The Sleepy Mole saved in the middle of everything one can be in the middle of there (decisions 0141 to 0148): at a table, in a talk, on the slate, over somebody's wares, before the board, in bed, and out in the world with somebody hired, in a fight. Opened again it is as it was, and plays on as if there had been no save.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TavernSavingTests
{
    const int TS = World.TS;

    [Test]
    public static void SavedInTheMiddleOfAnythingItPlaysOnAsIfThereHadBeenNoSave()
    {
        using var temp = new TempFolder("tavern");
        var storage = new Storage(temp.Folder);
        OpenedWorld world = SavedGame.Begin(storage, 3, "w");
        try
        {
            var plan = new Plan(3);
            Laid laid = plan.Landmarks.Everywhere().Single(l => l.Kind == plan.Structures.IndexOf("amberhollow"));
            GameSession S() => world.Session;
            TavernState St() => S().Tavern.State!;
            S().Spawning.Quiet = true;
            int times = 0;

            void Steps(double seconds)
            {
                for (int i = 0; i < (int)(seconds * 60); i++) S().Step();
            }
            void At(double x, double y)
            {
                S().Generation.EnsureAround(laid.X * TS + x, laid.Y * TS + y);
                S().Player.StandAt(laid.X * TS + x, laid.Y * TS + y);
                S().Step();
            }
            void SaveAndPlayOn(string what, bool midway)
            {
                times++;
                Check.That(midway, $"They are in the middle of it: {what}.");
                // They stand still for the seconds that follow, and are to be alive after them.
                S().Player.Mend(S().Player.MaxHealth);
                Check.That(world.Saving.SaveNow().Done, "It is saved.");
                ulong at = S().Hash();
                Steps(3);
                ulong later = S().Hash();
                world.Dispose();
                world = SavedGame.Open(storage, "w", newSeed: 5);
                S().Spawning.Quiet = true;
                Check.Equal(at, S().Hash(), $"Opened again it is the world that was saved: {what}.");
                Steps(3);
                Check.Equal(later, S().Hash(), $"And it plays on as if there had been no save: {what}.");
            }
            void Say(TavernAnswer answer, int index = -1)
            {
                IReadOnlyList<TavernChoice> choices = S().Tavern.Choices;
                int n = -1;
                for (int k = 0; k < choices.Count; k++)
                    if (choices[k].Answer == answer && (index < 0 || choices[k].Index == index)) n = k;
                Check.That(n >= 0, $"One can say {answer} (there is {string.Join(", ", choices.Select(static c => c.Answer))}).");
                S().Orders.Add(Order.Say(n));
                S().Step();
            }
            void Meet(Folk who)
            {
                for (int k = 0; k < 60 * 60 && St().You.With != who; k++)
                {
                    if (S().Tavern.Find(who) is { } g)
                    {
                        S().Player.StandAt(laid.X * TS + g.X + 14, laid.Y * TS + g.Y + 12);
                        if (S().Tavern.Pointed(laid.X * TS + g.X, laid.Y * TS + g.Y - 14) is { Thing: TavernThing.Person } use && use.Index == (int)who) S().Tavern.Use(use);
                    }
                    S().Step();
                }
                Check.That(St().You.With == who, $"{who} is there to be talked to.");
            }

            (int x0, int y0, int x1, int y1) = AmberhollowPlan.Hall;
            At((x0 + x1 + 1) / 2.0 * TS, (y1 + 5) * TS);
            Steps(1);
            TavernViewTests.Turn(S(), 18.5);
            St().People.Clear();
            S().Player.Bag.Add(Items.Coin, 200);
            Steps(5);
            SaveAndPlayOn("an evening, everybody about", St().People.Count > 12);

            // At a table, and asked what it is to be.
            TavernSpot[] spots = AmberhollowPlan.Spots;
            int seat = -1;
            for (int k = 0; k < spots.Length && seat < 0; k++)
                if (spots[k] is { Sits: true, Tabled: true, Kind: TavernSpotKind.Table or TavernSpotKind.Bench } && S().Tavern.At(k) == null) seat = k;
            At((spots[seat].FromX + 0.5) * TS, (spots[seat].FromY + 0.5) * TS);
            for (int k = 0; k < 600 && St().You.Seat < 0; k++)
            {
                S().Tavern.Use(new TavernUse(TavernThing.Seat, seat, laid.X * TS + spots[seat].X, laid.Y * TS + spots[seat].Y, 16, 14));
                S().Step();
            }
            SaveAndPlayOn("sitting down", St().You.Seat >= 0);
            for (int k = 0; k < 60 * 40 && !St().People.Exists(static g => g.ForYou && g.There); k++) S().Step();
            Guest liv = St().People.Find(static g => g.ForYou)!;
            Check.That(liv is { There: true } && S().Tavern.Pointed(laid.X * TS + liv.X, laid.Y * TS + liv.Y - 14) is { } her && S().Tavern.Use(her), "Somebody comes to ask.");
            S().Step();
            SaveAndPlayOn("the slate", St().You.Page == TavernPage.Menu);
            Say(TavernAnswer.Dish, (int)TavernServed.Stew);
            SaveAndPlayOn("ordered, and on its way", St().You.Ordered == TavernServed.Stew || St().You.Before == TavernServed.Stew);
            Say(TavernAnswer.Bye);
            for (int k = 0; k < 60 * 60 && St().You.Before != TavernServed.Stew; k++) S().Step();
            S().Tavern.Use(S().Tavern.Chosen);
            Steps(0.4);
            SaveAndPlayOn("eating", St().You.TakesFor >= 0);

            // Up, and before the board.
            for (int k = 0; k < 60 * 6 && St().You.Seat >= 0; k++)
            {
                S().Input.MoveY = k % 40 < 20 ? 1 : 0;
                S().Step();
            }
            S().Input.MoveY = 0;
            Steps(0.5);
            Check.That(St().You.Seat < 0, "And up again.");
            At(521, 130);
            Steps(1);
            S().Tavern.Use(new TavernUse(TavernThing.Board, 0, laid.X * TS + 521, laid.Y * TS + 107, 46, 44));
            S().Step();
            Check.That(S().Tavern.Reading, "The board is read.");
            int first = St().Notes[0].Place;
            S().Orders.Add(Order.Promise(first));
            S().Step();
            SaveAndPlayOn("before the board, a note taken on", S().Tavern.Reading && Tavern.Following(St()) == 1);
            S().Tavern.Part();

            // Somebody hired, out in the world, in the middle of a fight.
            if (Tavern.Bed(St(), Folk.Signe) == null)
            {
                Stay one = St().Stays.First(static s => Folks.Of(s.Who).With == Folk.None && Friends.Of(s.Who) == null);
                St().Stays.Remove(one);
                St().People.RemoveAll(g => g.Who == one.Who);
                St().Stays.Add(one with { Who = Folk.Signe, From = S().Tavern.Hours - 20, Until = S().Tavern.Hours + 60 });
            }
            Meet(Folk.Signe);
            Say(TavernAnswer.Hire);
            SaveAndPlayOn("asked to come along", St().You.Page == TavernPage.Hire);
            Say(TavernAnswer.Days, 3);
            SaveAndPlayOn("hired", S().Company.With is { Kind.Who: Folk.Signe });
            S().Tavern.Part();

            // A game of dice with her, under way: she thinks, the die rolls, the player has thrown.
            int[] dice = [.. Enumerable.Range(0, spots.Length).Where(k => spots[k].Kind == TavernSpotKind.Dice)];
            St().People.RemoveAll(g => dice.Contains(g.Spot));
            At((spots[dice[1]].FromX + 0.5) * TS, (spots[dice[1]].FromY + 0.5) * TS);
            for (int k = 0; k < 60 * 20 && Math.Abs(S().Company.With!.Body.X - S().Player.Body.X) + Math.Abs(S().Company.With!.Body.Y - S().Player.Body.Y) > 40; k++) S().Step();
            St().People.RemoveAll(g => dice.Contains(g.Spot));
            S().Tavern.Use(new TavernUse(TavernThing.Seat, dice[1], laid.X * TS + spots[dice[1]].X, laid.Y * TS + spots[dice[1]].Y, 16, 14));
            for (int k = 0; k < 60 * 30 && S().Tavern.Find(Folk.Signe) is not { There: true }; k++)
            {
                St().People.RemoveAll(g => g.Who != Folk.Signe && dice.Contains(g.Spot)); // (the dice are kept for the two of them, whoever fancies a game just then)
                S().Step();
            }
            S().Tavern.Use(new TavernUse(TavernThing.Person, (int)Folk.Signe, laid.X * TS + spots[dice[0]].X, laid.Y * TS + spots[dice[0]].Y, 18, 34));
            S().Step();
            Say(TavernAnswer.Play);
            Say(TavernAnswer.Stake, 0);
            Say(TavernAnswer.Throw);
            Steps(0.3);
            SaveAndPlayOn("a die on its way", S().Tavern.Dice is { Step: DiceStep.Rolls });
            for (int k = 0; k < 60 * 60 && S().Tavern.Dice is { Mine: true, Step: not DiceStep.Over } mine; k++)
                if (mine.Step == DiceStep.Waits && mine.Pot > 0) Say(TavernAnswer.Keep);
                else if (mine.Step == DiceStep.Waits) Say(TavernAnswer.Throw);
                else S().Step();
            SaveAndPlayOn("her turn", S().Tavern.Dice is { Mine: false, Step: DiceStep.Thinks });
            S().Tavern.Part();
            S().Input.MoveY = 1;
            Steps(0.5);
            S().Input.MoveY = 0;
            Steps(3);

            // She sits down with the player: on her way, sat with a mug before her, and getting up again.
            int side = Array.FindIndex(spots, k => k.Group == "yard-0" && k.Sits && S().Tavern.At(Array.IndexOf(spots, k)) == null);
            At((spots[side].FromX + 0.5) * TS, (spots[side].FromY + 0.5) * TS);
            for (int k = 0; k < 60 * 20 && Math.Abs(S().Company.With!.Body.X - S().Player.Body.X) + Math.Abs(S().Company.With!.Body.Y - S().Player.Body.Y) > 40; k++) S().Step();
            Check.That(S().Tavern.Use(new TavernUse(TavernThing.Seat, side, laid.X * TS + spots[side].X, laid.Y * TS + spots[side].Y, 16, 14)), "The player sits down.");
            for (int k = 0; k < 600 && S().Company.With!.Act != FriendAct.Sits; k++) S().Step();
            Steps(0.4);
            SaveAndPlayOn("a friend on her way to a seat", S().Tavern.Find(Folk.Signe) is { There: false });
            St().You.Ordered = TavernServed.Mug;
            for (int k = 0; k < 60 * 60 && S().Tavern.Find(Folk.Signe) is not { There: true, Before: not TavernServed.None }; k++) S().Step();
            SaveAndPlayOn("a friend with a mug", S().Tavern.Find(Folk.Signe) is { There: true, Before: not TavernServed.None } && S().Company.With!.Act == FriendAct.Sits);
            S().Input.MoveY = 1;
            Steps(0.3);
            S().Input.MoveY = 0;
            SaveAndPlayOn("a friend getting up", S().Tavern.Find(Folk.Signe) is { Step: GuestStep.Rises } || S().Company.With!.Act == FriendAct.Follows);

            At((x0 + x1 + 1) / 2.0 * TS, (y1 + 6) * TS);
            Steps(1);
            for (int k = 0; k < 3; k++) S().Mobs.Spawn(Creatures.MossSlime, S().Player.Body.X + 50, S().Player.Body.Y + 24 * (k - 1));
            for (int k = 0; k < 600 && S().Company.With!.Act != FriendAct.Strikes; k++) S().Step();
            SaveAndPlayOn("a blow under way", S().Company.With!.Act == FriendAct.Strikes);
            // (Again until it lands: whoever has just been struck has a moment of safety.)
            Mob beast = S().Mobs.Spawn(Creatures.Mossback, S().Player.Body.X + 70, S().Player.Body.Y);
            for (int k = 0; k < 120 && S().Company.With!.Act != FriendAct.Down; k++)
            {
                S().Fighting.Land(S().Company.With!, new Hit(999, 0, 0, beast));
                S().Step();
            }
            Steps(1);
            SaveAndPlayOn("sat down, beaten", S().Company.With!.Act == FriendAct.Down);
            foreach (Mob mob in S().Mobs.All.ToArray())
                if (mob.Side == Side.Wild) S().Fighting.Land(mob, new Hit(999, 0, 0, S().Player));
            Steps(12);
            S().Company.With!.Until = S().Tavern.Hours + 0.01;
            for (int k = 0; k < 60 * 20 && S().Company.With is { Act: not FriendAct.Leaves }; k++) S().Step();
            SaveAndPlayOn("their time is up", S().Company.With is { Act: FriendAct.Leaves } || S().Tavern.Find(Folk.Signe) != null);

            // Across from the Stranger: as he looks up; his feathers in the air; his ravens; the player as ravens themselves (decision 0149); and his second form (decision 0152).
            At(521, 230);
            TavernViewTests.Turn(S(), 20.5);
            St().People.Clear();
            Steps(5);
            S().Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.RavenCloak, 1));
            S().Player.Bag.Put(0, new ItemStack(Items.StoneSword, 1));
            S().Input.Slot = 0;
            At((spots[Tavern.DareSeat].FromX + 0.5) * TS, (spots[Tavern.DareSeat].FromY + 0.5) * TS);
            Steps(0.2);
            Check.That(S().Tavern.Use(new TavernUse(TavernThing.Dare, Tavern.DareSeat, laid.X * TS + spots[Tavern.DareSeat].X, laid.Y * TS + spots[Tavern.DareSeat].Y, 18, 18)), "One sits down across from him.");
            Steps(2);
            SaveAndPlayOn("he looks up", S().Dare.State is { Act: DareAct.Stares });
            // Which part of the fight he is kept in for now: the first of his second form, until he has done all of it that is asked after.
            int stays = Dare.Crowned;
            void Fights(Func<bool> until)
            {
                // Two fighters would remember different things: one that is made anew at each step remembers nothing.
                for (int k = 0; k < 60 * 200 && !until() && S().Dare.State != null; k++)
                {
                    // This is about what is kept, and not about how hard he is: they are given what health it takes.
                    if (S().Player.Health < 50) S().Player.Mend(40);
                    // Nor is he to go on from a part of the fight before he has been seen at what he does in it: which of it comes when is chance.
                    if (S().Dare.State is { } him && him.Part == stays && him.Him.Health < him.Him.Line + 60) him.Him.Health = him.Him.Line + 60;
                    DareFighter.Wish wish = new DareFighter(S(), 0.1).Next();
                    (S().Input.MoveX, S().Input.MoveY, S().Input.AimX, S().Input.AimY, S().Input.UseHeld) = (wish.X, wish.Y, wish.AimX, wish.AimY, wish.Use);
                    S().Player.SafeFor = 1;
                    S().Step();
                }
                (S().Input.MoveX, S().Input.MoveY, S().Input.UseHeld) = (0, 0, false);
            }
            Fights(() => S().Dare.State!.Quills.Count > 3);
            SaveAndPlayOn("his feathers in the air", S().Dare.State is { Quills.Count: > 3 });
            Fights(() => S().Dare.State is { Act: DareAct.Flocks, For: > 2 });
            SaveAndPlayOn("he is ravens", S().Dare.State is { Act: DareAct.Flocks, Ravens.Count: > 4 });
            // Whichever way there is room.
            foreach ((int x, int y) in ((int, int)[])[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                if (S().Player.IsRavens) break;
                if (y != 0 || x < 0) Steps(1.5);
                S().Player.SafeFor = 1;
                (S().Input.Dashes, S().Input.MoveX, S().Input.MoveY) = (true, x, y);
                S().Step();
                (S().Input.MoveX, S().Input.MoveY) = (0, 0);
            }
            SaveAndPlayOn("and so are they", S().Player.IsRavens);
            // And on into his second form (decision 0152): each of what he leaves in the hall while it is there.
            Fights(() => S().Dare.State!.Ravens.Exists(static r => r.Act == RavenAct.Rushes && r.For > 0.4));
            SaveAndPlayOn("his ravens come abreast", S().Dare.State!.Ravens.Exists(static r => r.Act == RavenAct.Rushes));
            Fights(() => S().Dare.State is { Act: DareAct.Creeps, For: > 0.5 });
            SaveAndPlayOn("he is in the floor", S().Dare.State is { Act: DareAct.Creeps });
            Fights(() => S().Dare.State is { Act: DareAct.Crowns, For: > 1.4 });
            SaveAndPlayOn("the candles go out", S().Dare.State is { Act: DareAct.Crowns });
            Fights(() => S().Dare.State is { Act: DareAct.Whirls, For: > 1.2 });
            SaveAndPlayOn("he is a whirlwind", S().Dare.State is { Act: DareAct.Whirls } && S().Dare.State!.Quills.Exists(static q => q.Flung));
            Fights(() => S().Dare.State!.Strokes.Exists(static k => k.For > Dare.WritesFor + Dare.InkDries + 0.2));
            SaveAndPlayOn("what he has written burns", S().Dare.State!.Strokes.Count > 0);
            stays = Dare.Parts - 1;
            Fights(() => S().Dare.State is { Storm: true, Shower: >= 0, ShowerFor: > 0.4 });
            SaveAndPlayOn("it rains feathers", S().Dare.State is { Storm: true, Shower: >= 0 });
            Fights(() => S().Dare.State is { Act: DareAct.Splits, For: > Dare.ThriceWaits + 0.1 });
            SaveAndPlayOn("he is three", S().Dare.State is { Act: DareAct.Splits, Shades.Count: 3 });
            Console.WriteLine($"    saved and opened again {times} times");
        }
        finally
        {
            world.Dispose();
        }
    }
}
