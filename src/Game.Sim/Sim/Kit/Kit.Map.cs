// The torn map (Kit.cs is the hub; decision 0236): read, it puts a cross on the player's own map, a walk away, and in the ground there a chest nobody has dug up. Where it is is drawn from the world's plan, on open ground of a land; the cross itself is laid once the world there is made, on two bare tiles as near as there are. It is dug at as the captain's
// crosses are (Shore.Breaks.cs), and what comes up is a chest of its own (FoundChests: "buried").

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Kit
{
    /// <summary>From how far and to how far off it is, in tiles; how many places are looked at; and how many tiles can be walked to from there at the least.</summary>
    public const double BuriedFrom = 42, BuriedTo = 92;
    const int Looks = 40, Room = 60;

    readonly List<BuriedAt> buried = [];

    /// <summary>The places that maps have told of and nobody has dug at yet.</summary>
    public IReadOnlyList<BuriedAt> Buried => buried;

    static readonly string[] winds = ["east", "south-east", "south", "south-west", "west", "north-west", "north", "north-east"];

    bool Reads()
    {
        Player p = s.Player;
        int x = Num.FloorToInt(p.Body.X / TS), y = Num.FloorToInt(p.Body.Y / TS);
        if (s.Generation.Plan is not { } plan || Spot(plan, x, y) is not { } at)
        {
            s.Note(new Note(NoteKind.Told, "It shows no place you know"));
            return false;
        }
        buried.Add(new BuriedAt(at.X, at.Y, false));
        double dx = at.X - x, dy = at.Y - y;
        int far = (int)Math.Round(Math.Sqrt(dx * dx + dy * dy) / 10) * 10, way = ((int)Math.Round(StableMath.Atan2(dy, dx) / (Math.PI / 4)) % 8 + 8) % 8;
        Tell(KitMoment.MapRead, p.Body.X, p.Body.Y);
        s.Note(new Note(NoteKind.Told, $"Something is buried {far} steps {winds[way]} of here"));
        return true;
    }

    // Open ground of a land, a walk away: none in a structure, none two maps would share.
    (int X, int Y)? Spot(Plan plan, int x, int y)
    {
        for (int look = 0; look < Looks; look++)
        {
            double turn = s.Random.Between(0.0, 2 * Math.PI), far = s.Random.Between(BuriedFrom, BuriedTo);
            int ax = x + (int)Math.Round(StableMath.Cos(turn) * far), ay = y + (int)Math.Round(StableMath.Sin(turn) * far), biome = plan.Map.At(ax, ay).Biome;
            if (biome < 0 || biome >= plan.Rules.Biomes.Count || plan.Rules.Biomes[biome] is not { Flat: false, Open: not null }) continue;
            if (ChunkGen.OpenNear(plan, biome, ax, ay, 6, Room) is not { } open || plan.PlacedIn(open.X - 3, open.Y - 3, open.X + 4, open.Y + 3).Any()) continue;
            bool shared = false;
            foreach (BuriedAt other in buried) shared |= Math.Abs(other.X - open.X) + Math.Abs(other.Y - open.Y) < 12;
            if (!shared) return open;
        }
        return null;
    }

    // Once the world there is made, the ground is marked: two bare tiles side by side on one ground, for the chest that is under them.
    void StepMaps()
    {
        if (buried.Count == 0 || s.TickNo % 15 != 0) return;
        for (int k = 0; k < buried.Count; k++)
        {
            BuriedAt at = buried[k];
            if (at.Marked)
            {
                // Gone some other way (somebody has built over it): it is dug at no more, and no map says it is there.
                if (s.World.ChunkAt(at.X, at.Y) != null && s.World.GetTile(TileLayer.Object, at.X, at.Y) != Tiles.BuriedCross) buried.RemoveAt(k--);
                continue;
            }
            if (!Rings.Within(s.Player.Body, at.X - 4, at.Y - 4, 9, 9, Rings.Ready) || !Made(at)) continue;
            if (Nearest.Tile(at.X, at.Y, 6, (u, v) => Bare(u, v) && Bare(u + 1, v)) is not { } spot) continue;
            s.World.SetTile(TileLayer.Object, spot.X, spot.Y, Tiles.BuriedCross, 0);
            buried[k] = new BuriedAt(spot.X, spot.Y, true);
            Tell(KitMoment.CrossLies, (spot.X + 0.5) * TS, (spot.Y + 0.5) * TS);
        }

        bool Made(BuriedAt at) => s.World.ChunkAt(at.X - 7, at.Y - 7) != null && s.World.ChunkAt(at.X + 8, at.Y - 7) != null && s.World.ChunkAt(at.X - 7, at.Y + 7) != null && s.World.ChunkAt(at.X + 8, at.Y + 7) != null;
        bool Bare(int x, int y) => !Body.Blocked(s.World, x, y) && s.World.GetTile(TileLayer.Object, x, y) == Tiles.None && s.World.GetTile(TileLayer.Floor, x, y) == Tiles.None;
    }

    /// <summary>A cross has been dug at to the bottom. If it was one a map told of, its chest is there now, and it says so.</summary>
    internal bool DugUp(int x, int y)
    {
        for (int k = 0; k < buried.Count; k++)
        {
            if (!buried[k].Marked || buried[k].X != x || buried[k].Y != y) continue;
            buried.RemoveAt(k);
            s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
            Chests.Lay(s.World, x, y, FoundChests.Of("buried"));
            return true;
        }
        return false;
    }
}
