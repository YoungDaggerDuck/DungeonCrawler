// The growth table (decision 0065): what changes with time, a line each (GrowthRule.cs): what a place gives back
// (decision 0066), the plant (decision 0067), and what natural places give back (decision 0076). A new thing that grows or comes back is a line here. The numbers are
// starting numbers, the owner's to judge by feel. Nothing here spreads: each line changes the one tile it is on.

namespace Game.Content;

public static class Growths
{
    public static readonly GrowthRule[] All =
    [
        // At the sites (decision 0213): a day until a hive has honey again, two minutes until a lamp in the old mine is out, half a minute until a fire poppy is ripe.
        new() { Tile = "hive-empty", Dry = true, Becomes = "hive", After = 20 * 60, Within = 26 * 60 },
        new() { Tile = "mine-prop-lit", Dry = true, Becomes = "mine-prop", After = 110, Within = 170 },
        new() { Tile = "mine-beam-lit", Dry = true, Becomes = "mine-beam", After = 110, Within = 170 },
        new() { Tile = "fire-poppy-shut", Becomes = "fire-poppy", After = 28, Within = 55 },
        // What a place gives back (decision 0066): roots cut grow back from their stump, and stones are found again
        // where stones were taken.
        new() { Tile = "root-stump", Becomes = "roots", After = 6 * 60, Within = 12 * 60 },
        new() { Tile = "stone-chips", Dry = true, Becomes = "loose-stones", After = 4 * 60, Within = 8 * 60 },
        // The plant (decision 0067): moss planted on soft ground is a sprout, then a clump, then a glowcap, which is ripe.
        new() { Tile = "moss-sprout", Becomes = "moss-clump", After = 2 * 60, Within = 3 * 60, On = ["earth-ground", "loam"] },
        new() { Tile = "moss-clump", Becomes = "glowcap", After = 3 * 60, Within = 5 * 60 },
        // What natural places give back (decision 0076): flowers picked flower again from their stems, and a blossom
        // tree gathered blooms again. Generation lays them in bloom, never stems or bare, so nothing it lays is timed.
        new() { Tile = "flower-stems", Becomes = "flowers", After = 5 * 60, Within = 9 * 60 },
        new() { Tile = "flower-stems-white", Becomes = "flowers-white", After = 5 * 60, Within = 9 * 60 },
        new() { Tile = "flower-stems-pink", Becomes = "flowers-pink", After = 5 * 60, Within = 9 * 60 },
        new() { Tile = "flower-stems-violet", Becomes = "flowers-violet", After = 5 * 60, Within = 9 * 60 },
        new() { Tile = "flower-stems-magenta", Becomes = "flowers-magenta", After = 5 * 60, Within = 9 * 60 },
        new() { Tile = "flower-stems-peach", Becomes = "flowers-peach", After = 5 * 60, Within = 9 * 60 },
        new() { Tile = "spike-stems", Becomes = "blue-spikes", After = 5 * 60, Within = 9 * 60 },
        new() { Tile = "daisy-stems", Becomes = "daisies", After = 5 * 60, Within = 9 * 60 },
        new() { Tile = "bare-tree", Becomes = "blossom-tree", After = 8 * 60, Within = 14 * 60 },
        // What grows in the grass comes back (decision 0086): tall grass and a fern from their stubble, a bush from what
        // was cut of it, mushrooms from their spawn. Each stops feet exactly as what it grows into.
        new() { Tile = "cut-grass", Becomes = "tall-grass", After = 3 * 60, Within = 6 * 60 },
        new() { Tile = "cut-seed-grass", Becomes = "seed-grass", After = 3 * 60, Within = 6 * 60 },
        new() { Tile = "cut-pampas", Becomes = "pampas", After = 3 * 60, Within = 6 * 60 },
        new() { Tile = "cut-foxtails", Becomes = "foxtails", After = 3 * 60, Within = 6 * 60 },
        new() { Tile = "cut-sedge", Becomes = "sedge", After = 3 * 60, Within = 6 * 60 },
        new() { Tile = "cut-fern", Becomes = "fern", After = 3 * 60, Within = 6 * 60 },
        new() { Tile = "cut-gold-fern", Becomes = "gold-fern", After = 3 * 60, Within = 6 * 60 },
        // The silver meadow's (decision 0175).
        new() { Tile = "cut-silver-fern", Becomes = "silver-fern", After = 3 * 60, Within = 6 * 60 },
        new() { Tile = "cut-silver-bush", Becomes = "silver-bush", After = 8 * 60, Within = 14 * 60 },
        new() { Tile = "cut-emberheart", Becomes = "emberheart", After = 8 * 60, Within = 14 * 60 },
        new() { Tile = "cut-moonheart", Becomes = "moonheart", After = 8 * 60, Within = 14 * 60 },
        new() { Tile = "cut-reeds", Becomes = "reeds", After = 3 * 60, Within = 6 * 60 },
        new() { Tile = "cut-fanleaf", Becomes = "fanleaf", After = 3 * 60, Within = 6 * 60 },
        new() { Tile = "cut-long-leaf", Becomes = "long-leaf", After = 3 * 60, Within = 6 * 60 },
        new() { Tile = "cut-bush", Becomes = "bush", After = 8 * 60, Within = 14 * 60 },
        new() { Tile = "mushroom-spawn", Becomes = "mushrooms", After = 6 * 60, Within = 10 * 60 },
        new() { Tile = "amber-spawn", Becomes = "amber-caps", After = 6 * 60, Within = 10 * 60 },
        // Tea puts out new leaves where they were picked (decision 0137).
        new() { Tile = "grove-tea-picked", Becomes = "grove-tea", After = 3 * 60, Within = 5 * 60 },
        // What grows in the hollows of the harder rock (decision 0182): the plants again from what is left of them; pearls in an empty nest, which take their time; and a crystal set on rock, which grows into a small one.
        new() { Tile = "cut-dewleaf", Becomes = "dewleaf", After = 4 * 60, Within = 8 * 60 },
        new() { Tile = "cut-cupleaf", Becomes = "cupleaf", After = 4 * 60, Within = 8 * 60 },
        new() { Tile = "cut-coral-cup", Becomes = "coral-cup", After = 8 * 60, Within = 14 * 60 },
        new() { Tile = "cut-curlfern", Becomes = "curlfern", After = 6 * 60, Within = 10 * 60 },
        new() { Tile = "pearl-nest", Dry = true, Becomes = "cave-pearls", After = 30 * 60, Within = 50 * 60 },
        .. Hues.Names.Select(hue => new GrowthRule { Tile = "crystal-seed-" + hue, Dry = true, Becomes = "crystal-small-" + hue, After = 10 * 60, Within = 18 * 60, On = Tiles.RockGrounds }),
        // A snapper's jaws let go of whatever they had, and open again (decision 0266).
        new() { Tile = "snap-trap-shut", Dry = true, Becomes = "snap-trap", After = 12, Within = 18 },
        // A torch that rain has put out is dry after a while, and burns again by itself (decision 0269).
        new() { Tile = "wet-torch", Dry = true, Becomes = "torch", After = 14, Within = 24 },
        // A furnace burns out, and what lay on the anvil is taken away, some seconds after the last thing was made there (decision 0189).
        new() { Tile = "furnace-lit", Dry = true, Becomes = "furnace", After = 6, Within = 6 },
        new() { Tile = "anvil-lit", Dry = true, Becomes = "anvil", After = 2.4, Within = 2.4 },
        new() { Tile = "bellows-at-work", Dry = true, Becomes = "bellows", After = 6, Within = 6 },
        // A clam makes another pearl (decision 0168), the violet one taking its time.
        new() { Tile = "coral-clam-bare", Dry = true, Becomes = "coral-clam", After = 14 * 60, Within = 24 * 60 },
        new() { Tile = "violet-clam-bare", Dry = true, Becomes = "violet-clam", After = 40 * 60, Within = 60 * 60 },
        // What grows in the far lands, from what is left of it (decision 0282).
        .. Harvests.All.ToArray().Select(static h => new GrowthRule { Tile = h.Tile, Becomes = h.Plant, After = h.After, Within = h.Within }),
    ];
}
