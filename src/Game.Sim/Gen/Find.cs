// One thing that lies along the shore, as generation laid it (Washed.cs; decision 0168): which kind, by its place in the table (Finds.cs), and the tile it itself is on. With Wide tiles to it, it lies over the others of its row beside that one (Washed.Lead says how many of them to the west).

using Game.Content;

namespace Game.Gen;

public readonly record struct Find(int Which, int X, int Y)
{
    public FindKind Kind => Finds.All[Which];
}
