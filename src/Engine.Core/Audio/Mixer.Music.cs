// The mixer's music bus (Mixer.cs). Songs come with milestone step 5; until then the bus is silent.

namespace Engine.Audio;

public sealed partial class Mixer
{
    int MixMusic() => 0;

    void StopMusic() { }

    void StartSong(int song) { }
}
