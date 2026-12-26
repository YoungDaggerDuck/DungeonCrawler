// Birger, who fishes (ErrandLines.cs is the hub; decisions 0156 and 0159; the owner, 25 December 2026: "Longer quest lines with rewards along the way! Maybe 20 quests from fisherman!"): from his old rod to the one that got away, twenty things to ask, and something of use for each.
// Quiet, a water further each time, and never the same thing twice: one catches for a cat, for a soup, for a wager; one meets ten kinds, twenty, thirty; one finds a bell, a bottle of starlight and somebody who fishes back. What hangs on a line only because he has sent somebody for it is Errands.Hangs.cs's;
// how he waits at the pond in the end, and what he says there, is Errands.Waits.cs's.

namespace Game.Content;

public static partial class ErrandLines
{
    static ErrandLine Birger() => new("birger", Folk.Birger, "The one that got away",
    [
        new("three-fish", ErrandKind.Deed, "fish", 3, "Catch three fish")
        {
            Hail = "You have idle hands. I can see it from here. Come. Sit.",
            Tells =
            [
                "My knees are too old for ponds. My rod is not. It leans in the corner and looks at me.",
                "Take it. Go to the water in the meadow and catch three fish. Any three. They are yours to keep.",
                "Throw, and wait. When the float goes under, strike. When she fights, let her. When she rests, pull.",
            ],
            Agreed = "*Good. And be polite to them.",
            Asks = "How do I fish?",
            Reminds = "Throw near the bubbles. Strike when the float is gone. Let go while she fights. It took me forty years to learn that.",
            Hands = "Three fish. All mine",
            Thanks = ["~And did one of them wink at you? One of them always winks.", "*Good hands. I knew it. Keep the rod. It has stopped looking at me."],
            Leads = [new("meadow", "pool-water")], Picture = "reed-perch", Lends = [("old-rod", 1)], Coins = 8,
            Written = "His old rod wanted out. Three fish came along.",
        },
        new("admiral", ErrandKind.Bring, "mudwink", 1, "A fish for a cat")
        {
            Hail = "You know Frode's cat? The Admiral. He has never tasted fish.", Opens = "Never?",
            Tells =
            [
                "A cat who has never tasted fish. It is like a chair nobody has sat on. It keeps me awake.",
                "Catch a mudwink. They wink, he will like that. Any quiet water has them. Take it to Frode.",
            ],
            Agreed = "*Fresh, mind. An Admiral notices.",
            Asks = "What does the cat get?",
            Reminds = "A mudwink, from any quiet water. A dark pond, or a pool in the grass. Then to Frode, for the Admiral.",
            Hands = "For the Admiral",
            Thanks = ["!Look! He has put it on its feet. He thinks it is stuck. …Now he has understood.", "*Head first, like a gentleman. Eleven years, and I never thought to ask him.", "Birger left this with me, for whoever brought it. A float. He said you would know what to do."],
            Taker = Folk.Frode, Leads = [new("meadow", "pool-water")], Gives = [("cork-float", 1)],
            Written = "The Admiral has tasted fish. He is a different cat.",
        },
        new("lampfish", ErrandKind.Bring, "lampfish", 1, "Catch a lampfish")
        {
            Hail = "You are back. Did you know that fish have lamps?", Opens = "Fish have lamps?",
            Tells =
            [
                "Some do. Down there nobody sees the sun go. The fish know it all the same.",
                "Look at the float. Red is day. When it turns blue it is night, and the lampfish comes up.",
                "Bring me one. I want to see if they are as pretty as I remember, or if I was only young.",
            ],
            Agreed = "Quiet water. A blue float. And no whistling.",
            Asks = "Where are lampfish?",
            Reminds = "In a dark pond, or any quiet water, when the float is blue. That is after seven of an evening.",
            Hands = "Look, one with a lamp",
            Thanks = ["…It is prettier. How annoying.", "Keep it. Hold it over a fire and eat it, and you will see in the dark yourself for a while."],
            Leads = [new("pond")], Keeps = true, Coins = 10, Gives = [("campfire", 2)],
            Written = "Lampfish are as pretty as he remembered.",
        },
        new("soup", ErrandKind.Bring, "reed-perch", 3, "Perch for a soup")
        {
            Hail = "Berit wants to make soup. Real soup. With something in it.", Opens = "What should be in it?",
            Tells =
            [
                "She makes a soup of turnips. We all say that it is good. We have said so for nine winters.",
                "Three reed perch. They bite by day, in a pool in the grass. Tell her it was your idea.",
            ],
            Agreed = "And if she asks about the turnips, you love turnips.",
            Asks = "What does Berit need?",
            Reminds = "Three reed perch, by day, from a pool in the grass. Give them to Berit. Not a word about the turnips.",
            Hands = "For the soup",
            Thanks = ["Perch! For my soup? But it has turnips in it.", "…Both, then. We will see who wins.", "!Taste that. TASTE that! Why has nobody ever told me about the turnips?"],
            Taker = Folk.Berit, Leads = [new("meadow", "pool-water")], Coins = 6, Gives = [("fish-soup", 3)],
            Written = "Fish soup, every evening now. Nobody mentions turnips.",
        },
        new("sunscales", ErrandKind.Bring, "sunscale", 2, "Catch two sunscales")
        {
            Hail = "I dreamt of gold last night. It had fins.", Opens = "Gold with fins?",
            Tells =
            [
                "There is a place where the sky falls into the ground. Water at the bottom, sun on the water.",
                "Something golden lives in that light. It jumps. When it jumps, let go, or your line is a short line.",
                "Two of them, please. One for my hat, and one for Magnus. He is sad this week.",
            ],
            Agreed = "Go by day. They sleep when the sun is not on them.",
            Asks = "Where is that gold?",
            Reminds = "In a skywell, while the float is red. When she leaps, let go. When she is in the water again, pull.",
            Hands = "Two pieces of the sun",
            Thanks = ["~Ha! Look at my hat now! I will be seen from the road.", "Magnus put his by the window. He says it is a lighthouse. Let him."],
            Leads = [new("skywell")], Coins = 18, Gives = [("sailors-knot", 1)],
            Written = "One sunscale for a hat, one for a lighthouse.",
        },
        new("long-one", ErrandKind.Deed, "long", 45, "A fish of 45 cm")
        {
            Hail = "How long was the longest? Show me with your hands. No. With honest hands.", Opens = "About so long",
            Tells =
            [
                "That is a finger with fins. I want to see one as long as my arm was when it was younger.",
                "Forty-five centimetres. Eels get there, of an evening. Pike get there by eating the others.",
            ],
            Agreed = "*And measure it before it tells you itself.",
            Asks = "How long must it be?",
            Reminds = "Forty-five or more. An eel, of an evening, in a brook or a skywell. Or a pike, if one will have you.",
            Hands = "This long. Honestly",
            Thanks = ["Hm. …Hm! That is no finger.", "*A long fish wants a sharp hook. Here. Do not try it on your thumb. I have."],
            Picture = "dusk-eel", Coins = 12, Gives = [("sharp-hook", 1)],
            Written = "Forty-five honest centimetres.",
        },
        new("two-boots", ErrandKind.Bring, "old-boot", 2, "Fish up two boots")
        {
            Hail = "I will tell you something about ponds. They are full of boots.", Opens = "Whose boots?",
            Tells =
            [
                "Mine. I have walked home barefoot more often than I ever told my wife, when I had one.",
                "When the line is heavy and nothing pulls, it is a boot. Bring me two. I have a feeling.",
            ],
            Agreed = "One left, one right, if you can arrange it.",
            Asks = "How do I catch a boot?",
            Reminds = "Any water. If it is heavy and does not argue, it is a boot. Two of them, please.",
            Hands = "Two boots. Wet ones",
            Thanks = ["Both left. Both mine. …And look, they fit together if one is not proud.", "*I patched them up while you were looking at the cat. Good soles. They have walked on the bottom, they fear nothing."],
            Gives = [("waders", 1)],
            Written = "Two left boots, and two dry feet.",
        },
        new("blushing", ErrandKind.Bring, "blush-trout", 1, "Catch a blush trout")
        {
            Hail = "There is a brook in the old forest. Have you been? It talks all day.", Opens = "What does it say?",
            Tells =
            [
                "Mostly: move over. A trout lives in it that goes pink when one looks at it. I was like that, once.",
                "It leaps, that one. Then let go. By day, in any brook. Bring it, I want to embarrass it.",
            ],
            Agreed = "Look a little to the side of it. It helps.",
            Asks = "Where does it blush?",
            Reminds = "A blush trout, by day, in a brook. There is one in the old forest. When it leaps, let go.",
            Hands = "It has gone quite pink",
            Thanks = ["~Ha! Look at it. No, do not look. Oh, now it is nearly red.", "*You throw too short, by the way. I have watched. Here, lead for your line. Out there it gets deep."],
            Leads = [new("forest")], Coins = 10, Gives = [("lead-sinker", 1)],
            Written = "It is still pink, I think.",
        },
        new("bell", ErrandKind.Bring, "ships-bell", 1, "Something heavy")
        {
            Hail = "Sit closer. Magnus must not hear this.", Opens = "I am listening",
            Tells =
            [
                "His ship did not go down where he says. I know, because I was on it.",
                "There is a beach down here. Throw as far out as you can, where the water is darkest. Something hangs there.",
                "It does not bite. It is only heavy, like Magnus. Do not bring it to me. Give it to him.",
            ],
            Agreed = "And you did not hear it from me.",
            Asks = "Where does it lie?",
            Reminds = "At the hidden beach, far out, where the water is darkest. Then to Magnus. Watch his face for me.",
            Hands = "This hung on my line",
            Thanks = ["!That is… no. No! That is HER bell!", "She rang at six every morning, and I hated every minute of it.", "*Hang her over the bar, Holger! When the sun goes down she rings once. For everybody still at sea."],
            Taker = Folk.Magnus, Leads = [new("beach")], Coins = 24,
            Written = "Her bell hangs over the bar, and rings when the sun goes down.",
        },
        new("ten-kinds", ErrandKind.Deed, "kinds", 10, "Meet ten kinds")
        {
            Hail = "Have you ever kept a fish? Alive, I mean.", Opens = "Where would one?",
            Tells =
            [
                "I had a bowl by my bed once. A cloudlet lived in it. We said good night to each other for six years.",
                "Meet ten kinds. Then you know what sort of company you like, and I have a bowl for it.",
            ],
            Agreed = "*Every one of them counts. The small ones too. They the most.",
            Asks = "How many so far?",
            Reminds = "Ten kinds of fish in the book. Every water has its own, and the night has others than the day.",
            Hands = "Ten kinds",
            Thanks = ["*Ten! My father had nine at your age. He said ten.", "Here. Two bowls. Water, a stone, a bit of green, and a friend. More one does not need.", "One fish to a bowl, mind. They talk too much otherwise. If you want more of them, ask Mikkel."],
            Picture = "cloudlet", Coins = 20, Gives = [("fish-bowl", 2)],
            Written = "Ten kinds, and a bowl by the bed.",
        },
        new("other-angler", ErrandKind.Deed, "fish:other-angler", 1, "Who fishes back?")
        {
            Hail = "Last night something took my worm and left me a better one.", Opens = "A better worm?",
            Tells =
            [
                "I am not the only one who fishes out there. Far out, somebody sits at the bottom and throws UP.",
                "Go to the hidden beach, after dark, and throw as far as it goes. See who pulls.",
            ],
            Agreed = "Be civil. We are in the same trade.",
            Asks = "Who fishes back?",
            Reminds = "The hidden sea, at night, as far out as you can throw. It may take a few. He is patient, be patient too.",
            Hands = "I have met him",
            Thanks = ["A rod! He has a ROD! On his HEAD!", "…I have so many questions. Did he say anything? What does he use?", "*He left this on your line, did you see? A silver hook. From one fisherman to another. The rare ones like silver."],
            Leads = [new("beach")], Picture = "silver-hook", Coins = 20, Gives = [("silver-hook", 1)],
            Written = "There is somebody at the other end too.",
        },
        new("something-big", ErrandKind.Deed, "met-him", 1, "Something big")
        {
            Hail = "Now then. You are ready. I think. Sit.", Opens = "Ready for what?",
            Tells =
            [
                "I have told everybody that my best fish is still in the pond. Nobody asks which pond. Nobody asks how big.",
                "Go to a dark pond when the float is blue. Throw in. Hold on to your hat. That is all.",
            ],
            Agreed = "And then come back, and tell me that I am not an old liar.",
            Asks = "What am I looking for?",
            Reminds = "A dark pond, at night, when the float is blue. Throw in, and wait. You will know.",
            Hands = "Something took my line",
            Thanks = ["*HA! I am not a liar! I am old, that is something else!", "That was Grandfather. He took your line as one takes a biscuit. He did not even wake up properly.", "There is one thing he cannot say no to. Here. Red cheese, from Osvald. Do not eat it yourself."],
            Leads = [new("pond")], Picture = "old-rod", Coins = 10, Gives = [("cheese", 2)],
            Written = "One pull, and no line. He is real.",
        },
        new("grandfather", ErrandKind.Bring, "whisker", 1, "Meet Grandfather")
        {
            Hail = "Shut the door. No, leave it. He cannot hear us from here.", Opens = "Who cannot?",
            Tells =
            [
                "Grandfather. He lives in a dark pond, and he is as long as I am. We have known each other for thirty years.",
                "He eats one thing only: red cheese. Osvald's. Have one with you, and go when the float is blue.",
                "When he dives, dig your heels in and lean the other way. And when you have him… you will know what to do.",
            ],
            Agreed = "Give him my best. No. Say nothing. He knows.",
            Asks = "How do I meet him?",
            Reminds = "The dark pond. A blue float. A red cheese in your bag, Osvald sells them. Lean against him when he runs.",
            Hands = "He let me have this",
            Thanks = ["!You… he… how long was he? No. Do not tell me. Show me. With your arms.", "And you let him go. Good. A pond without him is only water.", "*This rod was for whoever met him. Thirty years I thought that was me. I do not mind. Take it."],
            Leads = [new("pond")], Coins = 30, Gives = [("good-rod", 1)],
            Written = "Thirty years. Then he looked me in the eye, and went home.",
        },
        new("whisker-drinks", ErrandKind.Visit, "starwell", 1, "Let it drink")
        {
            Hail = "I have been looking at that whisker all day. It is the strongest thing in this house, after Berit.", Opens = "What can one do with it?",
            Tells =
            [
                "Twist it, and it is a line that nothing breaks. But it has to be wetted first, and not with any water.",
                "There is a well with stars in it. Take the whisker there, stand by the edge, and let it drink.",
                "My mother said so, and she was never wrong about water.",
            ],
            Agreed = "Do not look down too long. One begins to count.",
            Asks = "Where must it drink?",
            Reminds = "At the well with stars in it. Stand by its edge with the whisker. That is enough.",
            Hands = "It has drunk its fill",
            Thanks = ["Feel that. It hums. …*Give me a moment. Over, under, through, and a word my mother taught me.", "*There. Now the line will hold whatever you do to it. Nearly."],
            Leads = [new("starwell")], Picture = "whisker", Lends = [("whisker", 1)], TakesBack = true, Coins = 15, Gives = [("whisker-line", 1)],
            Written = "It drank starlight, and now it hums.",
        },
        new("hat-thief", ErrandKind.Deed, "fish:reed-pike", 1, "The hat thief")
        {
            Hail = "Do you notice anything about my head? This is my OTHER hat.", Opens = "Where is your hat?",
            Tells =
            [
                "Forty years I had that hat. Green, with a feather. Then I leaned over the pool in the meadow, and a pike TOOK it.",
                "It looked at me. It was wearing it. Catch me that pike. Long, with a face like a tax.",
            ],
            Agreed = "If the hat is damp, squeeze it out. Gently. It has feelings.",
            Asks = "Where is the thief?",
            Reminds = "A reed pike, in the pool in the meadow. They are rare, and they pull. Mind the teeth, mind the hat.",
            Hands = "A pike, and a hat",
            Thanks = ["*There you are, old friend. …It smells of pike now.", "You know what? You wear it. It brings luck. It has been inside a pike and come out again. How many hats can say that?"],
            Leads = [new("meadow", "pool-water")], Picture = "fishers-hat", Coins = 20, Gives = [("fishers-hat", 1)],
            Written = "The hat is back. It smells of pike.",
        },
        new("twenty-kinds", ErrandKind.Deed, "kinds", 20, "Meet twenty kinds")
        {
            Hail = "I have counted on my fingers what you have in that book. I ran out of fingers.", Opens = "And then?",
            Tells =
            [
                "Then I used Frode's. Twenty is where it becomes serious. After twenty one dreams of them.",
                "Try the hours you usually sleep. Some come at dawn, some only when it is darkest.",
            ],
            Agreed = "*Twenty. And then we talk like grown people.",
            Asks = "How do I find more?",
            Reminds = "Twenty kinds in the book. It has a hint for each one you have not met. Other waters, other hours.",
            Hands = "Twenty kinds",
            Thanks = ["Twenty. Do you dream of them already? The flat one looks at me in mine.", "*Here, a net. When they are nearly in, scoop. Half of all the fish that got away got away right at the edge."],
            Picture = "flatlet", Coins = 40, Gives = [("landing-net", 1)],
            Written = "Twenty. They turn up in dreams now.",
        },
        new("whistler", ErrandKind.Bring, "whistler", 1, "Who whistles?")
        {
            Hail = "You have stood by the well with the stars. Did you whistle?", Opens = "Should I have?",
            Tells =
            [
                "Never whistle by deep water. Something whistles back. I did it once, as a boy, and ran for two days.",
                "I would like to know what it was. Go there at night. You need not whistle. Only fish.",
            ],
            Agreed = "And if it whistles first, be polite, and do not dance.",
            Asks = "What whistles there?",
            Reminds = "In the well with the stars, at night. It pulls hard and does not tire. Bring it, I want to look it in the eye.",
            Hands = "This is who whistles",
            Thanks = ["That? THAT? I ran from THAT for two days?", "~It is rather sweet. Hello. …It whistled! Did you hear? In tune!", "*I kept a little bell from my father's rod. Tie it on. When something rare comes to your float, it rings."],
            Leads = [new("starwell")], Keeps = true, Coins = 40, Gives = [("rod-bell", 1)],
            Written = "It is small and sweet, and whistles in tune.",
        },
        new("ten-in-a-night", ErrandKind.Deed, "night-fish", 10, "Ten in one night")
        {
            Hail = "Magnus says that nobody catches ten fish in one night. He says it loudly.", Opens = "And what do you say?",
            Tells =
            [
                "I said I know somebody. Then I said twenty coins. Then Magnus said fifty, and now half the house is in it.",
                "Ten, from seven in the evening till five. If the sun comes up, one begins again.",
            ],
            Agreed = "*Sleep now. Eat something. Stretch your fingers.",
            Asks = "What was the wager?",
            Reminds = "Ten fish in one night, from seven in the evening till five in the morning. Small ones come in quicker.",
            Hands = "Ten. In one night",
            Thanks = ["MAGNUS! Put your hand in your pocket! The other pocket!", "~He is counting it out in small coins. Slowly. It does not help him.", "*Half of it is yours. No, more than half. And Berit has kept soup for you."],
            Picture = "gloomgill", Coins = 60, Gives = [("fish-soup", 4)],
            Written = "Ten in a night. Magnus has paid, in small coins.",
        },
        new("thirty-kinds", ErrandKind.Deed, "kinds", 30, "Meet thirty kinds")
        {
            Hail = "I looked in your book while you were out. You should not leave it lying about.", Opens = "And?",
            Tells =
            [
                "My father had twenty-six. I have twenty-nine, and one of those was a boot with eyes.",
                "Get to thirty and you are ahead of us all. I will not be jealous. A little.",
            ],
            Agreed = "*Thirty. For my father. And do not tell him about the boot.",
            Asks = "How many did you have?",
            Reminds = "Thirty kinds in the book. The last of them are rare. Fish where there are bubbles, wear the hat, and sit still.",
            Hands = "Thirty kinds",
            Thanks = ["Thirty. …I had to sit down. I was sitting already. I sat down more.", "*This was my father's. He found it in the first fish he ever caught. A coin with a hole in it. The rare ones can hear it, he said."],
            Picture = "parrotfin", Coins = 50, Gives = [("lucky-coin", 1)],
            Written = "One more than Birger, four more than his father.",
        },
        new("got-away", ErrandKind.Deed, "got-away", 1, "One more night")
        {
            Hail = "Sit down. This one I have never told. Not even to Magnus, and Magnus forgets everything.", Opens = "I am listening",
            Tells =
            [
                "Grandfather is my friend. He is not the one that got away. That was another. I was nineteen.",
                "She was round and black, with a light along her edge, like the moon when it is nearly gone.",
                "I had her at the bank. I looked at her, and I forgot to hold on.",
                "My knees say no. I say yes. I will sit by the dark pond. You hold the rod.",
            ],
            Agreed = "*I will go on ahead of an evening. I walk slowly. Do not be late.",
            Asks = "Where will you sit?",
            Reminds = "By the dark pond, every night till she comes. Throw in where I can see it, and do not forget to hold on.",
            Hands = "There she is",
            Thanks = ["*She was exactly as I remembered."],
            Leads = [new("pond")], Picture = "black-moon", Waits = true, Gives = [("birgers-rod", 1)],
            Waited = ["Sit. The water is good tonight. It is always good. But tonight it knows something.", "I was nineteen. I had more hair, and less patience.", "Throw it out where it is darkest. She never liked company.", "Fifty-one years. One more hour is nothing."],
            Lingers = ["Did you see her go? Straight down. She never looked back. Good.", "Go on home. I will sit here a little.", "It is a good rod. It never caught her either."],
            Written = "She was exactly as he remembered. We let her go.",
        },
    ]);
}
