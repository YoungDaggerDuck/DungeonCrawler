// Springs as blocks (decision 0176; the owner, 27 December 2026: "waterfall wont work imagine player wants to mine that block etc... Although I love the look of it? Can we figure something out?"): each is one stone of a wall, which is dug and set down like any other. Water falls down its own front wherever that front is open; those side by
// side make one broad fall, and with one of them gone the fall is so much narrower.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SpringTests
{
    // A room with three springs beside each other in its north wall.
    static Play Room()
    {
        var play = new Play(new TextMap(
            "################",
            "################",
            "#..............#",
            "#..............#",
            "#......@.......#",
            "#..............#",
            "################"));
        for (int x = 5; x < 8; x++) play.World.SetTile(TileLayer.Wall, x, 1, Tiles.SpringWall);
        return play;
    }

    [Test]
    public static void OneIsDugAndSetDownSomewhereElse()
    {
        Play play = Room();
        Check.Equal(3, ChunkBaker.SpringRun(play.World, 5, 1), "Three springs side by side are one fall.");
        play.Give(Items.StonePick);
        play.Stand(6.5, 2.6).Hold(Items.StonePick).AimAt(6.5, 1.5).Use();
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Wall, 6, 1) == Tiles.None, 12), "A spring is dug with a stone pick.");
        play.Use(false);
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.SpringStone) == 1, 6), "It comes along in the bag, spring and all.");
        Check.Equal(1, ChunkBaker.SpringRun(play.World, 5, 1), "To the west of the gap one spring is left,");
        Check.Equal(1, ChunkBaker.SpringRun(play.World, 7, 1), "and one to the east.");

        // Into the south wall it can be set, but there its front is against nothing that is open; in the room its water falls.
        play.Stand(10.5, 4.5).Hold(Items.SpringStone).AimAt(11.5, 3.5).Use();
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Wall, 11, 3) == Tiles.SpringWall, 2), "It is set down as any stone is.");
        play.Use(false);
        Check.Equal(0, play.Player.Bag.CountOf(Items.SpringStone), "And is gone from the bag.");
        Check.Equal(1, ChunkBaker.SpringRun(play.World, 11, 3), "Water falls out of it there.");
        play.World.SetTile(TileLayer.Wall, 11, 4, Tiles.StoneWall);
        Check.Equal(0, ChunkBaker.SpringRun(play.World, 11, 3), "With a wall before its front none does.");
    }

    [Test]
    public static void TheSceneShowsEachFallWhereItIs()
    {
        Play play = Room();
        var h = new Hands(play.Session);
        h.For(0.8);
        Scene scene = h.Playing.Scene;
        Check.That(scene.Falls.Count == 1 && scene.Falls[0] == (5, 1, 3), $"One fall of three is seen ({string.Join(", ", scene.Falls)}).");
        int Sheets() => scene.Movers.Count(m => m.OriginY == global::Game.Art.SpringArt.Foot);
        Check.Equal(2, Sheets(), "The sheet of water, and what it throws up at its foot.");
        play.World.SetTile(TileLayer.Wall, 6, 1, Tiles.None);
        for (int frame = 0; frame < 40; frame++)
        {
            h.Frame();
            Check.That(Sheets() >= 2, $"There is water to be seen in every frame while the pictures of the new falls are painted (none in frame {frame} after one was dug out).");
        }
        Check.Equal(2, scene.Falls.Count, "With the middle one gone there are two.");
        Check.Equal(4, Sheets(), "Each with its own.");
        // One is set beside one that runs, and at no moment is there none.
        play.World.SetTile(TileLayer.Wall, 8, 1, Tiles.SpringWall);
        for (int frame = 0; frame < 40; frame++)
        {
            h.Frame();
            Check.That(Sheets() == 4, $"Both falls run in every frame while one of them grows broader ({Sheets() / 2} of them in frame {frame} after a spring was set).");
        }
        Check.That(scene.Falls.Contains((7, 1, 2)), $"And then there is one of two ({string.Join(", ", scene.Falls)}).");
        play.World.SetTile(TileLayer.Wall, 8, 1, Tiles.StoneWall);
        h.For(0.3);
        play.World.SetTile(TileLayer.Wall, 5, 1, Tiles.StoneWall);
        play.World.SetTile(TileLayer.Wall, 7, 1, Tiles.StoneWall);
        h.For(0.3);
        Check.Equal(0, Sheets(), "And with no spring there is no water.");
    }
}
