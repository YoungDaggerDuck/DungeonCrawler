// Where two lands of the island run into each other (decision 0173): the belt along their border in which they lie strewn in each other, and what the border has of its own (Content/Borders.cs). The owner, 26 December 2026: "not as cut off biome by biome";
// the plan: "Where two lands meet they are strewn among each other for 20 to 60 tiles". The map asks it for every tile near a border or the edge of a pocket (BiomeMap.Landed); it is a function of the place, the seed and the tables.
//
// The map's lands stay as they were: each tile is of the one its side of the line says, and whatever is planned (a plot, a structure) goes by that. What runs together is what a tile is made of (BiomeAt.Of, On, Cave): its rock, its floor, what lies loose on
// it, and how its caves open.
//
//   lobes   the line itself is moved by some thirty tiles either way, in lobes some fifty across, which leave islands of the one land in the other: the caves go by that, and blend across it
//   along   how far across the belt round that line a tile lies: from −1 at the one side to 1 at the other
//   rock    of the land over the line where a field of patches, some eight tiles across, outweighs how far off it is: half and half on the line, a patch now and then at the belt's rim, and here and there one farther out yet, an outlier
//   floor   the same, by smaller patches laid over those: so ash lies in patches on a floor of loam, and loam on ash
//   its own along stretches of the border, over most of the belt's breadth, the border's own rock; and its own ground over the greater part of the floor there, in patches again. Toward the damp land it is green, toward the dry one dusted and hot
//           (Game.Content's Basalt says how a tile's state tells that).
//
// Every patch is told by the tile. Its edge on the screen is the painter's.

using Engine;
using Game.Content;

namespace Game.Gen;

public static class Meeting
{
    /// <summary>How far the line is moved in lobes, in tiles, either way at the most; about a pocket's edge; and half the breadth of the belt there: a pocket is some thirty to sixty tiles across.</summary>
    public const double Lobes = 12, PocketLobes = 9, PocketBelt = 14;

    // How far past the belt's rim an outlier may lie, as a share of half its breadth: past it nothing is strewn.
    const double Reaches = 1.5;

    /// <summary>Farther than this from the lands' border, and from a pocket's edge, nothing is strewn, and nothing is asked.</summary>
    public const double Farthest = Lobes + 32 * Reaches, PocketFarthest = PocketLobes + PocketBelt * Reaches;

    // The patches' scales, in tiles, and how much each weighs against how far off the line is.
    const double LobeScale = 27, RockScale = 8.5, FloorScale = 4.6, RockWeighs = 5.0, FloorTakesRock = 0.6, FloorWeighs = 2.6;

    /// <summary>
    /// What a tile is made of near where two lands meet: `at` as the map has it, of the land its side of the line says; the lands in the order of the tables; `off` how many tiles off the line it lies, over 0 in the second; `half` half the breadth
    /// of the belt there, and `lobes` how far the line is moved at the most.
    /// </summary>
    public static BiomeAt Strewn(BiomeRules rules, int seed, int x, int y, BiomeAt at, int first, int second, double off, double half, double lobes)
    {
        // (Turned out of line with the tiles, as every broad field of the island is: Island.Turned.)
        double u = (12.0 * x - 5.0 * y) / (13 * LobeScale), v = (12.0 * y + 5.0 * x) / (13 * LobeScale);
        double along = (off + lobes * Num.Clamp(2.9 * (Noise.Fbm(u, v, seed ^ Parts.MeetingLobes, 2) - 0.5), -1, 1)) / half;
        if (Math.Abs(along) >= Reaches) return along > 0 ? at with { Of = second, On = second, Cave = second } : at with { Of = first, On = first, Cave = first };
        double rock = RockWeighs * (Noise.Fbm(x / RockScale, y / RockScale, seed ^ Parts.MeetingRock, 2) - 0.5);
        double floor = FloorTakesRock * rock + FloorWeighs * (Noise.VNoise(x / FloorScale, y / FloorScale, seed ^ Parts.MeetingFloor) - 0.5);
        int of = along + rock > 0 ? second : first, on = along + floor > 0 ? second : first;
        at = at with { Strewn = true, Of = of, On = on, Cave = along > 0 ? second : first, Other = along > 0 ? first : second, Weight = 0.5 * Math.Max(0, 1 - Math.Abs(along)) };
        if (rules.BorderOf(first, second) is not { } border) return at;

        // Whether the border's own rock is here: along a stretch of it, the more of the belt the deeper in the stretch, with a ragged edge.
        double toward = border.Dry == second ? along : -along;
        double stretch = Num.Clamp((Noise.VNoise((4.0 * x + 3.0 * y) / (5 * border.Kind.Across), (4.0 * y - 3.0 * x) / (5 * border.Kind.Across), seed ^ border.Stretches) - StretchFrom(border.Kind.Share)) / 0.16, -1, 1);
        if (stretch <= 0) return at;
        // (Broadest in the middle of a stretch and nothing at its ends, so that it lies on the border as a lens does, and is nowhere a hem along it.)
        double into = border.Kind.Broad * Math.Sqrt(stretch) - Math.Abs(along) + 0.55 * (Noise.VNoise(x / 9.0, y / 9.0, seed ^ border.Edges) - 0.5);
        double room = Num.Clamp(3 * into, 0, 1) * Num.Clamp(4 * stretch, 0, 1);
        if (into <= 0) return at;

        // How green, how dusted, how hot, by which way the lands lie; uneven from place to place.
        double uneven = Noise.Fbm(x / 6.0, y / 6.0, seed ^ border.Heats, 2) - 0.5, across = toward + 0.35 * uneven;
        double green = Num.Clamp((0.22 - across) / 0.82, 0, 1), dust = Num.Clamp(across / 0.6, 0, 1), heat = Num.Clamp((across + 0.38) / 0.5 + 0.5 * uneven, 0, 1);
        bool damp = green >= dust;
        ushort under = rules.Biomes[on].Ground;
        byte state = Basalt.Of(damp ? (int)Math.Floor(Basalt.MostGreen * green + 0.5) : 0, damp ? 0 : (int)Math.Floor(Basalt.MostDust * dust + 0.5), (int)Math.Floor(Basalt.MostHeat * heat + 0.5), Basalt.Of(under));
        bool paved = Noise.VNoise(x / 6.2, y / 6.2, seed ^ border.Patches) + 0.25 * room < PavedTo(border.Kind.Paved) + 0.25;
        return at with { Border = (byte)(rules.BorderIndex(border) + 1), State = state, Paved = paved, Room = (float)(border.Kind.Opens * room) };
    }

    // From where on a field of smooth noise is over so great a share of the ground, and up to where under it: such a field is over a half of what it can be over half of the ground, and over 0.6 of it over three tenths.
    static double StretchFrom(double share) => 0.5 + 0.5 * (0.5 - share);
    static double PavedTo(double share) => 0.5 + 0.5 * (share - 0.5);
}
