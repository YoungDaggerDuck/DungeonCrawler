// What an order to the mixer asks for (MixOrder.cs).

namespace Engine.Audio;

public enum MixKind : byte
{
    /// <summary>Play a take of a sound, at a speed, a strength and a place from left to right.</summary>
    Play,

    /// <summary>Set a bus's volume; it moves there over a few hundredths of a second.</summary>
    Volume,

    /// <summary>Let everything on a bus fade away.</summary>
    StopAll,

    /// <summary>Play a song on the music bus, fading out what was playing; a song number below 0 is silence.</summary>
    Song,
}
