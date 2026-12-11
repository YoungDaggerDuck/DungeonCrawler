// An order to the mixer: plain numbers, no names and nothing to make, so it can be queued from the game's thread
// and carried out on the mixer's at the start of its next block (engine guide §10, OrderQueue.cs). Made with the
// functions here, never field by field.

namespace Engine.Audio;

public readonly record struct MixOrder(MixKind Kind, int Sound, int Take, float Rate, float Gain, float Pan, Bus Bus)
{
    /// <summary>A take of a sound, played this many times as fast, this strong, from -1 (left) to 1 (right).</summary>
    public static MixOrder Play(int sound, int take, double rate = 1, double gain = 1, double pan = 0) =>
        new(MixKind.Play, sound, take, (float)rate, (float)gain, (float)Math.Clamp(pan, -1, 1), Bus.Sounds);

    /// <summary>A bus's volume, from 0 to 1.</summary>
    public static MixOrder Volume(Bus bus, double volume) => new(MixKind.Volume, 0, 0, 1, (float)Math.Clamp(volume, 0, 1), 0, bus);

    public static MixOrder StopAll(Bus bus) => new(MixKind.StopAll, 0, 0, 1, 0, 0, bus);

    /// <summary>A song of the mixer's by number, or silence (a fade of 2 s) for any number below 0.</summary>
    public static MixOrder Song(int song) => new(MixKind.Song, Math.Max(song, -1), 0, 1, 1, 0, Bus.Music);
}
