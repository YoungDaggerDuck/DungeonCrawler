// Everybody of the tavern (decision 0141), a line each: what they do, how they walk, when they sleep, what they like and with whom. FolkKind.cs says what the words mean; what they say is in TavernTalk.cs.

using static Game.Content.TavernSpotKind;

namespace Game.Content;

public static class Folks
{
    static readonly FolkKind[] all =
    [
        // The house.
        new(Folk.Holger, "Holger", "keeps the tavern", FolkSort.House) { Pace = 28, Up = 6.5, ToBed = 25, Voice = 0.72 },
        new(Folk.Berit, "Berit", "cooks", FolkSort.House) { Pace = 30, Up = 5.5, ToBed = 22.5, Voice = 1.08 },
        new(Folk.Liv, "Liv", "serves", FolkSort.House) { Pace = 40, Up = 7, ToBed = 24.5, Voice = 1.22 },
        new(Folk.Nils, "Nils", "sees to the lamps", FolkSort.House) { Pace = 36, Up = 5.5, ToBed = 21.5, Voice = 1.35 },
        new(Folk.Ebbe, "Ebbe", "plays", FolkSort.House) { Pace = 31, Up = 11, ToBed = 25.5, Voice = 1.0, Likes = [(TreeBench, 2), (Fire, 1.6), (Bar, 1.4)], Fond = [Folk.Rosa, Folk.Liv] },

        // Those who live near.
        new(Folk.Knud, "Knud", "old miner", FolkSort.Regular) { Pace = 22, Evenings = 9, Comes = 16.5, Leaves = 22.5, Voice = 0.66, Likes = [(Table, 2.4), (Hearth, 1.6), (Dance, 0), (Cue, 0.2)], Fond = [Folk.Gudrun, Folk.Dagny] },
        new(Folk.Gudrun, "Gudrun", "wins at dice", FolkSort.Regular) { Pace = 23, Evenings = 9, Comes = 16.8, Leaves = 22.4, Voice = 1.16, Tea = true, Likes = [(Table, 2.6), (Dice, 2.0), (Hearth, 1.4), (Dance, 0), (Cue, 0)], Fond = [Folk.Knud, Folk.Frode] },
        new(Folk.Frode, "Frode", "has a cat", FolkSort.Regular) { Pace = 21, Evenings = 9, Comes = 16, Leaves = 22.8, Voice = 0.8, Likes = [(Dice, 5), (Board, 2), (Dance, 0), (Listen, 0.2), (Cue, 0)], Fond = [Folk.Agnete] },
        new(Folk.Agnete, "Agnete", "herbs and books", FolkSort.Regular) { Pace = 24, Evenings = 9, Comes = 16.2, Leaves = 22.8, Voice = 1.12, Tea = true, Likes = [(Dice, 5), (Board, 2), (Reading, 2), (Shelf, 2), (Dance, 0.1)], Fond = [Folk.Frode] },
        new(Folk.Villads, "Villads", "nearly a wizard", FolkSort.Regular) { Pace = 28, Evenings = 9, Comes = 18, Leaves = 24, Voice = 0.86, Likes = [(Reading, 2), (Shelf, 1.8), (Bar, 1.4), (Dance, 0.3)], Fond = [Folk.Asta, Folk.Nanna] },
        new(Folk.Birger, "Birger", "fishes", FolkSort.Regular) { Pace = 27, Evenings = 9, Comes = 17.2, Leaves = 23, Voice = 0.74, Likes = [(Barrel, 3), (Bar, 2), (Bench, 1.4), (Dance, 0.2)], Fond = [Folk.Magnus, Folk.Ulf] },
        new(Folk.Magnus, "Magnus", "captain, no ship", FolkSort.Regular) { Pace = 29, Evenings = 9, Comes = 17.6, Leaves = 24.2, Voice = 0.6, Likes = [(Table, 2), (Bench, 1.8), (Bar, 1.6), (Arm, 2)], Fond = [Folk.Birger, Folk.Bo] },
        new(Folk.Rosa, "Rosa", "dances", FolkSort.Regular) { Pace = 34, Evenings = 9, Comes = 18.4, Leaves = 24.4, Voice = 1.06, Likes = [(Dance, 7), (Listen, 2), (Bar, 1.4)], Fond = [Folk.Ebbe, Folk.Mo] },
        new(Folk.Tilde, "Tilde", "small and brave", FolkSort.Regular) { Pace = 42, Evenings = 9, Comes = 14.5, Leaves = 20.5, Voice = 1.6, Tea = true, Likes = [(Dummy, 5), (Mole, 3), (Donkey, 2), (Bar, 0), (Cards, 0), (Dance, 1.6), (Fire, 1.5)], Fond = [Folk.Signe, Folk.Balder, Folk.Nils] },

        // Those who travel.
        new(Folk.Signe, "Signe", "guard for hire", FolkSort.Traveller) { Pace = 33, Up = 6.5, Voice = 1.0, Likes = [(Dummy, 4), (Bench, 1.8), (Arm, 2), (Bar, 1.3)], Fond = [Folk.Freja, Folk.Tilde] },
        new(Folk.Rune, "Rune", "hunter", FolkSort.Traveller) { Pace = 34, Up = 5.5, ToBed = 22.5, Voice = 0.84, Out = 5, Likes = [(Archery, 5), (Fire, 2.4), (TreeBench, 1.4), (Dance, 0.1)], Fond = [Folk.Freja] },
        new(Folk.Dagny, "Dagny", "goes down first", FolkSort.Traveller) { Pace = 30, Voice = 1.04, Out = 5, Likes = [(Table, 1.6), (Bench, 1.6), (Casks, 0), (Tub, 2.4)], Fond = [Folk.Knud] },
        new(Folk.Ulf, "Ulf", "strong", FolkSort.Traveller) { Pace = 27, Voice = 0.56, Likes = [(Arm, 5), (Bar, 2), (Mole, 2), (Donkey, 2), (Chop, 0)], Fond = [Folk.Birger, Folk.Tilde] },
        new(Folk.Freja, "Freja", "healer", FolkSort.Traveller) { Pace = 30, Voice = 1.14, Tea = true, Likes = [(Reading, 1.8), (TreeBench, 2), (Fire, 1.6), (Arm, 0), (Tub, 1.4)], Fond = [Folk.Signe, Folk.Alma] },
        new(Folk.Pernille, "Pernille", "sells flowers", FolkSort.Traveller) { Out = 0, Pace = 30, Voice = 1.24, Tea = true, Likes = [(TreeBench, 2.2), (Pumpkins, 2), (Listen, 1.6)], Fond = [Folk.Alma, Folk.Lone] },
        new(Folk.Mikkel, "Mikkel", "pedlar", FolkSort.Traveller) { Out = 0, Pace = 30, Voice = 1.02, Likes = [(Cards, 2), (Bar, 1.6)], Fond = [Folk.Torben, Folk.Kaj] },
        new(Folk.Yrsa, "Yrsa", "sells spices", FolkSort.Traveller) { Out = 0, Pace = 30, Voice = 1.1, Likes = [(Table, 1.6), (Dance, 1.8), (Fire, 1.4)], Fond = [Folk.Pernille] },
        new(Folk.Bo, "Bo", "draws maps", FolkSort.Traveller) { Pace = 28, Voice = 1.12, Out = 4, Likes = [(Write, 2.4), (Desk, 4), (Notices, 2.4), (Table, 1.4)], Fond = [Folk.Magnus, Folk.Edda] },
        new(Folk.Torben, "Torben", "changes coins", FolkSort.Traveller) { Out = 0, Pace = 25, Voice = 0.92, Likes = [(Cards, 4), (Bar, 1.4), (Dance, 0.1), (Barrel, 0.4)], Fond = [Folk.Odd, Folk.Mikkel] },
        new(Folk.Odd, "Odd", "one eye, three stories", FolkSort.Traveller) { Pace = 28, Voice = 0.78, Likes = [(Cards, 3.4), (Cue, 1.8), (Barrel, 1.4)], Fond = [Folk.Torben, Folk.Asta] },
        new(Folk.Jonas, "Jonas", "monk", FolkSort.Traveller) { Pace = 24, Up = 5, ToBed = 21.5, Voice = 0.9, Tea = true, Likes = [(TreeBench, 3), (Hearth, 2), (Garden, 0), (Tub, 2), (Arm, 0), (Cards, 0.3)], Fond = [Folk.Eske] },
        new(Folk.Ida, "Ida", "just married", FolkSort.Traveller) { Pace = 30, Up = 9, Voice = 1.2, With = Folk.Emil, Likes = [(Dance, 3), (TreeBench, 2.4), (Listen, 1.6), (Fire, 1.8)], Fond = [Folk.Emil] },
        new(Folk.Emil, "Emil", "just married too", FolkSort.Traveller) { Pace = 30, Up = 9, Voice = 1.0, With = Folk.Ida, Likes = [(Dance, 2), (TreeBench, 2.4), (Fire, 1.8)], Fond = [Folk.Ida] },
        new(Folk.Lone, "Lone", "paints", FolkSort.Traveller) { Pace = 29, Up = 8.5, Voice = 1.08, Likes = [(Easel, 9), (Listen, 1.4), (Table, 1.4)], Fond = [Folk.Edda, Folk.Pernille] },
        new(Folk.Asta, "Asta", "sees what comes", FolkSort.Traveller) { Pace = 26, Up = 10, ToBed = 25, Voice = 1.0, Tea = true, Likes = [(Cards, 4), (Fire, 1.6), (Dance, 0.3)], Fond = [Folk.Villads, Folk.Odd] },
        new(Folk.Kaj, "Kaj", "tinkers", FolkSort.Traveller) { Out = 0, Pace = 28, Voice = 0.94, Likes = [(Kettle, 0), (Table, 1.8), (Barrel, 1.6), (Desk, 1.6)], Fond = [Folk.Mikkel, Folk.Villads] },
        new(Folk.Balder, "Balder", "the last old knight", FolkSort.Traveller) { Pace = 22, Up = 6, ToBed = 22, Voice = 0.68, Likes = [(Dummy, 2), (Hearth, 2.4), (Bench, 1.6), (Board, 2)], Fond = [Folk.Tilde, Folk.Signe] },
        new(Folk.Edda, "Edda", "writes it all down", FolkSort.Traveller) { Pace = 30, Voice = 1.14, Likes = [(Desk, 6), (Write, 3), (Hearth, 1.4), (Shelf, 2)], Fond = [Folk.Lone, Folk.Bo] },
        new(Folk.Osvald, "Osvald", "cheese", FolkSort.Traveller) { Out = 0, Pace = 26, Voice = 0.88, Likes = [(Bar, 2), (Bench, 1.6), (Dance, 0.6)], Fond = [Folk.Berit, Folk.Ulf] },
        new(Folk.Mo, "Mo", "bees and dancing", FolkSort.Traveller) { Pace = 33, Voice = 1.04, Likes = [(Dance, 4), (Pumpkins, 1.6), (Listen, 2)], Fond = [Folk.Rosa] },
        new(Folk.Viggo, "Viggo", "late with the post", FolkSort.Traveller) { Pace = 42, Voice = 1.18, Out = 6, Likes = [(Notices, 3), (Bench, 1.6), (Cue, 1.6), (Darts, 1.6)], Fond = [Folk.Liv, Folk.Edda] },
        new(Folk.Alma, "Alma", "counts the stars", FolkSort.Traveller) { Pace = 29, Up = 11, ToBed = 26.5, Voice = 1.16, Tea = true, Likes = [(TreeBench, 2), (Reading, 1.8), (Fire, 2.2)], Fond = [Folk.Freja, Folk.Nanna] },
        new(Folk.Theo, "Theo", "would like to dance", FolkSort.Traveller) { Pace = 33, Voice = 0.9, Likes = [(Dance, 5), (Listen, 2), (Bar, 1.6)], Fond = [Folk.Rosa] },
        new(Folk.Hjalmar, "Hjalmar", "forester", FolkSort.Traveller) { Pace = 26, Up = 6, Voice = 0.62, Out = 4, Likes = [(Bench, 2), (Arm, 2.4), (Fire, 2), (Dance, 0.4)], Fond = [Folk.Ulf, Folk.Eske] },
        new(Folk.Nanna, "Nanna", "with Fru Hansen", FolkSort.Traveller) { Pace = 23, Up = 6.5, ToBed = 21.5, Voice = 1.26, Tea = true, Likes = [(Hearth, 2), (Table, 1.6), (Well, 1.6), (Dance, 0.1), (Arm, 0)], Fond = [Folk.Gudrun, Folk.Knud] },
        new(Folk.Eske, "Eske", "shepherd", FolkSort.Traveller) { Pace = 26, Up = 5.5, ToBed = 22, Voice = 0.86, Out = 4, Likes = [(Fire, 2.4), (Table, 1.6), (Donkey, 1.6), (Dance, 0.2)], Fond = [Folk.Jonas, Folk.Hjalmar] },

        // And one more who lives near, and is there by day too: she sells nets, buys what was caught, and keeps a book of it (decision 0270).
        new(Folk.Linnea, "Linnea", "counts insects", FolkSort.Regular) { Pace = 30, Evenings = 10, Comes = 10.5, Leaves = 22.8, Voice = 1.3, Tea = true, Likes = [(Pumpkins, 2.4), (TreeBench, 2.2), (Reading, 2.2), (Desk, 2), (Table, 1.4), (Dance, 0.1), (Arm, 0), (Cue, 0.2)], Fond = [Folk.Nils, Folk.Agnete] },

        new(Folk.Stranger, "The Stranger", "", FolkSort.Stranger) { Voice = 0.5 },
    ];

    // By who they are, so that asking looks nothing up.
    static readonly FolkKind[] by = Ordered();

    static FolkKind[] Ordered()
    {
        var out_ = new FolkKind[Enum.GetValues<Folk>().Length];
        foreach (FolkKind kind in all)
        {
            if (out_[(int)kind.Who] != null) throw new InvalidOperationException($"{kind.Who} has two lines among the people of the tavern.");
            out_[(int)kind.Who] = kind;
        }
        out_[0] = new FolkKind(Folk.None, "", "", FolkSort.House);
        for (int k = 0; k < out_.Length; k++)
            if (out_[k] == null) throw new InvalidOperationException($"{(Folk)k} has no line among the people of the tavern.");
        return out_;
    }

    public static ReadOnlySpan<FolkKind> All => all;

    /// <summary>The line of somebody.</summary>
    public static FolkKind Of(Folk who) => by[(int)who];

    /// <summary>Somebody by their name in a save; nobody if there is none of that name.</summary>
    public static Folk Named(string name) => Enum.TryParse(name, true, out Folk who) && Enum.IsDefined(who) ? who : Folk.None;
}
