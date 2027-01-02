// The one door for the pictures of things. Everything that draws asks here for its pictures, by what the
// thing is, and never paints for itself. What comes in many combinations is painted when first wanted and
// kept by a key of the facts it was painted for (engine guide §6); the painting itself is in the file for its
// subject (ObjectArt, FigureParts).
//
// Terrain is not kept here: ground and walls are painted straight from the world, pixel by pixel, by
// TerrainPainter (Art/Terrain), into the pictures ChunkBaker keeps for each chunk
// (docs/decisions/0013-terrain-from-the-world.md).
//
// Because pictures are only ever reached through here and through TerrainPainter, where one comes from is
// the art layer's business alone. Every picture is painted in code today. If the owner ever allows a drawn
// file to stand in for one, this is where that would change (docs/decisions/0009-one-door-for-art.md).
//
// The library belongs to the window and holds only what can be painted again, so it can be thrown away whole.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Sim;

namespace Game.Art;

public sealed partial class ArtLibrary
{
    readonly Dictionary<(ushort Kind, int Frame), Picture> objects = [];
    readonly Dictionary<(int Frame, int Lean), PixelCanvas> carried = [];
    readonly Dictionary<(ushort Item, int Way, bool Mirrored), PixelCanvas?> tools = [];
    readonly Dictionary<(ushort Item, bool Toward, int Place), PixelCanvas?> chops = [];
    readonly Dictionary<ushort, PixelCanvas> items = [];
    readonly Dictionary<(ushort Kind, Facing Facing, bool Mirrored, int Frame), Picture> creatures = [];
    readonly Dictionary<PixelCanvas, PixelCanvas> flashes = [];
    readonly Dictionary<(PixelCanvas Of, Rgba To, double Share), PixelCanvas> tinted = [];
    readonly Dictionary<(ushort Kind, Facing Facing, bool Mirrored, SlimePose Pose, SlimeMood Mood, int Tick), Picture> slimes = [];
    readonly Dictionary<(ushort Kind, SlimePose Pose, int Tick), Picture> fronts = [];
    readonly Dictionary<(string What, ushort Kind, int Number), Picture> strewn = [];
    readonly Dictionary<(int Metal, int Way), PixelCanvas> arrows = [];
    readonly Dictionary<(ushort Item, int Way, BowString String), PixelCanvas> bows = [];
    readonly Dictionary<string, PixelCanvas> marks = [];
    readonly Dictionary<int, PixelCanvas> targetMarks = [];
    readonly Dictionary<(int Width, int Height, Rgba Tone), PixelCanvas> shadows = [];
    readonly Dictionary<(int Radius, Rgba Colour), PixelCanvas> halos = [];
    readonly Dictionary<(int Wide, int High, Rgba Colour), PixelCanvas> pools = [];
    PixelCanvas? mote;
    readonly PixelCanvas[] petals = [.. Enumerable.Range(0, ObjectArt.PetalLooks).Select(ObjectArt.Petal)];
    readonly Dictionary<(int Length, int Width, Rgba Colour), PixelCanvas> rays = [];
    readonly Dictionary<InterfacePicture, PixelCanvas> interfacePictures = [];

    readonly Dictionary<(ushort Ground, byte State), PixelCanvas?> slabLights = [];
    readonly Dictionary<(int, int, int), Picture> stones = [];

    /// <summary>How many pictures have been painted so far: tests watch it to see that nothing is painted twice.</summary>
    public int Painted { get; private set; }

    /// <summary>An object, by the number of its picture: its design, mirroring and frame (ObjectArt.PictureAt).</summary>
    public Picture Object(ushort kind, int frame = 0)
    {
        frame %= ObjectArt.Pictures(kind);
        if (!objects.TryGetValue((kind, frame), out Picture? picture))
        {
            objects[(kind, frame)] = picture = ObjectArt.Paint(kind, frame);
            Painted++;
        }
        return picture;
    }

    // What a polished floor shows of a picture, in marble and in deeprock, for as long as there is the picture.
    readonly System.Runtime.CompilerServices.ConditionalWeakTable<PixelCanvas, FloorMirrors> mirrors = [];

    // Of a picture, by which floor it is seen in (WorldRenderer.Polish.cs).
    sealed class FloorMirrors
    {
        public readonly (bool Made, Mirror? Of)[] In = new (bool, Mirror?)[4];
    }

    /// <summary>What a polished floor shows of a picture (Mirror.cs), made once: in marble, or in deeprock. Nothing for a picture with nothing in it.</summary>
    public Mirror? Mirrored(PixelCanvas picture, int polish)
    {
        if (!mirrors.TryGetValue(picture, out FloorMirrors? all)) mirrors.Add(picture, all = new FloorMirrors());
        ref (bool Made, Mirror? Of) mirror = ref all.In[polish];
        if (!mirror.Made) mirror = (true, Mirror.Of(picture, polish));
        return mirror.Of;
    }

    /// <summary>What can shine in a tile of the temple's floor, white, for the renderer to tint (TerrainPainter.SlabLight); nothing for any other ground.</summary>
    public PixelCanvas? SlabLight(ushort ground, byte state)
    {
        if (!slabLights.TryGetValue((ground, state), out PixelCanvas? picture))
        {
            slabLights[(ground, state)] = picture = Terrain.TerrainPainter.SlabLight(ground, state);
            Painted++;
        }
        return picture;
    }

    /// <summary>The waking stone with one of its faces, so many rows of it down in the floor (StoneArt.cs).</summary>
    public Picture Stone(StoneFace face, int down) => Kept(stones, (0, (int)face, down), static k => StoneArt.Stone((StoneFace)k.Item2, k.Item3));

    /// <summary>One of its hands, by its cuff and whether its sign burns.</summary>
    public Picture StoneHand(int hand, int cuff, bool burns) => Kept(stones, (1, hand * 3 + cuff, burns ? 1 : 0), static k => StoneArt.Hand(k.Item2 / 3, k.Item2 % 3, k.Item3 != 0));

    /// <summary>A block of the floor so far up, with one of the four signs on it.</summary>
    public Picture FloorBlock(int sign, int high) => Kept(stones, (2, sign & 3, high), static k => StoneArt.Block(k.Item2, k.Item3));

    Picture Kept(Dictionary<(int, int, int), Picture> kept, (int, int, int) key, Func<(int, int, int), Picture> paint)
    {
        if (!kept.TryGetValue(key, out Picture? picture))
        {
            kept[key] = picture = paint(key);
            Painted++;
        }
        return picture;
    }

    // The player in what they wear, made when they are first wanted (Wardrobe.cs).
    Wardrobe Wardrobe => wardrobe ??= new Wardrobe();
    Wardrobe? wardrobe;

    // Counts what the wardrobe has made since `before`, and lets go of what was made from an outfit that it no longer keeps.
    void Counted(int before)
    {
        if (Wardrobe.Made == before) return;
        Painted += Wardrobe.Made - before;
        if (!Wardrobe.LetGo) return;
        Wardrobe.LetGo = false;
        flashes.Clear();
        tinted.Clear();
        wading.Clear();
    }

    /// <summary>The player's parts (FigureParts.cs).</summary>
    public FigureParts Figures => Wardrobe.Parts;

    /// <summary>The player as they are dressed, facing a way and doing something; their legs may do another thing (striking as they walk), and a step lifts what is over them so many pixels.</summary>
    public Picture Figure(FigureLook look, Heading heading, FigurePose pose = FigurePose.Stand, FigurePose? legs = null, int up = 0)
    {
        int before = Wardrobe.Made;
        Picture picture = Wardrobe.Figure(look, heading, pose, legs ?? pose, up);
        Counted(before);
        return picture;
    }

