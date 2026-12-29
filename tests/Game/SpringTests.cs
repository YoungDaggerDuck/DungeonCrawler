// Springs as blocks (decision 0176; the owner, 27 December 2026: "waterfall wont work imagine player wants to mine that block etc... Although I love the look of it? Can we figure something out?"): each is one stone of a wall, which is dug and set down like any other. Water falls down its own front wherever that front is open; those side by
// side make one broad fall, and with one of them gone the fall is so much narrower.

using Engine;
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

    [Test]
    public static void OneIsTheRockItIsSetIn()
    {
        // Decision 0206: its state says which, and whatever asks what rock it is has that answer.
        ushort[] rocks = [Tiles.MossrockWall, Tiles.StoneWall, Tiles.EarthWall, Tiles.BasaltWall, Tiles.RimstoneWall, Tiles.SlateWall, Tiles.DeeprockWall, Tiles.SandstoneWall, Tiles.WhiteMarbleWall, Tiles.RoseMarbleWall, Tiles.NavyMarbleWall, Tiles.SaltstoneWall, Tiles.TurfEarthWall,
            Tiles.TurfCobbleWall, Tiles.TurfBlockWall];
        foreach (ushort rock in rocks) Check.Equal(rock, Tiles.RockOf(Tiles.SpringWall, Tiles.SpringIn(rock)), $"A spring in {Tiles.Of(rock).Title.ToLowerInvariant()} is that rock.");
        Check.Equal(rocks.Length, rocks.Select(Tiles.SpringIn).Distinct().Count(), "Each rock has a state of its own.");
        Check.Equal(Tiles.SpringIn(Tiles.StoneWall), Tiles.SpringIn(Tiles.StoneCopper), "Rock with ore in it is that rock too.");

        // Set down, it takes the rock beside it; by itself in a room it is as the lagoon's are.
        Play play = Room();
        for (int x = 9; x < 14; x++) play.World.SetTile(TileLayer.Wall, x, 1, x == 11 ? Tiles.None : Tiles.SlateWall);
        play.Give(Items.SpringStone, 2).Stand(11.5, 3.4).Hold(Items.SpringStone).AimAt(11.5, 1.5).Use();
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Wall, 11, 1) == Tiles.SpringWall, 2), "A spring is set into a gap in slate.");
        Check.Equal(Tiles.SlateWall, Tiles.RockOf(Tiles.SpringWall, play.World.GetState(TileLayer.Wall, 11, 1)), "It is slate there.");
        play.Use(false).Step(0.5);
        play.Stand(9.5, 4.5).AimAt(10.5, 4.5).Use();
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Wall, 10, 4) == Tiles.SpringWall, 2) && play.World.GetState(TileLayer.Wall, 10, 4) == 0, "In the open it is mossy rock, as the lagoon's are.");
    }

    [Test]
    public static void TheForestsBrookComesOutOfTheRockAndGoesUnderItAgain()
    {
        var plan = new Plan(1);
        Laid laid = plan.Landmarks.Everywhere().First(l => l.Kind == plan.Structures.IndexOf("forest"));
        var world = new World(1);
        for (int cy = Num.FloorDiv(laid.Y - 2, Chunk.Size); cy <= Num.FloorDiv(laid.Y + laid.Height + 2, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(laid.X - 2, Chunk.Size); cx <= Num.FloorDiv(laid.X + laid.Width + 2, Chunk.Size); cx++) world.AddChunk(ChunkGen.Make(plan, cx, cy));
        List<(int X, int Y)> springs = [], brook = [];
        for (int y = laid.Y - 1; y <= laid.Y + laid.Height; y++)
            for (int x = laid.X - 1; x <= laid.X + laid.Width; x++)
            {
                if (world.GetTile(TileLayer.Wall, x, y) == Tiles.SpringWall) springs.Add((x, y));
                if (world.GetTile(TileLayer.Ground, x, y) == Tiles.BrookWater && !world.IsWall(x, y)) brook.Add((x, y));
            }
        Check.That(springs.Count >= 2, $"It begins in springs ({springs.Count}).");
        Check.That(springs.All(q => Tiles.RockOf(Tiles.SpringWall, world.GetState(TileLayer.Wall, q.X, q.Y)) == Tiles.TurfEarthWall), "They are in the earth that grass grows on, as the rock round the path is.");
        Check.That(springs.All(q => brook.Contains((q.X, q.Y + 1))), "Each falls into the brook.");
        // From them on it is one water, whose end lies against rock: it goes on under it.
        var one = new HashSet<(int, int)> { (springs[0].X, springs[0].Y + 1) };
        var edge = new Queue<(int X, int Y)>([(springs[0].X, springs[0].Y + 1)]);
        while (edge.TryDequeue(out (int X, int Y) at))
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                if (world.GetTile(TileLayer.Ground, at.X + dx, at.Y + dy) is Tiles.BrookWater or Tiles.SteppingStone && !world.IsWall(at.X + dx, at.Y + dy) && one.Add((at.X + dx, at.Y + dy))) edge.Enqueue((at.X + dx, at.Y + dy));
        Check.That(brook.All(q => one.Contains(q)), $"The brook is one water ({one.Count} tiles of it hang together, {brook.Count} are of it).");
        Check.That(brook.Count >= 30, $"And a long one ({brook.Count} tiles).");
    }
}
