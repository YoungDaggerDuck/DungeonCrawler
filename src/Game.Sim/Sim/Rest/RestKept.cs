// What a save holds of the player's own beds (Rest.cs; decision 0209): the one they lie in and for how long, how much of the world's days was slept away, and the one they wake in after falling, with where they stood beside it.

namespace Game.Sim;

public sealed record RestKept((int X, int Y) Bed, double SleepsFor, double Slept, (int X, int Y, double StandX, double StandY)? Wakes)
{
    public static readonly RestKept None = new((0, 0), -1, 0, null);
}
