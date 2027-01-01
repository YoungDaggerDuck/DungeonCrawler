// What the people of the tavern say to the player (TavernTalk.cs is the hub; FolkWords.cs says what a line holds). Everybody has a way of their own of saying hello, and a handful of things to tell: of themselves, of each other, and of the world, where whatever they say is so.
// A sentence may begin with a sign: * they are glad, ~ they laugh, ! they are loud. Short enough for three lines of the window.

namespace Game.Content;

public static partial class TavernTalk
{
    /// <summary>What somebody says to the player; nothing for one who does not talk.</summary>
    public static FolkWords? With(Folk who) => withPlayer[(int)who];

    static readonly FolkWords?[] withPlayer = Told(
        // The house.
        new(Folk.Holger, "*Welcome to the Sleepy Mole! Sit anywhere. Not on the mole.",
            ["Back again! Your chair is still warm.", "*There you are. I said you would come.", "Mind your boots. Berit has just washed the floor."],
            ["We dug for a cellar and found him asleep. Nobody had the heart to wake him.", "My sister cooks, I pour. We tried it the other way round. Once.", "If the big one hums, he is dreaming of worms. It is good luck.",
             "The first one of the day is on the house. My father's rule, and I cannot find a way round it.", "That one in the corner pays in old silver. I do not ask, and neither should you.", "~I have had this beard since I was nine."]),
        new(Folk.Berit, "You are thin. Sit. I will not say it twice.",
            ["Hungry? Of course you are.", "Did you eat today? A mushroom is not a meal.", "*Oh good, somebody with an appetite."],
            ["Whatever grows in the meadows goes in my pot. Bring me mushrooms and I will pay you for them.", "My stew keeps you warm for ten minutes. My brother it keeps warm all night.", "The secret is to stir it the wrong way round.",
             "~Osvald's cheese once walked out of here by itself. We let it go.", "There is an old man under the pink trees who makes better tea than I do. Do not tell him."]),
        new(Folk.Liv, "Hello! Table or bar? I would take the table. The bar is full of elbows.",
            ["*You again! Good.", "Careful, hot tray!", "Sit down before Ulf does. He takes two places."],
            ["Four mugs is nothing. My record is nine, and I only fell once.", "I have worked here three winters. I came in for a cup of tea.", "~Frode asks for a clean cup every day and then gives it to the cat.",
             "If you hear a tune in the evening, that is Ebbe. If you hear a crash, that is Theo dancing.", "Some of them would walk with you for a few coins. Ask Signe. She is always bored."]),
        new(Folk.Nils, "*I do the lamps! All nine, every evening. Did you see them?",
            ["Hello! Guess how many lamps I have lit in my life.", "*Is it dark yet? Is it dark now?", "Shh. The donkey is asleep. He sleeps standing up."],
            ["I lit all nine and none of them blew out!", "The donkey is called Mayor. He bites, but only hats.", "~I once lit a tenth lamp. It was Villads' pipe.",
             "Fire makes the moss go away. I tried it on the wall behind the stable. Do not tell Holger.", "When I am big I will carry a light where there never was one."]),
        new(Folk.Ebbe, "A new face! I play better for new faces.",
            ["Any wishes tonight? I know four songs, and one of them is good.", "*Ah, the one with the scarf. I have a verse about you.", "Listen, does this sound sad to you? It should not."],
            ["This lute was a chair once. It still creaks when it is sad.", "There are five bells in a garden under pink trees. They want a tune of their own. I cannot forget it.", "~I only write sad songs when I am happy. It balances.",
             "Rosa can dance to anything. I played her the bill once.", "One evening the Stranger tapped his finger. One finger, once. I have been proud ever since."]),

        // Those who live near.
        new(Folk.Knud, "Hm? Oh. A digger. I can tell by the knees.",
            ["Still in one piece? Then you are doing it right.", "Hm. You again. Good.", "Sit, sit. My hat will not mind."],
            ["Fifty years below, and I still knock before I dig.", "Earth gives, stone thinks about it, and the blue rock says no.", "If a wall is warm, leave it. If it hums, leave faster.",
             "~I lost a pick in '31. If you find it, it owes me an apology.", "There is a face of stone far down. It drinks light. We bricked up that tunnel and went home early."]),
        new(Folk.Gudrun, "Come closer, dear. I do not bite. My teeth are at home.",
            ["*There is my dear one. Have you a scarf? Good. Wear it.", "Come to lose at dice, dear?", "Sit by me. The fire is best from here."],
            ["I have won this house twice at dice. I always give it back. Who would want all those dishes?", "This is for Knud's beard. It gets cold down there.", "~The trick with dice is to look sorry before you throw.",
             "Put a stitch in it, whatever it is. Nine times out of ten it was a stitch that was missing.", "The dark young man in the corner never eats. I leave him a biscuit. In the morning it is gone."]),
        new(Folk.Frode, "Do you like cats? This is important.",
            ["The cat remembers you. He approves.", "Quietly, please. We have just got him to sleep.", "*Ah. Company with manners."],
            ["He is called Admiral. He has never seen water and intends to keep it that way.", "Agnete cheats. I let her. In eleven years she has not noticed that I let her.", "~I had a dog once. The cat does not know.",
             "Stand still long enough and something will come and sit on you. That is all I know of happiness.", "Great sleepy beasts sit in a hot spring under the pink trees, with oranges on their heads. I have seen it."]),
        new(Folk.Agnete, "One moment. I am at the good part. There. Yes?",
            ["You have leaves in your hair. Good ones. Keep them.", "*Did you bring me anything with roots?", "Sit. Frode is losing, it will not take long."],
            ["Moss is not lazy. It only waits until the light looks away.", "I have read every book here twice. The one about the mole ends badly for the carrots.", "Pick a flower and leave the stem. It will forgive you by tomorrow.",
             "~Frode thinks I do not know that he lets me win.", "The mushrooms that shine blue are not for eating. They are for finding the way home."]),
        new(Folk.Villads, "You stand before Villads the Nearly Great! Do not step on the beard.",
            ["Ah! My apprentice. No? Are you sure?", "*Good, a witness. Watch this. No, wait. Now. No.", "I knew you would come. I have known it since you came in."],
            ["I turned a spoon into a fork. Berit was very angry.", "Glow is only light that has not decided yet. Leave it be and it comes back to you.", "~I once vanished completely. It took them three days to notice.",
             "Two wands are worth the name. One sleeps in a house with a mirror, one under stars that are not in the sky.", "For a few coins I would come along. Something always happens when I do."]),
        new(Folk.Birger, "Do you fish? No? What do you do with your hands, then?",
            ["*It was THIS long. Longer, since yesterday.", "Shh. They can hear us through the ground.", "Sit down. You are scaring the water."],
            ["The best fish I ever had is still in the pond. We respect each other.", "There is a beach down here. Sand, waves, the lot. And the bones of something that fell asleep there long ago.", "~I put a bell on my line. Now every fish thinks it is supper.",
             "The orange ones under the red bridge like crumbs. Give them some and see what they give you.", "Never whistle by deep water. Something out there whistles back."]),
        new(Folk.Magnus, "!Ahoy! Permission to sit is granted.",
            ["*Ah, my first mate! You are late. By eleven years.", "Any sea out there? No? Keep looking.", "Steady as she goes. I mean the chair."],
            ["I had a ship. She is at the bottom of a hill now. Do not ask how.", "I once sailed four days to the left by mistake. Best days of my life.", "~The parrot is stuffed. Do not tell him.",
             "There is a pool as wide as night, and a whale in it, and her young one. I took my hat off. So should you.", "When the lamps go out, count to three. If somebody else counts four, run."]),
        new(Folk.Rosa, "*You have good feet! Come, when he plays, I need somebody.",
            ["Are you dancing tonight? Say yes.", "*There you are! He plays better when I clap.", "Move the chair. No, further. More. Now we can begin."],
            ["I have danced through four floors and one husband.", "You cannot dance badly here. The floor is too crooked for anybody to be sure.", "~Theo counts out loud. He thinks nobody hears.",
             "Mo says the bees dance to tell where the flowers are. I dance to say where the bar is.", "In a grove full of pink trees the leaves dance by themselves, and there is a bridge you could kiss on."]),
        new(Folk.Tilde, "!Halt! Who goes there? Oh. You have a real sword.",
            ["!Halt! Password! It is 'pumpkin'. You may pass.", "*You are back! I guarded everything.", "Do you want to see my scar? It is on my shield."],
            ["Signe says I hold it too low. Signe is very tall.", "I beat the straw man eleven times. He never gives up. I respect him.", "~I put a frog in Balder's helmet. He thanked it for its service.",
             "Slimes go flat before they jump. Step aside, THEN hit them. I have thought about it a lot.", "When I grow up I will go down first. Dagny said I could have her old lamp."]),

        new(Folk.Linnea, "Stand still. There is one on your sleeve. Seven spots. Good.",
            ["*Anything with legs today? More than two, I mean.", "Do not move. No. It was a crumb.", "I counted the ones in the garden. Then they moved."],
            ["I draw every one I meet, and I give it back. Bring me new ones and I will pay you for the page.", "Moths come to any light. Set down a torch where it is dark, and wait. That is the whole trick.", "A mouse lives near other people's chests. If you see one, look around.",
             "Once in a very long while one of them is gold. I saw one. I dropped my tea.", "Stand still and a cricket sings again. It is the walking they mind.", "Never hit an emberfly. I did, once. My hair was longer then.",
             "~Villads wanted a dragon. I brought him a newt. He is still thinking about it.", "Silk makes the best net. You would have to ask a spider. Quickly."]),

        // Those who travel.
        new(Folk.Signe, "Signe. Guard for hire. You look like you walk into things.",
            ["You are still alive. Good technique.", "Anything out there worth my time?", "*Come on, tell me somebody needs hitting."],
            ["Pay me by the day and I stand between you and it. Whatever it is.", "I left the city guard. Too many doors, too little behind them.", "The slimes in the green caves can swallow you whole. Hit from inside. They hate that.",
             "~Tilde challenged me. I lost. It was very close.", "The one in the corner. He looks at nobody, and his chair faces every door. Nobody sits like that by accident."]),
        new(Folk.Rune, "Rune. I hunt. I do not talk much.",
            ["Hm.", "Quiet out there today. Too quiet.", "You step loud. Better than last time."],
            ["Watch the grass, not the animal. The grass tells you first.", "The fox of light is not for hunting. Follow it instead.", "I shoot at the target in the yard. It has never done me any harm. I feel bad about it.",
             "A bow is best when they are still wondering about you.", "I would walk with you. I would not talk. Some people pay extra for that."]),
        new(Folk.Dagny, "Dagny. If there is a hole, I have been down it.",
            ["Been down anything good?", "*You smell of deep stone. Lovely.", "Lend me your lamp a moment. No? Clever."],
            ["Always go down first. Then nobody can fall on you.", "Rimstone sparkles so prettily, and will not budge for anything we have. Yet.", "In the ash country the ways are narrow and the slimes blow up. Carry water. Or run.",
             "~I dug so far once that I came up in this kitchen. Berit hit me with a pan.", "Knud taught me. He says I am too fast. I say he is too old. We are both right."]),
        new(Folk.Ulf, "Hello. I am Ulf. This is my chick. Please do not talk loud.",
            ["*Oh! It is you. She likes you.", "Shh. She just closed her eyes.", "Do you need something lifted?"],
            ["She fell out of a tree. I caught her. Now we are two.", "I could lift the mole. I asked him first. He did not answer, so I did not.", "People think I am angry. It is only my eyebrows.",
             "~Arm wrestling is holding hands, but with a winner.", "If you go somewhere dark, I could go too. I am good at standing in front of people."]),
        new(Folk.Freja, "Freja. Show me your hands. Hm. You should rest more.",
            ["You are limping. No? You will be.", "*Good. All your fingers.", "Sit a while. Sitting mends more than I do."],
            ["Flowers for fever, honey for the throat, and for all the rest, sleep.", "There is a hot spring under the pink trees. Sit in it until you forget what hurt.", "I patched up a slime once. It was very grateful, and then there were two.",
             "~Signe never says thank you. She just comes back.", "I could come along and see to you on the way. It is easier than sewing you up afterwards."]),
        new(Folk.Pernille, "*Flowers! Fresh ones! Well, fresher than you.",
            ["Smell this. Now you have had a good day.", "*Oh, that scarf wants a flower.", "The blue ones came in. They are shy, be nice."],
            ["Every kind of flower here has one colour. It decided long ago and never looked back.", "I sold a rose to the Stranger. He paid, looked at it for a long time, and put it in the candle.", "~Bees are terrible customers. They only look.",
             "If you see a meadow, take a few and leave a few. They come back by themselves, like Viggo.", "Alma buys one every week. For a star, she says. She will not say which."]),
        new(Folk.Mikkel, "*Step closer! No, not on the wares. Next to them.",
            ["For you? Half price! I have just doubled it.", "*Ah, my best customer! I say that to all. To you I mean it.", "I have something new. It is old, but it is new to you."],
            ["Everything in this bag has a story. The stories are free, the bag is not.", "I once sold Holger his own chair. He was very happy with it.", "I pay double for whatever people cry for just then. Ask me what it is.",
             "~Kaj makes it, I sell it, and it breaks in the next town. That is called trade.", "Slimes leave a jelly that burns like a dream. I will take all you carry."]),
        new(Folk.Yrsa, "Do not sneeze. Please. That took me a year to grow.",
            ["*A pinch of this, and you can hear colours. No, do not.", "Your food is sad. I can smell it from here.", "Come, come. Hold out your hand. Do not lick it yet."],
            ["Where I come from the ground is red and the soup is redder.", "Berit says salt is enough. I am still not over it.", "In the desert there is a well under the open sky, with palms. I sleep there on my way. Do not muddy the water.",
             "~I put pepper in the Captain's snuff. He saluted for an hour.", "A little of this in your stew and you will walk like a goat. That is a good thing."]),
        new(Folk.Bo, "Hold still! You are standing on the north of my map.",
            ["Did you see a tree there? A big one? Oh, thank you, I will move it.", "*Tell me everything. Slowly. How many steps?", "I drew you in. You are the small dot. Do you mind?"],
            ["The world is round, like a cheese, and the red rock is its rind.", "There are three temples. I have only ever drawn two of them. The third keeps moving, or I do.", "East is always harder than west. I have no proof. I have knees.",
             "~I once followed my own map for a week. It was a lovely walk. It was upside down.", "Behind the blue rock it goes on. Green on one side, ash on the other. You will need a better pick."]),
        new(Folk.Torben, "Coins? Old ones, new ones, bent ones. I love them all the same.",
            ["*Do I hear you jingle?", "Let me see. Ah. That one is chocolate.", "Careful. Money is asleep. Do not wake it."],
            ["I bite every coin. It is not that I doubt them. I am fond of them.", "The Stranger's silver has no king on it. It has a bird.", "~I lent Odd three coins and got four stories back. I am still working out if I won.",
             "Whatever you dig up, somebody wants it. The trick is to be standing next to that somebody.", "Things from deep down pay better. So do things that glow."]),
        new(Folk.Odd, "I have one eye and three stories. The eye is spoken for.",
            ["Which one did I tell you? The one with the bear? There is no bear.", "*Sit, sit. This one is almost true.", "Ask me about the leg. No, the other leg."],
            ["I lost the eye at cards. I had a very good hand.", "I met a ghost once who was more frightened than I was. We still write.", "They say a black bird with burning eyes flies over this place at night. I say, which one?",
             "~I told Torben I was a prince. He charged me more.", "There is a chair nobody sits in, over there. Everybody has a reason. Mine is that I like living."]),
        new(Folk.Jonas, "Peace be with you. And also with your boots.",
            ["*Ah. You breathe better today.", "Sit. Say nothing. Good, was it not?", "I was just thinking of nothing. You fit in very well."],
            ["I have been silent for a year. Then somebody stepped on my toe.", "The mole is the holiest one here. He wants nothing.", "Look at the water in the temple long enough, and it looks back. It means well.",
             "~I float a little when nobody looks. Do not tell the others, they would want a go.", "There is a house with three rooms asleep. Give one its light, one its floor, one dry feet, and see what blooms."]),
        new(Folk.Ida, "*We are married! Nine days! Did he tell you?",
            ["*Ten days now! Can you believe it?", "Have you seen Emil? He was here a moment ago. I miss him.", "We are trying every bench in the yard. For science."],
            ["He proposed in a cave. It was so dark that I said yes to the wrong wall.", "We are looking for a house. One with a door that opens by itself when you come.", "~He sings in his sleep. Always the same half of a song.",
             "Under the pink trees there is a red gate. We walked through it eleven times, for luck.", "Wood floors. That is the secret of a good house. Emil says walls, but he is wrong."]),
        new(Folk.Emil, "Oh, hello! That is my wife over there. My wife!",
            ["*She smiled at me. Did you see?", "I am building a house. In my head. It is nearly finished.", "Do you know anything about chimneys?"],
            ["I carry her bag. It is full of stones. She picks them up everywhere, and every one has a name.", "I wanted to be a hero. Then I met Ida, and now I want to be a carpenter.", "~I practised asking her for a week. On the donkey. He said no.",
             "Each kind of tree gives its own floor. Hers is to be the pink one.", "If you ever find a flat place with grass and no slimes, tell us first."]),
        new(Folk.Lone, "Do not move. The light is on your ear. Thank you.",
            ["*You brought a colour with you today. Blue, I think.", "Look at that shadow. It is violet, and nobody believes me.", "One minute, I am losing the sun."],
            ["I have painted this maple thirty times. It has never once sat still.", "Nothing is black, you know. Not even him in the corner. He is a very deep blue.", "~Magnus wanted his portrait with a ship. I had to paint the ship from memory. His memory.",
             "There is a hall with pictures on its walls, older than anybody. Half are gone. I dream of the other half.", "The best light is an hour before supper. Everything forgives everything."]),
        new(Folk.Asta, "I knew you would say that.",
            ["You will ask me something. Then you will ask again. Go on.", "*The cards said somebody muddy. There you are.", "Cut the deck. No, the other half. As I thought."],
            ["You will find something round, and something will be angry about it.", "I drew the Raven for him in the corner. Three times running. I do not deal to him any more.", "Beware of a chair that is free in a full room.",
             "~I saw that Odd would lose, and bet on it. That is called wisdom.", "You will be given a gift by somebody who does not speak. Bring them light, and be patient."]),
        new(Folk.Kaj, "Do not lean on that. It is either a kettle or a clock.",
            ["*Have you got anything broken? Please say yes.", "Hold this. Do not let go. Good. How do you feel?", "It works! It should not. But it works!"],
            ["I made Holger a tap that pours by itself. He made me take it away again.", "A pick of stone is honest work. One day I will make you one of something better, if you bring me something better.", "I oiled the donkey. It was a misunderstanding.",
             "~My clock is right twice a day, and very smug about it.", "Old doors open for weight, or for light, or for a word. Try all three. Then try a hammer."]),
        new(Folk.Balder, "Sir Balder. Retired. The armour has not been told.",
            ["*Ah, a colleague! Do sit. It takes me a while to join you.", "I am awake. I was resting my visor.", "Stand up straight. Good. Now relax. That is half of it."],
            ["I fought one dragon. We were both too old for it. We had soup instead.", "The stone one in the temple has cuffs on its hands and drinks light. Break the cuffs. Mind the light.", "Never draw your sword to look brave. Draw it because the soup is in danger.",
             "~My squire is six years old and outranks me.", "He in the corner once wore a crest, I think. One does not forget a posture like that."]),
        new(Folk.Edda, "What is your name? How do you spell it? What did you want to be?",
            ["*Wait, wait, start again. Slower. What did it LOOK like?", "I gave you a chapter. It is short, so far.", "Is that blood or jam? I will write jam."],
            ["I write down everything that happens here. On Tuesdays that is hard work.", "Nobody ever writes about the ones who wash the cups. My book begins with Liv.", "There was a house of keepers, once, with a mirror in it. The mirror still keeps something.",
             "~I asked the Stranger for one sentence. He gave me one. I burned the page.", "If you do something great, come here afterwards. If you do something stupid, come here first."]),
        new(Folk.Osvald, "Try this. No, do not smell it first.",
            ["*Is it you or the blue one? Ah, it is the blue one.", "I kept you the end piece. The end piece is love.", "How is your stomach? Brave?"],
            ["A cheese is only milk that had patience.", "I leave them in a cave for a year. Once I forgot which cave. If you smell something, that is mine.", "~Ulf's chick ate a crumb of the old one. She crowed.",
             "My father made cheese, and his father. Before him it was all rather wild.", "Berit will not cook with it. She says it cooks with her."]),
        new(Folk.Mo, "*Shh. Do you hear? The bees are in a good mood.",
            ["*Come, dance! No music? There is always music.", "You have pollen on you. Good friends, clearly.", "Slow down. You walk as if somebody were counting."],
            ["A bee goes home by the sun. I go home by the smell of supper.", "Smoke makes them sleepy. It also makes me sleepy. We have all missed a lot.", "The groves where leaves fall all year, those have the sweetest honey. It tastes a little of goodbye.",
             "~I taught them a waltz. Now they fly in three.", "Hum when you are afraid. It is very hard to be both."]),
        new(Folk.Viggo, "Letter for you! No. Sorry. Letter for somebody.",
            ["*Nothing for you today. But I looked!", "Late? I am not late. I am early for tomorrow.", "Have you seen a bag? A big one? Oh. I am wearing it."],
            ["I carry one letter that has no name on it. I read it once. It is for whoever is sad.", "The shortest way is through the ash. The nicest way is through the grass. I am always late.", "There is a card on that board from before I was born. I still hope to deliver it.",
             "~A slime ate the post. I waited. It came out again, a little damp.", "The Stranger gets a letter every full moon. It has no stamp. It is always a feather."]),
        new(Folk.Alma, "You are standing under the Little Spoon. You cannot see it from in here.",
            ["*It is clear tonight! Well, it would be, if there were a sky.", "Seven hundred and four. Oh. Seven hundred and three.", "Do you ever look up? Down here? You should."],
            ["There is a pool where the stars are at the bottom. I counted them. One of them blinked.", "In the open places you can see a piece of the sky, and everything grows towards it. So do I.", "I named one after my grandmother. It is a small one, but it never goes out.",
             "~I fell down a well once, looking at the moon. Twice, to be honest.", "He has a tower somewhere, him in the corner. I have seen a light where there is no star."]),
        new(Folk.Theo, "One, two, three... Sorry. Hello! Theo.",
            ["*Do I look calm? I am trying to look calm.", "One, two... no, that was the table.", "Did she say anything about me? No? Good. Or not good?"],
            ["I came for one evening, to learn to dance. That was in spring.", "Rosa says to listen to the music. I would, but my feet are so loud.", "~I practise with a broom. She is very patient, and she never turns too soon.",
             "I am good at one thing. I can carry a full mug through a crowd. Ask Liv.", "If you ever need courage, dance first. Whatever comes after is easier."]),
        new(Folk.Hjalmar, "Hjalmar. I see to the trees. They see to me.",
            ["Hm. You smell of pine. Good.", "*Sit down. A tree would.", "Did you plant something today? One should."],
            ["Take a tree and a bare place is left. Say thank you to it. It costs nothing.", "There is an old one under pink leaves, twisted as a rope. It sleeps. It could be woken, if all its lamps were lit.", "Birches talk. Oaks remember. Palms only gossip.",
             "~I hugged a tree once and it was Ulf.", "There is a path through a wood where water crosses it. Walk it slowly. It was not made for hurry."]),
        new(Folk.Nanna, "This is Fru Hansen. She lays when she likes somebody. Hold her.",
            ["*Look, Fru Hansen, it is the nice one.", "An egg for you! No, wait. It is a stone. She gets confused.", "Come here, let me button that."],
            ["She is nineteen. For a hen that is a hundred and four.", "I walked here with her under my arm. Everybody was very kind to her.", "~She does not like the Captain's parrot. She knows what he is.",
             "In the old days we left a light in the window for whoever was late. I still do. Somebody always is.", "Warm milk, warm socks, and no slimes after sundown."]),
        new(Folk.Eske, "Have you seen a sheep? White. Four legs. Judging.",
            ["Thirty-one. Thirty-two. Where is... ah, she is behind me.", "*Listen. Hear that? Nothing at all. Beautiful.", "You look like somebody who has lost something too."],
            ["Counting them puts me to sleep. It is a dangerous line of work.", "Sheep are never lost. They are only somewhere else.", "On the green meadows you find everything if you sit down first. Even sheep.",
             "~One of them followed me into the bath-house. She liked it better than I did.", "When it thunders under the ground, that is no storm. That is something turning over."]),
        OfTheStranger);

