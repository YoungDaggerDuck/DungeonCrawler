// One line of what a hoard holds (Hoard.cs; decision 0168): an item, how many of it at the least and at the most, and how heavily it weighs where only some of the lines are drawn.

namespace Game.Content;

public readonly record struct HoardLine(string Item, int Least, int Most = 0, int Weight = 1)
{
    public int Up => Math.Max(Least, Most);
}
