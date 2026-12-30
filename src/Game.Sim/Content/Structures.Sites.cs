// The sites (milestone 29, decision 0213; Structures.cs is the hub): small places one comes upon, chosen by the owner on 29 December 2026 from what was drawn for him (tools/mockups/smallplaces.py and newplaces.py), each with something in it that answers whoever comes (Game.Sim's Sites). These are those
// that nobody made; what somebody built or lives in is in Structures.Sites.Folk.cs. One of each stands within the land round home in every world (InWorld), and more of them further out (OneIn).
//
//   geode           a shell of crystal with nothing inside but more of it, shut on every side: one digs into it. Everything in it rings
//   hot-spring      warm water under a fall, among basalt that still glows. One can sit in it, and is seldom alone
//   glowcap-hollow  one great glowcap with a nest on top of it, all its kin round it, and caps that throw one
//   poppy-field     flowers that spit fire, in drifts, and a chest in the midst of them
//   bees            a clearing under the sky, flowers, and hives
//   mother-lode     in the slate, by digging: iron all round and out of the floor, and one lump of it that breathes
//   blind-lake      in the slate too: black water that shines where it is stirred, and what lies in it
//   chest-isle      a pond with an island in it too far to jump to, and a chest on that

using Engine;

namespace Game.Content;

public static partial class Structures
{
    /// <summary>The room whose ore holds its roof up (decision 0231, Game.Sim's Sites.Roof.cs).</summary>
    public const string MotherLode = "mother-lode";

    // A chest that nobody has opened, its two tiles by two letters, on a ground: which line of FoundChests it is.
    static StructureLetter[] ChestOf(char west, char east, string line, string ground)
    {
        FoundChest chest = FoundChests.All[FoundChests.Of(line)];
        return
        [
            new() { Letter = west, Ground = ground, Object = chest.Chest + "-chest" },
            // (Its part is its east half, and the rest of its state the line: Tiles.SealedState, which cannot be asked while the tables are being made.)
            new() { Letter = east, Ground = ground, Object = chest.Chest + "-chest", State = (byte)(1 | Tiles.FirstSeal + FoundChests.Of(line) << 3) },
        ];
    }

    static StructureSite[] InBothLands(int inWorld, int oneIn) => [new() { Biome = "mossdeep", InWorld = inWorld, OneIn = oneIn }, new() { Biome = "cinderways", InWorld = inWorld, OneIn = oneIn }];

