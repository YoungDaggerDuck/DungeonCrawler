// What lives in the harder rock (decision 0182): the lamp snail and the gem beetles, a few pixels each, written out by tools/mockups/export_hollows.py (SlateDrawings.g.cs, GemDrawings.g.cs). From the side they are as the owner approved them on 28 December 2026; from in
// front and from behind they were drawn after that. Each has two steps, which go by where it is on the ground (Scene.Hollows.cs), and what shines of it is its light. CreatureArt.cs is the hub.

using Game.Content;

namespace Game.Art;

public static partial class CreatureArt
{
    /// <summary>True for a creature whose pictures are here.</summary>
    public static bool OfHollows(ushort kind) => kind == Creatures.LampSnail || Creatures.IsGemBeetle(kind);

    /// <summary>How many steps each has.</summary>
    public const int CrawlSteps = 2;

    static Picture Crawler(ushort kind, Facing facing, int step)
    {
        Drawing drawn;
        if (kind == Creatures.LampSnail) drawn = facing switch { Facing.Side => SlateDrawings.Snail[step], Facing.Front => SlateDrawings.Snail[2], _ => SlateDrawings.Snail[3] };
        else
        {
            Drawing[] beetle = (kind - Creatures.GemBeetleFirst) switch { 0 => GemDrawings.BeetleRose, 1 => GemDrawings.BeetleViolet, 2 => GemDrawings.BeetleAqua, _ => GemDrawings.BeetleGold };
            drawn = beetle[step + facing switch { Facing.Side => 0, Facing.Front => 2, _ => 4 }];
        }
        return new Picture(drawn.Colour(), drawn.OriginX, drawn.OriginY, drawn.Shining()) { ShadowWidth = kind == Creatures.LampSnail ? 11 : 8 };
    }
}
