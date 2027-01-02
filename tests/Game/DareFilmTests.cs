// The Stranger's evening in the real window (decision 0149): somebody sits down across from him with a stone sword, and it is played to its end with keys, the pointer and the button alone, by somebody who knows how (tests/Support/DareFighter.cs). A picture of each moment in build/shots/tavern/dare/; and the whole of it as a film, in scenes, a folder each, in
// build/shots/tavern/stranger/<scene>/: in the suite only a few pictures, SANDBOX_FILM=1 films all of it with its sound.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class DareFilmTests
{
    const int TS = World.TS;

    static readonly (Keys Key, double X, double Y)[] steps = [(Keys.A, -1, 0), (Keys.D, 1, 0), (Keys.W, 0, -1), (Keys.S, 0, 1)];

    // One frame of doing what the fighter wants, with the keys, the pointer and the button.
    static void Play(Hands h, DareFighter fighter, bool holds = false)
    {
        DareFighter.Wish wish = fighter.Next();
        if (holds) wish = wish with { Use = false };
        foreach ((Keys key, double x, double y) in steps)
            if (wish.X * x + wish.Y * y > 0.38) h.Down(key);
            else h.Up(key);
        h.PointAt(wish.AimX / TS, wish.AimY / TS);
        h.Button(wish.Use);
        h.Frame();
    }

    static void LetGo(Hands h)
    {
        foreach ((Keys key, _, _) in steps) h.Up(key);
        h.Button(false);
    }

    // Beside the chair across from him, of an evening, a stone sword in hand.
    static TavernState Before(Hands h, double hour = 20.4)
    {
        TavernState st = TavernYouTests.Evening(h, hour, 0).St;
        h.Player.Bag.Put(0, new ItemStack(Items.StoneSword, 1));
        h.Tap(Keys.D1);
        return st;
    }

    static void SitDown(Hands h, TavernState st)
    {
        TavernSpot chair = AmberhollowPlan.Spots[Tavern.DareSeat];
        Check.That(h.WalkTo(st.X + chair.FromX + 0.5, st.Y + chair.FromY + 0.5, 30), "One can walk to the chair across from him.");
        h.For(0.3);
        h.PointAt(st.X + chair.X / TS, st.Y + (chair.Y - 4) / TS).Button().Frame().Button(false).PointAtScreen(1180, 90);
        Check.That(h.Until(() => st.You.Seat == Tavern.DareSeat, 3), "A click on it sits them down.");
        Check.That(h.Until(() => h.Session.Dare.State != null, 3), "And he looks up.");
    }

    [GpuTest]
    public static void EveryMomentOfIt(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        TavernState st = Before(h);
        Dare dare = h.Session.Dare;
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "tavern", "dare"));
        window.Save("01-his-table");
        SitDown(h, st);
        h.For(1);
        window.Save("02-he-looks-up");
        h.For(2.4);
        window.Save("03-the-candles-turn");
        Check.That(h.Until(() => dare.On, 4), "He gets up.");
        h.For(0.55);
        window.Save("04-he-gets-up");
        h.For(0.45);
        window.Save("05-and-goes-on-getting-up");
        Check.That(h.Until(() => dare.Scares, 3), "His wings open.");
        h.For(0.12);
        window.Save("06-his-wings");
        h.For(0.5);
        window.Save("07-the-house-runs");

        // Each moment of the fight the first time it comes.
        var wanted = new List<(string Name, Func<DareState, bool> Is)>
        {
            ("08-he-draws-his-wing", static f => f.Act == DareAct.Draws && f.For > 0.3), ("09-through-the-room", static f => f.Act == DareAct.Sweeps && f.For > 0.12), ("10-feathers", static f => f.Act == DareAct.Looses && f.Quills.Count >= 5 && f.For > 0.2),
            ("11-they-stand", static f => f.Quills.Count(static q => q.Act == QuillAct.Stands && q.For > 1.1) >= 3), ("12-called-home", static f => f.Quills.Exists(static q => q.Act == QuillAct.Comes)), ("13-everybody-hides", static f => f.Since > 9 && f.Part == 0),
            ("14-one-beat-of-his-wings", static f => f.Act == DareAct.Beats && f.For > 0.14), ("15-he-is-ravens", static f => f.Act == DareAct.Flocks && f.For > 0.35), ("16-one-of-them-is-him", static f => f.Act == DareAct.Flocks && f.For > 2.2), ("17-found", static f => f.Act == DareAct.Falls && f.For > 0.16),
            ("18-on-the-floor", static f => f.Act == DareAct.Dazed && f.For > 0.7), ("19-the-last-part", static f => f.Part == 2 && f.Act == DareAct.Hovers && f.For > 0.5), ("20-a-ring", static f => f.Part == 2 && f.Quills.Count >= 10), ("21-a-mug", static f => f.Mug is { For: > 0.4 and < 0.7 }), ("22-it-stands-there", static f => f.Mug is { For: > 1.4 }),
            ("23-he-yields", static f => f.Act == DareAct.Yields && f.For > 0.8), ("24-home", static f => f.Act == DareAct.Leaves && f.For > 0.5),
            ("31-ravens-abreast", static f => f.Ravens.Exists(static r => r.Act == RavenAct.Abreast && r.For > 0.6)), ("32-and-they-come", static f => f.Ravens.Exists(static r => r.Act == RavenAct.Rushes && r.For > 0.7)), ("33-into-the-floor", static f => f.Act == DareAct.Creeps && f.For > 0.5),
            ("34-it-boils", static f => f.Act == DareAct.Boils && f.For > 0.3), ("35-out-of-it", static f => f.Act == DareAct.Erupts && f.For > 0.12), ("40-it-looks-like-the-end", static f => f.Act == DareAct.Falters && f.For > 1.2), ("41-the-candles-go-out", static f => f.Act == DareAct.Crowns && f.For > 1.7),
            ("42-what-he-is", static f => f.Act == DareAct.Crowns && f.For > Dare.CrownedAt + 0.14), ("43-in-the-air", static f => f.Act == DareAct.Hovers && f.Part == 3 && f.For > 0.3), ("44-he-winds-himself-up", static f => f.Act == DareAct.Winds && f.For > 0.55), ("45-a-whirlwind", static f => f.Act == DareAct.Whirls && f.For > 1.3), ("49-giddy", static f => f.Act == DareAct.Reels && f.For > 0.35),
            ("46-a-wing-to-the-floor", static f => Dare.Plans(f)), ("47-he-writes", static f => f.Act == DareAct.Writes && f.For > 0.34), ("48-it-burns", static f => f.Strokes.Exists(static k => k.For > Dare.WritesFor + Dare.InkDries + 0.55)), ("50-he-goes-up", static f => f.Act == DareAct.Soars && f.For > 0.3),
            ("51-feathers-above", static f => f.Shower >= 0 && f.ShowerFor > 0.55), ("52-nearly-down", static f => f.Shower >= 0 && f.ShowerFor > 0.88), ("53-his-shadow", static f => f.Act == DareAct.Plunges && f.For > 0.75), ("54-out-of-breath", static f => f.Act == DareAct.Dazed && f.Part == 4 && f.For > 0.3),
            ("55-three-of-him", static f => f.Act == DareAct.Splits && f.For > 0.55), ("56-one-after-the-other", static f => f.Act == DareAct.Splits && f.For > Dare.ThriceWaits + 0.12), ("57-the-last-part", static f => f.Part == 4 && f.Act == DareAct.Hovers && f.For > 0.3),
        };
        var fighter = new DareFighter(h.Session, 0.2);
        double begun = h.Session.Clock;
        while (dare.State is { } now && h.Session.Clock - begun < 400)
        {
            // Not so quickly that he has no time for all he can do.
            Play(h, fighter, now.Part >= Dare.Crowned && now.Him.Health < now.Him.Line + 60 && wanted.Exists(w => w.Name[0] == (now.Part == Dare.Crowned ? '4' : '5')));
            // This is for looking at all of it; how hard it is DareTests says.
            if (h.Player.Health < 40) h.Player.Mend(30);
            for (int k = wanted.Count - 1; k >= 0; k--)
                if (wanted[k].Is(now))
                {
                    window.Save(wanted[k].Name);
                    wanted.RemoveAt(k);
                }
        }
        LetGo(h);
        Check.That(st.Dared == 1, $"Played with keys and the pointer he is beaten (after {h.Session.Clock - begun:0} s).");
        Console.WriteLine($"  beaten after {h.Session.Clock - begun:0} s with {h.Player.Health:0} of {h.Player.MaxHealth:0} health; not seen: {string.Join(", ", wanted.Select(static w => w.Name))}");
        h.PointAtScreen(1180, 90).For(2.4);
        window.Save("25-the-house-cheers");
        h.For(7);

        // And now there is somebody to talk to.
        Guest him = h.Session.Tavern.Find(Folk.Stranger)!;
        Check.That(h.WalkTo(st.X + him.X / TS + 1.6, st.Y + him.Y / TS + 1.2, 20) || h.WalkTo(st.X + him.X / TS, st.Y + him.Y / TS + 2.4, 20), "One can walk up to him.");
        TavernYouTests.Meet(h, st, Folk.Stranger);
        h.For(2.4);
        window.Save("26-he-talks");
        TavernYouTests.Say(h, TavernAnswer.Chat);
        h.For(3);
        window.Save("27-a-hint");
        TavernYouTests.Say(h, TavernAnswer.Bye);
        h.PointAtScreen(1180, 90).For(1.1);
        window.Save("28-his-cloak");
        Check.That(h.Until(() => h.Player.Bag.Ravens, 8), "They have it on.");

        // The same way twice, quickly.
        h.Player.StandAt((st.X + 30.4) * TS, (st.Y + 17.4) * TS);
        h.For(0.6);
        (double fx, _) = (h.Player.Body.X, h.Player.Body.Y);
        h.Tap(Keys.D).For(0.06).Down(Keys.D).Frame();
        h.Up(Keys.D).For(0.09);
        Check.That(h.Player.IsRavens, "The same way twice, quickly, and they are ravens.");
        window.Save("29-as-ravens");
        h.For(0.5);
        Check.That(h.Player.Body.X - fx > 40, $"And whole again further on ({h.Player.Body.X - fx:0} pixels).");
        window.Save("30-whole-again");
        // Tapped once and again after a while it is two steps.
        double at = h.Player.Body.X;
        h.For(0.6).Tap(Keys.A).For(0.6).Tap(Keys.A).For(0.3);
        Check.That(Math.Abs(h.Player.Body.X - at) < 24, "Two steps with a wait between are two steps.");
    }

    [GpuTest]
    public static void WhatHeIs(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), pointer: true, ["tavern", "king"]) { Step = Film.Watched ? 2 : 120 };
        film.Cut();
        Hands h = film.Hands;
        TavernState st = Before(h);
        SitDown(h, st);
        Dare dare = h.Session.Dare;
        Check.That(h.Until(() => dare.Scares, 9), "He gets up.");
        var fighter = new DareFighter(h.Session, 0.16);
        double begun = h.Session.Clock, cuts = double.MaxValue;
        // What is new in his first form, a moment of each; and then all of his second, from the last blow of the first on.
        bool abreast = false, floor = false, rolls = false;
        var seen = new HashSet<DareAct>();
        DareAct[] all = [DareAct.Reels, DareAct.Writes, DareAct.Erupts, DareAct.Calls], last = [DareAct.Splits, DareAct.Writes, DareAct.Reels, DareAct.Rains];
        while (dare.State is { } now && h.Session.Clock - begun < 400)
        {
            if (now.Part >= Dare.Crowned) seen.Add(now.Act);
            else seen.Clear();
            if (now.Part == Dare.Crowned + 1 && now.Storm) seen.Clear();
            DareAct[] wanted = now.Part > Dare.Crowned ? last : all;
            bool more = now.Part >= Dare.Crowned ? !Array.TrueForAll(wanted, seen.Contains) : now.Part == Dare.Crowned - 1 && (!floor || cuts < 1e9);
            Play(h, fighter, more && now.Him.Health < now.Him.Line + 60);
            // They hold back so that all of it is seen, and are given some health for it: before they are so low that the
            // hardest of his blows (34) would end the film, which is no test of how the fight goes.
            if (h.Player.Health < 50) h.Player.Mend(30);
            if (h.Session.Clock > cuts) (cuts, _) = (double.MaxValue, Cut());
            if (!abreast && now.Ravens.Exists(static r => r.Act == RavenAct.Abreast)) (abreast, cuts, _) = (true, h.Session.Clock + 5.5, Roll("01-abreast"));
            else if (!floor && now is { Act: DareAct.Sinks, Part: < Dare.Crowned } && cuts > 1e9) (floor, cuts, _) = (true, h.Session.Clock + 5, Roll("02-in-the-floor"));
            else if (!rolls && floor && now.Part == Dare.Crowned - 1 && now.Him.Line == Dare.LeftAfter(now.Part) && now.Him.Health < now.Him.Line + 40 && cuts > 1e9) (rolls, _) = (true, Roll("03-what-he-is"));
        }
        LetGo(h);
        Check.That(st.Dared == 1, $"He is beaten (after {h.Session.Clock - begun:0} s).");
        Console.WriteLine($"  beaten after {h.Session.Clock - begun:0} s with {h.Player.Health:0} of {h.Player.MaxHealth:0} health");
        h.PointAtScreen(1180, 90).For(5);
        film.Cut();

        bool Roll(string name)
        {
            Console.WriteLine($"  {name} at {h.Session.Clock - begun:0.0} s, part {dare.State?.Part}, {dare.State?.Act}");
            film.Scene(name);
            return true;
        }
        bool Cut()
        {
            film.Cut();
            return true;
        }
    }

    [GpuTest]
    public static void HisCloakAsItIsWorn(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), pointer: false, ["tavern", "cloak"]) { Step = Film.Watched ? 2 : 60 };
        film.Cut();
        Hands h = film.Hands;
        TavernState st = TavernViewTests.Come(h);
        h.PointAtScreen(1180, 90).For(2);
        for (int k = 0; k < Bag.GearSlots; k++)
            if (Bag.GearWear[k] == Wear.Trinket)
            {
                h.Player.Bag.Put(Bag.FirstGear + k, new ItemStack(Items.RavenCloak, 1));
                break;
            }
        Check.That(h.Player.Bag.Ravens, "They have it on.");

        void At(double hour, double x, double y, string scene)
        {
            film.Cut();
            TavernViewTests.Turn(h.Session, hour);
            h.Player.StandAt((st.X + x) * TS, (st.Y + y) * TS);
            st.People.Clear();
            h.For(Film.Watched ? 20 : 4);
            film.Scene(scene);
        }

        // From every side, standing and walking; early in the hall, while it is empty, and by day by the stalls.
        void Turns(double pace)
        {
            foreach ((Keys key, double walks) in ((Keys, double)[])[(Keys.S, 0.55), (Keys.D, 0.8), (Keys.W, 0.55), (Keys.A, 0.8), (Keys.S, 0.3)])
            {
                h.Down(key).For(walks * pace);
                h.Up(key).For(0.75);
            }
        }
        At(6.6, 31.8, 15.6, "01-in-the-hall");
        Turns(1);
        At(12.6, 35.6, 38.2, "02-by-the-stalls");
        Turns(1.3);
        double glow = h.Player.Glow;
        foreach (Keys key in (Keys[])[Keys.D, Keys.S, Keys.A, Keys.W])
        {
            h.Tap(key).For(0.06).Down(key).For(0.32);
            h.Up(key).For(0.8);
        }
        Check.That(h.Player.Glow < glow, "And they were ravens.");
        h.For(1);
        film.Cut();
    }

    [GpuTest]
    public static void TheEveningTheStrangerGotUp(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), pointer: true, ["tavern", "stranger"]) { Step = Film.Watched ? 2 : 120 };
        film.Cut();
        Hands h = film.Hands;
        TavernState st = Before(h);
        film.Scene("01-across-from-him");
        SitDown(h, st);
        Check.That(h.Until(() => h.Session.Dare.Scares, 9), "He gets up.");
        film.Scene("02-the-fight");
        var fighter = new DareFighter(h.Session, 0.22);
        double begun = h.Session.Clock;
        while (h.Session.Dare.State != null && h.Session.Clock - begun < 400)
        {
            Play(h, fighter);
            if (h.Player.Health < 50) h.Player.Mend(30);
        }
        LetGo(h);
        Check.That(st.Dared == 1, "He is beaten.");
        film.Scene("03-the-house");
        h.PointAtScreen(1180, 90).For(9);
        Guest him = h.Session.Tavern.Find(Folk.Stranger)!;
        h.WalkTo(st.X + him.X / TS + 1.6, st.Y + him.Y / TS + 1.2, 20);
        film.Scene("04-his-cloak");
        TavernYouTests.Meet(h, st, Folk.Stranger);
        h.For(5);
        TavernYouTests.Say(h, TavernAnswer.Chat);
        h.For(4);
        TavernYouTests.Say(h, TavernAnswer.Bye);
        h.PointAtScreen(1180, 90);
        Check.That(h.Until(() => h.Player.Bag.Ravens, 8), "They have it on.");
        h.For(1);
        foreach ((Keys key, double wait) in ((Keys, double)[])[(Keys.D, 0.9), (Keys.S, 0.9), (Keys.D, 0.9), (Keys.W, 0.9), (Keys.A, 1.2)])
        {
            h.Tap(key).For(0.06).Down(key).For(0.32);
            h.Up(key).For(wait);
        }
        film.Cut();
    }
}
