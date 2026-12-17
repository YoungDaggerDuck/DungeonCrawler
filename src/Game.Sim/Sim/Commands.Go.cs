// /go (Commands.cs is the hub; decision 0048): takes the player to the middle of a biome, to the nearest structure of
// a kind (Commands.Structures.cs), to a place given as two whole numbers of tiles (a border, say), or back to the start. For a biome or a place it goes by the plan's map
// to the biome there, and by what generation would make there to open ground of that biome near it; it
// makes the world round that place as a jump does (Generation.EnsureAround); and it stands the player on the
// nearest tile the world itself has open there, for the player may have built or dug since. It is refused for a
// band of solid rock, which has nowhere to stand; before anything is made, if a part of the world there cannot
// be read just now (IChunkKeeper.WaitsFor); and, after, if there is nowhere to stand. It draws no chance.

using System.Globalization;
using Engine;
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
            Refuse("Go where? /go mossdeep, /go shrine, /go 200 -40, or /go start.");
            return;
        }
        string name = string.Join(' ', rest);
        (int X, int Y) target;
        string title, where;
        if (name.Trim().ToLowerInvariant() == "start")
        {
            (double wx, double wy) = s.Player.Wake;
            (target, title) = ((Num.FloorToInt(wx / World.TS), Num.FloorToInt(wy / World.TS)), "the start");
            where = $"You are at {title}";
        }
        else if (s.Generation.Plan is { } planned && Exactly(name, StructureNames(planned)) is { } kind)
        {
            // A structure: where the nearest of its kind that generation placed stands the player.
            title = planned.Structures.All[kind].Kind.Title;
            int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
            if (NearestStructure(planned, kind, px, py) is not { } laid)
            {
                Refuse($"There is no {title.ToLowerInvariant()} within {FindsPlotsWithin * Plots.Size} tiles of you.");
                return;
            }
            target = laid.Go;
            where = $"You are at a {title.ToLowerInvariant()}";
        }
        else
        {
            if (s.Generation.Plan is not { } plan)
            {
                Refuse("This cave was not made from a plan: there is nowhere to go but the start.");
                return;
            }
            (ushort Id, string Name, string Title)[] biomes = BiomeNames(plan);
            (int X, int Y)? place = Place(rest);
            int id;
            if (place is { } p) id = plan.Map.At(p.X, p.Y).Biome;
            else if (Match(name, biomes) is { } named) id = named;
            else
            {
                Refuse(NotFound("biome", name, biomes));
                return;
            }
            BiomeRule biome = plan.Rules.Biomes[id];
            title = biome.Kind.Title;
            where = $"You are in {title}";
            if (biome.Open == null)
            {
                Refuse($"{title} is solid rock: there is nowhere to stand.");
                return;
            }
            (int mx, int my) = place ?? plan.Map.MiddleOf(id);
            if (ChunkGen.OpenNear(plan, id, mx, my, GoSeeks) is not { } open)
            {
                Refuse(place is { } at ? $"There is no open ground of {title} near ({at.X}, {at.Y})." : $"There is no open ground near the middle of {title}.");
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
        Reply($"{where}, at ({land.X}, {land.Y}).");
    }

    // A place given as two whole numbers of tiles, west to east and north to south, or nothing.
    static (int X, int Y)? Place(string[] rest) =>
        rest.Length == 2 && Whole(rest[0]) is { } x && Whole(rest[1]) is { } y ? (x, y) : null;

    static int? Whole(string text) =>
        int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int n) ? n : null;

    /// <summary>The biomes of a plan's tables, as /go and /find know them: by their place in the tables, name and title.</summary>
    static (ushort Id, string Name, string Title)[] BiomeNames(Plan plan) =>
        [.. plan.Rules.Biomes.Select((b, i) => ((ushort)i, b.Kind.Name, b.Kind.Title))];

    // The nearest tile to a place, within GoLands, that the world has open to feet now: by squares growing
    // outwards, ties to the lower row, then the column further west.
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
