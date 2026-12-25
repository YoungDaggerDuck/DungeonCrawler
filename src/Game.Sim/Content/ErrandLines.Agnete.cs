// Agnete, herbs and books (ErrandLines.cs is the hub; decisions 0156 and 0158): a green book of flowers with eight empty pages, two of them at a time. Every flower grows in another kind of place and has to be won in a way of its own, which she tells as she tells everything:
// once. After each two she brews something of what they left on her fingers. What the flowers do out there is Sim/Herbal's.

namespace Game.Content;

public static partial class ErrandLines
{
    /// <summary>What the line of the green book is called in a save.</summary>
    public const string GreenBook = "agnete";

    static ErrandLine Agnete() => new(GreenBook, Folk.Agnete, "The green book",
    [
        new("shy-and-dark", ErrandKind.Deed, "flower", 2, "Two that hide")
        {
            Hail = "You have careful hands. Do you have patience too?", Opens = "What for?",
            Tells =
            [
                "I have a book with every flower in it. Eight pages are empty. In forty years nobody has brought me those.",
                "The shybell stands in the meadow. It shuts when somebody walks. So do not walk. Stand, and wait.",
                "And the nightlamp, by the dark pond. It opens where nothing burns. Some fool has put torches round it, to see it better.",
            ],
            Agreed = "*Take the book along. Press them flat. Write nothing in the margins.",
            Asks = "Which two were they?",
            Reminds = "The shybell in the meadow: stand quite still beside it. The nightlamp by the dark pond: take away all that burns.",
            Hands = "Two pages are full",
            Thanks = ["~Look, it is holding its breath. Forty years, and now it is on page one.", "Take this. Salve, my grandmother's. It smells terrible. That is how one knows it helps."],
            Leads = [new("meadow", "sky-grass", Flower.Shybell), new("pond", "", Flower.Nightlamp)], Picture = "green-book", Lends = [("green-book", 1)], Gives = [("salve", 3)], Coins = 10,
            Written = "One that is shy, and one that is afraid of lamps.",
        },
        new("fire-and-water", ErrandKind.Deed, "flower", 2, "A coal and a star")
        {
            Hail = "Page two smells of pond. It is perfect. Are you free?",
            Tells =
            [
                "The emberwort is a coal with a root. It sleeps down in the warrens until somebody holds fire to it.",
                "Have a torch with you, and something for the other hand. It is not the only one there that likes it warm.",
                "And the skypad floats on the water under the open sky. It never comes ashore. Birger has a rod. Ask him nicely.",
            ],
            Agreed = "Mind your fingers. And your eyebrows.",
            Asks = "Where do they grow?",
            Reminds = "The emberwort in a warren: a torch in your hand, and wait till it has opened. The skypad on a skywell's water: throw a line on it.",
            Hands = "One is still warm",
            Thanks = ["!The tongs, quick! No, the other tongs! …There. Only the edge is brown.", "And this one smells of noon. Frode, smell. He is asleep.", "*I made you a tonic. It goes into the legs. Do not drink it before bed."],
            Leads = [new("warren", "", Flower.Emberwort), new("skywell", "", Flower.Skypad)], Picture = "green-book", Gives = [("tonic", 3)], Coins = 16,
            Written = "A coal that woke up, and a star that was fished.",
        },
        new("queen-and-crab", ErrandKind.Deed, "flower", 2, "Two that are worn")
        {
            Hail = "How do you feel about queens?", Opens = "It depends",
            Tells =
            [
                "The queen of the slimes sits in a glade and wears a petal older than this house. She will not give it to you.",
                "You may have to be impolite. I will not write that down.",
                "And on the hidden beach a crab carries a garden on its back. It sees left and it sees right. Crabs never learned the rest.",
            ],
            Agreed = "Come back in one piece. The book, I mean. You too.",
            Asks = "Who wears them?",
            Reminds = "The queen of the slimes, in a glade: she leaps where you stand, so do not stand there. The crab on the beach: come at it from the front.",
            Hands = "A petal and a garden",
            Thanks = ["…That petal is older than my chair. And my chair is older than Frode.", "~Did you ask the crab? One should ask. It has a new garden by now, they are quick.", "*Drops, for the eyes. The dark will be very disappointed in you."],
            Leads = [new("glade", "sky-grass", Flower.QueensPetal), new("beach", "", Flower.CrabThrift)], Picture = "green-book", Gives = [("night-drops", 3)], Coins = 24,
            Written = "A petal that was a crown, and a garden that ran away.",
        },
        new("song-and-heart", ErrandKind.Deed, "flower", 2, "Two that are heard")
        {
            Hail = "Two pages. I have not slept. Sit.",
            Tells =
            [
                "Four lilies stand in the old forest and sing. They have sung to nobody for a very long time. Sing it back to them.",
                "The last one has no place at all. It grows inside the rock, and beats. One hears it long before one sees it.",
                "I have marked where my grandmother put her ear to the wall. She had no pick. You have.",
            ],
            Agreed = "*Go quietly. For these two one needs ears.",
            Asks = "What do I listen for?",
            Reminds = "The lilies in the old forest: touch one, listen, sing it back. The heart in the rock: go where it is loudest, and dig.",
            Hands = "The book is full",
            Thanks = ["…", "!Frode. FRODE. It is full! The whole book is full!", "Eleven years of dice, so as not to think of eight empty pages. Hold still now. I made this of what was left over.", "*It keeps whoever wears it well. My grandmother had one. She got to a hundred and four, and then it was a cow."],
            Leads = [new("forest", "", Flower.EchoLily), new(Lead.Rock, "", Flower.Rockheart)], Picture = "green-book", Gives = [("flower-wreath", 1)], Coins = 36,
            Written = "Four that sang, and one that beat. The green book is full.",
        },
    ]);
}