    /// <summary>Their hand that holds something, to be laid over what it holds; nothing if it is not seen.</summary>
    public Picture? Fist(FigureLook look, Heading heading, FigurePose pose, FigurePose? legs = null, int up = 0)
    {
        int before = Wardrobe.Made;
        Picture? picture = Wardrobe.Fist(look, heading, pose, legs ?? pose, up);
        Counted(before);
        return picture;
    }

    /// <summary>What is seen of a tool that is behind them, its top left so far from their feet: all of it but what they hide.</summary>
    public PixelCanvas Behind(FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up, PixelCanvas tool, int left, int top)
    {
        int before = Wardrobe.Made;
        PixelCanvas picture = Wardrobe.Behind(look, heading, pose, legs, up, tool, left, top);
        Counted(before);
        return picture;
    }

    /// <summary>The player with a torch held up, standing or walking, and what the flame's light does to them (FigureArt.Bearing).</summary>
    public Picture Bearing(FigureLook look, Heading heading, FigurePose legs = FigurePose.Bear, int up = 0)
    {
        int before = Wardrobe.Made;
        Picture picture = Wardrobe.Bearing(look, heading, legs, up);
        Counted(before);
        return picture;
    }

    // What has settled on anybody: its pictures, and the map of each creature's back by the picture of it standing (decision 0178).
    readonly SettleArt settled = new();
    readonly Dictionary<PixelCanvas, SettleMap?> maps = [];
    readonly Dictionary<PixelCanvas, (int X, int Y)> moved = [];
    readonly SettleField moment = new();

    /// <summary>Where things settle on the player in what they wear, seen from one side.</summary>
    public SettleMap SettlesOn(FigureLook look, Heading heading) => Wardrobe.Map(look, heading);

    /// <summary>So much of a kind (from 1 to SettleArt.Levels) lying on the player in a moment: a picture to be laid over theirs, its feet at SettleField.FeetX and FeetY.</summary>
    public PixelCanvas Settled(FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up, SettleKind kind, int level)
    {
        SettleMap map = Wardrobe.Map(look, heading);
        var key = new SettleArt.Key(map, (int)pose | (int)legs << 8 | up << 16, kind.Number, level);
        return settled.Find(key) ?? settled.Paint(key, map, kind, Wardrobe.Moment(look, heading, pose, legs, up));
    }

    /// <summary>Where things settle on somebody of whom there is nothing but a picture, by that of them standing; null for one too large for anything to settle on.</summary>
    public SettleMap? SettlesOn(in Seen standing)
    {
        if (!maps.TryGetValue(standing.Colour, out SettleMap? map)) maps[standing.Colour] = map = moment.Read(standing) ? new SettleMap(moment) : null;
        return map;
    }

    /// <summary>The same on somebody of whom there is nothing but a picture, by the picture of them standing; null for one too large for anything to settle on.</summary>
    public PixelCanvas? Settled(in Seen standing, in Seen now, SettleKind kind, int level)
    {
        if (SettlesOn(standing) is not { } map) return null;
        var key = new SettleArt.Key(now.Colour, 0, kind.Number, level);
        if (settled.Find(key) is { } kept) return kept;
        if (!moment.Read(now)) return null;
        if (!moved.TryGetValue(now.Colour, out (int X, int Y) by)) moved[now.Colour] = by = SettleMap.Moved(standing, now);
        (moment.AnchorX, moment.AnchorY) = by;
        return settled.Paint(key, map, kind, moment);
    }

    /// <summary>The flame of a torch in a hand, at a frame, its tip blown so many pixels aside.</summary>
    public PixelCanvas CarriedFlame(int frame, int lean)
    {
        if (!carried.TryGetValue((frame, lean), out PixelCanvas? picture))
        {
            carried[(frame, lean)] = picture = FigureArt.Flame(frame, lean);
            Painted++;
        }
        return picture;
    }