    static StructureKind[] WildSites() =>
    [
        // The slime that ate a chest (decision 0218), asleep in a hollow in the earth among glowcaps, and what is left of whoever came for it before.
        new()
        {
            Name = "gulp", Title = "Something large, asleep", Form = StructureForm.Stamp, Turns = false, Small = true, Sites = [new() { Biome = "mossdeep", InWorld = 1, OneIn = 24 }],
            Legend =
            [
                new() { Letter = 'z', Ground = "loam", Object = "gulp" }, new() { Letter = 'x', Ground = "loam", Object = "gulp-side" }, new() { Letter = 'F', Ground = "loam", Object = "fern" }, new() { Letter = 'm', Ground = "loam", Object = "mushrooms" },
                new() { Letter = 'n', Ground = "loam", Object = "moss-clump" }, new() { Letter = 'p', Ground = "loam", Object = "potsherds" }, new() { Letter = 'c', Ground = "loam", Object = "glowcap" },
                new() { Letter = 's', Ground = "loam", Object = "camp-sack" }, new() { Letter = 'u', Ground = "loam", Object = "camp-chair" },
            ],
            // (Whoever came for the chest before had a fire here, and a chair by it.)
            Sets = [("camp-fire-out", [(15, 8, 0), (16, 8, 1)])],
            Rows =
            [
                "?????eeeeeeeeeee?????",
                "???eeejFjjjjjjjeee???",
                "??eejjjjjjjjjjjjcee??",
                "??ejcjjjjjjjjjjjjjee?",
                "?eejjjjjjxxxjjjjjjje?",
                "?ejjjjjjxxzxxjjjjjFe?",
                "?ejFjjjjjxxxjjjjjjje?",
                "?ejjjjjjjjjjjjjujjje?",
                "?eecpjjjjjjjjjjjjsje?",
                "??eejjjjjjjjjjjjjjce?",
                "???eenjjjjjjjjjpjee??",
                "????eeejjjj@jjjeee???",
                "??????eeejj+jeee?????",
            ],
        },
        new()
        {
            Name = "geode", Title = "Geode", Form = StructureForm.Ringed, Small = true, Sites = InBothLands(1, 11),
            Legend =
            [
                new() { Letter = 'R', Wall = "geode-wall-rose" }, new() { Letter = 'a', Ground = "deeprock-ground", State = Tiles.OfAHollow },
                new() { Letter = 'A', Ground = "deeprock-ground", Object = "crystal-rose" }, new() { Letter = 'B', Ground = "deeprock-ground", Object = "crystal-small-rose" }, new() { Letter = 'i', Ground = "deeprock-ground", Object = "crystal-seed-rose" },
                new() { Letter = 'E', Ground = "deeprock-ground", Object = "geode-rose" }, new() { Letter = 'Q', Ground = "deeprock-ground", Object = "great-crystal-rose" },
                .. Tiles.ChimeNames.Select(static (name, k) => new StructureLetter { Letter = (char)('1' + k), Ground = "deeprock-ground", Object = "chime-" + name }),
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 6, Largest = 7, Step = 2, Strays = 1, Lies = RingLies.Across, Doors = 0,
                Bands = [new('R', 1), new('a', 0)],
                // Along its wall one after another, large ones and small; on the floor a few that have just come up; and at its heart what sings, with the five it sings to round it (decision 0224).
                Strewn =
                [
                    new() { Letter = 'Q', On = 'a', Least = 1, Most = 1, Where = RingWhere.Heart },
                    // (Each of the five in every geode: where there is no room so far apart, nearer.)
                    .. Enumerable.Range(0, 10).Select(static k => new RingStrewn { Letter = (char)('1' + k / 2), On = 'a', OneIn = 1, Most = 1, From = k % 2 == 0 ? 1 : 0, Off = "Q12345", Clear = k % 2 == 0 ? 3 : 1, Else = k % 2 == 1 }),
                    new() { Letter = 'A', On = 'a', OneIn = 2, Most = 22, Apart = 2, To = 1, Off = "12345", Clear = 1 },
                    new() { Letter = 'B', On = 'a', OneIn = 2, Most = 20, To = 1, Off = "12345", Clear = 1 },
                    new() { Letter = 'B', On = 'a', OneIn = 4, Most = 6, Apart = 2, From = 2, To = 2, Off = "Q12345", Clear = 2 },
                    new() { Letter = 'E', On = 'a', Least = 1, Most = 2, Apart = 4, From = 2, To = 2, Off = "Q12345", Clear = 2 },
                    new() { Letter = 'i', On = 'a', OneIn = 7, Most = 9, Apart = 2, From = 2, Off = "Q12345", Clear = 1 },
                ],
            },
        },
        new()
        {
            Name = "hot-spring", Title = "Hot spring", Form = StructureForm.Ringed, Small = true,
            Sites = [new() { Biome = "cinderways", InWorld = 2, OneIn = 10 }],
            Legend =
            [
                new() { Letter = 'a', Ground = "ash" }, new() { Letter = 's', Ground = "hot-sand" }, new() { Letter = 'w', Ground = "hot-spring" },
                new() { Letter = 'K', Wall = "basalt-wall" }, new() { Letter = 'Y', Ground = "hot-sand", Wall = "spring-wall", State = Tiles.SpringInBasalt },
                new() { Letter = 'z', Ground = "hot-sand", Object = "black-boulder" }, new() { Letter = 'B', Ground = "hot-spring", Object = "black-boulder" },
                new() { Letter = 'F', Ground = "hot-sand", Object = "gold-fern" }, new() { Letter = 'v', Ground = "ash", Object = "gold-fern" },
                new() { Letter = 'n', Ground = "ash", Object = "column-stub" }, new() { Letter = 'u', Ground = "ash", Object = "ember-stub" }, new() { Letter = 'N', Ground = "ash", Object = "column-stand" }, new() { Letter = '2', Ground = "ash", Object = "column-stand", State = 1 },
                new() { Letter = 'E', Ground = "ash", Object = "ember-stand" }, new() { Letter = '1', Ground = "ash", Object = "ember-stand", State = 1 }, new() { Letter = 'q', Ground = "hot-sand", Object = "ember-stub" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 7, Largest = 8, Step = 4, Strays = 1, Lies = RingLies.Across, Doors = 2,
                Bands = [new('a', 1), new('s', 0)],
                Pool = new() { Letter = 'w', On = 's', BlobsLeast = 3, BlobsMost = 4, AcrossLeast = 2, AcrossMost = 4, DownLeast = 2, DownMost = 3, StepLeast = 1, StepMost = 2, Strays = 1, Inset = 1, Least = 34, Middle = true, Always = true },
                Strewn =
                [
                    new() { Letter = 'Y', Rows = ["?KKKKK?", "KKKKKKK", "KKYYYKK"], On = 's', OneIn = 1, Most = 1, Where = RingWhere.Outcrop },
                    new() { Letter = 'Y', Rows = ["?KKKK?", "KKYYKK"], On = 's', OneIn = 1, Most = 1, Where = RingWhere.Outcrop, Else = true },
                    new() { Letter = 'Y', Rows = ["KKK", "KYK"], On = 's', OneIn = 1, Most = 1, Where = RingWhere.Outcrop, Else = true },
                    new() { Letter = 'Y', Rows = ["KYK"], On = 's', OneIn = 1, Most = 1, Where = RingWhere.Outcrop, Else = true },
                    new() { Letter = 'Y', Rows = ["Y"], On = 's', OneIn = 1, Most = 1, Where = RingWhere.Outcrop, Else = true },
                    new() { Letter = 'B', On = 'w', Least = 1, Most = 2, Apart = 3, Near = "sK", Within = 1 },
                    new() { Letter = 'z', On = 's', Least = 2, Most = 4, GroupLeast = 1, GroupMost = 2, Spread = 1, GroupsApart = 4, Near = "wK", Within = 2 },
                    // (A stand is two tiles.)
                    .. Enumerable.Range(0, 4).Select(_ => new RingStrewn { Letter = 'E', Rows = ["E1"], On = 'a', OneIn = 1, Most = 1, Off = "E1", Clear = 3 }), .. Enumerable.Range(0, 2).Select(_ => new RingStrewn { Letter = 'N', Rows = ["N2"], On = 'a', OneIn = 1, Most = 1, Off = "E1N2", Clear = 2 }),
                    new() { Letter = 'u', On = 'a', Least = 3, Most = 5, Apart = 2, Near = "E1N2", Within = 2 }, new() { Letter = 'n', On = 'a', Least = 2, Most = 4, Apart = 2 },
                    new() { Letter = 'q', On = 's', Least = 3, Most = 4, Apart = 4, Near = "w", Within = 2, Off = "zY", Clear = 1 },
                    new() { Letter = 'F', On = 's', Least = 3, Most = 5, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 4, Off = "z", Clear = 1 },
                    new() { Letter = 'v', On = 'a', Least = 2, Most = 3, Apart = 4 },
                ],
            },
        },
        new()
        {
            Name = "glowcap-hollow", Title = "Glowcap hollow", Form = StructureForm.Ringed, Small = true,
            Sites = [new() { Biome = "mossdeep", InWorld = 2, OneIn = 9 }],
            Legend =
            [
                new() { Letter = 'l', Ground = "loam" }, new() { Letter = 'Q', Ground = "loam", Object = "great-glowcap" }, new() { Letter = 'H', Ground = "loam", Object = "tall-glowcap" }, new() { Letter = 'B', Ground = "loam", Object = "bounce-cap" },
                new() { Letter = 'c', Ground = "loam", Object = "glowcap" }, new() { Letter = 'm', Ground = "loam", Object = "mushrooms" }, new() { Letter = 'F', Ground = "loam", Object = "fern" },
                new() { Letter = 'y', Ground = "loam", Object = "pale-lily" }, new() { Letter = 'K', Ground = "loam", Object = "moss-clump" }, new() { Letter = 'T', Ground = "loam", Object = "tall-grass" },
            ],
            Ringed = new()
            {
                Lobes = 3, Smallest = 6, Largest = 8, Step = 3, Strays = 1, Lies = RingLies.Across, Doors = 2,
                Bands = [new('l', 0)],
                Strewn =
                [
                    // The great one, with room about it; two that are mostly stalk; and those that throw one: the first few near enough to it that one can be thrown on top.
                    new() { Letter = 'Q', On = 'l', Least = 1, Most = 1, Where = RingWhere.Heart },
                    new() { Letter = 'H', On = 'l', Least = 2, Most = 3, Apart = 6, From = 1, Off = "Q", Clear = 4 },
                    new() { Letter = 'B', On = 'l', Least = 3, Most = 3, Apart = 3, Near = "Q", Within = 4, Off = "QH", Clear = 2 },
                    new() { Letter = 'B', On = 'l', Least = 4, Most = 6, Apart = 3, From = 1, Off = "QHB", Clear = 2 },
                    new() { Letter = 'c', On = 'l', Least = 5, Most = 7, GroupLeast = 1, GroupMost = 3, Spread = 1, GroupsApart = 3, Off = "QB", Clear = 1 },
                    new() { Letter = 'y', On = 'l', Least = 1, Most = 3, Apart = 5, Off = "QBH", Clear = 1 },
                    new() { Letter = 'F', On = 'l', Least = 4, Most = 7, GroupLeast = 1, GroupMost = 2, Spread = 1, GroupsApart = 4, To = 2, Off = "QB", Clear = 1 },
                    new() { Letter = 'm', On = 'l', Least = 3, Most = 5, GroupLeast = 1, GroupMost = 2, GroupsApart = 3, Off = "QB", Clear = 1 }, new() { Letter = 'K', On = 'l', Least = 3, Most = 5, Apart = 3, Off = "QB", Clear = 1 },
                    new() { Letter = 'T', On = 'l', Least = 2, Most = 4, GroupLeast = 1, GroupMost = 2, GroupsApart = 4, To = 3, Off = "QB", Clear = 1 },
                ],
            },
        },
        new()
        {
            Name = "poppy-field", Title = "Fire poppies", Form = StructureForm.Ringed, Small = true,
            Sites = [new() { Biome = "cinderways", InWorld = 2, OneIn = 9 }],
            Legend =
            [
                new() { Letter = 'a', Ground = "ash" }, new() { Letter = 'p', Ground = "ash", Object = "fire-poppy" }, .. ChestOf('1', '2', "ember", "ash"),
                new() { Letter = 'n', Ground = "ash", Object = "column-stub" }, new() { Letter = 'u', Ground = "ash", Object = "ember-stub" }, new() { Letter = 'N', Ground = "ash", Object = "column-stand" }, new() { Letter = '4', Ground = "ash", Object = "column-stand", State = 1 },
                new() { Letter = 'E', Ground = "ash", Object = "ember-stand" }, new() { Letter = '3', Ground = "ash", Object = "ember-stand", State = 1 }, new() { Letter = 'v', Ground = "ash", Object = "gold-fern" },
            ],
            Ringed = new()
            {
                Lobes = 3, Smallest = 5, Largest = 7, Step = 4, Strays = 1, Lies = RingLies.Across, Doors = 2,
                Bands = [new('a', 0)],
                Strewn =
                [
                    // The chest, and poppies close about it; then more of them in drifts, with ways between.
                    new() { Letter = '1', Rows = ["12"], On = 'a', OneIn = 1, Most = 1, Where = RingWhere.Heart },
                    new() { Letter = 'p', On = 'a', OneIn = 1, Most = 13, Near = "12", Within = 2 },
                    new() { Letter = 'p', On = 'a', Least = 5, Most = 7, GroupLeast = 4, GroupMost = 9, Spread = 2, GroupsApart = 5, From = 2, Off = "12", Clear = 3 },
                    // (A stand is two tiles.)
                    .. Enumerable.Range(0, 2).Select(_ => new RingStrewn { Letter = 'E', Rows = ["E3"], On = 'a', OneIn = 1, Most = 1, To = 3, Off = "p12E3", Clear = 1 }), .. Enumerable.Range(0, 2).Select(_ => new RingStrewn { Letter = 'N', Rows = ["N4"], On = 'a', OneIn = 1, Most = 1, To = 3, Off = "p12E3N4", Clear = 1 }),
                    new() { Letter = 'u', On = 'a', Least = 2, Most = 4, Apart = 2, Near = "E3N4", Within = 2, Off = "p12", Clear = 1 }, new() { Letter = 'n', On = 'a', Least = 2, Most = 4, Apart = 2, Near = "E3N4", Within = 2, Off = "p12", Clear = 1 },
                    new() { Letter = 'v', On = 'a', Least = 2, Most = 4, Apart = 4, Off = "p", Clear = 1 },
                ],
            },
        },
        new()
        {
            Name = "bees", Title = "The bees", Form = StructureForm.Ringed, Small = true, Girdle = new("turf-earth-wall", 1.5, 3.0) { Under = "sky-earth", Floor = "sky-grass", Fringe = "grass" },
            Sites = [new() { Biome = "mossdeep", InWorld = 1, OneIn = 12 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "sky-grass" }, new() { Letter = 'a', Ground = "sky-grass" }, new() { Letter = 'H', Ground = "sky-grass", Object = "hive" },
                new() { Letter = 'B', Ground = "sky-grass", Object = "birch" }, new() { Letter = 'v', Ground = "sky-grass", Object = "flowers" }, new() { Letter = 'x', Ground = "sky-grass", Object = "flowers-white" }, new() { Letter = 'p', Ground = "sky-grass", Object = "flowers-pink" },
                new() { Letter = 'U', Ground = "sky-grass", Object = "flowers-violet" }, new() { Letter = 'J', Ground = "sky-grass", Object = "flowers-peach" }, new() { Letter = 'V', Ground = "sky-grass", Object = "blue-spikes" },
                new() { Letter = 'i', Ground = "sky-grass", Object = "tall-grass" }, new() { Letter = '0', Ground = "sky-grass", Object = "seed-grass" }, new() { Letter = 'z', Ground = "sky-grass", Object = "boulder" }, new() { Letter = 'F', Ground = "sky-grass", Object = "fern" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 8, Largest = 9, Step = 5, Strays = 1, Lies = RingLies.Across, Doors = 2,
                Bands = [new('m', 2), new('a', 0)],
                Strewn =
                [
                    new() { Letter = 'H', On = 'a', Least = 3, Most = 4, Apart = 4, From = 2 },
                    new() { Letter = 'B', On = 'a', Least = 2, Most = 3, GroupLeast = 1, GroupMost = 2, Spread = 2, Apart = 3, To = 3, Off = "H", Clear = 3 },
                    // Beds of flowers, a kind to each, and more kinds than any meadow has.
                    new() { Letter = 'v', On = 'a', Least = 2, Most = 2, GroupLeast = 3, GroupMost = 5, GroupsApart = 5, Off = "H", Clear = 1 }, new() { Letter = 'x', On = 'a', Least = 2, Most = 2, GroupLeast = 3, GroupMost = 5, GroupsApart = 5, Off = "Hv", Clear = 1 },
                    new() { Letter = 'p', On = 'a', Least = 1, Most = 2, GroupLeast = 3, GroupMost = 5, GroupsApart = 5, Off = "Hvx", Clear = 1 }, new() { Letter = 'U', On = 'a', Least = 1, Most = 1, GroupLeast = 3, GroupMost = 5, Off = "Hvxp", Clear = 1 },
                    new() { Letter = 'J', On = 'a', Least = 1, Most = 2, GroupLeast = 3, GroupMost = 4, GroupsApart = 5, Off = "HvxpU", Clear = 1 }, new() { Letter = 'V', On = 'a', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 4, GroupsApart = 5, Off = "HvxpUJ", Clear = 1 },
                    new() { Letter = 'z', On = 'a', Least = 0, Most = 1, Off = "HB", Clear = 2 }, new() { Letter = 'F', On = 'a', OneIn = 5, Most = 4, Near = "B", Within = 2 },
                    new() { Letter = 'i', On = 'a', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 3, GroupsApart = 4, Off = "H", Clear = 1 }, new() { Letter = '0', On = 'm', Least = 1, Most = 3, GroupLeast = 1, GroupMost = 3, GroupsApart = 4 },
                ],
            },
        },
        Isle("chest-isle", "mossdeep", "mossy", 1, 11),
        Isle("chest-isle-ash", "cinderways", "ember", 1, 13),
    ];

    // A pond with an island in it, and on that a chest: two tiles of water or more on every side. In the moss, bounce caps stand at the water and one on the island (decision 0230): whoever runs at one the right way is thrown across. In the ash stones stand in it that sink under whoever stops on them. Else nobody gets over but on a bridge, or a wing.
    static StructureKind Isle(string name, string biome, string chest, int inWorld, int oneIn)
    {
        bool moss = biome == "mossdeep";
        return new()
        {
            Name = name, Title = moss ? "Island in the dark" : "Sinking stones", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = biome, InWorld = inWorld, OneIn = oneIn }],
            Legend =
            [
                new() { Letter = 'l', Ground = moss ? "loam" : "ash" }, new() { Letter = 's', Ground = moss ? "silt" : "hot-sand" }, new() { Letter = 'w', Ground = moss ? "still-water" : "scald-water" }, new() { Letter = 'i', Ground = moss ? "silt" : "hot-sand", CutOff = true },
                .. ChestOf('1', '2', chest, moss ? "silt" : "hot-sand").Select(static l => l with { CutOff = true }), new() { Letter = 'n', Ground = moss ? "silt" : "hot-sand", Object = moss ? "glowcap" : "amber-caps", CutOff = true }, new() { Letter = 'q', Ground = moss ? "silt" : "hot-sand", Object = moss ? "reeds" : "gold-fern" },
                new() { Letter = 'y', Ground = moss ? "silt" : "hot-sand", Object = moss ? "pale-lily" : "column-stub" }, new() { Letter = 'z', Ground = moss ? "silt" : "hot-sand", Object = "black-boulder" }, new() { Letter = 'F', Ground = moss ? "loam" : "ash", Object = moss ? "fern" : "gold-fern" },
                new() { Letter = 'c', Ground = moss ? "loam" : "ash", Object = moss ? "glowcap" : "ember-stub" }, new() { Letter = 'p', Ground = moss ? "silt" : "hot-sand", Object = moss ? "moss-clump" : "amber-caps" },
                new() { Letter = 'B', Ground = "silt", Object = "bounce-cap" }, new() { Letter = 'm', Ground = "silt", Object = "bounce-cap", CutOff = true },
                new() { Letter = 'x', Ground = "basalt-step", CutOff = true }, new() { Letter = 'Y', Ground = "still-water", Object = "pale-lily", CutOff = true },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 8, Largest = 9, Step = 4, Strays = 1, Lies = RingLies.Across, Doors = 2, Crossing = moss ? null : new('x', 'w', '1', 5, 11),
                Bands = [new('l', 1), new('s', 0)],
                Pool = new() { Letter = 'w', On = 's', BlobsLeast = 3, BlobsMost = 4, AcrossLeast = 3, AcrossMost = 5, DownLeast = 3, DownMost = 4, StepLeast = 1, StepMost = 2, Strays = 1, Inset = 1, Least = 70, Middle = true, Always = true },
                Strewn =
                [
                    new() { Letter = 'i', Rows = moss ? ["?in?", "i12i", "?mi?"] : ["?in?", "i12i", "?ii?"], On = 'w', OneIn = 1, Most = 1, Where = RingWhere.Island },
                    new() { Letter = 'i', Rows = moss ? ["i12i", "?mi?"] : ["i12i", "?ni?"], On = 'w', OneIn = 1, Most = 1, Where = RingWhere.Island, Else = true },
                    new() { Letter = '1', Rows = moss ? ["12", "im"] : ["12", "in"], On = 'w', OneIn = 1, Most = 1, Where = RingWhere.Island, Else = true },
                    .. moss ? [new RingStrewn { Letter = 'B', On = 's', Least = 4, Most = 6, Apart = 3, Where = RingWhere.AtWater },
                        // (Lilies that shine lie on the water, or it would be a dark hole with a chest in it.)
                        new RingStrewn { Letter = 'Y', On = 'w', Least = 4, Most = 6, Apart = 3, Off = "i1n", Clear = 1 }] : (RingStrewn[])[],
                    new() { Letter = 'q', On = 's', Least = 2, Most = 4, GroupLeast = 2, GroupMost = 3, Spread = 2, GroupsApart = 5, Where = RingWhere.AtWater }, new() { Letter = 'y', On = 's', Least = 2, Most = 3, Apart = 5 },
                    new() { Letter = 'z', On = 's', Least = 1, Most = 3, Apart = 4 }, new() { Letter = 'F', On = 'l', Least = 3, Most = 5, Apart = 3 }, new() { Letter = 'c', On = 'l', Least = moss ? 2 : 4, Most = moss ? 3 : 6, Apart = 4 }, new() { Letter = 'p', On = 's', Least = moss ? 2 : 4, Most = moss ? 3 : 6, GroupLeast = 1, GroupMost = 2, Spread = 1, GroupsApart = 4, Near = "w", Within = 2 },
                ],
            },
        };
    }

