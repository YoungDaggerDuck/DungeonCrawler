// A song that cannot be loaded, and why, in a sentence naming the part and the bar (Song.cs).

namespace Engine.Audio;

public sealed class SongException(string message) : FormatException(message);
