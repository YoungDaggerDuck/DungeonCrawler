// The hollows in the masses of harder rock (milestone 25, decisions 0181 to 0183; Structures.cs is the hub, MassKinds.cs says what the masses are made of): rooms that no way leads to, found by digging. What each looks like the owner approved on 28 December 2026
// (tools/mockups/shells.py), and their words are the rules here: "Floor looks to raised and not scattered enough around the room", "not every room needs a 'treasure' point in middle", "shells in slate should be ... in the stone", "a tad too dense up against wall".
//
// Each is a room (RoomShape) with things strewn over its floor by the rules every natural place has (RingStrewn). Of crystals the lines name the rose ones; which colour they are is the neighbourhood's, told as they are laid (Gen/Masses.cs, Hue).
//
//   rimstone    a nook, and a room with some small pools
//   slate       a nook, and a room with shells in its floor; rarely the stone forest
//   deeprock    a nook, and a room with crystals; rarely the stone garden
//   marble      one hall at the heart of its mass: nothing in it but the stone itself

namespace Game.Content;

public static partial class Structures
{
    static StructureKind Hollow(string name, string title, string biome, string rock, int weight, StructureLetter[] legend, RoomShape room, RingStrewn[] strewn, int rareOneIn = 0, RingPool? pool = null, RingPool[]? more = null, string ground = "") => new()
    {
        Name = name, Title = title, Form = StructureForm.Ringed, Sites = [new() { Biome = biome, InMass = rock, Weight = weight, RareOneIn = rareOneIn }],
        Legend = [new() { Letter = 'a', Ground = ground.Length > 0 ? ground : rock.Replace("-wall", "-ground") }, new() { Letter = 'R', Wall = rock }, .. legend],
        Ringed = new() { Room = room, Doors = 0, Bands = [new('a', 0)], Strewn = strewn, Pool = pool, Patches = more ?? [] },
    };

    // A line of what is strewn, by its letter: on the floor, a count of them, or of groups.
    static RingStrewn Some(char letter, int least, int most, int apart = 2, int from = 0, int to = 0, string off = "", int clear = 1, string near = "", int within = 1) =>
        new() { Letter = letter, On = 'a', Least = least, Most = most, Apart = apart, From = from, To = to, Off = off, Clear = clear, Near = near, Within = within };