    // What lies in the slate and is found by digging, as every hollow is (Structures.Masses.cs).
    static StructureKind[] SiteHollows() =>
    [
        Hollow(MotherLode, "The mother lode", "mother-lode", "slate-wall", 0,
            [
                new() { Letter = 'i', Ground = "slate-ground", Object = "iron-lump-slate-small" }, new() { Letter = 'I', Ground = "slate-ground", Object = "iron-lump-slate-middling" },
                new() { Letter = '5', Ground = "slate-ground", Object = "iron-lump-slate-great", State = 0 }, new() { Letter = '6', Ground = "slate-ground", Object = "iron-lump-slate-great", State = 1 },
                new() { Letter = 'M', Ground = "slate-ground", Life = "oreback" }, new() { Letter = 'K', Ground = "slate-ground", Object = "stone-chips" }, new() { Letter = 'T', Ground = "slate-ground", Object = "torch" },
            ],
            new() { AcrossLeast = 6, AcrossMost = 8, DownLeast = 5, DownMost = 6, MoreLeast = 1, MoreMost = 2, BlocksMost = 1 },
            [
                // What sleeps there lies among what it is taken for.
                new() { Letter = 'M', On = 'a', Least = 1, Most = 1, From = 3 },
                // Five great ones, each with its own about it: the middling close by, the small ones round those.
                .. Enumerable.Range(0, 5).Select(k => new RingStrewn { Letter = '5', Rows = ["56"], On = 'a', OneIn = 1, Most = 1, From = 1, Off = "M56", Clear = 2 }),
                new() { Letter = 'I', On = 'a', OneIn = 2, Most = 9, Apart = 2, Near = "56", Within = 2, Off = "M", Clear = 1 }, new() { Letter = 'i', On = 'a', OneIn = 3, Most = 14, Apart = 2, Near = "I56", Within = 2, Off = "M", Clear = 1 },
                // Whoever was here before left their torches burning, by the great ones: metal is only seen in a light.
                Some('T', 3, 4, 5, off: "M56I", clear: 1, near: "56", within: 2),
                Some('i', 2, 4, 3, from: 1, off: "M56I", clear: 1), Some('K', 4, 7, 2, off: "M", clear: 1),
            ], rareOneIn: 4) with { Lined = "slate-iron-wall" },
        Hollow("blind-lake", "The blind lake", "blind-lake", "slate-wall", 0,
            [
                new() { Letter = 'w', Ground = "blind-water" }, new() { Letter = 'y', Ground = "slate-ground", Object = "pale-lily" }, new() { Letter = 'c', Ground = "slate-ground", Object = "curlfern" }, new() { Letter = 'l', Ground = "slate-ground", Object = "slate-leaf" },
                new() { Letter = 'p', Ground = "slate-ground", Object = "stone-print" }, new() { Letter = 'n', Ground = "slate-ground", Life = "lamp-snail" },
                new() { Letter = 'q', Ground = "slate-ground", Object = "light-weed" }, new() { Letter = 'D', Ground = "blind-water", Object = "sunken-chest" },
            ],
            new() { AcrossLeast = 9, AcrossMost = 11, DownLeast = 7, DownMost = 8, MoreLeast = 1, MoreMost = 2, BlocksMost = 0 },
            [
                // Its weed first, in drifts along the water and thinner away from it; and the chest well out in it.
                new() { Letter = 'q', On = 'a', Least = 5, Most = 7, GroupLeast = 4, GroupMost = 9, Spread = 2, GroupsApart = 3, Near = "w", Within = 1 }, new() { Letter = 'q', On = 'a', Least = 4, Most = 6, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 4, Near = "q", Within = 4 },
                new() { Letter = 'D', On = 'w', Least = 1, Most = 1, Where = RingWhere.OffShore },
                Some('y', 3, 5, 5, off: "w", clear: 1), Some('c', 3, 6, 3, to: 2), Some('l', 2, 4, 5, to: 2), Some('p', 3, 5, 4), Some('n', 1, 2, 8, near: "w", within: 3),
            ], rareOneIn: 4,
            pool: new() { Letter = 'w', On = 'a', BlobsLeast = 4, BlobsMost = 5, AcrossLeast = 3, AcrossMost = 4, DownLeast = 2, DownMost = 3, StepLeast = 1, StepMost = 2, Strays = 2, Inset = 1, Least = 64, Middle = true, Always = true }),
    ];
}
