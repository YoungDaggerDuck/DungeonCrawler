// A kind of creature: one line of the table in Creatures.cs (engine guide §8.6). It is data only. What every
// creature does is in the simulation's Mobs; what one state does is in that state's file; its picture is in
// the client's art.

namespace Game.Content;

public sealed record CreatureKind
{
    public required ushort Id { get; init; }
    public required string Name { get; init; }
    public required string Title { get; init; }

    /// <summary>
    /// The creature whose figure it wears, by name; "" for its own. A creature of a biome may wear another's
    /// shape with tints of its own (its palette is its own name's, in the client's art).
    /// </summary>
    public string Figure { get; init; } = "";

    /// <summary>What the player is shown of more than one; "" for the title and an s.</summary>
    public string Plural { get; init; } = "";

    /// <summary>A count of this kind in words, for a sentence: "1 mossback", "2 mossbacks".</summary>
    public string Counted(int count) =>
        $"{count} {(count == 1 ? Title : Plural.Length > 0 ? Plural : Title + "s").ToLowerInvariant()}";

    /// <summary>The family of its body, which its sounds go by (BodySounds): "beast" unless it is said.</summary>
    public string Family { get; init; } = "beast";

    public double Health { get; init; } = 30;

    /// <summary>Taken from the harm of what hits it, at three quarters each, never below a quarter of the harm.</summary>
    public double Armour { get; init; }

    /// <summary>The radius of the circle it can be hit in, and half the side of the box its feet are: in tiles.</summary>
    public double Radius { get; init; } = 0.375;

    /// <summary>Art pixels a second when it chases.</summary>
    public double Speed { get; init; } = 44;

    /// <summary>How far it notices what it is hostile to, with a clear line: in tiles.</summary>
    public double Notices { get; init; } = 8;

    /// <summary>The blow it strikes with, by name, and how near its target must be for it to try: in tiles.</summary>
    public string Blow { get; init; } = "";
    public double StrikesWithin { get; init; } = 1.5;

    /// <summary>For one that can do more than one thing when its turn comes (decision 0263): all of them; it picks one that fits. None for one with a single blow or shot.</summary>
    public MoveKind[] Moves { get; init; } = [];

    /// <summary>
    /// For one that calls others to its help (decision 0263; Game.Sim's Mustering): at which shares of its health it does, one after another, and how many come each time. It roars, and whoever stands by is thrown back. None for one that fights alone.
    /// </summary>
    public double[] Musters { get; init; } = [];
    public int[] MustersMany { get; init; } = [];

    /// <summary>How near it comes to whoever it is after before it stops pushing in, in tiles: a bigger one stops sooner, or it would stand on top of them; one that runs at them (decision 0170) wants room for that.</summary>
    public double KeepsOff { get; init; } = 0.6;

    /// <summary>It leaves the fighting to the others of its camp for as long as more than so many of them are on their feet and it is hardly hurt: until then it keeps off, by this manner, and does only what it can do from there (decision 0264). 0 for none.</summary>
    public int LetsOthers { get; init; }
    public MannerKind? Aside { get; init; }

    /// <summary>What is heard as it calls the others (Musters).</summary>
    public string Roars { get; init; } = Cues.GoblinRoars;

    /// <summary>The sound of its laughing at somebody (MannerKind.Jeers).</summary>
    public string Laughs { get; init; } = Cues.GoblinLaughs;

    /// <summary>How it bears itself between its blows (decision 0171, Manners.cs): who it is in a fight.</summary>
    public MannerKind Manner { get; init; } = Manners.None;

    /// <summary>
    /// The shot it looses instead of a blow, by name, and how near its target must be: in tiles. It winds up, looses it and,
    /// while the shot is out, is blind (decision 0114): the bone slime's skull. "" for none.
    /// </summary>
    public string Shoots { get; init; } = "";
    public double ShootsWithin { get; init; } = 6;

    /// <summary>How it goes if it goes by hops (decision 0114); null for one that walks.</summary>
    public HopKind? Hops { get; init; }

    /// <summary>True if it leaves the ground burning where it comes down from a hop (decision 0114).</summary>
    public bool Burns { get; init; }

    /// <summary>
    /// True if, with nothing to go for, it lies still and is taken for something harmless (decision 0114): the puddle slime.
    /// What it notices is then only what comes near.
    /// </summary>
    public bool Hides { get; init; }

