// The kinds of weapon that are made of every metal (decision 0196), in the order Items.Arm counts them. What each does is its blow (Blows.cs) or its arrow (Shots.cs); what it looks like is ToolArt.Arms.g.cs, in the same order.

namespace Game.Content;

public enum ArmKind
{
    Sword,
    Dagger,
    Spear,
    Hammer,
    Axe,
    Bow,
}
