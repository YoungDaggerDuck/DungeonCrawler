// Bees that have come along with somebody who brought them a flower (Sites.Bees.cs; decision 0233): where the middle of them is, in art pixels, for how much longer they stay, and how long it is until they can sting again, in seconds.

namespace Game.Sim;

public readonly record struct SiteSwarm(double X, double Y, double Left, double Next);