    /// <summary>
    /// For one that hides: how long it takes to get up once somebody is near, in seconds, and the sound of that (decision 0170: the stoneback). It can do nothing until it stands. 0 and "" for one that is there at once.
    /// </summary>
    public double Rises { get; init; }
    public string Wakes { get; init; } = "";

    /// <summary>True for one too heavy to be put off its blow by anything (decision 0170), not by a heavy weapon either (BlowKind.Breaks), and not while it gets its breath back: it is hurt as any is, and goes on.</summary>
    public bool Steady { get; init; }

    /// <summary>For one that flies and never flies straight (decision 0256): how far aside it is thrown as it goes, in art pixels a second. 0 for what goes where it means to.</summary>
    public double Flutters { get; init; }

    /// <summary>
    /// True for one of bones (decision 0256): killed, it falls apart where it stands and lies there as a heap of itself for a while (Game.Sim's Heap); and somebody may call it up again. For one that gets up by itself: after how many seconds, for as long as nobody
    /// strikes the heap. 0 for one that lies still.
    /// </summary>
    public bool Heaps { get; init; }
    public double GetsUpAfter { get; init; }

    /// <summary>True for one that calls such heaps up again, one at a time (Game.Sim's Calling); all of them fall with it.</summary>
    public bool CallsUp { get; init; }

    /// <summary>For how long a blow stops it, in seconds: less for one that hardly minds (the dead, decision 0256); 0 for a great one that goes on as if nothing were (decision 0263).</summary>
    public double Reels { get; init; } = 0.3;

    /// <summary>For how long it is seen as it goes down for good, in seconds: longer for one that goes over on its back.</summary>
    public double GoesIn { get; init; } = 0.35;

    /// <summary>True for one that mends its own kind and makes one of them furious (decision 0257; Game.Sim's Helping); and for one with a horn, which calls all of them that are near.</summary>
    public bool Mends { get; init; }

    /// <summary>
    /// For one that is suddenly somewhere else when somebody comes too near (decision 0259; the owner: "Mage goblin can teleport to safety when you get too close"): how near that is, in tiles; 0 for one that walks as everybody does. And how long until it can again, in seconds, from and to.
    /// </summary>
    public double Blinks { get; init; }
    public double BlinksFrom { get; init; } = 4.6;
    public double BlinksTo { get; init; } = 6.2;

    public bool Horn { get; init; }

    /// <summary>True for one with a shield before it: what comes from where it looks does nothing to it, but while it strikes, or has just been knocked silly by something heavy (Mob.Wards).</summary>
    public bool Shielded { get; init; }

    /// <summary>How long it takes at the least from one turn to the next, in seconds: a heavy one can be got round.</summary>
    public double TurnsEvery { get; init; } = 0.25;

    /// <summary>The creature it comes apart into when it is killed, by name, and how many (decision 0114). "" for none.</summary>
    public string Splits { get; init; } = "";
    public int SplitsInto { get; init; } = 2;

    /// <summary>The creature it sheds two of as each quarter of its health is gone, by name (decision 0158): the queen of the petal slimes. "" for none.</summary>
    public string Sheds { get; init; } = "";

    /// <summary>
    /// Of fired clay (decision 0265): what cuts or pricks slides off it, all but a little; something heavy does it harm, and a pick cracks it at a stroke or two (BlowKind.Cracks, Mob.Suffers).
    /// </summary>
    public bool Brittle { get; init; }

    /// <summary>For one that is so many things one on another: each of them goes with its share of its health, from the top, and with the last it is done for (Mob.Pieces). 0: it is one thing.</summary>
    public int Stacked { get; init; }

    /// <summary>
    /// For one that strikes nobody and runs (decision 0265, States/Flee.cs): by stretches of FleeFor seconds at FleeSpeed, with a stop for breath after each, longer each time. And after how many seconds of it nobody has caught, and sees, it is gone for good; 0 for one that lies down again.
    /// </summary>
    public bool Flees { get; init; }
    public double FleesFor { get; init; }

    /// <summary>What is heard as it sets off on a stretch of that.</summary>
    public string Runs { get; init; } = Cues.PotRuns;

    /// <summary>For one that digs (decision 0265, States/Tunnel.cs): through how much rock it hears whoever it is after, in tiles; it comes straight on through earth and stone. 0 for one that goes round.</summary>
    public double Tunnels { get; init; }

    // ---- What grows (decision 0266) ----

    /// <summary>True for one that stands where it grows: it goes nowhere, and nothing moves it.</summary>
    public bool Rooted { get; init; }

