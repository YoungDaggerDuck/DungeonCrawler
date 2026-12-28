// The shared ramps every picture takes its colours from (engine guide §6): steps from dark to light.
// Along a ramp the hue turns warmer towards the light and bluer or redder towards the shade, and the darks
// lean to plum and indigo. No pure black, no pure grey, and white only for glints. Light comes from the
// upper left.
//
// Art is painted as a thing looks in full light: light can only take away (engine guide §5.9). So the ramps
// are bright and saturated, as the owner's references are where the light falls (docs/art/style.md).
//
// A ramp is indexed from 0 (darkest). Pictures name colours by ramp and step, so changing a ramp here changes
// every picture that uses it.

using Engine.Graphics;

namespace Game.Art;

public static class Palette
{
    /// <summary>Some colours, written one after another: "#1c3222 #2b4f2c".</summary>
    public static Rgba[] Row(string hex) => [.. hex.Split(' ').Select(Rgba.Hex)];

    /// <summary>The darkest colour a picture may hold: a shadow on the ground, the window round the game. Not for outlines.</summary>
    public static readonly Rgba Ink = Rgba.Hex("#1a1320");

    /// <summary>
    /// What is not seen at all: the top of a wall away from its rim, the depth of a pit. It is black in any
    /// light, as a place no light reaches is. It is the one pure black, and it is never part of a thing.
    /// </summary>
    public static readonly Rgba Void = new(0, 0, 0);

    /// <summary>
    /// The steps into Void where the dark of a wall's top begins, darkest last: very dark greys, leaning a
    /// hair to indigo as the other darks do. So the black is not cut out of the rock but fades in over a few
    /// pixels, which is easier on the eye (docs/decisions/0023-a-top-is-seen-half-a-tile-in.md).
    /// </summary>
    public static readonly Rgba[] Gloom = Ramp("#19181e", "#111015", "#09090c");

    // Clay is the cave's floor: a dusty terracotta, pinker than it is orange, because a torch's light adds the orange.
    // Ochre is the rock of its walls: browner and deeper than the floor at its foot.
    public static readonly Rgba[] Clay = Ramp("#2c1424", "#582830", "#84463e", "#aa6759", "#c47e68", "#dc9e80", "#f2c8a4");
    public static readonly Rgba[] Ochre = Ramp("#24121c", "#432620", "#5c3a26", "#74492a", "#8c5e32", "#a87a44", "#c9a064");
    public static readonly Rgba[] Stone = Ramp("#1e1a2e", "#332d49", "#4c4767", "#6b6a8a", "#8f92ad", "#b6bccc", "#dde3ea");
    public static readonly Rgba[] Wood = Ramp("#2e1a26", "#54302a", "#80492c", "#aa6a34", "#cf9548", "#ecc474");
    public static readonly Rgba[] Skin = Ramp("#6a2f3e", "#a5544a", "#d5885f", "#f0b684", "#fbdcb0");
    public static readonly Rgba[] Copper = Ramp("#4a1c2c", "#8a2f2a", "#c8502a", "#ee8236", "#fbb85a");
    public static readonly Rgba[] Cloth = Ramp("#1b2350", "#25448a", "#2f72b8", "#4aa6d8", "#8ed8ec");
    public static readonly Rgba[] Leather = Ramp("#2c1626", "#532a2c", "#82482e", "#ac6c3a", "#d39a54");
    public static readonly Rgba[] Leaf = Ramp("#153040", "#1f5548", "#33803f", "#62ab3c", "#a5d14a", "#dcec7c");
    public static readonly Rgba[] Flame = Ramp("#7a1f2b", "#c8381f", "#f26a1c", "#fca62a", "#ffd95a", "#fff6c8");
    public static readonly Rgba[] Bone = Ramp("#5a4a60", "#9a8c90", "#d3c6b4", "#f6eedc", "#ffffff");
    public static readonly Rgba[] Metal = Ramp("#222038", "#3e4263", "#68758f", "#9db0c0", "#d6e4ea");

