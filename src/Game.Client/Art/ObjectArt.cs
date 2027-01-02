// Objects: what is placed on the ground and stands there. Each is a small picture with hard edges, anchored
// at the middle of the south edge of its tile, which is its base line (engine guide §5.5).
//
// Some objects lie flat (TileKind.Flat): roots, loose stones, what they leave when taken, and moss just planted.
// They are painted with the ground, inside their own tile (FlatSpot), so that whatever stands on them is drawn over
// them and they never reach past the tile a change repaints.
//
// A torch's flame is drawn from the clock (engine guide §5.10): it has a few frames, and which one shows
// comes from the time and the torch's place, so a thousand torches flicker out of step and nothing is stored.
// A glowcap's caps are its glow picture: mossdeep's light (decision 0049).
//
// A kind may have several designs, and may be mirrored (decision 0076), so that a field of flowers is no row of copies:
// a tile takes its design by a hash of its place, for a kind strewn side by side from the half of the list that goes
// with its square of a chessboard (as the ground's details do, TerrainPainter.DetailOf), so two side by side never
// match, else from all its designs alike; and is mirrored by another bit. A picture of a kind is one of Pictures(kind): its design, its mirroring and its frame (PictureAt). The trees of
// natural places, which have designs and sway, are in ObjectArt.Trees.cs.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How many moments of its fire a torch has.</summary>
    public const int TorchFrames = 8;

    /// <summary>
    /// A torch, as the owner approved it on 28 December 2026 (decision 0186, tools/mockups/torches.py): a branch seen from high up, its head a cup one looks into, embers in it and a lively fire out of the middle of it; a leaf, a twig, and a ring of moss at its
    /// foot. The fire is its glow, and throws no shadow; the branch does.
    /// </summary>
    public static Picture Torch(int frame)
    {
        Drawing burning = TorchDrawings.Burning[frame % TorchFrames], stick = TorchDrawings.Out;
        PixelCanvas colour = burning.Colour();
        // (Its shadow is of the branch alone: laid from a picture as large as this one.)
        PixelCanvas shade = Placed(stick.Colour(), burning.Width, burning.Height, burning.OriginX - stick.OriginX, burning.OriginY - stick.OriginY);
        return new Picture(colour, burning.OriginX, burning.OriginY, burning.Shining()) { Cast = Cast(shade, 0, ShadePlum) };
    }

    /// <summary>
    /// Three stones lying loose, a large, a middling and a small, in the stone's lighter tones: lit on their tops
    /// from the upper left, dark only along their feet, so that on lit clay they read as stones and not as holes.
    /// They lie flat.
    /// </summary>
    public static Picture LooseStones()
    {
        Rgba[] s = Palette.Stone;
        var pal = new Pal { { 'd', s[1] }, { 'm', s[2] }, { 'l', s[3] }, { 'h', s[4] }, { 'H', s[5] } };
        string[] rows =
        [
            ".hHh.........",
            "hHhll....hHl.",
            "hhllll..hhllm",
            "llllllm.lllmm",
            "mlllmmm.mllmd",
            ".mmmmmd..mmd.",
            "..dddd.hHl...",
            "......hllmm..",
            "......dmmmd..",
            ".......ddd...",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 6, colour.Height + 3);
    }

    /// <summary>
    /// What loose stones taken leave (decision 0066): a scatter of small chips and grit in the stone's tones, lit on
    /// their tops, too small to take up. It lies flat.
    /// </summary>
    public static Picture StoneChips()
    {
        Rgba[] s = Palette.Stone;
        var pal = new Pal { { 'd', s[1] }, { 'm', s[2] }, { 'l', s[3] }, { 'h', s[4] }, { 'H', s[5] } };
        string[] rows =
        [
            ".............",
            "..hl.....h...",
            "..md....hlm..",
            ".........d...",
            "hl...h.......",
            "md..hHl...hl.",
            "....mmd...md.",
            ".......l.....",
            "..h.......h..",
            "..d..........",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 6, colour.Height + 3);
    }

    /// <summary>
    /// A workbench, seen as a wall is (decision 0115): a top of planks with a stone on it over its front, an apron and two legs.
    /// It stops feet, like a fence. The item is the same picture (ItemArt).
    /// </summary>
    public static Picture Workbench()
    {
        PixelCanvas colour = ItemArt.Workbench();
        return new Picture(colour, 8, colour.Height) { ShadowWidth = 16 };
    }

    /// <summary>
    /// The picture of an object by its kind and the number of its picture (PictureAt): its design, whether it is
    /// mirrored, and its frame (a torch's flame).
    /// </summary>
    public static Picture Paint(ushort kind, int picture) => Bending(kind, OnItsFoot(kind, Painted(kind, picture)));

    static Picture Painted(ushort kind, int picture)
    {
        int frame = picture % Frames(kind), rest = picture / Frames(kind);
        bool mirrored = Mirrors(kind) == 2 && rest % 2 == 1;
        Picture painted = Design(kind, rest / Mirrors(kind), frame);
        if (!mirrored) return painted;
        return new Picture(Sprites.Mirrored(painted.Colour), painted.Width - 1 - painted.OriginX, painted.OriginY,
            painted.Glow == null ? null : Sprites.Mirrored(painted.Glow)) { ShadowWidth = painted.ShadowWidth, ShadowHeight = painted.ShadowHeight, ShadowTone = painted.ShadowTone };
    }

    static Picture Design(ushort kind, int design, int frame) => kind switch
    {
        Tiles.Torch => Torch(frame),
        Tiles.SpentTorch or Tiles.WetTorch => SpentTorch(),
        Tiles.Fence or Tiles.PicketFence or Tiles.WattleFence or Tiles.Palisade => FencePicture(kind, design),
        _ when IsPlant(kind) => PlantPicture(kind, design),
        _ when IsDoor(kind) => DoorPicture(kind, design),
        _ when OfTemple(kind) => TemplePicture(kind, design, frame),
        _ when OfHouse(kind) => HousePicture(kind, design),
        _ when OfCamp(kind) => CampPicture(kind, design, frame),
        _ when OfBeach(kind) => BeachPicture(kind, design),
        _ when OfFinds(kind) => FindPicture(kind, design, frame),
        _ when Tiles.IsHomeChest(kind) => HomeChestPicture(kind, design),
        _ when Tiles.IsBed(kind) => BedPicture(kind, design, frame),
        _ when OfBasalt(kind) => BasaltPicture(kind, design),
        _ when OfBorderPlaces(kind) => BorderPicture(kind, design),
        _ when OfHollows(kind) => HollowPicture(kind, design),
        _ when OfOres(kind) => OrePicture(kind, design, frame),
        _ when OfSites(kind) => SitePicture(kind, design, frame),
        _ when OfMine(kind) => MinePicture(kind, design),
        _ when OfFar(kind) => FarPicture(kind, design, frame),
        _ when OfPlaces(kind) => PlacePicture(kind, design, frame),
        _ when OfProps(kind) => PropPicture(kind, design, frame),
        _ when OfGrove(kind) => GrovePicture(kind, design),
        _ when OfTavern(kind) => TavernPicture(kind, design),
        Tiles.DeepTree => DeepTree(design),
        Tiles.GoldTree => GoldTree(design),
        Tiles.Waystone => WaystonePicture(design),
        Tiles.LooseStones => LooseStones(),
        Tiles.Workbench => Workbench(),
        Tiles.GlassDome or Tiles.GlassDomeLit => NetArt.Dome(design), Tiles.FireflyLamp => NetArt.Jar,
        Tiles.FishBowl => new Picture(PackedPicture.Of(FishDrawings.Glass(0)), 9, 18) { ShadowWidth = 14 },   // what swims in it: Scene.Bowls.cs
        >= Tiles.FirstPot and < Tiles.FirstPot + 8 => FlowerArt.Potted(kind - Tiles.FirstPot),
        Tiles.StoneChips => StoneChips(),
        Tiles.Flowers or Tiles.WhiteFlowers or Tiles.PinkFlowers or Tiles.VioletFlowers or Tiles.MagentaFlowers or Tiles.PeachFlowers => Flowers(kind, design),
        Tiles.BlossomTree => BlossomTree(design),
        Tiles.BareTree => BareTree(design),
        Tiles.Greatfern => Palm(design),
        Tiles.LeafTree => Broadleaf(design),
        Tiles.SnowyTree => Crowned(SnowTreeDesignsTable, design),
        Tiles.MossyTree => Crowned(MossTreeDesignsTable, design),
        Tiles.AppleTree or Tiles.PearTree or Tiles.PlumTree => Crowned(FruitTreeDesignsTable, (kind - Tiles.AppleTree) * FruitsEach + design % FruitsEach),
        _ when IsPickedTree(kind) => PickedTree(kind, design),
        Tiles.Boulder => Boulder(design),
        Tiles.Birch => Birch(design, false),
        Tiles.GoldenBirch => Birch(design, true),
        Tiles.Spruce => Spruce(design),
        Tiles.YoungTree => YoungTree(design),
        Tiles.YoungSpruce => YoungSpruce(design),
        Tiles.TreeStump => TreeStump(design),
        Tiles.LogWest or Tiles.LogMiddle or Tiles.LogEast => LogPiece(kind, design),
        Tiles.LogShortWest or Tiles.LogShortEast => ShortLogPiece(kind, design),
        Tiles.Pebbles => Pebbles(design),
        Tiles.ShorePebbles => ShorePebbles(design),
        Tiles.SeaRock => SeaRock(design),
        Tiles.SeaCragWest or Tiles.SeaCragEast => CragPiece(kind, design),
        Tiles.StrandBoulder => StrandBoulder(design),
        Tiles.LilyPads => LilyPads(design),
        _ => throw new ArgumentException($"There is no picture for the object '{Tiles.Of(kind).Name}'."),
    };

    /// <summary>
    /// Where a flat object's picture lies in its own tile: the top-left pixel, from the tile's corner. It is
    /// placed as a standing picture would be on the same tile, and never reaches past the tile's edges.
    /// </summary>
    public static (int X, int Y) FlatSpot(Picture picture) =>
        (Math.Clamp(Look.TS / 2 - picture.OriginX, 0, Look.TS - picture.Width), Math.Clamp(Look.TS - picture.OriginY, 0, Look.TS - picture.Height));

    /// <summary>The glow in the air round a flame, in art pixels, and its colour.</summary>
    public const int FlameHaloRadius = 12;
    public static readonly Rgba FlameHaloColour = new(255, 150, 60);

    /// <summary>
    /// The glow in the air round an object that gives light (decision 0076): its radius in art pixels and its colour. A
    /// flame's is warm and wide; a pale lily's small and of its own pale blue-green, a glowcap's faint and teal.
    /// </summary>
    public static (int Radius, Rgba Colour) Halo(ushort kind) => OfFar(kind) ? FarHalo(kind) : OfPlaces(kind) ? PlaceHalo(kind) : OfHollows(kind) ? HollowHalo(kind) : OfSites(kind) ? SiteHalo(kind) : OfProps(kind) ? PropHalo(kind) : kind is Tiles.MinePropLit or Tiles.MineBeamLit ? (15, new Rgba(20, 62, 56)) : kind == Tiles.FurnaceLit ? (17, new Rgba(255, 140, 56)) : kind == Tiles.AnvilLit ? (7, new Rgba(150, 100, 44)) : kind == Tiles.PaleLily ? (9, new Rgba(150, 215, 200))
        : kind is Tiles.TempleLamp or Tiles.TempleKeeper or Tiles.TempleAltar ? (13, new Rgba(70, 205, 180))
        : kind == Tiles.Glowcap ? (14, new Rgba(24, 92, 84)) // little, or its own colours wash out to white
        : kind == Tiles.AmberCaps ? (10, new Rgba(255, 170, 80))
        : kind == Tiles.Emberheart ? (9, new Rgba(120, 66, 26)) : kind == Tiles.Moonheart ? (11, new Rgba(44, 66, 116)) : kind == Tiles.EmberTree ? (58, new Rgba(88, 34, 12))
        : kind == Tiles.FloatLampGreen ? (13, new Rgba(60, 190, 150)) : kind == Tiles.FloatLampBlue ? (13, new Rgba(70, 140, 220)) : kind == Tiles.FloatLampAmber ? (13, new Rgba(230, 150, 60)) : (FlameHaloRadius, FlameHaloColour);

    /// <summary>
    /// How high over its tile's south edge the top of a low thing is, in art pixels, where a bird may sit on it (decision
    /// 0083): a boulder, a stump, a log, a bush. 0 for anything a bird does not sit on.
    /// </summary>
    public static int PerchHeight(ushort kind) => kind switch
    {
        Tiles.Boulder => 13,
        Tiles.TreeStump => 11,
        Tiles.LogWest or Tiles.LogMiddle or Tiles.LogEast or Tiles.LogShortWest or Tiles.LogShortEast => 9,
        Tiles.Bush => 18,
        _ => 0,
    };

    /// <summary>How many frames an object's picture has: one unless it moves by the clock (a flame, a crown that sways).</summary>
    public static int Frames(ushort kind) => kind switch
    {
        Tiles.Torch => TorchFrames,
        Tiles.Campfire => campfires,
        Tiles.TempleAltar => altars,
        Tiles.GreatSword => Climbs * Goes,
        Tiles.Igloo => FarDrawings.IglooFires.Length,
        _ => OfFinds(kind) ? FindFrames(kind) : OfOres(kind) ? OreFrames(kind) : OfProps(kind) ? PropFrames(kind) : Tiles.IsBed(kind) ? 2 : 1,
    };


    // Counted once, as the beach's are (ObjectArt.Beach.cs).
    static readonly int campfires = PlaceDrawings.Campfire.Length, altars = TempleDrawings.Altar.Length, waystones = ForestDrawings.Marks.Length;

    /// <summary>How many designs a kind has: one but for those strewn in fields (decision 0076).</summary>
    public static int Designs(ushort kind) => kind switch
    {
        Tiles.Flowers or Tiles.WhiteFlowers or Tiles.PinkFlowers or Tiles.VioletFlowers or Tiles.MagentaFlowers or Tiles.PeachFlowers => FlowerDesignsOf(kind),
        Tiles.LilyPads => LilyPadsDesigns,
        Tiles.TreeStump => TreeStumpDesigns,
        Tiles.LogWest or Tiles.LogMiddle or Tiles.LogEast => LogDesigns,
        Tiles.LogShortWest or Tiles.LogShortEast => ShortLogDesigns,
        Tiles.BlossomTree or Tiles.BareTree => TreeDesigns,
        Tiles.LeafTree => BroadleafDesigns,
        Tiles.SnowyTree => SnowTreeDesignsTable.Length,
        Tiles.MossyTree => MossTreeDesignsTable.Length,
        Tiles.AppleTree or Tiles.PearTree or Tiles.PlumTree => FruitsEach,
        _ when IsPickedTree(kind) => FruitsEach,
        Tiles.Birch => BirchDesigns,
        Tiles.GoldenBirch => GoldenBirchDesigns,
        Tiles.Greatfern => PalmDesigns,
        Tiles.Spruce => SpruceDesigns,
        Tiles.YoungTree => YoungTreeDesigns,
        Tiles.YoungSpruce => YoungSpruceDesigns,
        Tiles.Boulder => BoulderDesigns,
        Tiles.Pebbles => PebblesDesigns,
        Tiles.ShorePebbles => ShorePebblesDesigns,
        Tiles.SeaRock => SeaRockDesigns,
        Tiles.SeaCragWest or Tiles.SeaCragEast => CragDesigns,
        Tiles.StrandBoulder => StrandBoulderDesigns,
        Tiles.Fence or Tiles.PicketFence or Tiles.WattleFence or Tiles.Palisade or Tiles.IronFence => FenceShape.Count, // by its neighbours, never by its place
        _ when TableOf(kind) is { } plants => plants.Length,
        _ when IsDoor(kind) => DoorShape.Count,
        _ when OfTemple(kind) => TempleDesigns(kind),
        _ when OfHouse(kind) => HouseDesigns(kind),
        _ when OfBeach(kind) => BeachDesigns(kind),
        _ when OfFinds(kind) => FindDesigns(kind),
        _ when Tiles.IsHomeChest(kind) => HomeChestDesigns,
        _ when Tiles.IsBed(kind) => 2 * Tiles.Of(kind).Wide,
        _ when OfBasalt(kind) => BasaltDesigns(kind),
        _ when OfBorderPlaces(kind) => BorderDesigns(kind),
        _ when OfHollows(kind) => HollowDesigns(kind),
        _ when OfOres(kind) => OreDesigns(kind),
        _ when OfSites(kind) => SiteDesigns(kind),
        _ when OfMine(kind) => MineDesigns(kind),
        _ when OfFar(kind) || OfPlaces(kind) => FarCounts.Of[kind],
        _ when OfProps(kind) => PropDesigns(kind),
        _ when OfGrove(kind) => GroveDesigns(kind),
        _ when OfTavern(kind) => TavernDesigns(kind),
        Tiles.DeepTree => DeepTrees,
        Tiles.GoldTree => GoldTrees,
        Tiles.Waystone => waystones,
        Tiles.Tent => TravellersTents,
        Tiles.GlassDome or Tiles.GlassDomeLit => Netted.Count + 1, // nobody, or whoever lives there
        _ => 1,
    };

    /// <summary>
    /// Two if a kind is drawn mirrored on some tiles, one if never. None is now: everything is lit from the upper left,
    /// and a kind strewn side by side has designs enough instead (decision 0087).
    /// </summary>
    public static int Mirrors(ushort kind) => 1;

    /// <summary>How many pictures a kind has: its designs, mirrored or not, each in each of its frames.</summary>
    public static int Pictures(ushort kind) => Designs(kind) * Mirrors(kind) * Frames(kind);

    /// <summary>True for a kind strewn side by side in fields (flowers, stems), whose designs follow the chessboard.</summary>
    public static bool SideBySide(ushort kind) => kind is Tiles.Emberheart or Tiles.Moonheart or Tiles.LagoonPads || kind == Tiles.LeafClump || kind == Tiles.LilyPads || kind == Tiles.Roots || (kind != Tiles.BlueSpikes && kind != Tiles.SpikeStems
        && (Array.IndexOf(Tiles.FlowerKinds, kind) >= 0 || Array.IndexOf(Tiles.StemKinds, kind) >= 0));

    /// <summary>
    /// For a kind whose picture is chosen by what is round it, a fence or a door, or by its tile's state (ByState): the number of that
    /// picture, read from the world as its chunk is baked. 0 for any other.
    /// </summary>
    public static int ShapeAt(World world, ushort kind, int x, int y) =>
        Joins(kind) ? FenceShape.At(world, kind, x, y).Number : IsDoor(kind) ? DoorShape.At(world, x, y).Number
        : kind == Tiles.MossThicket ? ThicketAt(x, y, world.GetState(TileLayer.Object, x, y))
        : OfBasalt(kind) ? BasaltShapeAt(world, kind, x, y)
        : kind == Tiles.BlackBoulder ? BoulderShapeAt(world, x, y)
        : kind == Tiles.GreatFossil ? GreatFossilAt(world, x, y)
        : IsGreatLump(kind) ? GreatLumpAt(world, kind, x, y)
        : (OfFar(kind) || OfPlaces(kind)) && Tiles.IsBroad[kind] ? FarShape(kind, world.GetState(TileLayer.Object, x, y), x, y)
        : PropByState(kind) ? PropShape(kind, world.GetState(TileLayer.Object, x, y))
        : BySmithy(kind) ? SmithyShapeAt(world, kind, x, y)
        : Loosely(kind) ? LooselyAt(world, kind, x, y)
        : kind == Tiles.IsleStone ? 2 * Hash.Below(x - Tiles.PartOf(kind, world.GetState(TileLayer.Object, x, y)).East, y, 0xD360, isles) + Tiles.PartOf(kind, world.GetState(TileLayer.Object, x, y)).East
        : Tiles.IsHomeChest(kind) ? HomeChestAt(world, kind, x, y) : Tiles.IsBed(kind) ? BedAt(world, kind, x, y) : Tiles.IsChest[kind] ? ChestDesign(world.GetState(TileLayer.Object, x, y), InSand(world, x, y)) : ByState(kind) ? world.GetState(TileLayer.Object, x, y) % Designs(kind) : 0;

    /// <summary>
    /// The number of the picture an object at a tile shows in a frame: its design by a hash of its place, mirrored by
    /// another bit. A kind strewn side by side takes it from the half of the list that goes with its square of the
    /// chessboard, so two side by side never match; one never side by side (a tree) takes it from all its designs, each
    /// as often as the next (review 1, S5). A function of the place alone: nothing is stored.
    /// </summary>
    public static int PictureAt(ushort kind, int x, int y, int frame)
    {
        if (Joins(kind) || IsDoor(kind) || ByState(kind)) return 0; // chosen by its neighbours or its state (ShapeAt): alone, a fence is a post
        int designs = Designs(kind), design = 0, mirror = 0;
        // A piece of a log shows its log's design, by the place of the log's west end, so all its pieces agree.
        if (Tiles.Of(kind).Piece >= 0) return Hash.Below(x - Tiles.Of(kind).Piece, y, 0xD35B, designs);
        if (kind is Tiles.LeafTree or Tiles.Birch or Tiles.GoldenBirch) design = DrawnTreeDesignAt(kind, x, y);
        else if (kind == Tiles.Boulder) design = BoulderDesignAt(x, y);
        else if (kind == Tiles.Bush) design = BushDesignAt(x, y);
        else if (IsFungus(kind)) design = FungusDesignAt(kind, x, y);
        else if (designs > 1 && !SideBySide(kind)) design = Hash.Below(x, y, 0xD351, designs);
        else if (designs > 1)
        {
            int half = (x + y) & 1, choices = (designs + 1 - half) / 2;
            design = choices <= 1 ? half : Hash.Below(x, y, 0xD351, choices) * 2 + half;
            // (The warm lagoon has more of its lotus than a pond: of every other tile, one in two; decision 0176.)
            if (kind == Tiles.LagoonPads && half == (LotusDesign & 1) && (Hash.Bits(x, y, 0xD353) & 1) == 0) design = LotusDesign;
        }
        if (Mirrors(kind) == 2) mirror = (int)(Hash.Bits(x, y, 0xD352) & 1);
        return (design * Mirrors(kind) + mirror) * Frames(kind) + frame;
    }
}