    /// <summary>For one whose head is on a vine: how far from its root that gets, in tiles. Its body is its head; where it grows is Mob.Root, and there it goes home to.</summary>
    public double Tether { get; init; }

    /// <summary>True for those that go one behind the other (States/Line.cs). They are after nobody: who comes too near has it coming, and they walk on.</summary>
    public bool Files { get; init; }

    // ---- The spiders, the hare, the cloud (decisions 0268 and 0269) ----

    /// <summary>True for one that waits up under the roof, on a thread: nobody reaches it there. Rises is how long it takes to come down.</summary>
    public bool Hangs { get; init; }

    /// <summary>For one that goes up its thread when it is hurt and comes down somewhere else (States/Climb.cs): down to what share of its health it stays; 0 for one that never does. How long until it can again is BlinksFrom and BlinksTo.</summary>
    public double Climbs { get; init; }

    /// <summary>For one that runs, stops dead, and runs: for what share of the time it runs, so much the faster; 0 for one that goes evenly.</summary>
    public double Scuttles { get; init; }

    /// <summary>How far one that lies in wait sees once it is up, in tiles, if that is farther than it notices at (Company.QuarryOf): whoever woke it does not get rid of it with three steps back.</summary>
    public double Hunts { get; init; } = 5.5;

    /// <summary>For how long it is after somebody it no longer sees, in seconds; 0 for as long as the others are (Chase).</summary>
    public double Forgets { get; init; }

    /// <summary>True for one that runs over water and would rather be on it than on land (States/Skim.cs): it goes round on that, and comes ashore for a bite.</summary>
    public bool Skims { get; init; }

    /// <summary>For one that is off over one's head when it has struck (States/Glide.cs): how far it gets, in tiles; where it comes down it lies a moment, and that is the time to strike it. 0 for one that stays.</summary>
    public double Glides { get; init; }

    /// <summary>For one that rains (Rain.cs): how far about it, in tiles. Fires go out in it. 0 for what is dry.</summary>
    public double Rains { get; init; }

    /// <summary>For one that is a cloak with nobody in it (decision 0274): to be behind somebody (MoveKind.Behind) it falls to the floor and goes along it, under them (States/Sink.cs). How long it takes to fill again is its Rises.</summary>
    public bool Sinks { get; init; }

    /// <summary>What a cloak that goes along the floor leaves behind it there, by a cloud's name ("" for nothing), and the harm it does to whoever it goes under (decision 0275).</summary>
    public string Trails { get; init; } = "";
    public double Stings { get; init; }

    /// <summary>True for a ghost (decision 0274): it goes through rock, and knows through it where somebody is. In rock nothing reaches it, and it strikes nobody.</summary>
    public bool Haunts { get; init; }

    /// <summary>True for one that is after nobody until it has been struck (decision 0274).</summary>
    public bool LetsBe { get; init; }

    /// <summary>True for one of stone (decision 0274): while it lies in wait, and while it is shut up, a fifth of what strikes it gets through; but a pick does to it what a pick does to stone.</summary>
    public bool OfStone { get; init; }

    // ---- Insects and small animals (decision 0270) ----

    /// <summary>True for an insect or another small animal: a critter with a purse of its own (Spawning.Small.cs). Whether a net holds it, and a stroke is the end of it, is Netted.cs's to say, which has others too.</summary>
    public bool Small { get; init; }

    /// <summary>The kind that comes in its place once in so many times (Spawning.GoldenOneIn), by name: the same in gold; "" for none.</summary>
    public string Golden { get; init; } = "";

    /// <summary>For one on small wings (States/Flit.cs): what it goes to and where it settles; and for how long it sits there, in seconds, from and to.</summary>
    public Fancy Fancies { get; init; }
    public double SitsFrom { get; init; } = 2;
    public double SitsTo { get; init; } = 5;

    /// <summary>For one that stands stock still, or shuts itself up, while somebody is near: from how far off, in tiles. 0 for one that minds nobody.</summary>
    public double Curls { get; init; }

    /// <summary>For one that goes its own way and yet not alone: farther than this from the next of its kind, in tiles, and it goes back to it. 0 for one that minds nobody.</summary>
    public double Flocks { get; init; }

    /// <summary>For one that goes upright over ice: after how many seconds of that it slips and falls, as a rule (States/Slip.cs). 0 for one that never does.</summary>
    public double Slips { get; init; }

