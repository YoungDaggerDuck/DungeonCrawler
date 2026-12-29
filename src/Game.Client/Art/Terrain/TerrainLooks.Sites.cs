// The waters of the sites (decision 0213; TerrainLooks.cs is the hub): a hot spring has the lagoon's own (TerrainLooks.Borders.cs); the blind lake's is black, and what light there is lies on it in thin cold lines.

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    static GroundLook BlindWater() => new()
    {
        Tones = Tones("#101a30", "#13203a", "#172744", "#1c2f50"), Edge = Rgba.Hex("#1c2f50"), Shadow = Rgba.Hex("#0d1528"), DeepShadow = Rgba.Hex("#0a1020"), Grain = 0, Patches = 0,
        Water = new WaterLook
        {
            Line = Rgba.Hex("#3f638c"), Shallow = Rgba.Hex("#23406a"), Deep = Rgba.Hex("#0b1226"), DeepFrom = 12, Rim = Rgba.Hex("#4a719c"), Round = true, RoundReach = 0.9, Wets = true,
            Living = new LivingLook
            {
                Tints = Tones("#2c4f7c", "#23406a", "#1b3258", "#152747", "#101d38", "#0c162c", "#090f20"), Bottom = Tiles.SlateGround, Deepest = 40, Deepens = 1, Show = 0.10f, Seen = 0.16f, Calm = 0.94f,
                Edge = Rgba.Hex("#4a719c"), EdgeWithin = Rgba.Hex("#2f5480"), Glint = Rgba.Hex("#5f8fc0"), Bright = Rgba.Hex("#b8dcf8"), Sky = Rgba.Hex("#1a3052"), Overhead = false, Mirrors = 0.34f,
                Shines = 0.10f, ShinesDeep = 0.05f, Breaks = Rgba.Hex("#7fb0dc"), Lights = true,
            },
        },
    };
}
