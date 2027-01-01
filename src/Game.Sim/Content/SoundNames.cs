// Every sound the content names, from every table that names one (engine guide §10): tiles by family, bodies
// by family, blows, shots, the cues, the ambience (decision 0075) and creatures' calls (decision 0074). A table that comes to name a sound is added here, and the tests read
// it both ways: every name here is in the client's library, and every sound in the library is named here or
// by the interface.

namespace Game.Content;

public static class SoundNames
{
    public static IEnumerable<string> All() =>
        TileSounds.ByFamily.Values.SelectMany(s => s.Names)
            .Concat(BodySounds.ByFamily.Values.SelectMany(s => s.Names))
            .Concat(Blows.All.SelectMany(b => new[] { b.Sound, b.Warns, b.Lands }))
            .Concat(Shots.All.SelectMany(s => new[] { s.Sound, s.Lands, s.Bursts }).Where(name => name.Length > 0))
            .Concat(Shots.All.Select(s => s.Readies))
            .Concat(CloudKinds.All.Select(c => c.Sound))
            .Concat(Cues.Names)
            .Concat(Ambience.Names)
            .Concat(Creatures.All.SelectMany(c => new[] { c.Call, c.Wakes, c.Manner.Shuts, c.Flees ? c.Runs : "" }))
            .Concat(Creatures.All.Select(c => c.Hops?.Lands ?? ""))
            .Where(name => name.Length > 0)
            .Distinct();
}
