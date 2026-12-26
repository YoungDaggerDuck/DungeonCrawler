// A sound as a recipe (engine guide §10): its name, how many takes to make, the recipe that lays one take on a
// tape from a seeded source, how far its pitch strays each time it is played (in semitones, either way), the
// most voices of it that may sound at once (0 for no most of its own), and whether it belongs to the interface
// (heard in the middle, at full strength, wherever the player is), and what it is, in words, for the list of
// renders. SoundBank makes the takes.

namespace Engine.Audio;

public sealed record SoundDef(string Name, int Takes, Func<Mulberry32, Tape> Recipe, double Stray = 0, int Most = 0, bool Ui = false, string What = "");
