// The first of sound's three layers (engine guide §10): the simulation says what happened and where, and nothing
// more. A name (from a content table: TileSounds, BodySounds, a blow's, a shot's, or Cues), a place in art
// pixels, and how loud, from 0 to 1. Saying it only raises Heard; it draws no random number and changes
// nothing, so the world plays out the same whether anyone listens or not. The client's Soundscape listens.

namespace Game.Sim;

public sealed class Sounds(GameSession s)
{
    readonly GameSession session = s;

    /// <summary>Raised for everything that could be heard.</summary>
    public event Action<SoundEvent>? Heard;

    /// <summary>Says that a sound of a name was made at a place; a name of "" is silence and says nothing.</summary>
    public void At(string name, double x, double y, double loudness = 1)
    {
        if (name.Length == 0) return;
        Heard?.Invoke(new SoundEvent(name, x, y, loudness));
    }

    /// <summary>The session it belongs to.</summary>
    public GameSession Session => session;
}
