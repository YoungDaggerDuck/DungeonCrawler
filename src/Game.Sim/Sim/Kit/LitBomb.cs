// A bomb that lies where it was thrown, and how long it has yet (Kit.Blasts.cs, decision 0236).

using Game.Content;

namespace Game.Sim;

public readonly record struct LitBomb(ShotKind Kind, double X, double Y, double Left);
