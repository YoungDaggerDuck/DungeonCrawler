// How rare a fish is (FishKind.Grade; the owner, 25 December 2026: "Some of the fish are EXTREMELY rare!"). Good luck counts for more the rarer it is (Angling.Caught.cs), and it is known by a colour wherever it is named.

namespace Game.Content;

public enum FishGrade
{
    /// <summary>There all the time.</summary>
    Common,

    /// <summary>Now and then, at its hour.</summary>
    Uncommon,

    /// <summary>One in twenty or thirty that bite, where and when it bites at all.</summary>
    Rare,

    /// <summary>One in a hundred.</summary>
    VeryRare,

    /// <summary>One in many hundreds: hardly anybody has seen it.</summary>
    Legend,
}
