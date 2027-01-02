// What is left in the far lands of what was picked there (decision 0282; ObjectArt.cs is the hub, Harvests.cs says what leaves what): a holly and a banana plant with nothing on them are drawings of their own, and so is a fruit tree without its fruit, leaf for leaf the one it was; of all else there is a stubble,
// and that is the plant itself, cut a few pixels over its foot, here a little higher and there a little lower, with none of its light left in it.

using Engine;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    // Which plant each of them was, by the order of their lines.
    static readonly Lazy<ushort[]> pickedFrom = new(static () => [.. Harvests.All.ToArray().Select(static h => Tiles.Named(h.Plant)!.Id)]);

    /// <summary>The plant that something left of it was.</summary>
    static ushort PlantOf(ushort left) => pickedFrom.Value[left - Tiles.FirstHarvest];

    // A tree without its fruit: it is made as trees are (Crowned), and has a tree's shade and wind.
    static bool IsPickedTree(ushort kind) => Tiles.IsHarvested(kind) && Tiles.Of(kind).Family == "bough";

    // Of the crowns there are, which two each kind of fruit grows on (ObjectArt.Trees.g.cs, export_trees.py).
    static readonly int[] orchardCrowns = [0, 1, 1, 2, 2, 0];

    static Picture PickedTree(ushort kind, int design) => Crowned(OrchardTreeDesignsTable, orchardCrowns[(PlantOf(kind) - Tiles.AppleTree) * FruitsEach + design % FruitsEach]);

    static Drawing[] HarvestDrawingsOf(ushort kind) => PlantOf(kind) switch
    {
        Tiles.Frostberry => FarDrawings.FrostberriesPicked,
        Tiles.Banana => FarDrawings.BananasPicked,
        var plant => [.. FarDrawingsOf(plant).Select((whole, k) => Stubble(whole, plant * 31 + k, plant is >= Tiles.SmallCaps and < Tiles.Puffball ? 2 : plant == Tiles.Puffball ? 3 : StubbleLeast))],
    };

    // How high the stubble of it stands at the least, in pixels from its foot, and how much higher here and there. (Of a small cap its stalk alone is left: that is lower than its hat.)
    const int StubbleLeast = 4, StubbleMore = 3;

    static Drawing Stubble(Drawing whole, int salt, int least)
    {
        int foot = whole.Height - 1, wide = whole.Width;
        while (foot > 0 && whole.Rows[foot].All(static c => c == '.')) foot--;
        int more = least < StubbleLeast ? 1 : StubbleMore, top = Math.Max(0, foot - least - more + 1), high = foot - top + 1;
        // What is low enough to stay; and of that only what still hangs together with its foot: nothing is left in the air.
        var stays = new bool[wide * high];
        var next = new Stack<int>();
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                int up = high - 1 - y;
                if (whole.Rows[top + y][x] == '.' || up >= least + Hash.Below(x / 2, salt, 0x57B, more + 1)) continue;
                stays[y * wide + x] = true;
                if (up < 2) next.Push(y * wide + x);
            }
        var kept = new bool[stays.Length];
        while (next.TryPop(out int at))
        {
            if (!stays[at] || kept[at]) continue;
            kept[at] = true;
            (int ax, int ay) = (at % wide, at / wide);
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    if (ax + dx >= 0 && ax + dx < wide && ay + dy >= 0 && ay + dy < high) next.Push((ay + dy) * wide + ax + dx);
        }
        var rows = new string[high];
        for (int y = 0; y < high; y++) rows[y] = string.Concat(Enumerable.Range(0, wide).Select(x => kept[y * wide + x] ? whole.Rows[top + y][x] : '.'));
        return new Drawing(whole.OriginX, whole.OriginY - top, rows, whole.Tones, "");
    }
}
