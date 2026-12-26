// Fishing in the middle of a save (decision 0157): at every act of it, from the swing to the fight, the world is saved, opened and played on, and plays as if there had been no save.

using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class AnglingSavingTests
{
    const int TS = World.TS;

    [Test]
    public static void SavedAtAnyMomentOfItItPlaysOnAsIfThereHadBeenNoSave()
    {
        using var temp = new TempFolder("angling");
        var storage = new Storage(temp.Folder);
        OpenedWorld world = SavedGame.Begin(storage, 4, "w");
        try
        {
            GameSession S() => world.Session;
            S().Spawning.Quiet = true;
            S().Step();
            int px = (int)Math.Floor(S().Player.Body.X / TS), py = (int)Math.Floor(S().Player.Body.Y / TS);
            for (int y = py - 5; y <= py - 2; y++)
                for (int x = px - 4; x <= px + 4; x++)
                {
                    S().World.SetTile(TileLayer.Wall, x, y, Tiles.None);
                    S().World.SetTile(TileLayer.Object, x, y, Tiles.None);
                    S().World.SetTile(TileLayer.Ground, x, y, Tiles.Named("pool-water")!.Id);
                }
            S().Player.Bag.Add(Items.OldRod, 1);
            for (int k = 0; k < Bag.Hotbar; k++)
                if (S().Player.Bag[k].Item == Items.OldRod) S().Input = S().Input with { Slot = k };
            S().Step();
            Check.Equal(Items.OldRod, S().Player.Held.Item, "The rod is in hand.");
            double aimX = (px + 0.5) * TS, aimY = (py - 3.5) * TS;

            // How the hand plays from here for some seconds, as of a world just opened: the same whoever is asked.
            ulong PlayOn(double seconds)
            {
                var hand = new Angler(S());
                for (int i = 0; i < (int)(seconds * 60); i++)
                {
                    Angler.Wish wish = hand.Next();
                    S().Input = S().Input with { UsePressed = wish.Press, UseHeld = wish.Hold, AimX = aimX, AimY = aimY };
                    S().Step();
                }
                return S().Hash();
            }
            var seen = new HashSet<AngleAct>();
            for (int round = 0; round < 12 && seen.Count < Enum.GetValues<AngleAct>().Length; round++)
            {
                var hand = new Angler(S());
                S().Input = S().Input with { AimX = aimX, AimY = aimY, UseHeld = true, UsePressed = true };
                S().Step();
                S().Input = S().Input with { UseHeld = false, UsePressed = false };
                for (int i = 0; i < 60 * 60 && S().Angling.State != null; i++)
                {
                    AngleAct act = S().Angling.State!.Act;
                    // In the midst of an act not saved in yet.
                    if (S().Angling.State!.For > 0.1 && (act != AngleAct.Fights || S().Angling.State!.Fighting) && seen.Add(act))
                    {
                        Check.That(world.Saving.SaveNow().Done, "It is saved.");
                        ulong at = S().Hash(), later = PlayOn(4);
                        world.Dispose();
                        world = SavedGame.Open(storage, "w", newSeed: 9);
                        S().Spawning.Quiet = true;
                        Check.Equal(0, world.Notices.Count, $"Nothing of it is lost ({act}).");
                        Check.Equal(at, S().Hash(), $"Opened again it is the world that was saved ({act}).");
                        Check.Equal(later, PlayOn(4), $"And it plays on as if there had been no save ({act}).");
                        hand = new Angler(S());
                        continue;
                    }
                    Angler.Wish wish = hand.Next();
                    S().Input = S().Input with { UsePressed = wish.Press, UseHeld = wish.Hold, AimX = aimX, AimY = aimY };
                    S().Step();
                }
                for (int i = 0; i < 60; i++) S().Step();
            }
            Check.That(seen.Count >= 7, $"It was saved in all there is to it ({string.Join(", ", seen)}).");
        }
        finally
        {
            world.Dispose();
        }
    }
}
