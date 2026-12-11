// A blow the player has begun and that has not yet landed (Player.cs): what it strikes with, how hard it
// strikes a tile, which way it goes, the tile it was aimed at, and the seconds until it lands. It is part of
// what is saved, so a game saved between the start of a swing and its landing still lands it.

using Game.Content;

namespace Game.Sim;

/// <param name="Blow">The blow it strikes creatures with, if any: a pick has none and strikes only the tile.</param>
/// <param name="Harm">How hard it strikes the tile aimed at.</param>
/// <param name="DirX">Which way it goes, across.</param>
/// <param name="DirY">And down.</param>
/// <param name="Tile">The tile aimed at as it began, if one was within reach.</param>
/// <param name="In">Seconds until it lands.</param>
public readonly record struct Swing(BlowKind? Blow, int Harm, double DirX, double DirY, (int X, int Y)? Tile, double In);