    // The cold sea-green of mossdeep's glowcaps, darkest first: the gills and the buds of a moss clump, then the caps,
    // whose three lightest steps shine.
    public static readonly Rgba[] Glowcap = Ramp("#2f6f62", "#3f8a78", "#62cfae", "#a6f2d6", "#eafff4");

    // Natural places (decision 0071, 0076). Water that lies still, from a plum-teal deep to a pale green shallow; the
    // spring under the sky, a deep turquoise to near white; silt, a pale wet bank; blossom, plum through rose to a
    // pale pink; and bloom, the violet of flowers.
    public static readonly Rgba[] Water = Ramp("#1a1a2e", "#1c2f3c", "#1f4548", "#2b5c55", "#457a66", "#7ba383");
    public static readonly Rgba[] Spring = Ramp("#123a4a", "#17606e", "#1f8a93", "#3fb2b4", "#86d8d2", "#d8f6ee");
    // The meadow's pool (decision 0081), from the owner's second picture: a teal from its deep to its shallows and the
    // pale line at its bank; the cut of earth under a north bank; and its lily pads.
    public static readonly Rgba[] Pool = Ramp("#235a62", "#2a6870", "#33767e", "#3d848a", "#4f9a9a", "#8cc8c0");
    public static readonly Rgba[] Bank = Ramp("#4d4030", "#66563c", "#80704c");
    public static readonly Rgba[] Pad = Ramp("#2c6a3a", "#3f8a3e", "#5aa646", "#86c456");
    // The pond's plants as the owner chose them (decision 0089): small bright pads, a yellow bud on one, and the larger
    // pad a pink water lily opens on.
    public static readonly Rgba[] PondPad = Ramp("#245a26", "#3a8a34", "#55b043", "#86d65e");
    public static readonly Rgba[] PadBud = Ramp("#e8962c", "#f6d94c", "#fff0a0");
    public static readonly Rgba[] LilyPad = Ramp("#1e4a26", "#2f6a32", "#45893c", "#64a84a", "#8cc865");
    public static readonly Rgba[] Lotus = Ramp("#a3416c", "#cf5f8a", "#ef8fb0", "#fbc3d4", "#fff4f7");
    public static readonly Rgba[] LotusHeart = Ramp("#e9982c", "#ffe36a");
    public static readonly Rgba[] Silt = Ramp("#4b4048", "#6a5e5c", "#8a7c70", "#a69882", "#c2b59a", "#ddd2b6");
    public static readonly Rgba[] Blossom = Ramp("#3c1a33", "#6e2a4c", "#a44768", "#d4738c", "#f0a6b6", "#fcd8de");
    public static readonly Rgba[] Bloom = Ramp("#2c1a48", "#4a2a78", "#7046a8", "#9c72d0", "#c8a8ec");

