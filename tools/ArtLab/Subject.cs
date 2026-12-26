// One thing the lab looks at: a picture, which group and kind it is, and whether it is ours or a part of one
// of the owner's reference pictures. Ours and theirs are the same type, so they are measured by the same code.

using Engine.Graphics;

namespace ArtLab;

public sealed record Subject(string Name, string Group, string Kind, PixelCanvas Picture)
{
    /// <summary>True for our own art; false for a part of a reference picture.</summary>
    public bool Ours { get; init; }

    /// <summary>True for a ground drawn as a tile repeated (decision 0088): it is meant to repeat, so `no-repeat` does not ask it.</summary>
    public bool Tiled { get; init; }

    /// <summary>
    /// True for a picture worked from a picture licensed to the owner and drawn as it is (decision 0090: the meadow's
    /// broadleaf and birch). It keeps the rules of what stands, but for no-ink-outline: its foot is the darkest green of
    /// the owner's picture, which our measure of near black counts.
    /// </summary>
    public bool Licensed { get; init; }

    /// <summary>
    /// True when every pixel of the picture is one art pixel as it was drawn. A reference part reduced by
    /// averaging is not exact, and only the measures of colour and layout are taken from it.
    /// </summary>
    public bool Exact { get; init; } = true;

    /// <summary>
    /// The picture as it looks under a torch. Our art is painted as it looks in full white light, and the
    /// references are screenshots of lit scenes, so colour is compared on this: ours multiplied by the
    /// torch's colour, as the game's light does it, and a reference part as it is.
    /// </summary>
    public PixelCanvas Lit { get; init; } = Picture;

    /// <summary>Measures that are taken and shown for this subject but not scored: where it is meant to differ from the references.</summary>
    public string[] Unscored { get; init; } = [];

    /// <summary>
    /// Rows or columns some measures need pointed out: "face" and "floor" rows, each as first and last; for a thing of
    /// the owner's own pictures, "foot", where it meets the ground, across and down.
    /// </summary>
    public IReadOnlyDictionary<string, int[]> Marks { get; init; } = new Dictionary<string, int[]>();

    /// <summary>
    /// For ours: the part of the owner's own pictures this is set beside and matched against (Matches.cs, decision
    /// 0077), or nothing. Only a part of a picture that may be followed closely may be named: the lab refuses any other.
    /// </summary>
    public string? Against { get; init; }

    /// <summary>
    /// Where the thing is in the picture, for a thing in its setting: a picture of the same size, a pixel there wherever
    /// the thing is. Ours is the thing's own pixels; a reference part's is its mask, drawn by hand (parts.json). Nothing
    /// where it is not known, and then no shape is compared.
    /// </summary>
    public PixelCanvas? Shape { get; init; }

    /// <summary>For a reference part: true if it is of the owner's own art, which may be followed closely (references.json).</summary>
    public bool MayBeFollowedClosely { get; init; }

    /// <summary>For a reference part: the matches that are shown for it and not scored (parts.json, "shown").</summary>
    public string[] ShownOnly { get; init; } = [];

    public override string ToString() => $"{Group}/{Name}";
}
