// The gems that lie in deeprock (decision 0203), seven of them, in the order of everything that is of one: rock with one in it, the stone itself, and the rings it is set in (GemRings.cs).
//
// It is a class of its own so that the tables of tiles and items, which are made in files of theirs, find it made (as Hues is).

namespace Game.Content;

public static class Gems
{
    public const int Count = 7;

    /// <summary>As names of tiles and items have them, and as the player reads them.</summary>
    public static readonly string[] Names = ["ruby", "topaz", "emerald", "aquamarine", "sapphire", "amethyst", "moonstone"], Titles = ["Ruby", "Topaz", "Emerald", "Aquamarine", "Sapphire", "Amethyst", "Moonstone"];

    /// <summary>The gem that is in a round stone whose crystals are of a colour (Hues): a ruby in a rose one, an amethyst, an aquamarine, a topaz.</summary>
    public static string InHue(int hue) => Names[hue switch { 0 => 0, 1 => 5, 2 => 3, _ => 1 }];
}
