// A group of what a hoard may hold, and how many lines of it one hoard has (Hoards.cs, decision 0168).

namespace Game.Content;

public sealed record HoardShare(int Many, params HoardLine[] Of);
