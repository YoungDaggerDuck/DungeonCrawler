// Where an errand leads to (Errand.Leads; decisions 0156 and 0158): the nearest place of a kind to the tavern, which has a needle at the corner of the screen and a pin on the map.

namespace Game.Content;

/// <param name="Where">The kind of place, by the name of its structure; Lead.Rock for a stretch of solid rock not far from the tavern.</param>
/// <param name="With">A tile that a place of that kind must have to be worth going to, by its name: not every meadow has a pool. Empty for none.</param>
/// <param name="Flower">The flower of the green book that grows there while the errand is under way; None if it is no flower that is looked for.</param>
/// <param name="Thing">What lies there for the player to find, by the item's name (Errands.Lies.cs); empty for nothing. And how it lies.</param>
public sealed record Lead(string Where, string With = "", Flower Flower = Flower.None, string Thing = "", LeadLies Lies = LeadLies.Open)
{
    /// <summary>No structure, but rock and nothing else.</summary>
    public const string Rock = "rock";
}
