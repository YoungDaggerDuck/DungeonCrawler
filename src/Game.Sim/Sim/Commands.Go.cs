// /go (Commands.cs is the hub; decision 0048): takes the player to the middle of a biome, to the nearest structure of
// a kind (Commands.Structures.cs), to the nearest valley (decision 0165), to a place given as two whole numbers of tiles (a border, say), or back to the start. For a biome or a place it goes by the plan's map
// to the biome there, and by what generation would make there to open ground of that biome near it; it
// makes the world round that place as a jump does (Generation.EnsureAround); and it stands the player on the
// nearest tile the world itself has open there, for the player may have built or dug since. It is refused for a
// band of solid rock and for the sea past its shallows, which have nowhere to stand; before anything is made, if a part of the world there cannot
// be read just now (IChunkKeeper.WaitsFor); and, after, if there is nowhere to stand. It draws no chance.

using System.Globalization;
using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Commands
{
    /// <summary>
    /// How far from a biome's middle /go asks generation for open ground, and how far from there it reads the
    /// world for a tile to stand on, in tiles across or down; and how many tiles must be open to walk to from the
    /// ground it asks for, so that it is never a pocket sealed by rock and pits (the review of milestone 12, M2).
    /// </summary>
    public const int GoSeeks = 128, GoLands = 24, GoRoom = 400;

    void Go(string[] rest)
    {
        if (rest.Length == 0)
        {
            Refuse("Go where? /go mossdeep, /go shrine, /go valley, /go 200 -40, or /go start.");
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
        else if (name.Trim().ToLowerInvariant() == "valley")
        {
            // A valley (decision 0165): the nearest tile of a valley's middle line, of those that come within reach of here.
            int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
            if (s.Generation.Plan?.Vales is not { } vales || vales.Nearest(px, py) is not { } near)
            {
                Refuse($"There is no valley within {Vales.Seeks} tiles of you.");
                return;
            }
            (target, title) = (near, "a valley");
            where = "You are in a valley";
        }
        else if (s.Generation.Plan is { } lands && lands.Rules.Borders.FirstOrDefault(b => b.Kind.Name == name.Trim().ToLowerInvariant()) is { } border)
        {
            // Where two lands meet (decision 0173): the nearest of the rock that border has of its own, looked for a few tiles apart.
            int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
            int own = lands.Rules.BorderIndex(border) + 1;
            title = border.Kind.Name;
            if (Nearest.Tile(0, 0, 160, (dx, dy) => lands.Map.At(px + 3 * dx, py + 3 * dy) is { Paved: true } here && here.Border == own) is not { } step)
            {
                Refuse($"There is no {title} within 480 tiles of you.");
                return;
            }
            target = (px + 3 * step.X, py + 3 * step.Y);
            where = $"You are where two lands meet, in {title}";
        }
        else if (name.Trim().ToLowerInvariant() is "grotto" or "cross")
        {
            // Something of the shore (decisions 0168 and 0169): the nearest there is, wherever on the island; at a grotto one stands before its door.
            int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
            bool grotto = name.Trim().Equals("grotto", StringComparison.OrdinalIgnoreCase);
            (int X, int Y)? near = grotto ? s.Generation.Plan?.Grottos?.Nearest(px, py, 30, static _ => true)?.Mouth
                : s.Generation.Plan?.Washed?.Nearest(px, py, 90, static k => k.Name == "cross", static _ => true) is { } cross ? (cross.X, cross.Y + 1) : null;
            if (near is not { } there)
            {
                Refuse($"There is no {(grotto ? "grotto" : "cross")} in this world.");
                return;
            }
            (target, title) = (there, grotto ? "a grotto" : "a cross");
            where = grotto ? "You are at the door of a grotto" : "You are at a cross";
        }
        else if (name.Trim().ToLowerInvariant() is "raven-camp" or "goblin-camp")
        {
            // A camp (decisions 0216 and 0258): the nearest clearing in which that folk lives just now.
            int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
            bool goblins = name.Trim().Equals("goblin-camp", StringComparison.OrdinalIgnoreCase);
            title = goblins ? "goblin camp" : "raven camp";
            if (s.Camps.Nearest(goblins ? CampFolk.Goblins : CampFolk.Ravens, px, py) is not { } camp)
            {
                Refuse($"Nobody has told you of a {title}.");
                return;
            }
            target = (camp.X + camp.Layout.WayIn.X, camp.Y + camp.Layout.WayIn.Y);
            where = $"You are at a {title}";
        }
        else if (name.Trim().Equals("shore-camp", StringComparison.OrdinalIgnoreCase))
        {
            // Where goblins have come ashore (decision 0258): the nearest there is, wherever on the island.
            int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
            if (s.Generation.Plan?.Landings?.Nearest(px, py, 30) is not { } shore)
            {
                Refuse("Nobody has come ashore anywhere.");
                return;
            }
            target = (shore.X + shore.Layout.WayIn.X, shore.Y + shore.Layout.WayIn.Y);
            (title, where) = ("camp on the shore", "You are at a camp on the shore");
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
            if (!biome.Stands)
            {
                Refuse(biome.Flat ? $"{title} is open water: there is nowhere to stand." : $"{title} is solid rock: there is nowhere to stand.");
                return;
            }
            (int mx, int my) = place ?? plan.Map.MiddleOf(id);
            if (ChunkGen.OpenNear(plan, id, mx, my, GoSeeks, GoRoom) is not { } open)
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

    /// <summary>
    /// The biomes of a plan's tables, as /go and /find know them: by their place in the tables, name and title. Not a
    /// biome of places, which is on no map (decision 0073): /go meadow goes to a meadow, the structure.
    /// </summary>
    static (ushort Id, string Name, string Title)[] BiomeNames(Plan plan) =>
        [.. plan.Rules.Biomes.Select((b, i) => ((ushort)i, b)).Where(p => !p.b.OfPlaces).Select(p => (p.Item1, p.b.Kind.Name, p.b.Kind.Title))];

    // The nearest tile to a place, within GoLands, that the world has open to feet now (Engine.Nearest's rule).
    // What the world has now, not what generation made: the player may have built or dug there.
    (int X, int Y)? Landing((int X, int Y) at) =>
        Nearest.Tile(at.X, at.Y, GoLands, (x, y) => (Collision.At(s.World, x, y) & Layers.Feet) == 0);
}
