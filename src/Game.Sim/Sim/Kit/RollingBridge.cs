// A bridge that is rolling out (Kit.Bridge.cs, decision 0236): the tile it lays next, which way, how many it has laid and how many it will, and for how long it has been at this one.

namespace Game.Sim;

public readonly record struct RollingBridge(int X, int Y, int WayX, int WayY, int Laid, int Long, double Since);
