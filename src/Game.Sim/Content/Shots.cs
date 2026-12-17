// The table of shots (engine guide §8.5). An item names the shot it looses by string; a test checks every name.

namespace Game.Content;

public static class Shots
{
    public static readonly ShotKind[] All =
    [
        // Fifteen tiles a second for 0.8 s: a range of twelve tiles.
        new() { Name = "arrow", Sound = "loose.bow", Lands = "shot.lands", Speed = 15, Life = 0.8, Radius = 2, Harm = 9, Push = 90 },
    ];

    static readonly Dictionary<string, ShotKind> byName = All.ToDictionary(k => k.Name);

    public static ShotKind? Named(string name) => byName.GetValueOrDefault(name);
}
