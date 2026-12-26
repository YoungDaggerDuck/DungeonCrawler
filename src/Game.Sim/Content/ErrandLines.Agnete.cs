// Agnete, herbs and books (ErrandLines.cs is the hub; decisions 0156 and 0158; the owner, 25 December 2026: "Longer quest lines with rewards along the way!"): a green book of flowers with eight empty pages. Every flower grows in another kind of place and has to be won in a way of its own, which she tells as
// she tells everything: once. Between them there is what a book like that takes: a cure for the one who sneezes at it, ink, a letter that fell out of it, and a horn to listen with. For each flower she gives a root of it in a pot; and what she brews of them she writes down, so that the player can too.
// What the flowers do out there is Sim/Herbal's.

namespace Game.Content;

public static partial class ErrandLines
{
    /// <summary>What the line of the green book is called in a save; and the errand with which its last page is full.</summary>
    public const string GreenBook = "agnete", LastPage = "heart-in-the-rock";

    static ErrandLine Agnete() => new(GreenBook, Folk.Agnete, "The green book",
    [
        new("shy-one", ErrandKind.Deed, "flower", 1, "The shy one")
        {
            Hail = "You have careful hands. Do you have patience too?", Opens = "What for?",
            Tells =
            [
                "I have a book with every flower in it. Eight pages are empty. In forty years nobody has brought me those.",
                "Frode says I could make them up. One cannot make up a flower, Frode. One can only make up its name.",
                "The first is the shybell, in the meadow. It shuts when somebody walks. So do not walk. Stand, and wait.",
            ],
            Agreed = "*Take the book along. Press it flat. Write nothing in the margins.",
            Asks = "How shy is it?",
            Reminds = "Very. In the meadow, stand quite still beside it. When its bells look up, take it.",
            Hands = "Page one is full",
            Thanks = ["~Look, it is holding its breath. Forty years, and now it is on page one.", "There was a bit of root on it, did you see? I have put it in a pot for you. Talk to it. Quietly.", "*And salve, my grandmother's. It smells terrible. That is how one knows it helps."],
            Leads = [new("meadow", "sky-grass", Flower.Shybell)], Picture = "green-book", Lends = [("green-book", 1)], Gives = [("pot-shybell", 1), ("salve", 2)], Coins = 8,
            Written = "One that is shy. I held my breath too.",
        },
        new("sneezing", ErrandKind.Bring, "mushroom", 6, "Six mushrooms")
        {
            Hail = "Listen. …There. Frode has sneezed for three days. He says it is my book.", Opens = "Is it your book?",
            Tells =
            [
                "It is his pillow. But mushrooms help, boiled, with moss. Six of them, from where it is damp.",
                "Take them to him yourself. If I bring them, he says that he is not ill.",
            ],
            Agreed = "And stand a little to the side of him.",
            Asks = "What does Frode need?",
            Reminds = "Six mushrooms. They grow where it is damp. Give them to Frode. Stand to the side.",
            Hands = "Mushrooms, from Agnete",
            Thanks = ["I am not ill. Who says that I am ill? Ha… ha…", "!HATCHOO!", "*…Put them there. She has written down for you how the salve is made. Hold it close. Her writing is small."],
            Taker = Folk.Frode, Coins = 10, Gives = [("salve", 1)],
            Written = "Frode is not ill. He has had six mushrooms, and is even less ill.",
        },
        new("afraid-of-lamps", ErrandKind.Deed, "flower", 1, "Afraid of lamps")
        {
            Hail = "Page one looks lonely. Are you afraid of the dark?", Opens = "Should I be?",
            Tells =
            [
                "The next one is afraid of light. The nightlamp opens only where nothing burns.",
                "It stands by the dark pond. Some fool has put torches round it, to see it better. He has never seen it.",
            ],
            Agreed = "Take every one of them away. And then your own, if you carry one.",
            Asks = "Why does it stay shut?",
            Reminds = "Because something burns. Take the torches away, by the dark pond, and have none in your hand.",
            Hands = "It opened in the dark",
            Thanks = ["Oh. …Turn down the lamp, Frode. No, all of them. Look at it.", "My grandmother read by one of these. Cheaper than oil, she said, and better company.", "*One for your window. And drops, for the eyes. The dark will be very disappointed in you."],
            Leads = [new("pond", "", Flower.Nightlamp)], Picture = "green-book", Gives = [("pot-nightlamp", 1), ("night-drops", 2)],
            Written = "Take the lamps away, and there is a lamp.",
        },
        new("ink", ErrandKind.Bring, "gel", 8, "Ink for page three")
        {
            Hail = "I cannot write page three. The ink has dried. It was older than Ida.", Opens = "What is ink made of?",
            Tells =
            [
                "Slimes. Everybody thinks that it is berries. It has never been berries.",
                "Eight lumps of gel. They do not give it away, so take something along to knock with. The small ones spit.",
            ],
            Agreed = "Keep it off your sleeves. It never comes out. Ask Frode's good shirt.",
            Asks = "What goes into ink?",
            Reminds = "Eight lumps of gel. Slimes have it. Where it is damp, or green, or warm, there is one.",
            Hands = "Eight lumps, still wet",
            Thanks = ["Good. Thick. …Do not smell it.", "Now I boil it for two days, and Frode sleeps at the bar.", "*Night drops are made of the same, with a bloom in it. I have written it down for you. In the last of the old ink."],
            Coins = 15, Gives = [("night-drops", 1)],
            Written = "Eight lumps of gel. One good shirt.",
        },
        new("coal", ErrandKind.Deed, "flower", 1, "A coal with a root")
        {
            Hail = "The ink is ready. Have you any eyebrows to spare?", Opens = "Why eyebrows?",
            Tells =
            [
                "The emberwort is a coal with a root. It sleeps down in the warrens until somebody holds fire to it.",
                "Have a torch with you, and something for the other hand. It is not the only one there that likes it warm.",
            ],
            Agreed = "Mind your fingers. And the eyebrows.",
            Asks = "How do I wake it?",
            Reminds = "In a warren. Hold a torch to it, and stay till it has opened. Somebody will want to warm themselves.",
            Hands = "It is still warm",
            Thanks = ["!The tongs, quick! No, the other tongs! …There. Only the edge is brown.", "Page three is a little burnt now. It suits it.", "*Set yours on a stone, not on wood. And here, a tonic. It goes into the legs. Do not drink it before bed."],
            Leads = [new("warren", "", Flower.Emberwort)], Picture = "green-book", Gives = [("pot-emberwort", 1), ("tonic", 3)],
            Written = "A coal that woke up. I still have both eyebrows.",
        },
        new("star-on-the-water", ErrandKind.Deed, "flower", 1, "A star on the water")
        {
            Hail = "Do you see the dust in that light? That is noon. The next one lives on it.", Opens = "On noon?",
            Tells =
            [
                "The skypad floats on water under the open sky. It never comes ashore. I shouted at it once.",
                "Birger has a rod. Ask him nicely. No, just ask him. He has been waiting for it all year.",
            ],
            Agreed = "Throw right on it, and pull slowly. It is a flower, not a pike.",
            Asks = "How do I get it ashore?",
            Reminds = "It is on the water of a skywell. Throw a line onto it. If you have no rod, ask Birger.",
            Hands = "It came ashore",
            Thanks = ["This one smells of noon. Frode, smell. …He is asleep.", "*Mine goes on page four. Yours goes in a bowl. By evening it will follow the lamp about the room."],
            Leads = [new("skywell", "", Flower.Skypad)], Picture = "green-book", Gives = [("pot-skypad", 1)], Coins = 16,
            Written = "A star, and I fished it.",
        },
        new("late-letter", ErrandKind.Deed, "letter", 1, "Sixty years late")
        {
            Hail = "I have a letter here that is sixty years late. How fast do you walk?", Opens = "Who is it for?",
            Tells =
            [
                "My grandmother drank tea with a young man once, under a cherry tree. He showed her how one brews the green kind.",
                "She wrote to thank him, and laid it in a book until the post came. THIS book. Page five. It fell out this morning.",
                "He must be very old. If he is. The tree was pink, she said, and so was everything else.",
            ],
            Agreed = "*Let him read it himself. And do not read it on the way. I did. It is lovely.",
            Asks = "Where does he live?",
            Reminds = "In a grove that is pink all over, in a house where the kettle sings. Give him the letter, and see what he does.",
            Hands = "He has read it",
            Thanks = ["And? What did he say? …Nothing? What did he do?", "He made you TEA? Without a word? …In the cup with the crack? That was hers.", "*…I need a moment. Here. This is tonic, and how it is made. She wrote it on the back of his."],
            Leads = [new("blushgrove")], Picture = "old-letter", Lends = [("old-letter", 1)], TakesBack = true, Gives = [("tonic", 2)], Coins = 20,
            Written = "He read it twice. Then he put the kettle on.",
        },
        new("queen", ErrandKind.Deed, "flower", 1, "The queen's petal")
        {
            Hail = "How do you feel about queens?", Opens = "It depends",
            Tells =
            [
                "The queen of the slimes sits in a glade and wears a petal older than this house. She will not give it to you.",
                "You may have to be impolite. I will not write that down.",
            ],
            Agreed = "Come back in one piece. The book, I mean. You too.",
            Asks = "How is one impolite?",
            Reminds = "With a sword. She sits in a glade. She leaps where you stand, so do not stand there.",
            Hands = "She did not give it",
            Thanks = ["…That petal is older than my chair. And my chair is older than Frode.", "You have slime in your hair. Leave it. It is good for the hair.", "*A cutting for you, it will take. And salve, all I have. You look as if you could use it."],
            Leads = [new("glade", "sky-grass", Flower.QueensPetal)], Picture = "green-book", Gives = [("pot-queens-petal", 1), ("salve", 5)], Coins = 30,
            Written = "A petal that was a crown. I was impolite.",
        },
        new("runaway-garden", ErrandKind.Deed, "flower", 1, "A garden that runs")
        {
            Hail = "Page six. Have you ever run after a garden?", Opens = "Do gardens run?",
            Tells =
            [
                "One does. On the hidden beach there is a crab that carries sea thrift on its back, and is very proud of it.",
                "It sees left, and it sees right, and off it goes. Crabs never learned the rest.",
            ],
            Agreed = "Say please. It does not help, but one says it.",
            Asks = "How do I catch it?",
            Reminds = "On the hidden beach. From its left or right it sees you, and runs. Go up to it from the front.",
            Hands = "It said nothing",
            Thanks = ["Did you ask? One should ask. …Never mind. It has a new garden by now, they are quick.", "*This pot has no legs. I have looked."],
            Leads = [new("beach", "", Flower.CrabThrift)], Picture = "green-book", Gives = [("pot-crab-thrift", 1), ("tonic", 1)], Coins = 24,
            Written = "A garden that ran away, sideways.",
        },
        new("four-that-sing", ErrandKind.Deed, "flower", 1, "Four that sing")
        {
            Hail = "Hum something. Anything. …Yes. That will do.", Opens = "Do for what?",
            Tells =
            [
                "Four lilies stand in the old forest and sing. They have sung to nobody for a very long time.",
                "Touch one. They sing you something short. Sing it back to them, one after the other. They are strict.",
            ],
            Agreed = "*If you get it wrong, they sulk a little. Then they try again. As one does.",
            Asks = "What do I sing?",
            Reminds = "What they sing. Touch one in the old forest, listen, and touch them in the same order. Three songs.",
            Hands = "They sang with me",
            Thanks = ["Sh. …Hear that? It hums. Shut the book gently, or it hums all night.", "~Frode is humming along. He does not know that he is.", "*Yours sings when it is touched. Do not let Ebbe near it, he will want it in the band."],
            Leads = [new("forest", "", Flower.EchoLily)], Picture = "green-book", Gives = [("pot-echo-lily", 1), ("night-drops", 3)], Coins = 24,
            Written = "Four that sing. I was the fifth.",
        },
        new("ear-horn", ErrandKind.Bring, "ear-horn", 1, "A horn to hear with")
        {
            Hail = "One page left. I have not slept. How is your hearing?", Opens = "What did you say?",
            Tells =
            [
                "Very funny. The last one has no place at all. It grows inside the rock, and it beats.",
                "My grandmother had a horn for the ear. She put it down in the house of the keepers, and then something growled.",
                "She never went back for it. She was fast, for a woman with a basket.",
            ],
            Agreed = "It is of brass. It will be green by now. So would you be.",
            Asks = "Where did she leave it?",
            Reminds = "In the house of the keepers, on the floor somewhere, where she was when she began to run.",
            Hands = "Her horn",
            Thanks = ["There is a spider in it. …There WAS a spider in it. Excuse me, little one.", "*Now I clean it, and you rest your ears. Here. My grandmother paid what she owed, and I owe you for two of us."],
            Leads = [new("keepers", Thing: "ear-horn")], Coins = 30, Gives = [("salve", 3)],
            Written = "Her horn. And whatever growled is gone too.",
        },
        new(LastPage, ErrandKind.Deed, "flower", 1, "A heart in the rock")
        {
            Hail = "Sit. No, do not sit. It is time. …It is time, is it not?", Opens = "For the last page",
            Tells =
            [
                "The rockheart. It has never seen a day. One hears it long before one sees it.",
                "I have marked where my grandmother put her ear to the wall. She had no pick. You have.",
                "Take the horn. Go where it is loudest, and dig. And then be gentle. It is a heart.",
            ],
            Agreed = "*Go quietly. For this one needs ears.",
            Asks = "What do I listen for?",
            Reminds = "A beat in the rock, where I marked it. The horn shows from where. When it is loudest, dig.",
            Hands = "The book is full",
            Thanks = ["…", "!Frode. FRODE. Wake up! It is full! The whole book is full!", "Eleven years of dice, so as not to think of eight empty pages. …Hold still now. I made this of what was left over.", "*It keeps whoever wears it well. My grandmother had one. She got to a hundred and four, and then it was a cow."],
            Leads = [new(Lead.Rock, "", Flower.Rockheart)], Picture = "ear-horn", Lends = [("ear-horn", 1)], TakesBack = true, Gives = [("flower-wreath", 1), ("pot-rockheart", 1)], Coins = 50,
            Written = "One that beats. The green book is full.",
        },
    ]);
}
