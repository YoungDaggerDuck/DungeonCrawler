// What natural places give back (decision 0076): flowers picked leave stems that flower again, and a blossom tree
// gathered is bare and blooms again, by the game's own growth table; near or away, the same tile for tile. A bare tree
// stops feet as the tree in bloom did, so the growth table's rule is that a line never changes what a thing stops, and
// what a gathered tree gives falls at the gatherer's feet. A lily and reeds cannot be taken at all.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class PlaceGrowthTests
{
    const int TS = World.TS;

    // A meadow's corner: sky grass with a bed of flowers to the east of the player.
    static Play Field()
    {
        var rows = new string[8];
        for (int y = 0; y < 8; y++) rows[y] = new string('^', 16);
        rows[2] = "^@" + rows[2][2..];
        var play = new Play(new TextMap(rows));
        for (int y = 1; y <= 6; y++)
            for (int x = 6; x <= 13; x++)
                if ((x + y) % 3 != 0) play.World.SetTile(TileLayer.Object, x, y, Tiles.Flowers);
        return play;
    }

    static ushort ObjectAt(Play play, int x, int y) => play.World.GetTile(TileLayer.Object, x, y);

    [Test]
    public static void FlowersPickedComeBackNearOrAway()
    {
        Play near = Field(), away = Field();
        var flowers = new List<(int X, int Y)>();
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 16; x++)
                if (ObjectAt(near, x, y) == Tiles.Flowers) flowers.Add((x, y));
        Check.That(flowers.Count > 20, $"The bed holds flowers ({flowers.Count}).");

        // Every flower picked in both worlds at the same tick: stems are left, and blooms fall.
        foreach (Play play in new[] { near, away })
        {
            play.Step(GameSession.Tick);
            foreach ((int x, int y) in flowers)
            {
                Check.Equal(Strike.Broke, play.Session.Digging.Strike(x, y, 5), "A flower is picked at a stroke.");
                Check.Equal(Tiles.FlowerStems, ObjectAt(play, x, y), "It leaves its stems.");
            }
        }
        int blooms = near.Session.Drops.All.Where(d => d.Item == Items.Bloom).Sum(d => d.Count);
        Check.That(blooms >= flowers.Count && blooms <= 2 * flowers.Count, $"Each gives one or two blooms ({blooms} from {flowers.Count}).");
        Check.That(blooms > flowers.Count && blooms < 2 * flowers.Count, $"Some one and some two ({blooms}).");

        // Ten minutes: one world stays by the bed, the other goes ten chunks away, where the bed is put away, and comes back.
        away.Stand(10 * Chunk.Size + 0.5, 2.5).Step(GameSession.Tick);
        Check.That(away.World.GetChunk(0, 0) == null, "Away, the bed's chunk is put away.");
        int stemsAtFive = 0;
        for (int t = 0; t < 10 * 60 * 60; t++)
        {
            near.Session.Step();
            away.Session.Step();
            if (t == 5 * 60 * 60 - 120) stemsAtFive = flowers.Count(p => ObjectAt(near, p.X, p.Y) == Tiles.FlowerStems);
        }
        away.Stand(1.5, 2.5).Step(GameSession.Tick);
        near.Step(GameSession.Tick);
        Check.Equal(near.World.GetChunk(0, 0)!.Hash(), away.World.GetChunk(0, 0)!.Hash(), "Ten minutes on, the bed is the same tile for tile and timer for timer, near or away.");
        Check.Equal(flowers.Count, stemsAtFive, "Before five minutes, none has flowered again.");
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 16; x++)
            {
                bool was = flowers.Contains((x, y));
                Check.Equal(was ? Tiles.Flowers : Tiles.None, ObjectAt(near, x, y), $"Ten minutes on, ({x}, {y}) {(was ? "has flowered again" : "has no flower, as it had none")}.");
            }
    }

    [Test]
    public static void ATreeGatheredIsBareAndBloomsAgainAndNeverStopsBlocking()
    {
        // A blossom tree two tiles east of the player, who holds a stone pick and walks into it.
        var play = new Play(new TextMap(
            "^^^^^^^^^^",
            "^@^^^^^^^^",
            "^^^^^^^^^^")).Give(Items.StonePick).Hold(Items.StonePick);
        play.World.SetTile(TileLayer.Object, 4, 1, Tiles.BlossomTree);
        GameSession s = play.Session;
        play.Stand(2.5, 1.5).PointAt(4, 1).Use();
        Check.That(play.StepUntil(() => ObjectAt(play, 4, 1) != Tiles.BlossomTree, 30), "The tree is gathered with a stone pick.");
        Check.Equal(Tiles.BareTree, ObjectAt(play, 4, 1), "It is bare.");
        play.Use(false);
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Blossom) > 0, 3), "The blossoms it gave, falling at the gatherer's feet, are taken up.");
        int gathered = play.Player.Bag.CountOf(Items.Blossom);
        play.Step(2);
        Check.That(gathered is >= 1 and <= 3 && play.Player.Bag.CountOf(Items.Blossom) == gathered && s.Drops.All.Count == 0,
            $"One to three blossoms, every one taken up ({play.Player.Bag.CountOf(Items.Blossom)}).");
        Check.Equal(Strike.TooWeak, s.Digging.Strike(4, 1, Items.Of(Items.None).Harm), "A bare hand does not mark a bare tree: it is felled with a pick, as any tree is (decision 0086).");

        // Walking into it every tick, until it blooms: never inside it.
        play.Walk(1, 0);
        double treeLeft = 4 * TS;
        long bloomed = -1;
        for (int t = 0; t < 15 * 60 * 60 && bloomed < 0; t++)
        {
            s.Step();
            ushort tree = ObjectAt(play, 4, 1);
            Check.That(tree is Tiles.BareTree or Tiles.BlossomTree, "The tree stands all the while.");
            if (play.Player.Body.X + play.Player.Body.HalfW > treeLeft + 0.001) Check.That(false, $"Feet are stopped at the tree on every tick ({play.Player.Body.X:0.0} at tick {t}).");
            if (tree == Tiles.BlossomTree) bloomed = t;
        }
        Console.WriteLine($"  places: a blossom tree gathered gave {gathered} blossoms and bloomed again after {bloomed / 60.0 / 60:0.0} minutes");
        Check.That(bloomed >= 8 * 60 * 60 - 60 && bloomed <= 14 * 60 * 60, $"It blooms again in 8 to 14 minutes ({bloomed / 3600.0:0.0}).");

        // Struck with no striker named, what it gives bursts at the middle of the tile, inside the bare tree it leaves,
        // and is never taken up by a player beside it.
        var lost = new Play(new TextMap(
            "^^^^^^^^^^",
            "^@^^^^^^^^",
            "^^^^^^^^^^"));
        lost.World.SetTile(TileLayer.Object, 4, 1, Tiles.BlossomTree);
        lost.Stand(2.5, 1.5);
        Check.Equal(Strike.Broke, lost.Session.Digging.Strike(4, 1, 500), "Struck hard, the tree is gathered.");
        lost.Walk(1, 0).Step(10);
        Check.Equal(0, lost.Player.Bag.CountOf(Items.Blossom), "Burst at the tile's middle, the blossoms are never taken up: they lie inside the tree.");
    }

    [Test]
    public static void AGrowthLineThatChangesWhatBlocksIsRefused()
    {
        static GrowthRule Line(string tile, string becomes) => new() { Tile = tile, Becomes = becomes, After = 60, Within = 120 };
        static string? Sentence(params GrowthRule[] lines)
        {
            try { _ = new GrowthRules(WorldTables.Game with { Growths = lines }); }
            catch (InvalidOperationException e) { return e.Message; }
            return null;
        }
        Check.Equal("The growth table will not do: The line of 'bare-tree' times 'bare-tree', which blocks, and becomes 'flowers', which stops nothing: what grows never traps a body nor opens or closes a way.",
            Sentence(Line("bare-tree", "flowers")), "A line from what blocks to what does not is refused.");
        Check.That(Sentence(Line("flowers", "bare-tree"))?.Contains("becomes 'bare-tree', which blocks", StringComparison.Ordinal) == true, "And from what does not to what blocks.");
        Check.That(Sentence(Line("fence", "greatfern"))?.Contains("times 'fence', which blocks low", StringComparison.Ordinal) == true, "And from what is low to what is not.");
        Check.Equal(null, Sentence(Line("fence", "workbench")), "A line between two things that stop feet alike is taken.");
        Check.Equal(null, Sentence([.. Growths.All]), "The game's table is taken, a bare tree blooming among its lines.");
        GrowthRules game = new(WorldTables.Game);
        Check.Equal(Tiles.BlossomTree, game.For(Tiles.BareTree)?.Becomes ?? Tiles.None, "A bare tree blooms again.");
        Check.Equal(Tiles.Flowers, game.For(Tiles.FlowerStems)?.Becomes ?? Tiles.None, "Stems flower again.");

        // A swing at a lily on its water, or at lily pads, takes nothing (reeds are pulled now: decision 0086, TakingTests).
        var pond = new Play(new TextMap(
            "__________",
            "_@____~~~~",
            "__________")).Give(Items.StonePick).Hold(Items.StonePick);
        pond.World.SetTile(TileLayer.Object, 6, 1, Tiles.PaleLily);
        pond.World.SetTile(TileLayer.Object, 7, 1, Tiles.LilyPads);
        pond.Stand(3.5, 1.5);
        foreach ((int x, ushort kind) in new[] { (6, Tiles.PaleLily), (7, Tiles.LilyPads) })
        {
            pond.PointAt(x, 1).Use().Step(3).Use(false).Step(0.5);
            Check.Equal(kind, ObjectAt(pond, x, 1), $"A swing at {Tiles.Of(kind).Title.ToLowerInvariant()} takes nothing.");
        }
        Check.Equal(0, pond.Session.Drops.All.Count, "And nothing falls.");
    }
}
