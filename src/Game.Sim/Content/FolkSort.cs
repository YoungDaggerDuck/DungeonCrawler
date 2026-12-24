// What somebody is to the tavern (Folks.cs): whether they are always there, come of an evening, or take a bed for some days.

namespace Game.Content;

public enum FolkSort
{
    /// <summary>They belong to it and are always there.</summary>
    House,

    /// <summary>They live near, and come most evenings.</summary>
    Regular,

    /// <summary>They come, take a bed for one to four days, and go on.</summary>
    Traveller,

    /// <summary>He sits there.</summary>
    Stranger,
}
