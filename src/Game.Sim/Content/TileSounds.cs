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
        ["wood"] = new("step.wood", "dig.wood", "break.wood", "place.wood", "clank"),
        // Natural places (decisions 0071 and 0075): grass underfoot, still water, what is soft and leafy, and boughs.
        ["grass"] = new("step.earth", "", "", "", ""),
        ["water"] = new("", "", "", "", ""),
        ["leaf"] = new("", "", "", "", ""),
        ["bough"] = new("", "dig.wood", "break.wood", "", "clank"),
    };

    public static TileSounds Of(TileKind kind) => ByFamily.TryGetValue(kind.Family, out TileSounds? sounds) ? sounds : Quiet;

    /// <summary>Every name in it.</summary>
    public IEnumerable<string> Names => [Step, Dig, Break, Place, TooHard];
}
