// The shots of the arms for every way of fighting (decision 0285; Shots.cs is the hub): three small lights, sharp stones, sparks, bubbles, a stone over a wall, what a bone arrow bursts into, stars, a bola, glass, a disc of lodestone, bolts and balls, a whirl of sand, lightning in a stone,
// glaives, a javelin, and the five colours of an opal; and last what is put into a bow or a gun, which is laid over that one's own (Bowshots.cs).

namespace Game.Content;

public static partial class Shots
{
    static ShotKind[] OfTheArsenal() =>
    [
        new() { Name = "small-light", Magic = true, Sound = "leaf.flies", Lands = "light.breaks", Speed = 8.5, Life = 1.15, Radius = 3, Harm = 5.5, Push = 30, Many = 3, Fan = 0.34, Seeks = 3.4 },
        new() { Name = "sharp-stone", Sound = "sling.looses", Lands = "pebble.knocks", Speed = 15, Life = 0.60, Radius = 2.5, Harm = 10, Push = 70 },
        new() { Name = "spark", Magic = true, Sound = "stones.spark", Lands = "", Speed = 11.5, Life = 0.20, Radius = 2.5, Harm = 4, Push = 40, Many = 7, Fan = 0.20 },
        new() { Name = "bubble", Magic = true, Sound = "bubble.leaves", Bursts = "bubble.bursts", Speed = 4.0, Life = 2.4, Radius = 6, Harm = 19, Push = 60, Burst = 1.0, Seeks = 0.7 },
        new() { Name = "slung-stone", Sound = "sling.looses", Bursts = "pebble.knocks", Speed = 9.5, Leaps = 1, Leap = 8.5, Aimed = true, High = 40, Radius = 3, Burst = 0.75, Harm = 35, Push = 160, Over = true },
        new() { Name = "bone-splinter", Lands = "", Speed = 11, Life = 0.20, Radius = 2, Harm = 8, Push = 30, Many = 3, Fan = 0.6 },
        new() { Name = "iron-star", Sound = "knife.thrown", Lands = "knife.sticks", Speed = 18, Life = 0.55, Radius = 3, Harm = 18, Push = 50, Litters = "iron-star" },
        new() { Name = "bola", Sound = "stick.thrown", Lands = "stick.knocks", Speed = 12, Life = 0.72, Radius = 6, Harm = 20, Push = 40, Binds = 2.2, Floors = 1.0 },
        new() { Name = "glass-knife", Sound = "knife.thrown", Lands = "glass.splinters", Speed = 17, Life = 0.52, Radius = 2.5, Harm = 18, Push = 45, Splinters = "glass-splinter" },
        new() { Name = "glass-splinter", Lands = "", Speed = 11, Life = 0.20, Radius = 2, Harm = 7, Push = 20, Many = 3, Fan = 0.7 },
        new() { Name = "lodestone-disc", Sound = "skimmer.thrown", Lands = "skimmer.knocks", Speed = 14, Life = 1.0, Radius = 5.5, Harm = 34, Push = 90, Pierces = true, Returns = true, Gathers = true },
        new() { Name = "iron-bolt", Sound = "crossbow.looses", Lands = "bolt.strikes", Speed = 23, Life = 0.55, Radius = 3, Harm = 68, Push = 170 },
        new() { Name = "buck-ball", Sound = "gun.fires", Lands = "shot.lands", Speed = 21, Life = 0.28, Radius = 2, Harm = 16, Push = 120, Many = 6, Fan = 0.12 },
        new() { Name = "dust-devil", Magic = true, Sound = "dust.whirls", Lands = "", Speed = 4.6, Life = 2.4, Radius = 9, Harm = 21, Push = 25, Pierces = true, Again = 0.20, Seeks = 1.3 },
        new() { Name = "thunder-stone", Sound = "bomb.thrown", Lands = "drizzle.strikes", Speed = 14, Life = 0.62, Radius = 3.5, Harm = 52, Push = 120, Arcs = 2, ArcsFar = 3.8, ArcsHarm = 0.6 },
        new() { Name = "glaive", Sound = "stick.thrown", Lands = "stick.knocks", Speed = 15, Life = 1.0, Radius = 5.5, Harm = 34, Push = 70, Pierces = true, Returns = true, Many = 2, Fan = 2.0, Bends = 3.14 },
        new() { Name = "steel-javelin", Sound = "trident.thrown", Lands = "trident.sticks", Speed = 19, Life = 0.60, Radius = 3, Harm = 62, Push = 130, Pierces = true },
        new() { Name = "repeater-bolt", Sound = "crossbow.looses", Lands = "bolt.strikes", Speed = 24, Life = 0.60, Radius = 2.5, Harm = 23, Push = 60, Many = 3, Trails = 0.13 },
        new() { Name = "long-ball", Sound = "cannon.fires", Lands = "bolt.strikes", Speed = 34, Life = 0.80, Radius = 2.5, Harm = 118, Push = 220, Pierces = true, Most = 2 },
        // Struck where one stands: a moment later the ring goes out, all round.
        new() { Name = "gong-ring", Magic = true, Sound = "swing.light", Bursts = "gong.rings", Speed = 0.1, Leaps = 1, Leap = 0.001, Harm = 32, Push = 420, Burst = 3.1 },
        // The staff itself throws none of its own: each is one of these, by luck (ShotKind.OneOf).
        new() { Name = "opal-light", Magic = true, OneOf = ["opal-red", "opal-blue", "opal-green", "opal-gold", "opal-violet"] },
        new() { Name = "opal-red", Magic = true, Sound = "star.flies", Bursts = "orb.bursts", Speed = 13, Life = 0.80, Radius = 4, Harm = 32, Push = 120, Burst = 1.2 },
        new() { Name = "opal-blue", Magic = true, Sound = "star.flies", Lands = "ice.breaks", Speed = 13, Life = 0.80, Radius = 4, Harm = 32, Push = 50, Chills = 2.5 },
        new() { Name = "opal-green", Magic = true, Sound = "star.flies", Lands = "light.breaks", Speed = 13, Life = 0.80, Radius = 4, Harm = 26, Push = 50, Venom = 3 },
        new() { Name = "opal-gold", Magic = true, Sound = "star.flies", Lands = "light.breaks", Speed = 15, Life = 0.80, Radius = 4, Harm = 30, Push = 60, Arcs = 1, ArcsFar = 4.0, ArcsHarm = 0.8 },
        new() { Name = "opal-violet", Magic = true, Sound = "star.flies", Lands = "light.breaks", Speed = 10.5, Life = 1.3, Radius = 4, Harm = 32, Push = 60, Seeks = 7 },
        // Arrows, and what is laid over a gun's own balls.
        new() { Name = "steel-arrow", Sound = "loose.bow", Lands = "shot.lands", Speed = 17, Life = 0.8, Radius = 2.5, Harm = 11, Push = 100, Pierces = true, Most = 2 },
        new() { Name = "fire-arrow", Sound = "loose.bow", Lands = "shot.lands", Bursts = "coal.bursts", Speed = 15, Life = 0.8, Radius = 2.5, Harm = 8, Push = 70, Burst = 0.4, Burns = 0.3, BurnsFor = 2.4 },
        new() { Name = "feather-arrow", Sound = "loose.bow", Lands = "shot.lands", Speed = 18, Life = 1.35, Radius = 2.5, Harm = 7, Push = 80 },
        new() { Name = "frost-ball", Lands = "ice.breaks", Harm = 0, Chills = 2.2 },
        new() { Name = "fire-ball", Bursts = "coal.bursts", Harm = 0, Burst = 0.4, Burns = 0.3, BurnsFor = 1.8 },
        new() { Name = "coral-ball", Lands = "shot.lands", Harm = 0, Many = 7, Fan = 0.13 },
        new() { Name = "spore-ball", Bursts = "spores.puff", Harm = 0, Burst = 0.4, Clouds = "shot-spores" },
    ];
}
