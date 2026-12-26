// The Blushgrove saved in the middle of everything one can be in the middle of there (decisions 0137 and 0138): opened again it is as it was, and plays on as if there had been no save. One world, taken through its whole story, a save at each turn of it.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GroveSavingTests
{
    const int TS = World.TS;

    [Test]
    public static void SavedInTheMiddleOfAnythingItPlaysOnAsIfThereHadBeenNoSave()
    {
        using var temp = new TempFolder("grove");
        var storage = new Storage(temp.Folder);
        OpenedWorld world = SavedGame.Begin(storage, 3, "w");
        try
        {
            var plan = new Plan(3);
            Laid laid = plan.Landmarks.Everywhere().Single(l => l.Kind == plan.Structures.IndexOf("blushgrove"));
            GameSession Session() => world.Session;
            GroveState State() => Session().Blushgrove.State!;
            Session().Spawning.Quiet = true;

            void Steps(double seconds)
            {
                for (int i = 0; i < (int)(seconds * 60); i++) Session().Step();
            }
            // Beside a tile of the plan, on the first side of it one can stand on.
            void Beside((int X, int Y) tile)
            {
                Session().Player.StandAt((laid.X + tile.X + 0.5) * TS, (laid.Y + tile.Y + 0.5) * TS);
                Session().Generation.EnsureAround((laid.X + tile.X + 0.5) * TS, (laid.Y + tile.Y + 0.5) * TS);
                foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(0, 1), (1, 0), (-1, 0), (0, -1), (1, 1), (0, 2), (2, 0)])
                {
                    (int x, int y) = (laid.X + tile.X + dx, laid.Y + tile.Y + dy);
                    if (Body.Blocked(Session().World, x, y)) continue;
                    Session().Player.StandAt((x + 0.5) * TS, (y + 0.5) * TS);
                    Session().Player.LookTo(-dx, -dy);
                    Session().Step();
                    return;
                }
            }
            void E(GroveSpot meant, string what)
            {
                Player who = Session().Player;
                Check.Equal(meant, Session().Blushgrove.Chosen.Spot, $"It is {what} that E uses (from {who.Body.X - laid.X * TS:0}, {who.Body.Y - laid.Y * TS:0}, the old man at {Blushgrove.ManAt(State()).X - laid.X * TS:0}, {Blushgrove.ManAt(State()).Y - laid.Y * TS:0}).");
                Session().Input.InteractPressed = true;
                Session().Step();
                Session().Input.InteractPressed = false;
                Session().Step();
            }
            void SaveAndPlayOn(string what, bool midway)
            {
                Check.That(midway, $"They are in the middle of it: {what}.");
                Check.That(world.Saving.SaveNow().Done, "It is saved.");
                ulong at = Session().Hash();
                Steps(4);
                ulong later = Session().Hash();
                world.Dispose();
                world = SavedGame.Open(storage, "w", newSeed: 5);
                Session().Spawning.Quiet = true;
                Check.Equal(at, Session().Hash(), $"Opened again it is the world that was saved: {what}.");
                Steps(4);
                Check.Equal(later, Session().Hash(), $"And it plays on as if there had been no save: {what}.");
            }

            Beside((37, 47));
            Steps(0.5);
            Check.That(State() is { Told: false }, "They have come in.");
            SaveAndPlayOn("nothing begun", true);

            // The old man on his way home, some tea picked.
            (double mx, double my) = Blushgrove.ManAt(State());
            Session().Player.StandAt(mx - 20, my + 4);
            Session().Step();
            E(GroveSpot.Man, "the old man");
            Steps(Blushgrove.ThinksFor + 1);
            (int tx, int ty) = (0, 0);
            for (int y = 0; y < BlushgrovePlan.High; y++)
                for (int x = 0; x < BlushgrovePlan.Wide; x++)
                    if (Session().World.GetTile(TileLayer.Object, laid.X + x, laid.Y + y) == Tiles.GroveTea) (tx, ty) = (x, y);
            Beside((tx, ty));
            E(GroveSpot.Tea, "the tea");
            SaveAndPlayOn("the old man on his way, a tile of tea picked", Blushgrove.ManWalks(State()));

            // The cup, being poured; and the hat, on its way to the hand.
            Steps(20);
            Session().Player.Bag.Add(Items.TeaLeaves, 4);
            Session().Player.StandAt(laid.X * TS + BlushgrovePlan.Cup.X + 4, laid.Y * TS + BlushgrovePlan.Cup.Y + 31);
            Session().Player.LookTo(0, -1);
            Session().Step();
            E(GroveSpot.Man, "the old man at his counter");
            Steps(1);
            SaveAndPlayOn("the cup half full", State() is { Tea: 1, TeaFor: > 0.5 });
            E(GroveSpot.Cup, "the cup");
            E(GroveSpot.Man, "the old man again");
            Steps(1);
            SaveAndPlayOn("the hat held up", Session().Giving.Now is { Item: Items.BlossomHat, For: > 0.5 });

            // Crumbs on the water, and no koi yet.
            Beside(BlushgrovePlan.Crock);
            E(GroveSpot.Crock, "the crock");
            Steps(1);
            SaveAndPlayOn("crumbs on the water", State() is { CrumbsFor: > 0.5 and < Blushgrove.LeapsAfter });
            Steps(2);

            // Three bells of five.
            foreach (int bell in Blushgrove.TheTune[..3])
            {
                Beside(BlushgrovePlan.Bells[bell]);
                E(GroveSpot.Bell, "a bell");
            }
            SaveAndPlayOn("three bells rung", State().Tune == 3);

            // In the spring, hearts coming back.
            Session().Player.Health = 20;
            Session().Player.StandAt((laid.X + 60.5) * TS, (laid.Y + 14.4) * TS);
            Session().Player.LookTo(0, -1);
            Session().Step();
            E(GroveSpot.Spring, "the spring");
            Steps(1.2);
            SaveAndPlayOn("sitting in the spring", State() is { Sits: 1 } && Session().Player.Health < 90);
            Session().Input.MoveY = 1;
            Steps(2);
            Session().Input.MoveY = 0;

            // A flame in hand, dusk falling, lights on the water, and the fox on its way.
            Beside(BlushgrovePlan.Hearth);
            E(GroveSpot.Hearth, "the fire");
            Beside(BlushgrovePlan.Crock);
            E(GroveSpot.Crock, "the crock with a flame");
            Beside(BlushgrovePlan.Altar);
            E(GroveSpot.Altar, "the altar");
            for (int i = 0; i < 60 * 20 && State().Fox != 2; i++) Session().Step();
            SaveAndPlayOn("the fox on its way, the dusk falling, lights on the water", State() is { Fox: 2, Flame: true, Boats: true, Dusk: > 0.05 and < 0.95 });

            // The last of the lanterns, and the old cherry as it wakes.
            for (int k = 0; k < BlushgrovePlan.Lanterns.Length; k++)
                if (!Session().Blushgrove.Burns(State(), k) && k != Blushgrove.IsleLantern)
                {
                    Beside(BlushgrovePlan.Lanterns[k]);
                    E(GroveSpot.Lantern, "a lantern");
                }
            Steps(5);
            Check.That(Session().Blushgrove.AllLit(State()), "All of them burn.");
            Beside(((int)(State().FoxX / TS), (int)(State().FoxY / TS)));
            Steps(4);
            Session().Player.StandAt(laid.X * TS + 592, laid.Y * TS + 392);
            Session().Player.LookTo(0, -1);
            Session().Step();
            E(GroveSpot.Tree, "the old cherry");
            Steps(2);
            SaveAndPlayOn("the old cherry waking", State() is { WakesFor: > 1.5 and < Blushgrove.HeartAfter } && Session().Player.HeartsGiven == 0);
            Steps(3);
            Check.Equal(1, Session().Player.HeartsGiven, "Its heart is given once, whenever it was saved.");
            SaveAndPlayOn("everybody on the way to the table", Blushgrove.ManWalks(State()));
            Steps(4);
            Check.Equal(Blushgrove.Hat | Blushgrove.Pearl | Blushgrove.Sandals | Blushgrove.Heart, State().Gave, "All they did something for has been given; the robe still waits, for the bells were left off.");
        }
        finally
        {
            world.Dispose();
        }
    }
}
