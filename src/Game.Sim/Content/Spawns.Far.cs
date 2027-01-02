// Who comes of itself in the far lands and on the isles (milestone 30; Spawns.cs is the hub): what lives there and nowhere else first of all, and with it some of those one knows, dressed for it. Under the open sky there is no dark to come out of, so they come by day too, and a little less often.
// The numbers are starting numbers, by feel. Rarer ones stand first, since the first line that passes wins.

namespace Game.Content;

public static partial class Spawns
{
    static SpawnRule[] Far()
    {
        string[] snow = ["snow", "frozen-earth"], marsh = ["marsh-grass", "peat"], threads = ["threadsoil"], cinder = ["cinder"], city = ["city-paving", "city-grass", "mosaic"], jungle = ["jungle-grass"];
        SpawnRule Foe(string creature, string land, string[] on, int oneIn, int cap, int least = 1, int most = 1, int crowd = 2) => new() { Creature = creature, Biome = land, On = on, Light = SpawnLight.Any, After = 60, GroupLeast = least, GroupMost = most, OneIn = oneIn, Cap = cap, Crowd = crowd };
        return
        [
            // The snow land: it is never empty, and never crowded.
            Foe("wraith-snow", "whitefell", snow, 900, 1, crowd: 1), Foe("wolpertinger", "whitefell", snow, 620, 1, crowd: 1), Foe("little-ghost", "whitefell", ["snow", "pond-ice"], 560, 1, crowd: 1), Foe("old-guard", "whitefell", snow, 460, 1) with { With = "rattler" }, Foe("rattler", "whitefell", snow, 340, 3, 1, 2), Foe("snow-goblin", "whitefell", snow, 190, 4, 1, 3), Foe("bat-frost", "whitefell", ["snow", "pond-ice"], 150, 4, 2, 3) with { Beside = "snow-rock-wall" }, Foe("bat-frost", "whitefell", ["snow", "pond-ice"], 90, 4, 2, 3) with { Beside = "ice-wall" },
            // The marsh: what looks like a puddle among puddles, and who stands in the water up to his eyes.
            Foe("gleaner", "reedmere", marsh, 1700, 1, crowd: 1), Foe("lantern-keeper", "reedmere", marsh, 1000, 1, crowd: 1) with { With = "rattler" }, Foe("ghost", "reedmere", marsh, 640, 1, crowd: 1), Foe("pitcher", "reedmere", marsh, 300, 2), Foe("skater", "reedmere", ["bog-water"], 60, 2, 1, 2),
            Foe("drowned", "reedmere", ["peat", "marsh-grass"], 420, 1), Foe("marsh-goblin", "reedmere", marsh, 190, 4, 1, 3), Foe("puddle-slime", "reedmere", marsh, 260, 2), Foe("bat-marsh", "reedmere", marsh, 210, 5, 3, 4), Foe("moss-slime", "reedmere", marsh, 240, 3, 1, 2),
            // The mushrooms: a file of those who walk, and now and then a moth who has come for the light.
            Foe("wraith-moth", "underglow", threads, 1100, 1, crowd: 1), Foe("petal-spider-violet", "underglow", threads, 460, 1), Foe("stoolie", "underglow", threads, 150, 5, 3, 4, 3) with { Last = "stoolie-small" }, Foe("stoolie-glow", "underglow", threads, 210, 4, 2, 3, 3), Foe("bat-glow", "underglow", threads, 130, 5, 2, 3, 3), Foe("cave-spider", "underglow", threads, 300, 2), Foe("white-weaver", "underglow", threads, 900, 1, crowd: 1),
            // The isle of fire: everything there is hot.
            Foe("wraith-flame", "isle-of-fire", cinder, 700, 1, crowd: 1), Foe("gargoyle-roof", "isle-of-fire", cinder, 620, 1, crowd: 1), Foe("hexbones", "isle-of-fire", cinder, 760, 1, crowd: 1) with { With = "rattler" }, Foe("stumper-burnt", "isle-of-fire", cinder, 380, 2), Foe("candlebones", "isle-of-fire", cinder, 440, 1), Foe("scorchback", "isle-of-fire", cinder, 300, 1, crowd: 1), Foe("slagback", "isle-of-fire", cinder, 190, 3, crowd: 1), Foe("emberback", "isle-of-fire", cinder, 210, 4, 2, 3, 3),
            Foe("ember-slime", "isle-of-fire", cinder, 150, 4, 1, 2), Foe("soot-goblin", "isle-of-fire", cinder, 220, 3, 1, 2), Foe("bat-cinder", "isle-of-fire", cinder, 150, 5, 2, 3, 3),
            // The isle of ruins: some who were left to keep it, and some who did not notice that it is over.
            Foe("gleaner", "isle-of-ruins", city, 1500, 1, crowd: 1), Foe("grey-lady", "isle-of-ruins", city, 900, 1, crowd: 1), Foe("vase", "isle-of-ruins", ["city-paving", "mosaic"], 620, 1), Foe("pile", "isle-of-ruins", ["city-paving", "mosaic"], 520, 1), Foe("shroud", "isle-of-ruins", ["city-paving", "mosaic"], 400, 2), Foe("crockling", "isle-of-ruins", ["city-paving", "mosaic"], 340, 2, 1, 2), Foe("gargoyle", "isle-of-ruins", ["city-paving", "mosaic"], 260, 2, crowd: 1), Foe("old-guard", "isle-of-ruins", ["city-paving", "mosaic"], 240, 2), Foe("bone-archer", "isle-of-ruins", ["city-paving", "mosaic"], 300, 2) with { With = "rattler" },
            Foe("sleepwalker", "isle-of-ruins", city, 700, 1, crowd: 1), Foe("rattler", "isle-of-ruins", ["city-paving", "mosaic"], 200, 4, 1, 3, 3), Foe("snapper", "isle-of-ruins", ["city-grass"], 260, 2),
            // The palm isle: most of what bites there is a plant.
            Foe("stumper", "palm-isle", jungle, 420, 2),
            Foe("pitcher", "palm-isle", jungle, 210, 3, 1, 2), Foe("snapper", "palm-isle", jungle, 170, 4, 1, 2, 3), Foe("rootling-carrot", "palm-isle", jungle, 300, 3, 1, 3, 3), Foe("petal-spider", "palm-isle", jungle, 300, 2), Foe("bat-date", "palm-isle", jungle, 190, 5, 2, 3, 3),
            // The quiet isles: nobody who means anybody harm of himself; but there are roots in the grass that do not want to be found, and once in a while a cloud, or a hare with a temper.
            Foe("wolpertinger", "quiet-isle", ["sky-grass", "sky-dark-grass"], 900, 1, crowd: 1), Foe("drizzle", "quiet-isle", ["sky-grass", "sky-dark-grass"], 760, 1, crowd: 1), Foe("rootling", "quiet-isle", ["sky-grass", "sky-dark-grass"], 260, 3, 1, 3, 3),
        ];
    }

