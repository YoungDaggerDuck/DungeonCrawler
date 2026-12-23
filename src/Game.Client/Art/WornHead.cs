// What is worn on the explorer, as WornDrawings.g.cs holds it (decision 0138): each piece brings its own part of the figure, in letters of its own, so that any piece goes with any other. FigureLook.cs puts them on. Places are from the middle of the feet;
// `Tones` is a letter and six hexadecimal digits for each colour.

namespace Game.Art;

/// <summary>A head with something on it, from its front, its side and its back.</summary>
sealed record WornHead(int X, int Y, string[] Front, string[] Side, string[] Back, string Tones);

/// <summary>A body with something on it, from its front, its side and its back, where each lies; its arm from the shoulder down, and the colours of that.</summary>
sealed record WornBody((int X, int Y)[] At, string[] Front, string[] Side, string[] Back, string[] Arm, string Tones, string Sleeve);

/// <summary>What is on the legs: other colours for them.</summary>
sealed record WornLegs(string Tones);
