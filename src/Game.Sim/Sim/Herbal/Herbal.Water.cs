// The skypad (Herbal.cs is the hub; decision 0158): it drifts about in the middle of a skywell's water, where no hand reaches it. A line that comes down on it has hold of it, and brings it in like any other thing (Angling).

using Engine;
using Game.Content;

namespace Game.Sim;

public sealed partial class Herbal
{
    /// <summary>How near to its middle a float has to come down to have hold of it, in art pixels; and how much water it wants round it.</summary>
    public const double Hold = 15, Berth = 13;

    void Drifts(FlowerState f, double dt)
    {
        // On the line it is where the line has it.
        if (s.Angling.State is { Act: AngleAct.Fights or AngleAct.Lands } line && line.Thing == Pad)
        {
            (f.X, f.Y, f.HomeX, f.HomeY) = (line.X, line.Y, line.X, line.Y);
            return;
        }
        double t = s.Clock, toX = f.HomeX + 26 * StableMath.Sin(t * 0.11) + 9 * StableMath.Sin(t * 0.29 + 1), toY = f.HomeY + 13 * StableMath.Sin(t * 0.17 + 2) + 5 * StableMath.Sin(t * 0.37);
        double dx = toX - f.X, dy = toY - f.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 0.5) return;
        double step = Math.Min(far, 4.5 * dt), nx = f.X + dx / far * step, ny = f.Y + dy / far * step;
        if (Afloat(nx, ny)) (f.X, f.Y) = (nx, ny);
        else if (Afloat(nx, f.Y)) f.X = nx;
        else if (Afloat(f.X, ny)) f.Y = ny;
        else (f.HomeX, f.HomeY) = (f.HomeX + (f.X - f.HomeX) * dt, f.HomeY + (f.Y - f.HomeY) * dt);
    }

    static ushort Pad => Items.Named("skypad")!.Id;

    // Whether there is water all round a place, as much as the leaf is broad.
    bool Afloat(double x, double y) =>
        s.Angling.WaterAt(x - Berth, y) != FishWater.None && s.Angling.WaterAt(x + Berth, y) != FishWater.None && s.Angling.WaterAt(x, y - Berth) != FishWater.None && s.Angling.WaterAt(x, y + Berth * 0.6) != FishWater.None;

    /// <summary>What a float that has come down at a place has hold of there: the skypad, or nothing.</summary>
    internal ushort Hooked(double x, double y)
    {
        if (Find(Flower.Skypad) is not { Stands: true } f || (f.X - x) * (f.X - x) + (f.Y - y) * (f.Y - y) > Hold * Hold) return Items.None;
        Tell(FlowerMoment.Hooked, f, f.X, f.Y);
        return Pad;
    }

    /// <summary>The line has brought it in. It says whether it was there to be brought in.</summary>
    internal bool Fished(ushort thing)
    {
        if (Find(Flower.Skypad) is not { } f || thing != Pad) return false;
        Pick(f, s.Player.Body.X, s.Player.Body.Y - 8);
        return true;
    }
}
