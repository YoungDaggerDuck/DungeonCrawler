// What whoever walks with the player calls out (Company.Said), for the client to show over their head and to be heard. Nothing in the simulation reads it back.

namespace Game.Sim;

/// <param name="Words">What they say.</param>
/// <param name="Aloud">True for something that will not wait: it takes the place of whatever they were saying.</param>
public readonly record struct FriendWord(string Words, bool Aloud);
