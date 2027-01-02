// A kind of item: one line of the table in Items.cs. It is data only. What using it does is in the system
// all of its kind go through (the simulation's Player, Digging and Building); its picture is in the client's art.

namespace Game.Content;

public sealed record ItemKind
{
    /// <summary>True for what shows whoever lies in wait (CreatureKind.Hides) to its wearer: they glint (decision 0265).</summary>
    public bool Uncovers { get; init; }

    /// <summary>The number stacks of this kind are stored as. It may change between versions; the name never does.</summary>
    public required ushort Id { get; init; }

    /// <summary>The name that saves and tables use: lower case, with dashes. It never changes.</summary>
    public required string Name { get; init; }

    /// <summary>What the player is shown.</summary>
    public required string Title { get; init; }

    /// <summary>What the player is shown of more than one; "" for the title and an s.</summary>
    public string Plural { get; init; } = "";

    /// <summary>What the player is shown of so many: the title for one, the plural for more.</summary>
    public string TitleFor(int count) => count == 1 ? Title : Plural.Length > 0 ? Plural : Title + "s";

    /// <summary>A count of this kind in words, for a sentence: "1 torch", "5 torches", "3 stone".</summary>
    public string Counted(int count) => $"{count} {TitleFor(count).ToLowerInvariant()}";

    /// <summary>How many one slot holds.</summary>
    public int Stack { get; init; } = 99;

    /// <summary>For a digging tool: the harm of one strike (engine guide §8.3). 0 for what is not one.</summary>
    public int Harm { get; init; }

    /// <summary>For an axe: the harm of one strike to a tree, and to nothing else (decision 0196). 0 for what is not one.</summary>
    public int Fells { get; init; }

    /// <summary>For a tool: the seconds from one strike to the next.</summary>
    public double Swing { get; init; } = 0.35;

    /// <summary>The tile it places, by name. "" if it places none.</summary>
    public string Places { get; init; } = "";

    /// <summary>The blow it strikes with, by name (Blows.cs). "" if it strikes none.</summary>
    public string Blow { get; init; } = "";

    /// <summary>What it does beside its stroke, if there is only one of it (decision 0238).</summary>
    public Feat Feat { get; init; }

    /// <summary>The shot it looses, by name (Shots.cs). "" if it looses none.</summary>
    public string Shoots { get; init; } = "";

    /// <summary>For a bow that is drawn for as long as the button is held (decision 0247): after how many seconds it is drawn full, and the shot it looses then instead, by name. 0 and "" for what is loosed at once.</summary>
    public double FullAfter { get; init; }
    public string FullShot { get; init; } = "";

    /// <summary>How much Glow one use of it takes (GlowStore, decision 0124). 0 for what takes none.</summary>
    public double Glow { get; init; }

    /// <summary>Where it is worn: the one kind of gear slot it fits. None for what is only carried.</summary>
    public Wear Wear { get; init; }

    /// <summary>Worn, how much it takes off what hits the player (engine guide §8.5: base − 0.75 × armour, never under a quarter).</summary>
    public int Armour { get; init; }

    /// <summary>Worn, how much further the light its wearer carries reaches, in tiles (LightKind.Carried).</summary>
    public double Light { get; init; }

    /// <summary>Worn, how much sooner Glow fills (1: twice as fast), how much faster its wearer walks (0.1: a tenth), and from how many tiles off what lies on the ground comes to them (decision 0138).</summary>
    public double GlowSooner { get; init; }
    public double WalksFaster { get; init; }
    public double Draws { get; init; }

    /// <summary>Worn, whoever goes one way twice, quickly, goes it as ravens (decision 0149; Player.Ravens.cs).</summary>
    public bool Ravens { get; init; }

    /// <summary>Worn, one time in so many what would fell whoever wears it leaves them a heart (decision 0150; Fighting.Land); 0 for never.</summary>
    public int Spares { get; init; }

    /// <summary>The set it is a piece of, by name (WornSets.cs). "" for none.</summary>
    public string Set { get; init; } = "";

    /// <summary>For what is drunk: how much health a use of it gives back. 0 for all else.</summary>
    public double Drinks { get; init; }

    /// <summary>For what gives hearts for good, taken in as it is given: how many. 0 for all else.</summary>
    public int Hearts { get; init; }

