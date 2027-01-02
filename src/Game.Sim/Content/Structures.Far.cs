// Places in the far lands and on the isles (milestone 30; Structures.cs is the hub): what the owner saw in the pictures of each land ("AMAZING starting point for new lands"), laid by rule, never the same twice. Nothing is done in any of them: each is a spot one is glad to have come upon, where somebody lives or has been.
//
//   snow-camp      Whitefell: a house of snow with a light in it by a frozen pond, a sled, somebody's snowman, a hole to fish in; penguins
//   old-jetty      Reedmere: boards out into the water, and a punt with a lamp on it
//   cap-ring       the Underglow: great caps round black water
//   breathing-hill the isle of fire: cones that breathe, close together, poppies between them
//   giants-sword   the isle of fire, once: it came down here, and nobody has come back for it
//   palm-fall      the palm isle: water out of the rock, and what grows where it is wet
//   old-fig        the palm isle: a tree that is a wood by itself
//   hammock        the palm isle, near the sea
//   lighthouse     a quiet isle, by its shore, once on each; a bench to look from
//   sheepfold      a quiet isle

namespace Game.Content;

public static partial class Structures
{
    // The letters of a thing that lies over several tiles, row by row from the north, each with the part it is (Tiles.PartState, which cannot be asked while the tables are being made).
    static IEnumerable<StructureLetter> Parts(string thing, string ground, params string[] rows) =>
        rows.SelectMany((row, j) => row.Select((letter, i) => new StructureLetter { Letter = letter, Ground = ground, Object = thing, State = (byte)((rows.Length - 1 - j) * row.Length + i) }));