    // The meadow, from the owner's own pictures (decisions 0077 to 0079; docs/art/style.md). The colour is the
    // second picture's, the one the owner called better coloured: warm yellow-greens in the light, a deep blue-green
    // in the shade. A body is its middle tones and the light its brightest, never its middle laid flat all over, which
    // reads grey-olive (rounds 11 and 12, docs/art/log.md). Each is
    // taken back from how it shows under the day to how it is in full white light, and turns hue with the light. They
    // have more steps than other ramps (the owner's crowns use seven), and no step is near black, though the pictures'
    // own outline greens are: a picture uses at most five steps of one in any one lump or body.
    //   Meadow   grass: its shade, its four body tones, clover and clover in the sun, and the palest tip of a blade
    //   Earth    bare earth showing through grass: a warm pinkish brown, lighter than the grass, so that a patch
    //            is a worn place in the sun and never a hole (review 1, S3)
    //   Canopy   the crowns of broad trees, bushes, ferns and the leaves of flowers: a deep blue-green shade to a
    //            yellow glint
    //   Bark     trunks, logs and stumps: a red brown, lit to a pale tan
    public static readonly Rgba[] Meadow = Ramp("#2b5f30", "#38772c", "#44892e", "#539b31", "#64ad35", "#74b638", "#8bc13d", "#bce459");
    public static readonly Rgba[] Canopy = Ramp("#1a3826", "#275133", "#366935", "#498339", "#669f3b", "#92bf3e", "#c6e649");
    public static readonly Rgba[] Bark = Ramp("#372a21", "#513c29", "#705233", "#906b42", "#b68d57", "#dfba7e");
    //   Needle     a spruce: the darkest tree, a deep blue-green lit to a yellow green along the top of each tier
    //   Gold       a birch turned gold
    //   Birchbark  a birch's trunk: its dark marks, then grey to white
    public static readonly Rgba[] Needle = Ramp("#1b4233", "#26583f", "#337045", "#43874c", "#56a152", "#72bb4c");
    public static readonly Rgba[] Gold = Ramp("#484a27", "#6c6a2e", "#948c35", "#c0ae3c", "#e4cf47", "#f8ec5c", "#ffff86");
    public static readonly Rgba[] Birchbark = Ramp("#585d55", "#8d8a86", "#c2bab9", "#ede8ee", "#ffffff");
    //   Fieldstone a meadow's boulders and pebbles: a warm grey, lit to near white, where the cave's stone is violet
    //   Mushroom   caps, tan lit to cream; its last step is the stem
    public static readonly Rgba[] Fieldstone = Ramp("#3c433d", "#5a5d59", "#777871", "#a09f99", "#c7c5b7", "#e6e4e5");
    public static readonly Rgba[] Mushroom = Ramp("#554621", "#81682f", "#a6853e", "#cdab54", "#e7d6af");
    public static readonly Rgba[] Earth = Ramp("#5c4638", "#7a5e4c", "#8f705a", "#a08067", "#b09076");
    //   Sand       the skywell's warm sand (decisions 0104 and 0128), from its troughs to its lit crests and a grain of light
    /// <summary>Trodden earth in a forest (decision 0131), dark to light.</summary>
    public static readonly Rgba[] Soil = [Rgba.Hex("#3a2520"), Rgba.Hex("#51342a"), Rgba.Hex("#694434"), Rgba.Hex("#80543c"), Rgba.Hex("#966747"), Rgba.Hex("#ac7c55"), Rgba.Hex("#c09468")];

    public static readonly Rgba[] Sand = Ramp("#a47a55", "#bc9163", "#cda270", "#dab17d", "#e6c28e", "#f1d5a4", "#fbe9c4");
    // Petals, each from its shade to its light: yellow, white, pink and the blue of the spikes.
    // What the player builds with (decisions 0109 to 0111): the woods of the four floors, darkest first, the oak of beams, and
    // the two stones.
    public static readonly Rgba[] Honey = Ramp("#3a1f1c", "#6b3f26", "#8f5a2e", "#ad7438", "#c68c46", "#dba65a", "#efc67c");
    public static readonly Rgba[] Cherry = Ramp("#2e1418", "#5c2a24", "#7f3e2c", "#9f5536", "#b96c42", "#d08a56", "#e6ae78");
    public static readonly Rgba[] Walnut = Ramp("#22131a", "#3f2524", "#57352c", "#6f4736", "#875b42", "#a07352", "#bd936a");

    /// <summary>Driftwood, bleached by sun and salt (decision 0168).</summary>
    public static readonly Rgba[] Bleached = Ramp("#4c423e", "#6c6058", "#8a7c70", "#a69786", "#beb09c", "#d6cab4", "#ece2ce");
    public static readonly Rgba[] Beam = Ramp("#2a1620", "#4b2a28", "#734429", "#9a6330", "#c0853f", "#dcaa5c", "#f4d592");
    public static readonly Rgba[] Castle = Ramp("#1f1d30", "#37384f", "#525a74", "#737e97", "#98a4b6", "#bfc9d1", "#e6ebe6");
    // The temple's (decision 0120): the pale stone it is built of, the slabs of its floor, the light in it, and the moss that grows over
    // it, a cooler green than the meadow's grass and rounder.
    public static readonly Rgba[] TempleStone = Ramp("#241c32", "#423652", "#655877", "#8b7f9a", "#b0a6b9", "#d0c8d2", "#eae5e6", "#fffdf6");
    public static readonly Rgba[] Slab = Ramp("#2a2340", "#433b5c", "#5a5273", "#71698a", "#88809f", "#a29ab4", "#c2bbcd", "#dfdae3");
    public static readonly Rgba[] TempleLight = Ramp("#0d3742", "#125e68", "#1e938f", "#46cdb4", "#9df4d6", "#ecfff4");
    public static readonly Rgba[] Moss = Ramp("#12302a", "#1b4a33", "#2b6637", "#41833a", "#67a53c", "#95c544", "#cdea6a");

