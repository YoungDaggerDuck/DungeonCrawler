// The table of clouds (decision 0266; CloudKind.cs says what each number does). Starting numbers, by feel.

namespace Game.Content;

public static class CloudKinds
{
    public static readonly CloudKind[] All =
    [
        // What a stoolie lets go of: it goes out all round it, and hangs there. ("Getting too close and they release shroom spores slowing you and damaging you!")
        new() { Name = "spores", Sound = "spores.puff", Lasts = 2.1, Thins = 0.55, From = 0.5, Reach = 2.0, Spreads = 0.8, Harm = 5, Every = 0.5, Ails = Ailment.Slowed, AilsFor = 1.4 },
        // What a pitcher spits, where it came down.
        new() { Name = "sap", Sound = "sap.splashes", Lasts = 3.0, Thins = 0.4, From = 0.5, Reach = 0.85, Spreads = 0.12, Harm = 2, Every = 0.5, Ails = Ailment.Poisoned, AilsFor = 4, Lies = true },
        // And the same out of a bulb that somebody throws: there is more of it.
        // A weaver's web, where she stood: whoever wades in it goes at half their pace.
        new() { Name = "web", Lasts = 13, Thins = 1.0, From = 0.25, Reach = 1.35, Spreads = 0.45, Ails = Ailment.Slowed, AilsFor = 0.3, Every = 0.2, Lies = true },
        // What a cold flame has thrown, where it came down; and what comes off a moth's wings as it opens them (decision 0274).
        new() { Name = "cold-fire", Lasts = 3.4, Thins = 0.5, From = 0.35, Reach = 0.75, Spreads = 0.2, Harm = 6, Every = 0.5, Ails = Ailment.Slowed, AilsFor = 0.9, Lies = true },
        // And what it leaves along the floor (decision 0275).
        new() { Name = "cold-trail", Lasts = 2.0, Thins = 0.5, From = 0.25, Reach = 0.5, Spreads = 0.15, Harm = 6, Every = 0.5, Ails = Ailment.Slowed, AilsFor = 0.7, Lies = true },
        new() { Name = "moth-dust", Sound = "moth.dusts", Lasts = 2.6, Thins = 0.7, From = 0.6, Reach = 2.3, Spreads = 0.9, Harm = 6, Every = 0.5, Ails = Ailment.Slowed, AilsFor = 1.5 },
        // Rain out of a bottle.
        // What hangs behind whoever has the spore satchel on (decision 0283).
        new() { Name = "own-spores", Lasts = 2.4, Thins = 0.8, From = 0.3, Reach = 0.95, Spreads = 0.5, Harm = 9, Every = 0.5, Slows = 0.6 },
        // Out of a witch's brew (decision 0284).
        new() { Name = "brew-spores", Lasts = 3.6, Thins = 0.8, From = 0.5, Reach = 1.75, Spreads = 0.5, Harm = 11, Every = 0.5, Slows = 0.6 },
        // Out of a bullet (decision 0285): a small one.
        new() { Name = "shot-spores", Lasts = 1.8, Thins = 0.6, From = 0.3, Reach = 0.85, Spreads = 0.4, Harm = 8, Every = 0.5, Slows = 0.6 },
        new() { Name = "own-rain", Sound = "rain.begins", Lasts = 30, Thins = 2.5, From = 0.8, Reach = 3.4, Spreads = 1.6, Rains = true },
        new() { Name = "own-sap", Sound = "sap.splashes", Lasts = 5.5, Thins = 0.5, From = 0.6, Reach = 1.35, Spreads = 0.14, Harm = 11, Every = 0.5, Slows = 0.6, Lies = true },
    ];

    static readonly Dictionary<string, CloudKind> byName = All.ToDictionary(static c => c.Name);

    public static CloudKind? Named(string name) => byName.GetValueOrDefault(name);
}
