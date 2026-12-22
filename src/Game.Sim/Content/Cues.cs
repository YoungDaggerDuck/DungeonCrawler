// The sounds of what happens to the player that belong to no thing's table (engine guide §10): taking something
// up, making something, waking after dying, and a level gained; and of a door, whatever it is made of. Names are the client's sound library's.

namespace Game.Content;

public static class Cues
{
    public const string Pickup = "pickup";
    public const string Craft = "craft";
    public const string Wake = "wake";
    public const string LevelUp = "level.up";

    public const string DoorOpens = "door.opens";
    public const string DoorShuts = "door.shuts";

    public static IEnumerable<string> Names => [Pickup, Craft, Wake, LevelUp, DoorOpens, DoorShuts];
}
