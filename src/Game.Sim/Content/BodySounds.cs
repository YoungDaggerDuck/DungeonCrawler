// The sounds of a body, by its family (engine guide §10): being hurt and dying. A creature's family is in its
// line of Creatures; the player's is "player". A new creature of a family that is here needs no new sound.

namespace Game.Content;

public sealed record BodySounds(string Hurt, string Dies)
{
    /// <summary>Every family's sounds, by the family's name (CreatureKind.Family, or "player").</summary>
    public static readonly IReadOnlyDictionary<string, BodySounds> ByFamily = new Dictionary<string, BodySounds>
    {
        ["player"] = new("hurt.player", "die.player"),
        // Whoever walks with the player (decision 0148): hurt, and sat down on the ground.
        ["friend"] = new("hurt.friend", "friend.sits"),
        // The Stranger, and the ravens he is (decision 0149). Neither dies: one sits down, the others are feathers.
        ["stranger"] = new("hurt.stranger", "hurt.stranger"),
        ["raven"] = new("hurt.raven", "hurt.raven"),
        ["beast"] = new("hurt.beast", "die.beast"),
        ["slime"] = new("hurt.slime", "die.slime"),
        // The raven thieves are people in masks: a grunt, and a bundle that falls (decision 0216).
        ["rook"] = new("hurt.rook", "die.rook"),
        // A bat squeals, and is a flutter that stops; the dead are dry sticks (decision 0256).
        ["bat"] = new("hurt.bat", "die.bat"),
        ["bones"] = new("bones.knock", "bones.knock"),
        ["goblin"] = new("hurt.goblin", "die.goblin"),
        // The rest of the dead, the eye, and the living pots (decision 0265).
        ["shroud"] = new("hurt.shroud", "die.shroud"),
        ["drowned"] = new("hurt.drowned", "die.drowned"),
        ["miner"] = new("hurt.miner", "die.miner"),
        ["keeper"] = new("hurt.keeper", "die.keeper"),
        ["peeper"] = new("hurt.peeper", "die.peeper"),
        ["pot"] = new("hurt.pot", "die.pot"),
        ["crab"] = new("hurt.crab", "die.pot"),
        ["potling"] = new("hurt.potling", "hurt.potling"),
        // The living plants (decision 0266): wet green stuff, a cap, a root, and bark.
        ["cactus"] = new("hurt.cactus", "die.cactus"),
        ["snapper"] = new("hurt.snapper", "die.snapper"),
        ["stoolie"] = new("hurt.stoolie", "die.stoolie"),
        ["rootling"] = new("hurt.rootling", "die.rootling"),
        ["stumper"] = new("hurt.stumper", "die.stumper"),
        ["pitcher"] = new("hurt.pitcher", "die.pitcher"),
        // The spiders, the hare with antlers, and the small cloud (decisions 0268 and 0269).
        ["spider"] = new("hurt.spider", "die.spider"),
        ["weaver"] = new("hurt.weaver", "die.weaver"),
        ["skater"] = new("hurt.skater", "die.skater"),
        ["petalspider"] = new("hurt.petal", "die.petal"),
        ["hare"] = new("hurt.hare", "die.hare"),
        ["cloud"] = new("hurt.cloud", "die.cloud"),
        // Cloth with nobody in it, and wings; the dead who are still about; and stone (decision 0274).
        ["wraith"] = new("hurt.wraith", "die.wraith"),
        ["mothwraith"] = new("hurt.moth", "die.moth"),
        ["ghost"] = new("hurt.ghost", "die.ghost"),
        ["lady"] = new("hurt.lady", "die.ghost"),
        ["digger"] = new("hurt.digger", "die.ghost"),
        ["little"] = new("hurt.little", "die.ghost"),
        ["gargoyle"] = new("hurt.gargoyle", "die.gargoyle"),
        // A chest with legs is wood and bronze; bees are a hum that is cut off (decisions 0212 and 0213).
        ["chest"] = new("chest.hit", "chest.hit"),
        ["bees"] = new("bees.hit", "bees.hit"),
        // A straw man is straw (decision 0236): that he falls apart is the thing itself to say.
        ["straw"] = new("straw.hit", ""),
        // A critter is never hurt (decision 0074), but for those a net holds (decision 0270), which are gone at a stroke.
        ["critter"] = new("", "die.small"),
        ["duck"] = new("", "die.small"),
    };

    /// <summary>The player's.</summary>
    public static BodySounds Player => ByFamily["player"];

    public static BodySounds Of(string family) => ByFamily.TryGetValue(family, out BodySounds? sounds) ? sounds : ByFamily["beast"];

    public IEnumerable<string> Names => [Hurt, Dies];
}