    static FolkWords?[] Told(params FolkWords[] all)
    {
        var by = new FolkWords?[Enum.GetValues<Folk>().Length];
        foreach (FolkWords words in all)
        {
            if (by[(int)words.Who] != null || words.Greets.Length == 0 || words.Chats.Length is 0 or > 32) throw new InvalidOperationException($"{words.Who} has two lines of words, or too few or too many of them.");
            by[(int)words.Who] = words;
        }
        return by;
    }

    // ---- What anybody of the house, of the trade or for hire says ----

    /// <summary>What Liv and Holger ask somebody who sits with nothing before them.</summary>
    public static readonly string[] Asks = ["What can I bring you?", "Hungry? Thirsty? Both?", "*The stew is good today.", "Something warm?"];

    /// <summary>The same, as they are said aloud beside the table.</summary>
    public static readonly TavernExchange[] AskedAloud = [.. Asks.Select(static a => new TavernExchange(Folk.None, Folk.None, [a]))];

    /// <summary>The slate is read out; it is ordered from a seat, or by somebody who has none yet; and it is brought.</summary>
    public static readonly string[] Slate = ["What will it be?", "All of it is good. Some of it is very good.", "Take your time. The pot is not going anywhere."];
    public static readonly string[] Ordered = ["*Coming right up!", "*Good choice. Sit tight.", "One moment. Do not go away."];
    public static readonly string[] OrderedStanding = ["*Good choice. Find a seat and I will bring it.", "Sit down somewhere. I will find you."];
    public const string OnTheHouse = "*The first one of the day is on the house.", TooFew = "That will be a few more coins, I am afraid.", Full = "Drink up what you have first!", Already = "Patience! It is on its way.";

    /// <summary>A bed is taken; there is one already; and a round for the house.</summary>
    public const string Bed = "*The little room at the end of the passage. Clean sheets. Sleep well.", HasBed = "Your bed is made. The little room, at the end of the passage.", ARound = "!A round for the house! Drink to the one with the scarf!";
}
