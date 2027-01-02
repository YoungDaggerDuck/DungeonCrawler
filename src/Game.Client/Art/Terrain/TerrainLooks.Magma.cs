// Magma (milestone 30; TerrainLooks.cs is the hub): a water like the game's others, with a shore by its tiles, a depth and light on its waves, made by the same hands (WaterLook, LivingLook); only that it glows, is thick and goes slowly. Calm: two tones of amber that lie in each other, and a line of pale gold where it
// meets the land. The owner, 1 January 2027, of the first, which was plates of crust: "Magma needs heavy redesign from scratch! This vibe doesnt fit our game"; and of this one, out of six: "I like this color - but add some stones in the lava, lava bubbles, etc. and then its good".

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    static GroundLook Magma()
    {
        Rgba[] tints = Tones("#ffb064", "#f58f4e", "#ec7b48", "#e57045", "#dd6643", "#d55e42");
        Rgba gold = Rgba.Hex("#ffe0a0");
        return new GroundLook
        {
            Tones = [tints[3], tints[4], tints[5], tints[5]], Edge = tints[2], Shadow = tints[^2], DeepShadow = tints[^1], Grain = 0, Patches = 0,
            Water = new WaterLook
            {
                Line = gold, Shallow = tints[1], Deep = tints[^1], DeepFrom = 14, Rim = gold, Round = true, RoundReach = 0.9, Wets = true, Warms = Rgba.Hex("#f08a4c"), Bank = Tones("#3a2a34", "#5a3a3e", "#84503f", "#d88850"),
                Living = new LivingLook
                {
                    Tints = tints, Bottom = Tiles.Cinder, Deepest = 36, Deepens = 1, Show = 0, Seen = 0, Calm = 0.72f, Overhead = false, Mirrors = 0,
                    Thick = true, Vast = true, Pace = 0.34f, Long = 2, Wanders = 30, Tongues = tints[1], Bubbles = 0.17, Bank = Rgba.Hex("#6a2030"),
                    Edge = gold, EdgeWithin = Rgba.Hex("#ffc078"), EdgeBroad = 1.6f, EdgeFar = 3.6f, Breaks = gold, Glint = Rgba.Hex("#f8a464"), Bright = Rgba.Hex("#ffe4ac"), Sky = tints[2], Shines = 1, ShinesDeep = 0.92f,
                },
            },
        };
    }
}
