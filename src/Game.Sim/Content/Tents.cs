// The tents of the world (milestone 29, decision 0216; the owner, 29 December 2026: "Tent 1, 2, 3 can all work so we have variety (also both and more colors)"): three ways to pitch one, over a ridge, round over a bundle of poles, and as a lean-to, each in one of seven cloths. Which a tent is, is one number, the order
// they are drawn in (tools/mockups/tents.py, CLOTHS): a thieves' tent keeps it in its tiles' state (CampPlan.cs), a traveller's has it from its place (ObjectArt.Places.cs).

namespace Game.Content;

public static class Tents
{
    /// <summary>How many ways there are to pitch one.</summary>
    public const int Shapes = 3;

    /// <summary>The cloths: the thieves' four first, patched, with a raven's foot for a sign; then the travellers', of which the last two are striped.</summary>
    public static readonly string[] Cloths = ["night", "blood", "hide", "moss", "plum", "sea", "rust"];

    public const int OfThieves = 4, OfTravellers = 3;

    /// <summary>Which tent it is: a cloth, pitched one way.</summary>
    public static int Of(int cloth, int shape) => cloth * Shapes + shape;
}
