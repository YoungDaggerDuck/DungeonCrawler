// What can settle on somebody (decision 0178), a line each. In the game now: the ash of the silver meadow. The others are there to be looked at with it, and to show that a new one is a line and no more; none of them falls anywhere yet, and how each looks is the owner's to say before it does.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class SettleKinds
{
    public static readonly SettleKind Ash = new() { Name = "ash", Number = 1, Tones = Ramp("#8b98a8", "#b2bfca", "#d2dde4", "#edf3f5"), Comes = 1 / 14.0, Goes = 1 / 20.0, Most = 0.52 };

    public static readonly SettleKind Snow = new() { Name = "snow", Number = 2, Tones = Ramp("#8fa6d2", "#bccdea", "#e2ecfa", "#ffffff"), Comes = 1 / 40.0, Goes = 1 / 20.0, Flat = 0.36, Across = 4, Chance = 0.25, Piles = true };

    public static readonly SettleKind Petals = new() { Name = "petals", Number = 3, Tones = Ramp("#d9839b", "#f2aebc", "#fbd0d5", "#fff0ee"), Comes = 1 / 60.0, Goes = 1 / 12.0, Most = 0.30, Flat = 0.5, Across = 1.6, Chance = 0.9 };

    public static readonly SettleKind Sand = new() { Name = "sand", Number = 4, Tones = Ramp("#b98f58", "#d9b478", "#efd29a", "#fbe8bd"), Comes = 1 / 40.0, Goes = 1 / 20.0, Most = 0.5, Across = 1.2, Chance = 0.75 };

    public static readonly SettleKind Pollen = new() { Name = "pollen", Number = 5, Tones = Ramp("#a8a03a", "#cfd052", "#e8ec7c", "#f8fbb8"), Comes = 1 / 40.0, Goes = 1 / 16.0, Most = 0.4, Across = 1, Chance = 0.85 };

    public static readonly SettleKind[] All = [Ash, Snow, Petals, Sand, Pollen];

    /// <summary>What a step on a ground throws up, or nothing.</summary>
    public static SettleKind? ThrownUpBy(ushort ground) => ground == Tiles.SilverGrass ? Ash : Tiles.IsWhitefell(ground) ? Snow : null;

    static Rgba[] Ramp(params string[] tones) => [.. tones.Select(Rgba.Hex)];
}
