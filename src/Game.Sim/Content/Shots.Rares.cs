// The shots of what only one kind of creature leaves (decision 0284; Shots.cs is the hub): what is in a witch's brew, which is something else each time; feathers that come back; ice; a spear with lightning in it; a needle with its thread; a bolt of bone; petals; and a small anchor.

namespace Game.Content;

public static partial class Shots
{
    static ShotKind[] OfTheRares() =>
    [
        // The pot itself never flies: each throw is one of these, by luck (ShotKind.OneOf).
        new() { Name = "brew", OneOf = ["brew-fire", "brew-frost", "brew-sour", "brew-spores", "brew-bang", "brew-glue"] },
        new() { Name = "brew-fire", Sound = "bomb.thrown", Bursts = "jar.shatters", Speed = 10, Leaps = 1, Leap = 7, Aimed = true, High = 22, Radius = 3, Burst = 1.1, Harm = 20, Push = 60, Burns = 1.2, BurnsFor = 3.5 },
        new() { Name = "brew-frost", Sound = "bomb.thrown", Bursts = "ice.bursts", Speed = 10, Leaps = 1, Leap = 7, Aimed = true, High = 22, Radius = 3, Burst = 1.6, Harm = 24, Push = 40, Chills = 3.5 },
        new() { Name = "brew-sour", Sound = "bomb.thrown", Bursts = "orb.bursts", Speed = 10, Leaps = 1, Leap = 7, Aimed = true, High = 22, Radius = 3, Burst = 1.1, Harm = 16, Push = 40, Clouds = "own-sap" },
        new() { Name = "brew-spores", Sound = "bomb.thrown", Bursts = "spores.puff", Speed = 10, Leaps = 1, Leap = 7, Aimed = true, High = 22, Radius = 3, Burst = 1.1, Harm = 12, Push = 40, Clouds = "brew-spores" },
        new() { Name = "brew-bang", Sound = "bomb.thrown", Bursts = "shadow.bursts", Speed = 10, Leaps = 1, Leap = 7, Aimed = true, High = 22, Radius = 3, Burst = 1.7, Harm = 48, Push = 430 },
        new() { Name = "brew-glue", Sound = "bomb.thrown", Bursts = "jelly.splats", Speed = 10, Leaps = 1, Leap = 7, Aimed = true, High = 22, Radius = 3, Burst = 1.3, Harm = 16, Push = 10, Holds = 1.7 },
        new() { Name = "raven-dart", Sound = "feather.flies", Lands = "feather.lands", Speed = 15, Life = 0.84, Radius = 3, Harm = 17, Push = 50, Many = 3, Fan = 0.19, Pierces = true, Returns = true },
        new() { Name = "icicle", Sound = "ice.flies", Lands = "ice.breaks", Speed = 16, Life = 0.50, Radius = 3, Harm = 13, Push = 50, Many = 5, Fan = 0.17, Chills = 1.0 },
        new() { Name = "ice-hatchet", Sound = "stick.thrown", Lands = "knife.sticks", Speed = 15, Life = 0.66, Radius = 4, Harm = 26, Push = 60, Clings = 5, Sheds = 1.5, ShedsHarm = 46, Chills = 1.2 },
        new() { Name = "eel-spear", Sound = "trident.thrown", Lands = "trident.sticks", Speed = 18, Life = 0.90, Radius = 3.5, Harm = 72, Push = 110, Returns = true, Arcs = 2, ArcsFar = 4.2, ArcsHarm = 0.5 },
        new() { Name = "weavers-needle", Sound = "knife.thrown", Lands = "knife.sticks", Speed = 20, Life = 0.52, Radius = 3, Harm = 48, Push = 40, Pierces = true, Most = 2, Binds = 1.8 },
        new() { Name = "bone-bolt", Sound = "crossbow.looses", Lands = "bone.lands", Speed = 24, Life = 0.55, Radius = 3.5, Harm = 98, Push = 170, Pierces = true, Most = 4 },
        new() { Name = "petal-knife", Sound = "feather.flies", Lands = "leaf.breaks", Speed = 9.5, Life = 1.15, Radius = 3.5, Harm = 15, Push = 30, Many = 3, Fan = 0.85, Seeks = 6.5 },
        new() { Name = "small-anchor", Sound = "harpoon.thrown", Lands = "fists.land", Speed = 15, Life = 0.80, Radius = 6, Harm = 62, Push = 60, PushHome = 620, Pierces = true, Returns = true, Chained = true },
    ];
}
