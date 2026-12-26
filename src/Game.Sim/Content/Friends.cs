// Who can be hired at the tavern (decision 0148; the owner, 24 December 2026: "some can be paid to follow you and help you in battle for a few days"), a line each: what they cost, how they help, each in a way of their own, and what they say on the way. The numbers are proposed, the owner's to judge.

namespace Game.Content;

public static class Friends
{
    static readonly FriendKind[] all =
    [
        new()
        {
            Who = Folk.Signe, Price = 8, Health = 130, Armour = 6, Blow = "guard-sword", Reach = 1.2, Lands = 0.22, Lasts = 0.46, RestsFrom = 0.35, RestsTo = 0.6, Draws = 1.5,
            Says = "Sword and shield. She stands in front",
            Asked = "Eight coins a day. I stand in front, you stand behind. It is not complicated.",
            Hired = "*Good. I was about to fall asleep with my eyes open.",
            Talks = ["I count doors. Down here there are none, and I still count.", "If I say down, you go down. If I say run, I have said it too late.", "You carry too much stone. I have seen your bag."],
            Comes = ["Stay behind me.", "There. Mine.", "Shield first."], Falls = ["Next.", "Was that all?", "Tidy."], Hurt = ["Behind me. NOW.", "Stop bleeding on my road."], Down = ["I am only resting.", "One moment."], Up = ["Right. Where is it?", "That counts as lunch."],
            Way = ["You walk loud.", "I once guarded a turnip.", "Look left more.", "Quiet. I like it. I do not trust it."],
            Sits = ["Back to the wall. Always.", "Ten minutes. I am counting them."],
            Soon = "One hour left on your coin.", Goes = "Paid and done. You know where I sit.",
        },
        new()
        {
            Who = Folk.Rune, Price = 9, Health = 80, Armour = 2, Shoots = "hunter-arrow", Reach = 7.5, KeepsOff = 3.2, Lands = 0.52, Lasts = 0.78, RestsFrom = 0.5, RestsTo = 0.9, Draws = 0.7,
            Says = "A bow. He shoots from behind you",
            Asked = "Nine a day. I walk behind. I do not talk.",
            Hired = "Hm. After you.",
            Talks = ["This is me talking.", "The arrows have names. Do not ask.", "My mother talked all day. I am saving up."],
            Comes = ["Hold still.", "Two breaths.", "I see it."], Falls = ["Clean.", "Hm."], Hurt = ["Get back.", "Move."], Down = ["Hm. Ow."], Up = ["It will not do that again."],
            Way = ["Something was here this morning.", "Shh.", "Wind from the left.", "Nice stone."],
            Sits = ["Hm. A chair.", "Good corner."],
            Soon = "One hour.", Goes = "*That was loud. I liked it.",
        },
        new()
        {
            Who = Folk.Dagny, Price = 7, Health = 105, Armour = 3, Blow = "miner-pick", Reach = 1.1, Lands = 0.26, Lasts = 0.52, RestsFrom = 0.45, RestsTo = 0.8, Digs = 1.6, Light = 4.4,
            Says = "A pick and a lamp. You dig much faster beside her",
            Asked = "Seven a day, and I go down first. That part is not up for discussion.",
            Hired = "*HA! Give me a second, I only need everything I own.",
            Talks = ["Hit it where it is already cracked. That works on walls, and on Knud.", "With me beside you it goes faster. Stone knows when it is outnumbered.", "I pack for three days and carry for thirty."],
            Comes = ["Ooh, a live one!", "Mind the pick!", "It is in my WAY."], Falls = ["And stay down!", "I did that! Did you see?"], Hurt = ["You are a funny colour. Sit!", "Drink something!"], Down = ["Who put the floor there?"], Up = ["Ha! Still here!"],
            Way = ["Smell that? Deep stone.", "I would dig there. No, THERE.", "Good rock, this. Honest.", "Is that a hole? That is a HOLE!"],
            Sits = ["Budge up! Lamp coming through!", "*My feet are two shovels. AH."],
            Soon = "One more hour! Quick, find something deep!", Goes = "*That was a good hole. The same again soon?",
        },
        new()
        {
            Who = Folk.Ulf, Price = 8, Health = 190, Armour = 3, Blow = "big-fists", Reach = 1.25, Lands = 0.36, Lasts = 0.74, RestsFrom = 0.7, RestsTo = 1.1, Draws = 4,
            Says = "Two fists. Everything goes for him first",
            Asked = "Eight coins. She comes along too. She does not cost extra.",
            Hired = "*Oh! She is so happy. Look how she sits.",
            Talks = ["They always come to me first. I think I look friendly.", "If something falls on us I will hold it up. You go on.", "I do not like the hitting. I like it when it is quiet after."],
            Comes = ["Please do not do that.", "Stand behind me, little one.", "No. Bad."], Falls = ["I am sorry.", "It is asleep now.", "She did not see, did she?"], Hurt = ["Get behind my legs!", "You are hurt! Shall I carry you?"], Down = ["I just sit down a little."], Up = ["She pecked me. I am up."],
            Way = ["She likes it here.", "Careful. A snail.", "Shall I carry something?", "It echoes! Hello!"],
            Sits = ["I sit on the edge. Chairs know me.", "She would like a crumb, if there is one."],
            Soon = "In an hour it is her bedtime.", Goes = "*Thank you for taking us. She will tell the others.",
        },
        new()
        {
            Who = Folk.Freja, Price = 10, Health = 90, Armour = 2, Heals = 10, Reach = 6, KeepsOff = 3.4, Lands = 0.55, Lasts = 1.0, RestsFrom = 4.5, RestsTo = 5.5, Draws = 0.6, Light = 2.6,
            Says = "She does not fight. She heals you, a heart at a time",
            Asked = "Ten a day. I do not fight. I make sure that you can.",
            Hired = "Good. First of all: drink some water.",
            Talks = ["I heal whom I can reach. So do not run off.", "Pain is only your body being talkative.", "I learned it from a bee, an aunt, and a great many mistakes."],
            Comes = ["Carefully, please.", "I am right here.", "Breathe."], Falls = ["Show me your arm.", "Well done. Now sit."], Hurt = ["Hold still!", "I have got you."], Down = ["Healers make poor patients."], Up = ["There. That is how it is done."],
            Way = ["Stand up straighter.", "That one is good for coughs.", "You have not eaten.", "We could rest. Nobody would tell."],
            Sits = ["Good. Resting is half the cure.", "Water first. Then the other thing."],
            Soon = "One more hour. Let us not need it.", Goes = "*All your fingers, and most of your sense. A good day. Now rest.",
        },
        new()
        {
            Who = Folk.Villads, Price = 5, Health = 85, Armour = 1, Shoots = "stray-star", Stray = true, Reach = 6.5, KeepsOff = 2.8, Lands = 0.60, Lasts = 1.0, RestsFrom = 1.0, RestsTo = 1.7, Draws = 0.9,
            Says = "Five spells. He never knows which it will be",
            Asked = "Five coins a day! I cannot promise what will happen. Only THAT it will.",
            Hired = "*Ha! Stand back. Further. This is only me getting up.",
            Talks = ["There are five spells in this staff. I never know whose turn it is.", "If flowers come out, that was the polite one.", "I once turned a slime into two slimes. Easily done."],
            Comes = ["Behold!", "Mind the sleeves!", "By beard and staff!"], Falls = ["I MEANT to do that!", "Write that down, somebody!"], Hurt = ["Hide in my beard!", "You look see-through. That is MY trick."], Down = ["I have seen the stars."], Up = ["And he rises! Tell them that he rose!"],
            Way = ["I sense something. It may be lunch.", "This way! No. Also this way.", "My hat is humming.", "Somewhere near here I was young."],
            Sits = ["*A seat! I was about to conjure one.", "Mind the beard. It needs a chair too."],
            Soon = "One hour! In wizard time that is nothing. In yours it is an hour.", Goes = "*We were magnificent. I shall tell it so. With more dragons.",
        },
    ];

