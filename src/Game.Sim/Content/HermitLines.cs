// What the hermit says (decision 0215): to somebody he has never seen; one secret a day, which is a place they have not found (Game.Sim's Hermit marks it on their map); and what he says besides, which is mostly about his kettle.

namespace Game.Content;

public static class HermitLines
{
    public const string First = "Oh. A person. Mind the mushrooms, they are family.", Another = "Your map, please. There. I tell one a day, or it gets loud here.", NoMore = "You know as much as I do now. It is a great relief.",
        NotThat = "Not that. It has to melt, boil or drown.", Full = "Three is enough. Drink it, somebody has to.", Woken = "Hm? No. Night is for sleeping.", Dug = "That was my wall.";

    /// <summary>What he says as something goes in: the first, and the second.</summary>
    public static readonly string[] Goes = ["One. Two more, any two.", "Two. Now a third."];

    static readonly Dictionary<string, string> secrets = new()
    {
        ["geode"] = "A room of crystal, shut on every side. Nobody has been in. Dig.", ["hot-spring"] = "Warm water, under the ash. Put something in it first. It is only a large kettle.", ["glowcap-hollow"] = "Where the big caps grow. Run onto a red one. And look what lies on top of the biggest.",
        ["poppy-field"] = "Flowers that spit fire. Walk as if you owed them money.", ["bees"] = "Bees. Take a little honey. They can count.", ["mother-lode"] = "All the iron comes from there. It breathes, you know.",
        ["blind-lake"] = "Black water, in the slate. Touch it. And bring your rod: something lies in it.", ["chest-isle"] = "A chest on an island. I cannot swim, so I never asked.", ["chest-isle-ash"] = "Stones in hot water, under the ash. They bear you if you keep going. I did not keep going.", ["old-mine"] = "Rails. They left in a hurry, and left the good things.",
        ["raven-camp"] = "People with beaks. They have things in your size.", ["watchers"] = "A hall with a chest. Do not turn your back in there.",
        ["five-fires"] = "Five fires, all of them out. Somebody should. Not me.", ["old-shell"] = "A hill that snores. It likes mushrooms. Everybody does.", ["drowned-room"] = "A room full of water, and a plug. I never dared.",
        ["yesterday"] = "A house that is not there. Look again with the lantern.", ["gulp"] = "Something ate a chest. It has slept ever since.",
        ["great-bell"] = "A bell as tall as two of you. Ring it once. The rock answers. So does everything else.", ["temple"] = "A stone with a face, moss all over. Take a torch.", ["keepers"] = "A house where nobody is home. The rooms still listen.", ["starwell"] = "A hole full of stars. Sit down. Wait.",
        ["beach"] = "A sea under the ground. There are bones in the sand.", ["forest"] = "A path along a brook. I go there for the ferns.", ["blushgrove"] = "Where the petals fall. The old man there pours tea.",
        ["amberhollow"] = "The tavern! Too loud. The cheese is good.",
    };

    /// <summary>What he says of a kind of place; nothing for one he does not speak of.</summary>
    public static string? Of(string structure) => secrets.GetValueOrDefault(CampPlan.Of(structure) >= 0 ? "raven-camp" : structure);

    public static readonly string[] Besides =
    [
        "Three things in the kettle. Any three. I never write it down.", "What glows lets you see. What is stone lets you dig.", "This is not a hat.", "Three of a kind lasts twice as long. Three different, who knows.",
        "I talk to the mushrooms. They are good listeners. Bad at answers.", "Something sweet, and you mend. Something hot, and you hit.", "I came here for some quiet. Then you.", "Fish make you fast. Try not to think about why.",
        "Bark makes you tough. Look at trees. Nobody pushes a tree.", "Coins go in as well. It is the only thing they are good for.",
        "Bees do not mind you taking, if there is a fire near. They get sleepy.", "I brought the bees a flower once. They walked me home.",
    ];
}
