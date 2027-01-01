// The fish there are (FishKind.cs; decisions 0157 and 0159): thirty-nine kinds, and one of whom there is one. Every water has its own, for its own hours, and for each there are a few that are there all the time and one or two that hardly anybody sees. Beside them
// something else comes up now and then (Angling.cs). The numbers are proposed, the owner's to judge.
//
// An item's place in Items.cs follows from its place here: a new kind goes at the end.

namespace Game.Content;

public static class Fishes
{
    static readonly FishKind[] all =
    [
        // ---- The first fifteen, by their waters ----

        // The dark pond in the rock.
        new("mudwink", "Mudwink", "Mudwinks", FishWater.Still | FishWater.Pool, 200, 9, 16)
        {
            Strength = 0.7, Weight = 0.7, Rests = (1.6, 2.6), Fights = (0.5, 0.9), Nibbles = 1, Worth = 10, Meal = MealKind.Mends, Minutes = 3, Heals = 20,
            Hint = "Any quiet water. It is not choosy", Says = "Winks at whoever pulls it out. Nobody knows why",
        },
        new("lampfish", "Lampfish", "Lampfish", FishWater.Still | FishWater.Pool, 160, 14, 24)
        {
            Grade = FishGrade.Uncommon, From = 19, Until = 5, Strength = 1.0, Weight = 1.0, Rests = (1.1, 1.8), Worth = 26, Meal = MealKind.Sight, Minutes = 6, Heals = 20,
            Hint = "Quiet water, after dark", Says = "Carries its own lamp, and is still late for everything",
        },
        new("pale-blindling", "Pale blindling", "Pale blindlings", FishWater.Still, 110, 12, 20)
        {
            Grade = FishGrade.Uncommon, Strength = 0.9, Weight = 0.9, Fights = (0.6, 1.0), Nibbles = 3, Worth = 30, Meal = MealKind.Glow, Minutes = 5, Heals = 20,
            Hint = "The dark pond in the rock", Says = "Has never seen anything, and has an opinion on all of it",
        },

        // A pool in the grass.
        new("reed-perch", "Reed perch", "Reed perch", FishWater.Pool, 200, 15, 28)
        {
            From = 6, Until = 21, Strength = 1.0, Worth = 18, Meal = MealKind.Blows, Minutes = 5, Heals = 25,
            Hint = "A pool in the grass, by day", Says = "Wears stripes, so that it need not decide on a colour",
        },
        new("copperback", "Copperback", "Copperbacks", FishWater.Pool | FishWater.Brook, 180, 12, 22)
        {
            Broad = 0.60,
            Strength = 0.8, Weight = 0.85, Rests = (1.4, 2.4), Fights = (0.6, 1.0), Worth = 24, Meal = MealKind.Digs, Minutes = 5, Heals = 20,
            Hint = "A pool in the grass, or a brook", Says = "Round and shiny. Torben has tried to spend one",
        },
        new("moss-tench", "Moss tench", "Moss tench", FishWater.Pool | FishWater.Still, 110, 25, 40)
        {
            Grade = FishGrade.Uncommon, From = 4, Until = 11, Strength = 0.85, Weight = 1.5, Rests = (1.5, 2.5), Fights = (1.2, 2.0), Worth = 32, Meal = MealKind.Stout, Minutes = 6, Heals = 30,
            Hint = "Quiet water, early in the day", Says = "Pulls like a cow that has thought of something",
        },

        // The spring under the sky.
        new("cloudlet", "Cloudlet", "Cloudlets", FishWater.Spring, 220, 8, 14)
        {
            Broad = 0.56,
            Strength = 0.7, Weight = 0.6, Rests = (1.4, 2.2), Fights = (0.4, 0.8), Worth = 14, Meal = MealKind.Strides, Minutes = 4, Heals = 15,
            Hint = "The spring at the bottom of a skywell", Says = "Light as anything. Hold on to it with both hands",
        },
        new("sunscale", "Sunscale", "Sunscales", FishWater.Spring, 150, 20, 34)
        {
            Grade = FishGrade.Uncommon, From = 8, Until = 17, Strength = 1.35, Weight = 1.15, Rests = (0.9, 1.6), Fights = (0.7, 1.1), Leaps = true, Worth = 48, Meal = MealKind.Strides, Minutes = 8, Heals = 30,
            Hint = "A skywell, while the sun stands over it", Says = "Swam up a sunbeam once, and never quite came back",
        },
        new("dusk-eel", "Dusk eel", "Dusk eels", FishWater.Spring | FishWater.Brook, 120, 40, 70)
        {
            Broad = 0.20,
            Grade = FishGrade.Uncommon, From = 17, Until = 24, Strength = 1.0, Weight = 1.25, Rests = (1.4, 2.2), Fights = (1.5, 2.4), Nibbles = 3, Worth = 40, Meal = MealKind.Sight, Minutes = 9, Heals = 25,
            Hint = "A skywell or a brook, of an evening", Says = "As long as an evening, and as hard to hold on to",
        },

        // The hidden sea.
        new("saltnose", "Saltnose", "Saltnoses", FishWater.Sea, 200, 18, 34)
        {
            Broad = 0.28,
            Strength = 1.05, Weight = 1.05, Rests = (1.1, 1.8), Worth = 24, Meal = MealKind.Digs, Minutes = 7, Heals = 25,
            Hint = "The hidden sea", Says = "Follows its nose, which is always a little ahead of it",
        },
        new("little-sailor", "Little sailor", "Little sailors", FishWater.Sea, 130, 22, 38)
        {
            Grade = FishGrade.Uncommon, From = 7, Until = 18, Strength = 1.4, Weight = 1.25, Rests = (0.9, 1.6), Fights = (0.7, 1.1), Leaps = true, Worth = 46, Meal = MealKind.Blows, Minutes = 8, Heals = 30,
            Hint = "The hidden sea, by day", Says = "Puts up its sail when there is wind. There is no wind",
        },
        new("flatlet", "Flatlet", "Flatlets", FishWater.Sea, 120, 16, 30)
        {
            Broad = 0.66,
            Creeps = true,
            Grade = FishGrade.Uncommon, From = 18, Until = 6, Strength = 0.9, Weight = 1.5, Rests = (1.3, 2.2), Fights = (0.8, 1.4), Nibbles = 0, Worth = 36, Meal = MealKind.Stout, Minutes = 8, Heals = 30,
            Hint = "The hidden sea, after dark", Says = "Somebody stood on it once. It decided to keep the look",
        },

        // A brook.
        new("brook-needle", "Brook needle", "Brook needles", FishWater.Brook, 200, 10, 18)
        {
            Broad = 0.20,
            Strength = 1.1, Weight = 0.55, Rests = (0.9, 1.5), Fights = (0.4, 0.7), Nibbles = 0, Worth = 14, Meal = MealKind.Mends, Minutes = 5, Heals = 20,
            Hint = "Any brook. Be quick", Says = "Gudrun has asked for a dozen, for her knitting",
        },
        new("blush-trout", "Blush trout", "Blush trout", FishWater.Brook, 140, 20, 32)
        {
            Grade = FishGrade.Uncommon, From = 5, Until = 20, Strength = 1.2, Weight = 1.1, Rests = (1.0, 1.7), Fights = (0.6, 1.1), Leaps = true, Worth = 42, Meal = MealKind.Glow, Minutes = 8, Heals = 30,
            Hint = "A brook, by day", Says = "Goes pink when it is looked at",
        },

        // The well of stars.
        new("whistler", "Whistler", "Whistlers", FishWater.Star, 45, 30, 52)
        {
            Grade = FishGrade.Rare, From = 20, Until = 5, Strength = 1.55, Weight = 1.2, Rests = (0.8, 1.4), Fights = (0.8, 1.4), Worth = 90, Meal = MealKind.Feast, Minutes = 4, Heals = 40,
            Hint = "Water with stars in it, at night", Says = "Whistle by deep water, and it whistles back. This is who",
        },

        // ---- Twenty-four more (the owner, 25 December 2026: "Add more fish though - maybe 40 different ones!"), by their waters again ----

        // The dark pond.
        new("gloomgill", "Gloomgill", "Gloomgills", FishWater.Still, 200, 14, 26)
        {
            Strength = 0.75, Weight = 1.0, Rests = (1.7, 2.8), Fights = (0.6, 1.0), Worth = 12, Meal = MealKind.Stout, Minutes = 4, Heals = 20,
            Hint = "The dark pond, at any hour", Says = "Sighed when it was landed. It had seen it coming",
        },
        new("blind-cray", "Blind cray", "Blind crays", FishWater.Still, 90, 11, 19)
        {
            Creeps = true,
            Grade = FishGrade.Uncommon, Strength = 1.05, Weight = 0.8, Fights = (0.3, 0.6), Nibbles = 3, Worth = 34, Meal = MealKind.Digs, Minutes = 7, Heals = 30,
            Hint = "The dark pond. It pinches the line first", Says = "Not a fish. Does not care to discuss it",
        },
        new("pond-dragon", "Pond dragon", "Pond dragons", FishWater.Still, 26, 22, 38)
        {
            Smiles = true,
            Grade = FishGrade.Rare, Strength = 1.0, Weight = 1.3, Rests = (1.3, 2.1), Fights = (1.0, 1.6), Worth = 120, Meal = MealKind.Mends, Minutes = 10, Heals = 40,
            Hint = "The dark pond, for whoever has time", Says = "It smiles. It has been smiling for two hundred years",
        },
        new("ghost-koi", "Ghost koi", "Ghost koi", FishWater.Still, 10, 45, 72)
        {
            Grade = FishGrade.VeryRare, From = 21, Until = 4, Unlit = true, Strength = 1.2, Weight = 1.4, Rests = (1.1, 1.8), Fights = (1.1, 1.8), Dives = 1, Worth = 420, Meal = MealKind.Glow, Minutes = 20, Heals = 50,
            Hint = "The dark pond at night, with no flame near", Says = "One sees the pond through it",
        },
        new("black-moon", "Black moon", "Black moons", FishWater.Still, 3, 58, 77)
        {
            Broad = 0.70,
            Grade = FishGrade.Legend, From = 23, Until = 2, Strength = 1.35, Weight = 1.8, Rests = (1.0, 1.6), Fights = (1.1, 1.8), Nibbles = 0, Dives = 2, Worth = 1500, Meal = MealKind.Feast, Minutes = 20, Heals = 100,
            Hint = "The dark pond, when the night is deepest", Says = "Like the moon, on the last night there is any of it",
        },

        // A pool in the grass.
        new("puddle-jumper", "Puddle jumper", "Puddle jumpers", FishWater.Pool, 90, 13, 22)
        {
            Creeps = true,
            Grade = FishGrade.Uncommon, Strength = 1.0, Weight = 0.8, Rests = (1.0, 1.7), Fights = (0.5, 0.9), Leaps = true, Worth = 34, Meal = MealKind.Strides, Minutes = 7, Heals = 25,
            Hint = "A pool in the grass. It would rather walk", Says = "Walked here. Would like to walk back",
        },
        new("bumblefish", "Bumblefish", "Bumblefish", FishWater.Pool, 90, 9, 15)
        {
            Broad = 0.58,
            Grade = FishGrade.Uncommon, From = 8, Until = 19, Strength = 0.8, Weight = 0.9, Rests = (1.3, 2.1), Fights = (0.6, 1.0), Worth = 36, Meal = MealKind.Mends, Minutes = 7, Heals = 30,
            Hint = "A pool in the grass, while flowers are open", Says = "It hums. By rights it should not be able to swim",
        },
        new("reed-pike", "Reed pike", "Reed pike", FishWater.Pool, 26, 48, 90)
        {
            Broad = 0.24,
            Grade = FishGrade.Rare, Strength = 1.5, Weight = 1.5, Rests = (1.0, 1.7), Fights = (0.9, 1.5), Nibbles = 0, Worth = 110, Meal = MealKind.Blows, Minutes = 12, Heals = 40,
            Hint = "A pool in the grass, near where the others are", Says = "Has eaten the one you were after",
        },
        new("clover-carp", "Clover carp", "Clover carp", FishWater.Pool, 8, 40, 66)
        {
            Grade = FishGrade.VeryRare, From = 5, Until = 9, Strength = 1.1, Weight = 1.7, Rests = (1.2, 2.0), Fights = (1.2, 1.9), Dives = 1, Worth = 440, Meal = MealKind.Luck, Minutes = 20, Heals = 50,
            Hint = "A pool in the grass, with the dew still on it", Says = "Four leaves on every scale. Go on, count",
        },

        // The spring.
        new("parrotfin", "Parrotfin", "Parrotfins", FishWater.Spring, 30, 24, 40)
        {
            Grade = FishGrade.Rare, From = 9, Until = 18, Strength = 1.25, Weight = 1.1, Rests = (0.9, 1.5), Fights = (0.7, 1.2), Leaps = true, Worth = 130, Meal = MealKind.Sight, Minutes = 12, Heals = 40,
            Hint = "A skywell, in the middle of the day", Says = "Repeats everything it hears. Mostly bubbles",
        },
        new("dawnray", "Dawnray", "Dawnrays", FishWater.Spring, 2.5, 90, 130)
        {
            Broad = 0.96,
            Grade = FishGrade.Legend, From = 5, Until = 7, Strength = 1.45, Weight = 1.7, Rests = (0.9, 1.5), Fights = (0.8, 1.3), Leaps = true, Nibbles = 0, Dives = 1, Worth = 1500, Meal = MealKind.Feast, Minutes = 20, Heals = 100,
            Hint = "A skywell, with the first light", Says = "The morning, if it were a fish",
        },

        // The hidden sea.
        new("pinchling", "Pinchling", "Pinchlings", FishWater.Sea, 170, 5, 11)
        {
            Broad = 0.62,
            Creeps = true,
            Strength = 0.6, Weight = 0.8, Rests = (1.8, 2.8), Fights = (0.3, 0.6), Nibbles = 3, Worth = 16, Meal = MealKind.Digs, Minutes = 4, Heals = 20,
            Hint = "The hidden sea, at any hour", Says = "Brings its own house. It has asked about the rent",
        },
        new("little-mare", "Little mare", "Little mares", FishWater.Sea, 75, 10, 18)
        {
            Broad = 0.24,
            Grade = FishGrade.Uncommon, From = 6, Until = 20, Strength = 0.85, Weight = 0.7, Rests = (1.2, 2.0), Fights = (0.5, 0.9), Worth = 44, Meal = MealKind.Strides, Minutes = 9, Heals = 25,
            Hint = "The hidden sea, by day", Says = "Has never carried anybody. Is asked about it a lot",
        },
        new("sulker", "Sulker", "Sulkers", FishWater.Sea, 85, 16, 28)
        {
            Broad = 0.70,
            Grade = FishGrade.Uncommon, Strength = 1.0, Weight = 1.5, Rests = (1.3, 2.2), Fights = (0.8, 1.4), Worth = 40, Meal = MealKind.Stout, Minutes = 9, Heals = 25,
            Hint = "The hidden sea. Do not stare at it", Says = "Puffs itself up when it is looked at. Look away",
        },
        new("lantern-jelly", "Lantern jelly", "Lantern jellies", FishWater.Sea, 110, 18, 40)
        {
            Broad = 0.80,
            Grade = FishGrade.Uncommon, From = 20, Until = 5, Strength = 0.55, Weight = 1.6, Rests = (2.0, 3.0), Fights = (0.5, 0.8), Nibbles = 0, Worth = 42, Meal = MealKind.Glow, Minutes = 9, Heals = 20,
            Hint = "The hidden sea at night. It shines a little", Says = "Goes where the water goes, and calls that a plan",
        },
        new("other-angler", "The other angler", "Other anglers", FishWater.Sea, 40, 38, 62)
        {
            Broad = 0.60,
            Grade = FishGrade.Rare, From = 20, Until = 5, Deep = 4, Strength = 1.4, Weight = 1.5, Rests = (1.0, 1.7), Fights = (0.9, 1.5), Worth = 150, Meal = MealKind.Sight, Minutes = 14, Heals = 40,
            Hint = "Far out in the hidden sea, at night", Says = "He was fishing too. You met half way",
        },
        new("sword-duke", "Duke of swords", "Dukes of swords", FishWater.Sea, 8, 120, 190)
        {
            Broad = 0.26,
            Grade = FishGrade.VeryRare, From = 9, Until = 17, Deep = 4, Strength = 1.7, Weight = 1.6, Rests = (0.8, 1.4), Fights = (0.8, 1.3), Leaps = true, Nibbles = 0, Dives = 1, Worth = 460, Meal = MealKind.Blows, Minutes = 20, Heals = 50,
            Hint = "Far out in the hidden sea, by daylight", Says = "He called you out, and lost. He will not forget it",
        },
        new("old-first", "The Old First", "Old Firsts", FishWater.Sea, 0.7, 130, 170)
        {
            Grade = FishGrade.Legend, Deep = 4, Strength = 1.2, Weight = 2.2, Rests = (1.2, 2.0), Fights = (1.4, 2.2), Nibbles = 3, Dives = 3, Worth = 1600, Meal = MealKind.Feast, Minutes = 20, Heals = 100,
            Hint = "Far out in the hidden sea, whenever it likes", Says = "Was here before the sea was, and waited for it",
        },

        // A brook.
        new("pebbleback", "Pebbleback", "Pebblebacks", FishWater.Brook, 180, 9, 17)
        {
            Strength = 0.65, Weight = 1.1, Rests = (1.6, 2.6), Fights = (0.4, 0.8), Worth = 13, Meal = MealKind.Stout, Minutes = 4, Heals = 20,
            Hint = "Any brook, among the stones", Says = "You have thrown back two already, for stones",
        },
        new("homecomer", "Homecomer", "Homecomers", FishWater.Brook, 28, 60, 98)
        {
            Grade = FishGrade.Rare, From = 6, Until = 20, Strength = 1.5, Weight = 1.35, Rests = (0.9, 1.5), Fights = (0.7, 1.2), Leaps = true, Nibbles = 0, Worth = 140, Meal = MealKind.Strides, Minutes = 14, Heals = 40,
            Hint = "A brook, by day. It is only passing through", Says = "Was on its way home. Somebody should apologise",
        },
        new("silkfin", "Silkfin", "Silkfins", FishWater.Brook, 9, 16, 27)
        {
            Grade = FishGrade.VeryRare, From = 17, Until = 23, Strength = 1.4, Weight = 1.0, Rests = (0.8, 1.4), Fights = (0.9, 1.5), Worth = 440, Meal = MealKind.Glow, Minutes = 20, Heals = 50,
            Hint = "A brook, when the lamps are lit", Says = "Dressed for a dance that was called off",
        },

        // The well of stars.
        new("starling", "Starling", "Starlings", FishWater.Star, 200, 8, 14)
        {
            Broad = 0.95,
            Creeps = true,
            Strength = 0.8, Weight = 0.7, Rests = (1.3, 2.1), Fights = (0.4, 0.8), Worth = 30, Meal = MealKind.Sight, Minutes = 6, Heals = 20,
            Hint = "Water with stars in it", Says = "It fell in. Nobody up there has missed it yet",
        },
        new("moon-ray", "Moon ray", "Moon rays", FishWater.Star, 9, 95, 150)
        {
            Broad = 1.00,
            Grade = FishGrade.VeryRare, From = 20, Until = 5, Strength = 1.2, Weight = 1.9, Rests = (1.1, 1.9), Fights = (1.3, 2.1), Nibbles = 0, Dives = 1, Worth = 480, Meal = MealKind.Sight, Minutes = 25, Heals = 50,
            Hint = "Water with stars in it. Some of them move", Says = "Carries a piece of the sky about, folded",
        },
        new("last-wish", "Last wish", "Last wishes", FishWater.Star, 2, 21, 33)
        {
            Grade = FishGrade.Legend, From = 22, Until = 3, Strength = 1.6, Weight = 1.3, Rests = (0.8, 1.3), Fights = (0.7, 1.2), Leaps = true, Nibbles = 3, Dives = 1, Worth = 1700, Meal = MealKind.Feast, Minutes = 20, Heals = 100,
            Hint = "Water with stars in it, when you need one", Says = "Make one. Go on, nobody is listening",
        },

        // The blind lake, deep in the slate (decision 0213). Nothing in it has ever seen anything.
        new("glass-eel", "Glass eel", "Glass eels", FishWater.Blind, 170, 40, 75)
        {
            Broad = 0.20,
            Strength = 0.9, Weight = 0.8, Rests = (1.1, 1.8), Fights = (0.7, 1.2), Worth = 42, Meal = MealKind.Strides, Minutes = 7, Heals = 20,
            Hint = "Black water, deep in blue rock", Says = "You can read a letter through it",
        },
        new("lamp-carp", "Lamp carp", "Lamp carps", FishWater.Blind, 34, 28, 52)
        {
            Grade = FishGrade.Rare, Strength = 1.2, Weight = 1.3, Rests = (1.0, 1.7), Fights = (0.9, 1.5), Nibbles = 3, Worth = 190, Meal = MealKind.Sight, Minutes = 14, Heals = 40,
            Hint = "Black water, deep in blue rock. It brings a light", Says = "It carries a lamp and cannot see. It is for the others",
        },
        new("pale-sturgeon", "Pale sturgeon", "Pale sturgeons", FishWater.Blind, 8, 130, 240)
        {
            Grade = FishGrade.VeryRare, Unlit = true, Strength = 1.15, Weight = 2.0, Rests = (1.2, 2.0), Fights = (1.2, 2.0), Nibbles = 1, Dives = 1, Worth = 520, Meal = MealKind.Digs, Minutes = 25, Heals = 60,
            Hint = "Black water, deep in blue rock, with every flame put out", Says = "It was old when the roof came down",
        },
    ];