    static SpawnRule[] FarSmall()
    {
        SpawnRule Each(string creature, string land, string[] on, int oneIn, int cap, int least = 1, int together = 1) => new() { Creature = creature, Biome = land, On = on, Light = SpawnLight.Any, After = 20, GroupLeast = least, GroupMost = together, OneIn = oneIn, Cap = cap, Crowd = 6 };
        string[] sky = ["sky-grass", "sky-dark-grass"], jungle = ["jungle-grass"], city = ["city-grass"];
        return
        [
            // Penguins by the ponds, a family at a time; hares where there is nothing to hide behind; a beetle with ice on its back.
            Each("penguin", "whitefell", ["pond-ice"], 9, 12, 3, 6), Each("penguin", "rimestrand", ["rime-sand"], 24, 12, 3, 6), Each("frosthorn", "whitefell", ["snow"], 60, 3), Each("snow-hare", "whitefell", ["snow"], 34, 4, 1, 2),
            // What walks on the water of the marsh, and what sings in it; and a few of those of the ponds at home.
            Each("lantern-frog", "reedmere", ["bog-water", "marsh-grass"], 16, 9, 2, 4), Each("mere-strider", "reedmere", ["bog-water"], 22, 3, 1, 2), Each("dragonfly-blue", "reedmere", ["bog-water"], 20, 4), Each("pond-skater", "reedmere", ["bog-water"], 22, 4, 1, 2), Each("newt", "reedmere", ["peat"], 24, 3, 1, 2),
            Each("firefly", "reedmere", ["marsh-grass"], 60, 9, 4, 7),
            // Snails that wear mushrooms; and spores that have got legs, one after another.
            Each("cap-snail-rose", "underglow", ["threadsoil"], 34, 3), Each("cap-snail", "underglow", ["threadsoil"], 30, 4, 1, 2), Each("spore-mite", "underglow", ["threadsoil"], 30, 9, 3, 5), Each("glowworm", "underglow", ["threadsoil"], 30, 4, 1, 2), Each("lamp-moth", "underglow", ["threadsoil"], 40, 3),
            Each("butterfly-ash", "isle-of-fire", ["cinder"], 30, 4, 1, 2), Each("emberfly", "isle-of-fire", ["cinder"], 40, 8, 3, 5),
            Each("butterfly-rose", "isle-of-ruins", city, 20, 4, 1, 2), Each("bluebird", "isle-of-ruins", city, 26, 3, 1, 2), Each("ladybird", "isle-of-ruins", city, 30, 2), Each("rabbit", "isle-of-ruins", city, 30, 3, 1, 2),
            // They sit and talk; and one goes slowly by below.
            Each("parrot", "palm-isle", jungle, 24, 4, 1, 2), Each("parrot-blue", "palm-isle", jungle, 26, 4, 1, 2), Each("parrot-green", "palm-isle", jungle, 26, 4, 1, 2), Each("tortoise", "palm-isle", jungle, 40, 3), Each("butterfly-blue", "palm-isle", jungle, 20, 4, 1, 2),
            // Sheep, and lambs that run after them; and whatever else there is in a meadow.
            Each("sheep", "quiet-isle", sky, 26, 10, 3, 5) with { With = "lamb", WithLeast = 1, WithMost = 3 }, Each("rabbit", "quiet-isle", sky, 22, 4, 1, 2), Each("bluebird", "quiet-isle", sky, 20, 4, 1, 2), Each("butterfly", "quiet-isle", sky, 14, 5, 1, 2), Each("hedgehog", "quiet-isle", sky, 50, 2), Each("ladybird", "quiet-isle", sky, 24, 3),
        ];
    }
}
