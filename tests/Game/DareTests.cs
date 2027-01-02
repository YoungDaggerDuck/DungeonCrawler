// The fight with the Stranger (decision 0149), by the rules alone: how it begins and how one gets out of it, how the house runs and hides, that he can be beaten with a stone sword and beats whoever does not look, what comes of either, and that he can be fought again some days later.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class DareTests
{
    const int TS = World.TS;

    /// <summary>An evening at the tavern, the hall full, the player beside the chair across from him with a stone sword.</summary>
    public static (Play Play, TavernState St) Evening(int seed, double hour = 20.2)
    {
        Play play = TavernLifeTests.InTheCourt(seed);
        play.Step(0.5);
        TavernState st = play.Session.Tavern.State!;
        TavernViewTests.Turn(play.Session, hour);
        st.People.Clear();
        play.Step(8);
        play.Give(Items.StoneSword).Hold(Items.StoneSword);
        TavernSpot chair = AmberhollowPlan.Spots[Tavern.DareSeat];
        play.Player.StandAt((chair.FromX + 0.5) * TS, (chair.FromY + 0.5) * TS);
        play.Step(0.3);
        return (play, st);
    }

    public static void SitDown(Play play)
    {
        TavernSpot chair = AmberhollowPlan.Spots[Tavern.DareSeat];
        Check.That(play.Session.Tavern.Use(new TavernUse(TavernThing.Dare, Tavern.DareSeat, chair.X, chair.Y, 18, 18)), "One can sit down across from him.");
        Check.That(play.StepUntil(() => play.Session.Dare.State != null, 2), "And then he looks up.");
    }

    static readonly Dictionary<string, double> by = [];

    // Plays the fight to its end with somebody who knows how. It says whether they won, how long it took and how much health it cost them.
    static (bool Won, double Took, double Lost, int Mugs) Fight(Play play, DareFighter fighter, double atMost = 400)
    {
        double lost = 0, before = play.Player.Health, begun = play.Session.Clock;
        int mugs = 0;
        bool won = false;
        void Hears(DareMoment moment, double x, double y)
        {
            if (moment == DareMoment.Won) won = true;
            if (moment == DareMoment.Drinks) mugs++;
        }
        play.Session.Dare.Told += Hears;
        play.Session.Fighting.Landed += hit =>
        {
            DareState? now = play.Session.Dare.State;
            if (now == null) return;
            string what = hit.Target == play.Player ? $"{(now.Part < Dare.Crowned ? 1 : 2)}-{Blow(now, hit)}" : hit.Target is Raven ? "a raven struck" : "he struck in part " + now.Part;
            by[what] = by.GetValueOrDefault(what) + (hit.Target is Raven ? 1 : hit.Harm);
        };
        while (play.Session.Dare.State != null && play.Session.Clock - begun < atMost)
        {
            DareFighter.Wish wish = fighter.Next();
            play.Walk(wish.X, wish.Y);
            (play.Session.Input.AimX, play.Session.Input.AimY) = (wish.AimX, wish.AimY);
            play.Use(wish.Use);
            play.Step(GameSession.Tick);
            lost += Math.Max(0, before - play.Player.Health);
            before = play.Player.Health;
        }
        play.Use(false).Walk(0, 0);
        play.Session.Dare.Told -= Hears;
        return (won, play.Session.Clock - begun, lost, mugs);
    }

    // What of his has met the player.
    static string Blow(DareState st, HitLanded hit) => st.Act switch
    {
        DareAct.Sweeps or DareAct.Splits or DareAct.Boils or DareAct.Plunges or DareAct.Rains or DareAct.Flocks => st.Act.ToString(), DareAct.Whirls when hit.Harm > 30 => "Whirls", DareAct.Writes when hit.Harm > 25 => "Writes", _ when hit.Harm > 22.4 && st.Strokes.Count > 0 => "ink", _ when hit.Harm > 22.4 => "abreast", _ => "feather",
    };

    // Plays on for a while with somebody who knows how to keep out of his way.
    static void Dances(Play play, double seconds)
    {
        var fighter = new DareFighter(play.Session, 0.15);
        for (double t = 0; t < seconds && play.Session.Dare.State != null; t += GameSession.Tick)
        {
            DareFighter.Wish wish = fighter.Next();
            play.Walk(wish.X, wish.Y).Step(GameSession.Tick);
        }
        play.Walk(0, 0);
    }

    static Guest? Him(TavernState st) => st.People.Find(static g => g.Who == Folk.Stranger);

    // Talks to the Stranger at his table until he has said what he has to say, and gives what was said.
    static string Talks(Play play, TavernState st)
    {
        Guest him = Him(st)!;
        play.Player.StandAt(st.X * TS + him.X, st.Y * TS + him.Y + 30);
        play.Step(0.1);
        play.Session.Tavern.Use(new TavernUse(TavernThing.Person, (int)Folk.Stranger, st.X * TS + him.X, st.Y * TS + him.Y, 18, 30));
        Check.That(play.StepUntil(() => st.You.With == Folk.Stranger, 2), "He talks to them.");
        string first = st.You.Says;
        play.Step(0.5);
        return first;
    }

    static void Say(Play play, TavernAnswer answer)
    {
        IReadOnlyList<TavernChoice> choices = play.Session.Tavern.Choices;
        int n = -1;
        for (int k = 0; k < choices.Count; k++)
            if (choices[k].Answer == answer) n = k;
        Check.That(n >= 0, $"One can say {answer} (there is {string.Join(", ", choices.Select(static c => c.Answer))}).");
        play.Ask(Order.Say(n)).Step(GameSession.Tick);
    }

    [Test]
    public static void WhoeverGetsUpInTimeHasOnlyBeenLookedAt()
    {
        (Play play, TavernState st) = Evening(1);
        SitDown(play);
        Check.Equal(DareAct.Stares, play.Session.Dare.State!.Act, "He looks up.");
        play.Step(2.4);
        Check.That(play.Session.Dare.State is { Act: DareAct.Stares } && st.You.Seat == Tavern.DareSeat, "He only looks, and they sit there.");
        play.Walk(0, 1).Step(0.8);
        play.Walk(0, 0).Step(1);
        Check.That(st.You.Seat < 0 && play.Session.Dare.State == null, "They get up, and nothing was.");
        Check.That(st.People.TrueForAll(static g => g.Hide < 0) && Him(st) is { There: true } && st.Dared == 0, "Nobody has run, and he sits where he sat.");

        // Once he has made up his mind there is no getting up.
        SitDown(play);
        play.Step(Dare.LetsGoUntil + 0.15);
        play.Walk(0, 1).Step(0.4);
        Check.That(st.You.Seat == Tavern.DareSeat, "Too late: their legs do not listen.");
        play.Walk(0, 0);
        Check.That(play.StepUntil(() => play.Session.Dare.State!.Act == DareAct.Rises, 2) && Him(st) == null, "He gets up.");
        play.Step(Dare.WingsOpenAt + 0.3);
        Check.That(st.You.Seat < 0, "And they are thrown off their chair.");
    }

    [Test]
    public static void TheHouseRunsAndHidesAndComesOutAgain()
    {
        (Play play, TavernState st) = Evening(2);
        Folk[] there = [.. st.People.Where(g => play.Session.Tavern.InHall(st.X * TS + g.X, st.Y * TS + g.Y, 0) && g.Who != Folk.Stranger).Select(static g => g.Who)];
        Check.That(there.Length > 8, $"The hall is full ({there.Length}).");
        SitDown(play);
        play.Step(1);
        Check.That(st.People.TrueForAll(static g => g.Hide < 0), "While he only looks nobody runs.");
        Check.That(play.StepUntil(() => play.Session.Dare.Scares, 8), "His wings open.");
        Dances(play, 7);
        Check.That(play.Session.Dare.On, "He is up.");
        var taken = new HashSet<int>();
        foreach (Folk who in there)
        {
            Guest g = play.Session.Tavern.Find(who)!;
            if (Tavern.Unmoved(g))
            {
                Check.That(g.Hide < 0, $"{who} is not to be moved.");
                continue;
            }
            Check.That(g.Hide >= 0 && g.There, $"{who} hides (at {g.X:0}, {g.Y:0}).");
            Check.That(taken.Add(g.Hide), $"{who} has a place of their own.");
            TavernHide hide = TavernHides.All[g.Hide];
            Check.That(Math.Abs(g.X - hide.X) < 1 && Math.Abs(g.Y - hide.Y) < 1, $"{who} is where one hides.");
        }
        Check.Equal(TavernHideKind.Behind, TavernHides.All[play.Session.Tavern.Find(Folk.Holger)!.Hide].Kind, "Holger is behind his bar.");

        // Whoever goes out of the hall and stays out has had enough of it: he sits again, and nobody is any the richer.
        play.Player.StandAt((st.X + 33) * TS, (st.Y + 27) * TS);
        Check.That(play.StepUntil(() => play.Session.Dare.State == null, 12), "Left alone he sits down again.");
        Check.That(Him(st) is { There: true } && st.Dared == 0 && !play.Session.Tavern.Calm(), "He is at his table, and can be sat down across from again.");
        Check.That(play.StepUntil(() => st.People.TrueForAll(static g => g.Hide < 0), 20), "And they come out again.");
    }

    [Test]
    public static void BeatenHeSitsAgainAndPaysAndGivesHisCloak()
    {
        // In the set from the Blushgrove, and on the first evening it goes well: a fight is a fight, and WhoeverIsAwakeBeatsHim is where it is measured.
        (Play play, TavernState st, bool won, double took, double lost) = (null!, null!, false, 0, 0);
        for (int seed = 3; seed < 6 && !won; seed++)
        {
            (play, st) = Evening(seed);
            foreach (ushort item in (ushort[])[Items.BlossomHat, Items.BlossomRobe, Items.BlossomSandals]) PutOn(play, item);
            SitDown(play);
            (won, took, lost, _) = Fight(play, new DareFighter(play.Session, 0.18));
        }
        Check.That(won, $"He can be beaten with a stone sword ({took:0} s, {lost:0} health lost).");
        Check.That(took is > 45 and < 300, $"It is a fight of some length ({took:0} s).");
        Check.That(st.Dared == 1 && play.Session.Tavern.Calm() && Him(st) is { There: true }, "He sits at his table for the rest of the evening.");
        int coins = 0;
        foreach (Drop d in play.Session.Drops.All)
            coins += Money.Of(d.Item) * d.Count;
        coins += play.Player.Bag.Coins;
        Check.That(coins >= Tavern.ForTheGlasses, $"He has paid for the glasses ({coins}).");
        Check.That(st.You.CheersFor > 0, "The house cheers.");
        Check.That((play.Session.Giving.Now is { Item: var pen } && pen == Items.StrangersQuill || play.Player.Bag.CountOf(Items.StrangersQuill) == 1) && play.Session.Shore.Had(Items.StrangersQuill), "And the first time he gives them one of his quills.");
        Check.That(play.StepUntil(() => st.People.TrueForAll(static g => g.Hide < 0), 20), "They come out.");

        // The chair is a chair, and there is somebody he will talk to.
        string says = Talks(play, st);
        Check.That(says.Contains("Ninety winters", StringComparison.Ordinal), $"He has waited for somebody to sit down (\"{says}\").");
        Say(play, TavernAnswer.Chat);
        string hint = st.You.Says;
        Check.That(!hint.Contains('{') && hint.Length > 10, $"He tells something (\"{hint}\").");
        Say(play, TavernAnswer.Bye);
        Check.That(play.Session.Giving.Now is { Item: Items.RavenCloak }, "And he gives them his cloak.");
        Check.That(play.StepUntil(() => play.Player.Bag.Ravens, 8), "Which they hold up, and put on.");

        // At four in the morning he is gone, and some days later he is there again.
        play.Player.StandAt((st.X + 33) * TS, (st.Y + 40) * TS);
        double gone = st.StrangerStays, back = st.StrangerBack;
        void Until(double hours) => st.Slept += Calendar.PlayedAt(hours) - Calendar.PlayedAt(play.Session.Tavern.Hours);
        Until(gone + 0.4);
        play.Step(1.5);
        Check.That(Him(st) == null, "In the small hours he is gone.");
        Until(back - 2);
        play.Step(1.5);
        Check.That(Him(st) == null, "He stays away for some days.");
        Until(back + 1);
        play.Step(1.5);
        Check.That(Him(st) is { There: true } && !play.Session.Tavern.Calm(), "And then he is there when one looks again, and will not be sat down across from for nothing.");
    }

    [Test]
    public static void WhoeverLosesWakesUpstairs()
    {
        (Play play, TavernState st) = Evening(4);
        double hour = play.Session.Tavern.Hours;
        SitDown(play);
        Check.That(play.StepUntil(() => st.Carried, 90), "Whoever stands there and looks at him is beaten.");
        Check.That(play.StepUntil(() => !st.Carried && play.Player.Health > 0, 12), "They wake again.");
        TavernSpot bed = AmberhollowPlan.Spots[Tavern.Bedside];
        double dx = play.Player.Body.X - (st.X + bed.FromX + 0.5) * TS, dy = play.Player.Body.Y - (st.Y + bed.FromY + 0.5) * TS;
        Check.That(Math.Sqrt(dx * dx + dy * dy) < 24, $"By the bed that is kept for them ({dx:0}, {dy:0} off).");
        Check.That(play.Notes.Exists(static n => n.Text.Contains("carried you upstairs", StringComparison.Ordinal)), "They are told how they came there.");
        Check.That(play.Session.Tavern.Hours - hour is > 0.9 and < 3, $"It is an hour later ({play.Session.Tavern.Hours - hour:0.0}).");
        play.Step(1);
        Check.That(play.Session.Dare.State == null && st.Dared == 0 && Him(st) is { There: true }, "And he sits at his table as if nothing had been.");
    }

    [Test]
    public static void HisCloakCarriesOverLowThingsAndWaterAndNeverThroughAWall()
    {
        // From the mark: a fence, water, a pit, and at last a wall, with ground between them all.
        (double X, double Y) Goes(string row, double x, double y, bool worn = true, double glow = 100)
        {
            var play = new Play(new TextMap("#########################", "#.......................#", row, "#.......................#", "#########################"));
            if (worn) Check.That(Wears(play), "The cloak is worn as any trinket is.");
            play.Player.Glow = Math.Min(play.Player.Glow, glow);
            (double fx, double fy) = (play.Player.Body.X, play.Player.Body.Y);
            play.Session.Input.Dashes = true;
            play.Walk(x, y).Step(GameSession.Tick);
            play.Walk(0, 0).Step(0.4);
            Check.That(!play.Player.IsRavens, "They are whole again.");
            return ((play.Player.Body.X - fx) / TS, (play.Player.Body.Y - fy) / TS);
        }
        Check.That(Goes("#..@....................#", 1, 0).X is > 4 and < 4.5, "Over open ground they go more than four tiles.");
        Check.That(Goes("#..@.ff.................#", 1, 0).X is > 3.4 and < 4.5, "Over a fence.");
        Check.That(Goes("#..@.~~.................#", 1, 0).X is > 3.4 and < 4.5, "Over water.");
        Check.That(Goes("#..@.  .................#", 1, 0).X is > 3.4 and < 4.5, "Over a pit.");
        Check.That(Goes("#..@..#.................#", 1, 0).X is > 1 and < 2.4, "A wall stops them before it.");
        Check.That(Goes("#..@#...................#", 1, 0).X < 0.6, "Beside a wall they stay where they are.");
        Check.That(Goes("#..@~~~~~~~.............#", 1, 0).X < 0.6, "And with nowhere to stand, too.");
        Check.That(Goes("#..@....................#", 1, 0, worn: false).X < 0.6, "Without the cloak it is a step.");
        Check.That(Goes("#..@....................#", 1, 0, glow: Player.RavensGlow - 1).X < 0.6, "And without Glow.");
    }

    // Puts something on, where it is worn.
    static void PutOn(Play play, ushort item)
    {
        for (int k = 0; k < Bag.GearSlots; k++)
            if (Bag.GearWear[k] == Items.Of(item).Wear && play.Player.Bag[Bag.FirstGear + k].Count == 0)
            {
                play.Player.Bag.Put(Bag.FirstGear + k, new ItemStack(item, 1));
                return;
            }
    }

    // Puts his cloak on, and says whether it is on.
    static bool Wears(Play play)
    {
        for (int k = 0; k < Bag.GearSlots; k++)
            if (Bag.GearWear[k] == Wear.Trinket)
            {
                play.Player.Bag.Put(Bag.FirstGear + k, new ItemStack(Items.RavenCloak, 1));
                break;
            }
        return play.Player.Bag.Ravens;
    }

    [Test]
    public static void WhoeverIsAwakeBeatsHim()
    {
        // Watched, twelve evenings for each, in what they are likely to have on by then; in the suite one for each of two.
        bool watched = Environment.GetEnvironmentVariable("SANDBOX_MEASURE") == "1";
        ushort[] blossom = [Items.BlossomHat, Items.BlossomRobe, Items.BlossomSandals], moss = [Items.MossHood, Items.MossTunic, Items.MossLeggings];
        foreach ((string who, double notices, bool shoots, ushort[] wears) in ((string, double, bool, ushort[])[])[("quick", 0.18, false, []), ("quick, in moss", 0.18, false, moss), ("quick, in blossom", 0.18, false, blossom), ("awake", 0.30, false, []), ("awake, in moss", 0.30, false, moss), ("awake, in blossom", 0.30, false, blossom), ("slow, in blossom", 0.50, false, blossom), ("awake, with a bow", 0.30, true, []), ("awake, in blossom with a bow", 0.30, true, blossom)])
        {
            if (!watched && who is not ("quick, in blossom" or "awake, in blossom with a bow")) continue;
            int won = 0, mugs = 0, many = watched ? 12 : 1;
            by.Clear();
            var took = new List<double>();
            var lost = new List<double>();
            for (int seed = 5; seed < 5 + many; seed++)
            {
                (Play play, _) = Evening(seed);
                // (A bow of bronze, since decision 0250 made bows slow: with one of wood, or of copper, he is too much for anybody.)
                ushort bow = Items.Named(Environment.GetEnvironmentVariable("SANDBOX_BOW") ?? "bronze-bow")!.Id;
                if (shoots) play.Give(bow).Hold(bow);
                foreach (ushort item in wears) PutOn(play, item);
                SitDown(play);
                (bool w, double t, double l, int m) = Fight(play, new DareFighter(play.Session, notices, shoots, 46));
                won += w ? 1 : 0;
                took.Add(t);
                lost.Add(l);
                mugs += m;
            }
            Console.WriteLine($"  {who}: won {won} of {many}, in {took.Min():0} to {took.Max():0} s, {lost.Average():0} health lost on the mean, {mugs} mugs drunk");
            Console.WriteLine("    " + string.Join(", ", by.OrderBy(static q => q.Key).Select(q => $"{q.Key} {q.Value / many:0}")));
            if (!watched) Check.That(won > 0, $"Somebody {who} beats him (they won {won} of {many}).");
        }
    }
}
