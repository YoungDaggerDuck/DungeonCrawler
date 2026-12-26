// A round of floor where the waking stone makes moss grow (Waking.Moss.cs; decision 0122): its middle in tiles, how far it reaches now and how far it will, how many tiles a second it spreads, and how
// deep moss grows in it.

namespace Game.Sim;

public readonly record struct Swell(double X, double Y, double Radius, double Most, double Grows, int Level);
