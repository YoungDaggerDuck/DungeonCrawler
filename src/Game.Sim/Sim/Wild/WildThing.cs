// What sort of thing stands or lies out in the world for the player to use (Wild.cs; decision 0158).

namespace Game.Sim;

public enum WildThing
{
    None,

    /// <summary>A flower of the green book: which, and for the echo lilies which of the four (Herbal).</summary>
    Flower,

    /// <summary>Somebody who waits for the player out there (Errands.Waits.cs).</summary>
    Folk,

    /// <summary>A fish bowl, to put a fish in or take one out (Bowls.cs).</summary>
    Bowl,

    /// <summary>What an errand has put somewhere: the line's place among all of them times sixteen, and the lead's in the errand (Errands.Lies.cs).</summary>
    Found,

    /// <summary>What the sea has brought and is taken by hand, a bottle or a clam's pearl (Shore.cs, decision 0168): the tile it is on, in one number (Wild.Pack).</summary>
    Washed,

    /// <summary>A chest, to be opened or shut (Chests.cs, decision 0169): its tile likewise.</summary>
    Chest,

    /// <summary>A bed of one's own (Rest.cs, decision 0209): its west front tile likewise.</summary>
    Bed,

    /// <summary>What the player left where they fell (Packs.cs, decision 0210), by its own number.</summary>
    Pack,

    /// <summary>A chest with legs that is up and running, to be taken hold of (Bolt.cs, decision 0212), by the creature's number.</summary>
    Legs,

    /// <summary>Something that stands at a site, or warm water there (Sites.cs, decision 0213): its tile, in one number.</summary>
    Site,

    /// <summary>The hermit, for a word (Hermit.cs, decision 0215).</summary>
    Hermit,

    /// <summary>What hangs in the slime that has the player inside it (Gulps.Loose.cs, decision 0223).</summary>
    Gulp,

    /// <summary>The long table of the house of yesterday, laid (Yesterdays.cs, decision 0227).</summary>
    Feast,

    /// <summary>An old shell, by its place in the list of them (OldShells.cs, decision 0229).</summary>
    OldShell,
}
