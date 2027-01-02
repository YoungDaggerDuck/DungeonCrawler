// What a save holds of the chests (Chests.cs; decision 0169): each that has something in it, by its tile; the one that is open, since which tick, and whether it is its first time; those whose lids are going down; and those that stand open by themselves from a tick until another, being given something (decision 0208).

namespace Game.Sim;

public sealed record ChestsKept(IReadOnlyList<((int X, int Y) At, Chest Chest)> All, (int X, int Y, long Since, bool First)? Open, IReadOnlyList<(int X, int Y)> Shutting, IReadOnlyList<(int X, int Y, long From, long Until)> Fed,
    IReadOnlyList<(int X, int Y)> Opened)
{
    public static readonly ChestsKept None = new([], null, [], [], []);
}