    public static ReadOnlySpan<FishKind> All => all;

    /// <summary>The one of whom there is one: he bites for nobody but whoever was sent to him (Errands), is nobody's to eat, and goes back.</summary>
    public static readonly FishKind Grandfather = new("grandfather", "Grandfather", "Grandfathers", FishWater.Still, 0, 187, 187)
    {
        Grade = FishGrade.Legend, From = 19, Until = 5, Strength = 1.15, Weight = 2.1, Rests = (1.1, 1.8), Fights = (1.0, 1.7), Nibbles = 3, Dives = 3,
        Hint = "Birger knows", Says = "Thirty years older than you, and does not hold it against you",
    };

    /// <summary>A kind by its name; nothing if there is none of it.</summary>
    public static FishKind? Named(string name) => name == Grandfather.Name ? Grandfather : Array.Find(all, kind => kind.Name == name);

    /// <summary>Which of them a kind is, by its name; −1 if there is none of it.</summary>
    public static int IndexOf(string name)
    {
        for (int k = 0; k < all.Length; k++)
            if (all[k].Name == name) return k;
        return -1;
    }

    /// <summary>The water a ground is, to whoever fishes; none for a ground that is no water, or where nobody fishes: a hot spring, a basin, the koi's pond.</summary>
    public static FishWater WaterOf(ushort ground) => ground switch
    {
        Tiles.StillWater => FishWater.Still,
        Tiles.PoolWater => FishWater.Pool,
        Tiles.SpringWater => FishWater.Spring,
        Tiles.SeaWater or Tiles.SeaShallows or Tiles.RimeShallows or Tiles.CinderShallows or Tiles.SeaShelf or Tiles.SeaDeep => FishWater.Sea,
        Tiles.BrookWater => FishWater.Brook,
        Tiles.BlindWater => FishWater.Blind,
        _ => Tiles.IsStarWater(ground) ? FishWater.Star : FishWater.None,
    };

