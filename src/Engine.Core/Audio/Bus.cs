// The two buses the mixer sums before its limiter (engine guide §10): every sound effect goes through one and
// the music through the other, each with its own volume.

namespace Engine.Audio;

public enum Bus : byte
{
    Sounds,
    Music,
}