    /// <summary>For one that hangs where it is and is suddenly elsewhere: for how long it goes, in seconds. 0 for one that ambles.</summary>
    public double Darts { get; init; }

    /// <summary>For a shy one: for how long it gets its breath back between one flight and the next, in seconds.</summary>
    public double Pauses { get; init; }

    /// <summary>For one that calls: how near somebody must be before it is quiet, in tiles (Soundscape.Calls.cs). 0 for one that minds nobody.</summary>
    public double Hushes { get; init; }

    /// <summary>For one that comes to whoever has something to eat in their hand: from how far off, in tiles.</summary>
    public double Begs { get; init; }

    /// <summary>For one that shoots: how long it makes ready, in seconds; 0 for as long as the others do (Attack.Aims).</summary>
    public double AimsFor { get; init; }

    /// <summary>For one with a lantern (decision 0265, Rousing.cs): how far its light falls, in tiles; heaps of bones in it get up again. Struck, it goes out for a while, and they lie down. 0 for one with none.</summary>
    public double Rouses { get; init; }

    /// <summary>The seconds it waits after a blow before the next: somewhere from the first to the second.</summary>
    public double RestsFrom { get; init; } = 1;
    public double RestsTo { get; init; } = 3;

    /// <summary>
    /// The chest of the lands it is, by its line of FoundChests (decision 0212): a chest with legs. It stands there as any chest does until somebody comes near; then it is up and off, by bursts, with a stop for breath after each, and strikes nobody. Taken hold of, or hit so many times, it gives up, sits
    /// down and is a chest from then on. "" for what is no chest.
    /// </summary>
    public string Bolts { get; init; } = "";
    public int GivesUpAfter { get; init; } = 3;

    /// <summary>
    /// A critter (decision 0074): harmless. It never notices, chases or strikes, and nothing strikes it: its side is
    /// hostile to none. It only wanders, keeping to its grounds.
    /// </summary>
    public bool Critter { get; init; }

    /// <summary>True if it flies: its body crosses edges and low things (Body.Crosses), still water and fences.</summary>
    public bool Flies { get; init; }

    /// <summary>The grounds it keeps to, by name: wandering, it turns back where the ground ahead is none of them. None for anywhere.</summary>
    public string[] Keeps { get; init; } = [];

    /// <summary>
    /// For a critter that is shy (decision 0083): how near the player may come, in tiles, before it takes flight; 0 for
    /// one that never does. It then goes straight away from them for FleeFor seconds at FleeSpeed art pixels a second,
    /// which is over a player's walk.
    /// </summary>
    public double Shy { get; init; }
    public double FleeFor { get; init; } = 1.2;
    public double FleeSpeed { get; init; } = 96;

    /// <summary>The chance that a wander is a walk and not a stand: 0.5 if not said, as every creature's was.</summary>
    public double Restless { get; init; } = 0.5;

    /// <summary>The sound it makes of itself now and then, heard by the client's soundscape; "" for none.</summary>
    public string Call { get; init; } = "";

    /// <summary>True for a great foe: whoever fights it sees what is left of it (the client's BossBars, decision 0253).</summary>
    public bool Boss { get; init; }

    /// <summary>The item it leaves when it dies, by name, and how many at most. "" for nothing.</summary>
    public string Drops { get; init; } = "";
    public int DropsUpTo { get; init; } = 1;

    /// <summary>What else it leaves, by name, one time in so many (decision 0216). "" for nothing.</summary>
    public string Also { get; init; } = "";
    public int AlsoOneIn { get; init; } = 1;

    /// <summary>What it leaves now and then that is worth coming for, by name, one time in so many; for certain once it has been in vain twice as often (Spoils.cs, decision 0254). "" for nothing.</summary>
    public string Treasure { get; init; } = "";
    public int TreasureOneIn { get; init; } = 1;

    /// <summary>What it loses now and then without being hurt, by an item's name (Shedding.cs, decision 0282): one time in so many as it takes fright or falls; or, with LosesEvery, about once in so many seconds as it goes along. "" for nothing.</summary>
    public string Loses { get; init; } = "";
    public int LosesOneIn { get; init; } = 1;
    public double LosesEvery { get; init; }

    /// <summary>True for one that is at home in the cold: nothing chills it (ShotKind.Chills, decision 0282).</summary>
    public bool OfTheCold { get; init; }

    /// <summary>For one of light fingers (decision 0216): how many coins at most it takes from the player with a blow; it has them on it until it falls.</summary>
    public int Snatches { get; init; }
}