    static StructureKind[] FarPlaces() =>
    [
        new()
        {
            Name = "snow-camp", Title = "Snow house", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = "whitefell", OneIn = 4 }],
            Legend =
            [
                new() { Letter = 's', Ground = "snow" }, new() { Letter = 'i', Ground = "pond-ice" }, new() { Letter = 'x', Ground = "frozen-earth" }, .. Parts("igloo", "snow", "ABD", "EFH"), .. Parts("loaded-sled", "snow", "JK"),
                new() { Letter = 'M', Ground = "snow", Object = "snowman" }, new() { Letter = 'I', Ground = "pond-ice", Object = "ice-hole" }, new() { Letter = 'T', Ground = "snow", Object = "snow-fir" }, new() { Letter = 'y', Ground = "snow", Object = "young-snow-fir" },
                new() { Letter = 'z', Ground = "snow", Object = "snow-boulder" }, new() { Letter = 'c', Ground = "snow", Object = "crocus" }, new() { Letter = 'v', Ground = "snow", Object = "blue-crocus" }, new() { Letter = 'm', Ground = "frozen-earth", Object = "rime-grass" },
                new() { Letter = 'n', Ground = "snow", Object = "frostberry" }, new() { Letter = 'N', Ground = "snow", Object = "snow-stump" }, new() { Letter = 'p', Ground = "pond-ice", Life = "penguin" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 8, Largest = 10, Step = 5, Strays = 2, Lies = RingLies.Across, Doors = 2, Bands = [new('s', 0)],
                Patches =
                [
                    new() { Letter = 'i', On = 's', BlobsLeast = 3, BlobsMost = 5, AcrossLeast = 3, AcrossMost = 5, DownLeast = 2, DownMost = 4, StepLeast = 2, StepMost = 3, Strays = 1, Inset = 3, Least = 42, Middle = true, Always = true },
                    new() { Letter = 'x', On = 's', BlobsLeast = 2, BlobsMost = 3, AcrossLeast = 1, AcrossMost = 2, DownLeast = 1, DownMost = 2, StepLeast = 1, StepMost = 1, Least = 5, Inset = 2, ManyLeast = 1, ManyMost = 2 },
                ],
                Strewn =
                [
                    new() { Letter = 'A', Rows = ["?ss?", "ABDs", "EFHs", "ssss"], On = 's', OneIn = 1, Most = 1, Near = "i", Within = 3, From = 2 },
                    new() { Letter = 'A', Rows = ["ABD", "EFH"], On = 's', OneIn = 1, Most = 1, Near = "i", Within = 6, Else = true },
                    new() { Letter = 'J', Rows = ["JK"], On = 's', OneIn = 1, Most = 1, Near = "EFH", Within = 5, Off = "EFH", Clear = 1 },
                    new() { Letter = 'M', On = 's', Least = 1, Most = 1, Near = "EFH", Within = 5, Off = "ABDEFHJK", Clear = 1 },
                    new() { Letter = 'I', On = 'i', Least = 1, Most = 1, From = 2 },
                    new() { Letter = 'p', On = 'i', Least = 3, Most = 5, Near = "I", Within = 3, Off = "I", Clear = 1 },
                    new() { Letter = 'T', On = 's', OneIn = 3, Most = 12, Apart = 3, To = 3, Off = "ABDEFHJKMi", Clear = 2 },
                    new() { Letter = 'y', On = 's', OneIn = 5, Most = 6, Apart = 3, Near = "T", Within = 3, Off = "ABDEFHJKMTi", Clear = 1 },
                    new() { Letter = 'z', On = 's', Least = 2, Most = 4, GroupLeast = 1, GroupMost = 2, GroupsApart = 5, Off = "ABDEFHJK", Clear = 1 },
                    new() { Letter = 'N', On = 's', Least = 1, Most = 2, Apart = 5, Near = "T", Within = 3, Off = "ABDEFHJKM", Clear = 1 },
                    new() { Letter = 'm', On = 'x', OneIn = 2, Most = 12 },
                    new() { Letter = 'c', On = 's', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 5, Spread = 2, GroupsApart = 4, Off = "EFH", Clear = 2 }, new() { Letter = 'v', On = 's', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4, Off = "EFH", Clear = 2 },
                    new() { Letter = 'n', On = 's', Least = 1, Most = 2, Apart = 6, Off = "EFH", Clear = 2 },
                ],
            },
        },
        new()
        {
            Name = "old-jetty", Title = "Old jetty", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = "reedmere", OneIn = 4 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "marsh-grass" }, new() { Letter = 'p', Ground = "peat" }, new() { Letter = 'w', Ground = "bog-water" }, new() { Letter = 'J', Ground = "bog-landing" }, .. Parts("punt", "bog-water", "AB"), .. Parts("marsh-log", "marsh-grass", "DE"),
                new() { Letter = 'T', Ground = "marsh-grass", Object = "willow" }, new() { Letter = 'q', Ground = "bog-water", Object = "drowned-tree" }, new() { Letter = 'N', Ground = "peat", Object = "marsh-stump" }, new() { Letter = 'c', Ground = "bog-water", Object = "cattails" },
                new() { Letter = 'v', Ground = "marsh-grass", Object = "cattails" }, new() { Letter = 'l', Ground = "bog-water", Object = "mere-lily" }, new() { Letter = 'u', Ground = "bog-water", Object = "duckweed" }, new() { Letter = 'n', Ground = "marsh-grass", Object = "cotton-grass" },
                new() { Letter = 'y', Ground = "marsh-grass", Object = "marsh-marigold" }, new() { Letter = 'x', Ground = "marsh-grass", Object = "loosestrife" }, new() { Letter = 'i', Ground = "marsh-grass", Object = "blue-flag" }, new() { Letter = 'H', Ground = "marsh-grass", Object = "marsh-tuft" },
                new() { Letter = 'z', Ground = "marsh-grass", Object = "marsh-dock" },
            ],
            Ringed = new()
            {
                Lobes = 3, Smallest = 7, Largest = 9, Step = 5, Strays = 2, Lies = RingLies.Across, Doors = 2, Bands = [new('m', 0)],
                Pool = new() { Letter = 'w', On = 'm', BlobsLeast = 4, BlobsMost = 6, AcrossLeast = 3, AcrossMost = 5, DownLeast = 3, DownMost = 4, StepLeast = 2, StepMost = 3, Strays = 1, Inset = 2, Least = 80, Middle = true, Always = true },
                Patches = [new() { Letter = 'p', On = 'm', BlobsLeast = 2, BlobsMost = 4, AcrossLeast = 2, AcrossMost = 3, DownLeast = 1, DownMost = 2, StepLeast = 1, StepMost = 2, Least = 8, Inset = 1, ManyLeast = 2, ManyMost = 3 }],
                Strewn =
                [
                    new() { Letter = 'J', Rows = ["J", "J", "J", "J"], On = 'w', OneIn = 1, Most = 1, Where = RingWhere.FromBank }, new() { Letter = 'J', Rows = ["J", "J", "J"], On = 'w', OneIn = 1, Most = 1, Where = RingWhere.FromBank, Else = true }, new() { Letter = 'J', Rows = ["J", "J"], On = 'w', OneIn = 1, Most = 1, Where = RingWhere.FromBank, Else = true },
                    new() { Letter = 'A', Rows = ["AB"], On = 'w', OneIn = 1, Most = 1, Near = "J", Within = 1, From = 2 }, new() { Letter = 'A', Rows = ["AB"], On = 'w', OneIn = 1, Most = 1, Near = "J", Within = 2, Else = true },
                    new() { Letter = 'q', On = 'w', Least = 1, Most = 2, Apart = 6, Off = "JAB", Clear = 2, From = 2 },
                    new() { Letter = 'c', On = 'w', Least = 4, Most = 6, GroupLeast = 3, GroupMost = 6, Spread = 2, GroupsApart = 4, To = 2, Off = "JAB", Clear = 1 },
                    new() { Letter = 'v', On = 'm', Least = 2, Most = 4, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4, Near = "w", Within = 1, Off = "J", Clear = 2 },
                    new() { Letter = 'l', On = 'w', Least = 3, Most = 5, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 3, From = 2, Off = "JAB", Clear = 1 }, new() { Letter = 'u', On = 'w', Least = 2, Most = 4, GroupLeast = 3, GroupMost = 7, Spread = 2, GroupsApart = 4, Off = "JAB", Clear = 1 },
                    new() { Letter = 'T', On = 'm', Least = 2, Most = 4, Apart = 5, Off = "Jw", Clear = 1 }, new() { Letter = 'D', Rows = ["DE"], On = 'm', Least = 0, Most = 1, Off = "JT", Clear = 2 }, new() { Letter = 'N', On = 'p', Least = 0, Most = 1 },
                    new() { Letter = 'n', On = 'm', Least = 2, Most = 3, GroupLeast = 3, GroupMost = 6, Spread = 2, GroupsApart = 5 }, new() { Letter = 'x', On = 'm', Least = 1, Most = 3, GroupLeast = 3, GroupMost = 5, Spread = 2, GroupsApart = 5 },
                    new() { Letter = 'y', On = 'm', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 5, Spread = 2, GroupsApart = 5, Near = "w", Within = 3 }, new() { Letter = 'i', On = 'm', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 5, Near = "w", Within = 3 },
                    new() { Letter = 'H', On = 'm', Least = 4, Most = 8, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 3 }, new() { Letter = 'z', On = 'm', Least = 1, Most = 3, Apart = 5 },
                ],
            },
        },
        new()
        {
            Name = "cap-ring", Title = "Ring of caps", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = "underglow", OneIn = 5 }],
            Legend =
            [
                new() { Letter = 'a', Ground = "threadsoil" }, new() { Letter = 'w', Ground = "blind-water" }, new() { Letter = 'A', Ground = "threadsoil", Object = "blue-great-cap" }, new() { Letter = 'B', Ground = "threadsoil", Object = "violet-great-cap" }, new() { Letter = 'D', Ground = "threadsoil", Object = "teal-great-cap" },
                new() { Letter = 'l', Ground = "threadsoil", Object = "lantern-stalk" }, new() { Letter = 'v', Ground = "threadsoil", Object = "lantern-stalk-violet" }, new() { Letter = 'm', Ground = "threadsoil", Object = "pale-fern" }, new() { Letter = 'p', Ground = "threadsoil", Object = "puffball" },
                new() { Letter = 's', Ground = "threadsoil", Object = "blue-small-caps" }, new() { Letter = 'x', Ground = "threadsoil", Object = "violet-small-caps" }, new() { Letter = 'y', Ground = "threadsoil", Object = "teal-small-caps" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 7, Largest = 9, Step = 3, Strays = 1, Lies = RingLies.Across, Doors = 2, Bands = [new('a', 0)],
                Pool = new() { Letter = 'w', On = 'a', BlobsLeast = 3, BlobsMost = 4, AcrossLeast = 3, AcrossMost = 4, DownLeast = 2, DownMost = 3, StepLeast = 1, StepMost = 2, Strays = 1, Inset = 4, Least = 26, Middle = true, Always = true },
                Strewn =
                [
                    // They stand round it, and near enough to be seen in it.
                    new() { Letter = 'A', On = 'a', OneIn = 1, Most = 4, Apart = 5, Near = "w", Within = 3, Off = "w", Clear = 1, Side = 1, Mix = 1 }, new() { Letter = 'B', On = 'a', OneIn = 1, Most = 4, Apart = 5, Near = "w", Within = 3, Off = "wA", Clear = 1, Side = -1, Mix = 1 }, new() { Letter = 'D', On = 'a', Least = 1, Most = 2, Apart = 6, Off = "wAB", Clear = 3 },
                    new() { Letter = 'l', On = 'a', Least = 4, Most = 7, Apart = 2, Near = "w", Within = 1 }, new() { Letter = 'v', On = 'a', Least = 3, Most = 5, Apart = 2, Near = "w", Within = 2 },
                    new() { Letter = 's', On = 'a', Least = 2, Most = 4, GroupLeast = 2, GroupMost = 4, Spread = 1, GroupsApart = 3, Near = "A", Within = 2 }, new() { Letter = 'x', On = 'a', Least = 2, Most = 4, GroupLeast = 2, GroupMost = 4, Spread = 1, GroupsApart = 3, Near = "B", Within = 2 }, new() { Letter = 'y', On = 'a', Least = 1, Most = 3, GroupLeast = 2, GroupMost = 3, Spread = 1, GroupsApart = 3, Near = "D", Within = 2 },
                    new() { Letter = 'm', On = 'a', Least = 2, Most = 4, GroupLeast = 2, GroupMost = 5, Spread = 2, GroupsApart = 4 }, new() { Letter = 'p', On = 'a', Least = 2, Most = 3, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 4 },
                ],
            },
        },
        new()
        {
            Name = "breathing-hill", Title = "Breathing ground", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = "isle-of-fire", OnIsle = 4 }],
            Legend =
            [
                new() { Letter = 'a', Ground = "cinder" }, new() { Letter = 'V', Ground = "cinder", Object = "vent" }, new() { Letter = 'q', Ground = "cinder", Object = "fire-poppy" }, new() { Letter = 'z', Ground = "cinder", Object = "glass-spikes" }, new() { Letter = 'T', Ground = "cinder", Object = "burnt-tree" }, new() { Letter = 'H', Ground = "cinder", Object = "horned-skull" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 6, Largest = 8, Step = 4, Strays = 2, Lies = RingLies.Either, Doors = 2, Bands = [new('a', 0)],
                Strewn =
                [
                    new() { Letter = 'V', On = 'a', Least = 5, Most = 8, Apart = 3, From = 2 }, new() { Letter = 'H', On = 'a', Least = 1, Most = 1, Off = "V", Clear = 1 },
                    new() { Letter = 'q', On = 'a', Least = 3, Most = 5, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4, Near = "V", Within = 2 }, new() { Letter = 'z', On = 'a', Least = 2, Most = 4, GroupLeast = 1, GroupMost = 3, Spread = 1, GroupsApart = 4, To = 3 }, new() { Letter = 'T', On = 'a', Least = 1, Most = 3, Apart = 5, Off = "VH", Clear = 1 },
                ],
            },
        },
        new()
        {
            Name = "giants-sword", Title = "A giant's sword", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = "isle-of-fire", OnIsle = 1 }],
            Legend =
            [
                new() { Letter = 'a', Ground = "cinder" }, new() { Letter = 'w', Ground = "lava" }, .. Parts("great-sword", "lava", "ABD"), .. Parts("lava-crag", "lava", "MN"), new() { Letter = 'n', Ground = "lava", Object = "lava-rock" }, new() { Letter = 'V', Ground = "cinder", Object = "vent" }, new() { Letter = 'z', Ground = "cinder", Object = "glass-spikes" }, new() { Letter = 'T', Ground = "cinder", Object = "burnt-tree" }, new() { Letter = 'H', Ground = "cinder", Object = "horned-skull" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 9, Largest = 10, Step = 4, Strays = 1, Lies = RingLies.Across, Doors = 2, Bands = [new('a', 0)],
                Pool = new() { Letter = 'w', On = 'a', BlobsLeast = 4, BlobsMost = 5, AcrossLeast = 4, AcrossMost = 5, DownLeast = 3, DownMost = 4, StepLeast = 2, StepMost = 3, Strays = 1, Inset = 3, Least = 70, Middle = true, Always = true },
                Strewn =
                [
                    new() { Letter = 'A', Rows = ["ABD"], On = 'w', OneIn = 1, Most = 1, Where = RingWhere.Heart }, new() { Letter = 'M', Rows = ["MN"], On = 'w', OneIn = 1, Most = 2, Apart = 7, Off = "ABDa", Clear = 3 },
                    new() { Letter = 'n', On = 'w', Least = 4, Most = 7, GroupLeast = 1, GroupMost = 3, Spread = 3, Apart = 2, GroupsApart = 4, Off = "ABDMNa", Clear = 1 }, new() { Letter = 'V', On = 'a', Least = 2, Most = 3, Apart = 7 }, new() { Letter = 'H', On = 'a', Least = 1, Most = 2, Apart = 6, Near = "w", Within = 1, Off = "V", Clear = 1 },
                    new() { Letter = 'z', On = 'a', Least = 4, Most = 6, GroupLeast = 1, GroupMost = 3, Spread = 1, GroupsApart = 4 }, new() { Letter = 'T', On = 'a', Least = 3, Most = 5, Apart = 5, Off = "VH", Clear = 1 },
                ],
            },
        },
        new()
        {
            Name = "palm-fall", Title = "Waterfall", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = "palm-isle", OnIsle = 5 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "jungle-grass" }, new() { Letter = 'w', Ground = "spring-water" }, new() { Letter = 'K', Wall = "jungle-wall" }, new() { Letter = 'Y', Ground = "jungle-grass", Wall = "spring-wall", State = Tiles.SpringInJungle },
                new() { Letter = 'T', Ground = "jungle-grass", Object = "greatfern" }, new() { Letter = 'B', Ground = "jungle-grass", Object = "banana" }, new() { Letter = 's', Ground = "jungle-grass", Object = "shield-leaf" }, new() { Letter = 'n', Ground = "jungle-grass", Object = "fern" },
                new() { Letter = 'x', Ground = "jungle-grass", Object = "hibiscus" }, new() { Letter = 'y', Ground = "jungle-grass", Object = "gold-hibiscus" }, new() { Letter = 'p', Ground = "jungle-grass", Object = "pineapple" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 8, Largest = 9, Step = 4, Strays = 1, Lies = RingLies.Across, Doors = 2, Bands = [new('m', 0)],
                Pool = new() { Letter = 'w', On = 'm', BlobsLeast = 3, BlobsMost = 4, AcrossLeast = 3, AcrossMost = 4, DownLeast = 2, DownMost = 3, StepLeast = 1, StepMost = 2, Strays = 1, Inset = 3, Least = 34, Middle = true, Always = true },
                Strewn =
                [
                    new() { Letter = 'Y', Rows = ["?KKKKKK?", "KKKKKKKK", "KKKYYYKK"], On = 'm', OneIn = 1, Most = 1, Where = RingWhere.Outcrop }, new() { Letter = 'Y', Rows = ["?KKKK?", "KKYYKK"], On = 'm', OneIn = 1, Most = 1, Where = RingWhere.Outcrop, Else = true }, new() { Letter = 'Y', Rows = ["KKK", "KYK"], On = 'm', OneIn = 1, Most = 1, Where = RingWhere.Outcrop, Else = true },
                    new() { Letter = 'T', On = 'm', Least = 4, Most = 6, Apart = 4, Off = "wKY", Clear = 1 }, new() { Letter = 'B', On = 'm', Least = 2, Most = 4, Apart = 3, Off = "wKYT", Clear = 1 },
                    new() { Letter = 's', On = 'm', Least = 3, Most = 5, GroupLeast = 3, GroupMost = 6, Spread = 2, GroupsApart = 4, Near = "wK", Within = 3 }, new() { Letter = 'n', On = 'm', Least = 3, Most = 5, GroupLeast = 2, GroupMost = 5, Spread = 2, GroupsApart = 4 },
                    new() { Letter = 'x', On = 'm', Least = 3, Most = 5, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4 }, new() { Letter = 'y', On = 'm', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4 }, new() { Letter = 'p', On = 'm', Least = 1, Most = 3, Apart = 5 },
                ],
            },
        },
        new()
        {
            Name = "old-fig", Title = "Old fig", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = "palm-isle", OnIsle = 2 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "jungle-grass" }, .. Parts("banyan", "jungle-grass", "ABDE", "FHIJ"), new() { Letter = 's', Ground = "jungle-grass", Object = "shield-leaf" }, new() { Letter = 'n', Ground = "jungle-grass", Object = "fern" }, new() { Letter = 'x', Ground = "jungle-grass", Object = "hibiscus" },
                new() { Letter = 'u', Ground = "jungle-grass", Life = "parrot" }, new() { Letter = 'v', Ground = "jungle-grass", Life = "parrot-blue" }, new() { Letter = 'q', Ground = "jungle-grass", Life = "tortoise" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 7, Largest = 8, Step = 3, Strays = 1, Lies = RingLies.Across, Doors = 2, Bands = [new('m', 0)],
                Strewn =
                [
                    new() { Letter = 'A', Rows = ["ABDE", "FHIJ"], On = 'm', OneIn = 1, Most = 1, Where = RingWhere.Heart }, new() { Letter = 'u', On = 'm', Least = 1, Most = 2, Near = "FHIJ", Within = 4 }, new() { Letter = 'v', On = 'm', Least = 1, Most = 1, Near = "FHIJ", Within = 5 }, new() { Letter = 'q', On = 'm', Least = 1, Most = 1, Off = "FHIJ", Clear = 2 },
                    new() { Letter = 's', On = 'm', Least = 3, Most = 5, GroupLeast = 2, GroupMost = 5, Spread = 2, GroupsApart = 4, Off = "FHIJ", Clear = 2 }, new() { Letter = 'n', On = 'm', Least = 3, Most = 4, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4, Off = "FHIJ", Clear = 1 }, new() { Letter = 'x', On = 'm', Least = 2, Most = 4, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4, Off = "FHIJ", Clear = 2 },
                ],
            },
        },
        new()
        {
            Name = "hammock", Title = "Hammock", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = "palm-isle", OnIsle = 2, ByShore = (11, 24) }],
            Legend =
            [
                new() { Letter = 'm', Ground = "jungle-grass" }, .. Parts("hammock", "jungle-grass", "ABD"), new() { Letter = 'Q', Ground = "jungle-grass", Object = "greatfern" }, new() { Letter = 'T', Ground = "jungle-grass", Object = "greatfern" }, new() { Letter = 'x', Ground = "jungle-grass", Object = "hibiscus" }, new() { Letter = 'y', Ground = "jungle-grass", Object = "gold-hibiscus" }, new() { Letter = 'p', Ground = "jungle-grass", Object = "pineapple" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 5, Largest = 6, Step = 3, Strays = 1, Lies = RingLies.Across, Doors = 2, Bands = [new('m', 0)],
                Strewn =
                [
                    new() { Letter = 'A', Rows = ["QABDQ"], On = 'm', OneIn = 1, Most = 1, Where = RingWhere.Heart }, new() { Letter = 'T', On = 'm', Least = 1, Most = 2, Apart = 5, Off = "ABDQ", Clear = 3 },
                    new() { Letter = 'x', On = 'm', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4, Off = "ABD", Clear = 1 }, new() { Letter = 'y', On = 'm', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4, Off = "ABD", Clear = 1 }, new() { Letter = 'p', On = 'm', Least = 1, Most = 2, Apart = 4 },
                ],
            },
        },
        new()
        {
            Name = "lighthouse", Title = "Lighthouse", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = "quiet-isle", OnIsle = 1, ByShore = (11, 22) }],
            Legend =
            [
                new() { Letter = 'm', Ground = "sky-grass" }, .. Parts("lighthouse", "sky-grass", "ABD", "EFH"), .. Parts("sea-bench", "sky-grass", "JK"), new() { Letter = 'x', Ground = "sky-grass", Object = "flowers" }, new() { Letter = 'y', Ground = "sky-grass", Object = "flowers-violet" }, new() { Letter = 'v', Ground = "sky-grass", Object = "flowers-white" }, new() { Letter = 'n', Ground = "sky-grass", Object = "tall-grass" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 6, Largest = 7, Step = 3, Strays = 1, Lies = RingLies.Across, Doors = 2, Bands = [new('m', 0)],
                Strewn =
                [
                    new() { Letter = 'A', Rows = ["ABD", "EFH"], On = 'm', OneIn = 1, Most = 1, Where = RingWhere.Heart }, new() { Letter = 'J', Rows = ["JK"], On = 'm', OneIn = 1, Most = 1, Near = "EFH", Within = 5, Off = "ABDEFH", Clear = 2 },
                    new() { Letter = 'x', On = 'm', Least = 2, Most = 3, GroupLeast = 3, GroupMost = 5, Spread = 2, GroupsApart = 4, Off = "EFHJK", Clear = 1 }, new() { Letter = 'y', On = 'm', Least = 1, Most = 3, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4, Off = "EFHJK", Clear = 1 }, new() { Letter = 'v', On = 'm', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 4, Off = "EFHJK", Clear = 1 },
                    new() { Letter = 'n', On = 'm', Least = 2, Most = 4, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 3, Off = "EFHJK", Clear = 1 },
                ],
            },
        },
        new()
        {
            Name = "sheepfold", Title = "Sheepfold", Form = StructureForm.Ringed, Small = true, Sites = [new() { Biome = "quiet-isle", OnIsle = 1 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "sky-grass" }, new() { Letter = 'F', Ground = "sky-grass", Object = "fence" }, new() { Letter = 'u', Ground = "sky-grass", Life = "sheep" }, new() { Letter = 'v', Ground = "sky-grass", Life = "lamb" }, new() { Letter = 'p', Ground = "sky-grass", Life = "sheep" }, new() { Letter = 'T', Ground = "sky-grass", Object = "leaf-tree" },
                new() { Letter = 'x', Ground = "sky-grass", Object = "flowers" }, new() { Letter = 'y', Ground = "sky-grass", Object = "flowers-white" }, new() { Letter = 'n', Ground = "sky-grass", Object = "tall-grass" },
            ],
            Ringed = new()
            {
                Lobes = 2, Smallest = 8, Largest = 9, Step = 4, Strays = 1, Lies = RingLies.Across, Doors = 2, Bands = [new('m', 0)],
                Strewn =
                [
                    new() { Letter = 'F', Rows = ["FFFFFFFFFFF", "FmmmmmmmmmF", "FmummvmmmmF", "FmmmmummumF", "FmmvmmmmmmF", "FmmmmmmummF", "FFFFmmmFFFF"], On = 'm', OneIn = 1, Most = 1, Where = RingWhere.Heart }, new() { Letter = 'F', Rows = ["FFFFFFFFF", "FmmmmmmmF", "FmumvmmmF", "FmmmmmumF", "FmmummmmF", "FFFmmmFFF"], On = 'm', OneIn = 1, Most = 1, Else = true },
                    new() { Letter = 'p', On = 'm', Least = 1, Most = 2, Near = "F", Within = 4, Off = "F", Clear = 1 }, new() { Letter = 'T', On = 'm', Least = 2, Most = 3, Apart = 5, Off = "F", Clear = 2, To = 4 },
                    new() { Letter = 'x', On = 'm', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 5, Spread = 2, GroupsApart = 4 }, new() { Letter = 'y', On = 'm', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 5, Spread = 2, GroupsApart = 4 }, new() { Letter = 'n', On = 'm', Least = 2, Most = 4, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 3 },
                ],
            },
        },
    ];
}
