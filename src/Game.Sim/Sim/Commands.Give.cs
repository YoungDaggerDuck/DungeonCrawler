// /give (Commands.cs is the hub): puts some of an item into the player's bag. What does not fit lies at their
// feet, in one drop where they stand, so that nothing is left to chance.

using Game.Content;

namespace Game.Sim;

public sealed partial class Commands
{
    void Give(string[] rest)
    {
        if (rest.Length == 0)
        {
            Refuse("Give what? /give stone 5, for one.");
            return;
        }
        (string name, int count, string? problem) = NameAndCount(rest, MostGiven, "items");
        if (problem != null)
        {
            Refuse(problem);
            return;
        }
        if (Match(name, ItemNames) is not { } id)
        {
            Refuse(NotFound("item", name, ItemNames.Select(k => k.Name)));
            return;
        }
        ItemKind kind = Items.Of(id);
        Player player = s.Player;
        int left = player.Bag.Add(id, count);
        if (left > 0) s.Drops.Spawn(id, left, player.Body.X, player.Body.Y);
        Reply(left == 0 ? $"Gave {kind.Counted(count)}." : $"Gave {kind.Counted(count)}: {left} {(left == 1 ? "lies" : "lie")} at your feet.");
    }
}
