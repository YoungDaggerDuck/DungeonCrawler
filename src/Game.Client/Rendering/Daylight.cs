// Daylight (decision 0072): the numbers of the light that falls where the cave's roof has fallen away, on ground open
// to the sky (TileKind.Sky). How bright a place looks is the client's business, so they are here, in one place, for an
// hour of the day to move later. LightField.AddDaylight lays it; there is no stamp and nothing is kept.
//
//   Under the opening's rim the sky is narrow, and the light is Shade: a deep green at about a third of full day
//   (decision 0085; it was a cool sky blue).
//   From Deep tiles in, it is Sun, a warm white, full day: the art is painted as it looks in full light.
//   Between, a step at a time. A slow field of noise moves over it by the clock: cloud shadow passing over grass,
//   in pools some six tiles across that take up to a fifth of the day (decision 0085).
//   Round an opening the rim's blue falls off by half a tile out, for Deep tiles (LightField.AddDaylight).

using Engine.Graphics;
using Game.Art;

namespace Game.Rendering;

public static class Daylight
{
    /// <summary>How many tiles in from the edge of the sky full day is reached (four since decision 0085's second round: a wider dim margin; it was three); the sky is read this far past the field.</summary>
    public const int Deep = 4;

    /// <summary>Full day, from the third tile in: a warm white.</summary>
    public static readonly Rgba Sun = new(255, 248, 226);

    /// <summary>
    /// Under the rim of an opening: a deep green at about a third of full day (decision 0085: the sun's colour times
    /// 0.33, 0.42 and 0.33, as the edge of the owner's meadow and the shade of their study are), or milestone 16's cool
    /// sky blue with Look.GreenShade off.
    /// </summary>
    public static readonly Rgba Shade = Look.GreenShade ? new Rgba(66, 86, 58) : new Rgba(78, 98, 140);

    /// <summary>How strong the day is. There is no hour yet: day is constant.</summary>
    public const double Strength = 1;

    /// <summary>
    /// How much the cloud shadow takes away at its deepest, as a share of the day: a faint passing, never a band of dark
    /// over the open meadow (art round 25: at 0.24 it read as a shadow cast by nothing).
    /// </summary>
    public const double Drift = 0.1;

    /// <summary>How many tiles across a cloud's shadow is, and how many tiles a second it moves, west to east.</summary>
    public const double DriftTiles = 6, DriftSpeed = 1 / 3.0;

    /// <summary>
    /// How much the standing shade takes away at its deepest, as a share of the day (decision 0085): light falls through
    /// a canopy far overhead, so the open ground has small soft patches of shade, a tile or two across, which do not move.
    /// The deep shade is the trees' own (ArtLibrary.Shade): the owner's open grass is bright (art round 25; the patches
    /// were three tiles across and deeper, and read as broad bands).
    /// </summary>
    public const double Dapple = 0.2;

    /// <summary>How many tiles across a patch of standing shade is, about.</summary>
    public const double DappleTiles = 1.6;

    /// <summary>Where on its noise a cloud's shadow and the standing shade begin: below these the ground is in full sun.</summary>
    public const double CloudFrom = 0.4, DappleFrom = 0.62;

    /// <summary>
    /// The light of the Blushgrove (decision 0137; tools/mockups/blushgrove.py): an afternoon in warm pools with cool shade between, low sun as the dusk comes, and an evening blue enough for lanterns; and within its
    /// house, the day that falls in, and next to none of an evening but the hearth's and the lamps'.
    /// </summary>
    static readonly (float R, float G, float B) GroveSun = (1.00f, 0.98f, 0.90f), GroveShade = (0.86f, 0.83f, 0.85f), GroveLow = (0.92f, 0.67f, 0.60f), GroveNight = (0.355f, 0.365f, 0.62f), Room = (0.92f, 0.84f, 0.77f), RoomNight = (0.27f, 0.235f, 0.30f);

