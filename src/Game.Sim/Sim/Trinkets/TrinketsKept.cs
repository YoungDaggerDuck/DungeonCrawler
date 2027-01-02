// What a save holds of the player's trinkets (Trinkets.cs; decision 0211): how many hits have been counted since one last echoed; the day the feather last held them up on, −1 for never; for how long the
// bell has rung, −1 while it does not, and where they stood as it began; and the firefly, while it is out.

namespace Game.Sim;

public sealed record TrinketsKept(int Counted, int HeldUpOn, double RingsFor, (double X, double Y) RungAt, Firefly? Fly, TrinketWaits Waits = default, TrinketAids Aids = default)
{
    public static readonly TrinketsKept None = new(0, -1, -1, (0, 0), null);
}
