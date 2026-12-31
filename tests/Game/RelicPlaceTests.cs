// Where the swords there is only one of are found (decision 0238; Items.Relics.cs): each in a place that suits it. Two stick in something until they are pulled out (Sites.Swords.cs), some lie in the chest of their place, one now and then in a round stone, and three are given: by the waking
// stone (WakingTests), by the Stranger (DareTests), and by the old man of the Blushgrove once there is nothing left to do there.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class RelicPlaceTests
{
    static readonly string[] open = [.. Enumerable.Repeat(new string('.', 100), 24)];

    static Play Field() => new(new TextMap(open));

    static void E(Play p, double then = 0.1)
    {
        p.Session.Input = p.Session.Input with { InteractPressed = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { InteractPressed = false };
        p.Step(then);
    }

    [Test]
    public static void TheOneInTheHiveComesOutWithItsBees()
    {
        Play p = Field();
        p.World.SetTile(TileLayer.Object, 15, 10, Tiles.HiveSword);
        p.World.SetTile(TileLayer.Object, 21, 10, Tiles.HiveSword);
        p.World.SetTile(TileLayer.Object, 80, 10, Tiles.HiveSword);
        // (With a click on it, whatever is in hand: no pick breaks a hive with a sword in it.)
        p.Give(Items.StonePick).Hold(Items.StonePick).Stand(15.5, 11.6).PointAt(15, 10).Use().Step(0.05).Use(false);
        Check.That(p.Session.Giving.Now is { Item: var item } && item == Items.Honeysting, "It is pulled out, and held up.");
        Check.Equal(Tiles.Hive, p.World.GetTile(TileLayer.Object, 15, 10), "What is left is a hive as any other.");
        Check.That(p.Session.Mobs.All.Any(m => m.Kind.Id == Creatures.Bees) && p.Session.Sites.Stirred, "Its bees come out at once.");
        double whole = p.Player.Health;
        p.Step(Giving.Lasts + 0.1);
        Check.That(p.Player.Health >= whole && p.Player.Bag.CountInSlots(Items.Honeysting) == 1, "Nobody is stung while they hold it up; then it is in the bag.");
        p.Step(3);
        Check.That(p.Player.Health < whole, "And then they are.");
        Check.Equal(Tiles.HiveSword, p.World.GetTile(TileLayer.Object, 21, 10), "Another that is in sight is not taken away before one's eyes.");
        Check.Equal(Tiles.Hive, p.World.GetTile(TileLayer.Object, 80, 10), "One that nobody sees has no sword in it any more: there is only the one.");
    }

    [Test]
    public static void TheOneInTheSandIsThereOnce()
    {
        Play p = Field();
        p.World.SetTile(TileLayer.Object, 15, 10, Tiles.SandSword);
        p.World.SetTile(TileLayer.Object, 80, 10, Tiles.SandSword);
        p.Stand(15.5, 11.6).Step(2);
        Check.Equal(Tiles.SandSword, p.World.GetTile(TileLayer.Object, 80, 10), "While nobody has it, it is in the plan of every beach.");
        E(p, Giving.Lasts + 0.2);
        Check.That(p.Player.Bag.CountInSlots(Items.Whalebone) == 1 && p.World.GetTile(TileLayer.Object, 15, 10) == Tiles.None, "It comes out of the sand, and leaves nothing.");
        p.Step(1.2);
        Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Object, 80, 10), "The other beach has none any more.");
        Check.That(p.Session.Shore.Had(Items.Whalebone) && !p.Session.Shore.Had(Items.Honeysting), "That is remembered, by name.");
    }

    [Test]
    public static void EachPlacesChestHasItsOwnFirst()
    {
        foreach ((string hoard, ushort sword) in (ReadOnlySpan<(string, ushort)>)[("gulp-chest", Items.Gulper), ("goblin-hoard", Items.WardensLamp), ("moon-chest", Items.Starfall), ("mine-chest", Items.Railcutter), ("captains-chest", Items.Cutlass)])
        {
            GameSession s = Field().Session;
            bool first = hoard == "captains-chest";
            int found = 0, at = -1;
            for (int n = 0; n < 24 && found < 2; n++)
                foreach ((ushort item, int count) in s.Shore.Draws(Hoards.Named(hoard)!))
                    if (item == sword) (found, at) = (found + 1, at < 0 ? n : at);
            Check.Equal(1, found, $"{Items.Of(sword).Title} comes out of a {hoard} once.");
            // (A chest under the moon has two such, a sword and a bow, and so has a goblin chief's: each comes out of one of the first two.)
            Check.That(first || at <= (hoard is "moon-chest" or "goblin-hoard" ? 1 : 0), $"And out of the first ({hoard}: number {at + 1}).");
        }
    }

    [Test]
    public static void NowAndThenARoundStoneHasTheGeodesHeart()
    {
        var waits = new List<int>();
        for (int seed = 1; seed <= 40; seed++)
        {
            GameSession s = new Play(new TextMap(open), seed: seed).Session;
            int found = 0;
            for (int n = 1; n <= 400; n++)
                foreach ((ushort item, _) in s.Shore.Draws(Hoards.Named("round-stone")!))
                    if (item == Items.GeodeHeart && ++found == 1) waits.Add(n);
            Check.Equal(1, found, "It is in one of them, and in no other.");
        }
        waits.Sort();
        Console.WriteLine($"    the geode's heart: in the {waits[waits.Count / 2]}th round stone as a rule, the {waits[0]}th at the soonest, the {waits[^1]}th at the latest");
        Check.That(waits[waits.Count / 2] is > 3 and < 18, "Sooner or later, for whoever breaks them.");
    }

    [Test]
    public static void EachStandsInItsPlace()
    {
        Check.Equal(1, Structures.All.First(static s => s.Name == "beach").Things!.Sum(static r => r.Count(static c => c == 'H')), "The hidden beach has one in its sand.");
        var plan = new Plan(1);
        StructureRule bees = plan.Structures.All[plan.Structures.IndexOf("bees")], mine = plan.Structures.All[plan.Structures.IndexOf("old-mine")];
        for (int k = 1; k <= 200; k++)
            Check.Equal(1, Laid.LettersOf(bees, new Mulberry32(k * 7919)).Sum(static r => r.Count(static c => c == 'Q')), "One hive among the bees has one in it.");
        Check.That(Structures.All.First(static s => s.Name == "old-mine").Legend.Any(static l => l.Letter == '2' && l.State == (1 | (Tiles.FirstSeal + FoundChests.Of("mine") << 3))), "And the chest where the rails end is the mine's own.");
    }
}
