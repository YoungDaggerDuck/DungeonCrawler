// Creatures. Each is a small picture with hard edges and no outline, in three facings like a figure: towards
// the camera, sideways (drawn facing east, mirrored for west) and away. Eyes that shine are its glow picture,
// so they show in the dark (engine guide §5.10).
//
// The critters of natural places (decision 0074), a motewing and a mudhop, are specks: a few pixels each, as small things are. The backs, the mossback and
// its kin, are sculptures and have an art of their own (BackArt.cs, decision 0170), as the slimes have (SlimeArt.cs).
//
// A creature may have frames by the clock (Frames, FrameAt): the motewing's wings beat, open and raised. How high over
// its shadow a creature is drawn is here too (Lift): a motewing hovers and bobs, each out of step by its id, and a mudhop
// that moves goes in small hops. Both are the clock's alone, so nothing is kept.
//
// A creature may wear another's figure (CreatureKind.Figure) in tints of its own: its shape is its figure's
// rows, and its palette is the one kept under its own name: a white rabbit is a rabbit in white.

using Engine.Graphics;
using Game.Content;
using Game.Sim;

namespace Game.Art;

public static partial class CreatureArt
{
    // Kept as a table that cannot grow, since it is handed to the painter to be read (guide §2).
    // The motewing's (decision 0074): sky-blue wings deepening to their edge and a dark body, a colour no flower of a
    // meadow has, so that over the grass it reads as something alive and not as a white bloom (review 1).
    static readonly IReadOnlyDictionary<char, Rgba> MotewingPal = new Pal
    {
        { 'W', Palette.Cloth[4] }, { 'w', Palette.Cloth[3] }, { 'v', Palette.Cloth[2] }, { 'b', "#3c2a44" }, { 'B', "#5e4256" },
    };

    // The mudhop's: an olive back lit on top, a pale belly, dark rims round pale eyes that catch the light.
    static readonly IReadOnlyDictionary<char, Rgba> MudhopPal = new Pal
    {
        { 'g', "#3e5428" }, { 'G', "#5a7432" }, { 'L', "#7c9a42" }, { 'Y', "#c8c08a" }, { 'e', "#2e3a24" }, { 'E', "#d8e0a0" },
    };

    // The palette of the creature of a name that wears one, or nothing. (A function and not a table: a table of
    // tables kept in two files would be made before the other file's were.)
    static IReadOnlyDictionary<char, Rgba>? PaletteOf(string name) => name switch
    {
        "motewing" => MotewingPal,
        "mudhop" => MudhopPal,
        "fawn" => FawnPal,
        "fox" => FoxPal,
        "rabbit" => RabbitPal,
        "white-rabbit" => WhiteRabbitPal,
        "bluebird" => BluebirdPal,
        "butterfly" => ButterflyPal,
        "leaf-creature" => LeafCreaturePal,
        "turkey" => TurkeyPal,
        _ => null,
    };

    // A motewing, wings open, seen from in front, from the side (wings raised over its back) and from behind; then the
    // same with its wings beaten up, its body where it was.
    static readonly string[] MotewingFront = [".W...W.", "WwW.WwW", "WwvbvwW", ".wvbvw.", "..vBv..", "...b..."];
    static readonly string[] MotewingSide = ["..WW...", ".WwwW..", ".Wwvw..", "..vwv..", ".bBBbB.", "......."];
    static readonly string[] MotewingBack = [".v...v.", "WwW.WwW", "WwwbwwW", ".wvbvw.", "..vbv..", "...b..."];
    static readonly string[] MotewingFrontUp = [".WW.WW.", ".Ww.wW.", "..wbw..", "..vbv..", "..vBv..", "...b..."];
    static readonly string[] MotewingSideUp = [".......", "..WW...", ".WwwW..", ".wwvwv.", ".bBBbB.", "......."];
    static readonly string[] MotewingBackUp = [".vW.Wv.", ".Ww.wW.", "..wbw..", "..vbv..", "..vbv..", "...b..."];

    /// <summary>A motewing's wing beats a second (each open, then up), and how high it hovers over its shadow and how far it bobs, in pixels.</summary>
    public const double WingBeats = 6, HoverHigh = 5, HoverBob = 1.5;

    /// <summary>A mudhop's hops while it moves: how far apart in seconds, and how high, in pixels.</summary>
    public const double HopEvery = 0.4, HopHigh = 3;

