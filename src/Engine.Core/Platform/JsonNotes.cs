// What reading a JSON file found that was not as it should be (JsonFields.cs): fields an older file did not
// have, fields of the wrong kind, fields that are not known here, and things a reader kept but put elsewhere
// than the file said. Each was given its default, left alone, or put where it belongs now; these notes are how
// a caller can say so.

namespace Engine.Platform;

public sealed class JsonNotes
{
    /// <summary>Fields that were not there, as an older file would not have them. Their defaults were used.</summary>
    public List<string> Missing { get; } = [];

    /// <summary>Fields of the wrong kind or out of bounds, and anything else a reader could not use. Their defaults were used.</summary>
    public List<string> Wrong { get; } = [];

    /// <summary>Fields that are not known here, as a newer file might have. They were left alone.</summary>
    public List<string> Unknown { get; } = [];

    /// <summary>Things a reader kept, but put elsewhere than the file had them, as this reader understands them.</summary>
    public List<string> Moved { get; } = [];

    /// <summary>True if anything was wrong: something was lost, and the player should be told.</summary>
    public bool Damaged => Wrong.Count > 0;

    /// <summary>Notes something a reader could not use, as a sentence.</summary>
    public void Lost(string sentence) => Wrong.Add(sentence);

    /// <summary>Notes something a reader kept and put elsewhere, as a sentence: nothing was lost, but the player should be told.</summary>
    public void Put(string sentence) => Moved.Add(sentence);
}
