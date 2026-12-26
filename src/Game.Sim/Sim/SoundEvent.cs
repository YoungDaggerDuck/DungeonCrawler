// Something that could be heard: its name, where it happened, in art pixels, and how loud it was made, from 0
// to 1 (Sounds.cs). The simulation raises these and knows nothing of what plays them.

namespace Game.Sim;

public readonly record struct SoundEvent(string Name, double X, double Y, double Loudness = 1);
