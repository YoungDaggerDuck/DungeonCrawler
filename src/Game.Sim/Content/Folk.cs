// The people of the tavern (milestone 21, decision 0141), by name: the house, those who live near and come of an evening, those who travel, and the one nobody knows. Folks.cs says who each of them is, TavernTalk.cs what they say, and the client's FolkArt.cs how they
// look. A save names them; the numbers are never saved.

namespace Game.Content;

public enum Folk
{
    /// <summary>Nobody.</summary>
    None,

    // The house.
    Holger, Berit, Liv, Nils, Ebbe,

    // Those who live near.
    Knud, Gudrun, Frode, Agnete, Villads, Birger, Magnus, Rosa, Tilde,

    // Those who travel.
    Signe, Rune, Dagny, Ulf, Freja, Pernille, Mikkel, Yrsa, Bo, Torben, Odd, Jonas, Ida, Emil, Lone, Asta, Kaj, Balder, Edda, Osvald, Mo, Viggo, Alma, Theo, Hjalmar, Nanna, Eske,

    /// <summary>He who sits alone.</summary>
    Stranger,

    /// <summary>She who counts everything that has legs (decision 0270). She lives near, as those further up do, and stands last since the others' chances go by their numbers.</summary>
    Linnea,
}
