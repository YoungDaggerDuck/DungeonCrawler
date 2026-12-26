// Something the player has said they will do, as the corner of the screen and the map show it, whoever asked for it and however: a note of the tavern's board (Tavern.PledgeOf) or an errand (Errands.PledgeOf). Decisions 0147 and 0156.

using Game.Content;

namespace Game.Sim;

/// <param name="Title">What it is called.</param>
/// <param name="Kind">What is asked for.</param>
/// <param name="What">Which item, creature, place or deed, by its name.</param>
/// <param name="Has">How much of it there is so far.</param>
/// <param name="Count">How much is asked for.</param>
/// <param name="TakenBy">Who takes it.</param>
/// <param name="At">Where it leads, in tiles: nowhere while its breadth is 0.</param>
/// <param name="Ready">True when all of it is there.</param>
/// <param name="Asked">Who asked for it.</param>
/// <param name="Picture">For a deed, an item whose picture stands for it, by its name; empty for none.</param>
public readonly record struct Pledge(string Title, ErrandKind Kind, string What, int Has, int Count, Folk TakenBy, (int X, int Y, int Wide, int High) At, bool Ready, Folk Asked, string Picture = "");