    /// <summary>For what is eaten: for how many seconds after a heart comes back now and then, and for how many its eater walks a third faster (decision 0146).</summary>
    public double Feeds { get; init; }
    public double Hurries { get; init; }

    /// <summary>For a good meal: what it does for whoever has eaten it, and for how many seconds (decision 0157).</summary>
    public MealKind Meal { get; init; }
    public double MealFor { get; init; }

    /// <summary>For a draught: what it does to whoever drinks it (Draughts.cs, decision 0236).</summary>
    public Draught Draught { get; init; }

    /// <summary>True for what is itself thrown: each shot (Shoots) takes one of them out of the hand (decision 0236).</summary>
    public bool Throws { get; init; }

    /// <summary>For what is to be held over a fire: the item it is then, by name. "" for all else.</summary>
    public string Grills { get; init; } = "";

    /// <summary>For a fishing rod: how far it throws, in tiles; how much more than a plain line its line holds, as a share; and how much sooner something bites (decision 0157). 0 for all else.</summary>
    public double Rod { get; init; }
    public double RodHolds { get; init; }
    public double RodSooner { get; init; }

    /// <summary>Worn, how much more a fishing line holds, as a share.</summary>
    public double HoldsLine { get; init; }

    /// <summary>For what plays when it is used: the sound of it, by name (Cues). "" for all else.</summary>
    public string Plays { get; init; } = "";

    /// <summary>In hand (a rod) or worn: how much oftener a rare fish bites, as a share (Angling.Luck).</summary>
    public double FishLuck { get; init; }

    /// <summary>For an insect or a small animal: what it is once it is let go, a creature by name (decision 0270). "" for all else.</summary>
    public string Frees { get; init; } = "";

    /// <summary>For one that brings luck in the bag, worn or not: how much oftener what is rare is left, as a share (Spoils.Oftener). One counts, however many there are.</summary>
    public double Lucky { get; init; }

    /// <summary>Worn: how much nearer small animals let one come, as a share of what they would; and how many times as often a golden one comes (decision 0270).</summary>
    public double Calms { get; init; }
    public double Gilds { get; init; }

    /// <summary>For what is tied on to the player's line for good, and goes with the book (decision 0159).</summary>
    public Tackle Tackle { get; init; }

    /// <summary>For what goes with the player's map as it is given, and never into the bag: the green book, and each flower that is pressed in it (decision 0158).</summary>
    public bool Booked { get; init; }

    /// <summary>Worn, how much sooner its wearer can swing again, as a share: a tool or a blade, not what is thrown, drunk or set down (decision 0168).</summary>
    public double SwingsFaster { get; init; }

    /// <summary>How much sooner a bow is ready again, as a share; how much less Glow what one casts takes; how much oftener creatures leave what they leave only now and then (decisions 0268 and 0269).</summary>
    public double BowsSooner { get; init; }
    public double CastsCheaper { get; init; }
    public double Lucks { get; init; }

    /// <summary>True for what has air in it for its wearer's head: still water is waded through, however deep, and what hangs in the air does nothing to them.</summary>
    public bool Breathes { get; init; }

    /// <summary>Worn, one in so many of those its wearer beats drops coins (Fighting.Land); 0 for none.</summary>
    public int Coins { get; init; }

    /// <summary>Worn, it points to the nearest thing on the shore that nobody has found (Shore.Seek, FindKind.Sought): the client shows its needle by the player's feet.</summary>
    public bool Points { get; init; }

    /// <summary>Worn, a jelly floats along beside its wearer, and the light it gives (Light) is its own.</summary>
    public bool Jelly { get; init; }

    /// <summary>Worn, how much health a second comes back to whoever stands in water to the shins.</summary>
    public double MendsInWater { get; init; }

    /// <summary>True for a salve or a bandage: what somebody in old wraps has more of (decision 0284).</summary>
    public bool Medicine { get; init; }

    /// <summary>Worn, how much more whoever trades gives for what is sold to them, as a share.</summary>
    public double SellsFor { get; init; }

    /// <summary>For what calls something as it is used, once a press: "horn", what hunts the player stands still for a while; "gulls", three of them dive at what is pointed at; "chart", the coast round about is drawn on the map, and it is used up (Shore.Calls.cs). "" for all else.</summary>
    public string Calls { get; init; } = "";

