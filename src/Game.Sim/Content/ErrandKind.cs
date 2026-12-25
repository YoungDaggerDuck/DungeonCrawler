// What an errand asks for (Errand.cs; decision 0156).

namespace Game.Content;

public enum ErrandKind
{
    /// <summary>So many of an item, shown or handed to whoever takes it: counted in the bag.</summary>
    Bring,

    /// <summary>So many of a creature, struck down by the player or by whoever walks with them.</summary>
    Slay,

    /// <summary>A place, gone to and seen.</summary>
    Visit,

    /// <summary>So many of a deed, by its name: a fish caught, a letter read. Whatever does it says so (Errands.Did).</summary>
    Deed,
}
