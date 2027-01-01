// What people of the tavern say to one another (TavernTalk.cs is the hub). Those that name two are theirs alone and come before those that name one, and those before the ones anybody may say. Short enough to be read in passing.

namespace Game.Content;

public static partial class TavernTalk
{
    /// <summary>Every exchange there is. A save never names one: what is being said is not kept.</summary>
    public static readonly TavernExchange[] Among =
    [
        // Frode and Agnete, who have played the same game for eleven years.
        Two(Folk.Frode, Folk.Agnete, "Your move.", "It has been my move since supper.", "~I was being polite."),
        Two(Folk.Agnete, Folk.Frode, "Six. Again.", "Those dice are yours, aren't they?", "~They have been in the family for years."),
        Two(Folk.Frode, Folk.Agnete, "The cat says you cheat.", "The cat owes me four coins."),
        Two(Folk.Agnete, Folk.Frode, "Eleven years we have played this game.", "Who is ahead?", "*Neither. That is why I come."),
        Two(Folk.Frode, Folk.Agnete, "Did something just fly past?", "Watch the board, dear."),
        Two(Folk.Agnete, Folk.Frode, "Are you asleep?", "I am thinking.", "~You are snoring."),
        // Knud and Gudrun.
        Two(Folk.Knud, Folk.Gudrun, "Your candle is out.", "That is your candle, Knud.", "~Then mine is out."),
        Two(Folk.Gudrun, Folk.Knud, "Hold still. I am measuring you.", "What for?", "*A scarf. For the beard."),
        Two(Folk.Knud, Folk.Gudrun, "I went so deep once that it was morning.", "And what was there?", "Another miner, coming the other way."),
        Two(Folk.Gudrun, Folk.Knud, "How long have you had that hat?", "Longer than the head."),
        // Birger and his fish.
        Two(Folk.Birger, Folk.Magnus, "It was this long.", "On Tuesday it was this long.", "~They grow, Magnus."),
        Two(Folk.Magnus, Folk.Birger, "At sea we had fish that size for bait.", "What did you catch with them?", "~Regret, mostly."),
        From(Folk.Birger, "It was THIS long.", "It is right there on your arm.", "~This is the bait."),
        From(Folk.Birger, "Shh. He is listening.", "Who?", "The fish."),
        // Magnus, the captain without a ship.
        Two(Folk.Magnus, Folk.Bo, "Draw me a sea.", "Where?", "Wherever there is room."),
        Two(Folk.Bo, Folk.Magnus, "Captain, where is north?", "Behind you.", "And now?", "~Still behind you. Stop turning."),
        From(Folk.Magnus, "I had a ship.", "Where is she now?", "Exactly where I left her. That is the trouble."),
        From(Folk.Magnus, "The parrot says it will rain.", "We are under the ground.", "~He has been wrong before."),
        // Ebbe and Rosa.
        Two(Folk.Rosa, Folk.Ebbe, "Faster!", "It is a lullaby.", "~Then rock me faster!"),
        Two(Folk.Ebbe, Folk.Rosa, "I wrote you a song.", "What is it called?", "*It does not dare to say."),
        Two(Folk.Rosa, Folk.Theo, "You are counting again.", "One, two... no.", "~Just hold on."),
        Two(Folk.Theo, Folk.Rosa, "May I have this dance?", "You may have half of it.", "*Which half?", "The one with my feet in it."),
        Two(Folk.Mo, Folk.Rosa, "The bees dance too, you know.", "Do they lead?", "~No. They argue about flowers."),
        From(Folk.Ebbe, "Anything you would like to hear?", "Something with an end.", "~I do not know any of those."),
        // The house.
        Two(Folk.Holger, Folk.Liv, "Table by the fire wants two.", "Table by the fire always wants two."),
        Two(Folk.Liv, Folk.Holger, "We are out of the small cups.", "Then they get the big ones.", "~That is how you lost the last inn."),
        Two(Folk.Berit, Folk.Holger, "Who ate the end of the pie?", "What pie?", "~There is pie in your beard."),
        Two(Folk.Holger, Folk.Berit, "What is in it today?", "Yesterday.", "*My favourite."),
        Two(Folk.Berit, Folk.Osvald, "That cheese is walking.", "It is only stretching its legs."),
        Two(Folk.Nils, Folk.Liv, "I lit all of them. All nine!", "*What would we do without you?", "Sit in the dark."),
        Two(Folk.Nils, Folk.Tilde, "Lamps are not dragons.", "That is what a dragon would say."),
        From(Folk.Liv, "Another?", "I should be going.", "~You said that at seven."),
        From(Folk.Liv, "Mind the mole's paw.", "Does he ever wake?", "Once. We moved the house."),
        From(Folk.Holger, "What will it be?", "What have you got?", "Ale, tea, and advice.", "~The ale, then."),
        From(Folk.Berit, "Eat. You look like a rake.", "I had two bowls.", "~Then you are a full rake."),
        // Tilde, small and brave.
        Two(Folk.Tilde, Folk.Signe, "I will guard the door.", "What from?", "*Everybody."),
        Two(Folk.Signe, Folk.Tilde, "Shield up. Higher. Good.", "It is a lid.", "It is a shield when you hold it like that."),
        Two(Folk.Tilde, Folk.Balder, "Were there really dragons?", "One. We were both very tired."),
        Two(Folk.Balder, Folk.Tilde, "Sir Tilde. Report.", "Two ducks. One goose. All dealt with.", "*The realm sleeps soundly."),
        From(Folk.Tilde, "Halt! Who goes there?", "It is still me.", "Pass."),
        From(Folk.Tilde, "I am not small.", "No?", "I am far away."),
        // Ulf, strong.
        Two(Folk.Ulf, Folk.Magnus, "Again?", "My arm is asleep.", "~Mine too. That is why it is fair."),
        Two(Folk.Hjalmar, Folk.Ulf, "You are letting me win.", "I am not. My chick is."),
        From(Folk.Ulf, "Careful. She sleeps.", "Who?", "On my head."),
        From(Folk.Ulf, "I broke a chair today.", "How?", "I said hello to it."),
        // Those who sell.
        Two(Folk.Mikkel, Folk.Torben, "Two coins for the bell.", "Which two?", "~Any two that are friends."),
        Two(Folk.Torben, Folk.Odd, "Heads.", "You did not throw it yet.", "I like to be early."),
        Two(Folk.Yrsa, Folk.Berit, "Only a pinch of the red one.", "How big is a pinch?", "~Whose dinner is it?"),
        Two(Folk.Pernille, Folk.Lone, "They are called sunbursts.", "They are never that yellow.", "*They are when nobody looks."),
        From(Folk.Mikkel, "I have just the thing for you.", "What is it?", "I will know when you have bought it."),
        From(Folk.Osvald, "Smell this.", "...", "*Three years old. Like a daughter to me."),
        From(Folk.Torben, "One of these coins is false.", "Which?", "~That is what makes it exciting."),
        From(Folk.Pernille, "This one is for you.", "*What for?", "It looked at you first."),
        From(Folk.Yrsa, "Red for courage, gold for sleep.", "And orange?", "~Orange is for the soup."),
        // Linnea, who counts.
        Two(Folk.Linnea, Folk.Nils, "How many legs does the donkey have?", "Four.", "*Good. That is what I wrote."),
        Two(Folk.Linnea, Folk.Villads, "Is it a dragon yet?", "It is a newt.", "~Yet."),
        Two(Folk.Agnete, Folk.Linnea, "There is a beetle on your hat.", "It lives there.", "*Good morning, then."),
        From(Folk.Linnea, "Nobody move.", "What is it?", "~It is on the cheese. It has no legs. False alarm."),
        From(Folk.Linnea, "I have counted them all.", "All of what?", "They were different ones yesterday."),
        // Odd and his eye.
        Two(Folk.Odd, Folk.Asta, "You knew I would say that.", "And you knew I would know.", "So who begins?"),
        From(Folk.Odd, "I lost the eye to a swan.", "Yesterday it was a spoon.", "~The swan had the spoon."),
        From(Folk.Odd, "Three stories. Pick one.", "The true one.", "Pick another."),
        // Asta, who sees what comes.
        Two(Folk.Asta, Folk.Villads, "Something will go wrong with it.", "With what?", "The thing you have not told me about.", "~...Oh."),
        From(Folk.Asta, "You will meet somebody tall.", "Taller than Ulf?", "Nobody is taller than Ulf."),
        From(Folk.Asta, "I see a journey.", "Where to?", "~The bar. And back."),
        // Villads, nearly a wizard.
        Two(Folk.Villads, Folk.Kaj, "Magic is only clockwork you cannot see.", "Mine smokes.", "Then you can see it."),
        Two(Folk.Villads, Folk.Agnete, "Which herb makes one invisible?", "Moss.", "Really?", "~If you lie down in it long enough."),
        From(Folk.Villads, "Pick a card.", "This is a beer mat.", "~Is it your beer mat?"),
        From(Folk.Villads, "I failed the exam only once.", "And then?", "They closed the school."),
        // Alma and the stars.
        Two(Folk.Alma, Folk.Freja, "There is a star under the ground.", "Did you see it?", "*It saw me."),
        From(Folk.Alma, "Four thousand and eleven.", "Stars?", "~So far. Do not talk to me, please."),
        // The rest of those who travel.
        Two(Folk.Signe, Folk.Freja, "You should see the other one.", "I did. I bandaged him.", "How is he?", "~He asks after you."),
        Two(Folk.Freja, Folk.Rune, "Hold still.", "It is a scratch.", "It is an arrow, Rune."),
        Two(Folk.Dagny, Folk.Knud, "How deep did you get, old man?", "Deep enough to come back up."),
        Two(Folk.Edda, Folk.Bo, "How do you spell where you were?", "I have no idea.", "~I will write that down."),
        Two(Folk.Edda, Folk.Lone, "Paint what happened.", "Nothing happened.", "*Paint that. Nobody ever does."),
        Two(Folk.Viggo, Folk.Liv, "A letter for you!", "This is from last spring.", "It is spring somewhere."),
        Two(Folk.Viggo, Folk.Edda, "You have post.", "It is my own letter.", "~Then you know what it says."),
        Two(Folk.Ida, Folk.Emil, "Are we lost?", "We are married.", "*That is not what I asked."),
        Two(Folk.Emil, Folk.Ida, "Shall I carry that?", "You are carrying everything.", "~Then it will not notice."),
        Two(Folk.Jonas, Folk.Eske, "What do you think about all day?", "Sheep.", "And at night?", "~I count them."),
        Two(Folk.Nanna, Folk.Gudrun, "Fru Hansen does not care for the soup.", "What does she care for?", "~Being asked."),
        Two(Folk.Nanna, Folk.Knud, "She is only a goose, Knud.", "She looked at me first."),
        Two(Folk.Hjalmar, Folk.Eske, "I swapped coats with a bear.", "Does he like yours?", "~He has not said."),
        From(Folk.Jonas, "I have given up everything.", "Everything?", "~Except supper."),
        From(Folk.Eske, "One of them always strays.", "Which one?", "*The one I like."),
        From(Folk.Hjalmar, "Trees talk, if you wait.", "What do they say?", "Wait."),
        From(Folk.Rune, "I tracked it for three days.", "And?", "It was tracking me."),
        From(Folk.Dagny, "Always take a rope.", "What for?", "You will know by not having it."),
        From(Folk.Kaj, "It does not usually make that sound.", "What sound?", "~Good. Then it is only me."),
        From(Folk.Lone, "Stay like that.", "Like what?", "No. Now it is gone."),
        From(Folk.Mo, "The bees say good evening.", "What do I say back?", "~Slowly. And do not wave."),
        From(Folk.Viggo, "Cannot stay. I am very late.", "You came yesterday.", "~That is how late."),
        From(Folk.Freja, "You should drink more water.", "This is water.", "~That is what Holger told me too."),
        From(Folk.Balder, "In my day the sword was heavier.", "And you?", "Lighter."),

        // About him in the corner. Nobody says it loud.
        new(Folk.None, Folk.None, ["Has he ever said anything?", "Who?", "Do not look."]) { Where = 2 },
        new(Folk.None, Folk.None, ["Nobody ever takes that chair.", "Why not?", "Would you?"]) { Where = 2 },
        new(Folk.None, Folk.None, ["His mug is never empty.", "Who fills it?", "Not me."]) { Where = 2 },
        new(Folk.Liv, Folk.Holger, ["Has he paid?", "He always has.", "When?", "Before you were here."]) { Where = 2 },
        new(Folk.Tilde, Folk.None, ["I am going to ask him his name.", "No, you are not.", "Tomorrow."]) { Where = 2 },

        // What anybody may say.
        Any("Is that rain?", "Down here?", "~One can hope."),
        Any("Have you tried the pie?", "I am on my third.", "And?", "*I will need a fourth to be sure."),
        Any("I should go to bed.", "You are in the way of the fire.", "Then I will stay."),
        Any("What do you do when it is quiet?", "I would not know."),
        Any("My feet hurt.", "Where did you walk from?", "The other side of the room."),
        Any("Do you hear that?", "What?", "Nothing. Is it not lovely?"),
        Any("You have something in your hair.", "What?", "~Hair."),
        Any("Who is that with the scarf?", "Came up from below.", "*Looks like it."),
        Any("They say there is a grove where it always blooms.", "Who says?", "Everybody who got lost there."),
        Any("I heard whales.", "Under the ground?", "They sounded surprised too."),
        Any("There is a temple with a stone that wakes.", "What does it want?", "To sleep, I should think."),
        Any("Fire keeps the moss away.", "Who told you?", "Moss."),
        new(Folk.None, Folk.None, ["He plays well tonight.", "He plays the same as always.", "*That is what I said."]) { Music = 1 },
        new(Folk.None, Folk.None, ["Do you dance?", "Only when asked.", "Would you?", "~No."]) { Music = 1 },
        new(Folk.None, Folk.None, ["It is quiet without the lute.", "He is resting his fingers.", "He has eleven. I counted."]) { Music = 2, From = 19 },
        new(Folk.None, Folk.None, ["Did you sleep well?", "Like the mole.", "~I heard you."]) { From = 6, Until = 11 },
        new(Folk.None, Folk.None, ["Morning.", "Is it?", "It says so on the slate."]) { From = 6, Until = 11 },
        new(Folk.None, Folk.None, ["Is there bread left?", "Berit counts it.", "*I know. That is why I am asking you."]) { From = 6, Until = 12 },
        new(Folk.None, Folk.None, ["The leaves never stop.", "Where do they come from?", "The tree.", "~It ought to be bald by now."]) { Where = 1 },
        new(Folk.None, Folk.None, ["Mind the hens.", "They started it."]) { Where = 1, From = 6, Until = 19 },
        new(Folk.None, Folk.None, ["Put another log on.", "You put another log on.", "~We will freeze, the two of us."]) { Where = 1, From = 17 },
        new(Folk.None, Folk.None, ["One more, and then bed.", "You said that yesterday.", "~And I kept my word."]) { From = 21 },
    ];
}