    /// <summary>The same, softer, in greens nearer the loam's own: moss that lies in patches in that ground (decision 0174).</summary>
    public static readonly Rgba[] SoftMoss = Ramp("#33502e", "#3b6233", "#467338", "#54843e", "#669645", "#7ba84f", "#94ba60");
    /// <summary>Wood that turned to stone (decision 0182): sawn and polished it shows its rings, rose and cream; its bark stayed grey.</summary>
    public static readonly Rgba[] Stonewood = Ramp("#3a2838", "#5b3f4e", "#805c66", "#a9807d", "#caa594", "#e4c9b1", "#f7ead6");
    public static readonly Rgba[] StoneBark = Ramp("#231f30", "#3a3448", "#57506a", "#7a728c", "#a098ae", "#c6bfcc", "#ebe5e6");
    public static readonly Rgba[] Rubblestone = Ramp("#28232c", "#47403f", "#6a6158", "#8f8474", "#b3a78f", "#d2c8ac", "#ece5cc");
    public static readonly Rgba[] Buttercup = Ramp("#9b851b", "#d9b42c", "#fedb43", "#fffe6b");
    public static readonly Rgba[] Daisy = Ramp("#dcd3cc", "#f7f3f0", "#ffffff");
    public static readonly Rgba[] Rose = Ramp("#bb6b7e", "#d489a1", "#fbb3d2", "#ffd1ee");
    public static readonly Rgba[] Spire = Ramp("#344e83", "#4969ac", "#6d8bd6", "#9fbbff", "#c3e7ff");
    // The other petals of the meadow's flowers (decision 0087), from the owner's second picture: a hot magenta, a warm
    // peach-orange and a soft violet, each from its shade to its lit petal.
    public static readonly Rgba[] Magenta = Ramp("#8e2f6e", "#c2408f", "#ee5fb4", "#ff9bd6");
    public static readonly Rgba[] Peach = Ramp("#b86a34", "#e08e44", "#f8b260", "#ffd690");
    public static readonly Rgba[] Lilac = Ramp("#5a4a9c", "#8068c8", "#a890ea", "#d0c0ff");

    /// <summary>Every ramp, by name: for the art lab, which checks that pictures keep to them.</summary>
    public static readonly (string Name, Rgba[] Steps)[] Ramps =
    [
        ("clay", Clay), ("ochre", Ochre), ("stone", Stone), ("wood", Wood), ("skin", Skin), ("copper", Copper), ("cloth", Cloth),
        ("leather", Leather), ("leaf", Leaf), ("flame", Flame), ("bone", Bone), ("metal", Metal), ("glowcap", Glowcap),
        ("water", Water), ("spring", Spring), ("silt", Silt), ("blossom", Blossom), ("bloom", Bloom),
        ("meadow", Meadow), ("earth", Earth), ("canopy", Canopy), ("bark", Bark), ("needle", Needle), ("fieldstone", Fieldstone), ("mushroom", Mushroom), ("gold", Gold), ("birchbark", Birchbark), ("buttercup", Buttercup), ("daisy", Daisy), ("rose", Rose), ("spire", Spire), ("magenta", Magenta), ("peach", Peach), ("lilac", Lilac), ("pool", Pool), ("bank", Bank), ("pad", Pad), ("temple-stone", TempleStone), ("slab", Slab), ("temple-light", TempleLight), ("moss", Moss),
    ];

    static Rgba[] Ramp(params string[] steps) => [.. steps.Select(Rgba.Hex)];

    /// <summary>A colour part of the way between two others: t is 0 for a and 1 for b.</summary>
    public static Rgba Between(Rgba a, Rgba b, double t) => Rgba.Lerp(a, b, (int)(t * 256));
}
