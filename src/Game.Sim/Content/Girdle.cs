// What the rock about a place is, where that is not the land's own (decision 0185; the owner, 28 December 2026, of the oasis: "Sandstone is great!"): for some tiles round a structure its rock is another, by the wall's name, and that rock's own floor lies wherever it is
// dug; on what is open there lies what the wind brought, by the ground's name, with that floor bare here and there. How far it goes from the structure's edge is uneven, from the least to the most, in tiles; no farther than Plots.Reach and what a structure keeps from
// its plot's edge allow (Gen/Girdles.cs).

namespace Game.Content;

public sealed record Girdle(string Wall, string Blown, double Least, double Most);
