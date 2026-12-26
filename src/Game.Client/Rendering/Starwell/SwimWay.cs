// A way through moments and places, going round every one of them in a curve (decision 0125): how the two whales of a Starwell swim while they meet. At any moment it is worked out from the places alone.

namespace Game.Rendering;

public sealed class SwimWay(params (double At, double X, double Y)[] places)
{
    public (double X, double Y) At(double t)
    {
        int i = 0;
        while (i < places.Length - 2 && t >= places[i + 1].At) i++;
        (double At, double X, double Y) a = places[i], b = places[i + 1];
        double h = b.At - a.At, u = Math.Clamp((t - a.At) / h, 0, 1);
        (double X, double Y) da = Slope(i), db = Slope(i + 1);
        double k0 = 2 * u * u * u - 3 * u * u + 1, k1 = u * u * u - 2 * u * u + u, k2 = -2 * u * u * u + 3 * u * u, k3 = u * u * u - u * u;
        return (k0 * a.X + k1 * h * da.X + k2 * b.X + k3 * h * db.X, k0 * a.Y + k1 * h * da.Y + k2 * b.Y + k3 * h * db.Y);
    }

    (double X, double Y) Slope(int i)
    {
        (double At, double X, double Y) a = places[Math.Max(0, i - 1)], b = places[Math.Min(places.Length - 1, i + 1)];
        double d = b.At - a.At;
        return ((b.X - a.X) / d, (b.Y - a.Y) / d);
    }

    /// <summary>One number along moments, eased from each to the next.</summary>
    public static double Along(ReadOnlySpan<(double At, double Value)> places, double t)
    {
        if (t <= places[0].At) return places[0].Value;
        for (int i = 1; i < places.Length; i++)
        {
            if (t >= places[i].At) continue;
            double u = (t - places[i - 1].At) / (places[i].At - places[i - 1].At);
            return places[i - 1].Value + (places[i].Value - places[i - 1].Value) * u * u * (3 - 2 * u);
        }
        return places[^1].Value;
    }
}
