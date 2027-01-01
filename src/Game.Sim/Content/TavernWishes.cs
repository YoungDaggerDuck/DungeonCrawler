// What the people of the tavern ask for on the board by the hearth (decision 0147; the owner, 24 December 2026: "let's discuss interactions, trading UI, quests"): at least one wish for everybody, in their own words. Whatever a note says of the world is so. What each pays is proposed, the owner's to judge.
// A note has room for four short lines. What is said as it is done may begin with a sign of how (TavernExchange.cs).

using static Game.Content.TavernSketch;
using static Game.Content.TavernWishKind;

namespace Game.Content;

public static class TavernWishes
{
    static readonly TavernWish[] all =
    [
        // The house.
        new("berit-mushrooms", Folk.Berit, Bring, "mushroom", 6, 10, 10, "{0} mushrooms", "The brown ones. NOT the blue ones. Last time the Captain sang for two days.", "*Look at these! Sit down. No, sit. You have earned a jug.", "plum-jug"),
        new("berit-moss", Folk.Berit, Bring, "moss", 8, 12, 6, "Moss for the pots", "It scrubs better than anything I can buy. Do not tell my brother what it costs.", "Good and rough. Now, who wants to wash up? Nobody. As always."),
        new("holger-wood", Folk.Holger, Bring, "wood", 14, 20, 7, "Wood for the fire", "It never goes out, and it never says thank you. I do.", "*There. Hear that? That is the fire, saying it after all."),
        new("holger-stone", Folk.Holger, Bring, "stone", 20, 30, 6, "Stone for the step", "The step has sunk again. He turned over in his sleep.", "Flat as a table. Until the next time he turns over."),
        new("liv-blossoms", Folk.Liv, Bring, "blossom", 4, 6, 7, "Something pink", "For the tables. The cat ate the last ones, and then he was sorry on my shoes.", "*Oh! Now it looks as if somebody lives here."),
        new("nils-torches", Folk.Nils, Bring, "torch", 6, 9, 5, "{0} torches", "A row of lights from the door to the well. Then nobody has to be afraid of the well. NOT that I am.", "*Look! LOOK! Now even the well can see!"),
        new("ebbe-bells", Folk.Ebbe, Visit, "blushgrove", 1, 1, 12, "Five bells", "They hang in a garden of pink trees. Go and stand there for me. I must know if I have the wind right.", "*So the wind IS in three! I knew it. I knew it!", Sketch: Bells),

        // Those who live near.
        new("knud-pick", Folk.Knud, Bring, "stone-pick", 1, 1, 10, "A stone pick", "Mine is older than the tunnel it made. I would make one myself, but my hands have retired.", "Good weight. Honest edge. Hm. I will keep it by the bed."),
        new("knud-cinderbacks", Folk.Knud, Slay, "cinderback", 2, 3, 14, "{0} cinderbacks", "They sleep in my old tunnel and snore sparks. Wake them. Firmly.", "Quiet down there? Good. A tunnel ought to be able to hear itself."),
        new("gudrun-wool", Folk.Gudrun, Bring, "wool-ball", 1, 1, 9, "A ball of red wool", "I am one short, and Knud's beard is only half warm. It has to be red. It must match the nose.", "*That is the red! He will say he does not want it. Then he will wear it till spring."),
        new("gudrun-tea", Folk.Gudrun, Bring, "tea-leaves", 3, 5, 8, "Proper tea", "An old man under the pink trees grows it. Take what he lets you, and greet him. We danced once.", "*Did he ask after me? No? Good. He never could hide anything."),
        new("frode-wool", Folk.Frode, Bring, "wool-ball", 1, 1, 9, "Something that rolls", "He is bored. When he is bored he sits on the cards. Please.", "*Look at him. Look at him! He has not run since last autumn.", Sketch: Cat),
        new("frode-slimes", Folk.Frode, Slay, "moss-slime", 2, 4, 8, "{0} moss slimes", "One of them looked at my cat. I do not say that you should. I say that you may.", "He heard it from here. He has not blinked so slowly in weeks. That is his thank you."),
        new("agnete-moss", Folk.Agnete, Bring, "moss", 8, 12, 7, "Moss, roots and all", "Fresh. It should still be a little offended.", "*Oh, it is furious. Perfect."),
        new("agnete-blooms", Folk.Agnete, Bring, "bloom", 5, 8, 6, "Flowers, any colour", "For pressing. I have a book that is too thin.", "Page forty-one, I think. Nothing happens on page forty-one."),
        new("villads-gel", Folk.Villads, Bring, "gel", 6, 9, 9, "{0} lumps of jelly", "For a potion that makes one invisible. Or for soup. It depends on the evening.", "*Splendid! If you do not see me tomorrow, it worked. If you do, it was soup."),
        new("villads-mirror", Folk.Villads, Visit, "keepers", 1, 1, 14, "A house with a mirror", "I may have left a wand there. Or somebody like me did. Go and see if the house is still cross.", "Still cross. Hm. I shall have to write it a letter.", Sketch: Mirror),
        new("birger-boot", Folk.Birger, Bring, "old-boot", 1, 1, 12, "The other boot", "I caught one on Tuesday. A fine boot. Somewhere there is another, and I cannot sleep.", "*It fits! The wrong foot, but it FITS!"),
        new("birger-pond", Folk.Birger, Visit, "pond", 1, 1, 6, "The one that got away", "Go to my pond, stand there, and look sad. He must think I have given up.", "*Did he look? He looked. Now he is careless. Thank you.", Sketch: Fish),
        new("magnus-sea", Folk.Magnus, Visit, "beach", 1, 1, 14, "A sea", "Down HERE. Sand and waves, they say. Go and salute it from me. Heels together, hand to the brow.", "!Waves, you say? ... There is something in my eye. It is the parrot.", "plum-jug", Sketch: Waves),
        new("rosa-boards", Folk.Rosa, Bring, "oak-floor", 10, 14, 8, "Boards to dance on", "The ones by the lute are worn through. That was me. I am not sorry, but I can pay.", "*Listen to that! A floor that answers! Ebbe! EBBE!"),
        new("tilde-slimes", Folk.Tilde, Slay, "moss-slime", 2, 2, 2, "Two slimes", "THEY STARTED IT. I would go myself but I have to be home by eight.", "!Both of them? BOTH? Here. It is my second-best stone. My best one is at home.", "pebble-charm"),
        new("tilde-mossback", Folk.Tilde, Slay, "mossback", 1, 1, 2, "One mossback", "It sat down on my fort. You may tell it who sent you.", "!HA! Did you say my name? Here, you can have my cheese. I was not going to eat it anyway.", "cheese"),

        // Those who travel.
        new("signe-bones", Folk.Signe, Slay, "bone-slime", 2, 3, 16, "{0} bone slimes", "I was paid to clear out an old barrow. Then I was paid to sit here. You see the difficulty.", "*Clean work? I have decided to believe you. Here. That is my half. And their half."),
        new("rune-mossbacks", Folk.Rune, Slay, "mossback", 3, 4, 12, "{0} mossbacks", "They come into the meadows and lie down on the rabbits' doors. I would go. I am watching something.", "Hm. The rabbits say thank you. I am only passing it on."),
        new("dagny-embers", Folk.Dagny, Bring, "ember", 3, 5, 10, "Embers, still warm", "I go down somewhere cold tomorrow. They fit in a pocket if you are quick.", "*Ow. OW. Perfect. Ow."),
        new("dagny-warren", Folk.Dagny, Visit, "warren", 1, 1, 12, "The middle", "There is a knot of old rooms in the ash country. I went in, I came out, and I forgot to look at the middle.", "*So there IS a middle! Then I know where my lunch is.", Sketch: Rooms),
        new("ulf-moss", Folk.Ulf, Bring, "moss", 6, 9, 6, "Moss, very soft", "It is for a bed. A small one. It is not for me.", "*She turned round three times and lay down. That means it is good."),
        new("ulf-puddles", Folk.Ulf, Slay, "puddle-slime", 2, 2, 13, "Two puddle slimes", "One of them frightened her. I went to talk to it. It did not want to talk.", "Are they gone? Good. I will tell her they moved away."),
        new("freja-blooms", Folk.Freja, Bring, "bloom", 6, 9, 6, "Flowers for fever", "Half the house coughs. The other half says it does not. Any colour will do.", "*Good, with stalks. Take this flask along. You look like the half that says it does not.", "tea-flask"),
        new("pernille-blooms", Folk.Pernille, Bring, "bloom", 10, 14, 13, "Flowers, stalks and all", "I sold the last one an hour ago. Since then I have been selling the smell.", "*Oh, they are lovely! Quick, before they find out they are for sale."),
        new("mikkel-gel", Folk.Mikkel, Bring, "gel", 8, 12, 12, "Jelly, by the lump", "Do not ask who buys it. He asked me not to tell you. He sits quite near you.", "*A pleasure. You never saw me. You may see me again tomorrow, though."),
        new("yrsa-well", Folk.Yrsa, Visit, "skywell", 1, 1, 12, "My cup", "I left it by the well in the desert, where one sees the sky. Do not bring it. Just see that it has a view.", "*Still there. Then somebody is at home when I come. Here. ONE at a time.", "red-pepper", 2, Palm),
        new("yrsa-palm", Folk.Yrsa, Bring, "palm-wood", 8, 10, 8, "Palm wood", "My cart has four wheels. Had.", "*It smells of home. I shall be late everywhere again. Thank you."),
        new("bo-temple", Folk.Bo, Visit, "temple", 1, 1, 14, "Which way it faces", "There are three temples. Go to one and see where its door is. Do not wake the stone one. Stand further off. Further.", "*South! Then the map was the right way up. It was I who was not.", Sketch: Face),
        new("bo-forest", Folk.Bo, Visit, "forest", 1, 1, 12, "A path with no end", "I drew a path through a wood and ran out of paper. Walk it, and tell me if it comes out.", "*It does! Then I need more paper, not less path.", Sketch: Woodpath),
        new("torben-embers", Folk.Torben, Bring, "ember", 3, 4, 10, "Something that glows", "Embers. They will be worth more tomorrow. I was told so yesterday as well.", "*Look at them. Like coins that are still thinking about it."),
        new("odd-barrow", Folk.Odd, Visit, "barrow", 1, 1, 11, "My leg", "I left one in an old house under a hill. It was wooden. If somebody is using it, let them.", "*Somebody is? Good. A leg should get about.", Sketch: Hill),
        new("jonas-nothing", Folk.Jonas, Visit, "meadow", 1, 1, 9, "Nothing", "Go to a meadow. Sit down. Do nothing at all. Then come and tell me how it went. I pay well for that.", "*You did it too fast. But you did it. Most people never finish.", Sketch: Grass),
        new("ida-floor", Folk.Ida, Bring, "cherry-wood", 8, 12, 11, "Pink wood", "For our floor! Emil says walls first. He is not reading this. Emil, if you are reading this: hello.", "*It is the right pink! EMIL! Look at our floor! It is in this bag!"),
        new("emil-flower", Folk.Emil, Bring, "blossom", 1, 1, 4, "One flower", "A blossom, the prettiest you see. It is for Ida, for no reason. She says those are the best ones.", "*She will put it in the book with the others. There is one for every day.", Sketch: Heart),
        new("lone-light", Folk.Lone, Visit, "grove", 1, 1, 11, "A question of pink", "When the leaves fall in the pink wood, is it the ground that turns pink, or the air? It matters terribly.", "*The air. The AIR! Of course it is the air. I have been painting the wrong half.", Sketch: Blossoms),
        new("asta-tea", Folk.Asta, Bring, "tea-leaves", 3, 3, 8, "Tea for Thursday", "I will want three leaves of it on Thursday. The cards are quite firm about it.", "On the very day, as I said. What do you mean, it is not Thursday?"),
        new("kaj-pan", Folk.Kaj, Bring, "frying-pan", 1, 1, 48, "A frying pan", "It is for a clock. Do not tell Berit. I had my eye on hers.", "*Listen! It ticks! It also smells of onions. One cannot have everything."),
        new("kaj-embers", Folk.Kaj, Bring, "ember", 4, 5, 13, "{0} embers", "For a kettle that heats itself. The last one did. It has not been seen since.", "*Stand back. No, further. No, the other side of the wall."),
        new("balder-mossbacks", Folk.Balder, Slay, "mossback", 4, 5, 16, "{0} mossbacks", "In my day I would have done it before breakfast. It is after breakfast.", "*Splendidly done. I felt every blow from here. I shall need to sit down."),
        new("edda-whale", Folk.Edda, Visit, "starwell", 1, 1, 16, "Has anybody seen it?", "Nine people have told me of a whale under the stars. Not one of them was there. Go. Look. Come STRAIGHT back.", "*Slower, slower! How big? And a small one? Stop. I need a new pen. I need a new book.", Sketch: Whale),
        new("osvald-cheese", Folk.Osvald, Slay, "petal-slime", 2, 2, 13, "My best cheese", "It rolled off across a meadow. If it is round and jumps at you, it is not my cheese. Do what you must.", "Then that was not it, either. Never mind. Here, take its brothers.", "cheese", 2),
        new("mo-blooms", Folk.Mo, Bring, "bloom", 6, 9, 8, "Breakfast for bees", "They slept badly and will not go out. Any colour. They are not proud.", "*Hear that? That is them with their mouths full."),
        new("viggo-letter", Folk.Viggo, Visit, "blushgrove", 1, 1, 12, "A letter", "For the old man under the pink trees. I was there three times. He gives me tea, and I forget the letter.", "*He gave you tea? And you did NOT forget? How do you DO that?", Sketch: Letter),
        new("alma-stars", Folk.Alma, Visit, "starwell", 1, 1, 15, "One star too few", "There is a pool with stars at its bottom. I counted them, and one is gone. See if it came back.", "*A whale lay in FRONT of it? Seven hundred and four. Oh, I could hug you.", Sketch: Star),
        new("theo-boards", Folk.Theo, Bring, "oak-floor", 8, 8, 6, "Boards to practise on", "Somewhere nobody can see. Eight will do. I only go to the side.", "*Thank you! If you hear a noise behind the stable tonight, it is the donkey."),
        new("hjalmar-cinderbacks", Folk.Hjalmar, Slay, "cinderback", 2, 3, 14, "{0} cinderbacks", "They rub themselves on my trees. Then I have fewer trees.", "The trees stood straighter this morning. I wondered why."),
        new("nanna-egg", Folk.Nanna, Visit, "glade", 1, 1, 5, "An egg", "Fru Hansen laid one in a glade on the way here. She will not say where. Step on nothing round.", "*You did not find it? Then it is well hidden. She is so proud.", "wool-ball", Sketch: Egg),
        new("linnea-hoppers", Folk.Linnea, Bring, "caught-grasshopper", 2, 3, 9, "{0} grasshoppers", "Mine left by the window. I had not opened it yet.", "*Four legs to walk with, two to leave with. Thank you. I shall keep the lid on."),
        new("linnea-glass", Folk.Linnea, Bring, "glass", 2, 3, 9, "{0} panes of glass", "Somebody sat on my best jar. He says he did not. He still clinks.", "*Clear as a pond. I shall put it where nobody sits."),
        new("eske-sheep", Folk.Eske, Visit, "meadow", 1, 1, 8, "Number thirty-two", "She likes grass, and being looked for. If you see nothing at all, that is her. She hides well.", "*Nothing at all? That is her! She is fine, then.", Sketch: Sheep),
    ];

