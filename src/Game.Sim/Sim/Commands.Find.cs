// /find (Commands.cs is the hub): says where the nearest one of something is, in the cave about the player,
// which is what is not put away (Keeping). A kind of tile, a creature, an item lying on the ground, a chamber of
// the plan, or the start; or, by its name or title in full, the nearest ground of a biome, as the plan's map has
// it (decision 0048), which makes nothing; or the nearest structure of a kind generation placed, and whether its
// tiles are still as it laid them (Commands.Structures.cs). The answer is a note with the tile it found (NoteKind.Found), which the interface
// marks for a while. It changes nothing. Ties go to the lower row, then the column further west, so the answer
// does not depend on the order chunks happen to be kept in.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Commands
{
    void Find(string[] rest)
    {
        if (rest.Length == 0)
        {
            Refuse("Find what? /find mossback, for one.");
            return;
        }
        string name = string.Join(' ', rest);
        int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
        string asked = name.Trim().ToLowerInvariant();
        if (asked is "start")
        {
            (double wx, double wy) = s.Player.Wake;
            Found("The start", Num.FloorToInt(wx / World.TS), Num.FloorToInt(wy / World.TS), px, py);
            return;
        }
        if (asked is "chamber" or "chambers")
        {
            if (s.Generation.Plan is not { } plan || plan.Chambers.Count == 0)
            {
                Reply("This cave has no chambers: it was not made from a plan.");
                return;
            }
            var near = plan.Chambers.OrderBy(c => Nearest.Far(c.X, c.Y, px, py)).ThenBy(c => c.Y).ThenBy(c => c.X).First();
            Found("The nearest chamber", near.X, near.Y, px, py);
            return;
        }

        if (s.Generation.Plan is { } map && Exactly(name, BiomeNames(map)) is { } biome)
        {
            string title = map.Rules.Biomes[biome].Kind.Title;
            if (map.Map.NearestOf(biome, px, py, FindsBiomesWithin) is { } at) Found(title, at.X, at.Y, px, py);
            else Reply($"There is no {title} within {FindsBiomesWithin} tiles of you.");
            return;
        }

        if (s.Generation.Plan is { } placed && Exactly(name, StructureNames(placed)) is { } structure)
        {
            // A structure: the nearest of its kind generation placed, and whether its tiles are still as it laid them.
            string title = placed.Structures.All[structure].Kind.Title;
            if (NearestStructure(placed, structure, px, py) is not { } laid)
            {
                Reply($"There is no {title.ToLowerInvariant()} within {FindsPlotsWithin * Plots.Size} tiles of you.");
                return;
            }
            int? changed = Changed(laid);
            Found($"The nearest {title.ToLowerInvariant()}", laid.Go.X, laid.Go.Y, px, py,
                changed > 0 ? $" It is not as it was made: {changed} of its tiles have been dug or built on." : "");
            return;
        }

        ushort? tile = Match(name, TileNames), creature = Match(name, CreatureNames), item = Match(name, ItemNames);
        if (tile == null && creature == null && item == null)
        {
            Refuse(NotFound("tile, creature or item", name, TileNames.Concat(CreatureNames).Concat(ItemNames)));
            return;
        }
        (int X, int Y, long Far, string Title)? best = null;
        void Consider(int x, int y, string title)
        {
            long far = Nearest.Far(x, y, px, py);
            if (best is not { } b || Nearest.Before(far, x, y, b.Far, b.X, b.Y)) best = (x, y, far, title);
        }
        if (tile is { } t)
        {
            TileKind kind = Tiles.Of(t);
            foreach (Chunk chunk in s.World.Chunks)
            {
                ushort[] tiles = chunk.Tiles(kind.Layer);
                for (int i = 0; i < Chunk.Area; i++)
                    if (tiles[i] == t) Consider(chunk.TileX + i % Chunk.Size, chunk.TileY + i / Chunk.Size, kind.Title);
            }
        }
        if (creature is { } c)
            foreach (Mob mob in s.Mobs.All)
                if (mob.Alive && mob.Kind.Id == c) Consider(Num.FloorToInt(mob.Body.X / World.TS), Num.FloorToInt(mob.Body.Y / World.TS), mob.Kind.Title);
        if (item is { } it)
            foreach (Drop drop in s.Drops.All)
                if (drop.Item == it && drop.Count > 0) Consider(Num.FloorToInt(drop.Body.X / World.TS), Num.FloorToInt(drop.Body.Y / World.TS), Items.Of(it).Title);

        if (best is { } found) Found($"The nearest {found.Title.ToLowerInvariant()}", found.X, found.Y, px, py);
        else
        {
            string title = tile is { } tt ? Tiles.Of(tt).Title : creature is { } cc ? Creatures.Of(cc).Title : Items.Of(item!.Value).Title;
            Reply($"There is no {title.ToLowerInvariant()} in the cave about you.");
        }
    }

    /// <summary>
    /// How far, in tiles across or down, /find looks for the ground of a biome round the player: not the whole island
    /// (decision 0160), which would be some millions of tiles of the map asked for one line typed; /go goes to a biome however far.
    /// </summary>
    public const int FindsBiomesWithin = 480;

    // The kind a name means by its name or its title in full, in any case, or with spaces for its dashes: never
    // by its beginning alone, so that a biome's name does not take what began an item's ("moss").
    static ushort? Exactly(string typed, IReadOnlyList<(ushort Id, string Name, string Title)> kinds)
    {
        string t = typed.Trim().ToLowerInvariant(), dashed = t.Replace(' ', '-');
        foreach (var k in kinds)
            if (k.Name == t || k.Name == dashed || k.Title.ToLowerInvariant() == t) return k.Id;
        return null;
    }

    // "The nearest torch is 6 tiles east and 2 north, at (6, -2)." and what more there is to say of it.
    void Found(string what, int x, int y, int px, int py, string more = "") =>
        s.Note(new Note(NoteKind.Found, $"{what} is {Way(x - px, y - py)}, at ({x}, {y}).{more}", X: x, Y: y));

    // A way in tiles, in words: "6 tiles east and 2 north", "1 tile west", "where you stand".
    static string Way(int dx, int dy)
    {
        string across = dx == 0 ? "" : $"{Math.Abs(dx)} {(dx > 0 ? "east" : "west")}";
        string down = dy == 0 ? "" : $"{Math.Abs(dy)} {(dy > 0 ? "south" : "north")}";
        if (across.Length == 0 && down.Length == 0) return "where you stand";
        int first = dx != 0 ? Math.Abs(dx) : Math.Abs(dy);
        string tiles = first == 1 ? "tile" : "tiles";
        if (across.Length == 0) return down.Insert(down.IndexOf(' '), " " + tiles);
        string way = across.Insert(across.IndexOf(' '), " " + tiles);
        return down.Length == 0 ? way : $"{way} and {down}";
    }
}
