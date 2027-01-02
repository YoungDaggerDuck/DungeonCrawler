// The map of a seed's world (decision 0047; --overview): a pixel to a tile, each in its kind's colour, every structure
// outlined, with the names of the biomes written at their middles. At each biome's middle the map shows that biome's
// colours.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class OverviewTests
{
    // How many pixels of letters touch the picture's edge: a name cut off by it.
    static int CutLetters(PixelCanvas picture)
    {
        int cut = 0;
        uint letters = InterfaceArt.Letters.Packed;
        for (int i = 0; i < picture.Width; i++)
            if (picture.GetPacked(i, 0) == letters || picture.GetPacked(i, picture.Height - 1) == letters) cut++;
        for (int j = 0; j < picture.Height; j++)
            if (picture.GetPacked(0, j) == letters || picture.GetPacked(picture.Width - 1, j) == letters) cut++;
        return cut;
    }

    [Test]
    public static void TheMapShowsEveryBiome()
    {
        var plan = new Plan(1);
        PixelCanvas map = WorldMap.Paint(plan);
        int r = WorldMap.RadiusOf(plan);
        Check.Equal((2 * r, 2 * r), (map.Width, map.Height), "The map is a pixel to a tile, out to its radius each way.");
        Check.That(r > plan.Map.Island!.Reach + WorldWalkTests.MostShallows + 36, "It reaches past the island's last land, its shallows and every kind of its sea but the last, which has no end.");

        for (int b = 0; b < plan.Rules.Biomes.Count; b++)
        {
            BiomeRule biome = plan.Rules.Biomes[b];
            // Every colour a tile of the biome can be on the map.
            var colours = new HashSet<uint>
            {
                WorldMap.ColourOf(biome.WallGround, biome.Wall, Tiles.None).Packed,
                WorldMap.ColourOf(biome.Ground, Tiles.None, Tiles.None).Packed,
                WorldMap.ColourOf(Tiles.None, Tiles.None, Tiles.None).Packed,
                WorldMap.Mark.Packed,
            };
            if (biome.SeamWall != Tiles.None) colours.Add(WorldMap.ColourOf(biome.SeamGround, biome.SeamWall, Tiles.None).Packed);
            if (biome.PatchGround != Tiles.None) colours.Add(WorldMap.ColourOf(biome.PatchGround, Tiles.None, Tiles.None).Packed);
            foreach (Litter rule in biome.Loose) colours.Add(WorldMap.ColourOf(biome.Ground, Tiles.None, rule.Object).Packed);
            // (A far land has other grounds in its floor, its pools among them, and the isle of ruins a city on it: decisions 0271 and 0272. What a place is felt by is its own too.)
            foreach (string name in biome.Kind.Grounds.Select(static g => g.Ground).Concat((biome.Kind.Felt?.Counts ?? []).Select(static c => c.Item1)))
                if (Tiles.Named(name) is { Layer: TileLayer.Ground } own) colours.Add(WorldMap.ColourOf(own.Id, Tiles.None, Tiles.None).Packed);
                else if (Tiles.Named(name) is { Layer: TileLayer.Wall } rock) colours.Add(WorldMap.ColourOf(biome.WallGround, rock.Id, Tiles.None).Packed);
            // (A beach or a kind of sea is a band a few tiles broad: its middle's own tile is asked.)
            int round = biome.Flat ? 0 : 6;
            foreach ((int x, int y) in plan.Map.MiddlesOf(b))
            {
                int own = 0, all = 0;
                for (int j = -round; j <= round; j++)
                    for (int i = -round; i <= round; i++)
                    {
                        // (What is laid there has its own letters, a mass its own rock, a valley its own ground.)
                        if (!plan.Room.Covers(x + i, y + j) && (plan.StructureAt(x + i, y + j) >= 0 || plan.Masses!.At(x + i, y + j) != null || GenTests.InAVale(plan, x + i, y + j))) continue;
                        all++;
                        if (colours.Contains(map.GetPacked(x + r + i, y + r + j))) own++;
                    }
                // The first area's middle is the cave a game begins in, whose tiles are its own (StartRoom.cs), not its biome's rules.
                double wanted = b == plan.Rules.IndexOf("hollows") ? 0.5 : 0.95;
                Check.That(own >= all * wanted, $"At the middle of {biome.Kind.Name} ({x}, {y}) the map shows its colours ({own} of {all}).");
            }
        }

        // Every structure generation placed is outlined, in a colour no tile has.
        List<Laid> placed = plan.PlacedIn(-r, -r, r - 1, r - 1);
        Check.That(placed.Count >= 10, $"The map's world holds structures ({placed.Count}).");
        foreach (Laid laid in placed)
            Check.Equal(WorldMap.Mark.Packed, map.GetPacked(laid.X + r, laid.Y + r), $"The {plan.Structures.All[laid.Kind].Kind.Name} at ({laid.X}, {laid.Y}) is outlined on the map.");
        foreach (TileKind kind in Tiles.All)
            Check.That(WorldMap.ColourOf(kind.Layer == TileLayer.Ground ? kind.Id : Tiles.EarthGround, kind.Layer == TileLayer.Wall ? kind.Id : Tiles.None, kind.Layer == TileLayer.Object ? kind.Id : Tiles.None).Packed != WorldMap.Mark.Packed,
                $"No tile is the colour of a structure's outline ({kind.Name}).");

        // With the names written over it: each name's letters are there, at each middle.
        var named = new PixelCanvas(map.Width, map.Height);
        WorldMapView.Draw(named, new Lettering(Tests.Engine.TextTests.Tiny), map, plan);
        Repo.SaveShot("world/map-1.png", named);
        Check.Equal(0, CutLetters(named), "No name runs off the map's edge.");
        for (int b = 0; b < plan.Rules.Biomes.Count; b++)
        {
            if (plan.Rules.Biomes[b].OfPlaces) continue; // on no map (decision 0073)
            ZoneRule zone = plan.Rules.Zones[plan.Rules.Biomes[b].Zone];
            if (zone.Kind.Island != null && plan.Rules.Biomes[b].Flat)
            {
                // Of an island's strand and sea only the last kind of sea is named (decision 0160), in the map's lower right
                // corner, over the sea of that name alone: not over a land at the edge of the map (the review of milestone 12, N4).
                if (zone.Sea[^1].Biome != b) continue;
                string title = plan.Rules.Biomes[b].Kind.Title;
                int over = 0, others = 0;
                for (int py = named.Height - 24; py < named.Height; py++)
                    for (int px = named.Width - 200; px < named.Width; px++)
                    {
                        if (named.GetPacked(px, py) != InterfaceArt.Letters.Packed) continue;
                        if (plan.Rules.Biomes[plan.Map.At(px - r, py - r).Biome].Kind.Title == title) over++;
                        else others++;
                    }
                Check.That(over > 10 && others == 0, $"The name of {plan.Rules.Biomes[b].Kind.Name} lies over the sea of that name alone ({over} of its letters' pixels over it, {others} over another biome).");
                continue;
            }
            foreach ((int x, int y) in plan.Map.MiddlesOf(b))
            {
                int letters = 0;
                for (int j = -8; j <= 8; j++)
                    for (int i = -80; i <= 80; i++)
                        if (x + r + i >= 0 && x + r + i < named.Width && y + r + j >= 0 && y + r + j < named.Height && named.GetPacked(x + r + i, y + r + j) == InterfaceArt.Letters.Packed) letters++;
                Check.That(letters > 10, $"The name of {plan.Rules.Biomes[b].Kind.Name} is written at its middle ({x}, {y}).");
            }
        }
    }
}