    /// <summary>What goes into it for each shot (Shoots), one a time: a sort of thing (LoadFor), or one item by its name; with none left it only clicks (decisions 0168 and 0250). Empty for what needs none.</summary>
    public string Loads { get; init; } = "";

    /// <summary>For what is shot out of something: which sort it is ("arrows", "bullets"), and so what takes it (Loads). It has slots of its own beside the bag (Bag.Purse.cs). Empty for all else.</summary>
    public string LoadFor { get; init; } = "";

    /// <summary>For an arrow: what flies when a bow looses it, by the name of its shot. A bow with a shot of its own (Shoots) makes that of any arrow.</summary>
    public string Flies { get; init; } = "";

    /// <summary>For a bow: how much harm it adds to an arrow's own, and how many times as fast it sends it (Bowshots.cs).</summary>
    public double Pulls { get; init; }
    public double PullsFaster { get; init; } = 1;

    /// <summary>For a bow: how far its arrows go, as a share of how far they go from any other; and what they burst into where they hit somebody, by the name of a shot (decision 0285).</summary>
    public double PullsFar { get; init; } = 1;
    public string PullsInto { get; init; } = "";

    /// <summary>For a hook on a line: how many lines it has, so that the next can be thrown while the first still pulls; and how far it is thrown, in tiles, if farther than a magpie's (decision 0286).</summary>
    public int Lines { get; init; } = 1;
    public double HookFar { get; init; }

    /// <summary>It breaks a lump of ore on the ground in one blow, and digs nothing else (decision 0286).</summary>
    public bool Lumps { get; init; }

    /// <summary>For what is drunk a gulp at a time and filled again: how many gulps are in it (decision 0286). How many of them are gone is the player's (Trinkets.Gulped).</summary>
    public int Gulps { get; init; }

    /// <summary>For how long after it nothing burns or poisons whoever used it, in seconds; what does already is over (decision 0286).</summary>
    public double Clears { get; init; }

    /// <summary>For what loads arrows and is no bow, a crossbow: its own bolt has what the arrow in it has of cold, fire or weight (decision 0285).</summary>
    public bool KeepsLoad { get; init; }

    /// <summary>For a bow that lets go of two arrows for one: how far to either side the other may go, in parts of the way (decision 0284). 0 for a straight one.</summary>
    public double Strays { get; init; }

    /// <summary>For a digging tool: every so-manyth of its strokes that meets something takes what is round it along (decision 0284); and true for a spade, which takes earth and peat three blocks at once and nothing else.</summary>
    public int BurstsEvery { get; init; }
    public bool Spade { get; init; }

    /// <summary>True for what has a needle that points home, and whose use makes home the place where one stands (decision 0205).</summary>
    public bool Homes { get; init; }

    /// <summary>Worn, how much health it gives back now and then once nothing has struck its wearer for a while (Player.SoreFor); 0 for none.</summary>
    public double Mends { get; init; }

    /// <summary>
    /// What a thing out of the lands' chests gives its wearer in plain numbers (decision 0211): how much harder their blades, what they shoot and their wands hit, and how much faster they dig, as shares; how many tiles further they reach to dig
    /// and build; a heart back every so many seconds, always or beside a fire; how much longer they are safe after a hit, as a share; one hit in so many that misses them; that no hit pushes them; and how many things more a chest has in it for them.
    /// </summary>
    public double Melee { get; init; }
    public double Ranged { get; init; }
    public double Magic { get; init; }
    public double DigsFaster { get; init; }
    public double Reaches { get; init; }
    public double HeartEvery { get; init; }
    public double WarmsEvery { get; init; }
    public double SafeLonger { get; init; }
    public int Misses { get; init; }
    public bool Firm { get; init; }
    public int MoreInChests { get; init; }

    /// <summary>And what it does beside them, if it has a trick: worn, or, for what is not, used from the hand.</summary>
    public Trick Trick { get; init; }

    /// <summary>What whoever trades gives for ten of them, in coins (decision 0146); 0 for what nobody buys.</summary>
    public int Worth { get; init; }

    /// <summary>What it is good for, in a few words, for whoever is given it. "" where its title says it.</summary>
    public string Says { get; init; } = "";

    /// <summary>For an offering: the object it is laid on, by the tile's name (decision 0122). "" for all else.</summary>
    public string Offered { get; init; } = "";
}