    /// <summary>How far the dusk has come where the sun is at its lowest, between the day and the night.</summary>
    const double Low = 0.42;

    /// <summary>The Blushgrove's light at a tile under its open sky, so deep in as At's; and within its house; as far as the dusk has come.</summary>
    public static (float R, float G, float B) InGrove(double depth, int x, int y, double dusk, bool room)
    {
        if (room) return Towards(Room, RoomNight, dusk);
        // (No cloud passes over it, as one does over a meadow: its shade holds still.)
        double pools = Math.Clamp((Engine.Noise.VNoise((x + 0.5) / 6, (y + 0.5) / 6, 0xDA73) - 0.30) / 0.34, 0, 1);
        (float R, float G, float B) day = Towards(GroveShade, GroveSun, pools);
        // A little darker under the rock round it, all the way round.
        float rim = (float)(0.90 + 0.10 * Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
        (float R, float G, float B) now = dusk <= 0 ? day : dusk < Low ? Towards(day, GroveLow, dusk / Low) : Towards(GroveLow, GroveNight, (dusk - Low) / (1 - Low));
        return (now.R * rim, now.G * rim, now.B * rim);
    }

    /// <summary>
    /// The light of Amberhollow (decision 0140; tools/mockups/tavern.py): a warm day with a little shade under its trees, a low amber sun, and an evening blue enough for every lamp to count; and within the tavern, the day that falls in through its windows, and next to none of
    /// an evening but the fires' and the candles'.
    /// </summary>
    static readonly (float R, float G, float B) AmberSun = (1.02f, 0.985f, 0.92f), AmberShade = (0.88f, 0.835f, 0.80f), AmberLow = (0.96f, 0.68f, 0.52f), AmberNight = (0.335f, 0.345f, 0.62f), Hall = (0.86f, 0.785f, 0.71f), HallNight = (0.31f, 0.255f, 0.35f);

    /// <summary>Amberhollow's light at a tile under its open sky, so deep in as At's; and within its house; as far as the dusk has come.</summary>
    public static (float R, float G, float B) InAmber(double depth, int x, int y, double dusk, bool room)
    {
        if (room) return Towards(Hall, HallNight, dusk);
        double pools = Math.Clamp((Engine.Noise.VNoise((x + 0.5) / 7, (y + 0.5) / 7, 0xA3BE) - 0.28) / 0.34, 0, 1);
        (float R, float G, float B) day = Towards(AmberShade, AmberSun, pools);
        float rim = (float)(0.90 + 0.10 * Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
        (float R, float G, float B) now = dusk <= 0 ? day : dusk < Low ? Towards(day, AmberLow, dusk / Low) : Towards(AmberLow, AmberNight, (dusk - Low) / (1 - Low));
        return (now.R * rim, now.G * rim, now.B * rim);
    }

    /// <summary>
    /// The light of the island's coast (decision 0162; tools/mockups/coast.py, "the light of an open coast"): there is no rock far overhead, so the day is whole and nearly white, with no standing shade in it; a cloud's
    /// shadow passes over sand and sea in broad pools, deeper than over a meadow and a little cool; and under the rock at a beach's back it is the rock's own cool shade, not the green of leaves.
    /// </summary>
    static readonly (float R, float G, float B) CoastSun = (1.00f, 0.995f, 0.955f), CoastCloud = (0.82f, 0.832f, 0.85f), CoastRim = (0.40f, 0.43f, 0.48f);

    /// <summary>How many tiles across a cloud's shadow on the coast is; and where on its field the shadow is whole and where it is gone (most of the coast is in the sun).</summary>
    public const double CoastCloudTiles = 12, CoastCloudWhole = 0.24, CoastCloudGone = 0.48;

    /// <summary>The least share of the day an open tile of the coast has, by its faintest colour: under the middle of a cloud.</summary>
    public const double CoastLeast = 0.82;

    /// <summary>The day at a tile of the island's coast, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) OnCoast(double depth, int x, int y, double clock)
    {
        double across = x + 0.5 + clock * DriftSpeed, down = (y + 0.5) * 1.25;
        double field = 0.72 * Engine.Noise.VNoise(across / CoastCloudTiles, down / CoastCloudTiles, 0xC0A5) + 0.28 * Engine.Noise.VNoise(across / (0.4 * CoastCloudTiles), down / (0.4 * CoastCloudTiles), 0xC0A6);
        double sun = Math.Clamp((field - CoastCloudWhole) / (CoastCloudGone - CoastCloudWhole), 0, 1);
        (float R, float G, float B) day = Towards(CoastCloud, CoastSun, sun * sun * (3 - 2 * sun));
        return Towards(CoastRim, day, Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
    }

    /// <summary>
    /// The light of the two places where the lands of the island meet (decisions 0175 and 0176; tools/mockups/borderland2.py): each has a dim sky of its own, the silver meadow a blue one, as of the moon, the warm lagoon a cooler and darker one. It is still, and lies over all of the place alike, a little
    /// less at its edge; everything bright there is a lamp of the place's own.
    /// </summary>
    static readonly (float R, float G, float B) Silver = (0.28f, 0.34f, 0.48f), Lagoon = (0.42f, 0.43f, 0.50f);

    /// <summary>The light at a tile of either, so deep in as At's.</summary>
    public static (float R, float G, float B) OnBorder(double depth, bool lagoon)
    {
        float rim = (float)(0.72 + 0.28 * Math.Clamp((depth - 1) / 2, 0, 1));
        (float R, float G, float B) sky = lagoon ? Lagoon : Silver;
        return (sky.R * rim, sky.G * rim, sky.B * rim);
    }

    /// <summary>
    /// The light of Whitefell, the snow land (milestone 30): a bright cold day, its shade blue: under a passing cloud, and under the rock at its edge.
    /// </summary>
    static readonly (float R, float G, float B) SnowSun = (0.985f, 0.99f, 1.00f), SnowCloud = (0.80f, 0.865f, 0.97f), SnowRim = (0.44f, 0.54f, 0.76f);

    /// <summary>The day at a tile of it, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) OnSnow(double depth, int x, int y, double clock)
    {
        double across = (x + 0.5 + clock * DriftSpeed) / 10, down = (y + 0.5) * 1.25 / 10, field = 0.72 * Engine.Noise.VNoise(across, down, 0x5A0B) + 0.28 * Engine.Noise.VNoise(across * 2.5, down * 2.5, 0x5A0C);
        double sun = Math.Clamp((field - 0.26) / 0.24, 0, 1);
        return Towards(SnowRim, Towards(SnowCloud, SnowSun, sun * sun * (3 - 2 * sun)), Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
    }

    /// <summary>
    /// The light of Reedmere, the marsh (milestone 30): a sky grey and green with mist, the sun in it somewhere, so that it is soft and nothing throws a hard shade; gold where the mist is thin.
    /// </summary>
    static readonly (float R, float G, float B) MarshSun = (0.985f, 0.965f, 0.84f), MarshCloud = (0.77f, 0.83f, 0.76f), MarshRim = (0.38f, 0.45f, 0.42f);

    /// <summary>The day at a tile of it, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) OnMarsh(double depth, int x, int y, double clock)
    {
        double across = (x + 0.5 + clock * DriftSpeed * 0.6) / 13, down = (y + 0.5) * 1.25 / 13, field = 0.75 * Engine.Noise.VNoise(across, down, 0x5A0D) + 0.25 * Engine.Noise.VNoise(across * 2.5, down * 2.5, 0x5A0E), sun = Math.Clamp((field - 0.34) / 0.36, 0, 1);
        return Towards(MarshRim, Towards(MarshCloud, MarshSun, sun * sun * (3 - 2 * sun)), Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
    }

    /// <summary>
    /// The light on the isle of fire (milestone 30): a sky full of smoke, red under it; what one sees by there is the lava.
    /// </summary>
    static readonly (float R, float G, float B) SmokeThin = (0.50f, 0.445f, 0.49f), SmokeThick = (0.34f, 0.30f, 0.36f), SmokeRim = (0.22f, 0.19f, 0.25f);

    /// <summary>The day at a tile of it, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) OnFire(double depth, int x, int y, double clock)
    {
        double across = (x + 0.5 + clock * DriftSpeed * 1.4) / 9, down = (y + 0.5) * 1.25 / 9, field = 0.7 * Engine.Noise.VNoise(across, down, 0x5A11) + 0.3 * Engine.Noise.VNoise(across * 2.5, down * 2.5, 0x5A12), thin = Math.Clamp((field - 0.32) / 0.34, 0, 1);
        return Towards(SmokeRim, Towards(SmokeThick, SmokeThin, thin * thin * (3 - 2 * thin)), Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
    }

    /// <summary>Where the isle of fire comes down to the sea its smoke thins and the day comes in under it: on the sand some of it, over the shallows most.</summary>
    public static (float R, float G, float B) OnFireShore(double depth, int x, int y, double clock, bool sea) =>
        Towards(OnFire(depth, x, y, clock), OnCoast(depth, x, y, clock), sea ? 0.74 : 0.46);

    /// <summary>
    /// The light on the isle of ruins (milestone 30): late, warm and low, as if it had been the last hour of the day there ever since; its shade is violet.
    /// </summary>
    static readonly (float R, float G, float B) LateSun = (1.00f, 0.945f, 0.80f), LateCloud = (0.80f, 0.745f, 0.765f), LateRim = (0.44f, 0.40f, 0.52f);

    /// <summary>The day at a tile of it, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) OnRuins(double depth, int x, int y, double clock)
    {
        double across = (x + 0.5 + clock * DriftSpeed) / 12, down = (y + 0.5) * 1.25 / 12, field = 0.72 * Engine.Noise.VNoise(across, down, 0x5A13) + 0.28 * Engine.Noise.VNoise(across * 2.5, down * 2.5, 0x5A14), sun = Math.Clamp((field - 0.30) / 0.26, 0, 1);
        return Towards(LateRim, Towards(LateCloud, LateSun, sun * sun * (3 - 2 * sun)), Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
    }

    /// <summary>
    /// The light under the trees of the palm isle (milestone 30): a bright hot day, and standing pools of green shade in it.
    /// </summary>
    static readonly (float R, float G, float B) PalmSun = (1.00f, 0.985f, 0.915f), PalmShade = (0.72f, 0.80f, 0.74f), PalmRim = (0.40f, 0.50f, 0.50f);

    /// <summary>The day at a tile of it, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) OnPalms(double depth, int x, int y, double clock)
    {
        double across = (x + 0.5 + clock * DriftSpeed * 0.5) / 6.5, down = (y + 0.5) * 1.2 / 6.5, field = 0.7 * Engine.Noise.VNoise(across, down, 0x5A15) + 0.3 * Engine.Noise.VNoise(across * 2.3, down * 2.3, 0x5A16), sun = Math.Clamp((field - 0.33) / 0.20, 0, 1);
        return Towards(PalmRim, Towards(PalmShade, PalmSun, sun * sun * (3 - 2 * sun)), Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
    }

    /// <summary>
    /// The light in a place where nobody is any more (milestone 31: a graveyard, an empty village): a low grey sky that never quite clears, cool, the same in the morning as at noon, so that a candle is a light there.
    /// </summary>
    static readonly (float R, float G, float B) PaleSky = (0.60f, 0.655f, 0.735f), PaleCloud = (0.515f, 0.565f, 0.655f), PaleRim = (0.25f, 0.285f, 0.375f);

    /// <summary>The day at a tile of it, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) OnPale(double depth, int x, int y, double clock)
    {
        double across = (x + 0.5 + clock * DriftSpeed * 0.5) / 15, down = (y + 0.5) * 1.25 / 15, field = 0.75 * Engine.Noise.VNoise(across, down, 0x5A19) + 0.25 * Engine.Noise.VNoise(across * 2.5, down * 2.5, 0x5A1A), sky = Math.Clamp((field - 0.36) / 0.28, 0, 1);
        return Towards(PaleRim, Towards(PaleCloud, PaleSky, sky * sky * (3 - 2 * sky)), Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
    }

    /// <summary>
    /// The light on the reef (milestone 31): the day as it comes down through water, green and blue, though there is none there. What plays over the ground in it is WorldRenderer.Nets.cs's.
    /// </summary>
    static readonly (float R, float G, float B) SeaSun = (0.80f, 0.945f, 0.97f), SeaShade = (0.60f, 0.79f, 0.875f), SeaRim = (0.30f, 0.43f, 0.56f);

    /// <summary>The day at a tile of it, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) OnReef(double depth, int x, int y, double clock)
    {
        double across = (x + 0.5 + clock * DriftSpeed * 0.7) / 9, down = (y + 0.5) * 1.2 / 9, field = 0.7 * Engine.Noise.VNoise(across, down, 0x5A1D) + 0.3 * Engine.Noise.VNoise(across * 2.3, down * 2.3, 0x5A1E), sun = Math.Clamp((field - 0.36) / 0.28, 0, 1);
        return Towards(SeaRim, Towards(SeaShade, SeaSun, sun * sun * (3 - 2 * sun)), Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
    }

    /// <summary>
    /// The light by the river that carries the sky (milestone 31): it is always night there, and over it go the lights of the north, green and violet, in long folds that wander.
    /// </summary>
    static readonly (float R, float G, float B) StarDark = (0.265f, 0.325f, 0.555f), StarRim = (0.14f, 0.17f, 0.33f), FoldGreen = (0.33f, 0.80f, 0.68f), FoldViolet = (0.60f, 0.42f, 0.86f);

    /// <summary>The light at a tile of it, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) AtNight(double depth, int x, int y, double clock)
    {
        // A fold: a band that runs from side to side and bends, bright along one edge and dying away from there.
        double Fold(double far, int salt, double speed)
        {
            double way = y * 0.9 + 7.5 * Engine.Noise.VNoise((x + clock * speed) / 11.0, clock * 0.035, salt) + x * 0.16 + clock * speed * 0.35, at = way / far;
            at -= Math.Floor(at);
            double strong = Math.Clamp((Engine.Noise.VNoise((x - clock * speed * 1.4) / 9.0, clock * 0.05 + 7, salt + 1) - 0.30) / 0.40, 0, 1);
            return (at < 0.10 ? at / 0.10 : Math.Pow(1 - (at - 0.10) / 0.90, 2.6)) * strong;
        }
        double green = Fold(13, 0x5A20, 0.55), violet = Fold(17, 0x5A23, -0.42);
        (float R, float G, float B) night = Towards(Towards(StarDark, FoldGreen, 0.62 * green), FoldViolet, 0.50 * violet);
        return Towards(StarRim, night, Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
    }

    /// <summary>
    /// The light in the red wood (milestone 31): the sun low and golden between the trees, and brown shade that stands.
    /// </summary>
    static readonly (float R, float G, float B) GoldSun = (1.00f, 0.95f, 0.83f), GoldShade = (0.80f, 0.715f, 0.69f), GoldRim = (0.46f, 0.40f, 0.45f);

    /// <summary>The day at a tile of it, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) InAutumn(double depth, int x, int y, double clock)
    {
        double across = (x + 0.5 + clock * DriftSpeed * 0.5) / 8, down = (y + 0.5) * 1.2 / 8, field = 0.7 * Engine.Noise.VNoise(across, down, 0x5A1B) + 0.3 * Engine.Noise.VNoise(across * 2.3, down * 2.3, 0x5A1C), sun = Math.Clamp((field - 0.38) / 0.24, 0, 1);
        return Towards(GoldRim, Towards(GoldShade, GoldSun, sun * sun * (3 - 2 * sun)), Math.Clamp((depth - 1) / (Deep - 1), 0, 1));
    }

    /// <summary>
    /// The shade under the rock round an oasis (decision 0185; tools/mockups/sandstone_oasis.py): warm, off the sand and the stone, not the green of leaves. All else of its day is as over a meadow (At).
    /// </summary>
    public static readonly Rgba SandShade = new(98, 79, 70);

    /// <summary>The day at a tile of an oasis, so deep in from the edge of the sky as At's, by the clock.</summary>
    public static (float R, float G, float B) OnSand(double depth, int x, int y, double clock) => Day(depth, x, y, clock, SandShade);

    /// <summary>
    /// The light in a hall of marble (decision 0183): the stone itself is light through and through, evenly, a little less along its walls; a night-blue hall is as bright, and cooler. No cloud passes and nothing of it moves.
    /// </summary>
    static readonly (float R, float G, float B)[] Halls = [(0.965f, 0.96f, 0.97f), (0.97f, 0.94f, 0.935f), (0.87f, 0.90f, 0.995f)];

    /// <summary>The light at a tile of one, so deep in as At's: white 0, rose 1, navy 2.</summary>
    public static (float R, float G, float B) InHall(double depth, int which)
    {
        float rim = (float)(0.988 + 0.012 * Math.Clamp((depth - 1) / 2, 0, 1)); // (hardly any: "too much shading that we don't need", the owner said of its floor)
        (float R, float G, float B) hall = Halls[which];
        return (hall.R * rim, hall.G * rim, hall.B * rim);
    }

    static (float R, float G, float B) Towards((float R, float G, float B) a, (float R, float G, float B) b, double t) => ((float)(a.R + (b.R - a.R) * t), (float)(a.G + (b.G - a.G) * t), (float)(a.B + (b.B - a.B) * t));

    /// <summary>The least share of the day any open tile has: under a cloud's deepest and in the standing shade at once.</summary>
    public const double Least = (1 - Drift) * (1 - Dapple);

    /// <summary>
    /// The day at a sky tile of a depth in tiles (1 under the rim to Deep and more in the open, between for a tile whose
    /// nearest ground not under the sky is corner to corner), by the clock, as numbers from 0 to 1: the rim's blue to the
    /// sun's white, times the strength and the cloud shadow passing over the place.
    /// </summary>
    public static (float R, float G, float B) At(double depth, int x, int y, double clock) => Day(depth, x, y, clock, Shade);

    static (float R, float G, float B) Day(double depth, int x, int y, double clock, Rgba shade)
    {
        double t = Math.Clamp((depth - 1) / (double)(Deep - 1), 0, 1);
        // A passing cloud: none over some two fifths of the ground, then deepening to its full (art round 24: a cloud over
        // all of it, deepest at its middle, left a screen a fifth darker than the owner's).
        double cloud = Engine.Noise.VNoise((x + 0.5 + clock * DriftSpeed) / DriftTiles, (y + 0.5) / DriftTiles, 0xDA71);
        double drift = 1 - Drift * Math.Clamp((cloud - CloudFrom) / (1 - CloudFrom - 0.1), 0, 1);
        // The standing shade: nothing over about three fifths of the ground, then deepening to its full over a fifth of the
        // noise (it lay over half the ground before round 24).
        double patch = Engine.Noise.VNoise((x + 0.5) / DappleTiles, (y + 0.5) / DappleTiles, 0xDA72);
        double dapple = 1 - Dapple * Math.Clamp((patch - DappleFrom) / 0.2, 0, 1);
        double k = Strength * drift * dapple / 255.0;
        return ((float)((shade.R + (Sun.R - shade.R) * t) * k), (float)((shade.G + (Sun.G - shade.G) * t) * k), (float)((shade.B + (Sun.B - shade.B) * t) * k));
    }
}
