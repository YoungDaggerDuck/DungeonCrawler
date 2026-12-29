// How a thing that grows gives way (decision 0192): its foot stays where it is, and what is above it goes aside, by whole art pixels, a row at a time. Which kinds do, and how much, is a line for each in ObjectArt.Pliant.cs; how far one is bent just now is the wind's (Rendering/Breeze.cs) and whoever walks
// through it (Life/Rustling.cs).

using Engine.Graphics;

namespace Game.Art;

/// <summary>How a plant bends. `Wind`: how many art pixels its top goes aside in a fresh wind. `Give`: how much of a push it takes, 1 for tall grass. `Shares`: for each row of its picture how much of what its top does.</summary>
public sealed record Pliant(float Wind, float Give, float[] Shares)
{
    /// <summary>
    /// Made for a picture whose foot is at a row: it is still for `rooted` of its height from there, and goes with its top from `whole` of it on: what is between bends. A flower's head goes all as one; grass bends all the way up.
    /// </summary>
    public static Pliant Of(PixelCanvas colour, int foot, float wind, float give, float rooted, float whole)
    {
        int first = 0;
        ReadOnlySpan<uint> pixels = colour.Pixels;
        while (first < pixels.Length && pixels[first] >> 24 <= 127) first++;
        int top = Math.Min(first / colour.Width, Math.Max(0, foot - 1));
        var shares = new float[colour.Height];
        for (int row = 0; row < shares.Length; row++)
        {
            float high = (foot - row - 0.5f) / Math.Max(1, foot - top), t = Math.Clamp((high - rooted) / Math.Max(0.01f, whole - rooted), 0, 1);
            shares[row] = MathF.Pow(t, 1.35f);
        }
        return new Pliant(wind, give, shares);
    }

    /// <summary>How many art pixels a row goes aside while the top is bent so far.</summary>
    public int Aside(int row, float bend) => (int)MathF.Round(bend * Shares[Math.Clamp(row, 0, Shares.Length - 1)], MidpointRounding.AwayFromZero);
}
