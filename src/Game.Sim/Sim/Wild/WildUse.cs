// One thing out in the world that can be used from where the player stands (Wild.cs; decision 0158): what it is, which of its kind, where its foot is and how large it is, in art pixels.

namespace Game.Sim;

public readonly record struct WildUse(WildThing Thing, int Index, double X, double Y, double Wide, double High);
