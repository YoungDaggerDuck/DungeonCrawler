// How a grown structure grows (decision 0052; Game.Gen's Forms/Grown.cs): a square grid of slots, each so many tiles a
// side; a walk over the slots from one on the grid's edge, a room in each slot entered, each joined to the room it
// was entered from, until so many rooms stand. A room is so large inside, its walls of the biome's rock. One room in
// so many holds a light, and one in so many a place for a creature (0: none). Everything the rooms and their ways do
// not take is the cave as it was. Data only.

namespace Game.Content;

public sealed record GrownRule
{
    /// <summary>How many slots across and down.</summary>
    public int Slots { get; init; } = 4;

    /// <summary>How many tiles a side a slot is: a room and its walls fit inside one.</summary>
    public int SlotSize { get; init; } = 8;

    /// <summary>How few and how many rooms it grows.</summary>
    public int FewestRooms { get; init; } = 4;
    public int MostRooms { get; init; } = 7;

    /// <summary>How small and how large a room is inside, across or down, in tiles.</summary>
    public int Smallest { get; init; } = 3;
    public int Largest { get; init; } = 5;

    /// <summary>One room in so many holds a light; 0 for none.</summary>
    public int LightOneIn { get; init; }

    /// <summary>One room in so many holds a place for a creature; 0 for none.</summary>
    public int LifeOneIn { get; init; }
}
