// What is said when the Stranger gets up, and what he says himself afterwards (TavernTalk.cs is the hub; decision 0149): the house cries out, hides, and gives advice; and the Stranger, once somebody has sat down across from him and got the better of him, turns out to have been waiting for somebody to talk to. Of the places in the world he
// names one each time he is there, and which way it lies is so.

namespace Game.Content;

public static partial class TavernTalk
{
    // Made when it is asked for: tables kept in two files of one class are made in no set order.
    static FolkWords OfTheStranger => new(Folk.Stranger, "Ninety winters at this table. Everybody looked. Nobody ever sat down. Here. It was always too heavy for one.",
        ["You again. Good.", "Sit. Or do not. Both are company.", "...", "I knew your step."],
        ["I was a coat once. Then somebody put me on.", "The ravens are not mine. I am theirs.", "This mug has been full since the river stood still.", "I like the music. I like it best from over here.", "One should not ask the mole what he dreams. I did.", "The one with my eyes is always the slow one. I have told him so.",
         "You hit hard. It was refreshing.", "Holger's grandfather poured me this. A nice man. Small hands.", "Everybody thinks I am sad. It is only the hood."]);

    /// <summary>The places he knows of, each with what he says of it: {way} is which way it lies from the house.</summary>
    public static readonly (string Place, string Says)[] Hidden =
    [
        ("starwell", "A piece of the night fell down a well, {way} of here. It is still swimming."),
        ("keepers", "There is a house {way} of here where the mirror blinks first."),
        ("beach", "A sea lies {way} of here, with no way down to it. Something old sleeps on its sand with its mouth open."),
        ("blushgrove", "Go {way}. When it snows and the snow is pink, take off your shoes."),
        ("temple", "Something made of stone cannot breathe, {way} of here. It would thank you, if it could."),
        ("forest", "The trees stand in two rows {way} of here, as if somebody were coming. Nobody has. Yet."),
        ("skywell", "The sand has an eye, {way} of here. It looks up."),
    ];

    // ---- the house, as it happens: each a line called out by somebody ----

    /// <summary>The candles turn blue; his wings open, and everybody runs.</summary>
    public static readonly string[] Uneasy = ["Did it get cold?", "Who touched the candles?", "Oh no. They sat down.", "Get up. Get up!", "He is looking. He never looks."];
    public static readonly string[] Alarm = ["!Under the table!", "!Not again!", "!Mind the good mugs!", "!Run!", "!He got UP!", "!My soup!", "!Every folk for themselves!", "!Behind the bar!", "!Is that a BIRD?"];

    /// <summary>The feathers stand in the floor; he sits on it himself; he is ravens; one of them has been struck, and it was not him.</summary>
    public static readonly string[] Feathers = ["!The feathers fly back! Move!", "!Get away from him!", "!Out of their way!", "!Mind your head!", "!Sideways! Sideways!"];
    public static readonly string[] Down = ["!Now!", "!NOW! Hit him!", "!Hit him with a chair!", "!He is down!"];
    public static readonly string[] Birds = ["!Look at the eyes!", "!One of them is him!", "!The one with the eyes!"];
    public static readonly string[] Wrong = ["Not that one.", "That was just a bird.", "Sorry, bird."];

    /// <summary>He goes down, and it looks as if that were all; the lights are gone; and there is more of him (decision 0152).</summary>
    public static readonly string[] Over = ["Is that it?", "!They did it!", "Is he asleep?", "Nobody touch him.", "Somebody poke him with a broom."];
    public static readonly string[] Dark = ["Who put the lights out?", "I cannot see my own hat.", "That was not me.", "He is not done, is he."];
    public static readonly string[] More = ["!There is MORE of him!", "!FOUR wings!", "!He has a CROWN!", "!Oh no. Oh no no no.", "!Where does he KEEP those?"];

    /// <summary>What to do about what he does then, from those who see it better from under a table.</summary>
    public static readonly string[] Abreast = ["!Between the birds!", "!There is a gap!", "!Find the gap!"];
    public static readonly string[] Sinks = ["!He is in the floor!", "!Keep moving!", "!Do not stand still!"];
    public static readonly string[] Winds = ["!Hold on to something!", "!Get away from him!", "!Away from the wind!"];
    public static readonly string[] Reels = ["!He is giddy! NOW!", "!NOW! He cannot see straight!", "That was my mug.", "My hat. Where is my hat.", "I am giddy just looking."];
    public static readonly string[] Writes = ["!Off the ink!", "!Do not step on it!", "What is he writing?"];
    public static readonly string[] Soars = ["Where did he go?", "!Look up!", "!He is on the roof!"];
    public static readonly string[] Showers = ["!Where there are no rings!", "!Stand between them!", "!The rings! The rings!"];
    public static readonly string[] Falls = ["!Look at the shadow!", "!He is above you!"];
    public static readonly string[] Three = ["!There are three of him!", "!Watch their eyes!", "One was enough."];

    /// <summary>The player was struck; is badly off; gets a mug; and what is said in between, from a corner, and from under a table.</summary>
    public static readonly string[] Ouch = ["Ouch.", "That looked sore.", "Duck!", "I felt that from here."];
    public static readonly string[] Catch = ["!Catch!", "!Drink this!", "!On the house!"];
    public static readonly string[] Hidden_ = ["Is it over?", "I left my stew over there.", "I can see you, you know.", "Shh.", "Is my hat on?", "I am a coat stand.", "Tell me when it is over."];
    public static readonly string[] Under = ["Whose foot is this?", "Stop breathing on me.", "It is quite nice under here.", "I found a bun.", "Is it over?", "Somebody dropped a coin here."];

    /// <summary>And from the kitchen, where the work goes on.</summary>
    public static readonly string[] Kitchen = ["What are you breaking out there?", "If that was a plate, somebody pays!", "My stew is not a weapon!", "Wipe your claws!"];

    /// <summary>What the two say who finish their game; and what is said when he sits down again, beaten or not.</summary>
    public static readonly string[] Unmoved = ["Your move.", "Do they have to do that now?", "You looked at the bird. That counts as a turn.", "Shh. I am thinking.", "It was like this in forty-one, too."];
    public static readonly string[] Won = ["!They did it!", "!A round for the one with the scarf!", "~Did you see that?", "!He PAID!", "I was never scared."];
    public static readonly string[] Lost = ["Is he back in his chair?", "Somebody take them upstairs.", "Nobody say anything.", "They nearly had him."];
}
