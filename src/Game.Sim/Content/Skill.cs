// The skills the player levels up by doing (decision 0035): each a line of the table in Skills.cs.

namespace Game.Content;

public enum Skill
{
    Digging,
    Melee,
    Ranged,
    Walking,

    /// <summary>Making things (decision 0036): a level lets a station stand farther off. It locks nothing.</summary>
    Crafting,

    /// <summary>Fishing (decision 0157): a level makes the line hold more, and something come sooner.</summary>
    Fishing,
}
