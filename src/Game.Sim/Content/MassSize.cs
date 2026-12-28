// One size of the masses of harder rock (MassShape.cs): the island is looked at a square of so many tiles at a time, and so many squares in a hundred have one, whose middle disc has a radius from the least to the most, in tiles; and so many smaller discs are tried
// round it that run into it and into each other, its arms.

namespace Game.Content;

public sealed record MassSize(int Square, int Chance, double Least, double Most, int ArmsLeast, int ArmsMost);
