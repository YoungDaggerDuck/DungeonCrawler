// The art library's pictures for what stands in the light of a cave (decision 0190): the shades things throw (ThrownShade.cs) and their lit sides (LitSides.cs). Each is made when first asked for, and kept as long as what it is of.

using System.Runtime.CompilerServices;
using Engine.Graphics;

namespace Game.Art;

public sealed partial class ArtLibrary
{
    readonly Dictionary<(int Half, int High, int Way, int Length), (PixelCanvas Picture, int OriginX, int OriginY)> thrown = [];
    readonly ConditionalWeakTable<PixelCanvas, PixelCanvas?[]> sides = [];
    readonly ConditionalWeakTable<PixelCanvas, Body> bodies = [];

    sealed record Body(int Half, int High);

    /// <summary>The shade a body so broad and high throws one way (ThrownShade.WayFrom), and which of its pixels lies on the thing's place.</summary>
    public (PixelCanvas Picture, int OriginX, int OriginY) Thrown(int half, int high, int way, int length)
    {
        if (length == 0) (high, way) = (0, 0);
        if (thrown.TryGetValue((half, high, way, length), out var made)) return made;
        Painted++;
        return thrown[(half, high, way, length)] = ThrownShade.Make(half, high, way, length);
    }

    /// <summary>How broad and high what a picture shows is, as the shade it throws takes it.</summary>
    public (int Half, int High) BodyOf(PixelCanvas picture)
    {
        if (!bodies.TryGetValue(picture, out Body? body))
        {
            (int half, int high) = ThrownShade.BodyOf(picture);
            bodies.Add(picture, body = new Body(half, high));
        }
        return (body.Half, body.High);
    }

    /// <summary>What light from the east, or from the west, falls on of a picture.</summary>
    public PixelCanvas LitSide(PixelCanvas picture, bool east)
    {
        if (!sides.TryGetValue(picture, out PixelCanvas?[]? both)) sides.Add(picture, both = new PixelCanvas?[2]);
        int k = east ? 0 : 1;
        if (both[k] is { } made) return made;
        Painted++;
        return both[k] = LitSides.Of(picture, east);
    }
}
