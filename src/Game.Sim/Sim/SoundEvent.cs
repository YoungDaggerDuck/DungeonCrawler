// Something that could be heard: its name and where it happened, in art pixels. The simulation raises these
// (GameSession.Sounded) and knows nothing of what plays them. Nothing listens yet: sound has its own milestone.

namespace Game.Sim;

public readonly record struct SoundEvent(string Name, double X, double Y);
