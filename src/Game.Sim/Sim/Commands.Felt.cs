// /felt (Commands.cs is the hub): says which biome is felt where the player stands (decision 0060), by how much,
// and from which tiles, so that how much makes a place feel like a biome can be tuned by feel; and the other
// biomes felt there too, or, where none is, what the map says and which came nearest; and what the spawn table
// could bring in that biome (decision 0062). It reads the census and draws no chance.

using System.Globalization;
using System.Text;
using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Commands
{
    void SayFelt(string[] rest)
    {
        if (rest.Length > 0)
        {
            Refuse("Type /felt alone: it says what is felt where you stand.");
            return;
        }
        int x = Num.FloorToInt(s.Player.Body.X / World.TS), y = Num.FloorToInt(s.Player.Body.Y / World.TS);
        IReadOnlyList<BiomeRule> biomes = s.Rules.Biomes;
        int felt = s.Felt.Strongest(x, y);
        var text = new StringBuilder();
        if (felt >= 0)
        {
            text.Append(CultureInfo.InvariantCulture, $"Felt here: {biomes[felt].Kind.Title}, {Scored(felt, x, y)}.");
            string others = string.Join(", ", Enumerable.Range(0, biomes.Count)
                .Where(b => b != felt && biomes[b].Felt is { } rule && s.Felt.Score(b, x, y) >= rule.AtLeast)
                .Select(b => $"{biomes[b].Kind.Title} {Of(b, x, y)}"));
            if (others.Length > 0) text.Append(CultureInfo.InvariantCulture, $" Felt less: {others}.");
        }
        else
        {
            int map = s.Felt.At(x, y);
            text.Append(map < 0 ? "Nothing is felt here, and no map says what it is." : $"Nothing is felt here: by the map it is {biomes[map].Kind.Title}.");
            // The one that came nearest, by its score against what it needs.
            int nearest = -1;
            for (int b = 0; b < biomes.Count; b++)
            {
                if (biomes[b].Felt is not { } rule) continue;
                if (nearest < 0 || (long)s.Felt.Score(b, x, y) * biomes[nearest].Felt!.AtLeast > (long)s.Felt.Score(nearest, x, y) * rule.AtLeast) nearest = b;
            }
            if (nearest >= 0) text.Append(CultureInfo.InvariantCulture, $" Nearest: {biomes[nearest].Kind.Title}, {Scored(nearest, x, y)}.");
        }
        // What the spawn table could bring in the biome felt here, each creature once, in the table's order. (Who comes by a chest alone is not said: one may be near, or none.)
        int here = s.Felt.At(x, y);
        string[] could = [.. s.SpawnRules.All.Where(l => (l.Biome < 0 || l.Biome == here) && !l.Rule.ByAChest).Select(l => Creatures.Of(l.Creature).Title).Distinct()];
        text.Append(could.Length == 0 ? " Nothing would come here." : $" Could come: {string.Join(", ", could)}.");
        Reply(text.ToString());
    }

    // "1,656 of 480 (Mossrock wall 812, Loam 760, Glowcap 11 × 8)": a biome's score at a place, what it needs, and the tiles counted.
    string Scored(int biome, int x, int y)
    {
        Feeling rule = s.Rules.Biomes[biome].Felt!;
        var parts = new List<string>();
        for (int t = 0; t < rule.Tiles.Length; t++)
        {
            int counted = s.Felt.Counted(biome, x, y, rule.Tiles[t]);
            if (counted == 0) continue;
            string weight = rule.Weights[t] == 1 ? "" : $" × {rule.Weights[t]}";
            parts.Add(string.Create(CultureInfo.InvariantCulture, $"{Tiles.Of(rule.Tiles[t]).Title} {counted:N0}{weight}"));
        }
        return parts.Count == 0 ? Of(biome, x, y) : $"{Of(biome, x, y)} ({string.Join(", ", parts)})";
    }

    // "1,656 of 480": a biome's score at a place, and what it needs to be felt.
    string Of(int biome, int x, int y) =>
        string.Create(CultureInfo.InvariantCulture, $"{s.Felt.Score(biome, x, y):N0} of {s.Rules.Biomes[biome].Felt!.AtLeast:N0}");
}