    static StructureKind[] Hollows()
    {
        // ---- Rimstone. Pools here and there, level with the floor; dripstone by twos and threes; nests of pearls; a few plants, and fewer flowers, near the water and never against a wall.
        StructureLetter[] rim =
        [
            new() { Letter = 'w', Ground = "rimstone-pool" }, new() { Letter = 'D', Ground = "rimstone-ground", Object = "dripstone" }, new() { Letter = 'N', Ground = "rimstone-ground", Object = "cave-pearls" },
            new() { Letter = 'l', Ground = "rimstone-ground", Object = "dewleaf" }, new() { Letter = 'c', Ground = "rimstone-ground", Object = "cupleaf" }, new() { Letter = 'K', Ground = "rimstone-ground", Object = "coral-cup" }, new() { Letter = 'F', Ground = "rimstone-pool", Object = "floating-dewleaf" },
            // Tin that has come up through its floor (decision 0187): small, middling, and a great lump over two tiles.
            new() { Letter = 'n', Ground = "rimstone-ground", Object = "tin-lump-rimstone-small" }, new() { Letter = 'M', Ground = "rimstone-ground", Object = "tin-lump-rimstone-middling" },
            new() { Letter = '1', Ground = "rimstone-ground", Object = "tin-lump-rimstone-great", State = 0 }, new() { Letter = '2', Ground = "rimstone-ground", Object = "tin-lump-rimstone-great", State = 1 },
            // And coal (decision 0203).
            new() { Letter = 'v', Ground = "rimstone-ground", Object = "coal-lump-rimstone-small" }, new() { Letter = 'V', Ground = "rimstone-ground", Object = "coal-lump-rimstone-middling" },
            new() { Letter = '3', Ground = "rimstone-ground", Object = "coal-lump-rimstone-great", State = 0 }, new() { Letter = '4', Ground = "rimstone-ground", Object = "coal-lump-rimstone-great", State = 1 },
        ];
        RingPool Water(int least, int most) => new() { Letter = 'w', On = 'a', BlobsLeast = 2, BlobsMost = 4, AcrossLeast = 1, AcrossMost = 2, DownLeast = 1, DownMost = 1, StepLeast = 1, StepMost = 1, Strays = 2, Least = 6, Inset = 1, ManyLeast = least, ManyMost = most };
        RingStrewn floats = new() { Letter = 'F', On = 'w', OneIn = 9, Most = 3, Apart = 3 };

        // ---- Slate. Shells by handfuls, as a tide left them; prints; leaves of slate that lean; the fern that is rolled up like the shells; a snail with a light.
        StructureLetter[] leaves =
        [
            new() { Letter = 's', Ground = "slate-ground", Object = "stone-shell" }, new() { Letter = 'q', Ground = "slate-ground", Object = "opal-shell" }, new() { Letter = 'p', Ground = "slate-ground", Object = "stone-print" }, new() { Letter = 'l', Ground = "slate-ground", Object = "slate-leaf" },
            new() { Letter = 'c', Ground = "slate-ground", Object = "curlfern" }, new() { Letter = 'n', Ground = "slate-ground", Life = "lamp-snail" },
            new() { Letter = '1', Ground = "slate-ground", Object = "great-fossil", State = 2 }, new() { Letter = '2', Ground = "slate-ground", Object = "great-fossil", State = 3 }, new() { Letter = '3', Ground = "slate-ground", Object = "great-fossil", State = 0 }, new() { Letter = '4', Ground = "slate-ground", Object = "great-fossil", State = 1 },
            // Iron that has come up through its floor, and now and then lodestone (decision 0203).
            new() { Letter = 'i', Ground = "slate-ground", Object = "iron-lump-slate-small" }, new() { Letter = 'I', Ground = "slate-ground", Object = "iron-lump-slate-middling" },
            new() { Letter = '5', Ground = "slate-ground", Object = "iron-lump-slate-great", State = 0 }, new() { Letter = '6', Ground = "slate-ground", Object = "iron-lump-slate-great", State = 1 },
            new() { Letter = 'y', Ground = "slate-ground", Object = "lodestone-lump-slate-small" }, new() { Letter = 'Y', Ground = "slate-ground", Object = "lodestone-lump-slate-middling" },
        ];

        // ---- Deeprock. Crystals out of the floor by twos and threes, a large one and its small ones, one colour to a neighbourhood; round stones, some broken open; a flower of stone here and there.
        StructureLetter[] gems =
        [
            new() { Letter = 'A', Ground = "deeprock-ground", Object = "crystal-rose" }, new() { Letter = 'B', Ground = "deeprock-ground", Object = "crystal-small-rose" }, new() { Letter = 'i', Ground = "deeprock-ground", Object = "crystal-seed-rose" },
            new() { Letter = 'E', Ground = "deeprock-ground", Object = "geode-rose" }, new() { Letter = 'm', Ground = "deeprock-ground", Object = "round-stone" }, new() { Letter = 'M', Ground = "deeprock-ground", Object = "stone-flower-rose" }, new() { Letter = 'z', Ground = "deeprock-ground", Life = "gem-beetle-rose" },
        ];

        return
        [
            Hollow("rimstone-nook", "Rimstone nook", "rimstone-hollows", "rimstone-wall", 5, rim, new() { AcrossLeast = 3, AcrossMost = 4, DownLeast = 2, DownMost = 3, MoreLeast = 0, MoreMost = 1, BlocksMost = 0 },
                [Some('M', 0, 1, from: 1), Some('n', 0, 2, 2, from: 1, off: "M"), Some('V', 0, 1, from: 1, off: "Mn"), Some('v', 0, 1, 2, from: 1, off: "MnV"), Some('D', 1, 3, from: 1, to: 2), Some('N', 0, 2, 3, from: 2), Some('l', 1, 2, 3, from: 2), Some('c', 0, 2, 3, from: 2), Some('K', 0, 1, from: 2)],
                pool: Water(1, 1) with { In = 1, Of = 2 }),
            Hollow("rimstone-pools", "Rimstone pools", "rimstone-hollows", "rimstone-wall", 6, rim, new() { AcrossLeast = 6, AcrossMost = 8, DownLeast = 5, DownMost = 6, MoreLeast = 1, MoreMost = 3, BlocksMost = 2 },
                [
                    new() { Letter = '1', Rows = ["12"], On = 'a', OneIn = 1, Most = 1, From = 2, In = 1, Of = 3 }, Some('M', 0, 2, 5, from: 1, off: "12", clear: 1), Some('n', 1, 2, 2, from: 1, off: "M12", clear: 1),
                    new() { Letter = '3', Rows = ["34"], On = 'a', OneIn = 1, Most = 1, From = 2, In = 1, Of = 4, Off = "12Mn", Clear = 1 }, Some('V', 0, 1, 5, from: 1, off: "12Mn34"), Some('v', 1, 2, 2, from: 1, off: "12MnV34"),
                    new() { Letter = 'D', On = 'a', Least = 3, Most = 5, GroupLeast = 1, GroupMost = 3, Spread = 1, GroupsApart = 5, To = 2 },
                    Some('N', 2, 4, 4, from: 2),
                    Some('l', 3, 5, 3, from: 2, off: "l", clear: 1, near: "w", within: 3), Some('c', 3, 5, 3, from: 2, near: "w", within: 4), Some('K', 2, 3, 5, from: 2, near: "w", within: 4),
                    floats,
                ],
                pool: Water(1, 1) with { BlobsLeast = 3, BlobsMost = 5, DownMost = 2, StepMost = 2, AcrossLeast = 2, AcrossMost = 2, Least = 12, Always = true }, more: [Water(2, 3)]),

            Hollow("slate-nook", "Slate nook", "slate-hollows", "slate-wall", 8, leaves, new() { AcrossLeast = 3, AcrossMost = 4, DownLeast = 3, DownMost = 3, MoreLeast = 0, MoreMost = 1, BlocksMost = 0 },
                [Some('I', 0, 1, from: 1), Some('i', 0, 2, 2, from: 1, off: "I"), Some('y', 1, 1, from: 1, off: "Ii") with { In = 1, Of = 5 }, Some('s', 1, 3), Some('q', 0, 1), Some('p', 1, 2, 3), Some('c', 0, 2, 2, from: 1, to: 2), Some('l', 0, 1, to: 2), Some('n', 0, 1, from: 2)]),
            Hollow("slate-hollow", "Fossil hollow", "slate-hollows", "slate-wall", 5, leaves, new() { AcrossLeast = 6, AcrossMost = 8, DownLeast = 5, DownMost = 6, MoreLeast = 1, MoreMost = 3, BlocksMost = 2 },
                [
                    new() { Letter = '1', Rows = ["12", "34"], On = 'a', OneIn = 1, Most = 1, From = 3, In = 1, Of = 4 },
                    new() { Letter = '5', Rows = ["56"], On = 'a', OneIn = 1, Most = 1, From = 2, In = 1, Of = 3, Off = "1234", Clear = 1 }, Some('I', 0, 2, 5, from: 1, off: "123456"), Some('i', 1, 2, 2, from: 1, off: "123456I"),
                    Some('Y', 1, 1, from: 1, off: "123456Ii") with { In = 1, Of = 5 }, Some('y', 1, 1, from: 1, off: "123456IiY") with { In = 1, Of = 3 },
                    new() { Letter = 's', On = 'a', Least = 3, Most = 5, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 6, Off = "1234", Clear = 1 },
                    Some('q', 1, 3, 5, off: "1234"), Some('p', 4, 7, 4, off: "1234"), new() { Letter = 'l', On = 'a', Least = 2, Most = 4, GroupLeast = 1, GroupMost = 2, Spread = 1, GroupsApart = 5, Off = "1234", Clear = 1 },
                    new() { Letter = 'c', On = 'a', Least = 3, Most = 5, GroupLeast = 1, GroupMost = 3, Spread = 2, Apart = 1, GroupsApart = 5, Off = "1234", Clear = 1 },
                    Some('n', 1, 2, 7, from: 2),
                ]),
            // Trees that turned to stone before there was anybody to see it.
            Hollow("stone-forest", "Stone forest", "stone-forest", "slate-wall", 0, [.. leaves.Take(6), new() { Letter = 'T', Ground = "slate-ground", Object = "opal-tree" }, new() { Letter = 'U', Ground = "slate-ground", Object = "stone-trunk" }, new() { Letter = 'u', Ground = "slate-ground", Object = "stone-length" }],
                new() { AcrossLeast = 9, AcrossMost = 11, DownLeast = 7, DownMost = 8, MoreLeast = 2, MoreMost = 3, BlocksMost = 1 },
                [
                    Some('T', 4, 5, 6, from: 3), Some('U', 5, 7, 4, from: 2, off: "T", clear: 2),
                    // (One that fell lies alone, well away from the next: the owner, 28 December 2026, "a few too many fossilized trunks on the ground next to each other".)
                    Some('u', 1, 3, 9, from: 2, off: "TU", clear: 1),
                    Some('c', 6, 9, 3), Some('p', 8, 12, 3), Some('s', 1, 3, 4), Some('q', 1, 2, 6), Some('n', 1, 2, 8, from: 2),
                ], rareOneIn: 5),

            Hollow("deeprock-nook", "Deeprock nook", "deeprock-hollows", "deeprock-wall", 5, gems, new() { AcrossLeast = 3, AcrossMost = 4, DownLeast = 3, DownMost = 3, MoreLeast = 0, MoreMost = 1, BlocksMost = 0 },
                [Some('A', 1, 2, 3), Some('B', 1, 2, 1, near: "A", within: 2), Some('m', 0, 2, 3), Some('E', 0, 1), Some('M', 0, 1), Some('z', 0, 1, from: 2)]),
            Hollow("deeprock-hollow", "Crystal hollow", "deeprock-hollows", "deeprock-wall", 6, gems, new() { AcrossLeast = 6, AcrossMost = 8, DownLeast = 5, DownMost = 7, MoreLeast = 1, MoreMost = 3, BlocksMost = 2 },
                [
                    Some('A', 6, 9, 4), Some('B', 5, 8, 1, near: "A", within: 1), Some('E', 1, 2, 7), Some('m', 2, 4, 3), Some('M', 3, 5, 4, from: 2), Some('z', 1, 3, 6, from: 2),
                ]),
            // Flowers of stone in beds, a colour to each, and beetles that go from one to the next as others do in a meadow.
            Hollow("stone-garden", "Stone garden", "stone-garden", "deeprock-wall", 0, gems, new() { AcrossLeast = 9, AcrossMost = 11, DownLeast = 7, DownMost = 8, MoreLeast = 2, MoreMost = 3, BlocksMost = 1 },
                [
                    new() { Letter = 'M', On = 'a', Least = 6, Most = 8, GroupLeast = 6, GroupMost = 10, Spread = 2, GroupsApart = 6, From = 2 },
                    Some('i', 14, 20, 1, near: "M", within: 2), Some('A', 4, 6, 4, to: 2, off: "M", clear: 2), Some('B', 3, 5, 1, near: "A", within: 1), Some('E', 1, 2, 9, off: "M", clear: 1), Some('m', 2, 3, 4, off: "M", clear: 1), Some('z', 5, 7, 3, near: "M", within: 2),
                ], rareOneIn: 4),

            // ---- Marble. One flat light stone; it is for that that one comes.
            Hall("white-marble-hall", "White marble hall", "white-marble", "white-marble-wall", "sky-white-marble"), Hall("rose-marble-hall", "Rose marble hall", "rose-marble", "rose-marble-wall", "sky-rose-marble"), Hall("navy-marble-hall", "Night marble hall", "navy-marble", "navy-marble-wall", "sky-navy-marble"),
        ];
    }

    static StructureKind Hall(string name, string title, string biome, string rock, string ground) =>
        Hollow(name, title, biome, rock, 0, [], new() { AcrossLeast = 8, AcrossMost = 10, DownLeast = 6, DownMost = 8, MoreLeast = 2, MoreMost = 3, BlocksLeast = 2, BlocksMost = 4, DeepBlocks = false }, [], ground: ground);
}