    static readonly FriendKind?[] by = [.. Enum.GetValues<Folk>().Select(static who => all.FirstOrDefault(f => f.Who == who))];

    public static ReadOnlySpan<FriendKind> All => all;

    /// <summary>The line of somebody who can be hired; nothing for anybody else.</summary>
    public static FriendKind? Of(Folk who) => by[(int)who];

    /// <summary>For how many days at the most.</summary>
    public const int MostDays = 3;

    /// <summary>What Villads says of a spell that was none.</summary>
    public static readonly string[] Salutes = ["That was a salute.", "A gift. From me. To it.", "It likes flowers. Good."];

    static Friends()
    {
        foreach (FriendKind friend in all)
        {
            if (friend.Blow.Length > 0 && Blows.Named(friend.Blow) == null) throw new InvalidOperationException($"{friend.Who} strikes with '{friend.Blow}', which is no blow.");
            if (friend.Shoots.Length > 0 && Shots.Named(friend.Shoots) == null) throw new InvalidOperationException($"{friend.Who} shoots '{friend.Shoots}', which is no shot.");
            if (friend.Blow.Length == 0 && friend.Shoots.Length == 0 && friend.Heals <= 0) throw new InvalidOperationException($"{friend.Who} is of no help to anybody.");
            foreach (string[] words in (ReadOnlySpan<string[]>)[friend.Talks, friend.Comes, friend.Falls, friend.Hurt, friend.Down, friend.Up, friend.Way])
                if (words.Length == 0) throw new InvalidOperationException($"{friend.Who} is lost for words.");
        }
    }
}