    /// <summary>The items the fish are, as they come out of the water, from a number on.</summary>
    internal static IEnumerable<ItemKind> Raw(ushort first) => all.Select((kind, k) => new ItemKind
    {
        Id = (ushort)(first + k), Name = kind.Name, Title = kind.Title, Plural = kind.Plural, Stack = 20, Swing = 1.1, Grills = "grilled-" + kind.Name, Worth = kind.Worth, Says = kind.Spared ? "Nobody could hold this over a fire" : "Hold it over a fire",
    });

    /// <summary>And as they come off a fire.</summary>
    internal static IEnumerable<ItemKind> Grilled(ushort first) => all.Select((kind, k) => new ItemKind
    {
        Id = (ushort)(first + k), Name = "grilled-" + kind.Name, Title = "Grilled " + (kind.Title.StartsWith("The ", StringComparison.Ordinal) ? kind.Title[4..] : kind.Title).ToLowerInvariant(), Plural = "Grilled " + kind.Plural.ToLowerInvariant(), Stack = 20, Swing = 0.6,
        Drinks = kind.Heals, Meal = kind.Meal, MealFor = kind.Minutes * 60, Worth = kind.Worth + kind.Worth / 3 + 2, Says = $"{Hearts(kind.Heals)}, and {Meals.Of(kind.Meal)} for {kind.Minutes:0} minutes",
    });

    static string Hearts(double health) => (health / 10) switch { < 1.5 => "A heart", < 2 => "A heart and a half", < 2.5 => "Two hearts", < 3 => "Two hearts and a half", < 4 => "Three hearts", < 5 => "Four hearts", < 6 => "Five hearts", _ => "All your hearts" } + " back";
}