    // A mudhop, squat and round, seen from in front, from the side and from behind.
    static readonly string[] MudhopFront = [".E....E.", "eGGLLGGe", "gGLLLLGg", "gGYYYYGg", ".gGYYGg.", "g.g..g.g"];
    static readonly string[] MudhopSide = ["....Ee..", "..gGLLg.", ".gGLLLGg", "gGGYYGg.", "ggGYYgg.", "g..g.g.."];
    static readonly string[] MudhopBack = ["........", ".gGLLGg.", "gGLLLLGg", "gGLGGLGg", ".gGGGGg.", "g.g..g.g"];

    // A small creature's figure in one of its facings, with a small shadow. Its eyes ('E'), if it has any, are its glow,
    // so that a mudhop on a dark bank is seen by them (engine guide §5.10).
    static Picture Small(string[] front, string[] side, string[] back, Facing facing, IReadOnlyDictionary<char, Rgba> pal, int shadow)
    {
        string[] rows = facing switch { Facing.Front => front, Facing.Side => side, _ => back };
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        PixelCanvas? glow = null;
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] == 'E') (glow ??= new PixelCanvas(colour.Width, colour.Height)).SetPixel(x, y, pal['E']);
        return new Picture(colour, colour.Width / 2, colour.Height, glow) { ShadowWidth = shadow };
    }

    // The figure a creature wears: its own, or another's by name.
    static string FigureOf(ushort kind)
    {
        CreatureKind creature = Creatures.Of(kind);
        return creature.Figure.Length > 0 ? creature.Figure : creature.Name;
    }

    /// <summary>
    /// How many frames a creature's picture has: two for the motewing's wings and a butterfly's, three for what walks on
    /// four legs (standing and two steps), two for a rabbit (sitting, and stretched in a hop), four for a bluebird
    /// (standing, pecking, and its wings up and down in flight), ten for the turkey (six standing, four walking), one for the rest.
    /// </summary>
    public static int Frames(ushort kind) => OfHollows(kind) ? CrawlSteps : FigureOf(kind) switch
    {
        "motewing" or "butterfly" or "rabbit" => 2,
        "fawn" or "fox" or "leaf-creature" => 3,
        "bluebird" => 4,
        "turkey" => TurkeyFrames,
        _ => 1,
    };

    /// <summary>
    /// A creature's frame at a time of the clock, in seconds, out of step with the next by its id: wings beat; one that
    /// walks steps while it moved this tick; a rabbit is stretched while it moves; a bluebird in flight from the player
    /// beats its wings, and standing it pecks now and then. Nothing is kept.
    /// </summary>
    public static int FrameAt(ushort kind, double clock, int id, bool moving = false, bool fleeing = false) => FigureOf(kind) switch
    {
        "motewing" => (int)Math.Floor(clock * WingBeats * 2 + id * 0.37) & 1,
        "butterfly" => (int)Math.Floor(clock * ButterflyBeats * 2 + id * 0.37) & 1,
        "fawn" or "fox" or "leaf-creature" => moving ? 1 + ((int)Math.Floor(clock / StepEvery + id * 0.37) & 1) : 0,
        "rabbit" => moving ? 1 : 0,
        "turkey" => TurkeyFrameAt(clock, id, moving),
        "bluebird" => fleeing ? 2 + ((int)Math.Floor(clock * BirdBeats * 2 + id * 0.37) & 1) : !moving && Fraction(clock * 0.45 + id * 0.61) < 0.12 ? 1 : 0,
        _ => 0,
    };

    /// <summary>
    /// How high over its shadow a creature is drawn at a time of the clock, in pixels, by its id, whether it moved this
    /// tick and whether it is in flight from the player (and then for how long it has flown and has left to fly): a motewing and a butterfly hover and bob; a mudhop and a
    /// rabbit that move go in hops; a bluebird in flight is up in the air; anything else stands on the ground.
    /// </summary>
    public static double Lift(ushort kind, double clock, int id, bool moving, bool fleeing = false, double flown = 1, double left = 1) => FigureOf(kind) switch
    {
        "motewing" or "butterfly" => HoverHigh + HoverBob * Math.Sin(clock * 2.3 + id * 1.7),
        "mudhop" when moving => HopHigh * Math.Sin(Math.PI * Fraction(clock / HopEvery + id * 0.29)),
        "rabbit" when moving => RabbitHopHigh * Math.Sin(Math.PI * Fraction(clock / RabbitHopEvery + id * 0.29)),
        // A bird rises over its flight's first quarter second and comes down over its last (review 4, N4).
        "bluebird" when fleeing => BirdFlies * Math.Clamp(Math.Min(flown, left) / 0.25, 0, 1),
        _ => 0,
    };

    /// <summary>True for a creature that sits on low things where it stops (decision 0083): the bluebird.</summary>
    public static bool Perches(ushort kind) => FigureOf(kind) == "bluebird";

    static double Fraction(double x) => x - Math.Floor(x);

    /// <summary>True for one of the enemies of the wide world (decision 0256), whose pictures are FoeDrawings' and which Scene.Foes.cs shows.</summary>
    public static bool IsFoe(ushort kind) => Creatures.IsBat(kind) || Creatures.IsBones(kind) || Creatures.IsGoblin(kind);

    /// <summary>The picture of a creature by its kind: its figure's shape, in its own palette, in a frame of its own.</summary>
    public static Picture Paint(ushort kind, Facing facing, int frame = 0)
    {
        CreatureKind creature = Creatures.Of(kind);
        string figure = FigureOf(kind);
        if (frame < 0 || frame >= Frames(kind)) throw new ArgumentOutOfRangeException(nameof(frame), $"The creature '{creature.Name}' has {Frames(kind)} frames.");
        // The raven thieves are people (decision 0216): this is one standing, as WildFolkPictures has them.
        if (Creatures.IsRook(kind))
        {
            FolkPictures.Look look = new WildFolkPictures(WildFolk.Thief + (kind - Creatures.RavenThief)).Of(facing switch { Facing.Front => SpotWay.South, Facing.Back => SpotWay.North, _ => SpotWay.East }, WildPose.Stand);
            return new Picture(look.Colour, look.OriginX, look.OriginY) { ShadowWidth = 16 };
        }
        // A watcher (decision 0239; WatcherPictures).
        if (kind == Creatures.Watcher) return new WatcherPictures().Awake(WatcherPictures.Stands, facing switch { Facing.Front => SpotWay.South, Facing.Back => SpotWay.North, _ => SpotWay.East });
        // The enemies of the wide world have poses (decision 0256; FoePictures): this is one standing, or in the air.
        if (IsFoe(kind))
        {
            Picture stands = new FoePictures(figure).Of(facing switch { Facing.Front => Heading.South, Facing.Back => Heading.North, _ => Heading.East }, FoePose.Stand);
            return stands with { ShadowWidth = creature.Flies ? 7 : 14 };
        }
        // A slime has poses, not frames, and is painted by SlimeArt (decision 0114); this is one standing.
        if (SlimeArt.Draws(kind)) return SlimeArt.Paint(kind, facing, SlimePose.Stand, SlimeMood.Calm, 0);
        // So has a back (decision 0170).
        if (BackArt.Draws(kind)) return BackArt.Standing(kind, facing);
        // A chest with legs (decision 0212), and all the bees of a hive in one (decision 0213), which the scene draws one by one.
        if (kind == Creatures.LeggedChest) return LeggedArt.Standing(facing switch { Facing.Front => Heading.South, Facing.Side => Heading.East, _ => Heading.North });
        if (kind == Creatures.Bees) return BeeArt.Swarm();
        // And what crawls in the harder rock (decision 0182).
        if (OfHollows(kind)) return Crawler(kind, facing, frame);
        if (PaletteOf(creature.Name) is not { } pal)
            throw new ArgumentException($"There is no palette for the creature '{creature.Name}'.");
        if (figure == "turkey") return Turkey(facing, frame);
        if (MeadowRows(figure, facing, frame) is { } meadow) return Small(meadow.Rows, meadow.Rows, meadow.Rows, facing, pal, meadow.Shadow);
        return figure switch
        {
            "motewing" when frame == 0 => Small(MotewingFront, MotewingSide, MotewingBack, facing, pal, 5),
            "motewing" => Small(MotewingFrontUp, MotewingSideUp, MotewingBackUp, facing, pal, 5),
            "mudhop" => Small(MudhopFront, MudhopSide, MudhopBack, facing, pal, 7),
            _ => throw new ArgumentException($"There is no figure '{figure}' for the creature '{creature.Name}'."),
        };
    }
}
