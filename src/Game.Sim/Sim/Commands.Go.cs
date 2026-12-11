// /go (Commands.cs is the hub; decision 0048): takes the player to the middle of a biome, or back to the start.
// It goes by the plan's map to the place, and by what generation would make there to open ground near it; it
// makes the world round that place as a jump does (Generation.EnsureAround); and it stands the player on the
// nearest tile the world itself has open there, for the player may have built or dug since. It is refused for a
// band of solid rock, which has nowhere to stand; before anything is made, if a part of the world there cannot
// be read just now (IChunkKeeper.WaitsFor); and, after, if there is nowhere to stand. It draws no chance.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Commands
{
    /// <summary>
    /// How far from a biome's middle /go asks generation for open ground, and how far from there it reads the
    /// world for a tile to stand on, in tiles across or down.
    /// </summary>
    public const int GoSeeks = 32, GoLands = 24;

    void Go(string[] rest)
    {
        if (rest.Length == 0)
        {
            Refuse("Go where? /go mossdeep, or /go start.");
            return;
        }
        string name = string.Join(' ', rest);
        (int X, int Y) target;
        string title;
        if (name.Trim().ToLowerInvariant() == "start")
        {
            (double wx, double wy) = s.Player.Wake;
            (target, title) = ((Num.FloorToInt(wx / World.TS), Num.FloorToInt(wy / World.TS)), "the start");
        }
        else
        {
            if (s.Generation.Plan is not { } plan)
            {
                Refuse("This cave was not made from a plan: there is nowhere to go but the start.");
                return;
            }
            (ushort Id, string Name, string Title)[] biomes = BiomeNames(plan);
            if (Match(name, biomes) is not { } id)
            {
                Refuse(NotFound("biome", name, biomes));
                return;
            }
            BiomeRule biome = plan.Rules.Biomes[id];
            title = biome.Kind.Title;
            if (biome.Open == null)
            {
                Refuse($"{title} is solid rock: there is nowhere to stand.");
                return;
            }
            (int mx, int my) = plan.Map.MiddleOf(id);
            if (OpenNear(plan, id, mx, my) is not { } open)
            {
                Refuse($"There is no open ground near the middle of {title}.");
                return;
            }
            target = open;
        }

        // Nothing begins unless the world round the place can be read now.
        int cx = Num.FloorDiv(target.X, Chunk.Size), cy = Num.FloorDiv(target.Y, Chunk.Size);
        for (int j = cy - Generation.AtOnce; j <= cy + Generation.AtOnce; j++)
            for (int i = cx - Generation.AtOnce; i <= cx + Generation.AtOnce; i++)
                if (s.Keeping.Keeper.WaitsFor(i, j))
                {
                    Refuse("That part of the world cannot be read just now. Try again in a moment.");
                    return;
                }

        s.Generation.EnsureAround((target.X + 0.5) * World.TS, (target.Y + 0.5) * World.TS);
        if (Landing(target) is not { } land)
        {
            Refuse($"There is nowhere to stand near {title}: it has been walled in.");
            return;
        }
        s.Player.StandAt((land.X + 0.5) * World.TS, (land.Y + 0.5) * World.TS);
        Reply($"You are in {title}, at ({land.X}, {land.Y}).");
    }

    /// <summary>The biomes of a plan's tables, as /go and /find know them: by their place in the tables, name and title.</summary>
    static (ushort Id, string Name, string Title)[] BiomeNames(Plan plan) =>
        [.. plan.Rules.Biomes.Select((b, i) => ((ushort)i, b.Kind.Name, b.Kind.Title))];

    // The nearest tile to a place, within GoSeeks, that generation makes open ground of a biome with nothing on
    // it that stops feet: by squares growing outwards, ties to the lower row, then the column further west.
    static (int X, int Y)? OpenNear(Plan plan, int biome, int x, int y)
    {
        for (int r = 0; r <= GoSeeks; r++)
        {
            (int X, int Y, long Far)? best = null;
            for (int j = -r; j <= r; j++)
                for (int i = -r; i <= r; i++)
                {
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) != r || plan.Map.At(x + i, y + j).Biome != biome) continue;
                    (ushort ground, ushort wall, ushort obj) = ChunkGen.Tile(plan, x + i, y + j);
                    if (ground == Tiles.None || wall != Tiles.None || Tiles.Of(obj).Blocks) continue;
                    long far = (long)i * i + (long)j * j;
                    if (best is not { } b || far < b.Far || (far == b.Far && (y + j < b.Y || (y + j == b.Y && x + i < b.X)))) best = (x + i, y + j, far);
                }
            if (best is { } found) return (found.X, found.Y);
        }
        return null;
    }

    // The nearest tile to a place, within GoLands, that the world has open to feet now, ties as above.
    (int X, int Y)? Landing((int X, int Y) at)
    {
        (int X, int Y, long Far)? best = null;
        for (int j = -GoLands; j <= GoLands; j++)
            for (int i = -GoLands; i <= GoLands; i++)
            {
                if ((Collision.At(s.World, at.X + i, at.Y + j) & Layers.Feet) != 0) continue;
                long far = (long)i * i + (long)j * j;
                if (best is not { } b || far < b.Far || (far == b.Far && (at.Y + j < b.Y || (at.Y + j == b.Y && at.X + i < b.X)))) best = (at.X + i, at.Y + j, far);
            }
        return best is { } found ? (found.X, found.Y) : null;
    }
}
