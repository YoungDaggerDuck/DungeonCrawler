// The player on their way otherwise than by their own feet (Player.Hook.cs; decision 0211): how, for how long they have been and how long it takes, in seconds; from where to where, and where the hook's point is or would be, all in art pixels.

namespace Game.Sim;

public readonly record struct Going(GoingKind Kind, double Since, double Lasts, double FromX, double FromY, double ToX, double ToY, double AtX, double AtY)
{
    /// <summary>How far along it is, from 0 to 1.</summary>
    public double Part => Lasts > 0 ? Math.Clamp(Since / Lasts, 0, 1) : 1;
}
