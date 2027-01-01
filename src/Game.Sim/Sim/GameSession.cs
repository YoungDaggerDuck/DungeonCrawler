// The session: one world being played (engine guide §8.2). It makes every system, each a class given the
// session, and they reach each other through it. It steps in fixed ticks (§7), and the order of a tick is
// written out in Step, top to bottom: reading that method tells the order of everything.
//
// The simulation never asks about the window, the camera or the zoom, and never reads a key: the client
// writes the player's intents into Input and queues what its interface asks for as orders (Orders), carried
// out at the start of the next tick; tests do the same. What the player should be told is raised as notes
// (Noted), which the interface shows and nothing here reads back. Chance comes from the one random source the
// session is given, so the same world, the same seed and the same intents play out the same every time.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class GameSession
{
    /// <summary>The length of a tick, in seconds. Every number in the content is in seconds, so this is the one constant.</summary>
    public const double Tick = 1.0 / 60;

    public World World { get; }

    /// <summary>The one source of chance in the simulation.</summary>
    public Mulberry32 Random { get; }

    /// <summary>Seconds the simulation has run. Animation reads it.</summary>
    public double Clock { get; private set; }

    /// <summary>How many ticks there have been.</summary>
    public long TickNo { get; private set; }

    /// <summary>The tables of the world: its plan's, or for a world made by hand those given, else the game's.</summary>
    public WorldTables Tables { get; }

    /// <summary>The world's biomes and zones, resolved once: its plan's, or made from Tables for a world made by hand.</summary>
    public BiomeRules Rules { get; }

    /// <summary>How many of every tile each chunk holds, and where its lights are: worked out from the tiles, made first.</summary>
    public Census Census { get; }

    /// <summary>The biome felt at a place, from the census (decision 0060).</summary>
    public Felt Felt { get; }

    /// <summary>The spawn table of the world's tables, resolved (decision 0062).</summary>
    public SpawnRules SpawnRules { get; }

    /// <summary>The spawn director: what comes of itself, by the spawn table, in a band round the player.</summary>
    public Spawning Spawning { get; }

    /// <summary>The growth table of the world's tables, resolved (decision 0065).</summary>
    public GrowthRules GrowthRules { get; }

    /// <summary>Time written down: what changes with time fired when it is due, near or as its chunk comes back.</summary>
    public Growth Growth { get; }

    /// <summary>Moss that lives: it draws back from fire and creeps in again (decision 0121).</summary>
    public Overgrowth Overgrowth { get; }

    /// <summary>The stone that wakes in a temple, and the fight with it (decision 0122).</summary>
    public Waking Waking { get; }

    /// <summary>The whale of a Starwell, while somebody is there (decision 0125).</summary>
    public Starwell Starwell { get; }

    /// <summary>The keepers' house, while somebody is there (decision 0126).</summary>
    public Keepers Keepers { get; }

    /// <summary>The Blushgrove: the old man, the lanterns and all there is to do there (decision 0137).</summary>
    public Blushgrove Blushgrove { get; }

    /// <summary>The Sleepy Mole: who is there, what they do, and all one can do with them (decision 0141).</summary>
    public Tavern Tavern { get; }

    /// <summary>The fight with the Stranger of the Sleepy Mole, while there is one (decision 0149).</summary>
    public Dare Dare { get; }

    /// <summary>Whoever walks with the player for some days (decision 0148).</summary>
    public Company Company { get; }

    /// <summary>The line in the water, and the fish that have been caught (decision 0157).</summary>
    public Angling Angling { get; }

    /// <summary>What people have asked the player to do, one thing after another (decision 0156).</summary>
    public Errands Errands { get; }

    /// <summary>The flowers of the green book, out in the world while they are asked for (decision 0158).</summary>
    public Herbal Herbal { get; }

    /// <summary>What stands out in the world for the player to use because of an errand (decision 0158).</summary>
    public Wild Wild { get; }

    /// <summary>Fish bowls that stand about, and what swims in them (decision 0159).</summary>
    public Bowls Bowls { get; }

    /// <summary>What has been caught with a net (Nets.cs, decision 0270).</summary>
    public Nets Nets { get; }

    /// <summary>What lies along the shore to be found, and what comes of it (decision 0168).</summary>
    public Shore Shore { get; }

    /// <summary>The chests that stand in the world, and what lies in them (decision 0169).</summary>
    public Chests Chests { get; }

    /// <summary>Sleeping in a bed of one's own, and where one wakes (decision 0209); and what is left where the player fell (decision 0210).</summary>
    public Rest Rest { get; }

    /// <summary>What comes of whoever comes to a site (decision 0213).</summary>
    public Sites Sites { get; }

    /// <summary>A mine cart that is moving, and whoever rides in it (decision 0214).</summary>
    public Riding Riding { get; }

    public Packs Packs { get; }

    /// <summary>The hermit, his kettle and his secrets (decision 0215).</summary>
    public Hermit Hermit { get; }

    /// <summary>What the swords do that there is only one of (decision 0238).</summary>
    public Feats Feats { get; }

    /// <summary>What creatures leave that is worth coming for (decision 0254).</summary>
    public Spoils Spoils { get; }

    /// <summary>The raven thieves and their camps (decision 0216).</summary>
    public Camps Camps { get; }

    /// <summary>The slime that ate a chest (decision 0218).</summary>
    public Gulps Gulps { get; }

    /// <summary>The old shell (decision 0229).</summary>
    public OldShells OldShells { get; }

    /// <summary>The drowned room (decision 0228).</summary>
    public Drowned Drowned { get; }

    /// <summary>The way round things, for whoever walks about out there on their own feet (decision 0215).</summary>
    public Wayfinding Wayfinding { get; }

    /// <summary>What the player wears and carries out of the lands' chests does, beside its numbers (decision 0211).</summary>
    public Trinkets Trinkets { get; }

    /// <summary>What comes of the useful things out of the lands' chests: bombs, a straw man, a wren, a bridge, a torn map (decision 0236).</summary>
    public Kit Kit { get; }

    /// <summary>What is being given to the player, and how it is given (decision 0138).</summary>
    public Giving Giving { get; }

    /// <summary>What the player has seen of the world: their map (decision 0155).</summary>
    public Chart Chart { get; }

    public Generation Generation { get; }
    public Keeping Keeping { get; }
    public Player Player { get; }
    public Fighting Fighting { get; }
    public Mobs Mobs { get; }
    public Flight Flight { get; }
    public Fires Fires { get; }

    /// <summary>Spores that hang in the air, and pools of sour sap (decision 0266).</summary>
    public Clouds Clouds { get; }

    /// <summary>What rain does where it falls (decision 0269): it keeps nothing of its own.</summary>
    public Rain Rain { get; }
    public Digging Digging { get; }
    public Building Building { get; }
    public Doors Doors { get; }
    public Drops Drops { get; }
    public Orders Orders { get; }
    public Crafting Crafting { get; }
    public Commands Commands { get; }

    /// <summary>What could be heard: the simulation says it here, and the client's Soundscape listens.</summary>
    public Sounds Sounds { get; }

    /// <summary>The player's intents for the next step. The client's controls write them; so do tests.</summary>
    public PlayerInput Input;

    /// <summary>
    /// Seconds of play still to pass at once, asked for by the console (/time pass): the client runs extra
    /// ticks a frame until none are left, and the player stands still meanwhile. A save holds it.
    /// </summary>
    public double Passing { get; set; }

    /// <summary>Raised for what the player should be told: what they took up, a wall too hard, the console's answers.</summary>
    public event Action<Note>? Noted;

    /// <summary>
    /// A session in a world, with the player standing at a place given in art pixels, where they wake after
    /// dying. With a plan, the world is made from it as the player comes near; without one, the world is as it
    /// was handed in. What is far from the player is put away into the keeper, and brought back from it; with
    /// none given, it is kept in memory (KeptAside). A new game then makes the world round the player
    /// (NewGame); a loaded one puts back what was saved (Game.Saves). The world's tables are its plan's; a world
    /// made by hand is played by the tables given, or the game's.
    /// </summary>
    public GameSession(World world, Mulberry32 random, double startX, double startY, Plan? plan = null, IChunkKeeper? keeper = null,
        WorldTables? tables = null)
    {
        World = world;
        Random = random;
        if (plan != null && tables != null && tables != plan.Tables) throw new ArgumentException("A world made from a plan is played by its plan's tables.", nameof(tables));
        Tables = plan?.Tables ?? tables ?? WorldTables.Game;
        Rules = plan?.Rules ?? new BiomeRules(Tables);
        // The census first, so that it hears every chunk that comes; it counts those a world made by hand holds.
        Census = new Census(world);
        Felt = new Felt(Census, Rules, plan);
        SpawnRules = new SpawnRules(Tables, Rules);
        GrowthRules = new GrowthRules(Tables);
        Player = new Player(this, startX, startY);
        Fighting = new Fighting(this);
        Mobs = new Mobs(this);
        Flight = new Flight(this);
        Fires = new Fires(this);
        Clouds = new Clouds(this);
        Rain = new Rain(this);
        Digging = new Digging(this);
        Building = new Building(this);
        Doors = new Doors(this);
        Drops = new Drops(this);
        // After the census, so that it has counted a chunk before a timer changes a tile of it.
        Growth = new Growth(this);
        Waking = new Waking(this);
        Starwell = new Starwell(this);
        Keepers = new Keepers(this);
        Blushgrove = new Blushgrove(this);
        Tavern = new Tavern(this);
        Dare = new Dare(this);
        Company = new Company(this);
        Giving = new Giving(this);
        Angling = new Angling(this);
        Errands = new Errands(this);
        Herbal = new Herbal(this);
        Wild = new Wild(this);
        Bowls = new Bowls(this);
        Nets = new Nets(this);
        Shore = new Shore(this);
        Chests = new Chests(this);
        Rest = new Rest(this);
        Sites = new Sites(this);
        Riding = new Riding(this);
        Wayfinding = new Wayfinding(this);
        Hermit = new Hermit(this);
        Feats = new Feats(this);
        Spoils = new Spoils(this);
        Camps = new Camps(this);
        Gulps = new Gulps(this);
        Drowned = new Drowned(this);
        OldShells = new OldShells(this);
        Packs = new Packs(this);
        Trinkets = new Trinkets(this);
        Kit = new Kit(this);
        Chart = new Chart(this);
        Overgrowth = new Overgrowth(this);
        Orders = new Orders(this);
        Crafting = new Crafting(this);
        Commands = new Commands(this);
        Spawning = new Spawning(this);
        Sounds = new Sounds(this);
        Keeping = new Keeping(this, keeper ?? new KeptAside());
        Generation = new Generation(this, plan);
    }

    /// <summary>Tells the player something (Noted). Nothing in the simulation hears it.</summary>
    public void Note(in Note note) => Noted?.Invoke(note);

    /// <summary>One tick.</summary>
    public void Step(double dt = Tick)
    {
        Clock += dt;
        TickNo++;

        Generation.Step();   // the world is there before anything happens in it
        Keeping.Step();      // and what is far from the player is put away
        Orders.Step();       // what the interface asked for, before the player acts on what they hold
        Fighting.Gather();   // what can be hit this tick, and where
        PlayerInput input = StillWhilePassing(dt);
        Chart.Step();        // what the player sees from where they stand goes on to their map
        Doors.Step(input);   // what the player walks up to opens before they reach it
        Player.Step(input, dt);
        Camps.Step(dt);      // who is at home in the clearings, before any of them does anything
        Mobs.Step(dt);
        Company.Step(dt);    // whoever walks with the player, if anybody does
        Waking.Step(dt);     // the stone in the temple, if it is awake
        Starwell.Step(dt);   // the whale of a Starwell, if somebody is there
        Keepers.Step(dt);    // the rooms of the keepers' house, likewise
        Blushgrove.Step(input, dt); // and all that is done in the Blushgrove
        Tavern.Step(input, dt); // and everybody at the Sleepy Mole
        Dare.Step(dt);       // the Stranger, if somebody has sat down across from him
        Angling.Step(input, dt); // the line in the water
        Errands.Step();      // what the player has said they will do for somebody
        Herbal.Step(dt);     // the flowers they look for, if they do
        Wild.Step(input);    // and E on whatever stands there for them
        Shore.Step(dt);      // gulls in the air, and what the sea brings
        Chests.Step();       // lids that go up and down, and a chest that was walked away from
        Rest.Step(dt);       // and a player who lies in a bed
        Riding.Step(input, dt); // or rides in a cart
        OldShells.Step(input, dt); // or on a hill that has got up
        Sites.Step(dt);  // warm water heals whoever is in it; and what else there is at a site
        Hermit.Step(dt);     // and the hermit goes about his day
        Gulps.Step(dt);      // and what one has gone too near to
        Drowned.Step(dt);
        Trinkets.Step(dt);   // and what the player wears and carries does by itself
        Kit.Step(dt);        // and what they have thrown, set up or called
        Feats.Step(dt);      // and what a sword of theirs has begun
        Giving.Step(dt);     // what somebody gives the player
        Flight.Step(dt);
        Fires.Step(dt);
        Clouds.Step(dt);
        Rain.Step();
        Digging.Step(dt);
        Drops.Step(dt);
        Growth.Step();       // what is due this tick: what grows and what comes back
        Overgrowth.Step();   // on a beat, moss
        Spawning.Step();     // on a beat, what comes of itself

        Input = Input.Seen(); // a press is acted on once
    }

    // The intents, unless time is passing at once (/time pass): then the player stands still, aiming as they were.
    PlayerInput StillWhilePassing(double dt)
    {
        if (Passing <= 0) return Input;
        // Over once less than half a tick of it is left, as every wait in the simulation is.
        Passing = Passing - dt < dt / 2 ? 0 : Passing - dt;
        return new PlayerInput { AimX = Input.AimX, AimY = Input.AimY };
    }

    /// <summary>
    /// Puts back the clock and the count of ticks, for a session loaded from a save. The rest of what a save
    /// holds goes back through each system (Game.Saves).
    /// </summary>
    public void Resume(double clock, long tickNo)
    {
        (Clock, TickNo) = (clock, tickNo);
        Growth.Resume(tickNo);
    }

    /// <summary>
    /// A number that is the same for two sessions exactly when everything that decides what happens next is
    /// the same: the world and what is put away, the player and what they carry (a lifted stack too), the
    /// creatures, the shots, the fires, the stone that is awake, the whale of a well, the Blushgrove, the tavern, the fight with the Stranger, whoever walks with the player, what is being given and the drops, the struck tiles, the numbers given out, the random source, time
    /// still to pass, and the clock. Orders and intents are input and are not in it. Tests compare
    /// runs by it: played twice, or played straight through against saved, loaded and played on.
    /// </summary>
    public ulong Hash()
    {
        ulong h = World.Hash();
        h = Hashing.Mix(h, Keeping.Keeper.Hash());
        h = Hashing.Player(h, Player.Keep(), Player.Wake);
        foreach (Mob mob in Mobs.All) h = Hashing.Mob(h, mob);
        foreach (Shot shot in Flight.All) h = Hashing.Shot(h, shot);
        h = Fires.Hash(h);
        h = Clouds.Hash(h);
        h = Waking.Mixed(h);
        h = Starwell.Mixed(h);
        h = Keepers.Mixed(h);
        h = Blushgrove.Mixed(h);
        h = Tavern.Mixed(h);
        h = Dare.Mixed(h);
        h = Company.Mixed(h);
        h = Giving.Mixed(h);
        h = Angling.Mixed(h);
        h = Nets.Mixed(h);
        h = Errands.Mixed(h);
        h = Herbal.Mixed(h);
        h = Shore.Mixed(h);
        h = Chests.Mixed(h);
        h = Rest.Mixed(h);
        h = Packs.Mixed(h);
        h = Trinkets.Mixed(h);
        h = Kit.Mixed(h);
        h = Sites.Mixed(h);
        h = Hermit.Mixed(h);
        h = Feats.Mixed(h);
        h = Spoils.Mixed(h);
        h = Camps.Mixed(h);
        h = Gulps.Mixed(h);
        h = Drowned.Mixed(h);
        h = OldShells.Mixed(h);
        h = Riding.Mixed(h);
        foreach (Drop drop in Drops.All) h = Hashing.Drop(h, drop);
        h = Hashing.Mix(h, Digging.Hash());
        h = Hashing.Mix(h, ((ulong)(uint)Mobs.NextId << 32) | (uint)Drops.NextId);
        h = Hashing.Mix(h, (ulong)(uint)Flight.NextId);
        h = Hashing.Mix(h, Random.State);
        h = Hashing.Mix(h, Passing);
        h = Hashing.Mix(h, Clock);
        return Hashing.Mix(h, (ulong)TickNo);
    }
}
