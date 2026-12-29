// What the rock about a place is, where that is not the land's own (decisions 0185 and 0202; the owner, 28 December 2026, of the oasis: "Sandstone is great!", and of rock under grass: "FUCKING LOVE all 3"): for some tiles round a structure, or
// along a valley, its rock is another, by the wall's name. How far it goes from the place's edge is uneven, from the least to the most, in tiles; no farther than Plots.Reach and its plot's edge allow, or for a valley as far as it tells of itself
// (Gen/Girdles.cs). Nothing is opened or shut by it. What lies where the cave is open there, and what is under the rock, its line says too; with nothing said, the land's floor stays, and under the rock is what is always under it.
//
// Round a place under the sky the roof has fallen away as far as that rock goes: the ground under it is open to the sky, and that is why grass grows on it, and why the day reaches right up to its front (Rendering/LightField.cs).

namespace Game.Content;

public sealed record Girdle(string Wall, double Least, double Most)
{
    /// <summary>The ground under its rock, by name: what lies bare where one digs. None: the wall's own (TileKind.Under).</summary>
    public string Under { get; init; } = "";

    /// <summary>The ground on what is open there, by name; none: the land's stays.</summary>
    public string Floor { get; init; } = "";

    /// <summary>And on the last tile and a half of it, where that differs: grass that runs out under the roof. None: Floor there too.</summary>
    public string Fringe { get; init; } = "";

    /// <summary>True where the ground under its rock lies bare along its walls, and here and there: stone, under sand that the wind has blown in.</summary>
    public bool Bares { get; init; }
}
