// The smithy's second half (decision 0203; Game.Sim's Crafting, Content's TileKind.Beside): a bellows, which is of use beside a furnace alone; iron and steel made there of ore, coal and iron, both of them going to work while it is done; and the way from the first ore to a
// steel pick, each step with what the one before gives. The first half, the furnace and the anvil, is CraftingTests, and what it looks like OreLookTests.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SmithyTests
{
    static readonly string[] Room = ["##########", "#........#", "#........#", "#........#", "#........#", "##########"];

    static int Id(string recipe) => Recipes.Named(recipe)!.Id;

    static Play Smithy(params (int X, int Y, ushort Kind)[] stands)
    {
        var play = new Play(new TextMap(Room)).Stand(4.5, 3.5);
        foreach ((int x, int y, ushort kind) in stands) play.World.SetTile(TileLayer.Object, x, y, kind);
        return play;
    }

    static ushort At(Play play, int x, int y) => play.World.GetTile(TileLayer.Object, x, y);

    [Test]
    public static void ABellowsIsOfUseBesideAFurnaceAlone()
    {
        Check.That(!Smithy((3, 2, Tiles.Bellows)).Session.Crafting.StationNear("bellows"), "A bellows by itself blows on nothing.");
        foreach ((int dx, int dy) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
        {
            Check.That(Smithy((4, 2, Tiles.Furnace), (4 + dx, 2 + dy, Tiles.Bellows)).Session.Crafting.StationNear("bellows"), $"Beside a furnace ({dx}, {dy}) it is of use.");
            Check.That(Smithy((4, 2, Tiles.FurnaceLit), (4 + dx, 2 + dy, Tiles.BellowsAtWork)).Session.Crafting.StationNear("bellows"), "And while both are at work already.");
        }
        Check.That(!Smithy((4, 2, Tiles.Furnace), (5, 1, Tiles.Bellows)).Session.Crafting.StationNear("bellows"), "Corner to corner it is not beside it.");
        Check.That(!Smithy((3, 2, Tiles.Furnace), (6, 2, Tiles.Bellows)).Session.Crafting.StationNear("bellows"), "Nor across the room.");
        Play play = Smithy((3, 2, Tiles.Furnace), (6, 2, Tiles.Bellows)).Give(Items.IronOre, 2).Give(Items.Coal);
        play.Ask(Order.Craft(Id("iron-bar"))).Step(GameSession.Tick);
        Check.That(play.Player.Bag.CountOf(Items.IronBar) == 0 && play.Player.Bag.CountOf(Items.IronOre) == 2, "With the bellows across the room no iron is made, and nothing is taken.");
        Check.Equal("Needs a bellows beside a furnace near.", play.Notes.Last().Text, "The player is told what is wrong.");
    }

    [Test]
    public static void IronAndSteelPutTheFurnaceAndTheBellowsToWork()
    {
        Play play = Smithy((3, 2, Tiles.Furnace), (4, 2, Tiles.Bellows)).Give(Items.IronOre, 4).Give(Items.Coal, 4);
        var heard = new List<string>();
        play.Session.Sounds.Heard += sound => heard.Add(sound.Name);
        play.Ask(Order.Craft(Id("iron-bar"), 2)).Step(GameSession.Tick);
        Bag bag = play.Player.Bag;
        Check.Equal((2, 0, 2), (bag.CountOf(Items.IronBar), bag.CountOf(Items.IronOre), bag.CountOf(Items.Coal)), "Two bars of iron take four of ore and two of coal.");
        Check.That(At(play, 3, 2) == Tiles.FurnaceLit && At(play, 4, 2) == Tiles.BellowsAtWork, "The furnace burns and the bellows blows.");
        Check.That(heard.Contains(Cues.Blown), "And one hears it.");
        play.Step(4);
        play.Ask(Order.Craft(Id("steel-bar"))).Step(GameSession.Tick);
        Check.Equal((1, 1, 0), (bag.CountOf(Items.SteelBar), bag.CountOf(Items.IronBar), bag.CountOf(Items.Coal)), "A bar of steel is a bar of iron and two of coal.");
        play.Step(4);
        Check.That(At(play, 3, 2) == Tiles.FurnaceLit && At(play, 4, 2) == Tiles.BellowsAtWork, "Made there again, their time begins again.");
        play.Step(6);
        Check.That(At(play, 3, 2) == Tiles.Furnace && At(play, 4, 2) == Tiles.Bellows, "Left alone, both come to rest.");

        // Copper wants no bellows, and sets it to nothing.
        Play copper = Smithy((3, 2, Tiles.Furnace), (4, 2, Tiles.Bellows)).Give(Items.CopperOre, 2).Give(Items.Wood);
        copper.Ask(Order.Craft(Id("copper-bar"))).Step(GameSession.Tick);
        Check.That(copper.Player.Bag.CountOf(Items.CopperBar) == 1 && At(copper, 3, 2) == Tiles.FurnaceLit && At(copper, 4, 2) == Tiles.Bellows, "For copper the furnace burns, and the bellows stands still.");
    }

    [Test]
    public static void EachMetalOpensTheRockTheNextOneLiesIn()
    {
        // The whole way, with nothing given but what the rock gives and some wood, moss and stone: each pick breaks the rock the next ore is in, and rings off the one after.
        (string Pick, ushort Ore, ushort Rock, ushort After)[] way =
        [
            ("stone-pick", Items.CopperOre, Tiles.StoneCopper, Tiles.RimstoneTin),
            ("copper-pick", Items.TinOre, Tiles.RimstoneTin, Tiles.SlateIron),
            ("bronze-pick", Items.IronOre, Tiles.SlateIron, Tiles.GemWallFirst),
        ];
        foreach ((string name, ushort ore, ushort rock, ushort after) in way)
        {
            ItemKind pick = Items.Named(name)!;
            Check.That(pick.Harm > Tiles.Of(rock).Threshold && pick.Harm <= Tiles.Of(after).Threshold, $"A {pick.Title.ToLowerInvariant()} breaks {Tiles.Of(rock).Title.ToLowerInvariant()}, and rings off {Tiles.Of(after).Title.ToLowerInvariant()}.");
            Check.Equal(Items.Of(ore).Name, Tiles.Of(rock).Drops, $"Which gives {Items.Of(ore).Title.ToLowerInvariant()}.");
        }
        Check.That(Items.Named("copper-pick")!.Harm > Tiles.Of(Tiles.RimstoneCoal).Threshold, "Coal lies in rimstone, which a copper pick breaks: it is there before there is iron to melt over it.");
        Check.That(Items.Named("iron-pick")!.Harm > Tiles.Of(Tiles.GemWallFirst).Threshold, "Iron opens deeprock, and the gems in it.");
        Check.That(Items.Named("steel-pick")!.Harm > Items.Named("iron-pick")!.Harm, "Steel is faster still.");

        // And made step by step at the stations there are, from what those give.
        Play play = Smithy((3, 2, Tiles.Furnace), (4, 2, Tiles.Bellows), (5, 2, Tiles.Workbench), (6, 2, Tiles.Anvil)).Give(Items.Wood, 60).Give(Items.CopperOre, 22).Give(Items.TinOre, 6).Give(Items.IronOre, 24).Give(Items.Coal, 40);
        foreach ((string recipe, int times) in new[] { ("copper-bar", 5), ("copper-pick", 1), ("bronze-bar", 6), ("bronze-pick", 1), ("iron-bar", 12), ("iron-pick", 1), ("steel-bar", 6), ("steel-pick", 1) })
        {
            int had = play.Player.Bag.CountOf(Items.Named(Recipes.Named(recipe)!.Makes)!.Id);
            play.Ask(Order.Craft(Id(recipe), times)).Step(0.1);
            Check.Equal(had + times, play.Player.Bag.CountOf(Items.Named(Recipes.Named(recipe)!.Makes)!.Id), $"{times} of {recipe} can be made of what was dug.");
        }
    }
}
