// The game of dice that is played at the Sleepy Mole (decision 0150): Hungry Mole. A die has the numbers from two to five, and a mole on each of its two other sides. One throws it as often as one dares, and it all adds up; what one keeps is one's own; but if a mole comes it has eaten all that
// was not kept, and it is the other's turn. Twenty wins. (With one mole it would be best never to keep anything; with two it is best to stop at nine or ten, and it matters.) Here are its numbers, how much each of them dares, and what they say to it. The stakes are proposed, the owner's to judge.

namespace Game.Content;

public static class TavernDice
{
    /// <summary>How much wins; the side of the die a mole is on, where another has its one; and the highest number there is.</summary>
    public const int Wins = 20, Mole = 1, Most = 5;

    /// <summary>How many coins one may play for, the first of them none; and how often a day somebody can lose coins before their purse is empty.</summary>
    public static readonly IReadOnlyList<int> Stakes = [0, 2, 5, 10];
    public const int Purse = 3;

    /// <summary>How often one must beat Gudrun, for coins, before she gives her die away.</summary>
    public const int HerDie = 3;

    /// <summary>What somebody keeps as soon as they have thrown so much; the best there is to do is nine or ten.</summary>
    public static int Dares(Folk who) => who switch
    {
        Folk.Gudrun or Folk.Asta => 10,
        Folk.Ulf => 3,
        Folk.Torben => 4,
        Folk.Agnete or Folk.Jonas => 5,
        Folk.Frode => 7,
        Folk.Odd or Folk.Ebbe => 12,
        Folk.Magnus or Folk.Rosa or Folk.Dagny => 14,
        Folk.Villads or Folk.Tilde => 18,
        _ => 8,
    };

    /// <summary>What is said once, before the first game with somebody; to whoever has not sat down; and with an empty purse.</summary>
    public const string Rules = "Four numbers and two moles. Throw as long as you dare. They eat what you have not kept. Twenty wins.",
        Stand = "Then sit down. The mole does not play with people who stand.", NoMore = "My purse has gone very quiet. For nothing, as long as you like.", Which = "What shall we play for?", Another = "*Any time. They are always hungry.", HersGiven = "*Three times, dear. Nobody does that. Take him along. He eats too much anyway.";

    /// <summary>What anybody says as something of a game happens; and those who have words of their own for it.</summary>
    public static IReadOnlyList<string> Says(Folk who, DiceMoment moment) => own.TryGetValue((who, moment), out string[]? words) ? words : all[(int)moment];

    static readonly string[][] all =
    [
        ["*On the table with it. You begin.", "You first. He likes guests.", "*Good. Blow on it, that helps."],
        ["~The mole! He likes you.", "~All of it. He was hungry.", "~There he is!", "Oh dear. Every bit."],
        ["!No! You glutton!", "Hm. I was just about to stop.", "!He never comes to me! Nearly never.", "Eat, then. See if I care."],
        ["That will do.", "I will keep that.", "Enough. I know him.", "One should know when to stop."],
        ["Careful, are you?", "Wise. Dull, but wise.", "Give it here.", "My turn."],
        ["*Twenty! Well played.", "Twenty. Beginner's luck. It must be.", "*Take it, before I count again."],
        ["~Twenty! And that is that.", "*Twenty. You throw nicely, though.", "~Mine! Once more?"],
    ];

    static readonly IReadOnlyDictionary<(Folk, DiceMoment), string[]> own = new Dictionary<(Folk, DiceMoment), string[]>
    {
        [(Folk.Gudrun, DiceMoment.Begins)] = ["*I have been waiting for somebody like you, dear.", "Mind the edge, dear. He falls off and sulks."],
        [(Folk.Gudrun, DiceMoment.EatsYours)] = ["~Oh, you poor dear. All of it?", "~He does that. I have asked him not to."],
        [(Folk.Gudrun, DiceMoment.EatsTheirs)] = ["!That was the table. It is crooked.", "Hm. We do not speak of that one, dear."],
        [(Folk.Gudrun, DiceMoment.TheyKeep)] = ["That will do, dear. A lady knows when.", "And I shall keep that."],
        [(Folk.Gudrun, DiceMoment.YouKeep)] = ["Sensible. My husband never was.", "Quite right, dear."],
        [(Folk.Gudrun, DiceMoment.YouWin)] = ["Twenty? Count again, dear. Hm. Twenty.", "*You have good hands. Do not waste them on work."],
        [(Folk.Gudrun, DiceMoment.TheyWin)] = ["*Twenty, dear. Shall I pretend to be sorry?", "~Seventy years, dear. Seventy years of this."],
        [(Folk.Frode, DiceMoment.EatsYours)] = ["~Even the cat is laughing.", "~The cat saw that coming."],
        [(Folk.Frode, DiceMoment.EatsTheirs)] = ["The cat told me to stop. I never listen.", "!Not a word, cat."],
        [(Folk.Agnete, DiceMoment.TheyKeep)] = ["I have read about this. One stops here.", "Enough. Page forty: patience."],
        [(Folk.Agnete, DiceMoment.TheyWin)] = ["*Twenty. It is all in the wrist, and in chapter nine."],
        [(Folk.Villads, DiceMoment.EatsTheirs)] = ["!I had enchanted it! The wrong way round!", "He is only a mole. In here he is a DRAGON."],
        [(Folk.Villads, DiceMoment.TheyWin)] = ["~By my beard! It worked! It never works!"],
        [(Folk.Magnus, DiceMoment.EatsTheirs)] = ["!I once lost a ship like that.", "Down with all hands."],
        [(Folk.Magnus, DiceMoment.YouWin)] = ["There goes my second ship."],
        [(Folk.Torben, DiceMoment.YouWin)] = ["!Goodbye, my little ones. Write to me.", "Count them gently. They are shy."],
        [(Folk.Odd, DiceMoment.EatsTheirs)] = ["I did not see that coming. Not on that side."],
        [(Folk.Ulf, DiceMoment.EatsYours)] = ["Oh no. Do you want mine?", "He did not mean it."],
        [(Folk.Ulf, DiceMoment.YouWin)] = ["*Good! I was hoping!"],
        [(Folk.Ulf, DiceMoment.TheyWin)] = ["I am so sorry. Do you want it back?"],
        [(Folk.Asta, DiceMoment.EatsYours)] = ["I did see that. I thought it rude to say."],
        [(Folk.Asta, DiceMoment.EatsTheirs)] = ["Hm. That one I had not seen."],
        [(Folk.Tilde, DiceMoment.TheyWin)] = ["*HA! I am the best of EVERYBODY!"],
        [(Folk.Tilde, DiceMoment.EatsTheirs)] = ["!That does not count!", "!He CHEATS!"],
        [(Folk.Jonas, DiceMoment.EatsTheirs)] = ["All things pass. That passed quickly."],
        [(Folk.Birger, DiceMoment.EatsTheirs)] = ["It was this big. And then it was gone."],
    };
}