    /// <summary>A tool in a hand, turned to point one of so many ways round (ToolArt.Turned), or null for what is no tool.</summary>
    public PixelCanvas? Tool(ushort item, int way, bool mirrored = false)
    {
        if (!tools.TryGetValue((item, way, mirrored), out PixelCanvas? picture))
        {
            picture = !mirrored ? ToolArt.Turned(item, way) : Tool(item, (3 * ToolArt.Ways / 2 - way) % ToolArt.Ways) is { } plain ? Sprites.Mirrored(plain) : null;
            tools[(item, way, mirrored)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>What flies from the swords there is only one of, and what they call up.</summary>
    public RelicPictures Relics => relics ??= new RelicPictures();
    RelicPictures? relics;

    /// <summary>The five things that shoot which there is only one of: held, and what flies from them (decision 0247).</summary>
    public ShooterPictures Shooters => shooters ??= new ShooterPictures();
    ShooterPictures? shooters;

    /// <summary>A bow in use, pointing a way, its string as it is just then (ToolArt.Bow).</summary>
    public PixelCanvas Bow(ushort item, int way, BowString is_)
    {
        if (!bows.TryGetValue((item, way, is_), out PixelCanvas? picture))
        {
            bows[(item, way, is_)] = picture = ToolArt.Bow(item, way, is_);
            Painted++;
        }
        return picture;
    }

    /// <summary>A pick over the head, at one of its five places (ToolArt.Chopped), or null for what is no pick.</summary>
    public PixelCanvas? Chop(ushort item, bool toward, int place)
    {
        if (!chops.TryGetValue((item, toward, place), out PixelCanvas? picture))
        {
            chops[(item, toward, place)] = picture = ToolArt.Chopped(item, toward, place);
            Painted++;
        }
        return picture;
    }

    /// <summary>Which of sixteen ways the needle of every compass points just now, 0 up and on clockwise: the way home (decision 0205). Whoever draws the interface says so each frame.</summary>
    public int Needle { get; set; }
    readonly PixelCanvas?[] needles = new PixelCanvas?[16];

    /// <summary>An item: in a slot of the hotbar, or lying on the ground.</summary>
    public PixelCanvas Item(ushort item)
    {
        if (item == Items.Compass) return needles[Needle & 15] ??= ItemArt.Pointing(Needle & 15);
        if (!items.TryGetValue(item, out PixelCanvas? picture))
        {
            items[item] = picture = Items.Of(item).Frees.Length > 0 ? Netted(Creatures.Named(Items.Of(item).Frees)!.Id) : ItemArt.Paint(item);
            Painted++;
        }
        return picture;
    }

    // An insect or a small animal in the bag is its own picture (decision 0270).
    PixelCanvas Netted(ushort kind)
    {
        if (!Creatures.IsSmall(kind)) return Creature(kind, Facing.Side).Colour;
        (Heading way, FoePose pose) = NetArt.InTheBag(kind);
        return Foe(kind).Of(way, pose).Colour;
    }

    /// <summary>An item as large as a card shows it: a picture of its own where there is one, else its small one twice as large (`times`).</summary>
    public PixelCanvas Large(ushort item, out int times)
    {
        if (!large.TryGetValue(item, out PixelCanvas? picture))
        {
            large[item] = picture = FishArt.Item(item, true) ?? FlowerArt.Item(item, true) ?? ItemArt.Large(item);
            Painted++;
        }
        times = picture == null ? 2 : 1;
        return picture ?? Item(item);
    }
    readonly Dictionary<ushort, PixelCanvas?> large = [];

    /// <summary>The Stranger risen, and his ravens (StrangerPictures.cs); his feathers, in the turn they fly; and small ones that come down.</summary>
    public StrangerPictures Stranger => stranger ??= new StrangerPictures();
    StrangerPictures? stranger;
    /// <summary>A bee, four pixels of it, flying to the east or the west, its wings up or down (decision 0213).</summary>
    /// <summary>A mine cart on its way, by which way it stands (ObjectArt.Mine.cs).</summary>
    public Picture Cart(int yaw) => carts[yaw & 7] ??= ObjectArt.CartAt(yaw);
    readonly Picture?[] carts = new Picture?[8];

    public PixelCanvas Bee(bool east, int beat) => bees[(east ? 0 : 2) + (beat & 1)] ??= BeeArt.Of(east, beat & 1);
    readonly PixelCanvas?[] bees = new PixelCanvas?[4];

    public PixelCanvas Quill(int turn) => quills[turn & QuillArt.Turns - 1] ??= QuillArt.Of(turn & QuillArt.Turns - 1);
    public PixelCanvas DarkQuill(int turn) => darkQuills[turn & QuillArt.Turns - 1] ??= QuillArt.Of(turn & QuillArt.Turns - 1, QuillArt.Dark);
    readonly PixelCanvas?[] quills = new PixelCanvas?[QuillArt.Turns], darkQuills = new PixelCanvas?[QuillArt.Turns];
    /// <summary>A trident on its way, in so many turns; and one that stands in the ground (ForkArt.cs).</summary>
    public PixelCanvas Fork(int turn) => forks[turn & ForkArt.Turns - 1] ??= ForkArt.Of(turn & ForkArt.Turns - 1);
    public PixelCanvas StuckFork(bool fromLeft) => stuckForks[fromLeft ? 1 : 0] ??= ForkArt.Stuck(fromLeft);
    readonly PixelCanvas?[] forks = new PixelCanvas?[ForkArt.Turns], stuckForks = new PixelCanvas?[2];
    public PixelCanvas SmallQuill(int turn) => smallQuills[turn & 3] ??= QuillArt.Small(turn & 3);
    readonly PixelCanvas?[] smallQuills = new PixelCanvas?[4];

    /// <summary>What his second form leaves in the hall (KingArt.cs).</summary>
    public KingArt King => king ??= new KingArt();
    KingArt? king;

    /// <summary>What stands at the head of a great foe's bar: its face on a round of brass (BossArt.cs).</summary>
    public PixelCanvas Boss(BossLook look) => bosses[(int)look] ??= BossArt.Paint(look);
    readonly PixelCanvas?[] bosses = new PixelCanvas?[Enum.GetValues<BossLook>().Length];

    /// <summary>A pair of eyes in the dark under a table (EyesArt.cs).</summary>
    public PixelCanvas Eyes(int looks) => eyes[looks & 3] ??= EyesArt.Of(looks & 3);
    readonly PixelCanvas?[] eyes = new PixelCanvas?[4];

    /// <summary>Something that stands and has a flame, as it is when the flame burns blue (ColdArt.cs).</summary>
    public Picture Cold(ushort kind, int frame)
    {
        if (!colds.TryGetValue((kind, frame), out Picture? picture)) colds[(kind, frame)] = picture = ColdArt.Of(Object(kind, frame));
        return picture;
    }
    readonly Dictionary<(ushort, int), Picture> colds = [];

    /// <summary>What the accessories show of themselves (Scene.Trinkets.cs).</summary>
    public Picture[] Canaries => canaries ??= [.. PropDrawings.Canaries.Select(static d => new Picture(d.Colour(), d.OriginX, d.OriginY))];
    public Picture[] SongNotes => songNotes ??= [.. PropDrawings.SongNotes.Select(static d => new Picture(d.Colour(), d.OriginX, d.OriginY))];
    public Picture[] GreyFeathers => greyFeathers ??= [.. PropDrawings.GreyFeathers.Select(static d => new Picture(d.Colour(), d.OriginX, d.OriginY))];
    public Picture[] HookHeads => hookHeads ??= [.. PropDrawings.HookHeads.Select(static d => new Picture(d.Colour(), d.OriginX, d.OriginY))];
    Picture[]? canaries, songNotes, greyFeathers, hookHeads;

    // The useful things out of the lands' chests, in the air, in the hand and on the ground (Scene.Kit.cs, decision 0236).
    static Picture[] Drawn(Drawing[] drawings) => [.. drawings.Select(static d => new Picture(d.Colour(), d.OriginX, d.OriginY, d.Shining()))];
    public Picture[] ThrownSticks => thrownSticks ??= Drawn(PropDrawings.ThrownSticks);
    public Picture[] ThrownKnives => thrownKnives ??= Drawn(PropDrawings.ThrownKnives);
    public Picture[] LeafWands => leafWands ??= Drawn(PropDrawings.LeafWands);
    public Picture[] Slings => slings ??= Drawn(PropDrawings.Slings);

    /// <summary>What is thrown and shot out of the far lands' chests (decision 0283).</summary>
    public FarFindArt FarFinds => farFinds ??= new FarFindArt();
    FarFindArt? farFinds;

    /// <summary>What of the useful things for iron and steel is seen in the hand or on a line (decision 0286).</summary>
    public AidArt Aids => aids ??= new AidArt();
    AidArt? aids;

    /// <summary>What is drunk, eaten or bound on, small, in the hand that takes it (decision 0286).</summary>
    public SipArt Sips => sips ??= new SipArt(Item);
    SipArt? sips;

    /// <summary>What the arms for every way of fighting throw and shoot (decision 0285).</summary>
    public ArsenalArt Arsenal => arsenal ??= new ArsenalArt();
    ArsenalArt? arsenal;

    /// <summary>What is thrown and shot of the rare things creatures leave (decision 0284).</summary>
    public RareArt Rares => rares ??= new RareArt();
    RareArt? rares;

    /// <summary>A picture of somebody as a statue of themselves (decision 0284): made once for each, and no more than a handful are kept, for a statue does not move.</summary>
    public PixelCanvas OfStone(PixelCanvas of)
    {
        if (ofStone.TryGetValue(of, out PixelCanvas? picture)) return picture;
        if (ofStone.Count >= 24) ofStone.Clear();
        ofStone[of] = picture = RareArt.OfStone(of);
        Painted++;
        return picture;
    }
    readonly Dictionary<PixelCanvas, PixelCanvas> ofStone = [];
    public Picture[] Pebbles => pebbles ??= Drawn(PropDrawings.Pebbles);
    public Picture[] LeafShots => leafShots ??= Drawn(PropDrawings.LeafShots);
    public Picture[] LeafBursts => leafBursts ??= Drawn(PropDrawings.LeafBursts);
    public Picture[] LeafBlasts => leafBlasts ??= Drawn(PropDrawings.LeafBlasts);
    public Picture[] LeafBits => leafBits ??= Drawn(PropDrawings.LeafBits);
    public Picture[] Bombs => bombs ??= Drawn(PropDrawings.Bombs);
    public Picture[] FireJars => fireJars ??= Drawn(PropDrawings.FireJars);
    public Picture[] ThrownBerries => thrownBerries ??= Drawn(PropDrawings.ThrownBerries);
    public Picture[] StrawMen => strawMen ??= Drawn(PropDrawings.StrawMen);
    public Picture[] BridgeTiles => bridgeTiles ??= Drawn(PropDrawings.BridgeTiles);
    public Picture[] BridgeRollsAcross => bridgeRollsAcross ??= Drawn(PropDrawings.BridgeRollsAcross);
    public Picture[] BridgeRollsDown => bridgeRollsDown ??= Drawn(PropDrawings.BridgeRollsDown);
    Picture[]? thrownSticks, thrownKnives, leafWands, slings, pebbles, leafShots, leafBursts, leafBlasts, leafBits, bombs, fireJars, thrownBerries, strawMen, bridgeTiles, bridgeRollsAcross, bridgeRollsDown;

    /// <summary>What a bomb is as it goes off, one after another: white, fire, red, smoke.</summary>
    public AirArt BlastWhites => blastWhites ??= new AirArt(new Rgba(255, 248, 220));
    public AirArt BlastFires => blastFires ??= new AirArt(new Rgba(255, 178, 74));
    public AirArt BlastEmbers => blastEmbers ??= new AirArt(new Rgba(196, 74, 38));
    public AirArt BlastSmokes => blastSmokes ??= new AirArt(new Rgba(92, 86, 104));
    public AirArt BlastSoot => blastSoot ??= new AirArt(new Rgba(30, 24, 30));
    AirArt? blastWhites, blastFires, blastEmbers, blastSmokes, blastSoot;

    /// <summary>The old shell from its four sides (OldShellPictures.cs).</summary>
    public OldShellPictures OldShell => oldShell ??= new OldShellPictures();
    OldShellPictures? oldShell;

    /// <summary>What of the drowned room is no tile's: the stone out of its drain, weed, a chain (DrownedPictures.cs).</summary>
    public DrownedPictures Drowned => drowned ??= new DrownedPictures();
    DrownedPictures? drowned;

    /// <summary>One of those out in the world who are no beasts (WildFolkPictures.cs).</summary>
    public WildFolkPictures Wild(WildFolk who) => wild[(int)who] ??= new WildFolkPictures(who);
    readonly WildFolkPictures?[] wild = new WildFolkPictures?[Enum.GetValues<WildFolk>().Length];

    /// <summary>The slime that ate a chest, and what is in it (GulpPictures.cs).</summary>
    public GulpPictures Gulp => gulp ??= new GulpPictures();
    GulpPictures? gulp;

    /// <summary>One of those who can be hired, in a fight (FriendPictures.cs).</summary>
    public FriendPictures Friend(Folk who) => friends[(int)who] ??= new FriendPictures(who);
    readonly FriendPictures?[] friends = new FriendPictures?[Enum.GetValues<Folk>().Length];

    /// <summary>One of the enemies of the wide world, in all it does (FoePictures.cs, decision 0256); called up by a hexer it has another light in its eyes.</summary>
    public FoePictures Foe(ushort kind, bool called = false) => (called ? calledUp : foes)[kind] ??= new FoePictures(Creatures.Of(kind) is { Figure.Length: > 0 } other ? other.Figure : Creatures.Of(kind).Name, called);
    readonly FoePictures?[] foes = new FoePictures?[Creatures.All.Length], calledUp = new FoePictures?[Creatures.All.Length];

    /// <summary>What belongs to one of them and is drawn apart from it, by the name of its drawings: a snapper's head on its vine, a stump's roots, a rootling's leaves (decision 0266).</summary>
    public FoePictures FoeCalled(string name) => apart[Array.IndexOf(Apart, name)] ??= new FoePictures(name);
    readonly FoePictures?[] apart = new FoePictures?[Apart.Length];

    /// <summary>The names of those.</summary>
    public static readonly string[] Apart = ["snapper-head", "stump-root", "leaf-hat", "pile-of-two", "pile-of-one", "bone-hand", "big-jar"];

    /// <summary>A hexer's light in the air, or a witch's green one, in one of three pictures of it; and a hot coal, in one of four (FoeArt.cs).</summary>
    public Picture Hex(int frame, bool green = false) => hexes[frame % FoeArt.HexFrames + (green ? FoeArt.HexFrames : 0)] ??= FoeArt.Hex(frame % FoeArt.HexFrames, green);
    public Picture Coal(int frame) => coals[frame % FoeArt.CoalFrames] ??= FoeArt.Coal(frame % FoeArt.CoalFrames);
    readonly Picture?[] hexes = new Picture?[2 * FoeArt.HexFrames], coals = new Picture?[FoeArt.CoalFrames];

    /// <summary>A small flame on somebody who burns, in one of three pictures of it (FoeArt.cs).</summary>
    public Picture Lick(int frame) => burning[frame % FoeArt.LickFrames] ??= FoeArt.Lick(frame % FoeArt.LickFrames);
    readonly Picture?[] burning = new Picture?[FoeArt.LickFrames];

    /// <summary>One of the backs, in all it does (BackPictures.cs, decision 0170).</summary>
    public BackPictures Back(ushort kind) => backs[kind] ??= new BackPictures(Creatures.Of(kind).Name);
    readonly BackPictures?[] backs = new BackPictures?[Creatures.All.Length];

    /// <summary>A star out of Villads' staff, in one of four turns.</summary>
    public PixelCanvas Star(bool large, int turn) => stars[(large ? 4 : 0) + (turn & 3)] ??= StarArt.Of(large, turn & 3);
    readonly PixelCanvas?[] stars = new PixelCanvas?[8];

    /// <summary>What is played at the tavern (GamePictures.cs).</summary>
    public GamePictures Games => games ??= new GamePictures();
    GamePictures? games;

    /// <summary>The tavern's notice board and what hangs on it (BoardPictures.cs).</summary>
    public BoardPictures Board => board ??= new BoardPictures();
    BoardPictures? board;

    /// <summary>The signs of what a good meal does (MealArt.cs, decision 0157).</summary>
    public MealArt Meals => meals ??= new MealArt();
    MealArt? meals;

    /// <summary>The fish and the small things of fishing (FishArt.cs, decision 0157).</summary>
    public FishArt Fish => fish ??= new FishArt();

    /// <summary>The flowers of the green book (FlowerArt.cs).</summary>
    public FlowerArt Herbal => herbal ??= new FlowerArt();

    /// <summary>An item's picture the other way about: a horn held to the right.</summary>
    public PixelCanvas Turned(ushort item) => turned.TryGetValue(item, out PixelCanvas? made) ? made : turned[item] = Sprites.Mirrored(Item(item));
    readonly Dictionary<ushort, PixelCanvas> turned = [];

    /// <summary>What is seen round the finds of the shore (decision 0168).</summary>
    public FindArt Finds => finds ??= new FindArt();
    FindArt? finds;

    /// <summary>The shore's gulls and its crabs (decision 0168).</summary>
    public GullArt Gulls { get; } = new();
    public CrabArt Crabs { get; } = new();
    FlowerArt? herbal;
    FishArt? fish;

    /// <summary>One of the small pictures on the player's map, by its name (MapArt.cs, decision 0155).</summary>
    public PixelCanvas MapPicture(string name)
    {
        if (!mapPictures.TryGetValue(name, out PixelCanvas? picture)) mapPictures[name] = picture = MapArt.Paint(name);
        return picture;
    }
    readonly Dictionary<string, PixelCanvas> mapPictures = [];

    /// <summary>A needle that points one of sixteen ways, 0 up and on clockwise (CompassArt.cs).</summary>
    public PixelCanvas Compass(int way) => compasses[way & 15] ??= CompassArt.Pointing(way & 15);
    readonly PixelCanvas?[] compasses = new PixelCanvas?[16];

    readonly Dictionary<(ushort Chest, int Which), PixelCanvas> chestPictures = [];
    readonly PixelCanvas?[] logos = new PixelCanvas?[Logos.All.Length + 1];

    /// <summary>The window of a chest, of its own wood and metal (ChestPanelArt.cs): so broad and high, its lid so deep, which never change.</summary>
    public PixelCanvas ChestPanel(ushort chest, int wide, int high, int lid) => chestPictures.TryGetValue((chest, 0), out PixelCanvas? kept) ? kept : chestPictures[(chest, 0)] = ChestPanelArt.Panel(chest, wide, high, lid);

    /// <summary>And one of its slots, under the pointer or not.</summary>
    public PixelCanvas ChestWell(ushort chest, bool lit) => chestPictures.TryGetValue((chest, lit ? 2 : 1), out PixelCanvas? kept) ? kept : chestPictures[(chest, lit ? 2 : 1)] = ChestPanelArt.Well(chest, lit);

    /// <summary>A logo one may have laid into a chest's lid (decision 0207), by its number from 1.</summary>
    public PixelCanvas Logo(int logo) => logos[logo] ??= ObjectArt.PaintLogo(logo);

    /// <summary>One of the interface's own pictures: a slot's well, the held slot, the gamepad's focus, the pointer.</summary>
    public PixelCanvas Interface(InterfacePicture which)
    {
        if (!interfacePictures.TryGetValue(which, out PixelCanvas? picture))
        {
            interfacePictures[which] = picture = InterfaceArt.Paint(which);
            Painted++;
        }
        return picture;
    }

    /// <summary>A creature, in one of its three facings and one of its frames (CreatureArt.Frames). A sideways one faces east unless it is mirrored.</summary>
    public Picture Creature(ushort kind, Facing facing, bool mirrored = false, int frame = 0)
    {
        if (!creatures.TryGetValue((kind, facing, mirrored, frame), out Picture? picture))
        {
            if (!mirrored) picture = CreatureArt.Paint(kind, facing, frame);
            else picture = Mirrored(Creature(kind, facing, frame: frame));
            creatures[(kind, facing, mirrored, frame)] = picture;
            Painted++;
        }
        return picture;
    }

    static Picture Mirrored(Picture of) => new(Sprites.Mirrored(of.Colour), of.Width - 1 - of.OriginX, of.OriginY, of.Glow == null ? null : Sprites.Mirrored(of.Glow))
    {
        ShadowWidth = of.ShadowWidth, ShadowHeight = of.ShadowHeight,
    };

    /// <summary>A picture's shape in white: what a thing that has just been hit is drawn as for a moment (engine guide §5.10).</summary>
    public PixelCanvas Flash(PixelCanvas of)
    {
        if (!flashes.TryGetValue(of, out PixelCanvas? picture))
        {
            flashes[of] = picture = Sprites.Silhouette(of, Palette.Bone[4]);
            Painted++;
        }
        return picture;
    }

    /// <summary>A picture with every pixel of it drawn a share of the way to a colour: someone seen through a slime, a slime about to burst.</summary>
    public PixelCanvas Tinted(PixelCanvas of, Rgba to, double share)
    {
        if (!tinted.TryGetValue((of, to, share), out PixelCanvas? picture))
        {
            tinted[(of, to, share)] = picture = Sprites.Tinted(of, to, share);
            Painted++;
        }
        return picture;
    }

    /// <summary>A picture that is only partly there: what shines of something, but not with all its light.</summary>
    public PixelCanvas Faint(PixelCanvas of, double share)
    {
        if (!faint.TryGetValue((of, share), out PixelCanvas? picture))
        {
            picture = new PixelCanvas(of.Width, of.Height);
            for (int y = 0; y < of.Height; y++)
                for (int x = 0; x < of.Width; x++)
                    if (of.GetPixel(x, y) is { A: > 0 } tone) picture.SetPixel(x, y, tone.WithAlpha((byte)(tone.A * share)));
            faint[(of, share)] = picture;
            Painted++;
        }
        return picture;
    }

    readonly Dictionary<(PixelCanvas, double), PixelCanvas> faint = [];

    /// <summary>Where the top of somebody's head is in a picture of them: over the middle of it, and not on the tip of a horn or a tuft of hair beside that.</summary>
    public (int X, int Y) HeadOf(PixelCanvas of)
    {
        if (heads.TryGetValue(of, out (int X, int Y) head)) return head;
        int top = 0;
        while (top < of.Height - 1 && !Any(top)) top++;
        long sum = 0;
        int many = 0;
        for (int y = top + 3; y < Math.Min(of.Height, top + 13); y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPixel(x, y).A > 127) (sum, many) = (sum + x, many + 1);
        int middle = many == 0 ? of.Width / 2 : (int)Math.Round(sum / (double)many), row = of.Height - 1;
        for (int x = Math.Max(0, middle - 1); x <= Math.Min(of.Width - 1, middle + 1); x++)
        {
            int y = top;
            while (y < of.Height - 1 && of.GetPixel(x, y).A <= 127) y++;
            row = Math.Min(row, y);
        }
        return heads[of] = (middle, row);

        bool Any(int y)
        {
            for (int x = 0; x < of.Width; x++)
                if (of.GetPixel(x, y).A > 127) return true;
            return false;
        }
    }

    readonly Dictionary<PixelCanvas, (int X, int Y)> heads = [];

    /// <summary>A picture whose rows above one of them are a pixel or more aside of the rest: somebody who leans.</summary>
    public PixelCanvas Leaning(PixelCanvas of, int by, int above)
    {
        if (!leaning.TryGetValue((of, by, above), out PixelCanvas? picture))
        {
            picture = new PixelCanvas(of.Width, of.Height);
            for (int y = 0; y < of.Height; y++)
                for (int x = 0; x < of.Width; x++)
                    if (x - (y < above ? by : 0) is >= 0 and var from && from < of.Width && of.GetPixel(from, y) is { A: > 0 } tone) picture.SetPixel(x, y, tone);
            leaning[(of, by, above)] = picture;
            Painted++;
        }
        return picture;
    }

    readonly Dictionary<(PixelCanvas, int, int), PixelCanvas> leaning = [];

    /// <summary>A picture as if it were of ember: by how light each pixel is, from dark red to white, so that all of its drawing is kept (what steps out of the five fires, decision 0226).</summary>
    public PixelCanvas InEmber(PixelCanvas of)
    {
        if (!embers.TryGetValue(of, out PixelCanvas? picture))
        {
            embers[of] = picture = Sprites.InTones(of, Ember);
            Painted++;
        }
        return picture;
    }

    static readonly Rgba[] Ember = [Rgba.Hex("#360d16"), Rgba.Hex("#6a1a1c"), Rgba.Hex("#a8321e"), Rgba.Hex("#e05c22"), Rgba.Hex("#fb9436"), Rgba.Hex("#ffc85e"), Rgba.Hex("#ffeca0"), Rgba.Hex("#fffbe4")];
    readonly Dictionary<PixelCanvas, PixelCanvas> embers = [];

    /// <summary>A slime in a pose (SlimeArt.Paint). A sideways one faces east unless it is mirrored.</summary>
    public Picture Slime(ushort kind, Facing facing, bool mirrored, SlimePose pose, SlimeMood mood, int tick)
    {
        if (!slimes.TryGetValue((kind, facing, mirrored, pose, mood, tick), out Picture? picture))
        {
            // Its middle is between two pixels, so the pixel its place is on stays where it is.
            picture = mirrored && Slime(kind, facing, false, pose, mood, tick) is { } plain ? Mirrored(plain) with { OriginX = plain.Width - plain.OriginX } : SlimeArt.Paint(kind, facing, pose, mood, tick);
            slimes[(kind, facing, mirrored, pose, mood, tick)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>The front of a slime with someone in it, drawn over them.</summary>
    public Picture SlimeFront(ushort kind, SlimePose pose, int tick)
    {
        if (!fronts.TryGetValue((kind, pose, tick), out Picture? picture))
        {
            fronts[(kind, pose, tick)] = picture = SlimeArt.Front(kind, pose, tick);
            Painted++;
        }
        return picture;
    }

    /// <summary>The puddle slime lying as a puddle, with eyes if it looks.</summary>
    public Picture SlimeLying(int tick, bool looks) => strewn.TryGetValue(("lying", 0, tick * 2 + (looks ? 1 : 0)), out Picture? p) ? p : Keep(("lying", 0, tick * 2 + (looks ? 1 : 0)), SlimeArt.Lying(tick, looks));

    /// <summary>A drop thrown off a slime.</summary>
    public PixelCanvas SlimeDrop(ushort kind, bool large) => (strewn.TryGetValue(("drop", kind, large ? 1 : 0), out Picture? p) ? p : Keep(("drop", kind, large ? 1 : 0), Plain(SlimeArt.Drop(kind, large)))).Colour;

    /// <summary>A ring running out from where a slime lands.</summary>
    public PixelCanvas SlimeRing(ushort kind, int frame) => (strewn.TryGetValue(("ring", kind, frame), out Picture? p) ? p : Keep(("ring", kind, frame), Plain(SlimeArt.Ring(kind, frame)))).Colour;

    /// <summary>An ember slime's blast.</summary>
    public Picture SlimeBurst(int frame) => strewn.TryGetValue(("burst", 0, frame), out Picture? p) ? p : Keep(("burst", 0, frame), SlimeArt.Burst(frame));

    /// <summary>A patch of burning ground.</summary>
    public Picture Fire(int moment, bool low, int way) => strewn.TryGetValue(("fire", (ushort)way, moment * 2 + (low ? 1 : 0)), out Picture? p) ? p : Keep(("fire", (ushort)way, moment * 2 + (low ? 1 : 0)), SlimeArt.Fire(moment, low, way));

    /// <summary>A star over the head of one that is dazed: one of those in front, or behind.</summary>
    public PixelCanvas DazeStar(bool near) => (strewn.TryGetValue(("daze", 0, near ? 1 : 0), out Picture? p) ? p : Keep(("daze", 0, near ? 1 : 0), Plain(near ? DazeArt.Near() : DazeArt.Far()))).Colour;

    /// <summary>The bone slime's skull in the air.</summary>
    public PixelCanvas Skull(int turn) => (strewn.TryGetValue(("skull", 0, turn), out Picture? p) ? p : Keep(("skull", 0, turn), Plain(SlimeArt.SkullTurned(turn)))).Colour;

    /// <summary>What the wands throw, and what it does where it falls (WandArt, decision 0124).</summary>
    public PixelCanvas Flower(int frame) => (strewn.TryGetValue(("flower", 0, frame), out Picture? p) ? p : Keep(("flower", 0, frame), Plain(WandArt.Flower(frame)))).Colour;
    public PixelCanvas Seed(int frame) => (strewn.TryGetValue(("seed", 0, frame), out Picture? p) ? p : Keep(("seed", 0, frame), Plain(WandArt.Seed(frame)))).Colour;
    /// <summary>One of the five of a Starwell over the water (decision 0125): a point with four long arms.</summary>
    public PixelCanvas Twinkle => (strewn.TryGetValue(("twinkle", 0, 0), out Picture? p) ? p : Keep(("twinkle", 0, 0), Plain(WandArt.Twinkle()))).Colour;

    /// <summary>A figure that stands in water a hand deep, or so many rows deep: without the rows that are under it, given the row its feet end at.</summary>
    public PixelCanvas Wading(PixelCanvas figure, int feetY, int deep = 3)
    {
        if (wading.TryGetValue((figure, deep), out PixelCanvas? cut)) return cut;
        cut = figure.Clone();
        for (int y = feetY - deep; y < cut.Height; y++)
            for (int x = 0; x < cut.Width; x++) cut.SetPixel(x, y, Rgba.Clear);
        return wading[(figure, deep)] = cut;
    }

    readonly Dictionary<(PixelCanvas, int), PixelCanvas> wading = [];

    /// <summary>What moves in the Blushgrove, and the light behind a gift (GroveArt.cs): made when it is first asked for.</summary>
    public GroveArt Grove => grove.Value;
    readonly Lazy<GroveArt> grove = new(static () => new GroveArt());

    /// <summary>The water that falls out of springs in a rock, the steam over warm water, and the ash that is blown up out of silver grass: made when they are first asked for.</summary>
    public SpringArt Springs => springs ??= new SpringArt();
    SpringArt? springs;
    public AirArt Steams => steams ??= new AirArt(AirArt.Steam);
    AirArt? steams;
    public AirArt Ashes => ashes ??= new AirArt(AirArt.Ash);
    AirArt? ashes;
    public AirArt Dusts => dusts ??= new AirArt(AirArt.Dust);
    AirArt? dusts;

    /// <summary>What moves in Amberhollow and its tavern (TavernArt.cs): made when it is first asked for.</summary>
    public TavernArt Tavern => tavern.Value;
    readonly Lazy<TavernArt> tavern = new(static () => new TavernArt());

    /// <summary>Makes the pictures of the two great places now, which are many and come all at once: asked on a thread of its own as the window opens (decision 0252). Whoever wants them in the meantime waits for them.</summary>
    public void MakeReady()
    {
        _ = (grove.Value, tavern.Value);
        Warn.MakeReady();
        Green.MakeReady();
        Webs.MakeReady();
        // (And everybody who may come round a corner: unpacked when they are first seen, they would be so in the middle of a frame.)
        foreach (CreatureKind kind in Creatures.All) if (CreatureArt.IsFoe(kind.Id) || Creatures.IsSmall(kind.Id)) Foe(kind.Id);
        foreach (string name in Apart) FoeCalled(name);
    }

    /// <summary>What the floor says of something heavy that is about to come down on it (WarnArt.cs).</summary>
    public WarnArt Warn { get; } = new();

    /// <summary>What the living plants let go of: spores, sap, thorns, and the vine of a snapper (GreenArt.cs).</summary>
    public GreenArt Green { get; } = new();

    /// <summary>What belongs to the wraiths: cold flames, icicles, small moths (HauntArt.cs).</summary>
    public HauntArt Haunts { get; } = new();

    /// <summary>What belongs to the spiders: webs, a ball of silk, and a bubble of air (WebArt.cs).</summary>
    public WebArt Webs { get; } = new();

    /// <summary>The tavern's people (FolkArt.cs).</summary>
    public FolkArt Folk { get; } = new();

    /// <summary>The player asleep: their head on a pillow, its place their chin.</summary>
    public Picture Asleep
    {
        get
        {
            if (asleep != null) return asleep;
            Picture head = Figures.Head(FigureLook.Player, Heading.South, FigurePose.Shut);
            return asleep = head with { OriginY = head.Height };
        }
    }
    Picture? asleep;

    /// <summary>What the player leaves where they fall (decision 0210).</summary>
    public Picture Pack => pack ??= ObjectArt.PaintPack();
    Picture? pack;

    /// <summary>A ring of light as broad as whoever sits on a stool: a seat that is free, and can be taken.</summary>
    public Picture SeatRing => seatRing ??= Ringed();
    Picture? seatRing;

    static Picture Ringed()
    {
        const int wide = 17, high = 9;
        var ring = new PixelCanvas(wide, high);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                double u = (x + 0.5 - wide / 2.0) / (wide / 2.0), v = (y + 0.5 - high / 2.0) / (high / 2.0), d = u * u + v * v, inner = u * u / 0.76 + v * v / 0.56;
                if (d <= 1 && inner > 1) ring.SetPixel(x, y, new Rgba(255, 246, 214));
            }
        return new Picture(ring, wide / 2, high / 2);
    }

    /// <summary>A small picture of the windows at the tavern (TalkIcons.cs).</summary>
    public PixelCanvas Talk(TalkIcon which) => talkIcons[(int)which] ??= TalkIcons.Paint(which);
    readonly PixelCanvas?[] talkIcons = new PixelCanvas[Enum.GetValues<TalkIcon>().Length];

    /// <summary>The portrait of one of them, unpacked when it is first seen (FacePictures.cs).</summary>
    public FacePictures Face(Game.Content.Folk who) => faces[(int)who] ??= new FacePictures(who);
    readonly FacePictures?[] faces = new FacePictures[Enum.GetValues<Game.Content.Folk>().Length];

    /// <summary>The game's letters, for whatever is said in the world itself; nothing until the window has read them, and then nobody's words are seen.</summary>
    public Engine.Text.Font? Letters { get; set; }

    /// <summary>What is said, in bubbles (BubbleArt.cs).</summary>
    public BubbleArt Bubble { get; } = new();

    public PixelCanvas WaterRing(int frame) => (strewn.TryGetValue(("water-ring", 0, frame), out Picture? p) ? p : Keep(("water-ring", 0, frame), Plain(WandArt.Ring(frame)))).Colour;
    public PixelCanvas Calf(int way, int moment) => (strewn.TryGetValue(("calf", (ushort)way, moment), out Picture? p) ? p : Keep(("calf", (ushort)way, moment), Plain(WandArt.Calf(way, moment)))).Colour;

    Picture Keep((string What, ushort Kind, int Number) key, Picture picture)
    {
        Painted++;
        return strewn[key] = picture;
    }

    /// <summary>An item as small as it stands beside a number, half as broad and as high as in its slot: of every four pixels the one that is most like them all.</summary>
    public PixelCanvas SmallItem(ushort item)
    {
        if (!smallItems.TryGetValue(item, out PixelCanvas? picture)) smallItems[item] = picture = Halved.Of(Item(item));
        return picture;
    }
    readonly Dictionary<ushort, PixelCanvas> smallItems = [], trimmedItems = [];

    /// <summary>An item's picture with nothing round it, for a slot smaller than the others (decision 0250).</summary>
    public PixelCanvas TrimmedItem(ushort item)
    {
        if (!trimmedItems.TryGetValue(item, out PixelCanvas? picture)) trimmedItems[item] = picture = Halved.Trimmed(Item(item));
        return picture;
    }

    /// <summary>A coin as small as it stands beside a number (MoneyView.cs): of gold (0), of silver (1), of copper (2).</summary>
    public PixelCanvas TinyCoin(int kind) => tinyCoins[kind] ??= kind switch { 0 => ItemArt.TinyGold(), 1 => ItemArt.TinySilver(), _ => ItemArt.TinyCopper() };
    readonly PixelCanvas?[] tinyCoins = new PixelCanvas?[3];

    static Picture Plain(PixelCanvas canvas) => new(canvas, canvas.Width / 2, canvas.Height);

    /// <summary>An arrow in flight, for one of sixteen ways: 0 is east, 4 south, 8 west, 12 north. Its head is of copper (0), of bronze (1), of iron (2), of steel (3), or of stone.</summary>
    public PixelCanvas Arrow(int way, int metal = -1)
    {
        way &= ToolArt.Ways - 1;
        if (!arrows.TryGetValue((metal, way), out PixelCanvas? picture))
        {
            arrows[(metal, way)] = picture = ToolArt.Arrow(metal, way);
            Painted++;
        }
        return picture;
    }

    /// <summary>
    /// The mark round what the player aims at: four corners, a tile wide. It is a tile high for a tile of
    /// floor, and as high as is asked for a wall, whose picture stands taller than its tile.
    /// </summary>
    public PixelCanvas TargetMark(int high = Look.TS)
    {
        // (By a number and not a name: it is asked every frame, and a name put together each time is something new.)
        if (!targetMarks.TryGetValue(high, out PixelCanvas? picture))
        {
            const int wide = Look.TS;
            picture = new PixelCanvas(wide, high);
            Rgba light = Palette.Bone[3].WithAlpha(230), shade = Palette.Bone[1].WithAlpha(230);
            foreach ((int cx, int cy, int dx, int dy) in new[] { (0, 0, 1, 1), (wide - 1, 0, -1, 1), (0, high - 1, 1, -1), (wide - 1, high - 1, -1, -1) })
            {
                for (int i = 0; i < 4; i++)
                {
                    picture.SetPixel(cx + dx * i, cy, i == 3 ? shade : light);
                    picture.SetPixel(cx, cy + dy * i, i == 3 ? shade : light);
                }
            }
            targetMarks[high] = picture;
            Painted++;
        }
        return picture;
    }

    // How strongly the lit lip of a crack shows, of 255.
    const byte Lip = 52;

    /// <summary>What a pixel of something becomes where a pixel of a crack lies on it: dark in the crack, never lighter than it was; and lighter on the lip, but not where the thing itself goes into the black of what is not seen.</summary>
    public static Rgba InCrack(Rgba own, Rgba crack)
    {
        if (crack.A == Lip) return Palette.Between(own, Rgba.White, Lip / 255.0 * Math.Min(1, (own.R + own.G + own.B) / 120.0)).WithAlpha(own.A);
        Rgba deep = Palette.Between(own, crack.WithAlpha(255), crack.A / 255.0);
        return new Rgba(Math.Min(own.R, deep.R), Math.Min(own.G, deep.G), Math.Min(own.B, deep.B), own.A);
    }

    /// <summary>The cracks in something being dug: three stages, 1 for a little hurt to 3 for nearly broken.</summary>
    public PixelCanvas Cracks(int stage)
    {
        stage = Math.Clamp(stage, 1, 3);
        if (!marks.TryGetValue("cracks" + stage, out PixelCanvas? picture))
        {
            string[][] stages =
            [
                ["................", "................", "................", "......d.........", "......dd........", ".......d........", ".......dd.......", "........d.......", "................", "................", "................", "................", "................", "................", "................", "................"],
                ["................", "................", "....d...........", ".....d..........", ".....dd.....d...", "......d....d....", "......ddd.dd....", "........ddd.....", "........d.......", ".......dd.......", ".......d........", "......d.........", "................", "................", "................", "................"],
                ["................", "..d.........d...", "...d.......d....", "...dd.....dd....", "....d....dd.....", "....ddd..d......", "......dddd..dd..", ".....dd..dddd...", "....dd....d.....", "...dd.....dd....", "...d.......d....", "..dd.......dd...", "..d.........d...", "................", "................", "................"],
            ];
            picture = Sprites.Sprite(stages[stage - 1], new Pal { { 'd', Palette.Ink.WithAlpha(200) } });
            // The far lip of a crack faces the light, which comes from the upper left: a pixel of it below the dark, so that it is a crack in the stone and no line on it, and shows in the darkest rock.
            for (int y = Look.TS - 1; y > 0; y--)
                for (int x = 0; x < Look.TS; x++)
                    if (picture.GetPixel(x, y).A == 0 && picture.GetPixel(x, y - 1).A == 200) picture.SetPixel(x, y, Rgba.White.WithAlpha(Lip));
            marks["cracks" + stage] = picture;
            Painted++;
        }
        return picture;
    }

    // A picture with cracks in it, in each of the three stages, for as long as there is the picture.
    readonly System.Runtime.CompilerServices.ConditionalWeakTable<PixelCanvas, PixelCanvas?[]> cracked = [];

    /// <summary>
    /// The picture of something that is being dug with the cracks in it: on its own pixels and nowhere else, over the tile its foot is on (its origin is the middle of that tile's lower edge) or the middle of the tiles it stands over, each pixel wholly there
    /// still. Made once a stage.
    /// </summary>
    public PixelCanvas Cracked(PixelCanvas picture, int originX, int originY, int stage, TileKind of)
    {
        stage = Math.Clamp(stage, 1, 3);
        if (!cracked.TryGetValue(picture, out PixelCanvas?[]? stages)) cracked.Add(picture, stages = new PixelCanvas?[3]);
        if (stages[stage - 1] is { } made) return made;
        PixelCanvas cracks = Cracks(stage), hurt = new(picture.Width, picture.Height);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                Rgba own = picture.GetPixel(x, y);
                int cx = x - originX + Look.TS / 2 - (of.Wide - 1) * Look.TS / 2, cy = y - originY + Look.TS + (of.Deep - 1) * Look.TS / 2;
                if (own.A > 0 && cx >= 0 && cy >= 0 && cx < Look.TS && cy < Look.TS && cracks.GetPixel(cx, cy) is { A: > 0 } crack) own = InCrack(own, crack);
                hurt.SetPixel(x, y, own);
            }
        Painted++;
        return stages[stage - 1] = hurt;
    }

    /// <summary>A petal in the air (decision 0076), one of ObjectArt.PetalLooks, painted once.</summary>
    public PixelCanvas Petal(int look) => petals[(look % petals.Length + petals.Length) % petals.Length];

    /// <summary>
    /// A cast shade as it lies on bright sand (the owner, 31 December 2026, of what goblins have set up on a beach: "some shadow for the boat thing sand pile looks off?"): as deep as it is, and warm, whatever it is on a cave's floor. A thing may be set down anywhere, so it is the ground that says which.
    /// </summary>
    public PixelCanvas OnSand(PixelCanvas cast) => onSand.GetValue(cast, static of =>
    {
        var warm = new PixelCanvas(of.Width, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPixel(x, y).A is > 0 and var deep) warm.SetPixel(x, y, ObjectArt.SandShade.WithAlpha(deep));
        return warm;
    });

    readonly System.Runtime.CompilerServices.ConditionalWeakTable<PixelCanvas, PixelCanvas> onSand = [], onSnow = [];

    /// <summary>The same on snow: blue, and four fifths as deep.</summary>
    public PixelCanvas OnSnow(PixelCanvas cast) => onSnow.GetValue(cast, static of =>
    {
        var cold = new PixelCanvas(of.Width, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPixel(x, y).A is > 0 and var deep) cold.SetPixel(x, y, ObjectArt.SnowShade.WithAlpha((byte)(deep * 4 / 5)));
        return cold;
    });

    /// <summary>The soft shadow on the ground under a picture that stands (its ShadowWidth and ShadowHigh).</summary>
    public PixelCanvas Shadow(Picture of) => Shadow(of.ShadowWidth, of.ShadowHigh, of.ShadowTone);

    /// <summary>
    /// The soft shadow on the ground under something that stands, for a thing this many pixels wide; so high, or half that
    /// if not said; in the ink's plum, or a tone of its own (a tree's shade on grass is a deep green).
    /// </summary>
    public PixelCanvas Shadow(int width, int height = 0, Rgba? tone = null)
    {
        if (height <= 0) height = Math.Max(3, width / 2);
        Rgba ink = tone ?? Palette.Ink;
        if (!shadows.TryGetValue((width, height, ink), out PixelCanvas? picture))
        {
            picture = new PixelCanvas(width, height);
            double cx = width / 2.0, cy = height / 2.0;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    double dx = (x + 0.5 - cx) / cx, dy = (y + 0.5 - cy) / cy, d = dx * dx + dy * dy;
                    if (d <= 1) picture.SetPixel(x, y, ink.WithAlpha((byte)(d < 0.45 ? 120 : 70)));
                }
            }
            shadows[(width, height, ink)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>The deep green of a tree's shade on the ground (decision 0085).</summary>
    public static readonly Rgba ShadeGreen = Rgba.Hex("#123a1c");

    /// <summary>
    /// A pool of light on the ground where a ray lands (decision 0085): a soft oval in the sun's colour, to be added
    /// with Lighter, in steps with a checked edge between them as a halo is.
    /// </summary>
    public PixelCanvas Pool(int wide, int high, Rgba colour)
    {
        if (!pools.TryGetValue((wide, high, colour), out PixelCanvas? picture))
        {
            picture = new PixelCanvas(wide, high);
            const int steps = 4, peak = 70;
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                {
                    double dx = (x + 0.5 - wide / 2.0) / (wide / 2.0), dy = (y + 0.5 - high / 2.0) / (high / 2.0), d = Math.Sqrt(dx * dx + dy * dy);
                    if (d >= 1) continue;
                    double level = (1 - d) * (1 - d) * steps * 1.6;
                    int step = (int)level;
                    if (level - step > 0.5 && (x + y) % 2 == 0) step++;
                    int alpha = Math.Min(steps, step) * peak / steps;
                    if (alpha > 0) picture.SetPixel(x, y, colour.WithAlpha((byte)alpha));
                }
            pools[(wide, high, colour)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>A mote of light in a ray (decision 0085): one art pixel of a warm white, to be added with Lighter.</summary>
    public PixelCanvas Mote()
    {
        if (mote == null)
        {
            mote = new PixelCanvas(1, 1);
            mote.SetPixel(0, 0, new Rgba(255, 244, 200));
            Painted++;
        }
        return mote;
    }

    /// <summary>
    /// The glow in the air round a light (engine guide §5.10): a soft disc, to be added with Lighter. It is
    /// painted in steps, with a checked edge between one step and the next, so that it keeps the grain of
    /// the art when it is drawn at the game's scale.
    /// </summary>
    public PixelCanvas Halo(int radius, Rgba colour)
    {
        if (!halos.TryGetValue((radius, colour), out PixelCanvas? picture))
        {
            picture = new PixelCanvas(radius * 2, radius * 2);
            const int steps = 5, peak = 84;
            for (int y = 0; y < radius * 2; y++)
            {
                for (int x = 0; x < radius * 2; x++)
                {
                    double dx = x + 0.5 - radius, dy = y + 0.5 - radius, d = Math.Sqrt(dx * dx + dy * dy) / radius;
                    if (d >= 1) continue;
                    double level = (1 - d) * (1 - d) * steps;
                    int step = (int)level;
                    // Between two steps, the pixels on one colour of a chessboard take the higher step.
                    if (level - step > 0.5 && (x + y) % 2 == 0) step++;
                    int alpha = Math.Min(steps, step) * peak / steps;
                    if (alpha > 0) picture.SetPixel(x, y, colour.WithAlpha((byte)alpha));
                }
            }
            halos[(radius, colour)] = picture;
            Painted++;
        }
        return picture;
    }

    /// <summary>
    /// A ray of daylight falling through an opening's rim (decision 0072): a soft, broad shaft slanting from the upper
    /// left, a pixel across for every three down, so many art pixels long and wide, in a colour (the sun's), to be added with Lighter. It
    /// is brightest along its middle and fades out at both ends; painted in steps with a checked edge between one step
    /// and the next, as a halo is, so that it keeps the grain of the art.
    /// </summary>
    public PixelCanvas Ray(int length, int width, Rgba colour)
    {
        if (!rays.TryGetValue((length, width, colour), out PixelCanvas? picture))
        {
            // Even each way, so that its middle falls on a whole art pixel where it is drawn round its middle.
            int wide = (length / 3 + width + 1) & ~1;
            int high = (length + 1) & ~1;
            picture = new PixelCanvas(wide, high);
            const int steps = 4, peak = 52;
            double half = width / 2.0;
            for (int y = 0; y < high; y++)
            {
                double along = (y + 0.5) / high;                   // 0 at its top, 1 at its foot on the rim
                double mid = half + (y + 0.5) / 3;                   // where its middle is on this row
                double ends = Math.Min(1, Math.Min(along / 0.6, (1 - along) / 0.12));
                for (int x = 0; x < wide; x++)
                {
                    double across = Math.Abs(x + 0.5 - mid) / half;
                    if (across >= 1) continue;
                    double level = (1 - across * across) * ends * steps;
                    int step = (int)level;
                    if (level - step > 0.5 && (x + y) % 2 == 0) step++;
                    int alpha = Math.Min(steps, step) * peak / steps;
                    if (alpha > 0) picture.SetPixel(x, y, colour.WithAlpha((byte)alpha));
                }
            }
            rays[(length, width, colour)] = picture;
            Painted++;
        }
        return picture;
    }
}