    static readonly IReadOnlyDictionary<string, TavernWish> byName = all.ToDictionary(static w => w.Name);
    static readonly TavernWish[]?[] byWho = [.. Enum.GetValues<Folk>().Select(static who => all.Where(w => w.Who == who).ToArray() is { Length: > 0 } theirs ? theirs : null)];

    public static ReadOnlySpan<TavernWish> All => all;

    /// <summary>A wish by its name; nothing for none.</summary>
    public static TavernWish? Named(string name) => byName.GetValueOrDefault(name);

    /// <summary>All that somebody may ask for.</summary>
    public static ReadOnlySpan<TavernWish> Of(Folk who) => byWho[(int)who];

    static readonly string[] numbers = ["No", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen", "Twenty"];

    /// <summary>What stands at the head of a note that asks for so many.</summary>
    public static string TitleOf(TavernWish wish, int count) => wish.Title.Replace("{0}", numbers[Math.Clamp(count, 0, numbers.Length - 1)]);

    /// <summary>Where a creature lives, for whoever has to look for it.</summary>
    public static string Lives(string creature) => creature switch
    {
        "cinderback" => "In the ash country",
        "bone-slime" => "In the old barrows",
        "petal-slime" => "On the green meadows",
        "puddle-slime" => "In the green caves, lying flat",
        _ => "In the green caves",
    };

    /// <summary>What Holger says who takes something in for one who is not there; and what is said at the bar when there is nothing on the board.</summary>
    public static readonly string[] Kept = ["I will see that they get it. This is what they left for you.", "Leave it with me. They paid before they went, as they should.", "*Good of you. I will put it with their things. Here."];
    public const string Nothing = "Nobody wants anything today. It happens.";

    static TavernWishes()
    {
        // Everything that is asked for is there to be had, everything that is given is something, and nobody has two notes of a name.
        foreach (TavernWish wish in all)
        {
            bool there = wish.Kind switch { Bring => Items.Named(wish.What) != null, Slay => Creatures.Named(wish.What) != null, _ => Structures.Named(wish.What) != null };
            if (!there) throw new InvalidOperationException($"The wish '{wish.Name}' asks for '{wish.What}', which there is none of.");
            if (wish.Gift.Length > 0 && Items.Named(wish.Gift) == null) throw new InvalidOperationException($"The wish '{wish.Name}' gives '{wish.Gift}', which is no item.");
            if (wish.Thanks.IndexOfAny(['*', '~'], 1) >= 0 || wish.Words.IndexOfAny(['*', '~']) >= 0) throw new InvalidOperationException($"The wish '{wish.Name}' has a sign of how it is said where it is not the first of it.");
            if (wish.Least < 1 || wish.Most < wish.Least || wish.Pays < 1 || wish.Most > numbers.Length - 1 && wish.Title.Contains("{0}")) throw new InvalidOperationException($"The wish '{wish.Name}' asks for {wish.Least} to {wish.Most} and pays {wish.Pays}.");
        }
        foreach (FolkKind kind in Folks.All)
            if (kind.Sort != FolkSort.Stranger && byWho[(int)kind.Who] == null) throw new InvalidOperationException($"{kind.Name} wants nothing: there is no wish of theirs.");
    }
}
