// What a save holds of the shore (Shore.cs; decision 0168): the treasures that have been dealt out, by name; the crosses letters have told of and nobody has dug at yet, in tiles; the squares that have been taken from; the chests that are being opened; and a chart that is still being drawn.

namespace Game.Sim;

public sealed record ShoreKept(IReadOnlyList<string> Dealt, IReadOnlyList<(int X, int Y)> Crosses, IReadOnlyList<ShoreTaken> Taken, IReadOnlyList<ShoreChest> Opening, ShoreChart? Chart)
{
    public static readonly ShoreKept None = new([], [], [], [], null);
}
