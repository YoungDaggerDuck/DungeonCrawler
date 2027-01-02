// What goblins say in their camp (decision 0258), as CampTalk has it for the raven thieves: to each other by their fire, two lines at a time; as one of them has seen somebody; as one comes out of its hut. Which is said, and when, is the client's (Scene.Rooks.cs): nothing of the rules turns on it.

namespace Game.Content;

public static class GoblinTalk
{
    /// <summary>One says the first, another answers.</summary>
    public static readonly (string One, string Other)[] ByTheFire =
    [
        ("What is for supper?", "Guess." ), ("I counted the loot.", "How much?"), ("Two. And two more.", "That is a lot of twos."), ("Who took my hat?", "Whose hat was it?"), ("The witch says rain.", "We are in a cave."),
        ("I bit somebody today.", "Did they mind?"), ("Is this shiny?", "Everything is shiny if you lick it."), ("The brute sat on my bed.", "Which half is yours now?"), ("I am the cleverest here.", "Say it backwards."),
        ("Chief snores.", "Chief hears."), ("I found a boot.", "One more and you can walk."), ("Do we know how a door works?", "You push it. Or you eat it."), ("Tell the one with the spoon.", "It was a soup spoon!"), ("I had a plan.", "Did it get away?"),
    ];

    /// <summary>What each of them says as it sees somebody: one with a blade, an archer, the brute, the witch, the runt, the chief, one with coal.</summary>
    public static readonly string[][] Seen =
    [
        ["Mine! I saw it first!", "Shiny! It has shiny!", "Big one! Get its knees!"], ["There! There! There!", "I see your nose!"], ["Hrrm. Soup.", "Me. First."], ["Oh, it walks.", "Hold it still for me."], ["Eek!", "Tall! It is tall!"],
        ["WHO IS IN MY CAMP?", "Bring me its boots!"], ["Hot! Hot! Catch!", "Something for your hands!"],
    ];

    /// <summary>The one in the tower; and whoever is woken.</summary>
    public static readonly string[] FromTheTower = ["UP! UP! SOMEBODY!", "Down there! Look! LOOK!", "Visitors!"], Woken = ["Huh? Where?", "Is it morning?", "Get off my foot!"];

    /// <summary>Which of the lines of Seen is a creature's.</summary>
    public static int LinesOf(ushort kind) => kind switch { Creatures.GoblinArcher => 1, Creatures.GoblinBrute => 2, Creatures.GoblinWitch => 3, Creatures.GoblinRunt => 4, Creatures.GoblinChief => 5, Creatures.SootGoblin => 6, _ => 0 };

    /// <summary>How high its voice is, of what everybody's is.</summary>
    public static double VoiceOf(ushort kind) => kind switch { Creatures.GoblinBrute => 0.6, Creatures.GoblinChief => 0.76, Creatures.GoblinWitch => 1.1, Creatures.GoblinRunt => 1.5, Creatures.GoblinArcher => 1.24, _ => 1.32 };
}
