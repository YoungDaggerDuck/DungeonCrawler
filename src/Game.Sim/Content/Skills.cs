// The skills (decision 0035): what each is called, what doing it gives in experience, and what a level of it
// gives back, all by feel. The player's experience in each is the simulation's (Game.Sim's Player); a level is
// worked out from it here, so nothing else need be kept.
//
//   Digging   1 for each strike that hurts a tile         +4% to what a strike takes from a tile, a level
//   Melee     2 for each creature a blow lands on          +3% to a blow's harm, a level
//   Ranged    2 for each creature a shot lands on          +3% to a shot's harm, a level
//   Walking   1 for each tile walked                       +1% to walking speed, a level
//   Crafting  3 for each making (two torches made at once  +4% to how far off a station may stand, a level
//             are one; five times over are five)
//   Fishing   4 for each fish, 8 for a rare one            +4% to what a line holds and how soon they bite, a level
//
// From level L to L + 1 takes 10 × L experience: level 2 at 10, 3 at 30, 5 at 100, 10 at 450. The most is 20.

namespace Game.Content;

public static class Skills
{
    /// <summary>Each skill: its name in saves and commands, its title, and what a level of it gives, in words.</summary>
    public static readonly (Skill Skill, string Name, string Title, string Gives)[] All =
    [
        (Skill.Digging, "digging", "Digging", "each level, strikes take 4% more from a tile"),
        (Skill.Melee, "melee", "Melee", "each level, blows harm 3% more"),
        (Skill.Ranged, "ranged", "Ranged", "each level, shots harm 3% more"),
        (Skill.Walking, "walking", "Walking", "each level, walking is 1% faster"),
        (Skill.Crafting, "crafting", "Crafting", "each level, a station is reached from 4% farther"),
        (Skill.Fishing, "fishing", "Fishing", "each level, the line holds 4% more"),
    ];

    public const int MostLevel = 20;

    /// <summary>Experience given for doing each skill once (a strike, a blow or shot landed on a creature, a tile walked, a making, a fish).</summary>
    public const int DigExperience = 1, MeleeExperience = 2, RangedExperience = 2, WalkExperience = 1, CraftExperience = 3, FishExperience = 4;

    /// <summary>What each level past the first adds, as a share.</summary>
    public const double DiggingPerLevel = 0.04, MeleePerLevel = 0.03, RangedPerLevel = 0.03, WalkingPerLevel = 0.01, CraftingPerLevel = 0.04, FishingPerLevel = 0.04;

    /// <summary>All the experience a level takes, from none: 0 for level 1.</summary>
    public static int ExperienceFor(int level) => 5 * level * (level - 1);

    /// <summary>The level some experience makes: 1 to MostLevel.</summary>
    public static int LevelOf(int experience)
    {
        int level = 1;
        while (level < MostLevel && experience >= ExperienceFor(level + 1)) level++;
        return level;
    }

    /// <summary>How far through a level some experience is, from 0 to 1; 1 at the most level.</summary>
    public static double Progress(int experience)
    {
        int level = LevelOf(experience);
        if (level >= MostLevel) return 1;
        int from = ExperienceFor(level), to = ExperienceFor(level + 1);
        return (experience - from) / (double)(to - from);
    }

    /// <summary>What a skill's level gives, as a multiplier: 1 at level 1.</summary>
    public static double Times(Skill skill, int level) => 1 + (level - 1) * skill switch
    {
        Skill.Digging => DiggingPerLevel,
        Skill.Melee => MeleePerLevel,
        Skill.Ranged => RangedPerLevel,
        Skill.Walking => WalkingPerLevel,
        Skill.Crafting => CraftingPerLevel,
        Skill.Fishing => FishingPerLevel,
        _ => throw new ArgumentOutOfRangeException(nameof(skill)),
    };
}
