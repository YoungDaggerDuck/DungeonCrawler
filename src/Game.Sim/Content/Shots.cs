// The table of shots (engine guide §8.5). An item names the shot it looses by string; a test checks every name.

namespace Game.Content;

public static class Shots
{
    public static readonly ShotKind[] All =
    [
        // Fifteen tiles a second for 0.8 s: a range of twelve tiles.
        new() { Name = "arrow", Sound = "loose.bow", Lands = "shot.lands", Speed = 15, Life = 0.8, Radius = 2, Harm = 9, Push = 90 },
        // The bone slime's own skull (decision 0114): eight tiles out at most, and back.
        new() { Name = "skull", Sound = "skull.spat", Lands = "skull.knocks", Speed = 7.5, Life = 2.2, Radius = 4, Harm = 11, Push = 130, Pierces = true, Returns = true },
    ];

    static readonly Dictionary<string, ShotKind> byName = All.ToDictionary(k => k.Name);

    public static ShotKind? Named(string name) => byName.GetValueOrDefault(name);
}
