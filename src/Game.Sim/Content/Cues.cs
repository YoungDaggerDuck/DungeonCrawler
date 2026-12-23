// The sounds of what happens to the player that belong to no thing's table (engine guide §10): taking something
// up, making something, waking after dying, and a level gained; of a door, whatever it is made of; and of the temple: its moss, its lamps, and the stone that
// wakes in it. Names are the client's sound library's.

namespace Game.Content;

public static class Cues
{
    public const string Pickup = "pickup";
    public const string Craft = "craft";
    public const string Wake = "wake";
    public const string LevelUp = "level.up";

    /// <summary>A wand with too little Glow for it (decision 0124).</summary>
    public const string WandDry = "wand.dry";

    public const string DoorOpens = "door.opens";
    public const string DoorShuts = "door.shuts";

    // Moss, and a failing lamp (decision 0121).
    public const string MossBack = "moss.back";
    public const string MossIn = "moss.in";
    public const string LampFlares = "lamp.flares";
    public const string LampDies = "lamp.dies";

    // The waking stone (decision 0122).
    public const string SignLights = "sign.lights";
    public const string StoneWakes = "stone.wakes";
    public const string StoneGrinds = "stone.grinds";
    public const string StoneFalls = "stone.falls";
    public const string StoneChips = "stone.chips";
    public const string StoneBreaks = "stone.breaks";
    public const string StoneDives = "stone.dives";
    public const string StoneBursts = "stone.bursts";
    public const string StoneDrinks = "stone.drinks";
    public const string BlockRises = "block.rises";
    public const string BlockSinks = "block.sinks";
    public const string StoneFree = "stone.free";
    public const string CofferOpens = "coffer.opens";

    // The Starwell (decision 0125).
    public const string WhaleSings = "whale.sings";
    public const string WhaleLeaps = "whale.leaps";
    public const string WhaleFalls = "whale.falls";
    public const string StarWakes = "star.wakes";
    public const string StarsGather = "stars.gather";
    public const string StarsKnit = "stars.knit";
    public const string GiftComes = "gift.comes";
    public const string GiftLands = "gift.lands";

    // The keepers' house (decision 0126).
    public const string GlassTurns = "glass.turns";
    public const string RoomWakes = "room.wakes";
    public const string SandRuns = "sand.runs";
    public const string WaterSinks = "water.sinks";
    public const string FlowerOpens = "flower.opens";

    public static IEnumerable<string> Names => [Pickup, Craft, Wake, LevelUp, WandDry, DoorOpens, DoorShuts, MossBack, MossIn, LampFlares, LampDies, SignLights, StoneWakes, StoneGrinds, StoneFalls, StoneChips,
        StoneBreaks, StoneDives, StoneBursts, StoneDrinks, BlockRises, BlockSinks, StoneFree, CofferOpens,
        WhaleSings, WhaleLeaps, WhaleFalls, StarWakes, StarsGather, StarsKnit, GiftComes, GiftLands,
        GlassTurns, RoomWakes, SandRuns, WaterSinks, FlowerOpens];
}
