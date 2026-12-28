// What something holds that is opened, broken open or taken to pieces: one line of the table in Hoards.cs (decision 0168). Data only; what is drawn of it is Game.Sim's (Shore.Hoards.cs), and it goes for any chest there will be.

namespace Game.Content;

public sealed record Hoard
{
    public required string Name { get; init; }

    /// <summary>What it always holds.</summary>
    public HoardLine[] Sure { get; init; } = [];

    /// <summary>And of each of these groups so many lines, none twice, the heavier the likelier: something to eat, an ore, what is of use.</summary>
    public HoardShare[] Some { get; init; } = [];

    /// <summary>
    /// The things of which it holds one, by name; and those of them it holds first, while they are still to be had. A world deals them out: nobody finds the same twice until they have had them all (Shore.Dealt).
    /// </summary>
    public string[] Treasures { get; init; } = [];
    public string[] First { get; init; } = [];
}
