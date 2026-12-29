// What one may have laid into the lid of a chest at home (decision 0207; the owner, 29 December 2026: "Once they are open, in the UI you can choose a logo to put on it if any"): a small picture, chosen in the chest's own window, so that one finds one's way among many. Here is only what they are called, in the order they are
// offered in: the things one keeps, then marks of one's own. A chest's tile keeps the number of its logo, counted from 1, and 0 for none: so one is only ever added at the end, and there is room for thirty-one. The client's Art/HomeDrawings.g.cs has their pictures, in the same order.

namespace Game.Content;

public static class Logos
{
    public static readonly (string Name, string Title)[] All =
    [
        ("log", "Wood"), ("rock", "Stone"), ("bar", "Metal"), ("gem", "Gems"), ("leaf", "Plants"), ("mushroom", "Food"), ("fish", "Fish"), ("mug", "Drinks"), ("sword", "Weapons"), ("pick", "Tools"),
        ("bow", "Bows"), ("helmet", "Helmets"), ("shield", "Armour"), ("ring", "Rings"), ("flame", "Light"), ("flask", "Potions"), ("coin", "Coins"), ("book", "Books"), ("key", "Keys"),
        ("heart", "Heart"), ("star", "Star"), ("moon", "Moon"), ("sun", "Sun"), ("flower", "Flower"), ("shell", "Shell"), ("skull", "Skull"), ("paw", "Paw"), ("house", "House"), ("query", "Odds and ends"),
    ];

    /// <summary>What one is called, by its number: "No logo" for 0.</summary>
    public static string TitleOf(int logo) => logo > 0 && logo <= All.Length ? All[logo - 1].Title : "No logo";
}
