// The sounds of what happens to the player that belong to no thing's table (engine guide §10): taking something
// up, making something, waking after dying, and a level gained. Names are the client's sound library's.

namespace Game.Content;

public static class Cues
{
    public const string Pickup = "pickup";
    public const string Craft = "craft";
    public const string Wake = "wake";
    public const string LevelUp = "level.up";

    public static IEnumerable<string> Names => [Pickup, Craft, Wake, LevelUp];
}
