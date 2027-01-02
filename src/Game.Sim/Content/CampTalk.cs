// What the raven thieves say (decision 0216): to each other by their fire, two lines at a time; as one of them has seen somebody; as one has had its hand in a pocket; and to whoever wears one of their masks. Which is said, and when, is the client's (Scene.Rooks.cs): nothing of the rules turns on it.

namespace Game.Content;

public static class CampTalk
{
    /// <summary>One says the first, another answers.</summary>
    public static readonly (string One, string Other)[] ByTheFire =
    [
        ("My share was three spoons.", "They were nice spoons."), ("Who is cooking?", "Not you. Never again."), ("I took a chair today.", "We have all seen the chair."), ("The captain says we move on.", "The captain says that every week."),
        ("Do the masks have to be so long?", "It is a beak. Beaks are long."), ("I heard something.", "You have a beak over your ears."), ("Somebody ate the cheese.", "There was cheese?"), ("I dreamt I was a real raven.", "Could you fly?"),
        ("Is it my watch?", "It has been your watch since Tuesday."), ("We should steal a kettle.", "That is the first good idea you have had."), ("What is it for, all of it?", "It is for having."), ("They have a better fire at the tavern.", "They also have a door."),
    ];

    /// <summary>What is said of somebody in the cage.</summary>
    public static readonly (string One, string Other)[] OfThePostman = [("What do we do with the postman?", "Read his letters."), ("He says he is late.", "He is right.")], OfTheBeast = [("Is the cage shut?", "Which cage?"), ("It looks at me.", "It looks at everybody.")];

    /// <summary>What a thief, a bowman, a brute and their captain say as they notice somebody.</summary>
    public static readonly string[][] Seen =
    [
        ["Hey! Pockets!", "Somebody is here!", "Company!"], ["There! By the wall!", "I see one!", "Stand still, please!"], ["Hrm.", "You. Out."], ["Well, well. A customer.", "You carry too much. Let us help.", "Gentlemen. To work."],
    ];

    public static readonly string[] Snatched = ["Mine now!", "Thank you!", "Finders keepers!"], Masked = ["New? Sit down somewhere.", "Nice beak.", "You are late."], Woken = ["Hm? What?", "Up! Up!", "Who? Where?"];
}
