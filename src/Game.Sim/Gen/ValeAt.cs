// What the valleys say of a tile (Vales.cs): how deep in one it lies, in tiles (over 0 under its sky, the more the nearer its middle line; a little under 0 in its rim; far under where none is near), and how far from the
// nearest middle line of any.

namespace Game.Gen;

public readonly record struct ValeAt(double Deep, double Mid)
{
    /// <summary>Of a tile no valley is near.</summary>
    public static readonly ValeAt None = new(-1e9, 1e9);
}
