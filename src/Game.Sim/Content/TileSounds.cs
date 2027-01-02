// The sounds of a tile, by its family (engine guide §10, the second of sound's three layers): what a step on
// it, a strike that hurts it, a strike that breaks it, placing it, and a strike too weak for it sound like.
// A new kind of tile of a family that is here needs no new sound. Names are the client's sound library's; ""
// is silence. The simulation asks Of(kind) and says the name it gets (Sim's Sounds.At).

namespace Game.Content;

public sealed record TileSounds(string Step, string Dig, string Break, string Place, string TooHard)
{
    /// <summary>The sounds of a tile of no family: none.</summary>
    public static readonly TileSounds Quiet = new("", "", "", "", "");

    /// <summary>Every family's sounds, by the family's name (TileKind.Family).</summary>
    public static readonly IReadOnlyDictionary<string, TileSounds> ByFamily = new Dictionary<string, TileSounds>
    {
        ["earth"] = new("step.earth", "dig.earth", "break.earth", "place.earth", "clank"),
        ["stone"] = new("step.stone", "dig.stone", "break.stone", "place.stone", "clank"),
        // A rock with a spring in it (decision 0176): a stone to whoever digs or sets it down, and heard of itself (Ambience.cs).
        ["spring"] = new("step.stone", "dig.stone", "break.stone", "place.stone", "clank"),
        // Rock with ore in it, and a lump of it: stone, with metal in how it sounds; and a thing of metal, that rings (decision 0189).
        ["ore"] = new("step.stone", "dig.ore", "break.ore", "place.stone", "clank"),
        ["metal"] = new("", "dig.metal", "break.metal", "place.metal", "clank"),
        ["wood"] = new("step.wood", "dig.wood", "break.wood", "place.wood", "clank"),
        // Natural places (decisions 0071 and 0075): grass underfoot, still water (no feet on it, nothing placed), what is
        // soft and leafy, picked at a stroke, and boughs, which shake as they are struck whether they give or not.
        ["grass"] = new("step.grass", "", "", "", ""),
        ["water"] = new("", "", "", "", ""),
        // Water a hand deep, walked on (decision 0125).
        ["shallows"] = new("step.water", "", "", "", ""),
        // The sea (decision 0162): its shallows are waded to the shins; the rest of it nobody steps on.
        ["sea"] = new("step.wade", "", "", "", ""),
        // And a spring one walks into (decision 0237).
        ["warm"] = new("step.wade", "", "", "", ""),
        // The far lands (milestone 30): snow, ice, wet peat, the water of a bog, cinder, and ground that is soft with threads.
        ["snow"] = new("step.snow", "dig.snow", "break.earth", "place.earth", "clank"),
        ["ice"] = new("step.ice", "dig.stone", "break.stone", "place.stone", "clank"),
        ["mud"] = new("step.mud", "dig.earth", "break.earth", "place.earth", "clank"),
        ["bog"] = new("step.wade", "", "", "", ""),
        ["cinder"] = new("step.cinder", "dig.earth", "break.earth", "place.earth", "clank"),
        ["threads"] = new("step.soft", "dig.earth", "break.earth", "place.earth", "clank"),
        ["lava"] = new("", "", "", "", ""),
        ["leaf"] = new("", "", "pick.leaf", "", ""),
        // A pot, and moss grown over a floor (decisions 0120 and 0121).
        ["clay"] = new("step.stone", "", "break.pot", "", ""),
        ["moss"] = new("step.grass", "", "pick.leaf", "", ""),
        ["bough"] = new("", "shake.bough", "shake.bough", "", "shake.bough"),
    };

    public static TileSounds Of(TileKind kind) => ByFamily.TryGetValue(kind.Family, out TileSounds? sounds) ? sounds : Quiet;

    /// <summary>Every name in it.</summary>
    public IEnumerable<string> Names => [Step, Dig, Break, Place, TooHard];
}
