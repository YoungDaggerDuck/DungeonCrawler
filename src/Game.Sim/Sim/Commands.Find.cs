// /find (Commands.cs is the hub): says where the nearest one of something is, in the cave about the player,
// which is what is not put away (Keeping). A kind of tile, a creature, an item lying on the ground, a chamber of
// the plan, or the start. The answer is a note with the tile it found (NoteKind.Found), which the interface
// marks for a while. It changes nothing. Ties go to the lower row, then the column further west, so the answer
// does not depend on the order chunks happen to be kept in.

using Engine;
using Game.Content;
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
            var near = plan.Chambers.OrderBy(c => Far(c.X, c.Y, px, py)).ThenBy(c => c.Y).ThenBy(c => c.X).First();
            Found("The nearest chamber", near.X, near.Y, px, py);
            return;
        }

        ushort? tile = Match(name, TileNames), creature = Match(name, CreatureNames), item = Match(name, ItemNames);
        if (tile == null && creature == null && item == null)
        {
            Refuse(NotFound("tile, creature or item", name, TileNames.Select(k => k.Name).Concat(CreatureNames.Select(k => k.Name)).Concat(ItemNames.Select(k => k.Name))));
            return;
        }
        (int X, int Y, long Far, string Title)? best = null;
        void Consider(int x, int y, string title)
        {
            long far = Far(x, y, px, py);
            if (best is not { } b || far < b.Far || (far == b.Far && (y < b.Y || (y == b.Y && x < b.X)))) best = (x, y, far, title);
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

    static long Far(int x, int y, int px, int py) => (long)(x - px) * (x - px) + (long)(y - py) * (y - py);

    // "The nearest torch is 6 tiles east and 2 north, at (6, -2)."
    void Found(string what, int x, int y, int px, int py) =>
        s.Note(new Note(NoteKind.Found, $"{what} is {Way(x - px, y - py)}, at ({x}, {y}).", X: x, Y: y));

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
