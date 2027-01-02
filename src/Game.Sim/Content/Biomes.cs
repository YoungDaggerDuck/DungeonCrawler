// The table of biomes (decision 0046). A new biome is a line here, naming its zone, rock, grounds and rules by
// string, and a look for any new tile it names; no code round it changes. A test checks that every name is
// answered.
//
// The first biome, the clay hollows of the first area, holds version 3's numbers as they were (decision 0037),
// with the salts version 3 drew with. Past it, a band of rimstone, which no pick yet made breaks (0037); then
// the island's two lands, its strand and its sea (decision 0160). The names, numbers and looks are the owner's to judge by feel; the
// rules a biome gives no salt draw with the hash of their role names. Each is felt from the tiles round a place by
// its felt line (decision 0060): what the player is shown, what comes there and what is heard go by that, and the
// map's biome is only where nothing is felt.

namespace Game.Content;

public static partial class Biomes
{
    public static readonly BiomeKind[] All =
    [
        new()
        {
            Name = "hollows", Title = "Clay Hollows", Zone = "centre",
            Wall = "earth-wall", SeamWall = "stone-wall", Seam = new NoiseRule(17, 2, 0.57) { Salt = 0x570E },
            Ground = "earth-ground", PatchGround = "stone-ground", Patch = new NoiseRule(13, 2, 0.58) { Salt = 0x51A7 },
            Open = new NoiseRule(11, 3, 0.36) { Salt = 0xCA7E },
            Pits = new NoiseRule(6, 2, 0.74) { Salt = 0x9175 },
            Loose =
            [
                // Roots grow out of earth walls onto the earth floor beside them; stones lie at the foot of stone
                // walls, and here and there on open floor away from any wall.
                new() { Object = "roots", Ground = "earth-ground", Where = LooseWhere.Beside, Beside = "earth-wall", OneIn = 9, Salt = 0x2007 },
                new() { Object = "loose-stones", Where = LooseWhere.Beside, Beside = "stone-wall", OneIn = 4, Salt = 0x570B },
                new() { Object = "loose-stones", Where = LooseWhere.AwayFromWalls, OneIn = 30, Salt = 0x51A8 },
            ],
            // Its chambers hold mossbacks, and so would a place for a creature of a structure laid in it.
            Native = "mossback",
            // Felt from its earth and stone, a wall with its ground under it counting twice, and its roots.
            Felt = new() { Counts = [("earth-wall", 1), ("earth-ground", 1), ("stone-wall", 1), ("stone-ground", 1), ("roots", 2)], AtLeast = 900, Rank = 1 },
        },
        // A band, felt from its own chunk where at least half of it is the band's rock, before any biome round it; on that rock's ground, so that nobody feels it who only walks beside a mass of rimstone (decision 0181).
        new()
        {
            Name = "rimstone", Title = "Rimstone", Zone = "rimstone", Wall = "rimstone-wall", Ground = "rimstone-ground",
            Felt = new() { Counts = [("rimstone-wall", 2)], AtLeast = 256, Rank = 3, Over = FeltOver.Own, Underfoot = ["rimstone-ground"] },
        },
        // The island's lands, each to its side of it, running into one another (decision 0160). Mossdeep: wide caverns of mossrock over loam, with seams of
        // stone and patches of earth.
        new()
        {
            Name = "mossdeep", Title = "Mossdeep", Zone = "ring", Vale = "vale",
            Wall = "mossrock-wall", SeamWall = "stone-wall", Seam = new NoiseRule(19, 2, 0.59),
            Ground = "loam", PatchGround = "earth-ground", Patch = new NoiseRule(10, 2, 0.66),
            Open = new NoiseRule(16, 2, 0.47),
            Pits = new NoiseRule(7, 2, 0.8),
            Loose =
            [
                // Its light: glowcaps at the foot of mossrock, and now and then out on the loam. Then roots, and
                // stones at the foot of its seams.
                new() { Object = "glowcap", Ground = "loam", Where = LooseWhere.Beside, Beside = "mossrock-wall", OneIn = 8 },
                new() { Object = "glowcap", Ground = "loam", Where = LooseWhere.AwayFromWalls, OneIn = 90 },
                new() { Object = "roots", Ground = "loam", Where = LooseWhere.Beside, Beside = "mossrock-wall", OneIn = 25 },
                // Ferns in the light of the glowcaps, by the rock and now and then away from it (decision 0127).
                new() { Object = "fern", Ground = "loam", Where = LooseWhere.Beside, Beside = "mossrock-wall", OneIn = 14 },
                new() { Object = "fern", Ground = "loam", Where = LooseWhere.AwayFromWalls, OneIn = 110 },
                new() { Object = "loose-stones", Where = LooseWhere.Beside, Beside = "stone-wall", OneIn = 4 },
            ],
            Native = "mossback",
            Hollows = new() { Count = 3, Smallest = 4, Largest = 7 },
            // Felt from its mossrock and loam, and strongly from glowcaps: sixty grown in the first area make it.
            Felt = new() { Counts = [("mossrock-wall", 1), ("loam", 1), ("glowcap", 8)], AtLeast = 480, Rank = 2 },
        },
        // Cinderways: narrow winding ways through basalt over ash, with seams of stone, patches of slate, and
        // more pits.
        new()
        {
            Name = "cinderways", Title = "Cinderways", Zone = "ring", Vale = "wadi",
            Wall = "basalt-wall", SeamWall = "stone-wall", Seam = new NoiseRule(15, 2, 0.60),
            Ground = "ash", PatchGround = "stone-ground", Patch = new NoiseRule(9, 2, 0.66),
            Open = new NoiseRule(20, 2, 0.12) { Ridged = true },
            Pits = new NoiseRule(5, 2, 0.72),
            // The dark biome: nothing it lays glows. Stones at the foot of its walls and seams.
            Loose =
            [
                new() { Object = "loose-stones", Where = LooseWhere.Beside, Beside = "basalt-wall", OneIn = 6 },
                new() { Object = "loose-stones", Where = LooseWhere.Beside, Beside = "stone-wall", OneIn = 4 },
            ],
            Native = "cinderback",
            Hollows = new() { Count = 2, Smallest = 3, Largest = 5, PatchOneIn = 3 },
            Felt = new() { Counts = [("basalt-wall", 1), ("ash", 1)], AtLeast = 600, Rank = 2 },
        },
        .. Far(),
        // The island's shore and its sea (decisions 0160 and 0161): biomes with no rock, each all its own ground. The strand
        // is sand under the sky, with what grows in sand; the shallows are the sea feet go into, and are felt as a place of
        // their own; the rest is the sea nobody stands on, darker kind by kind out to where the world ends.
        new()
        {
            Name = "strand", Title = "Saltstrand", Zone = "ring", Flat = true, Ground = "shore-sand", Song = "daylight",
            Loose =
            [
                new() { Object = "greatfern", Where = LooseWhere.AwayFromWalls, OneIn = 90 },
                new() { Object = "dwarf-palm", Where = LooseWhere.AwayFromWalls, OneIn = 150 },
                new() { Object = "agave", Where = LooseWhere.AwayFromWalls, OneIn = 130 },
                new() { Object = "dry-grass", Where = LooseWhere.Anywhere, OneIn = 45 },
                // What the sea left (decisions 0163 and 0164): boulders by twos and threes with pebbles round them, here and there, and a lone handful of pebbles now and then: the stone of the rocks in the sea.
                new() { Object = "strand-boulder", Where = LooseWhere.AwayFromWalls, OneIn = 6, ClumpAcross = 4, ClumpOneIn = 26 },
                new() { Object = "shore-pebbles", Where = LooseWhere.Anywhere, OneIn = 4, ClumpAcross = 4, ClumpOneIn = 11 },
                new() { Object = "shore-pebbles", Where = LooseWhere.Anywhere, OneIn = 110 },
            ],
            Felt = new() { Counts = [("shore-sand", 1), ("sea-shallows", 1)], AtLeast = 24, Rank = 4, Over = FeltOver.Near, Reach = 8, Underfoot = ["shore-sand"] },
        },
        new()
        {
            Name = "shallows", Title = "The Shallows", Zone = "ring", Flat = true, Ground = "sea-shallows", Song = "daylight",
            // Rocks stand in it by handfuls (decision 0163; the owner, 27 December 2026: "love the rocks"): one wades round them.
            Loose =
            [
                // A crag in about every other handful of rocks, and the rocks (decision 0164).
                new() { Object = "sea-crag-west", East = "sea-crag-east", Ground = "sea-shallows", OneIn = 8, ClumpAcross = 4, ClumpOneIn = 22, ClumpsWith = "sea-rock" },
                new() { Object = "sea-rock", Where = LooseWhere.AwayFromWalls, OneIn = 5, ClumpAcross = 4, ClumpOneIn = 12 },
            ],
            Felt = new() { Counts = [("sea-shallows", 1), ("sea-shelf", 1)], AtLeast = 24, Rank = 5, Over = FeltOver.Near, Reach = 8, Underfoot = ["sea-shallows"] },
        },
        new() { Name = "shelf", Title = "The Sea", Zone = "ring", Flat = true, Ground = "sea-shelf" },
        new() { Name = "deep", Title = "The Deep", Zone = "ring", Flat = true, Ground = "sea-deep" },
        new() { Name = "dusk", Title = "The Deep", Zone = "ring", Flat = true, Ground = "sea-dusk" },
        new() { Name = "dark", Title = "The Deep", Zone = "ring", Flat = true, Ground = "sea-dark" },
        new() { Name = "night", Title = "The Deep", Zone = "ring", Flat = true, Ground = "sea-night" },

        // Biomes of places (decision 0073): of no zone, so on no map; each felt where a natural place's own ground is
        // underfoot and enough of its own tiles lie within eight (Reach), so that its border is its outline and its name and song
        // change where the light does. They rank above every biome of the map, the grove and the skywell above the meadow,
        // whose grass and sky grass their rims share. The meadow is felt in the glade too.
        new()
        {
            Name = "meadow", Title = "Brightlea", Zone = "", Song = "daylight",
            Felt = new() { Counts = [("sky-grass", 1), ("sky-dark-grass", 1), ("sky-earth", 1)], AtLeast = 12, Rank = 4, Over = FeltOver.Near, Reach = 8, Underfoot = ["grass", "sky-grass", "sky-dark-grass", "sky-earth"], Unless = "quiet-isle" }, // (a whole isle of such grass has a name of its own)
        },
        new()
        {
            Name = "grove", Title = "Petalwood", Zone = "", Song = "daylight",
            // (Its first petal within reach is enough: from the rock round it one is some tiles from any, and that is the grove already, not a meadow. Decision 0202.)
            Felt = new() { Counts = [("sky-petalfall", 1)], AtLeast = 1, Rank = 5, Over = FeltOver.Near, Reach = 8, Underfoot = ["grass", "sky-grass", "sky-petalfall", "sky-earth"] },
        },
        new()
        {
            Name = "skywell", Title = "Skywell", Zone = "", Song = "daylight",
            Felt = new() { Counts = [("sky-silt", 1), ("spring-water", 1)], AtLeast = 4, Rank = 5, Over = FeltOver.Near, Reach = 8, Underfoot = ["grass", "sky-grass", "sky-silt", "sky-sandstone", "landing"] },
        },
        // The pond is under no sky: its song is the cave's.
        new()
        {
            Name = "pond", Title = "Hushpool", Zone = "",
            Felt = new() { Counts = [("still-water", 1)], AtLeast = 6, Rank = 4, Over = FeltOver.Near, Reach = 8, Underfoot = ["silt"] },
        },
        // The temple (decision 0120): on its slabs, and on the grass of the glade it stands in, wherever its walls or its floor are near. The
        // way up to it is the temple's too, but under the rock: it is felt there by its paving.
        new()
        {
            Name = "temple", Title = "Stonewake", Zone = "", Song = "daylight",
            Felt = new()
            {
                Counts = [("temple-wall", 2), ("temple-floor", 1), ("temple-floor-broken", 1), ("temple-floor-ruined", 1), ("temple-star", 1), ("old-paving", 1), ("old-paving-broken", 1)],
                AtLeast = 6, Rank = 6, Over = FeltOver.Near, Reach = 8,
                Underfoot = ["temple-floor", "temple-floor-broken", "temple-floor-ruined", "temple-sign", "temple-star", "temple-channel-across", "temple-channel-down", "temple-sill-down", "temple-sill-across",
                    "old-paving", "old-paving-broken", "sky-grass"],
            },
        },
        // The keepers' house (decision 0126): it is paved as the way up to the temple is, and told from it by what only it has, near enough that all of its rooms are.
        new()
        {
            Name = "keepers", Title = "Keepers' house", Zone = "",
            Felt = new()
            {
                Counts = [("bloom-heart", 1), ("bloom-heart-given", 1), ("mural-garden", 1), ("mural-sun", 1), ("mural-court", 1), ("sun-glass", 1), ("court-water", 1)], AtLeast = 1, Rank = 7, Over = FeltOver.Near, Reach = 8,
                Underfoot = ["old-paving", "old-paving-broken", "house-channel-across", "house-channel-down", "sky-grass", "bloom-heart", "bloom-heart-given", "court-way-dry", "loam", "earth-ground", "stone-ground", "ash"],
            },
        },
        // The hidden beach (decision 0130): on its sand, and on the grass at the back of it.
        new()
        {
            Name = "beach", Title = "Hidden beach", Zone = "", Song = "daylight",
            Felt = new() { Counts = [("beach-sand", 1), ("sea-water", 1)], AtLeast = 4, Rank = 6, Over = FeltOver.Near, Reach = 8, Underfoot = ["beach-sand", "sky-grass"] },
        },
        // The forest path (decision 0131): its grass is the meadow's, and it is told from one by its own trees, its path and its brook.
        new()
        {
            Name = "forest", Title = "Forest path", Zone = "", Song = "daylight",
            Felt = new()
            {
                Counts = [("forest-path", 1), ("brook-water", 1), ("stepping-stone", 1), ("deep-tree", 4), ("gold-tree", 4), ("waystone", 4)], AtLeast = 4, Rank = 6, Over = FeltOver.Near, Reach = 8,
                Underfoot = ["forest-path", "stepping-stone", "grass", "sky-grass", "sky-dark-grass", "sky-earth"],
            },
        },
        // The Blushgrove (decision 0137): all of it, from its own ground, which no other place has.
        new()
        {
            Name = "blushgrove", Title = "Blushgrove", Zone = "", Song = "blushgrove",
            Felt = new() { Counts = [("grove-grass", 1), ("grove-dark-grass", 1), ("grove-room", 1), ("grove-bridge", 1)], AtLeast = 6, Rank = 7, Over = FeltOver.Near, Reach = 8, Underfoot = ["grove-grass", "grove-dark-grass", "grove-room", "grove-bridge", "grove-step", "grove-spring"] },
        },
        // Amberhollow, with the Sleepy Mole in it (decision 0140): all of it, from its own ground.
        new()
        {
            Name = "amberhollow", Title = "The Sleepy Mole", Zone = "", Song = "tavern",
            Felt = new() { Counts = [("tavern-grass", 1), ("tavern-earth", 1), ("tavern-room", 1)], AtLeast = 6, Rank = 7, Over = FeltOver.Near, Reach = 8, Underfoot = ["tavern-grass", "tavern-earth", "tavern-room"] },
        },
        // Where the two lands of the island meet (decisions 0172, 0175 and 0176): on the basalt that stands there; in the silver meadow; and at the warm lagoon.
        new()
        {
            Name = "stillfire", Title = "Stillfire", Zone = "",
            Felt = new() { Counts = [("column-wall", 1), ("column-ground", 1)], AtLeast = 60, Rank = 4, Over = FeltOver.Near, Reach = 8, Underfoot = ["column-ground", "loam", "ash"] },
        },
        new()
        {
            Name = "silverlea", Title = "Silverlea", Zone = "", Song = "blushgrove",
            Felt = new() { Counts = [("silver-grass", 1)], AtLeast = 12, Rank = 6, Over = FeltOver.Near, Reach = 8, Underfoot = ["silver-grass"] },
        },
        new()
        {
            Name = "warmwater", Title = "Warmwater", Zone = "",
            Felt = new() { Counts = [("black-sand", 1), ("lagoon-water", 1)], AtLeast = 12, Rank = 6, Over = FeltOver.Near, Reach = 8, Underfoot = ["black-sand"] },
        },
        // In the masses of harder rock (decisions 0181 to 0183): where one walks on that rock's own ground, dug out or in one of its hollows; and in the rare ones among those. Their names are the owner's to give anew.
        new()
        {
            // (Not in the band round home, which is a place of its own.)
            Name = "rimstone-hollows", Title = "Rimstone Hollows", Zone = "",
            Felt = new() { Counts = [("rimstone-wall", 1), ("rimstone-ground", 1), ("rimstone-pool", 1)], AtLeast = 60, Rank = 4, Over = FeltOver.Near, Reach = 8, Underfoot = ["rimstone-ground"], Unless = "rimstone" },
        },
        InRock("slate-hollows", "Slate Hollows", 4, 60, ["slate-ground"], ("slate-wall", 1), ("slate-shell-wall", 1), ("slate-opal-wall", 1), ("slate-ground", 1)),
        InRock("deeprock-hollows", "Deeprock Hollows", 4, 60, ["deeprock-ground"], ("deeprock-wall", 1), ("deeprock-ground", 1)),
        InRock("stone-forest", "Stone Forest", 5, 5, ["slate-ground"], ("opal-tree", 3), ("stone-trunk", 2), ("stone-length", 1)),
        InRock("mother-lode", "The Mother Lode", 5, 9, ["slate-ground"], ("iron-lump-slate-small", 1), ("iron-lump-slate-middling", 1), ("iron-lump-slate-great", 2)),
        InRock("blind-lake", "The Blind Lake", 6, 20, ["slate-ground"], ("blind-water", 1)),
        InRock("stone-garden", "Stone Garden", 5, 7, ["deeprock-ground"], [.. Hues.Names.Select(hue => ("stone-flower-" + hue, 1))]),
        InRock("white-marble", "White Marble", 6, 14, ["sky-white-marble", "white-marble-ground"], ("sky-white-marble", 1), ("white-marble-ground", 1)),
        InRock("rose-marble", "Rose Marble", 6, 14, ["sky-rose-marble", "rose-marble-ground"], ("sky-rose-marble", 1), ("rose-marble-ground", 1)),
        InRock("navy-marble", "Night Marble", 6, 14, ["sky-navy-marble", "navy-marble-ground"], ("sky-navy-marble", 1), ("navy-marble-ground", 1)),
        // The Starwell (decision 0125): on its water and its shore. Nothing comes there of itself.
        new()
        {
            Name = "starwell", Title = "Starwell", Zone = "",
            Felt = new() { Counts = [("star-water", 1)], AtLeast = 6, Rank = 5, Over = FeltOver.Near, Reach = 8, Underfoot = ["star-water", "sleeping-star", "woken-star", "star-heart", "star-heart-given", "stone-ground"] },
        },
    ];

    static BiomeKind InRock(string name, string title, int rank, int least, string[] on, params (string, int)[] counts) =>
        new() { Name = name, Title = title, Zone = "", Felt = new() { Counts = counts, AtLeast = least, Rank = rank, Over = FeltOver.Near, Reach = 8, Underfoot = on } };

    static readonly Dictionary<string, BiomeKind> byName = All.ToDictionary(k => k.Name);

    /// <summary>The biome with this name, or nothing if there is none.</summary>
    public static BiomeKind? Named(string name) => byName.GetValueOrDefault(name);
}
