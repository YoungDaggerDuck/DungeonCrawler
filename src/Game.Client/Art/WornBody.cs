// A body with something on it, as WornDrawings.g.cs holds it (WornHead.cs says how such a piece is written; decision 0138).

namespace Game.Art;

/// <summary>A body with something on it, from its front, its side and its back, where each lies; its arm from the shoulder down, and the colours of that.</summary>
sealed record WornBody((int X, int Y)[] At, string[] Front, string[] Side, string[] Back, string[] Arm, string Tones, string Sleeve);
