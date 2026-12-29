// A chest that lies somewhere in the caves (Caches.cs; decision 0212): its west tile, which line of FoundChests it is, and whether it has legs: then nothing is laid there, and it stands there itself (Life.cs).

namespace Game.Gen;

public readonly record struct Cache(int X, int Y, int Kind, bool Runs);
