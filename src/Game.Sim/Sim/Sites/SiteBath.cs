// Somebody in warm water (Sites.Bath.cs): where they sit, where they came from, for how long they have been at it, and how long they have been getting out, or under 0 while they are not. In art pixels and seconds.

namespace Game.Sim;

public sealed record SiteBath(double X, double Y, double FromX, double FromY, double For, double OutFor);
