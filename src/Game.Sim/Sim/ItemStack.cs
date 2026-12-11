// Some of one kind of item: what a slot of the bag holds, what is lifted out of one, what lies on the ground
// as a drop. An empty slot holds none of nothing, and nothing else counts as empty. The bag (Bag.cs) keeps
// its stacks within what their kind allows (ItemKind.Stack).

using Game.Content;

namespace Game.Sim;

/// <summary>Some of one kind of item. An empty slot is none of nothing.</summary>
public readonly record struct ItemStack(ushort Item, int Count)
{
    public static readonly ItemStack Empty = new(Items.None, 0);

    public bool IsEmpty => Count <= 0 || Item == Items.None;

    /// <summary>The most of this kind a slot holds: 1 for a tool, 99 for most things.</summary>
    public int Most => Items.Of(Item).Stack;

    /// <summary>The same kind, a count changed; none at all is the empty stack.</summary>
    public ItemStack With(int count) => count <= 0 || Item == Items.None ? Empty : new ItemStack(Item, count);
}
